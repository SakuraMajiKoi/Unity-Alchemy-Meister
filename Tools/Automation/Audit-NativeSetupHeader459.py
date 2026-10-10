"""Static raw-PE/Capstone audit for native setup-header parse and cleanup.

This reads the hash-pinned executable as data; it never loads or executes it.
The emitted JSON contains census/operand metadata only, never raw PE bytes.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct

import capstone
from capstone.x86 import X86_OP_IMM, X86_OP_MEM, X86_OP_REG

ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
SOURCES = ART / "NativeCodec381Sources/vorbis/lib"
SETUP = ART / "NativeHeader441/function-00548740.txt"
CLEANUP = ART / "NativeHeaderCleanup454/function-00548410.txt"
SETUP_ID = ART / "NativeHeader441/identity.json"
CLEANUP_ID = ART / "NativeHeaderCleanup454/identity.json"
INIT_PIN = ART / "NativeCodecInit430Acceptance.json"

FUNCTIONS = {
    0x548740: {"path": SETUP, "spans": [(0x548740, 0x548779), (0x548780, 0x5489E8)], "count": 239},
    0x548410: {"path": CLEANUP, "spans": [(0x548410, 0x548456), (0x548460, 0x548584)], "count": 134},
}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JC": "JB", "JNC": "JAE"}


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": digest(path.read_bytes())}


def listing(text):
    head, body = text.split("DISASSEMBLY\n", 1)
    body = body.split("DECOMPILATION", 1)[0]
    ranges = [(int(a, 16), int(b, 16)) for a, b in re.findall(r"\[([0-9A-Fa-f]{8}), ([0-9A-Fa-f]{8})\]", head)]
    rows = {}
    for line in body.splitlines():
        if not line.strip():
            continue
        m = re.fullmatch(r"([0-9A-Fa-f]{8})\s+([A-Za-z0-9]+)\s*(.*)", line)
        assert m, line
        a = int(m[1], 16)
        assert a not in rows
        rows[a] = (m[2].upper(), m[3].strip())
    return ranges, rows


def global_relocations(path, expected_sha):
    """Read selected dwords as inert data after immutable image hash verification."""
    image = path.read_bytes()
    assert digest(image) == expected_sha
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
        vs, va, rs, raw = struct.unpack_from("<IIII", image, row + 8)
        sections.append((base + va, min(vs, rs), raw))

    def word(va):
        matches = [(raw + va - sva) for sva, size, raw in sections if sva <= va and va + 4 <= sva + size]
        assert len(matches) == 1, (hex(va), matches)
        return struct.unpack_from("<I", image, matches[0])[0]

    # Registry data tables are fixed image globals. Emit only decoded pointer words.
    tables = {}
    for name, address, count in (("floor", 0x5BFDD0, 2), ("residue", 0x5BFDD8, 3), ("mapping", 0x5BFDE4, 1)):
        tables[name] = [{"slotAddress": address + i * 4, "descriptorAddress": word(address + i * 4)} for i in range(count)]
    return tables


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
    out = (ROOT / ap.parse_args().output).resolve()
    assert out.is_relative_to((ROOT / "Tools/Artifacts").resolve()) and not out.exists()

    original = ROOT / "Original Translated Game/age.exe"
    assert digest(original.read_bytes()) == SHA
    source_identity = json.loads((ART / "NativeCodec381Sources/identity.json").read_text(encoding="utf-8-sig"))
    assert source_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    source_rows = {x["path"]: x["sha256"].upper() for x in source_identity["files"]}
    source_files = [SOURCES / "info.c", SOURCES / "codec_internal.h", SOURCES / "registry.h", SOURCES / "registry.c", SOURCES / "backends.h"]
    for path in source_files:
        rel = path.relative_to(ROOT).as_posix()
        assert path.is_file() and digest(path.read_bytes()) == source_rows[rel]
    info_source = (SOURCES / "info.c").read_text(encoding="utf-8-sig")
    internal_source = (SOURCES / "codec_internal.h").read_text(encoding="utf-8-sig")
    registry_header = (SOURCES / "registry.h").read_text(encoding="utf-8-sig")
    backend_source = (SOURCES / "backends.h").read_text(encoding="utf-8-sig")
    registry_source = (SOURCES / "registry.c").read_text(encoding="utf-8-sig")
    assert "vi->codec_setup=_ogg_calloc(1,sizeof(codec_setup_info));" in info_source
    assert "_mapping_P[ci->map_type[i]]->free_info(ci->map_param[i]);" in info_source
    assert "_floor_P[ci->floor_type[i]]->free_info(ci->floor_param[i]);" in info_source
    assert "_residue_P[ci->residue_type[i]]->free_info(ci->residue_param[i]);" in info_source
    assert "vorbis_info_psy        *psy_param[4]" in internal_source
    assert "#define VI_FLOORB 2" in registry_header and "#define VI_RESB 3" in registry_header and "#define VI_MAPB 1" in registry_header
    assert "void (*free_info) (vorbis_info_floor *);" in backend_source
    assert "void (*free_info)    (vorbis_info_residue *);" in backend_source
    assert "void (*free_info)    (vorbis_info_mapping *);" in backend_source
    assert "vorbis_func_floor     *_floor_P[]={" in registry_source
    assert "vorbis_func_residue   *_residue_P[]={" in registry_source
    assert "vorbis_func_mapping   *_mapping_P[]={" in registry_source

    init_accept = json.loads(INIT_PIN.read_text(encoding="utf-8-sig"))
    assert init_accept["status"] == "PASS_SCOPED_NATIVE_CODEC_INIT_ORACLE"
    assert any(x["path"] == "Original Translated Game/age.exe" and x["sha256"].upper() == SHA for x in init_accept["static"])

    identities = [(SETUP_ID, "00548740", SETUP), (CLEANUP_ID, "00548410", CLEANUP)]
    evidence = [pin(original), pin(INIT_PIN), pin(ART / "NativeCodec381Sources/identity.json")]
    for idpath, address, target in identities:
        ident = json.loads(idpath.read_text(encoding="utf-8-sig"))
        assert ident["status"] == "PASS_STATIC_EXPORT" and ident["originalSha256"] == SHA
        assert address in ident["addresses"]
        ref = next(x for x in ident["files"] if Path(x["path"]).name == target.name)
        assert digest(target.read_bytes()) == ref["sha256"].upper()
        evidence.extend([pin(idpath), pin(target)])
    evidence.extend(pin(p) for p in source_files)

    pe = original.read_bytes()
    peoff = struct.unpack_from("<I", pe, 0x3C)[0]
    opt = peoff + 24
    imagebase = struct.unpack_from("<I", pe, opt + 28)[0]
    sh = opt + struct.unpack_from("<H", pe, peoff + 20)[0]
    sections = []
    for n in range(struct.unpack_from("<H", pe, peoff + 6)[0]):
        row = sh + n * 40
        vs, va, rs, raw = struct.unpack_from("<IIII", pe, row + 8)
        flags = struct.unpack_from("<I", pe, row + 36)[0]
        sections.append({"va": imagebase + va, "size": min(vs, rs), "raw": raw, "flags": flags})

    def locate(va, size):
        hits = [s for s in sections if s["va"] <= va and va + size <= s["va"] + s["size"]]
        assert len(hits) == 1, (hex(va), size, len(hits))
        s = hits[0]
        assert s["flags"] & 0x20000000
        return s["raw"] + va - s["va"]

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    result_functions, all_instructions = [], {}
    raw_spans=[];direct_all=[];indirect_all=[];global_all=[]
    for entry, spec in FUNCTIONS.items():
        text = spec["path"].read_text(encoding="utf-8-sig")
        ranges, gh = listing(text)
        assert ranges == spec["spans"] and len(gh) == spec["count"]
        decoded_rows = []
        for start, end in ranges:
            raw = locate(start, end - start + 1)
            blob = pe[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(blob, start))
            raw_spans.append(dict(entry=entry,start=start,end=end,rawOffset=raw,length=len(blob),sha256=digest(blob),instructionCount=len(decoded)))
            assert sum(i.size for i in decoded) == len(blob), (hex(start), "decode gap")
            for ins in decoded:
                assert ins.address in gh, (hex(ins.address), "Capstone instruction absent from Ghidra listing")
                assert ALIASES.get(ins.mnemonic.upper(), ins.mnemonic.upper()) == ALIASES.get(gh[ins.address][0], gh[ins.address][0])
                decoded_rows.append(ins)
                all_instructions[ins.address] = (entry, ins)
        assert len(decoded_rows) == len(gh) == spec["count"]
        calls, branches, memory, register = [], [], [], []
        for ins in decoded_rows:
            op = ins.mnemonic.upper()
            ops = ins.operands
            if op == "CALL":
                if len(ops) == 1 and ops[0].type == X86_OP_IMM:
                    target = ops[0].imm & 0xFFFFFFFF
                    assert int(gh[ins.address][1], 16) == target, (hex(ins.address), gh[ins.address][1], hex(target))
                    wanted={0x54875D:0x56EA10,0x548784:0x55CA45,0x548790:0x550D60,0x5487AD:0x56EA10,0x5487C6:0x56EA10,0x5487E4:0x56EA10,0x548804:0x56EA10,0x548853:0x56EA10,0x548873:0x56EA10,0x5488C2:0x56EA10,0x5488E3:0x56EA10,0x548932:0x56EA10,0x548954:0x55CA45,0x54895E:0x56EA10,0x54896A:0x56EA10,0x548977:0x56EA10,0x548984:0x56EA10,0x5489BD:0x56EA10,0x5489CE:0x548410,0x548437:0x55B5EB,0x5484F8:0x549430,0x548510:0x549450,0x548530:0x55B5EB,0x548548:0x549970,0x54855A:0x55B5EB}
                    assert ins.imm_size==4 and ins.imm_offset==1 and wanted[ins.address]==target
                    calls.append({"address": ins.address, "kind": "direct", "target": target})
                    direct_all.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
                else:
                    assert len(ops) == 1 and ops[0].type in (X86_OP_REG, X86_OP_MEM)
                    wanted={0x548832:"edx",0x5488A1:"edx",0x548911:"edx",0x548473:"eax",0x5484A3:"ecx",0x5484D3:"edx"}
                    assert ops[0].type==X86_OP_REG and ins.op_str==wanted[ins.address] and gh[ins.address][1].lower()==wanted[ins.address]
                    calls.append({"address": ins.address, "kind": "indirect", "operand": ins.op_str})
                    indirect_all.append(dict(instruction=ins.address,register=ins.op_str))
            elif op.startswith("J"):
                target = ops[0].imm & 0xFFFFFFFF
                assert int(gh[ins.address][1], 16) == target, (hex(ins.address), gh[ins.address][1], hex(target))
                branches.append({"address": ins.address, "mnemonic": op, "target": target})
            for oi, operand in enumerate(ops):
                if operand.type == X86_OP_MEM:
                    assert not operand.mem.segment and operand.size==4
                    if operand.mem.disp in {0x5BFDD0,0x5BFDD8,0x5BFDE4}:
                        assert op=="MOV" and oi==1 and not operand.mem.base and operand.mem.index and operand.mem.scale==4 and ins.disp_size==4
                        global_all.append(dict(instruction=ins.address,address=operand.mem.disp,index=ins.reg_name(operand.mem.index),scale=4,size=4,displacementOffset=ins.disp_offset,knownLiveRegistry=False,semantics="indexed registry descriptor pointer"))
                    direction = "address-only" if op == "LEA" else ("write" if (op.startswith("MOV") and oi == 0) else "read" if op in {"CMP", "TEST", "PUSH"} or (op.startswith("MOV") and oi > 0) else "read/write")
                    memory.append({"address": ins.address, "operandIndex": oi, "text": ins.op_str,
                                   "base": ins.reg_name(operand.mem.base) if operand.mem.base else "",
                                   "index": ins.reg_name(operand.mem.index) if operand.mem.index else "",
                                   "segment": ins.reg_name(operand.mem.segment) if operand.mem.segment else "",
                                   "disp": operand.mem.disp, "scale": operand.mem.scale,
                                   "size": operand.size, "direction": direction})
                elif operand.type == X86_OP_REG:
                    register.append({"address": ins.address, "operandIndex": oi,
                                     "register": ins.reg_name(operand.reg), "access": operand.access})
        result_functions.append({"entry": entry, "spans": [[a, b] for a, b in ranges],
                                 "ghidraCount": len(gh), "capstoneCount": len(decoded_rows),
                                 "calls": calls, "branches": branches, "memoryOperands": memory,
                                 "registerOperands": register})

    assert len(all_instructions)==373 and len(direct_all)==25 and len(indirect_all)==6 and len(global_all)==6
    assert sum(len(f["branches"]) for f in result_functions)==47 and sum(len(f["memoryOperands"]) for f in result_functions)==117
    assert all(b["target"] in all_instructions for f in result_functions for b in f["branches"])
    # Explicit parse-owned layout derived from native accesses and public 1.0 structures.
    # 0xE78 bytes / 3704 bytes and the 0x20-byte outer owner are pinned by init430.
    layout = {
        "outerOwnerBytes": 32, "outerSetupPointerOffset": 0x1C,
        "setupBytes": 3704, "setupSizeHex": "0xE78", "setupCounts": {
            "modes": {"countOffset": 0x08, "itemsOffset": 0x20, "capacity": 64, "itemBytes": 4, "payloadBytes": 16, "recordMappingIndexFieldOffset": 0x0C},
            "maps": {"countOffset": 0x0C, "itemsOffset": 0x220, "capacity": 64, "typeOffset": 0x120},
            "floors": {"countOffset": 0x10, "itemsOffset": 0x420, "capacity": 64, "typeOffset": 0x320},
            "residues": {"countOffset": 0x14, "itemsOffset": 0x620, "capacity": 64, "typeOffset": 0x520},
            "books": {"countOffset": 0x18, "itemsOffset": 0x720, "capacity": 256, "recordBytes": 0x34},
            "psy": {"countOffset": 0x1C, "itemsOffset": 0xB24, "capacity": 4},
        },
        "sharedFullbooksPointerOffset": 0xB20, "fullbookStride": 0x2C,
        "sourceModel": "codec_internal.h codec_setup_info; init430 proves calloc(1, sizeof(codec_setup_info)) == 3704",
    }
    calls = {hex(c["address"]): c for f in result_functions for c in f["calls"]}
    assert calls["0x548832"]["kind"] == "indirect"
    assert calls["0x5488a1"]["kind"] == "indirect"
    assert calls["0x548911"]["kind"] == "indirect"
    callback_sites = [
        {"address": 0x548832, "registryGlobal": 0x5BFDD0, "factoryField": 4, "destructorField": 12, "domain": "floor 0..1", "sourceType": "vorbis_func_floor"},
        {"address": 0x5488A1, "registryGlobal": 0x5BFDD8, "factoryField": 4, "destructorField": 12, "domain": "residue 0..2", "sourceType": "vorbis_func_residue"},
        {"address": 0x548911, "registryGlobal": 0x5BFDE4, "factoryField": 4, "destructorField": 8, "domain": "mapping 0", "sourceType": "vorbis_func_mapping"},
    ]
    globals_ = global_relocations(original, SHA)

    report = {
        "status": "PASS_STATIC_RAW_PE_CAPSTONE_GHIDRA_CENSUS",
        "scope": "Static setup header parser and cleanup only; not runtime or parity acceptance",
        "identity": {"originalSha256": SHA, "evidence": evidence},
        "method": {"independentListingCensus": "hard-coded declared spans and instruction totals from frozen Ghidra exports; raw PE decode checked byte-complete and address/mnemonic matched against each row", "decoder": "Capstone x86 32-bit", "outputExcludes": "raw executable bytes"},
        "functions": result_functions, "spans":raw_spans,"instructionCount":373,"directCalls":direct_all,"indirectCalls":indirect_all,"globalOperands":global_all,
        "layout": layout,
        "reader": {"address": 0x56EA10, "evidence": "parser pushes width then ESI context before CALL; inferred cdecl arguments at entry are (context, width), caller removes 8 bytes; ESI is incoming reader-context register and remains the source for repeated calls", "byteOrder": "not established by this bounded census", "cursorAdvance": "not established here; helper body outside scoped instruction listings"},
        "parserContract": {"counts": "modes/maps/floors/residues read 6 bits +1; books read 8 bits +1", "modeFields": "1,16,16,8 bits; mapping index must be < maps", "typeDomains": {"floor": "0..1", "residue": "0..2", "mapping": "0 only"}, "trailer": "final 1-bit value must equal 1", "errorPaths": {"nullSetup": -129, "parseFailure": -133, "parseFailureCleanup": "005489ca calls 00548410"}},
        "parseCursors": "All item cursors are in emitted register/memory operand rows: mode +0x20 stride 4; map +0x220 stride 4 with tag +0x120; floor +0x420 stride 4/tag +0x320; residue +0x620 stride 4/tag +0x520; book +0x720 stride 4; psy +0xb24 stride 4. Reader bit cursor is not advanced in these functions.",
        "callbackSites": callback_sites,
        "registries": {"decodedPointerWords": globals_, "slotContract": "native setup uses registry descriptor +4 for unpack; cleanup uses +8 mapping free_info and +12 floor/residue free_info; public backends.h independently confirms matching callback member offsets"},
        "cleanupOrder": ["mode payloads at +0x20 (free each 0x10 record)", "map free_info via registry type tag", "floor free_info", "residue free_info", "static books at +0x720 (destroy 0x549430) and corresponding fullbook clear 0x549450 at +0x2c stride", "free shared fullbooks at +0xb20", "psy destroy 0x549970", "free setup", "zero eight outer-owner dwords"],
        "boundaries": {"classSpecificFloor0Free": "excluded: destruction selected by type; zero-count or nonselected class cannot establish behavior", "psyDestroy549970": "excluded domain; exact class semantics unresolved", "otherReaderDetails": "bit ordering/cursor state requires reader helper analysis", "cleanupStringOps": "declared cleanup spans contain no REP/STOSD; outer owner zeroing is eight explicit dword MOV stores at 00548569..0054857d. No implicit string segment or DF effect is present in this function.", "segments": "all explicit memory operands record Capstone segment register (empty means default segment); memory base/index and architectural operand direction recorded for every operand"},
    }
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print("PASS_STATIC_SETUP_HEADER_CENSUS:373 instructions;25 direct/6 indirect calls;6 registry reads; no execution")


if __name__ == "__main__":
    main()
