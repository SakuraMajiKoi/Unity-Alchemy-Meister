"""Generate owned mapping helpers and numeric native relocation metadata."""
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


def verify_refs(refs, label):
    for ref in refs:
        relative = ref["path"].replace("\\", "/")
        path = ROOT / relative
        assert path.is_file() and sha(path) == ref["sha256"].upper(), f"{label}: {relative}"


residue_manifest_path = ART / "NativeResidue417Acceptance.json"
residue_manifest = json.loads(residue_manifest_path.read_text(encoding="utf-8-sig"))
assert residue_manifest["status"] == "PASS_SCOPED_RESIDUE_INVERSE_ORACLE"
verify_refs(residue_manifest["sources"], "residue417 accepted sources")

for filename, status in [
    ("NativeWindow389Acceptance.json", "PASS_SCOPED_ORIGINAL_WINDOW_ORACLE"),
    ("NativeMdct391Acceptance.json", "PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE"),
]:
    manifest = json.loads((ART / filename).read_text(encoding="utf-8-sig"))
    assert manifest["status"] == status
    verify_refs(manifest["sources"], filename)

audit_path = ART / "NativeMapping418ReviewedAudit/audit.json"
audit = json.loads(audit_path.read_text(encoding="utf-8-sig"))
assert audit["status"] == "PASS_STATIC_MAPPING_AUDIT"
assert audit["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert audit["instructionCount"] == 461
assert len(audit["directCalls"]) == 8 and len(audit["indirectCalls"]) == 3
assert len(audit["registryReads"]) == 3 and len(audit["cookieReads"]) == 1
verify_refs(audit["evidence"], "mapping418 audit evidence")

residue_source = FIXTURE / "codec_residue_oracle.cpp"
mapping_source = FIXTURE / "codec_mapping_oracle.cpp"
mapping_fixture_header = FIXTURE / "mapping_inverse_fixture.h"
mapping_fixture_source = FIXTURE / "public_mapping_inverse_fixture.c"
mdct_source = FIXTURE / "codec_mdct_oracle.cpp"
window_source = FIXTURE / "codec_window_oracle.cpp"
for path in (residue_source, mapping_source, mapping_fixture_header, mapping_fixture_source,
             mdct_source, window_source):
    assert path.is_file(), f"required source missing: {path.relative_to(ROOT)}"

residue_text = residue_source.read_text(encoding="utf-8-sig")
marker = "int wmain("
assert residue_text.count(marker) == 1
residue_prefix = residue_text.split(marker, 1)[0]

mdct_text = mdct_source.read_text(encoding="utf-8-sig")
mdct_start_marker = "using MdctFunction="
mdct_end_marker = "template<class Action> static void isolated_context"
lookup_start_marker = "static void validate_lookup("
lookup_end_marker = "int wmain("
assert mdct_text.count(mdct_start_marker) == 1 and mdct_text.count(mdct_end_marker) == 1
assert mdct_text.count(lookup_start_marker) == 1 and mdct_text.count(lookup_end_marker) == 1
mdct_code = mdct_text[mdct_text.index(mdct_start_marker):mdct_text.index(mdct_end_marker)]
lookup_start = mdct_text.index(lookup_start_marker)
lookup_code = mdct_text[lookup_start:mdct_text.index(lookup_end_marker, lookup_start)]

window_text = window_source.read_text(encoding="utf-8-sig")
window_start_marker = "using WindowFunction="
window_end_marker = "static void invoke_window("
assert window_text.count(window_start_marker) == 1 and window_text.count(window_end_marker) == 1
window_code = window_text[window_text.index(window_start_marker):window_text.index(window_end_marker)]

OUTPUT.mkdir(parents=True, exist_ok=True)
helpers_path = OUTPUT / "mapping419_helpers.h"
metadata_path = OUTPUT / "mapping_audit419.h"
for path in (helpers_path, metadata_path):
    assert not path.exists(), f"refusing to overwrite {path}"

helpers = (
    "#ifndef OWNED_MAPPING419_HELPERS_H\n#define OWNED_MAPPING419_HELPERS_H\n"
    "#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + residue_prefix
    + '\n#include "mapping_inverse_fixture.h"\n'
    + '#include "mdct_audit391.h"\n'
    + 'extern "C" {\n#include "window.h"\n}\n\n'
    + mdct_code + "\n"
    + lookup_code + "\n"
    + window_code + "\n#endif\n"
)
helpers_path.write_text(helpers, encoding="utf-8")

rows = [
    "// Numeric relocation metadata only; no original code or constant payload.",
    "struct MappingSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const MappingSpan MappingSpans[] = {",
]
for span in audit["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ["};", "struct MappingCall { unsigned instruction,target; size_t displacement; };",
         "static const MappingCall MappingCalls[] = {"]
for call in audit["directCalls"]:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += ["};", "struct MappingRead { unsigned instruction,address; size_t displacement; };",
         "static const MappingRead MappingReads[] = {"]
for read in audit["registryReads"] + audit["cookieReads"]:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += ["};", ""]
metadata_path.write_text("\n".join(rows), encoding="utf-8")
print("PASS: pinned mapping helpers and numeric metadata generated; no execution.")
