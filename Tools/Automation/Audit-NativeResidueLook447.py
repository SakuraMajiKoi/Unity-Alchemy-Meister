"""Static raw-PE/Capstone audit of native residue look construction and release."""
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
FUNCTIONS = [(0x552CB0, "NativeCodecLook444", 157), (0x5529E0, "NativeFloorLook444Leaves", 50)]
SPANS = {
    0x552CB0: [(0x552CB0, 0x552D19), (0x552D20, 0x552E69)],
    0x5529E0: [(0x5529E0, 0x552A57)],
}
CALLS = {
    0x552CBD: (0x55CA45, "calloc residue look"),
    0x552D02: (0x55CA45, "calloc partition pointer array"),
    0x552D27: (0x552A60, "unsigned ilog of second-stage mask"),
    0x552D40: (0x55CA45, "calloc per-partition stage pointer row"),
    0x552DBA: (0x5579E0, "native math helper; frozen 438 contract"),
    0x552DCB: (0x559E80, "native floor helper; frozen 438 contract"),
    0x552DD0: (0x557C30, "native floating-to-integer helper; frozen 425 contract"),
    0x552DEB: (0x55C713, "native allocator for decodemap pointers"),
    0x552E1A: (0x55C713, "native allocator for one decodemap row"),
    0x552A02: (0x55B5EB, "free one per-partition stage row"),
    0x552A14: (0x55B5EB, "free partition pointer array"),
    0x552A2A: (0x55B5EB, "free one decodemap row"),
    0x552A3C: (0x55B5EB, "free decodemap pointer array"),
    0x552A46: (0x556A50, "zero residue look before release"),
    0x552A4C: (0x55B5EB, "free residue look"),
}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JB": "JC", "JAE": "JNC"}
ALLOWED_OPS = set("ADD CALL CDQ CMP DEC FADD FILD FSTP IDIV IMUL INC JA JAE JB JE JG JGE JL JLE JMP JNE JNZ JZ LEA MOV NEG NOP POP PUSH RET ROL SAR SHL SHR SUB TEST XOR".split())
CONSTANT = {"instruction": 0x552DBF, "address": 0x574620, "size": 8}


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


def ranges_from(text):
    head = text.split("DISASSEMBLY", 1)[0]
    return [(int(a, 16), int(b, 16)) for a, b in re.findall(r"\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]", head)]


def ghidra_insns(text):
    body = text.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0]
    return {int(a, 16): (m.upper(), o.strip()) for a, m, o in
            re.findall(r"^([0-9a-fA-F]{8})[ \t]+([A-Za-z0-9]+)[ \t]*(.*)$", body, re.M)}


def direction(ins, operand_index):
    op = ins.mnemonic.upper()
    if op == "LEA":
        return "address-only"
    if op == "MOV":
        return "write" if operand_index == 0 else "read"
    if op in {"CMP", "TEST", "FILD", "FADD", "IDIV"}:
        return "read"
    if op in {"ADD", "SUB", "INC", "DEC", "NEG", "ROL", "XOR"}:
        return "read/write" if operand_index == 0 else "read"
    if op in {"PUSH", "FSTP"}:
        return "write" if op == "FSTP" else "read"
    raise AssertionError((hex(ins.address), op, ins.op_str))


def memory_semantics(entry, ins, operand, operand_index):
    mem = operand.mem
    base = ins.reg_name(mem.base) if mem.base else ""
    index = ins.reg_name(mem.index) if mem.index else ""
    disp, scale = mem.disp, mem.scale
    op = ins.mnemonic.upper()
    access = direction(ins, operand_index)
    assert not mem.segment, (hex(ins.address), "segment override")
    assert operand.size in (1, 2, 4, 8), (hex(ins.address), operand.size)
    if access == "address-only":
        assert op == "LEA" and base in {"", "eax", "ebx", "ecx", "edx", "esi", "edi", "ebp", "esp"}
        assert index in {"", "eax", "ebx", "ecx", "edx", "esi", "edi"} and scale in (1, 2, 4, 8)
        return {"base": base, "index": index, "displacement": disp, "scale": scale,
                "operandSize": operand.size, "direction": access, "kind": "effective-address arithmetic"}

    if base == "esp":
        assert entry == 0x552CB0 and ins.address == 0x552DC8 and op == "FSTP"
        assert not index and disp == 0 and operand.size == 8
        return {"base": base, "index": index, "displacement": disp, "scale": scale,
                "operandSize": operand.size, "direction": "write",
                "kind": "temporary double argument for native math helper",
                "bounds": "8-byte value at current stack pointer before helper call"}

    if not base and not index:
        assert entry == 0x552CB0 and ins.address == CONSTANT["instruction"]
        assert op == "FADD" and disp == CONSTANT["address"] and operand.size == CONSTANT["size"]
        kind, bounds = "single absolute floating constant", "one 8-byte file-backed snapshot; live value unknown"
    elif entry==0x552CB0 and ins.address in {0x552CEA,0x552D73,0x552D79,0x552D8A,0x552D90,0x552E22,0x552E4F}:
        expected={0x552CEA:('eax','',0,1,'read'),0x552D73:('ebx','esi',0x14,4,'read'),0x552D79:('ecx','',0,1,'read'),0x552D8A:('ebx','esi',0,4,'read'),0x552D90:('ebx','eax',0,4,'write'),0x552E22:('ecx','ebx',0,4,'write'),0x552E4F:('edx','ecx',-4,4,'write')}[ins.address]
        assert (base,index,disp,scale,access)==expected and operand.size==4
        kind='exact phrasebook dim/secondstages/booklist/partbooks/decodemap cursor access'
        bounds='Validated 10 owned codebooks,64 parts,8 stage slots,256 booklist and <=4096 dim1..8 radix rows'
    elif entry==0x5529E0 and ins.address==0x5529FF:
        assert (base,index,disp,scale,access)==('eax','',0,1,'read') and operand.size==4
        kind='nonnull per-partition pointer cursor before free'
        bounds='Cursor derives partbooks[part], checked nonnull by5529F6'
    elif base == "ebp":
        assert not index and scale == 1 and (disp >= 8 or -0x1C <= disp <= -4)
        kind = "cdecl argument or fixed residue-look stack local"
        bounds = "arguments at EBP+8/+0xC; locals within 0x1C-byte frame"
    elif entry == 0x552CB0 and base == "edi":
        assert not index and scale == 1 and disp in {0, 4, 8, 0xC, 0x10, 0x14, 0x18, 0x1C}
        kind, bounds = "residue-look field", "0x2C-byte look allocation; offsets 0..0x1C"
    elif entry == 0x552CB0 and base == "ecx":
        if index:
            assert index == "esi" and scale == 4 and disp in {0x14, 0x114}
            kind, bounds = "residue-info secondstages/booklist indexed read", "partitions<=64; selected mask bits and booklist cursor prevalidated"
        else:
            assert scale == 1 and disp in {0xC, 0x10, 0x1C}
            if disp == 0x1C:
                kind, bounds = "borrowed codec setup pointer-chain field", "initialized setup object from caller context"
            else:
                kind, bounds = "residue-info partitions/groupbook field", "pinned x86 residue-info layout; parts nonzero"
    elif entry == 0x552CB0 and base == "eax" and not index and disp in {4, 0x1C}:
        kind, bounds = "borrowed codec context/setup pointer-chain field", "caller supplies initialized x86 decoder context and setup"
    elif entry == 0x552CB0 and base == "eax" and not index and disp == 0xB20:
        kind, bounds = "codec-setup fullbooks pointer field", "borrowed setup must contain initialized fullbook array"
    elif entry == 0x552CB0 and base == "ebx" and not index and disp == 0xB20:
        kind, bounds = "codec-setup fullbooks pointer field", "borrowed setup must contain initialized fullbook array"
    elif entry == 0x552CB0 and base in {"eax", "edx"}:
        assert index in {"", "eax", "ebx", "ecx", "esi"} and scale in (1, 4)
        assert disp == 0
        kind, bounds = "allocator-owned pointer array or codebook pointer row", "extent is derived from validated parts/stages/decodemap indices"
    elif entry == 0x5529E0 and base == "esi":
        assert not index and scale == 1 and disp in {4, 0x14, 0x18, 0x1C}
        kind, bounds = "residue-look release field", "fields are traversed using validated parts and partvals"
    elif entry == 0x5529E0 and base == "eax":
        assert index == "edi" and scale == 4 and disp == 0
        kind, bounds = "owned per-partition or per-decoded-row pointer", "iteration limit is matching parts or partvals field"
    else:
        raise AssertionError((hex(ins.address), base, index, disp, scale, op))
    return {"base": base, "index": index, "displacement": disp, "scale": scale,
            "operandSize": operand.size, "direction": access, "kind": kind, "bounds": bounds}


def extract_braced(text, start):
    brace = text.index("{", start)
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == "{": depth += 1
        elif text[i] == "}":
            depth -= 1
            if depth == 0:
                return text[start:i + 1]
    raise AssertionError("unterminated public declaration")


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
    output = (ROOT / ap.parse_args().output).resolve()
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
        vsize, va, raw_size, raw = struct.unpack_from("<IIII", image, row + 8)
        characteristics = struct.unpack_from("<I", image, row + 36)[0]
        sections.append({"name": name, "va": image_base + va, "vsize": vsize,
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
    identities = [ART / "NativeCodecLook444/identity.json", ART / "NativeFloorLook444Leaves/identity.json"]
    loaded = []
    for ip in identities:
        ident = json.loads(ip.read_text(encoding="utf-8-sig"))
        assert ident["status"] == "PASS_STATIC_EXPORT" and ident["originalSha256"] == SHA
        for ref in ident["files"]:
            f = ip.parent / Path(ref["path"]).name
            assert f.is_file() and sha(f.read_bytes()) == ref["sha256"].upper()
        loaded.append(ident)
        evidence.append(pin(ip))

    listing_paths = {0x552CB0: ART / "NativeCodecLook444/function-00552cb0.txt",
                     0x5529E0: ART / "NativeFloorLook444Leaves/function-005529e0.txt"}
    id_by_dir = {p.parent.name: ident for p, ident in zip(identities, loaded)}
    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    instructions, calls, branches, memories, spans = [], [], [], [], []
    all_addresses, hist, total = set(), {}, 0
    for entry, folder, expected in FUNCTIONS:
        listing = listing_paths[entry]
        text = listing.read_text(encoding="utf-8-sig")
        identity = id_by_dir[folder]
        assert f"{entry:08X}" in {a.upper() for a in identity["addresses"]}
        export = next(x for x in identity["files"] if Path(x["path"]).name.lower() == listing.name.lower())
        assert sha(listing.read_bytes()) == export["sha256"].upper()
        evidence.append(pin(listing))
        declared = ranges_from(text)
        assert declared == SPANS[entry]
        gh = ghidra_insns(text)
        local, count = set(), 0
        for start, end in declared:
            section, raw = locate(start, end - start + 1)
            assert section["characteristics"] & 0x20000000
            code = image[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(code, start))
            assert sum(i.size for i in decoded) == len(code)
            spans.append({"entry": entry, "start": start, "end": end, "rawOffset": raw,
                          "length": len(code), "sha256": sha(code), "instructionCount": len(decoded)})
            for ins in decoded:
                a, op = ins.address, ins.mnemonic.upper()
                assert a in gh, (hex(a), "missing Ghidra instruction")
                assert ALIASES.get(op, op) == ALIASES.get(gh[a][0], gh[a][0])
                assert op in ALLOWED_OPS, (hex(a), op)
                local.add(a); all_addresses.add(a); hist[op] = hist.get(op, 0) + 1; total += 1; count += 1
                row = {"function": entry, "address": a, "rawOffset": raw + a - start,
                       "mnemonic": op, "operands": ins.op_str, "ghidraOperands": gh[a][1]}
                instructions.append(row)
                if op == "CALL":
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert ins.size==5 and ins.imm_offset==1 and ins.imm_size==4
                    expected_target, role = CALLS[a]
                    assert target == expected_target and int(gh[a][1], 16) == target
                    calls.append({"function": entry, "instruction": a, "target": target,
                                  "role": role, "displacementOffset": ins.imm_offset})
                elif op.startswith("J"):
                    assert ins.operands and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert int(gh[a][1], 16) == target
                    branches.append({"function": entry, "instruction": a, "target": target, "mnemonic": op})
                for oi, operand in enumerate(ins.operands):
                    if operand.type == X86_OP_MEM:
                        sem = memory_semantics(entry, ins, operand, oi)
                        sem.update({"function": entry, "instruction": a, "operandIndex": oi, "operandText": ins.op_str})
                        memories.append(sem)
        assert count == expected and local == set(gh), (hex(entry), count, expected)
    assert total == 207
    assert {c["instruction"]: c["target"] for c in calls} == {a: t for a, (t, _) in CALLS.items()}
    assert len(calls) == 15 and len(branches) == 19 and len(memories) == 87
    assert all(b["target"] in all_addresses for b in branches)
    assert not any(i["mnemonic"] == "JMP" and i["address"] not in {b["instruction"] for b in branches} for i in instructions)

    csection, craw = locate(CONSTANT["address"], CONSTANT["size"])
    constant = {"address": CONSTANT["address"], "rawOffset": craw, "length": CONSTANT["size"],
                "sha256": sha(image[craw:craw + CONSTANT["size"]]), "section": csection["name"],
                "sectionCharacteristics": csection["characteristics"],
                "originalSectionWritable": bool(csection["characteristics"] & 0x80000000),
                "liveValueKnown": False, "payloadIncluded": False}

    public = ART / "NativeCodec381Sources"
    public_identity_path = public / "identity.json"
    public_identity = json.loads(public_identity_path.read_text(encoding="utf-8-sig"))
    assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    public_paths = [public / "vorbis/lib/res0.c", public / "vorbis/lib/backends.h",
                    public / "vorbis/lib/codec_internal.h", public / "vorbis/lib/codebook.h",
                    public / "vorbis/COPYING"]
    refs = {r["path"]: r for r in public_identity["files"]}
    for p in public_paths:
        rel = p.relative_to(ROOT).as_posix()
        assert rel in refs and sha(p.read_bytes()) == refs[rel]["sha256"].upper()
        evidence.append(pin(p))
    evidence.append(pin(public_identity_path))
    res0 = (public / "vorbis/lib/res0.c").read_text(encoding="utf-8-sig")
    backends = (public / "vorbis/lib/backends.h").read_text(encoding="utf-8-sig")
    look_decl = extract_braced(res0, res0.index("typedef struct {"))
    info_start = backends.index("typedef struct vorbis_info_residue0{")
    info_decl = extract_braced(backends, info_start)
    for field in ("vorbis_info_residue0 *info;", "int         parts;", "int         stages;", "codebook   *fullbooks;",
                  "codebook   *phrasebook;", "codebook ***partbooks;", "int         partvals;", "int       **decodemap;"):
        assert field in look_decl
    for field in ("long  begin;", "long  end;", "int    grouping;", "int    partitions;", "int    groupbook;",
                  "int    secondstages[64];", "int    booklist[256];"):
        assert field in info_decl
    assert "_ogg_calloc(1,sizeof(*look))" in res0 and "_ogg_calloc(look->parts,sizeof(*look->partbooks))" in res0
    assert "ilog(info->secondstages[j])" in res0 and "look->partbooks[j][k]" in res0
    assert "look->partvals=rint(pow((float)look->parts,(float)dim))" in res0
    assert "look->decodemap[j]=_ogg_malloc(dim*sizeof(*look->decodemap[j]))" in res0

    acceptance_paths = [ART / "NativeBook407Acceptance.json", ART / "NativePacket404Acceptance.json",
                        ART / "NativeTruncation425Acceptance.json", ART / "NativeBookPower438Acceptance.json"]
    for p in acceptance_paths:
        a = json.loads(p.read_text(encoding="utf-8-sig"))
        assert a.get("status", "").startswith("PASS_")
        evidence.append(pin(p))

    result = {
        "status": "PASS_STATIC_NATIVE_RESIDUE_LOOK_AUDIT", "originalSha256": SHA,
        "spans": spans, "instructionCount": total, "mnemonicCounts": hist,
        "directCalls": calls, "branchTargets": branches, "indirectBranches": [],
        "globalOperands": [constant], "memoryOperands": memories,
        "nativeLayouts": {
            "vorbis_info_residue0": {"x86Size": 0x714, "offsets": {"begin": 0, "end": 4, "grouping": 8,
                "partitions": 0xC, "groupbook": 0x10, "secondstages": 0x14, "booklist": 0x114,
                "classmetric1": 0x514, "classmetric2": 0x614},
                "provenance": "pinned public1.0 backends.h declaration plus native indexed accesses"},
            "vorbis_look_residue0": {"x86SizeWithoutTRAIN_RES": 0x2C, "nativeAllocation": 0x2C,
                "offsets": {"info": 0, "parts": 4, "stages": 8, "fullbooks": 0xC, "phrasebook": 0x10,
                            "partbooks": 0x14, "partvals": 0x18, "decodemap": 0x1C,
                            "postbits": 0x20, "phrasebits": 0x24, "frames": 0x28},
                "provenance": "pinned public1.0 res0.c look declaration and native field writes",
                "conditionalTail": "TRAIN_RES adds fields; native leaf expects the non-training 0x2C prefix only"}},
        "allocatorCalls": {"calloc": [0x552CBD, 0x552D02, 0x552D40], "malloc": [0x552DEB, 0x552E1A],
                            "free": [0x552A02, 0x552A14, 0x552A2A, 0x552A3C, 0x552A4C], "memset": [0x552A46]},
        "lookupContracts": {"secondstage": "native unsigned ilog is bit length; each set stage bit maps one sequential info.booklist item to fullbooks",
                            "decodemap": "parts^phrasebook.dim rows, each phrasebook.dim ints; quotient/remainder by parts",
                            "constant": constant},
        "releaseOrder": ["free each nonnull partbooks row over parts", "free partbooks pointer array",
                         "free each decodemap row over partvals", "free decodemap pointer array",
                         "memset look 0x2C", "free look"],
        "evidence": evidence,
        "requiredDomain": (
            "Static only. Before the native look leaf, validate parts in 1..64, phrasebook.dim in 1..8, and the exact "
            "integer result parts^dim within the owned preflight bound (<=4096); native computes pow, adds file double574620, spills double, floors and truncates. "
            "Bound each secondstages value to 0..255 for this experiment, count set bits by native ilog/bit tests, and prove "
            "the sequential booklist cursor stays below the initialized booklist length and each selected index below the "
            "owned fullbooks count. The per-stage pointer row has ilog(mask) slots (bit length, not popcount); zero mask leaves "
            "a null row. IDIV sites require nonzero parts and a nonzero computed divisor, established by the positive bounded "
            "domain. Allocator success, malformed headers, TRAIN_RES layouts, live relocated constant state and broader setup "
            "remain unproven. This layout excludes public TRAIN_RES conditional fields; only the native 0x2C prefix is modeled. "
            "The free leaf assumes arrays and counters correspond to a completed valid look; it does not validate "
            "their ownership or extents before freeing. No native code was executed."
        ),
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_RESIDUE_LOOK_AUDIT:{total} instructions; {len(calls)} calls; {len(memories)} memory operands; no execution")


if __name__ == "__main__":
    main()
