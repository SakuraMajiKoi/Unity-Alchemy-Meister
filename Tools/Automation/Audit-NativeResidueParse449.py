"""Static raw-PE/Capstone audit of native residue unpack/free-info; no execution."""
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
FUNCTIONS = [(0x552B80, "NativeCodecLook444", 121), (0x5529B0, "NativeFloorLook444Leaves", 16)]
SPANS = {0x552B80: [(0x552B80, 0x552CA6)], 0x5529B0: [(0x5529B0, 0x5529D3)]}
CALLS = {
    0x552B95: (0x55CA45, "calloc zeroed residue-info allocation"),
    0x552BAB: (0x56EA10, "bounded native packet read; width 24 bits"),
    0x552BB5: (0x56EA10, "bounded native packet read; width 24 bits"),
    0x552BC0: (0x56EA10, "bounded native packet read; width 24 bits"),
    0x552BCC: (0x56EA10, "bounded native packet read; width 6 bits"),
    0x552BD8: (0x56EA10, "bounded native packet read; width 8 bits"),
    0x552BF4: (0x56EA10, "bounded native packet read; width 3 bits"),
    0x552BFE: (0x56EA10, "bounded native packet read; width 1 bit"),
    0x552C0D: (0x56EA10, "bounded native packet read; width 5 bits"),
    0x552C24: (0x552A70, "native set-bit count for cascade"),
    0x552C53: (0x56EA10, "bounded native packet read; width 8 bits"),
    0x552C96: (0x5529B0, "free-info cleanup on invalid codebook index"),
    0x5529C3: (0x556A50, "memset residue-info to zero"),
    0x5529C9: (0x55B5EB, "free residue-info allocation"),
}
READ_SITES = [
    (0x552BAB, 24, "begin"), (0x552BB5, 24, "end"), (0x552BC0, 24, "grouping minus one, then increment"),
    (0x552BCC, 6, "partitions minus one, then increment"), (0x552BD8, 8, "groupbook"),
    (0x552BF4, 3, "cascade low bits"), (0x552BFE, 1, "cascade extension-present flag"),
    (0x552C0D, 5, "cascade high bits shifted left three"), (0x552C53, 8, "booklist codebook index"),
]
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JB": "JC", "JAE": "JNC"}
ALLOWED_OPS = set("ADD CALL CMP DEC INC JA JAE JB JE JG JGE JL JLE JMP JNE JNZ JZ LEA MOV NOP OR POP PUSH RET SUB TEST XOR".split())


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


def direction(ins, oi):
    op = ins.mnemonic.upper()
    if op == "LEA": return "address-only"
    if op == "MOV": return "write" if oi == 0 else "read"
    if op in {"CMP", "TEST"}: return "read"
    if op in {"ADD", "SUB", "INC", "DEC", "OR", "XOR"}:
        return "read/write" if oi == 0 else "read"
    raise AssertionError((hex(ins.address), op, ins.op_str))


def memory_semantics(entry, ins, operand, oi):
    mem = operand.mem
    base = ins.reg_name(mem.base) if mem.base else ""
    index = ins.reg_name(mem.index) if mem.index else ""
    disp, scale, op = mem.disp, mem.scale, ins.mnemonic.upper()
    access = direction(ins, oi)
    assert not mem.segment and operand.size in (1, 2, 4)
    if access == "address-only":
        assert ins.address in {0x552BEB,0x552C46,0x552C79} and base == "esi" and not index and scale == 1 and disp == ({0x552BEB:0x14,0x552C46:0x114,0x552C79:0x114}[ins.address])
        kind, bounds = "effective-address arithmetic", "does not dereference memory"
    elif base == "ebp":
        assert not index and scale == 1 and disp in {8,12,-4,-8,-12}
        kind, bounds = "cdecl packet/info argument or fixed local", "arguments EBP+8/+0xC; locals inside 0xC-byte frame"
    elif entry == 0x552B80 and base == "esi":
        if index:
            assert index == "ebx" and scale == 4 and disp in {0x14, 0x114}
            kind = "residue-info secondstages or booklist array access"
            bounds = "partition index < encoded partitions; booklist write requires aggregate set-bit count <=256"
        else:
            assert scale == 1 and disp in {0, 4, 8, 0xC, 0x10}
            kind = "residue-info header field write or validation read"
            bounds = "0x714-byte zeroed info allocation; native offsets 0..0x10"
    elif entry == 0x552B80 and base == "ecx":
        assert ins.address == 0x552C80 and not index and disp == 0 and scale == 1
        kind, bounds = "current residue booklist cursor dereference", "cursor is advanced once per accumulated cascade set bit"
    elif entry == 0x552B80 and base == "eax":
        assert not index and scale == 1
        if ins.address == 0x552BA2:
            assert disp == 0x1C
            kind, bounds = "codec_setup pointer borrowed from vorbis_info", "initialized vi32"
        else:
            assert ins.address == 0x552C22 and disp == 0
            kind, bounds = "current secondstage cursor write", "partition index within64"
    elif entry == 0x552B80 and base == "ebx":
        assert ins.address == 0x552C58 and not index and disp == 0 and scale == 1
        kind, bounds = "current booklist cursor write", "aggregate set-bit count <=256"
    elif entry == 0x552B80 and base == "edx":
        assert not index and disp == 0x18 and scale == 1
        kind, bounds = "codec_setup books-count field", "borrowed setup must be initialized; used to validate each codebook index"
    elif entry == 0x5529B0 and base == "esi":
        assert not index and disp == 8 and scale == 1
        kind, bounds = "free-info argument pointer/null test", "one borrowed info pointer; null branch precedes memset/free"
    else:
        raise AssertionError((hex(ins.address), base, index, disp, scale, op))
    return {"function": entry, "instruction": ins.address, "operandIndex": oi, "operandText": ins.op_str,
            "base": base, "index": index, "displacement": disp, "scale": scale,
            "operandSize": operand.size, "direction": access, "kind": kind, "bounds": bounds}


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
    baseva = struct.unpack_from("<I", image, opt + 28)[0]
    assert baseva == 0x400000
    st = opt + struct.unpack_from("<H", image, pe + 20)[0]
    sections = []
    for n in range(struct.unpack_from("<H", image, pe + 6)[0]):
        row = st + n * 40
        name = image[row:row + 8].split(b"\0", 1)[0].decode("ascii", "replace")
        vs, va, rs, raw = struct.unpack_from("<IIII", image, row + 8)
        chars = struct.unpack_from("<I", image, row + 36)[0]
        sections.append({"name": name, "va": baseva + va, "vsize": vs, "rawSize": rs, "raw": raw, "characteristics": chars})

    def locate(va, size):
        found = []
        for s in sections:
            extent = min(s["vsize"], s["rawSize"])
            if s["va"] <= va and va + size <= s["va"] + extent:
                found.append((s, s["raw"] + va - s["va"]))
        assert len(found) == 1, (hex(va), size, len(found))
        return found[0]

    evidence = [pin(original)]
    id_paths = [ART / "NativeCodecLook444/identity.json", ART / "NativeFloorLook444Leaves/identity.json"]
    identities = []
    for ip in id_paths:
        ident = json.loads(ip.read_text(encoding="utf-8-sig"))
        assert ident["status"] == "PASS_STATIC_EXPORT" and ident["originalSha256"] == SHA
        for ref in ident["files"]:
            p = ip.parent / Path(ref["path"]).name
            assert p.is_file() and sha(p.read_bytes()) == ref["sha256"].upper()
        identities.append(ident)
        evidence.append(pin(ip))
    listing_paths = {0x552B80: ART / "NativeCodecLook444/function-00552b80.txt",
                     0x5529B0: ART / "NativeFloorLook444Leaves/function-005529b0.txt"}
    by_dir = {p.parent.name: ident for p, ident in zip(id_paths, identities)}
    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    rows, calls, branches, memories, spans, decoded_by_addr = [], [], [], [], [], {}
    addresses, hist, total = set(), {}, 0
    for entry, folder, expected in FUNCTIONS:
        listing = listing_paths[entry]
        text = listing.read_text(encoding="utf-8-sig")
        ident = by_dir[folder]
        assert f"{entry:08X}" in {x.upper() for x in ident["addresses"]}
        export = next(x for x in ident["files"] if Path(x["path"]).name.lower() == listing.name.lower())
        assert sha(listing.read_bytes()) == export["sha256"].upper()
        evidence.append(pin(listing))
        declared = ranges_from(text)
        assert declared == SPANS[entry]
        gh = ghidra_insns(text)
        local, count = set(), 0
        for start, end in declared:
            sec, raw = locate(start, end - start + 1)
            assert sec["characteristics"] & 0x20000000
            code = image[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(code, start))
            assert sum(i.size for i in decoded) == len(code)
            spans.append({"entry": entry, "start": start, "end": end, "rawOffset": raw,
                          "length": len(code), "sha256": sha(code), "instructionCount": len(decoded)})
            for ins in decoded:
                a, op = ins.address, ins.mnemonic.upper()
                decoded_by_addr[a] = ins
                assert a in gh and ALIASES.get(op, op) == ALIASES.get(gh[a][0], gh[a][0]), hex(a)
                assert op in ALLOWED_OPS, (hex(a), op)
                local.add(a); addresses.add(a); hist[op] = hist.get(op, 0) + 1; total += 1; count += 1
                rows.append({"function": entry, "address": a, "rawOffset": raw + a - start,
                             "mnemonic": op, "operands": ins.op_str, "ghidraOperands": gh[a][1]})
                if op == "CALL":
                    assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    wanted, role = CALLS[a]
                    assert target == wanted and int(gh[a][1], 16) == target and ins.imm_size == 4
                    calls.append({"function": entry, "instruction": a, "target": target,
                                  "role": role, "displacementOffset": ins.imm_offset})
                elif op.startswith("J"):
                    assert ins.operands and ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert int(gh[a][1], 16) == target
                    branches.append({"function": entry, "instruction": a, "target": target, "mnemonic": op})
                for oi, operand in enumerate(ins.operands):
                    if operand.type == X86_OP_MEM:
                        memories.append(memory_semantics(entry, ins, operand, oi))
        assert count == expected and local == set(gh), (hex(entry), count, expected)

    assert total == 137 and len(calls) == 14 and len(branches) == 10
    assert len(memories) == 34 and all(b["target"] in addresses for b in branches)
    assert {c["instruction"]: c["target"] for c in calls} == {a: t for a, (t, _) in CALLS.items()}
    for call_address, width, _field in READ_SITES:
        prior = [decoded_by_addr[a] for a in sorted(decoded_by_addr) if a < call_address][-4:]
        pushes = [i for i in prior if i.mnemonic.upper() == "PUSH"]
        assert len(pushes) >= 2
        push_width, push_buffer = pushes[-2:]
        assert push_buffer.mnemonic.upper() == "PUSH" and push_buffer.operands[0].type != X86_OP_IMM
        assert push_buffer.reg_name(push_buffer.operands[0].reg).lower() == "edi"
        assert push_width.mnemonic.upper() == "PUSH" and push_width.operands[0].type == X86_OP_IMM
        assert (push_width.operands[0].imm & 0xFFFFFFFF) == width

    # Exact nine-instruction unsigned ECX popcount dependency; independent raw/listing audit.
    ip = ART / "NativeResidueParse449BitCount/identity.json"
    im = json.loads(ip.read_text(encoding="utf-8-sig")); assert im["status"] == "PASS_STATIC_EXPORT" and im["originalSha256"] == SHA
    lp = ip.parent / "function-00552A70.txt"
    assert any(Path(r["path"]).name.lower()==lp.name.lower() and r["sha256"].upper()==sha(lp.read_bytes()) for r in im["files"])
    lt=lp.read_text(encoding="utf-8-sig"); assert ranges_from(lt)==[(0x552A70,0x552A81)]
    sec,raw=locate(0x552A70,18); assert sec["characteristics"]&0x20000000
    code=image[raw:raw+18]; decoded=list(decoder.disasm(code,0x552A70)); gh=ghidra_insns(lt)
    assert len(decoded)==9 and sum(i.size for i in decoded)==18 and set(gh)=={i.address for i in decoded}
    expected=[("XOR","eax, eax"),("TEST","ecx, ecx"),("JE","0x552a81"),("MOV","edx, ecx"),("AND","edx, 1"),("ADD","eax, edx"),("SHR","ecx, 1"),("JNE","0x552a76"),("RET","")]
    for ins,wanted in zip(decoded,expected):
        assert (ins.mnemonic.upper(),ins.op_str)==wanted
        assert ALIASES.get(ins.mnemonic.upper(),ins.mnemonic.upper())==ALIASES.get(gh[ins.address][0],gh[ins.address][0])
        assert not any(o.type==X86_OP_MEM for o in ins.operands)
    for ins in decoded:
        hist[ins.mnemonic.upper()] = hist.get(ins.mnemonic.upper(),0)+1
        if ins.mnemonic.upper().startswith("J"):
            branches.append(dict(function=0x552A70,instruction=ins.address,target=ins.operands[0].imm,mnemonic=ins.mnemonic.upper()))
    spans.append(dict(entry=0x552A70,start=0x552A70,end=0x552A81,rawOffset=raw,length=18,sha256=sha(code),instructionCount=9))
    evidence += [pin(ip),pin(lp)]
    public = ART / "NativeCodec381Sources"
    pubidp = public / "identity.json"
    pubid = json.loads(pubidp.read_text(encoding="utf-8-sig"))
    assert pubid["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    pubpaths = [public / "vorbis/lib/res0.c", public / "vorbis/lib/backends.h",
                public / "vorbis/lib/codec_internal.h", public / "vorbis/lib/codebook.h", public / "vorbis/COPYING"]
    refs = {r["path"]: r for r in pubid["files"]}
    for p in pubpaths:
        rel = p.relative_to(ROOT).as_posix()
        assert rel in refs and sha(p.read_bytes()) == refs[rel]["sha256"].upper()
        evidence.append(pin(p))
    evidence.append(pin(pubidp))
    res0 = (public / "vorbis/lib/res0.c").read_text(encoding="utf-8-sig")
    backends = (public / "vorbis/lib/backends.h").read_text(encoding="utf-8-sig")
    info_start = backends.index("typedef struct vorbis_info_residue0{")
    info_decl = backends[info_start:backends.index("} vorbis_info_residue0;", info_start) + len("} vorbis_info_residue0;")]
    for field in ("long  begin;", "long  end;", "int    grouping;", "int    partitions;", "int    groupbook;",
                  "int    secondstages[64];", "int    booklist[256];"):
        assert field in info_decl
    for fact in ("oggpack_read(opb,24)", "oggpack_read(opb,24)+1", "oggpack_read(opb,6)+1",
                 "oggpack_read(opb,8)", "oggpack_read(opb,3)", "oggpack_read(opb,1)",
                 "oggpack_read(opb,5)<<3", "oggpack_read(opb,8)", "info->groupbook>=ci->books",
                 "info->booklist[j]>=ci->books", "res0_free_info(info);", "return(NULL);", "return(info);",
                 "_ogg_calloc(1,sizeof(*info))"):
        assert fact in res0, fact

    acceptance = [ART / "NativePacket404Acceptance.json", ART / "NativeBookSetup432Acceptance.json"]
    for p in acceptance:
        item = json.loads(p.read_text(encoding="utf-8-sig"))
        assert item.get("status", "").startswith("PASS_")
        evidence.append(pin(p))

    result = {
        "status": "PASS_STATIC_NATIVE_RESIDUE_PARSE_AUDIT", "originalSha256": SHA,
        "spans": spans, "instructionCount": total+9, "parserAndFreeInstructionCount": total, "popcountInstructionCount":9, "mnemonicCounts": hist,
        "directCalls": calls, "branchTargets": branches, "indirectBranches": [], "globalOperands": [],
        "memoryOperands": memories,
        "nativeLayout": {"vorbis_info_residue0": {"allocation": 0x714,
            "offsets": {"begin": 0, "end": 4, "grouping": 8, "partitions": 0xC, "groupbook": 0x10,
                        "secondstages": 0x14, "booklist": 0x114, "classmetric1": 0x514, "classmetric2": 0x614},
            "provenance": "pinned public1.0 backends.h fields, native writes and calloc size"}},
        "packetReadSites": [{"instruction": a, "widthBits": width, "field": field,
                             "readerTarget": 0x56EA10, "packetPointerArgument": "first cdecl argument",
                             "widthArgument": "second cdecl argument"}
                            for a, width, field in READ_SITES],
        "callsByRole": calls,
        "validation": {"partitions": "successful six-bit read plus one gives1..64; EOF -1 plus one gives0",
                       "cascade": "3 low bits plus optional 5 bits shifted left 3; native set-bit count contributes to booklist cursor",
                       "booklist": "8-bit indices read once per total cascade set bit",
                       "codebookValidation": "groupbook and each booklist index use native JGE comparisons against borrowed codec_setup.books; in the accepted nonnegative 8-bit index domain this is equivalent to >=",
                       "invalid": "invalid groupbook/booklist enters free-info helper and returns null"},
        "freeInfo": {"entry": 0x5529B0, "nullGuardBranch": 0x5529B9, "memsetCall": 0x5529C3,
                     "memsetSize": 0x714, "freeCall": 0x5529C9, "freeTarget": 0x55B5EB},
        "evidence": evidence,
        "requiredDomain": (
            "Static only. Native unpack receives borrowed vorbis_info at [EBP+8] and packet-reader state at [EBP+0xC]; it "
            "allocates and zeroes 0x714 bytes, reads begin/end/grouping as 24 bits (grouping then +1), partitions as 6 bits "
            "(+1), groupbook as 8 bits, then 3-bit cascades, optional 5-bit high cascade pieces shifted by three, and one 8-bit "
            "booklist item per cascade set bit. Successful-read partitions range1..64; EOF gives0 and may bypass loops. Public info has 64 secondstage ints but "
            "only 256 booklist ints: the native loop has no aggregate count guard, so precondition total cascade set bits <=256 "
            "before it writes booklist. Each selected groupbook/booklist value must be below initialized codec_setup.books. The "
            "native leaves do not check allocation failure. No explicit branch tests packet-reader EOF/error results after these "
            "calls; truncated input may continue as field values. Preflight any cascading EOF that would cause more than256 booklist writes; preserve safe prefixes and actual reader mutation/return rather than universally rejecting EOF before native "
            "entry. Malformed headers beyond this domain, live packet state, and full codec setup remain outside the audit."
        ),
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_RESIDUE_PARSE_AUDIT:{total+9} instructions; {len(calls)} calls; {len(memories)} memory operands; no execution")


if __name__ == "__main__":
    main()
