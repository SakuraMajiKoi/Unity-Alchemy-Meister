"""Generate pinned numeric metadata and selected public floor/arena helpers."""
from pathlib import Path
import argparse
import hashlib
import json


root = Path.cwd().resolve()
art = root / "Tools/Artifacts/CombatC3Animated"
parser = argparse.ArgumentParser()
parser.add_argument("--output-directory", required=True)
output = (root / parser.parse_args().output_directory).resolve()
artifacts = (root / "Tools/Artifacts").resolve()
assert output.is_relative_to(artifacts), "output must stay under Tools/Artifacts"


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def verify_refs(refs):
    for ref in refs:
        relative = ref["path"].replace("\\", "/")
        path = root / relative
        assert path.is_file() and sha(path) == ref["sha256"].upper(), relative


manifests = [
    ("NativeBook407Acceptance.json", "PASS_SCOPED_HUFFMAN_ENTRY_ORACLE"),
    ("NativeFloor401Acceptance.json", "PASS_SCOPED_FLOOR_POINT_LINE_ORACLE"),
    ("NativeArena413Acceptance.json", "PASS_SCOPED_BLOCK_ARENA_ORACLE"),
]
for filename, expected in manifests:
    manifest = read_json(art / filename)
    assert manifest["status"] == expected
    verify_refs(manifest["sources"])

book_source = root / "Tools/Native/CodecOverlapOracle/codec_book_oracle.cpp"
arena_source = root / "Tools/Native/CodecOverlapOracle/codec_arena_oracle.cpp"
floor_source = root / "Tools/Native/CodecOverlapOracle/codec_floor_oracle.cpp"
for filename, source in [
    ("NativeBook407Acceptance.json", book_source),
    ("NativeArena413Acceptance.json", arena_source),
    ("NativeFloor401Acceptance.json", floor_source),
]:
    manifest = read_json(art / filename)
    ref = next(r for r in manifest["sources"]
               if r["path"].replace("\\", "/") == source.relative_to(root).as_posix())
    assert sha(source) == ref["sha256"].upper()

audit_path = art / "NativeFloorInverse414FragmentAudit/audit.json"
audit = read_json(audit_path)
assert audit["status"] == "PASS_STATIC_FLOOR1_INVERSE_AUDIT"
assert audit["originalSha256"] == "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
assert audit["instructionCount"] == 337
assert len(audit["calls"]) == 11 and len(audit["reads"]) == 5
verify_refs(audit["evidence"])

public_root = art / "NativeCodec381Sources/vorbis"
public_identity = read_json(public_root.parent / "identity.json")
assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
public_files = {ref["path"].replace("\\", "/"): ref
                for ref in public_identity["files"]}
block_path = root / "Tools/Artifacts/CombatC3Animated/NativeCodec381Sources/vorbis/lib/block.c"
copying_path = public_root / "COPYING"
block_ref = public_files[block_path.relative_to(root).as_posix()]
copying_ref = public_files[copying_path.relative_to(root).as_posix()]
assert block_ref["sha256"].upper() == "5A9C04A4AB79608A44A75C6D122A5315A4D24BE98CF737F0C64C1628AB95B64E"
assert copying_ref["sha256"].upper() == "85ECC32FD3E0BA175D476A738BE0C1806A3F9B46353B2244553F6D3644522633"
assert sha(block_path) == block_ref["sha256"].upper()
assert sha(copying_path) == copying_ref["sha256"].upper()


def prefix_before_main(path):
    text = path.read_text(encoding="utf-8-sig")
    marker = "int wmain("
    assert text.count(marker) == 1
    return text.split(marker, 1)[0]


book_prefix = prefix_before_main(book_source)
arena_text = arena_source.read_text(encoding="utf-8-sig")
arena_marker = 'extern "C" void* owned_public_arena_allocate'
assert arena_text.count(arena_marker) == 1 and arena_text.count("int wmain(") == 1
arena_prefix = arena_text[arena_text.index(arena_marker):arena_text.index("int wmain(")]

floor_text = floor_source.read_text(encoding="utf-8-sig")
floor_marker = "struct FloorCode {"
assert floor_text.count(floor_marker) == 1 and floor_text.count("int wmain(") == 1
floor_prefix = floor_text[floor_text.index(floor_marker):floor_text.index("int wmain(")]


def extract_definition(text, marker):
    assert text.count(marker) == 1, marker
    start = text.index(marker)
    brace = start + len(marker) - 1 if marker.endswith("{") else text.index("{", start + len(marker))
    depth = 0
    state = "code"
    escaped = False
    i = brace
    while i < len(text):
        char = text[i]
        next_char = text[i + 1] if i + 1 < len(text) else ""
        if state == "line_comment":
            if char == "\n":
                state = "code"
        elif state == "block_comment":
            if char == "*" and next_char == "/":
                state = "code"
                i += 1
        elif state in ("string", "char"):
            if escaped:
                escaped = False
            elif char == "\\":
                escaped = True
            elif (state == "string" and char == '"') or (state == "char" and char == "'"):
                state = "code"
        elif char == "/" and next_char == "/":
            state = "line_comment"
            i += 1
        elif char == "/" and next_char == "*":
            state = "block_comment"
            i += 1
        elif char == '"':
            state = "string"
        elif char == "'":
            state = "char"
        elif char == "{":
            depth += 1
        elif char == "}":
            depth -= 1
            if depth == 0:
                return text[start:i + 1]
            assert depth > 0
        i += 1
    raise AssertionError(f"unterminated function definition: {marker}")


block_text = block_path.read_bytes().decode("utf-8")
license_end = block_text.index("*/") + 2
license_comment = block_text[:license_end]
assert "IN 'COPYING'" in license_comment and "COPYRIGHT 1994-2002" in license_comment
alignment_start = block_text.index("#ifndef WORD_ALIGN")
alignment_end = block_text.index("#endif", alignment_start) + len("#endif")
alignment_definition = block_text[alignment_start:alignment_end]
assert alignment_definition == "#ifndef WORD_ALIGN\n#define WORD_ALIGN 8\n#endif"
allocation = extract_definition(
    block_text, "void *_vorbis_block_alloc(vorbis_block *vb,long bytes)")
ripcord = extract_definition(
    block_text, "void _vorbis_block_ripcord(vorbis_block *vb){")

output.mkdir(parents=True, exist_ok=True)
combined_path = output / "floor_inverse415_helpers.h"
metadata_path = output / "floor_inverse_audit415.h"
selected_path = output / "floor_inverse415_arena_selected.h"
for path in (combined_path, metadata_path, selected_path):
    assert not path.exists(), f"refusing to overwrite {path}"

combined = (
    "#ifndef OWNED_FLOOR_INVERSE415_HELPERS_H\n"
    "#define OWNED_FLOOR_INVERSE415_HELPERS_H\n"
    "#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + book_prefix
    + '\n#include "arena_audit413.h"\n'
    + '#include "floor_audit401.h"\n'
    + '#include "floor_inverse_fixture.h"\n\n'
    + arena_prefix
    + "\n"
    + floor_prefix
    + "\n#endif\n"
)
combined_path.write_text(combined, encoding="utf-8")

rows = [
    "// Numeric relocation metadata only; no original instruction bytes or LUT payload.",
    "struct FloorInverseSpan { unsigned start; size_t raw,length; const char* hash; };",
    "static const FloorInverseSpan FloorInverseSpans[] = {",
]
for span in audit["spans"]:
    rows.append(f'{{{span["start"]}u,{span["rawOffset"]}u,{span["length"]}u,"{span["sha256"]}"}},')
rows += [
    "};",
    "struct FloorInverseCall { unsigned instruction,target; size_t displacement; };",
    "static const FloorInverseCall FloorInverseCalls[] = {",
]
for call in audit["calls"]:
    rows.append(f'{{{call["instruction"]}u,{call["target"]}u,{call["displacementOffset"]}u}},')
rows += [
    "};",
    "struct FloorInverseRead { unsigned instruction; size_t displacement; };",
    "static const FloorInverseRead FloorInverseReads[] = {",
]
for read in audit["reads"]:
    rows.append(f'{{{read["instruction"]}u,{read["displacementOffset"]}u}},')
rows += ["};", ""]
metadata_path.write_text("\n".join(rows), encoding="utf-8")

selected = (
    "/* Selected public BSD libvorbis definitions extracted from\n"
    " * Tools/Artifacts/CombatC3Animated/NativeCodec381Sources/vorbis/lib/block.c.\n"
    " * License and copyright terms are retained below; see vorbis/COPYING. */\n"
    + license_comment
    + "\n\n"
    + alignment_definition
    + "\n\n"
    + allocation
    + "\n\n"
    + ripcord
    + "\n"
)
selected_path.write_text(selected, encoding="utf-8")
print("PASS: pinned helper prefixes, numeric floor metadata, and selected public arena functions generated; no execution.")
