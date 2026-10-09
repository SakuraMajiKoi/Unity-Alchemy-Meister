"""Static audit of the native packed-float unpack path and its x87 ldexp helpers."""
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
NATIVE_SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"

# These direct callsites include the exception/special-value arms of CRT ldexp.
# The encoded unpack domain cannot reach those arms, but every target is named.
CALL_TARGETS = {
    0x548CEF: 0x55B439,
    0x55B44C: 0x568C52,
    0x55B46D: 0x5694D1,  # __sptype
    0x55B495: 0x569C33,  # qNaN handler
    0x55B4A4: 0x568C52,
    0x55B4F6: 0x569537,
    0x55B4D2: 0x569D5E,  # __except2
    0x55B53A: 0x55AE56,  # copysign
    0x55B56C: 0x5694A4,
    0x55B5C2: 0x5694A4,
    0x55B5D2: 0x5694A4,
    0x55B5DC: 0x568C52,
    0x5695C3: 0x5694A4,
    0x5695D8: 0x5694A4,
}

FUNCTIONS = {
    0x548CC0: ("NativeBookInit431Extra", "packed 32-bit Vorbis float unpack; finite encoded domain"),
    0x55B439: ("NativeBookMath433", "CRT _ldexp; generic special/exception arms statically classified"),
    0x568C52: ("NativeBookMath433Leaves", "x87 control-word read/modify/write helper __ctrlfp"),
    0x569537: ("NativeBookMath433Leaves", "x87 exponent normalization helper used by _ldexp"),
    0x5694A4: ("NativeBookMath433Leaves", "x87 exponent field replacement helper __set_exp"),
}

CONSTANTS = {
    0x574688: "CRT _ldexp overflow/invalid arithmetic bias; exceptional arm only for unpack domain",
    0x5C7380: "CRT _ldexp overflow saturation magnitude; exceptional arm only for unpack domain",
    0x576190: "CRT _ldexp underflow scaling factor; exceptional arm only for unpack domain",
}

ALIASES = {"JE": "JZ", "JNE": "JNZ", "SAL": "SHL"}


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": digest(path.read_bytes())}


def verify_pin(ref):
    path = ROOT / ref["path"]
    assert digest(path.read_bytes()) == ref["sha256"].upper(), ref["path"]
    return path


def parse_ranges(text):
    header = text.split("DISASSEMBLY", 1)[0]
    return [(int(a, 16), int(b, 16)) for a, b in re.findall(r"\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]", header)]


def parse_ghidra(text):
    section = text.split("DISASSEMBLY", 1)[1].split("DECOMPILATION", 1)[0]
    return {
        int(addr, 16): (mnemonic.upper(), operands.strip())
        for addr, mnemonic, operands in re.findall(r"^([0-9a-fA-F]{8})[ \t]+([A-Za-z0-9]+)[ \t]*(.*)$", section, re.M)
    }


def classify_memory(ins, operand_index, op, name, base, index, displacement):
    # Capstone's x87 access flag has known false/missing writes, notably FSTP.
    # Direction here follows the instruction's architectural operand semantics.
    if op in {"FLDCW", "FLD", "FILD", "FCOMP", "FUCOMP", "FADD", "FMUL", "FDIV", "FUCOM", "FICOM"}:
        direction = "read"
    elif op in {"FST", "FSTP", "FIST", "FISTP", "FSTCW", "FNSTCW", "FNSTSW"}:
        direction = "write"
    elif op in {"MOV", "MOVZX", "MOVSX"}:
        direction = "write" if operand_index == 0 else "read"
    elif op in {"CMP", "TEST"}:
        direction = "read"
    elif op in {"AND", "OR", "XOR", "ADD", "SUB", "SHL", "SHR", "SAR", "INC", "DEC", "NEG", "NOT"}:
        direction = "read/write" if operand_index == 0 else "read"
    elif op == "LEA":
        direction = "address-only"
    else:
        raise AssertionError((hex(ins.address), op, operand_index, name))

    if base == "ebp":
        if displacement >= 8:
            region = "cdecl argument area"
        else:
            region = "stack local or saved floating-point control word"
    elif not base and not index:
        region = "absolute image constant/global"
    else:
        region = "pointer-relative memory; bounded by function arguments or local pointer provenance"

    explicit_write = op in {"FST", "FSTP", "FIST", "FISTP", "FSTCW", "FNSTCW", "MOV"} and direction in {"write", "read/write"}
    return direction, region, explicit_write


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
    args = parser.parse_args()
    output = (ROOT / args.output).resolve()
    assert output.is_relative_to(ROOT / "Tools/Artifacts") and not output.exists(), output

    image_path = ROOT / "Original Translated Game/age.exe"
    image = image_path.read_bytes()
    assert digest(image) == NATIVE_SHA
    pe = struct.unpack_from("<I", image, 0x3C)[0]
    assert image[pe:pe + 4] == b"PE\0\0"
    assert struct.unpack_from("<H", image, pe + 4)[0] == 0x14C
    optional = pe + 24
    assert struct.unpack_from("<H", image, optional)[0] == 0x10B
    image_base = struct.unpack_from("<I", image, optional + 28)[0]
    assert image_base == 0x400000
    section_table = optional + struct.unpack_from("<H", image, pe + 20)[0]
    section_count = struct.unpack_from("<H", image, pe + 6)[0]
    sections = []
    for i in range(section_count):
        row = section_table + i * 40
        name = image[row:row + 8].split(b"\0", 1)[0].decode("ascii", "replace")
        virtual_size, va, raw_size, raw = struct.unpack_from("<IIII", image, row + 8)
        characteristics = struct.unpack_from("<I", image, row + 36)[0]
        sections.append({"name": name, "va": image_base + va, "virtualSize": virtual_size,
                         "rawSize": raw_size, "raw": raw, "characteristics": characteristics})

    def locate(address, length):
        matches = []
        for section in sections:
            begin = section["va"]
            extent = min(section["virtualSize"], section["rawSize"])
            if begin <= address and address + length <= begin + extent:
                raw = section["raw"] + address - begin
                writable = bool(section["characteristics"] & 0x80000000)
                matches.append((section, raw, writable))
        assert len(matches) == 1, (hex(address), length, len(matches))
        return matches[0]

    decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
    decoder.detail = True
    evidence = [pin(image_path)]
    instructions_out, spans, calls, branches, memory = [], [], [], [], []
    global_reads = {}
    all_addresses = set()
    instruction_count = 0
    function_ranges = {}
    function_calls = {}

    for entry, (folder, meaning) in FUNCTIONS.items():
        identity = ART / folder / "identity.json"
        manifest = json.loads(identity.read_text(encoding="utf-8-sig"))
        assert manifest["status"] == "PASS_STATIC_EXPORT" and manifest["originalSha256"] == NATIVE_SHA
        for ref in manifest["files"]:
            verify_pin(ref)
        listing = ART / folder / f"function-{entry:08X}.txt"
        text = listing.read_text(encoding="utf-8-sig")
        ghidra = parse_ghidra(text)
        ranges = parse_ranges(text)
        assert ranges and sorted(ghidra) == sorted(ghidra.keys())
        function_ranges[entry] = ranges
        function_calls[entry] = []
        evidence.extend([pin(identity), pin(listing)])
        this_function_addresses = set()

        for start, end in ranges:
            raw, length = locate(start, end - start + 1)[1], end - start + 1
            code = image[raw:raw + length]
            decoded = list(decoder.disasm(code, start))
            assert sum(ins.size for ins in decoded) == length, hex(start)
            spans.append({"function": entry, "start": start, "end": end, "rawOffset": raw,
                          "length": length, "sha256": digest(code), "instructionCount": len(decoded)})
            for ins in decoded:
                addr = ins.address
                op = ins.mnemonic.upper()
                # Ghidra combines architectural FWAIT+FNSTCW as FSTCW;
                # Capstone emits both original byte instructions separately.
                if addr == 0x568C58:
                    assert op == "WAIT" and bytes(ins.bytes) == b"\x9B" and ghidra[addr][0] == "FSTCW"
                    gh_op, gh_operands = ghidra[addr]
                elif addr == 0x568C59:
                    assert op == "FNSTCW" and ghidra[addr-1][0] == "FSTCW"
                    gh_op, gh_operands = ghidra[addr-1]
                else:
                    assert addr in ghidra, (hex(addr), "address absent from Ghidra listing")
                    gh_op, gh_operands = ghidra[addr]
                    assert ALIASES.get(op, op) == ALIASES.get(gh_op, gh_op), (hex(addr), op, gh_op)
                instruction_count += 1
                all_addresses.add(addr)
                this_function_addresses.add(addr)
                ins_record = {"function": entry, "address": addr, "rawOffset": raw + addr - start,
                              "bytes": bytes(ins.bytes).hex().upper(), "mnemonic": op,
                              "operands": ins.op_str, "ghidraOperands": gh_operands}
                instructions_out.append(ins_record)

                if op == "CALL":
                    assert ins.operands[0].type == X86_OP_IMM, (hex(addr), "indirect call")
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert CALL_TARGETS.get(addr) == target, (hex(addr), hex(target), CALL_TARGETS.get(addr))
                    assert int(gh_operands, 16) == target
                    call = {"function": entry, "instruction": addr, "site": addr, "target": target,
                            "displacementOffset": ins.imm_offset, "displacementSize": ins.imm_size,
                            "targetClass": ("audited function" if target in FUNCTIONS else
                                            "known CRT special/exception helper, outside requested closure")}
                    assert ins.imm_size == 4 and ins.imm_offset == 1
                    calls.append(call)
                    function_calls[entry].append(call)
                elif op.startswith("J"):
                    assert ins.operands[0].type == X86_OP_IMM
                    target = ins.operands[0].imm & 0xFFFFFFFF
                    assert int(gh_operands, 16) == target, (hex(addr), gh_operands, hex(target))
                    branches.append({"function": entry, "site": addr, "target": target})

                for operand_index, operand in enumerate(ins.operands):
                    if operand.type != X86_OP_MEM:
                        continue
                    memop = operand.mem
                    base = ins.reg_name(memop.base) or ""
                    index = ins.reg_name(memop.index) or ""
                    displacement = memop.disp if memop.disp < 0x80000000 else memop.disp - 0x100000000
                    direction, region, explicit_write = classify_memory(ins, operand_index, op, ins.op_str,
                                                                        base, index, displacement)
                    assert not memop.segment and not index and operand.size in (1,2,4,8)
                    if base == "ebp":
                        assert -8 <= displacement <= 16
                    elif base == "esp":
                        assert 0 <= displacement <= 16
                    elif base == "eax":
                        assert addr == 0x5695F6 and displacement == 0 and operand.size == 4 and direction == "write"
                        region = "owned frexp exponent output pointer"
                    else:
                        assert not base and (memop.disp & 0xFFFFFFFF) in CONSTANTS
                    rec = {"function": entry, "site": addr, "operandIndex": operand_index,
                           "base": base, "index": index, "scale": memop.scale,
                           "displacement": displacement, "size": operand.size,
                           "capstoneAccess": operand.access, "architecturalDirection": direction,
                           "explicitArchitecturalWrite": explicit_write, "regionClass": region}
                    memory.append(rec)
                    if not base and not index:
                        va = displacement & 0xFFFFFFFF
                        section, raw_global, writable = locate(va, operand.size)
                        assert va in CONSTANTS and operand.size == 8, (hex(va), "unclassified global")
                        assert direction == "read", (hex(addr), hex(va), direction)
                        key = (va, operand.size)
                        global_reads[key] = {"function": entry, "instruction": addr, "site": addr, "address": va, "displacementOffset": ins.disp_offset,
                                             "rawOffset": raw_global, "length": operand.size,
                                             "sha256": digest(image[raw_global:raw_global + operand.size]),
                                             "section": section["name"], "originalSectionWritable": writable, "liveNativeValueKnown": False, "ownedSnapshotReadOnly": True}

        assert this_function_addresses == set(ghidra) | ({0x568C59} if entry == 0x568C52 else set()), (hex(entry), "Ghidra/listing address set differs")

    assert set(CALL_TARGETS) == {call["site"] for call in calls}, "callsite inventory incomplete"
    assert all(b["target"] in all_addresses for b in branches), "branch leaves audited function ranges"

    # Preserve explicit raw snapshots of all constants named in the CRT source
    # audit even when the encoded domain cannot take their instruction paths.
    snapshots = []
    for address, semantic in CONSTANTS.items():
        section, raw, writable = locate(address, 8)
        assert writable  # private file snapshot, never claimed original live constant
        snapshots.append({"address": address, "rawOffset": raw, "length": 8,
                          "sha256": digest(image[raw:raw + 8]), "bytes": image[raw:raw + 8].hex().upper(),
                          "section": section["name"], "originalSectionWritable": writable, "liveNativeValueKnown": False, "ownedSnapshotReadOnly": True, "semantic": semantic,
                          "executedByEncodedDomain": False})
    for snapshot in snapshots:
        assert any(c["address"] == snapshot["address"] for c in snapshots)

    public = ART / "NativeCodec381Sources"
    public_identity = public / "identity.json"
    public_manifest = json.loads(public_identity.read_text(encoding="utf-8-sig"))
    assert public_manifest["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
    for ref in public_manifest["files"]:
        verify_pin(ref)
    evidence.append(pin(public_identity))
    for relative in ("vorbis/lib/sharedbook.c", "vorbis/lib/codebook.h", "vorbis/COPYING"):
        evidence.append(pin(public / relative))

    result = {
        "status": "PASS_STATIC_NATIVE_FLOAT_UNPACK_AUDIT",
        "originalSha256": NATIVE_SHA,
        "scope": "Static raw-PE/Capstone/Ghidra audit only; no native process, code execution, asset decoding, or runtime parity claim.",
        "encodedInputDomain": {
            "mantissaMagnitude": [0, 2097151], "sign": "bit31; sign applies only to mantissa",
            "packedExponentField": [0, 1023], "ldexpExponent": [-788, 235],
            "resultClass": "finite binary64 zero or normal values; no subnormals, infinities, NaNs, overflow, or underflow",
            "reason": "mantissa=packed&0x1fffff; exponent=((packed>>21)&0x3ff)-0x314; smallest nonzero magnitude is 2^-788, above binary64 normal minimum 2^-1022; largest is below overflow. _ldexp frexp normalization adds at most 22 to that exponent.",
            "ldexpExecutedBehavior": "normal __ctrlfp entry, zero early-return or __frexp/__set_exp normal path, and __ctrlfp restoration; generic NaN/Inf/subnormal/overflow/underflow/exception-handler/copy-sign paths remain statically classified and unexecuted.",
        },
        "spans": spans,
        "instructionCount": instruction_count,
        "instructions": instructions_out,
        "directCalls": calls,
        "indirectCalls": [],
        "branchTargets": branches,
        "memoryAccesses": memory,
        "globalReads": list(global_reads.values()),
        "constants": snapshots,
        "evidence": evidence,
        "unresolved": [
            "Static control-flow/domain reasoning is not native execution or a bit-exact oracle comparison.",
            "No hardware x87 control-word or CRT exception-state sample was collected; the audited path itself writes/restores the control word.",
            "Indirect/import calls are absent from the audited instruction ranges; named CRT helper targets outside the requested closure are not recursively audited.",
        ],
    }
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(f"PASS_STATIC_NATIVE_FLOAT_UNPACK_AUDIT: {instruction_count} instructions; {len(calls)} direct calls; no execution")


if __name__ == "__main__":
    main()
