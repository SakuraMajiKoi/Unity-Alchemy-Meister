"""Generate frozen synthesis helpers and numeric native PCM relocation metadata."""
from pathlib import Path
import argparse
import hashlib
import json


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


def verify_manifest(name, expected_prefix="PASS_SCOPED_"):
    path = ART / name
    manifest = json.loads(path.read_text(encoding="utf-8-sig"))
    assert manifest["status"].startswith(expected_prefix), f"{name} status"
    for section in ("sources", "static", "reports", "regressions"):
        for ref in manifest.get(section, []):
            verify_ref(ref, f"{name} {section}")
    return manifest, path


for name in (
    "NativeSynthesis421Acceptance.json",
    "NativeOverlap386Acceptance.json",
    "NativeOverlap386ClarifiedAcceptance.json",
):
    verify_manifest(name)

audit_path = ART / "NativePcm422CompleteAudit/audit.json"
audit = json.loads(audit_path.read_text(encoding="utf-8-sig"))
assert audit["status"] == "PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT"
assert audit["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert audit["instructionCount"] == 56 and len(audit["spans"]) == 2
assert audit["directCalls"] == [] and audit["indirectCalls"] == []
for ref in audit["evidence"]:
    verify_ref(ref, "pcm422 audit evidence")
auditor_path = ROOT / "Tools/Automation/Audit-NativePcm422.py"
assert auditor_path.is_file()

source = FIXTURE / "codec_synthesis_oracle.cpp"
assert source.is_file(), f"required frozen421 source missing: {source.relative_to(ROOT)}"
source_text = source.read_text(encoding="utf-8-sig")
main_marker = "int wmain("
assert source_text.count(main_marker) == 1
frozen_prefix = source_text.split(main_marker, 1)[0]

OUTPUT.mkdir(parents=True, exist_ok=True)
helpers_path = OUTPUT / "stream423_helpers.h"
metadata_path = OUTPUT / "pcm_audit423.h"
for path in (helpers_path, metadata_path):
    assert not path.exists(), f"refusing to overwrite {path}"

helpers = (
    "#ifndef OWNED_STREAM423_HELPERS_H\n#define OWNED_STREAM423_HELPERS_H\n"
    "#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + frozen_prefix
    + '#include "pcm_audit423.h"\n'
    + "\n#endif\n"
)
helpers_path.write_text(helpers, encoding="utf-8")

rows = [
    "// Numeric relocation metadata only; no original code or constant payload.",
    "struct PcmSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const PcmSpan PcmSpans[] = {",
]
for span in audit["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ["};", ""]
metadata_path.write_text("\n".join(rows), encoding="utf-8")
print("PASS: frozen synthesis helpers and numeric PCM metadata generated; no execution.")
