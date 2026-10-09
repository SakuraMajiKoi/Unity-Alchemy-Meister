"""Generate numeric truncation relocation and initializer metadata."""
from pathlib import Path
import argparse
import hashlib
import json


ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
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
    return manifest


stream = verify_manifest("NativeStream423Acceptance.json", "PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE")
pcm370 = json.loads((ART / "NativePcm370Acceptance.json").read_text(encoding="utf-8-sig"))
assert pcm370["status"] == "PASS_SCOPED_PCM_NUMERIC_PROFILES"
# Historical runtime tests have evolved; reuse only these immutable numeric
# dependencies, without claiming current370 runtime acceptance.
for section, name in (("sources", "Tools/Native/SoundQuantizationProbe/sound_quantization_probe.cpp"),
                      ("static", "Tools/Artifacts/CombatC3Animated/NativeSound370CodecNumeric/factor.json")):
    selected = [ref for ref in pcm370[section] if ref["path"].replace("\\", "/") == name]
    assert len(selected) == 1
    verify_ref(selected[0], "scoped historical370 numeric dependency")

trunc_path = ART / "NativeTruncation424Audit/audit.json"
trunc = json.loads(trunc_path.read_text(encoding="utf-8-sig"))
assert trunc["status"] == "PASS_STATIC_NATIVE_TRUNCATION_AUDIT"
assert trunc["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert trunc["instructionCount"] == 47 and len(trunc["spans"]) == 2
assert len(trunc["globalReads"]) == 1 and trunc["globalReads"][0]["address"] == 6088776
assert trunc["mnemonicCounts"].get("CALL", 0) == 0
for ref in trunc["evidence"]:
    verify_ref(ref, "native truncation audit evidence")

init_path = ART / "NativeInteger424InitializerAudit/audit.json"
init = json.loads(init_path.read_text(encoding="utf-8-sig"))
assert init["status"] == "PASS_STATIC_CRT_SSE_INITIALIZATION"
assert init["originalSha256"] == trunc["originalSha256"]
initializer = init["initializer"]
assert initializer["start"] == 5622898 and initializer["rawOffset"] == 1425522
assert initializer["length"] == 16 and initializer["instructions"] == 5
assert initializer["storedRawBoolAddress"] == 6088776 and initializer["returnValue"] == 0
assert initializer["featureIndex"] == 10
assert init["importIdentity"]["iatAddress"] == 5718372
assert init["importIdentity"]["dll"] == "KERNEL32.dll"
assert init["importIdentity"]["name"] == "IsProcessorFeaturePresent"
for ref in init["evidence"]:
    verify_ref(ref, "CRT initialization audit evidence")

OUTPUT.mkdir(parents=True, exist_ok=True)
header = OUTPUT / "trunc_audit425.h"
assert not header.exists(), f"refusing to overwrite {header}"
rows = [
    "// Numeric metadata only; no original instruction or constant bytes.",
    "#pragma once",
    "#include <cstddef>",
    "struct TruncSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const TruncSpan TruncSpans[] = {",
]
for span in trunc["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ["};", "struct TruncRead { unsigned instruction,address; size_t displacement; };",
         "static const TruncRead TruncReads[] = {"]
for read in trunc["globalReads"]:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += [
    "};",
    f'constexpr unsigned InitializerRaw = {initializer["rawOffset"]}u;',
    f'constexpr size_t InitializerSize = {initializer["length"]}u;',
    f'constexpr const char* InitializerHash = "{initializer["sha256"]}";',
    f'constexpr unsigned InitIatAddress = {init["importIdentity"]["iatAddress"]}u;',
    f'constexpr unsigned InitFlagAddress = {initializer["storedRawBoolAddress"]}u;',
    "",
]
header.write_text("\n".join(rows), encoding="utf-8")
print("PASS: truncation and CRT initializer numeric metadata generated; no execution.")
