"""Generate owned synthesis helpers and numeric native relocation metadata."""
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


# The synthesis fixture is composed only on top of the accepted mapping helpers.
mapping_manifest_path = ART / "NativeMapping419Acceptance.json"
mapping_manifest = json.loads(mapping_manifest_path.read_text(encoding="utf-8-sig"))
assert mapping_manifest["status"] == "PASS_SCOPED_MAPPING_INVERSE_ORACLE"
verify_refs(mapping_manifest["sources"], "mapping419 accepted sources")

mapping_audit_path = ART / "NativeMapping418ReviewedAudit/audit.json"
mapping_audit = json.loads(mapping_audit_path.read_text(encoding="utf-8-sig"))
assert mapping_audit["status"] == "PASS_STATIC_MAPPING_AUDIT"
assert mapping_audit["instructionCount"] == 461
verify_refs(mapping_audit["evidence"], "mapping418 audit evidence")

synthesis_audit_path = ART / "NativeSynthesis420Audit/audit.json"
synthesis_audit = json.loads(synthesis_audit_path.read_text(encoding="utf-8-sig"))
assert synthesis_audit["status"] == "PASS_STATIC_SYNTHESIS_ENTRY_AUDIT"
assert synthesis_audit["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert synthesis_audit["instructionCount"] == 146
assert len(synthesis_audit["directCalls"]) == 8
assert len(synthesis_audit["indirectCalls"]) == 1
assert len(synthesis_audit["registryReads"]) == 1
verify_refs(synthesis_audit["evidence"], "synthesis420 audit evidence")

mapping_source = FIXTURE / "codec_mapping_oracle.cpp"
synthesis_fixture_source = FIXTURE / "public_synthesis_fixture.c"
public_root = ART / "NativeCodec381Sources"
public_identity_path = public_root / "identity.json"
public_identity = json.loads(public_identity_path.read_text(encoding="utf-8-sig"))
assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
verify_refs(public_identity["files"], "public codec source")
public_synthesis = public_root / "vorbis/lib/synthesis.c"
assert public_synthesis.is_file()
for path in (mapping_source, synthesis_fixture_source):
    assert path.is_file(), f"required source missing: {path.relative_to(ROOT)}"

mapping_text = mapping_source.read_text(encoding="utf-8-sig")
main_marker = "int wmain("
assert mapping_text.count(main_marker) == 1
mapping_prefix = mapping_text.split(main_marker, 1)[0]

source_text = public_synthesis.read_text(encoding="utf-8-sig")
func_marker = "int vorbis_synthesis(vorbis_block *vb,ogg_packet *op){"
assert source_text.count(func_marker) == 1
func_start = source_text.index(func_marker)
open_brace = source_text.index("{", func_start)
depth = 0
func_end = None
for pos in range(open_brace, len(source_text)):
    if source_text[pos] == "{":
        depth += 1
    elif source_text[pos] == "}":
        depth -= 1
        if depth == 0:
            func_end = pos + 1
            break
assert func_end is not None
license_end = source_text.index("#include")
license = source_text[:license_end]
selected = source_text[func_start:func_end].replace(
    "int vorbis_synthesis(", "int owned_public_synthesis(", 1
)

OUTPUT.mkdir(parents=True, exist_ok=True)
helpers_path = OUTPUT / "synthesis421_helpers.h"
metadata_path = OUTPUT / "synthesis_audit421.h"
selected_path = OUTPUT / "synthesis421_selected.h"
for path in (helpers_path, metadata_path, selected_path):
    assert not path.exists(), f"refusing to overwrite {path}"

helpers = (
    "#ifndef OWNED_SYNTHESIS421_HELPERS_H\n#define OWNED_SYNTHESIS421_HELPERS_H\n"
    "#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + mapping_prefix
    + '#include "synthesis_audit421.h"\n'
    + "\n#endif\n"
)
helpers_path.write_text(helpers, encoding="utf-8")
selected_path.write_text(
    "/* Selected public BSD function only; see pinned NativeCodec381Sources/COPYING. */\n"
    + license + selected + "\n",
    encoding="utf-8",
)

rows = [
    "// Numeric relocation metadata only; no original code or constant payload.",
    "struct SynthesisSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const SynthesisSpan SynthesisSpans[] = {",
]
for span in synthesis_audit["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += ["};", "struct SynthesisCall { unsigned instruction,target; size_t displacement; };",
         "static const SynthesisCall SynthesisCalls[] = {"]
for call in synthesis_audit["directCalls"]:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += ["};", "struct SynthesisRegistry { unsigned instruction,address; size_t displacement; };",
         "static const SynthesisRegistry SynthesisRegistryReads[] = {"]
for read in synthesis_audit["registryReads"]:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += ["};", ""]
metadata_path.write_text("\n".join(rows), encoding="utf-8")
print("PASS: pinned synthesis helpers and numeric metadata generated; no execution.")
