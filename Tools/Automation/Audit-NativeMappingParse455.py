"""Static raw-PE/Capstone audit of native mapping unpack and free-info; no execution."""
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
    (0x5519C0, "NativeCodecLook444", 159, [(0x5519C0, 0x551B8B)]),
    (0x551840, "NativeCodecLook444", 16, [(0x551840, 0x551863)]),
    (0x5542C0, "NativeCodecInit429", 10, [(0x5542C0, 0x5542D5)]),
]
CALLS = {
    0x5519D0: 0x55CA45, 0x5519E8: 0x556A50, 0x5519F3: 0x56EA10,
    0x551A02: 0x56EA10, 0x551A18: 0x56EA10, 0x551A2B: 0x56EA10,
    0x551A58: 0x5542C0, 0x551A5F: 0x56EA10, 0x551A75: 0x5542C0,
    0x551A7C: 0x56EA10, 0x551ACD: 0x56EA10, 0x551AF8: 0x56EA10,
    0x551B33: 0x56EA10, 0x551B3B: 0x56EA10, 0x551B51: 0x56EA10,
    0x551B7B: 0x551840, 0x551853: 0x556A50, 0x551859: 0x55B5EB,
}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL"}
ALLOWED = set("ADD CALL CMP DEC INC JA JAE JB JE JG JGE JL JLE JMP JNE JNZ JZ LEA MOV NOP OR AND SHR JS POP PUSH RET SUB TEST XOR".split())


def sha(blob):
    return hashlib.sha256(blob).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


def parse_ranges(text):
    head = text.split("DISASSEMBLY", 1)[0]
    return [(int(a, 16), int(b, 16)) for a, b in re.findall(r"\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]", head)]


def parse_listing(text):
    body = text.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0]
    rows = {}
    for line in body.splitlines():
        if not line.strip():
            continue
        match = re.fullmatch(r"([0-9a-fA-F]{8})\s+([A-Za-z0-9]+)\s*(.*)", line)
        assert match, line
        address = int(match[1], 16)
        assert address not in rows
        rows[address] = (match[2].upper(), match[3].strip())
    return rows


def memory_direction(ins, oi):
    op = ins.mnemonic.upper()
    if op == "LEA":
        return "address-only"
    if op == "MOV":
        return "write" if oi == 0 else "read"
    if op in {"CMP", "TEST"}:
        return "read"
    if op in {"ADD", "SUB", "INC", "DEC", "OR", "XOR"}:
        return "read/write" if oi == 0 else "read"
    if op == "PUSH":
        return "read"
    raise AssertionError((hex(ins.address), op, ins.op_str))


def memory_semantics(entry, ins, operand, oi):
    m = operand.mem
    base = ins.reg_name(m.base) if m.base else ""
    index = ins.reg_name(m.index) if m.index else ""
    disp, scale = m.disp, m.scale
    direction = memory_direction(ins, oi)
    assert not m.segment and operand.size in (1, 2, 4, 8)
    op = ins.mnemonic.upper()
    if direction == "address-only":
        wanted={0x551A49:("ebx","",1,0x888),0x551AF2:("ebx","",1,4),0x551B24:("ebx","",1,0x444),0x551B2A:("ebx","",1,0),0x5542C9:("esp","",1,0)}
        assert ins.address in wanted and (base,index,scale,disp)==wanted[ins.address]
        kind, bounds = "exact mapping cursor or stack self-address", "address construction only"
    elif base == "ebp":
        assert not index and scale == 1 and disp in (8,12,-4,-8,-12)
        kind, bounds = "cdecl argument or fixed local", "args [EBP+8/+0xC], locals within 0xC-byte frame"
    elif entry == 0x5519C0 and base == "eax":
        assert not index and disp in (4, 0x1C) and scale == 1
        kind = "borrowed vorbis_info channels or codec_setup pointer"
        bounds = "caller provides initialized info; setup pointer is at info+0x1C"
    elif entry == 0x5519C0 and base == "edx":
        assert not index and scale == 1 and (ins.address,disp) in {(0x551A72,4),(0x551AA4,4),(0x551B49,16)}
        kind = "vorbis_info channels" if disp==4 else "codec_setup floor count"
        bounds = "borrowed vi32 field4" if disp==4 else "borrowed initialized setup3704 field16"
    elif entry == 0x5519C0 and base == "ebx":
        assert not index and scale == 1 and disp in (0, 4, 0x484, 0x888)
        kinds = {0: "mapping submap count", 4: "channel mux list entry",
                 0x484: "coupling step count", 0x888: "coupling angle index"}
        kind, bounds = kinds[disp], "zeroed 0xC88-byte mapping allocation; field-specific count/index checks"
    elif entry == 0x5519C0 and base == "edi":
        assert not index and scale == 1 and disp in (0, -0x40)
        assert (ins.address,disp) in {(0x551B00,0),(0x551B46,-64),(0x551B5C,0)}
        kind = "channel mux cursor write" if ins.address==0x551B00 else "floor/residue submap cursor write"
        bounds = "channels<=256, mapping+4+i*4" if ins.address==0x551B00 else "submaps<=16, floor404/residue444+i*4"
    elif entry == 0x5519C0 and base == "ecx":
        assert not index and scale == 1 and (ins.address,disp) in {(0x551A6C,-0x400),(0x551A87,0),(0x551B13,4),(0x551B5E,20)}
        kind = {0x551A6C:"coupling magnitude cursor",0x551A87:"coupling angle cursor",0x551B13:"borrowed vi.channels",0x551B5E:"borrowed setup.residues"}[ins.address]
        bounds = "coupling rows<=256 at488/888" if ins.address in {0x551A6C,0x551A87} else "borrowed initialized vi32/setup3704 scalar"
    elif entry == 0x551840 and base == "esi":
        assert not index and scale == 1 and disp == 8
        kind, bounds = "mapping free-info argument/null test", "nonnull branch precedes zero/free"
    else:
        raise AssertionError((hex(ins.address), base, index, disp, scale, op))
    return {"function": entry, "instruction": ins.address, "operandIndex": oi,
            "operandText": ins.op_str, "base": base, "index": index,
            "displacement": disp, "scale": scale, "operandSize": operand.size,
            "direction": direction, "kind": kind, "bounds": bounds}


def extract_decl(text, start):
    brace = text.index("{", start)
    depth = 0
    for i in range(brace, len(text)):
        if text[i] == "{": depth += 1
        elif text[i] == "}":
            depth -= 1
            if depth == 0:
                return text[start:i + 1]
    raise AssertionError("unterminated declaration")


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
    opt = pe + 24
    assert struct.unpack_from("<H", image, opt)[0] == 0x10B
    base = struct.unpack_from("<I", image, opt + 28)[0]
    assert base == 0x400000
    sh = opt + struct.unpack_from("<H", image, pe + 20)[0]
    sections = []
    for n in range(struct.unpack_from("<H", image, pe + 6)[0]):
        row = sh + n * 40
        name = image[row:row + 8].split(b"\0", 1)[0].decode("ascii", "replace")
        vs, va, rs, raw = struct.unpack_from("<IIII", image, row + 8)
        flags = struct.unpack_from("<I", image, row + 36)[0]
        sections.append({"name": name, "va": base + va, "vsize": vs, "rawSize": rs,
                         "raw": raw, "flags": flags})

    def locate(va, size):
        hits = []
        for s in sections:
            extent = min(s["vsize"], s["rawSize"])
            if s["va"] <= va and va + size <= s["va"] + extent:
                hits.append((s, s["raw"] + va - s["va"]))
        assert len(hits) == 1, (hex(va), size, len(hits))
        return hits[0]

    evidence = [pin(original)]
    identities = {
        "NativeCodecLook444": ART / "NativeCodecLook444/identity.json",
        "NativeCodecInit429": ART / "NativeCodecInit429/identity.json",
    }
    loaded = {}
    for folder, path in identities.items():
        ident = json.loads(path.read_text(encoding="utf-8-sig"))
        assert ident["status"] == "PASS_STATIC_EXPORT" and ident["originalSha256"] == SHA
        for ref in ident["files"]:
            p = path.parent / Path(ref["path"]).name
            assert p.is_file() and sha(p.read_bytes()) == ref["sha256"].upper()
        loaded[folder] = ident
        evidence.append(pin(path))

    listings = {
        0x5519C0: ART / "NativeCodecLook444/function-005519C0.txt",
        0x551840: ART / "NativeCodecLook444/function-00551840.txt",
        0x5542C0: ART / "NativeCodecInit429/function-005542C0.txt",
    }
    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    instructions, spans, calls, branches, memories, histogram = [], [], [], [], [], {}
    address_map = {}
    census = []
    for entry, folder, expected, expected_spans in FUNCTIONS:
        path = listings[entry]
        text = path.read_text(encoding="utf-8-sig")
        ident = loaded[folder]
        assert f"{entry:08X}" in {x.upper() for x in ident["addresses"]}
        ref = next(x for x in ident["files"] if Path(x["path"]).name.lower() == path.name.lower())
        assert sha(path.read_bytes()) == ref["sha256"].upper()
        evidence.append(pin(path))
        declared = parse_ranges(text)
        assert declared == expected_spans
        gh = parse_listing(text)
        assert len(gh) == expected, (hex(entry), len(gh), expected)
        census.append({"entry": entry, "spans": [[a, b] for a, b in declared],
                       "ghidraInstructionCount": len(gh), "listingCompleteForDeclaredSpans": True})
        count = 0
        for start, end in declared:
            section, raw = locate(start, end - start + 1)
            assert section["flags"] & 0x20000000
            code = image[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(code, start))
            assert sum(x.size for x in decoded) == len(code), (hex(start), "raw decode gap")
            spans.append({"entry": entry, "start": start, "end": end, "rawOffset": raw,
                          "length": len(code), "sha256": sha(code), "instructionCount": len(decoded)})
            for ins in decoded:
                a, op = ins.address, ins.mnemonic.upper()
                assert a in gh
                assert ALIASES.get(op, op) == ALIASES.get(gh[a][0], gh[a][0])
                assert op in ALLOWED, (hex(a), op)
                row = {"function": entry, "address": a, "rawOffset": raw + a - start,
                       "mnemonic": op, "operands": ins.op_str, "ghidraOperands": gh[a][1]}
                instructions.append(row)
                address_map[a] = (entry, ins)
                histogram[op] = histogram.get(op, 0) + 1
                count += 1
                if op == "CALL":
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert ins.imm_size == 4 and ins.imm_offset == 1
                    assert int(gh[a][1], 16) == target
                    assert CALLS.get(a) == target, (hex(a), hex(target))
                    calls.append({"function": entry, "instruction": a, "target": target,
                                  "displacementOffset": ins.imm_offset})
                elif op.startswith("J"):
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert target == int(gh[a][1], 16)
                    branches.append({"function": entry, "instruction": a, "mnemonic": op, "target": target})
                for oi, operand in enumerate(ins.operands):
                    if operand.type == X86_OP_MEM:
                        memories.append(memory_semantics(entry, ins, operand, oi))
        assert count == expected and set(a for a in gh) == {x["address"] for x in instructions if x["function"] == entry}
    assert len(instructions) == 185 and len(calls) == len(CALLS) == 18
    assert {x["instruction"]: x["target"] for x in calls} == CALLS
    assert not any(ins.mnemonic == "CALL" and ins.operands[0].type != X86_OP_IMM for _, ins in address_map.values())

    # Registry callbacks are read as four-byte numeric words only from the pinned PE.
    registry_tables = {0x5BFDD0: 2, 0x5BFDD8: 3, 0x5BFDE4: 1}
    registry = []
    for table, count in registry_tables.items():
        sec, off = locate(table, count * 4)
        words = list(struct.unpack_from("<" + "I" * count, image, off))
        for i, bundle in enumerate(words):
            bsec, boff = locate(bundle, 8)
            unpack = struct.unpack_from("<I", image, boff + 4)[0]
            expected = ({0: 0x556150, 1: 0x554480} if table == 0x5BFDD0 else
                        {0: 0x552B80, 1: 0x552B80, 2: 0x552B80} if table == 0x5BFDD8 else
                        {0: 0x5519C0})[i]
            assert unpack == expected
            registry.append({"tableAddress": table, "index": i, "tableRawOffset": off + i * 4,
                             "bundleAddress": bundle, "bundleRawOffset": boff,
                             "unpackSlotOffset": 4, "unpackTarget": unpack,
                             "section": sec["name"], "executableTarget": bool(locate(unpack,1)[0]["flags"] & 0x20000000),"bundleWritable":bool(bsec["flags"] & 0x80000000),"liveRegistryKnown":False})

    public = ART / "NativeCodec381Sources"
    pubid_path = public / "identity.json"
    pubid = json.loads(pubid_path.read_text(encoding="utf-8-sig"))
    assert pubid["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    pubpaths = [public / "vorbis/lib/mapping0.c", public / "vorbis/lib/backends.h",
                public / "vorbis/lib/registry.c", public / "vorbis/lib/registry.h",
                public / "vorbis/COPYING"]
    refs = {r["path"]: r for r in pubid["files"]}
    for p in pubpaths:
        rel = p.relative_to(ROOT).as_posix()
        assert rel in refs and sha(p.read_bytes()) == refs[rel]["sha256"].upper()
        evidence.append(pin(p))
    evidence.append(pin(pubid_path))
    mapping = (public / "vorbis/lib/mapping0.c").read_text(encoding="utf-8-sig")
    backends = (public / "vorbis/lib/backends.h").read_text(encoding="utf-8-sig")
    map_decl = extract_decl(backends, backends.index("typedef struct vorbis_info_mapping0{"))
    assert "int   submaps;" in map_decl and "int   chmuxlist[256];" in map_decl
    assert "int   floorsubmap[16];" in map_decl and "int   residuesubmap[16];" in map_decl
    assert "int   coupling_steps;" in map_decl and "int   coupling_mag[256];" in map_decl
    assert "int   coupling_ang[256];" in map_decl
    assert "oggpack_read(opb,2)>0" in mapping and "info->submaps>1" in mapping
    assert "testM==testA" in mapping and "testM>=vi->channels" in mapping
    assert "info->floorsubmap[i]>=ci->floors" in mapping and "info->residuesubmap[i]>=ci->residues" in mapping
    assert "vorbis_func_mapping mapping0_exportbundle" in mapping

    result = {
        "status": "PASS_STATIC_NATIVE_MAPPING_PARSE_AUDIT",
        "originalSha256": SHA,
        "spans": spans,
        "listingCensus": census,
        "instructionCount": len(instructions),
        "mnemonicCounts": histogram,
        "instructions": instructions,
        "directCalls": calls,
        "indirectCalls": [],
        "branchTargets": branches,
        "memoryOperands": memories,
        "globalReads": [],
        "registryCallbacks": registry,
        "nativeContracts": {
            "mappingInfo": {"allocationBytes": 0xC88,
                "offsets": {"submaps": 0, "chmuxlist": 4, "floorsubmap": 0x404,
                            "residuesubmap": 0x444, "couplingSteps": 0x484,
                            "couplingMagnitude": 0x488, "couplingAngle": 0x888},
                "channels": "read from vorbis_info+4; caller must supply 1..255 for safe setup route",
                "submaps": "one if flag=0, otherwise 4-bit value+1 (1..16)",
                "coupling": "if flag=1, 8-bit count+1 (1..256); indices use native ilog(channels), must differ and each be <channels",
                "reserved": "following two bits must be zero",
                "mux": "if submaps>1, one 4-bit mux index per channel, each <submaps",
                "submapPayload": "each submap reads ignored 8-bit time selector, floor8 < setup floors, residue8 < setup residues",
                "eop": "mapping parser has no local EOP; setup header parser reads and requires one final bit equal 1",
                "failure": "detected bad field calls00551840, zeros0xC88 then frees/returns null; EOF is not universally rejected"},
            "ilog": {"target": 0x5542C0, "abi": "ECX input, EAX result; frozen exact listing", "semantics": "returns ceil(log2(v)) for v>0 and 0 for v=0"},
            "ownership": "mapping parser returns owned 0xC88 object; caller stores pointer in codec setup; mapping free-info is 00551840"},
        "publicComparison": {"source": "licensed public1.0 mapping0.c/backends.h", "result": "same field order, limits, coupling index checks, reserved bits and submap references; this is a comparison, not native identity proof"},
        "safety": {"safeDomain": "channels 1..255; setup floors/residues 1..64; zeroed owned packet/read state; submaps<=16; coupling steps<=256; each referenced floor/residue index in range; reserved bits zero; callback succeeds; final setup EOP=1",
                   "eof": "read helper -1 may produce zero submaps/coupling count; reserved checks only >0, mux/floor/residue only signed >=counts. Some safe prefixes return EOF-derived records; ignored time also unchecked. Downstream valid-domain checks must remain separate, general malformed EOF excluded",
                   "unresolved": ["live channel/setup context is caller-owned and must be initialized", "no runtime or source execution performed", "exact read-helper EOF advancement belongs to the independently frozen bitreader proof"]},
        "evidence": evidence,
        "execution": "none; static raw PE bytes, Capstone decode, pinned Ghidra listings and pinned public source only"
    }
    assert len(branches)==23 and len(memories)==50 and all(b["target"] in address_map for b in branches)
    output.parent.mkdir(parents=True,exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print("PASS: static mapping parse/free-info audit; no native execution")


if __name__ == "__main__":
    main()
