"""Generate numeric native owner metadata and frozen truncation helpers."""
from pathlib import Path
import argparse
import hashlib
import json
import subprocess
import sys


ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
FIXTURE = ROOT / "Tools/Native/CodecOverlapOracle"
parser = argparse.ArgumentParser()
parser.add_argument("--output-directory", required=True)
OUTPUT = (ROOT / parser.parse_args().output_directory).resolve()
assert OUTPUT.is_relative_to((ROOT / "Tools/Artifacts").resolve())


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def verify_ref(ref, label):
    relative = ref["path"].replace("\\", "/")
    path = ROOT / relative
    assert path.is_file() and sha(path) == ref["sha256"].upper(), f"{label}: {relative}"


def verify_manifest(name, status):
    path = ART / name
    manifest = json.loads(path.read_text(encoding="utf-8-sig"))
    assert manifest["status"] == status, f"{name} status"
    for section in ("sources", "static", "reports", "regressions"):
        for ref in manifest.get(section, []):
            verify_ref(ref, f"{name} {section}")
    for ref in manifest.get("dependencies", []):
        verify_ref(ref, f"{name} dependency")
    return manifest


# Reuse only the frozen source/evidence dependency closures already accepted.
trunc_manifest = verify_manifest(
    "NativeTruncation425Acceptance.json", "PASS_SCOPED_NATIVE_TRUNCATION_ORACLE")
stream_manifest = verify_manifest(
    "NativeStream423Acceptance.json", "PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE")
strided_manifest = verify_manifest(
    "NativeStrided411Acceptance.json", "PASS_SCOPED_STRIDED_STACK_ORACLE")

owner_path = ART / "NativePcmOwner426Audit/audit.json"
owner = json.loads(owner_path.read_text(encoding="utf-8-sig"))
assert owner["status"] == "PASS_STATIC_NATIVE_PCM_OWNER_AUDIT"
assert owner["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert owner["instructionCount"] == 209 and len(owner["spans"]) == 1
assert owner["spans"][0]["start"] == 4643312 and owner["spans"][0]["rawOffset"] == 445936
assert owner["spans"][0]["length"] == 813
assert len(owner["directCalls"]) == 17 and len(owner["indirectCalls"]) == 4
assert len(owner["globalReads"]) == 2 and len(owner["constants"]) == 2
for ref in owner["evidence"]:
    verify_ref(ref, "native PCM owner audit evidence")

pcm_path = ART / "NativePcm422CompleteAudit/audit.json"
pcm = json.loads(pcm_path.read_text(encoding="utf-8-sig"))
assert pcm["status"] == "PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT"
assert pcm["originalSha256"] == owner["originalSha256"]
assert pcm["instructionCount"] == 56 and len(pcm["spans"]) == 2
assert not pcm["directCalls"] and not pcm["indirectCalls"]
for ref in pcm["evidence"]:
    verify_ref(ref, "PCM422 audit evidence")

stack_path = ART / "NativeStrided410CompleteAudit/audit.json"
stack = json.loads(stack_path.read_text(encoding="utf-8-sig"))
assert stack["status"] == "PASS_STATIC_STRIDED_STACK_AUDIT"
assert stack["originalSha256"] == owner["originalSha256"]
assert stack["instructionCount"] == 267 and len(stack["spans"]) == 5
cookie = stack["cookie"]
cookie_start = 0x00556EAE
cookie_spans = [span for span in stack["spans"] if span["start"] == cookie_start]
cookie_reads = [read for read in stack["reads"] if read["instruction"] == cookie_start]
cookie_branches = [branch for branch in stack["externalBranches"]
                   if cookie_start <= branch["instruction"] < cookie_start + 15]
assert len(cookie_spans) == 1 and cookie_spans[0]["length"] == 15
assert len(cookie_reads) == 1 and cookie_reads[0]["address"] == cookie["start"]
assert len(cookie_branches) == 1 and cookie_branches[0]["trapOnly"] is True
assert cookie["length"] == 4 and cookie["liveNativeValueKnown"] is False
for ref in stack["evidence"]:
    verify_ref(ref, "strided410 audit evidence")

source = FIXTURE / "codec_truncation_oracle.cpp"
assert source.is_file(), f"frozen truncation source missing: {source.relative_to(ROOT)}"
source_text = source.read_text(encoding="utf-8-sig")
main_marker = "int wmain("
assert source_text.count(main_marker) == 1
trunc_prefix = source_text.split(main_marker, 1)[0]

OUTPUT.mkdir(parents=True, exist_ok=True)
for filename in ("trunc_audit425.h", "trunc425_helpers.h", "owner_audit427.h"):
    assert not (OUTPUT / filename).exists(), f"refusing to overwrite {OUTPUT / filename}"

# Generate the exact frozen425 numeric helper metadata into this fresh output.
generator = ROOT / "Tools/Automation/Generate-NativeTruncation425Header.py"
relative_output = OUTPUT.relative_to(ROOT).as_posix()
result = subprocess.run(
    [sys.executable, str(generator), "--output-directory", relative_output],
    cwd=ROOT, check=False, capture_output=True, text=True)
if result.returncode != 0:
    raise RuntimeError("frozen truncation425 metadata generation failed: " + result.stderr.strip())
trunc_header = OUTPUT / "trunc_audit425.h"
assert trunc_header.is_file()

helper_text = "#pragma once\n" + trunc_prefix
(OUTPUT / "trunc425_helpers.h").write_text(helper_text, encoding="utf-8")

rows = [
    "// Numeric relocation and evidence metadata only; no original code/payload.",
    "#pragma once",
    "#include <cstddef>",
    "struct OwnerSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const OwnerSpan OwnerSpans[] = {",
]
for span in owner["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ["};", "struct OwnerCall { unsigned instruction,target; size_t displacement; };",
         "static const OwnerCall OwnerCalls[] = {"]
for call in owner["directCalls"]:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += ["};", "struct OwnerImport { unsigned instruction,address; size_t displacement; };",
         "static const OwnerImport OwnerImports[] = {"]
for call in owner["indirectCalls"]:
    rows.append(f'{{{call["instruction"]}u,{call["address"]}u,{call["displacementOffset"]}u}},')
rows += ["};", "struct OwnerRead { unsigned instruction,address; size_t size,displacement; };",
         "static const OwnerRead OwnerReads[] = {"]
for read in owner["globalReads"]:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["size"]}u,{read["displacementOffset"]}u}},')
rows += ["};", "struct OwnerConstant { unsigned address; size_t raw,length; const char* hash; };",
         "static const OwnerConstant OwnerConstants[] = {"]
for constant in owner["constants"]:
    rows.append(f'{{{constant["address"]}u,{constant["rawOffset"]}u,{constant["length"]}u,"{constant["sha256"]}"}},')
rows += [
    "};",
    "struct PCMSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const PCMSpan PCMSpans[] = {",
]
for span in pcm["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += [
    "};",
    "struct CookieSpan { unsigned start; size_t raw,length; const char* hash; };",
    f'constexpr CookieSpan CookieCheck = {{{cookie_spans[0]["start"]}u,{cookie_spans[0]["rawOffset"]}u,{cookie_spans[0]["length"]}u,"{cookie_spans[0]["sha256"]}"}};',
    f'constexpr size_t CookieReadOffset = {cookie_reads[0]["displacementOffset"]}u;',
    "struct CookieBranch { unsigned instruction,target; size_t displacement; };",
    "static const CookieBranch CookieBranches[] = {",
]
for branch in cookie_branches:
    rows.append(f'{{{branch["instruction"]}u,{branch["target"]}u,{branch["displacementOffset"]}u}},')
rows += [
    "};",
    f'constexpr OwnerConstant CookieSnapshot = {{{cookie["start"]}u,{cookie["rawOffset"]}u,{cookie["length"]}u,"{cookie["sha256"]}"}};',
    "",
]
(OUTPUT / "owner_audit427.h").write_text("\n".join(rows), encoding="utf-8")
print("PASS: frozen truncation helpers and numeric PCM-owner metadata generated; no native execution.")
