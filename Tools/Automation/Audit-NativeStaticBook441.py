"""Static raw-PE/Capstone audit of native staticbook_unpack; never runs age.exe."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct

import capstone
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
FUNCTION = 0x550D60
SPANS = [(0x550D60, 0x550EAC), (0x550EB0, 0x550FAA)]
EXPECTED_INSTRUCTIONS = 218
EXPECTED_CALLS = {
    0x550D6F: 0x556A50,
    0x550D81: 0x56EA10,
    0x550D97: 0x56EA10,
    0x550DA1: 0x56EA10,
    0x550DB8: 0x56EA10,
    0x550DCF: 0x56EA10,
    0x550DE0: 0x55C713,
    0x550DFC: 0x548CA0,
    0x550E03: 0x56EA10,
    0x550E4A: 0x55C713,
    0x550E55: 0x56EA10,
    0x550E6B: 0x56EA10,
    0x550E7A: 0x56EA10,
    0x550EB3: 0x56EA10,
    0x550ED4: 0x56EA10,
    0x550EF4: 0x56EA10,
    0x550EFF: 0x56EA10,
    0x550F0A: 0x56EA10,
    0x550F16: 0x56EA10,
    0x550F35: 0x548EB0,
    0x550F4A: 0x55C713,
    0x550F65: 0x56EA10,
    0x550F90: 0x549360,
}
EXPECTED_CALLS_BY_KIND = {
    "memset": {0x550D6F: 0x556A50},
    "bitread": {
        0x550D81: 0x56EA10, 0x550D97: 0x56EA10, 0x550DA1: 0x56EA10,
        0x550DB8: 0x56EA10, 0x550DCF: 0x56EA10, 0x550E03: 0x56EA10,
        0x550E55: 0x56EA10, 0x550E6B: 0x56EA10, 0x550E7A: 0x56EA10,
        0x550EB3: 0x56EA10, 0x550ED4: 0x56EA10, 0x550EF4: 0x56EA10,
        0x550EFF: 0x56EA10, 0x550F0A: 0x56EA10, 0x550F16: 0x56EA10,
        0x550F65: 0x56EA10,
    },
    "malloc": {0x550DE0: 0x55C713, 0x550E4A: 0x55C713, 0x550F4A: 0x55C713},
    "ilog": {0x550DFC: 0x548CA0},
    "maptype1_quantvals": {0x550F35: 0x548EB0},
    "staticbook_clear": {0x550F90: 0x549360},
}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JB": "JC", "JAE": "JNC"}
ALLOWED_OPS = set("ADD CALL CMP DEC IMUL INC JA JAE JB JE JG JGE JL JLE JMP JNE JNZ JZ LEA MOV OR POP PUSH RET SUB TEST XOR".split())
STATICBOOK_FIELDS = {
    0x00: "dim", 0x04: "entries", 0x08: "lengthlist pointer", 0x0C: "maptype",
    0x10: "q_min", 0x14: "q_delta", 0x18: "q_quant", 0x1C: "q_sequencep",
    0x20: "quantlist pointer", 0x24: "nearest_tree pointer", 0x28: "thresh_tree pointer",
    0x2C: "pigeon_tree pointer", 0x30: "allocedp",
}


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


def ranges_from(text):
    head = text.split("DISASSEMBLY", 1)[0]
    return [(int(a, 16), int(b, 16)) for a, b in
            re.findall(r"\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]", head)]


def ghidra_insns(text):
    body = text.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0]
    return {int(address, 16): (mnemonic.upper(), operands.strip()) for address, mnemonic, operands in
            re.findall(r"^([0-9a-fA-F]{8})[ \t]+([A-Za-z0-9]+)[ \t]*(.*)$", body, re.M)}


def operand_direction(ins, operand_index):
    op = ins.mnemonic.upper()
    if op == "LEA":
        return "address-only"
    if op in {"MOV", "MOVZX", "MOVSX"}:
        return "write" if operand_index == 0 else "read"
    if op in {"CMP", "TEST", "IMUL"}:
        return "read"
    if op in {"ADD", "SUB", "OR", "AND", "XOR", "INC", "DEC", "NEG", "NOT"}:
        return "read/write" if operand_index == 0 else "read"
    raise AssertionError((hex(ins.address), op, ins.op_str))


def classify_memory(ins, operand, operand_index):
    mem = operand.mem
    base = ins.reg_name(mem.base) if mem.base else ""
    index = ins.reg_name(mem.index) if mem.index else ""
    disp = mem.disp
    scale = mem.scale
    direction = operand_direction(ins, operand_index)
    assert not mem.segment, (hex(ins.address), "segment override")
    assert operand.size in (1, 2, 4), (hex(ins.address), operand.size)
    if direction == "address-only":
        assert ins.mnemonic.upper() == "LEA"
        assert base in {"", "eax", "ecx", "edx", "edi"} and index in {"", "eax", "ecx", "edx", "edi"}
        assert scale in (1, 2, 4, 8)
        return {"base": base, "index": index, "displacement": disp, "scale": scale,
                "operandSize": operand.size, "architecturalDirection": direction,
                "capstoneAccess": operand.access, "semantics": "effective-address arithmetic; no memory access"}

    assert base in {"ebp", "esi", "eax", "ecx", "edx", "edi"}, (hex(ins.address), base, index)
    if base == "ebp":
        assert not index and scale == 1 and disp in {-4, 8, 12}, (hex(ins.address), disp)
        semantics = {
            -4: "saved ordered-run count/byte-size local",
            8: "bitreader argument pointer",
            12: "staticbook argument slot, then ordered-length cursor/local",
        }[disp]
        bounds = "fixed caller argument slot or 4-byte stack local"
    elif base == "esi":
        assert not index and scale == 1 and disp in STATICBOOK_FIELDS and disp + operand.size <= 0x34
        semantics = "staticbook52 field: " + STATICBOOK_FIELDS[disp]
        bounds = "field within the 0x34-byte object zeroed at entry"
    else:
        assert index in {"", "ecx", "edi"} and scale in (1, 4)
        assert disp in {-4, 0}, (hex(ins.address), disp)
        if not index:
            semantics = "register-derived lengthlist or quantlist pointer"
            bounds = "allocation size is entries*4 or quant-count*4 on successful supported path"
        else:
            semantics = "indexed lengthlist/quantlist access"
            bounds = "loop count is clamped to entries; final quant sentinel reads final allocated dword"
    return {"base": base, "index": index, "displacement": disp, "scale": scale,
            "operandSize": operand.size, "architecturalDirection": direction,
            "capstoneAccess": operand.access, "semantics": semantics, "bounds": bounds}


def extract_function(text, signature):
    start = text.index(signature)
    brace = text.index("{", start)
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == "{":
            depth += 1
        elif text[i] == "}":
            depth -= 1
            if depth == 0:
                return text[start:i + 1]
    raise AssertionError("unterminated public function")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
    output = (ROOT / parser.parse_args().output).resolve()
    assert output.is_relative_to((ROOT / "Tools/Artifacts").resolve()) and not output.exists()

    original = ROOT / "Original Translated Game/age.exe"
    image = original.read_bytes()
    assert sha(image) == SHA
    pe = struct.unpack_from("<I", image, 0x3C)[0]
    assert image[pe:pe + 4] == b"PE\0\0" and struct.unpack_from("<H", image, pe + 4)[0] == 0x14C
    optional = pe + 24
    assert struct.unpack_from("<H", image, optional)[0] == 0x10B
    image_base = struct.unpack_from("<I", image, optional + 28)[0]
    assert image_base == 0x400000
    section_table = optional + struct.unpack_from("<H", image, pe + 20)[0]
    sections = []
    for i in range(struct.unpack_from("<H", image, pe + 6)[0]):
        row = section_table + i * 40
        name = image[row:row + 8].split(b"\0", 1)[0].decode("ascii", "replace")
        virtual_size, va, raw_size, raw = struct.unpack_from("<IIII", image, row + 8)
        characteristics = struct.unpack_from("<I", image, row + 36)[0]
        sections.append({"name": name, "va": image_base + va, "vsize": virtual_size,
                         "rawSize": raw_size, "raw": raw, "characteristics": characteristics})

    def locate(va, size):
        found = []
        for section in sections:
            extent = min(section["vsize"], section["rawSize"])
            if section["va"] <= va and va + size <= section["va"] + extent:
                found.append((section, section["raw"] + va - section["va"]))
        assert len(found) == 1, (hex(va), size, len(found))
        return found[0]

    listing = ART / "NativeBookHeader441/function-00550D60.txt"
    identity_path = ART / "NativeBookHeader441/identity.json"
    identity = json.loads(identity_path.read_text(encoding="utf-8-sig"))
    assert identity["status"] == "PASS_STATIC_EXPORT" and identity["originalSha256"] == SHA
    assert identity["addresses"] == ["00550D60"]
    listed_ref = next(ref for ref in identity["files"] if Path(ref["path"]).name.lower() == listing.name.lower())
    assert sha(listing.read_bytes()) == listed_ref["sha256"].upper()
    text = listing.read_text(encoding="utf-8-sig")
    assert ranges_from(text) == SPANS
    gh = ghidra_insns(text)

    raw_image_offset = []
    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    spans, instructions, calls, branches, memories, address_records = [], [], [], [], [], []
    all_addresses = set()
    histogram = {}
    evidence = [pin(original), pin(identity_path), pin(listing)]
    total = 0
    for start, end in SPANS:
        section, raw = locate(start, end - start + 1)
        assert section["characteristics"] & 0x20000000
        code = image[raw:raw + end - start + 1]
        decoded = list(decoder.disasm(code, start))
        assert sum(ins.size for ins in decoded) == len(code)
        local_addresses = {ins.address for ins in decoded}
        assert len(local_addresses) == len(decoded)
        assert not (all_addresses & local_addresses), "native spans overlap"
        all_addresses |= local_addresses
        spans.append({"start": start, "end": end, "rawOffset": raw, "length": len(code),
                      "sha256": sha(code), "instructionCount": len(decoded)})
        raw_image_offset.append((start, raw))
        for ins in decoded:
            address = ins.address
            assert address in gh, (hex(address), "missing Ghidra row")
            op = ins.mnemonic.upper()
            gh_op, gh_args = gh[address]
            assert ALIASES.get(op, op) == ALIASES.get(gh_op, gh_op), (hex(address), op, gh_op)
            assert op in ALLOWED_OPS, (hex(address), op)
            histogram[op] = histogram.get(op, 0) + 1
            total += 1
            row = {"address": address, "rawOffset": raw + address - start,
                   "mnemonic": op,
                   "operands": ins.op_str, "ghidraOperands": gh_args}
            instructions.append(row)
            address_records.append(address)

            if op == "CALL":
                assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM, (hex(address), "indirect call")
                target = ins.operands[0].imm & 0xFFFFFFFF
                assert EXPECTED_CALLS.get(address) == target and int(gh_args, 16) == target, (hex(address), hex(target))
                assert ins.imm_size == 4
                call_kind = next(name for name, rows in EXPECTED_CALLS_BY_KIND.items() if rows.get(address) == target)
                calls.append({"instruction": address, "target": target, "displacementOffset": ins.imm_offset,
                              "kind": call_kind, "classification": "pinned direct helper; no helper execution in this audit"})
            elif op.startswith("J"):
                assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                target = ins.operands[0].imm & 0xFFFFFFFF
                assert int(gh_args, 16) == target
                branches.append({"instruction": address, "target": target, "mnemonic": op})

            for operand_index, operand in enumerate(ins.operands):
                if operand.type != X86_OP_MEM:
                    continue
                semantics = classify_memory(ins, operand, operand_index)
                assert semantics["base"] or semantics["index"] or semantics["architecturalDirection"] == "address-only"
                if not semantics["base"] and not semantics["index"]:
                    raise AssertionError((hex(address), "absolute/global operand is not expected"))
                semantics.update({"instruction": address, "operandIndex": operand_index,
                                  "operandText": ins.op_str})
                memories.append(semantics)

    assert total == EXPECTED_INSTRUCTIONS, total
    assert set(gh) == all_addresses, "Ghidra row coverage mismatch"
    assert {call["instruction"]: call["target"] for call in calls} == EXPECTED_CALLS
    assert len(calls) == 23
    assert len(branches) == 31
    assert all(branch["target"] in all_addresses for branch in branches)
    assert len(memories) == 51
    assert not any(not memory["base"] and not memory["index"] for memory in memories)
    assert len(set(address_records)) == EXPECTED_INSTRUCTIONS

    # Pin supporting decoder helper evidence and acceptance scopes.
    frozen = []
    for name, status in (
        ("NativePacket404Acceptance.json", "PASS_SCOPED_PACKET_INTEGER_ORACLE"),
        ("NativeBookSetup432Acceptance.json", "PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE"),
        ("NativeBookPower438Acceptance.json", "PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE"),
    ):
        path = ART / name
        manifest = json.loads(path.read_text(encoding="utf-8-sig"))
        assert manifest["status"] == status, (name, manifest.get("status"))
        for section in ("sources", "static", "reports", "regressions", "dependencies"):
            for ref in manifest.get(section, []):
                target = ROOT / ref["path"].replace("\\", "/")
                assert target.is_file() and sha(target.read_bytes()) == ref["sha256"].upper(), (name, ref["path"])
        frozen.append({"path": pin(path)["path"], "sha256": pin(path)["sha256"],
                       "status": status, "scope": manifest.get("scope", "")})
        evidence.append(pin(path))

    public = ART / "NativeCodec381Sources"
    public_identity_path = public / "identity.json"
    public_identity = json.loads(public_identity_path.read_text(encoding="utf-8-sig"))
    assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    public_refs = {ref["path"]: ref for ref in public_identity["files"]}
    public_paths = [public / "vorbis/lib/codebook.c", public / "vorbis/lib/codebook.h", public / "vorbis/COPYING"]
    for path in public_paths:
        relative = path.relative_to(ROOT).as_posix()
        assert relative in public_refs and sha(path.read_bytes()) == public_refs[relative]["sha256"].upper()
        evidence.append(pin(path))
    evidence.append(pin(public_identity_path))
    codebook_text = (public / "vorbis/lib/codebook.c").read_text(encoding="utf-8-sig")
    codebook_header = (public / "vorbis/lib/codebook.h").read_text(encoding="utf-8-sig")
    unpack = extract_function(codebook_text, "int vorbis_staticbook_unpack(")
    for fact in (
        "memset(s,0,sizeof(*s));", "s->allocedp=1;", "oggpack_read(opb,24)",
        "oggpack_read(opb,16)", "oggpack_read(opb,24)", "oggpack_read(opb,1)",
        "oggpack_read(opb,5)+1", "_ilog(s->entries-i)", "s->lengthlist[i]=length",
        "case 1: case 2:", "_book_maptype1_quantvals(s)", "s->entries*s->dim",
        "_ogg_malloc(sizeof(*s->quantlist)*quantvals)", "vorbis_staticbook_clear(s)",
    ):
        assert fact in unpack, f"pinned public unpack contract missing: {fact}"
    for fact in ("long   dim;", "long   entries;", "long  *lengthlist;", "int    maptype;",
                 "long     *quantlist;", "int allocedp;"):
        assert fact in codebook_header, f"pinned public static_codebook declaration missing: {fact}"

    result = {
        "status": "PASS_STATIC_NATIVE_STATICBOOK_AUDIT",
        "originalSha256": SHA,
        "spans": spans,
        "instructionCount": total,
        "mnemonicCounts": histogram,
        "directCalls": calls,
        "branchTargets": branches,
        "globalOperands": [],
        "memoryOperands": memories,
        "staticbookLayout": {"size": 0x34, "fields": {f"0x{offset:02X}": name for offset, name in STATICBOOK_FIELDS.items()},
                             "provenance": "public1.0 codebook.h fields and native 00550D60 offsets; x86 staticbook52 only"},
        "orderedRunContract": {
            "lengthCursorStackOffset": "+0xC (overwrites the incoming staticbook argument slot after bitread(5)+1)",
            "remainingCount": "548CA0(unsigned entries-index) supplies the width; each count is checked for -1 before writes",
            "overshoot": "inner loop checks index<entries before each store, then advances to the next run; do not remove native clamp",
        },
        "errorRoutes": {
            "earlyDirectReturn": {"branch": 0x550DC6, "target": 0x550F98,
                                  "meaning": "unsupported ordering value takes -1 return path without staticbook clear"},
            "cleanupReturn": {"target": 0x550F8F, "clearCall": 0x550F90, "clearTarget": 0x549360,
                              "meaning": "most EOF/malformed-map/quant-sentinel failures clear the staticbook before returning -1"},
            "scope": "Static control-flow distinction only; allocator-failure behavior and exact bitreader partial-read mutation are not executed here.",
        },
        "frozenEvidence": frozen,
        "evidence": evidence,
        "requiredDomain": (
            "Static disassembly audit only. Entry is an x86 cdecl-shaped pair with bitreader at [EBP+8] and staticbook52 at "
            "[EBP+0xC]; that latter slot is later reused as the ordered-length cursor. Staticbook is zeroed for 0x34 bytes, then "
            "filled with dim/entries/lengthlist/maptype/q_* and quantlist fields. Dynamic arrays are malloc-backed entries*4 or "
            "quantvals*4; register-derived indexed accesses must stay within those allocated domains on valid input. Ordered runs "
            "retain the native index<entries clamp. Preserve the direct invalid-ordering return versus cleanup failures. No absolute "
            "global operands occur in these spans. Requires valid bounded bitreader reads, positive supported entry/dimension ranges, "
            "supported maptypes 0..2, bounded quantvals, successful owned allocation, pinned native helper ABI/behavior, and explicit "
            "failure traps; raw listing alone does not prove malformed-input safety, allocator behavior, or complete header/setup parsing."
        ),
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_STATICBOOK_AUDIT:{total} instructions; {len(calls)} direct calls; {len(memories)} memory/address operands; no execution")


if __name__ == "__main__":
    main()
