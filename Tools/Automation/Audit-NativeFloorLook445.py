"""Static raw-PE/Capstone audit of native floor1 look construction; no execution."""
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
FUNCTIONS = [
    (0x5546B0, "NativeCodecLook444", 173),
    (0x554690, "NativeFloorLook444Leaves", 11),
    (0x554290, "NativeFloorLook444Leaves", 16),
]
SPANS = {
    0x5546B0: [(0x5546B0, 0x554708), (0x554710, 0x5547BC),
               (0x5547C0, 0x5547D8), (0x5547E0, 0x5548E8)],
    0x554690: [(0x554690, 0x5546A4)],
    0x554290: [(0x554290, 0x5542B3)],
}
CALLS = {
    0x5546C7: 0x55CA45,
    0x55477E: 0x55BF30,
    0x5542A3: 0x556A50,
    0x5542A9: 0x55B5EB,
}
COMPARATOR_PUSH = {"instruction": 0x55476F, "address": 0x554690}
JUMP_TABLE = {"instruction": 0x554808, "address": 0x5548EC,
              "targets": [0x55480F, 0x55481B, 0x554827, 0x554833]}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JB": "JC", "JAE": "JNC"}
ALLOWED_OPS = set("ADD CALL CMP DEC INC IMUL JA JAE JB JE JG JGE JL JLE JMP JNE JNZ JZ LEA MOV POP PUSH RET SAR SHR SUB TEST XOR".split())
INFO_FIELDS = {
    0x000: "partitions", 0x004: "partitionclass[0]", 0x080: "class_dim[0]",
    0x0C0: "class_subs[0]", 0x100: "class_book[0]", 0x140: "class_subbook[0][0]",
    0x340: "mult", 0x344: "postlist[0]", 0x348: "postlist[1]", 0x45C: "n",
}
LOOK_FIELDS = {
    0x000: "sorted_index[0]", 0x104: "forward_index[0]", 0x208: "reverse_index[0]",
    0x30C: "hineighbor[0]", 0x408: "loneighbor[0]", 0x504: "posts",
    0x508: "n", 0x50C: "quant_q", 0x510: "vi",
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


def direction(ins, operand_index):
    op = ins.mnemonic.upper()
    if op == "LEA":
        return "address-only"
    if op in {"MOV", "MOVZX", "MOVSX"}:
        return "write" if operand_index == 0 else "read"
    if op in {"CMP", "TEST", "IMUL"}:
        return "read"
    if op in {"ADD", "SUB", "INC", "DEC", "NEG", "NOT", "AND", "OR", "XOR"}:
        return "read/write" if operand_index == 0 else "read"
    if op == "PUSH":
        return "read"
    raise AssertionError((hex(ins.address), op, ins.op_str))


def memory_semantics(entry, ins, operand, operand_index):
    mem = operand.mem
    base = ins.reg_name(mem.base) if mem.base else ""
    index = ins.reg_name(mem.index) if mem.index else ""
    disp = mem.disp
    scale = mem.scale
    op = ins.mnemonic.upper()
    access = "read" if op == "JMP" else direction(ins, operand_index)
    assert not mem.segment, (hex(ins.address), "segment override")
    assert operand.size in (1, 2, 4), (hex(ins.address), operand.size)

    if entry == 0x5546B0 and ins.address == JUMP_TABLE["instruction"]:
        assert op == "JMP" and not base and index == "eax" and disp == JUMP_TABLE["address"] and scale == 4
        return {"base": base, "index": index, "displacement": disp, "scale": scale,
                "operandSize": operand.size, "direction": "read", "capstoneAccess": operand.access,
                "kind": "single audited indirect jump-table read", "bounds": "EAX unsigned guard limits index to 0..3"}

    if access == "address-only":
        assert op == "LEA"
        assert base in {"", "eax", "ebx", "ecx", "edx", "edi", "ebp", "esp"}
        assert index in {"", "eax", "ebx", "ecx", "edx", "edi"}
        assert scale in (1, 2, 4, 8)
        return {"base": base, "index": index, "displacement": disp, "scale": scale,
                "operandSize": operand.size, "direction": access, "capstoneAccess": operand.access,
                "kind": "effective-address arithmetic; no memory access"}

    assert base in {"ebp", "ebx", "eax", "ecx", "edx", "edi", "esi"}, (hex(ins.address), base, index)
    if base == "ebp":
        if index:
            assert entry == 0x5546B0 and ins.address in {0x554760, 0x554792}
            assert index == "eax" and disp == -0x124 and scale == 4
            kind = "qsort pointer scratch array"
            bounds = "65 x86 pointer slots at EBP-0x124 through EBP-0x24; posts must be 0..65"
        else:
            assert scale == 1 and (disp >= 8 or -0x124 <= disp <= -4), (hex(ins.address), disp)
            if disp in (8, 12):
                kind = "cdecl argument/pointer slot"
                bounds = "fixed argument slot; caller owns pointed-to info/array extent"
            else:
                kind = "fixed stack local"
                bounds = "within 0x124-byte local frame and saved-register area"
    elif entry == 0x5546B0 and ins.address in {0x554710,0x55471A,0x5547A6,0x5547A8,0x5547C0,0x55486E,0x554893,0x5548C9,0x5548D2}:
        expected={0x554710:('eax',-4,'read'),0x55471A:('eax',0,'read'),0x5547A6:('ecx',0,'write'),0x5547A8:('ecx',4,'read/write'),0x5547C0:('ecx',0,'read'),0x55486E:('ecx',0,'read'),0x554893:('eax',0,'read'),0x5548C9:('eax',0xFC,'write'),0x5548D2:('eax',0,'write')}[ins.address]
        assert not index and scale==1 and (base,disp,access)==expected
        kind='cursor into source partition/post array or look index/neighbor array'
        bounds='Validated 31 partitions,65 posts,63 neighbors; cursor loops count and immutable unique fixture checks required'
    elif entry == 0x5546B0 and base in {"edx", "edi"}:
        if not index:
            assert disp in {0, 0x340, 0x348}
            kind = "vorbis_info_floor1 scalar field: " + INFO_FIELDS[disp]
        else:
            assert index in {"eax", "ebx", "ecx"} and scale == 4 and disp in {4, 0x80, 0x344}
            kind = "vorbis_info_floor1 indexed field"
        bounds = "partitions/classes/postlist require validated public floor1 setup; raw leaf has no range check"
    elif entry == 0x5546B0 and base == "ebx":
        assert disp in LOOK_FIELDS or (index and disp in {0, 0x104, 0x208, 0x30C, 0x408})
        if index:
            assert index in {"eax", "edx"} and scale == 4
            kind = "indexed vorbis_look_floor1 output array"
        else:
            kind = "vorbis_look_floor1 field: " + LOOK_FIELDS[disp]
        bounds = "calloc 0x520; three index arrays hold 65 ints and neighbor arrays hold 63 ints"
    elif entry == 0x554690 and base in {"eax", "ecx", "edx"}:
        assert not index and disp == 0 and scale == 1
        kind = "qsort comparator pointer-to-pointer pointee"
        bounds = "qsort supplies pointers into the 65-entry stack scratch array"
    elif entry == 0x554290 and base in {"ebp", "esi"}:
        assert (base == "ebp" and not index and disp == 8) or (base == "esi" and not index and disp == 0)
        kind = "free-look argument or null test"
        bounds = "one borrowed look pointer; null guard precedes clear/free calls"
    else:
        raise AssertionError((hex(ins.address), base, index, disp, scale, op))

    assert index == "" or scale in (1, 4)
    return {"base": base, "index": index, "displacement": disp, "scale": scale,
            "operandSize": operand.size, "direction": access, "capstoneAccess": operand.access,
            "kind": kind, "bounds": bounds}


def extract_braced(text, marker):
    start = text.index(marker)
    brace = text.index("{", start)
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == "{":
            depth += 1
        elif text[i] == "}":
            depth -= 1
            if depth == 0:
                return text[start:i + 1]
    raise AssertionError("unterminated public definition")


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

    evidence = [pin(original)]
    identity_paths = [ART / "NativeCodecLook444/identity.json", ART / "NativeFloorLook444Leaves/identity.json"]
    identities = []
    for identity_path in identity_paths:
        identity = json.loads(identity_path.read_text(encoding="utf-8-sig"))
        assert identity["status"] == "PASS_STATIC_EXPORT" and identity["originalSha256"] == SHA
        for ref in identity["files"]:
            path = identity_path.parent / Path(ref["path"]).name
            assert path.is_file() and sha(path.read_bytes()) == ref["sha256"].upper(), ref["path"]
        identities.append(identity)
        evidence.append(pin(identity_path))

    listing_paths = {
        0x5546B0: ART / "NativeCodecLook444/function-005546B0.txt",
        0x554690: ART / "NativeFloorLook444Leaves/function-00554690.txt",
        0x554290: ART / "NativeFloorLook444Leaves/function-00554290.txt",
    }
    identity_by_folder = {path.parent.name: identity for path, identity in zip(identity_paths, identities)}
    for entry, folder, expected_count in FUNCTIONS:
        assert f"{entry:08X}" in {address.upper() for address in identity_by_folder[folder]["addresses"]}
        listing = listing_paths[entry]
        identity = identity_by_folder[folder]
        export = next(ref for ref in identity["files"] if Path(ref["path"]).name.lower() == listing.name.lower())
        assert sha(listing.read_bytes()) == export["sha256"].upper()
        evidence.append(pin(listing))

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    instructions, calls, branches, indirect_branches, memories, spans = [], [], [], [], [], []
    all_addresses = set()
    address_to_entry = {}
    histogram = {}
    total = 0
    for entry, folder, expected_count in FUNCTIONS:
        listing = listing_paths[entry]
        text = listing.read_text(encoding="utf-8-sig")
        declared = ranges_from(text)
        assert declared == SPANS[entry]
        gh = ghidra_insns(text)
        local_addresses = set()
        local_count = 0
        for start, end in declared:
            section, raw = locate(start, end - start + 1)
            assert section["characteristics"] & 0x20000000
            code = image[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(code, start))
            assert sum(ins.size for ins in decoded) == len(code)
            spans.append({"entry": entry, "start": start, "end": end, "rawOffset": raw,
                          "length": len(code), "sha256": sha(code), "instructionCount": len(decoded)})
            for ins in decoded:
                address = ins.address
                assert address in gh, (hex(address), "missing Ghidra row")
                op = ins.mnemonic.upper()
                gh_op, gh_args = gh[address]
                assert ALIASES.get(op, op) == ALIASES.get(gh_op, gh_op), (hex(address), op, gh_op)
                assert op in ALLOWED_OPS, (hex(address), op)
                local_addresses.add(address)
                all_addresses.add(address)
                address_to_entry[address] = entry
                histogram[op] = histogram.get(op, 0) + 1
                total += 1
                local_count += 1
                instructions.append({"function": entry, "address": address, "rawOffset": raw + address - start,
                                     "mnemonic": op,
                                     "operands": ins.op_str, "ghidraOperands": gh_args})

                if op == "CALL":
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert CALLS.get(address) == target and int(gh_args, 16) == target, (hex(address), hex(target))
                    assert ins.imm_size == 4
                    calls.append({"function": entry, "instruction": address, "target": target,
                                  "displacementOffset": ins.imm_offset})
                elif op == "JMP" and ins.operands and ins.operands[0].type == X86_OP_MEM:
                    assert entry == 0x5546B0 and address == JUMP_TABLE["instruction"]
                    sem = memory_semantics(entry, ins, ins.operands[0], 0)
                    indirect_branches.append({"function": entry, "instruction": address,
                                              "tableAddress": sem["displacement"], "index": sem["index"],
                                              "scale": sem["scale"], "guardedTargets": JUMP_TABLE["targets"]})
                elif op.startswith("J"):
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert int(gh_args, 16) == target
                    branches.append({"function": entry, "instruction": address, "target": target, "mnemonic": op})

                if op == "PUSH" and ins.operands and ins.operands[0].type == X86_OP_IMM:
                    immediate = ins.operands[0].imm & 0xFFFFFFFF
                    if entry == 0x5546B0 and address == COMPARATOR_PUSH["instruction"]:
                        assert immediate == COMPARATOR_PUSH["address"] and int(gh_args, 16) == immediate
                        instructions[-1]["embeddedAddress"] = {"address": immediate,
                            "displacementOffset": ins.imm_offset, "semantics": "qsort comparator pointer"}

                for operand_index, operand in enumerate(ins.operands):
                    if operand.type != X86_OP_MEM:
                        continue
                    sem = memory_semantics(entry, ins, operand, operand_index)
                    sem.update({"function": entry, "instruction": address,
                                "operandIndex": operand_index, "operandText": ins.op_str})
                    memories.append(sem)

        assert local_count == expected_count, (hex(entry), local_count, expected_count)
        assert local_addresses == set(gh), (hex(entry), "Ghidra address coverage mismatch")

    assert total == 200
    assert {call["instruction"]: call["target"] for call in calls} == CALLS
    assert len(calls) == 4
    assert len(branches) == 27 and all(branch["target"] in all_addresses for branch in branches)
    assert len(indirect_branches) == 1
    assert len(memories) == 83
    assert len([m for m in memories if m.get("kind") == "single audited indirect jump-table read"]) == 1
    embedded = next(ins for ins in instructions if ins["address"] == COMPARATOR_PUSH["instruction"])
    assert embedded.get("embeddedAddress", {}).get("address") == COMPARATOR_PUSH["address"]
    qsort = next(call for call in calls if call["target"] == 0x55BF30)
    assert qsort["instruction"] == 0x55477E

    # The table contains four absolute code targets in the original .text raw
    # image. Record metadata and target integers, never the 16 payload bytes.
    table_section, table_raw = locate(JUMP_TABLE["address"], 16)
    table_words = list(struct.unpack_from("<4I", image, table_raw))
    assert table_words == JUMP_TABLE["targets"], [hex(value) for value in table_words]
    assert table_section["name"] == ".text"
    table_writable = bool(table_section["characteristics"] & 0x80000000)
    assert not table_writable
    table = {"address": JUMP_TABLE["address"], "rawOffset": table_raw, "length": 16,
             "sha256": sha(image[table_raw:table_raw + 16]), "section": table_section["name"],
             "sectionCharacteristics": table_section["characteristics"],
             "originalSectionWritable": table_writable, "liveValueKnown": False,
             "numericTargets": table_words, "payloadIncluded": False}

    public = ART / "NativeCodec381Sources"
    public_identity_path = public / "identity.json"
    public_identity = json.loads(public_identity_path.read_text(encoding="utf-8-sig"))
    assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    public_refs = {ref["path"]: ref for ref in public_identity["files"]}
    public_paths = [
        public / "vorbis/lib/floor1.c", public / "vorbis/lib/backends.h",
        public / "vorbis/lib/codec_internal.h", public / "vorbis/COPYING",
    ]
    for path in public_paths:
        relative = path.relative_to(ROOT).as_posix()
        assert relative in public_refs and sha(path.read_bytes()) == public_refs[relative]["sha256"].upper()
        evidence.append(pin(path))
    evidence.append(pin(public_identity_path))
    floor1 = (public / "vorbis/lib/floor1.c").read_text(encoding="utf-8-sig")
    backends = (public / "vorbis/lib/backends.h").read_text(encoding="utf-8-sig")
    internal = (public / "vorbis/lib/codec_internal.h").read_text(encoding="utf-8-sig")
    floor_look = extract_braced(floor1, "typedef struct {")
    info_field = backends.index("int   partitions;")
    info_start = backends.rfind("typedef struct", 0, info_field)
    assert info_start >= 0
    info_decl = extract_braced(backends[info_start:], "typedef struct")
    assert "#include \"codec_internal.h\"" in floor1
    for fact in ("sorted_index[VIF_POSIT+2]", "forward_index[VIF_POSIT+2]", "reverse_index[VIF_POSIT+2]",
                 "hineighbor[VIF_POSIT]", "loneighbor[VIF_POSIT]", "int posts;", "int n;", "int quant_q;",
                 "vorbis_info_floor1 *vi;"):
        assert fact in floor_look, f"public floor1 look field missing: {fact}"
    for fact in ("int   partitions;", "int   partitionclass[VIF_PARTS];", "int   class_dim[VIF_CLASS];",
                 "int   mult;", "int   postlist[VIF_POSIT+2];"):
        assert fact in info_decl, f"public floor1 info field missing: {fact}"
    assert "#define VIF_POSIT 63" in backends and "#define VIF_PARTS 31" in backends and "#define VIF_CLASS 16" in backends
    assert "sortpointer[i]=info->postlist+i" in floor1 and "qsort(sortpointer,n,sizeof(*sortpointer),icomp)" in floor1
    assert "look->forward_index[i]=sortpointer[i]-info->postlist" in floor1
    assert "look->reverse_index[look->forward_index[i]]=i" in floor1
    assert "look->sorted_index[i]=info->postlist[look->forward_index[i]]" in floor1
    assert "_ogg_calloc(1,sizeof(*look))" in floor1
    assert "_ogg_free(look);" in floor1

    info_size = 0x460
    look_size = 0x520
    assert 3 * (63 + 2) * 4 + 2 * 63 * 4 + 3 * 4 + 4 + 3 * 4 == look_size
    assert 1 + 31 + 16 + 16 + 16 + 16 * 8 + 1 + (63 + 2) + 5 + 1 == info_size // 4

    result = {
        "status": "PASS_STATIC_NATIVE_FLOOR_LOOK_AUDIT",
        "originalSha256": SHA,
        "spans": spans,
        "instructionCount": total,
        "mnemonicCounts": histogram,
        "directCalls": calls,
        "branchTargets": branches,
        "indirectBranches": indirect_branches,
        "embeddedAddresses": [{"instruction": COMPARATOR_PUSH["instruction"], "address": COMPARATOR_PUSH["address"],
                               "displacementOffset": embedded["embeddedAddress"]["displacementOffset"],
                               "semantics": "native qsort comparator argument 00554690"}],
        "jumpTable": table,
        "globalOperands": [{"instruction": JUMP_TABLE["instruction"], "address": JUMP_TABLE["address"],
                            "length": 16, "sha256": table["sha256"], "section": table["section"],
                            "originalSectionWritable": table_writable, "liveValueKnown": False}],
        "memoryOperands": memories,
        "nativeLayouts": {
            "vorbis_info_floor1": {"x86Size": info_size, "offsets": {"partitions": 0, "partitionclass": 4,
                "class_dim": 0x80, "class_subs": 0xC0, "class_book": 0x100, "class_subbook": 0x140,
                "mult": 0x340, "postlist": 0x344, "n": 0x45C},
                "provenance": "pinned public1.0 backends.h field declarations and native read displacements"},
            "vorbis_look_floor1": {"x86Size": look_size, "nativeAllocation": 0x520,
                "offsets": {"sorted_index": 0, "forward_index": 0x104, "reverse_index": 0x208,
                            "hineighbor": 0x30C, "loneighbor": 0x408, "posts": 0x504,
                            "n": 0x508, "quant_q": 0x50C, "vi": 0x510},
                "provenance": "pinned public1.0 floor1.c private look declaration and native 005546B0 writes"},
        },
        "scratchContract": {"base": "EBP-0x124", "slots": 65, "slotSize": 4,
                            "maximumPosts": 65, "qsortElementSize": 4,
                            "comparator": 0x554690},
        "quantizerDispatch": {"inputField": 0x340, "nativeOperation": "unsigned (mult-1), compare 3, JA default",
                              "indexBounds": [0, 3], "targets": table_words,
                              "mappedQuantQ": [0x100, 0x80, 0x56, 0x40]},
        "freeLook": {"entry": 0x554290, "nullGuard": 0x554299, "memsetCall": 0x5542A3,
                     "memsetSize": 0x520, "freeCall": 0x5542A9, "freeTarget": 0x55B5EB},
        "evidence": evidence,
        "requiredDomain": (
            "Static only. The native look leaf expects a valid x86 vorbis_info_floor1 pointer at [EBP+0xC], including "
            "partitions, partitionclass, class_dim, mult, and postlist. It computes posts=2+the selected class dimensions and "
            "uses an unchecked 65-pointer stack scratch array; caller input must establish 0<=partitions<=31, class ids 0..15, "
            "class dimensions 1..8, and 2<=posts<=65 before entry. `postlist[1]` and every referenced postlist element must be "
            "inside the 65-entry array. `qsort` receives 4-byte pointers and the immediate native comparator. The multiplier "
            "switch guard establishes table index 0..3 before one indirect jump through the pinned 16-byte table; original code "
            "section is nonwritable but live relocated/loaded table state is not claimed. Look allocation is 0x520 bytes and is "
            "not null-checked by the native leaf. The free-look leaf null-checks, zeros 0x520, then frees. No function was executed; "
            "malformed floor setup, allocator failure, live table state, or broader synthesis initialization remains outside this audit."
        ),
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_FLOOR_LOOK_AUDIT:{total} instructions; {len(calls)} calls; {len(memories)} memory/address operands; no execution")


if __name__ == "__main__":
    main()
