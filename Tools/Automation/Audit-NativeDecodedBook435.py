"""Static raw-PE/Capstone audit for native decoded-book setup and unquantize."""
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

FUNCTIONS = {
    0x5495A0: ("NativeCodecInit429", 323, "decode codebook init; x86 codebook44 output and aligned native stack"),
    0x548F20: ("NativeBookInit431", 401, "maptype1/2 native unquantize; x86 staticbook52 input and float output"),
}

# Exact call-site census from the pinned export listings. No indirect call is
# accepted. Targets outside these two entries are named native/CRT helpers.
CALLS = {
    0x5495BC: 0x556A50, 0x5495F3: 0x548D00, 0x549608: 0x55CA90,
    0x54961A: 0x549450, 0x549630: 0x556EAE, 0x54964A: 0x549520,
    0x54966E: 0x55BF30, 0x549679: 0x55CA90, 0x549685: 0x55C713,
    0x5496DD: 0x55B5EB, 0x5496E8: 0x548F20, 0x5496F4: 0x55C713,
    0x549725: 0x55C713, 0x549764: 0x548CA0, 0x54979B: 0x55CA45,
    0x5497D2: 0x549520, 0x549858: 0x549520, 0x549907: 0x556EAE,
    0x548F44: 0x548CC0, 0x548F50: 0x548CC0, 0x548F63: 0x55CA45,
    0x54913D: 0x548EB0,
}

COMPARATOR_PUSH = {"site": 0x549665, "address": 0x549580}
EXPECTED_SIZES = {0x5495A0: 0x2C, 0x548F20: 0x24}
STATICBOOK_FIELDS = {
    0x00: "dim", 0x04: "entries", 0x08: "lengthlist pointer",
    0x0C: "maptype", 0x10: "packed q_min", 0x14: "packed q_delta",
    0x18: "q_quant", 0x1C: "q_sequencep", 0x20: "quantlist pointer",
    0x24: "nearest_tree pointer", 0x28: "thresh_tree pointer",
    0x2C: "pigeon_tree pointer", 0x30: "allocedp",
}
CODEBOOK_FIELDS = {
    0x00: "dim", 0x04: "entries", 0x08: "used_entries", 0x0C: "static codebook pointer",
    0x10: "valuelist pointer", 0x14: "codelist pointer", 0x18: "dec_index pointer",
    0x1C: "dec_codelengths pointer", 0x20: "dec_firsttable pointer",
    0x24: "dec_firsttablen", 0x28: "dec_maxlength",
}
ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL", "JB": "JC", "JAE": "JNC"}


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


def verify_ref(ref):
    path = ROOT / ref["path"]
    assert sha(path.read_bytes()) == ref["sha256"].upper(), ref["path"]
    return path


def ranges_from(text):
    header = text.split("DISASSEMBLY", 1)[0]
    return [(int(a, 16), int(b, 16)) for a, b in re.findall(r"\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]", header)]


def ghidra_insns(text):
    body = text.split("DISASSEMBLY", 1)[1].split("DECOMPILATION", 1)[0]
    return {int(a, 16): (m.upper(), args.strip()) for a, m, args in
            re.findall(r"^([0-9a-fA-F]{8})[ \t]+([A-Za-z0-9]+)[ \t]*(.*)$", body, re.M)}


def signed32(value):
    return value if value < 0x80000000 else value - 0x100000000


def memory_semantics(entry, ins, operand, operand_index):
    op = ins.mnemonic.upper()
    mem = operand.mem
    base = ins.reg_name(mem.base) or ""
    index = ins.reg_name(mem.index) or ""
    disp = signed32(mem.disp & 0xFFFFFFFF)
    scale = mem.scale
    if op in {"LEA"}:
        direction = "address calculation; no memory access"
    elif op in {"FLD", "FILD", "FCOMP", "FUCOMP", "FADD", "FMUL", "FDIV", "FICOM"}:
        direction = "read"
    elif op in {"FST", "FSTP", "FIST", "FISTP"}:
        direction = "write"
    elif op in {"MOV", "MOVZX", "MOVSX"}:
        direction = "write" if operand_index == 0 else "read"
    elif op in {"CMP", "TEST", "IMUL"}:
        direction = "read"
    elif op in {"AND", "OR", "XOR", "ADD", "SUB", "SHL", "SHR", "SAR", "INC", "DEC", "NEG", "NOT"}:
        direction = "read/write" if operand_index == 0 else "read"
    else:
        raise AssertionError((hex(ins.address), op, ins.op_str))

    explicit_write = direction in {"write", "read/write"} and op in {
        "MOV", "MOVZX", "MOVSX", "FST", "FSTP", "FIST", "FISTP", "AND", "OR", "XOR",
        "ADD", "SUB", "SHL", "SHR", "SAR", "INC", "DEC", "NEG", "NOT"
    }

    if entry == 0x5495A0 and base == "esi" and not index and disp in CODEBOOK_FIELDS:
        semantics = "destination codebook44 field: " + CODEBOOK_FIELDS[disp]
        bounds = "field address within 0x2c-byte codebook object"
    elif (entry == 0x5495A0 and base == "ebx" and not index and disp in STATICBOOK_FIELDS
          and (ins.address < 0x549640 or 0x54965F <= ins.address < 0x5497A0)):
        semantics = "source staticbook52 field: " + STATICBOOK_FIELDS[disp]
        bounds = "field address within 0x34-byte public/native static codebook ABI"
    elif (entry == 0x548F20 and base == "edi" and not index and disp in STATICBOOK_FIELDS
          and (ins.address <= 0x548FCA or 0x5490C5 <= ins.address <= 0x5490DB)):
        semantics = "source staticbook52 field: " + STATICBOOK_FIELDS[disp]
        bounds = "field address within 0x34-byte public/native static codebook ABI"
    elif base == "ebp":
        if disp >= 8:
            semantics = "cdecl argument slot"
            bounds = "fixed argument offset; pointee bounds depend on caller contract"
        else:
            semantics = "stack local/spill"
            frame = 0x1C if entry == 0x5495A0 else 0x24
            bounds = f"fixed EBP-relative slot within declared 0x{frame:x}-byte frame; dynamic alloca is ESP-relative"
    elif base == "esp":
        semantics = "outgoing call arguments, aligned scratch, or dynamic alloca spill"
        bounds = "frame plus helper-owned 16-byte alignment/probe contract; see pinned 410 stack audit"
    elif entry == 0x5495A0 and base in {"eax", "ecx", "edx", "ebx", "edi"}:
        semantics = "pointer-derived decode temporary or input/output array; indexed width/stride recorded"
        bounds = "used-entry or 1<<dec_firsttablen table bounds on normal valid-book path; allocator/null/failure edges remain trap-only"
    elif entry == 0x548F20 and base in {"eax", "ecx", "edx", "esi"}:
        semantics = "pointer-derived quantlist/lengthlist/value output array; indexed width/stride recorded"
        bounds = "maptype1 quantvals or maptype2 dim*entries input bounds; output is dim*n calloc, sparse remap uses used-entry count; invalid/null/failure edges trap-only"
    else:
        semantics = "pointer-relative object/array access; provenance not uniquely resolved from this operand alone"
        bounds = "requires supported caller-owned pointer and valid codec dimensions/counts; no generic bounds proof"

    return {"base": base, "index": index, "displacement": disp, "scale": scale,
            "mnemonic": op,
            "operandSize": operand.size, "capstoneAccess": operand.access,
            "architecturalDirection": direction,
            "explicitArchitecturalWrite": explicit_write,
            "semantics": semantics, "bounds": bounds}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--output", required=True)
    output = (ROOT / ap.parse_args().output).resolve()
    assert output.is_relative_to(ROOT / "Tools/Artifacts") and not output.exists(), output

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

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    evidence = [pin(original)]
    spans, instructions, calls, branches, globals_out, memories = [], [], [], [], [], []
    covered_global_sites = set()
    all_addresses = set()
    total = 0

    for entry, (folder, expected_count, purpose) in FUNCTIONS.items():
        identity = ART / folder / "identity.json"
        manifest = json.loads(identity.read_text(encoding="utf-8-sig"))
        assert manifest["status"] == "PASS_STATIC_EXPORT" and manifest["originalSha256"] == SHA
        refs = manifest["files"]
        for ref in refs:
            verify_ref(ref)
        listing = ART / folder / f"function-{entry:08X}.txt"
        text = listing.read_text(encoding="utf-8-sig")
        gh = ghidra_insns(text)
        declared_ranges = ranges_from(text)
        assert len(declared_ranges) == 1, (hex(entry), declared_ranges)
        evidence.extend([pin(identity), pin(listing)])
        local_addresses = set()
        local_count = 0
        for start, end in declared_ranges:
            raw = locate(start, end - start + 1)[1]
            code = image[raw:raw + end - start + 1]
            decoded = list(decoder.disasm(code, start))
            assert sum(i.size for i in decoded) == len(code)
            spans.append({"entry": entry, "purpose": purpose, "start": start, "end": end,
                          "rawOffset": raw, "length": len(code), "sha256": sha(code),
                          "instructionCount": len(decoded)})
            for ins in decoded:
                addr = ins.address
                assert addr in gh, (hex(addr), "absent from Ghidra listing")
                op = ins.mnemonic.upper()
                ghop, ghargs = gh[addr]
                assert ALIASES.get(op, op) == ALIASES.get(ghop, ghop), (hex(addr), op, ghop)
                total += 1
                local_count += 1
                local_addresses.add(addr)
                all_addresses.add(addr)
                instructions.append({"function": entry, "address": addr, "rawOffset": raw + addr - start,
                                     "bytes": bytes(ins.bytes).hex().upper(), "mnemonic": op,
                                     "operands": ins.op_str, "ghidraOperands": ghargs})

                if op == "CALL":
                    assert ins.operands[0].type == X86_OP_IMM, (hex(addr), "indirect call")
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert CALLS.get(addr) == target and int(ghargs, 16) == target, (hex(addr), hex(target))
                    assert ins.imm_size == 4 and ins.imm_offset == 1
                    calls.append({"function": entry, "instruction": addr, "site": addr, "target": target,
                                  "displacementOffset": ins.imm_offset,
                                  "classification": "audited entry" if target in FUNCTIONS else "pinned native/CRT helper; dependency not recursively executed by this audit"})
                elif op.startswith("J"):
                    assert ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert int(ghargs, 16) == target
                    branches.append({"function": entry, "instruction": addr, "site": addr, "target": target,
                                     "internal": start <= target <= end,
                                     "edgePolicy": "preserve native branch; allocator/math/cookie failure edges require owned trap"})

                if op == "PUSH" and ins.operands and ins.operands[0].type == X86_OP_IMM:
                    immediate = ins.operands[0].imm & 0xFFFFFFFF
                    if addr == COMPARATOR_PUSH["site"]:
                        assert immediate == COMPARATOR_PUSH["address"]
                        instructions[-1]["embeddedAddress"] = {"value": immediate, "displacementOffset": ins.imm_offset, "semantic": "native qsort comparator"}

                for operand_index, operand in enumerate(ins.operands):
                    if operand.type != X86_OP_MEM:
                        continue
                    assert not operand.mem.segment and operand.size in (1,4)
                    sem = memory_semantics(entry, ins, operand, operand_index)
                    assert sem['base'] in ('','ebp','esp','eax','ecx','edx','esi','edi','ebx')
                    if sem['base']=='ebp':
                        assert not sem['index'] and -40<=sem['displacement']<=16
                    if not sem['base'] and not sem['index']:
                        assert ins.address==0x5495A6 and operand.mem.disp==0x5C6750 and operand.size==4 and operand.access==1
                    sem.update({"function": entry, "site": addr, "operandIndex": operand_index,
                                "operandText": ins.op_str})
                    memories.append(sem)
                    if not sem["base"] and not sem["index"]:
                        va = sem["displacement"] & 0xFFFFFFFF
                        section, raw_global = locate(va, sem["operandSize"])
                        writes = bool(section["characteristics"] & 0x80000000)
                        global_rec = {"function": entry, "instruction": addr, "site": addr, "address": va, "displacementOffset": ins.disp_offset,
                                      "rawOffset": raw_global, "length": sem["operandSize"],
                                      "sha256": sha(image[raw_global:raw_global + sem["operandSize"]]),
                                      "section": section["name"], "sectionWritable": writes,
                                      "direction": sem["architecturalDirection"]}
                        globals_out.append(global_rec)
                        covered_global_sites.add(addr)

        assert local_count == expected_count, (hex(entry), local_count, expected_count)
        assert local_addresses == set(gh), (hex(entry), "Ghidra address coverage mismatch")

    assert total == 724
    assert {c["site"] for c in calls} == set(CALLS), "direct call inventory mismatch"
    assert all(b["target"] in all_addresses for b in branches if b["internal"])
    assert [m for m in memories if m["mnemonic"] == "FSTP" and m["explicitArchitecturalWrite"]], "FSTP stores must be explicit architectural writes"
    assert len([g for g in globals_out if g["address"] == 0x5C6750]) == 1

    # qsort comparator is passed as an immediate code pointer, rather than a
    # function pointer loaded from mutable state.
    comparator = next(i for i in instructions if i["address"] == COMPARATOR_PUSH["site"])
    assert comparator["embeddedAddress"]["value"] == COMPARATOR_PUSH["address"]
    qsort = next(c for c in calls if c["site"] == 0x54966E)
    assert qsort["target"] == 0x55BF30

    public = ART / "NativeCodec381Sources"
    public_identity = public / "identity.json"
    pub = json.loads(public_identity.read_text(encoding="utf-8-sig"))
    assert pub["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    for ref in pub["files"]:
        verify_ref(ref)
    evidence.append(pin(public_identity))
    for relative in ("vorbis/lib/sharedbook.c", "vorbis/lib/codebook.h", "vorbis/COPYING"):
        evidence.append(pin(public / relative))

    frozen = []
    for name, status in (("NativeBookSetup432Acceptance.json", "PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE"),
                         ("NativeFloatUnpack434Acceptance.json", "PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE"),
                         ("NativeBook407Acceptance.json", "PASS_SCOPED_HUFFMAN_ENTRY_ORACLE")):
        path = ART / name
        acceptance = json.loads(path.read_text(encoding="utf-8-sig"))
        assert acceptance["status"] == status, (name, acceptance.get("status"))
        ref = pin(path)
        evidence.append(ref)
        frozen.append({"path": ref["path"], "sha256": ref["sha256"], "status": status,
                       "scope": acceptance.get("scope", "")})

    stack_path = ART / "NativeStrided410CompleteAudit/audit.json"
    stack = json.loads(stack_path.read_text(encoding="utf-8-sig"))
    assert stack["status"] == "PASS_STATIC_STRIDED_STACK_AUDIT" and stack["originalSha256"] == SHA
    stack_pin = pin(stack_path)
    evidence.append(stack_pin)
    cookie = stack["cookie"]
    assert cookie["start"] == 0x5C6750 and cookie["length"] == 4
    cookie_raw = cookie["rawOffset"]
    assert sha(image[cookie_raw:cookie_raw + 4]) == cookie["sha256"]
    cookie_record = {"address": cookie["start"], "rawOffset": cookie_raw, "length": 4,
                     "sha256": cookie["sha256"], "sectionWritable": cookie["originalSectionWritable"],
                     "semantics": "mutable image security-cookie snapshot read by native setup; live initialized value unknown",
                     "stackAudit": stack_pin}

    result = {
        "status": "PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT",
        "originalSha256": SHA,
        "spans": spans,
        "instructionCount": total,
        "directCalls": calls,
        "branchTargets": branches,
        "embeddedAddresses": [{"instruction": COMPARATOR_PUSH["site"], "site": COMPARATOR_PUSH["site"], "address": COMPARATOR_PUSH["address"], "displacementOffset": comparator["embeddedAddress"]["displacementOffset"],
                               "rawOffset": instructions[[i["address"] for i in instructions].index(COMPARATOR_PUSH["site"])]["rawOffset"],
                               "semantics": "qsort comparator argument; public sort32a shape; native qsort helper 0055BF30"}],
        "globalReads": globals_out,
        "cookieSnapshot": cookie_record,
        "memoryOperands": memories,
        "nativeLayouts": {
            "staticbook52": {"size": 0x34, "fields": STATICBOOK_FIELDS,
                             "provenance": "public1.0 codebook.h; native 00548F20 field reads / 005495A0 source pointer offsets"},
            "codebook44": {"size": 0x2C, "fields": CODEBOOK_FIELDS,
                           "provenance": "public1.0 codebook.h; native 005495A0 destination writes and 00549450 clear contract"},
            "declaration": "Names include decimal byte sizes: staticbook52=0x34 bytes; codebook44=0x2c bytes.",
        },
        "nativeDependencyContracts": {
            "canonicalWords": {"helper": 0x548D00, "source": "public1.0 sharedbook.c _make_words", "boundary": "overfull returns null; lengths outside codec domain or malformed input require typed trap"},
            "bitReverse": {"helper": 0x549520, "callSites": [0x54964A, 0x5497D2, 0x549858], "contract": "native custom-ECX reverse/helper behavior is separately pinned by NativeBook407 acceptance; preserve the native helper/calling convention"},
            "ilog": {"helper": 0x548CA0, "callSite": 0x549764, "contract": "unsigned stack argument bit length"},
            "maptype1Quantvals": {"helper": 0x548EB0, "callSite": 0x54913D, "contract": "initial power/floor helpers are unresolved; dispatch maptype1 math to owned typed trap until audited"},
            "alloca": {"helper": 0x55CA90, "callSites": [0x549608, 0x549679], "contract": "aligned stack pointer and page probe use frozen NativeStrided410CompleteAudit; require owned writable stack/probe region"},
            "qsort": {"helper": 0x55BF30, "callSite": 0x54966E, "comparator": 0x549580, "contract": "native cdecl comparator pointer is passed as immediate; comparator equality/uniqueness assumptions remain from 431"},
            "allocation": {"helpers": [0x55C713, 0x55CA45], "contract": "private CRT allocator; failure/null paths remain explicit typed trap, no generic success/default behavior"},
            "unquantize": {"helper": 0x548F20, "maptype0": "returns null; root call treats that as no value mapping", "maptype1": "uses unresolved 00548EB0 quantvals helper", "maptype2": "direct dim*entries quantlist indexing", "otherMaptypes": "returns null"},
        },
        "frozenEvidence": frozen,
        "stackAudit": stack_pin,
        "evidence": evidence,
        "scope": "Static raw bytes, decoded instruction/listing coverage, call/branch/global/memory metadata only. No native code execution, fixture parsing, original process, Unity/C3 integration, or generated source/codebook payload.",
        "safetyBoundaries": [
            "Preserve every branch including canonical-word failure, maptype rejection, sparse skips, zero-entry loops, allocation failure, qsort setup, table generation, and security-cookie failure; failure edges must terminate in an owned typed trap and never return fabricated success.",
            "Normal source layout is 0x34-byte staticbook52 and destination is 0x2c-byte codebook44; native/public field correspondence is pinned by operand offsets and public header.",
            "Dynamic arrays are bounded only under valid positive entries/dimensions and successful owned allocations: sparse vectors by used_entries, source lengths by entries, maptype2 quantlist by dim*entries, unquantized output by dim*n, decode table by 1<<firstbits where firstbits is clamped 5..8.",
            "The NativeBook407 reverse-helper proof and 410 stack proof are scoped supporting artifacts, not proof of the CRT allocator, math helpers, live native cookie, or production integration.",
        ],
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT: {total} instructions; {len(calls)} direct calls; no execution")


if __name__ == "__main__":
    main()
