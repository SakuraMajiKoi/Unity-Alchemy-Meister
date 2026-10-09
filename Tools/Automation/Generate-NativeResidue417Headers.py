"""Generate pinned owned residue helpers and numeric relocation metadata."""
from pathlib import Path
import argparse
import hashlib
import json


root = Path.cwd().resolve()
art = root / "Tools/Artifacts/CombatC3Animated"
parser = argparse.ArgumentParser()
parser.add_argument("--output-directory", required=True)
output = (root / parser.parse_args().output_directory).resolve()
assert output.is_relative_to((root / "Tools/Artifacts").resolve()), "output must stay under Tools/Artifacts"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def verify_refs(refs, label):
    for ref in refs:
        relative = ref["path"].replace("\\", "/")
        path = root / relative
        assert path.is_file() and sha(path) == ref["sha256"].upper(), f"{label}: {relative}"


manifests = [
    ("NativeBook407Acceptance.json", "PASS_SCOPED_HUFFMAN_ENTRY_ORACLE"),
    ("NativeVectors409Acceptance.json", "PASS_SCOPED_CODEBOOK_VECTOR_ORACLE"),
    ("NativeStrided411Acceptance.json", "PASS_SCOPED_STRIDED_STACK_ORACLE"),
    ("NativeArena413Acceptance.json", "PASS_SCOPED_BLOCK_ARENA_ORACLE"),
    ("NativeFloorInverse415Acceptance.json", "PASS_SCOPED_FLOOR1_INVERSE_ORACLE"),
]
loaded = {}
for filename, expected in manifests:
    manifest = read_json(art / filename)
    assert manifest["status"] == expected, filename
    verify_refs(manifest["sources"], filename)
    if "static" in manifest:
        verify_refs(manifest["static"], filename + " static")
    loaded[filename] = manifest

residue_evidence_path = art / "NativeResidue416Evidence.json"
residue_evidence = read_json(residue_evidence_path)
assert residue_evidence["status"] == "PASS_STATIC_RESIDUE_INVERSE_AUDIT"
verify_refs(residue_evidence["sources"], "NativeResidue416Evidence sources")
verify_refs(residue_evidence["static"], "NativeResidue416Evidence static")
residue_audit_path = art / "NativeResidue416ReviewedAudit/audit.json"
audit = read_json(residue_audit_path)
assert audit["status"] == "PASS_STATIC_RESIDUE_INVERSE_AUDIT"
assert audit["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert audit["instructionCount"] == 383
assert len(audit["calls"]) == 9
assert len(audit["embeddedCallbacks"]) == 2
assert len(audit["indirectCalls"]) == 1
assert len(audit["reads"]) == 1
verify_refs(audit["evidence"], "NativeResidue416ReviewedAudit evidence")

floor_source = root / "Tools/Native/CodecOverlapOracle/codec_floor_inverse_oracle.cpp"
vector_source = root / "Tools/Native/CodecOverlapOracle/codec_vectors_oracle.cpp"
strided_source = root / "Tools/Native/CodecOverlapOracle/codec_strided_oracle.cpp"
for filename, source in [
    ("NativeFloorInverse415Acceptance.json", floor_source),
    ("NativeVectors409Acceptance.json", vector_source),
    ("NativeStrided411Acceptance.json", strided_source),
]:
    manifest = loaded[filename]
    relative = source.relative_to(root).as_posix()
    ref = next(r for r in manifest["sources"] if r["path"].replace("\\", "/") == relative)
    assert sha(source) == ref["sha256"].upper(), relative

fixture_header = root / "Tools/Native/CodecOverlapOracle/residue_inverse_fixture.h"
fixture_source = root / "Tools/Native/CodecOverlapOracle/public_residue_inverse_fixture.c"
assert fixture_header.is_file() and fixture_source.is_file()

floor_text = floor_source.read_text(encoding="utf-8-sig")
floor_marker = "int wmain("
assert floor_text.count(floor_marker) == 1
common_prefix = floor_text.split(floor_marker, 1)[0]

vector_text = vector_source.read_text(encoding="utf-8-sig")
vector_start_marker = "struct VectorCode {"
vector_end_marker = "static constexpr int Samples=128;"
assert vector_text.count(vector_start_marker) == 1 and vector_text.count(vector_end_marker) == 1
vector_start = vector_text.index(vector_start_marker)
vector_end = vector_text.index(vector_end_marker, vector_start)
assert vector_start < vector_end
vector_definition = vector_text[vector_start:vector_end]

strided_text = strided_source.read_text(encoding="utf-8-sig")
strided_start_marker = "#include <malloc.h>"
strided_end_marker = "static long independent_strided"
assert strided_text.count(strided_start_marker) == 1 and strided_text.count(strided_end_marker) == 1
strided_start = strided_text.index(strided_start_marker)
strided_end = strided_text.index(strided_end_marker, strided_start)
assert strided_start < strided_end
strided_prefix = strided_text[strided_start:strided_end]

output.mkdir(parents=True, exist_ok=True)
helpers_path = output / "residue417_helpers.h"
metadata_path = output / "residue_audit417.h"
for path in (helpers_path, metadata_path):
    assert not path.exists(), f"refusing to overwrite {path}"

helpers = (
    "#ifndef OWNED_RESIDUE417_HELPERS_H\n"
    "#define OWNED_RESIDUE417_HELPERS_H\n"
    "#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + common_prefix
    + '\n#include "residue_inverse_fixture.h"\n'
    + '#include "vector_audit409.h"\n'
    + '#include "strided_audit411.h"\n\n'
    + vector_definition
    + "\n"
    + strided_prefix
    + "\n#endif\n"
)
helpers_path.write_text(helpers, encoding="utf-8")

rows = [
    "// Numeric relocation metadata only; no original instruction bytes or cookie payload.",
    "struct ResidueSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const ResidueSpan ResidueSpans[] = {",
]
for span in audit["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += [
    "};",
    "struct ResidueCall { unsigned instruction,target; size_t displacement; };",
    "static const ResidueCall ResidueCalls[] = {",
]
for call in audit["calls"]:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += [
    "};",
    "struct ResidueCallback { unsigned instruction,target; size_t displacement; };",
    "static const ResidueCallback ResidueCallbacks[] = {",
]
for callback in audit["embeddedCallbacks"]:
    rows.append(f'{{{callback["instruction"]}u,{callback["target"]}u,{callback["displacementOffset"]}u}},')
rows += [
    "};",
    "struct ResidueRead { unsigned instruction,address; size_t displacement; };",
    "static const ResidueRead ResidueReads[] = {",
]
for read in audit["reads"]:
    rows.append(f'{{{read["instruction"]}u,{read["address"]}u,{read["displacementOffset"]}u}},')
rows += [
    "};",
    "struct ResidueIndirectCall { unsigned instruction; size_t stackArgumentOffset; unsigned target0,target1; };",
    "static const ResidueIndirectCall ResidueIndirectCalls[] = {",
]
for call in audit["indirectCalls"]:
    targets = call["allowedTargets"]
    assert len(targets) == 2
    rows.append(f'{{{call["instruction"]}u,{call["stackArgumentOffset"]}u,{targets[0]}u,{targets[1]}u}},')
cookie = audit["snapshot"]
rows += [
    "};",
    f'static const size_t ResidueCookieRaw={cookie["rawOffset"]}u;',
    f'static const size_t ResidueCookieLength={cookie["length"]}u;',
    f'static const char* ResidueCookieHash="{cookie["sha256"]}";',
    "",
]
metadata_path.write_text("\n".join(rows), encoding="utf-8")
print("PASS: pinned common/vector/strided helpers and numeric residue metadata generated; no execution.")
