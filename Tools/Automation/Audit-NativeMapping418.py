"""Static bounded audit of native mapping dispatch; never executes age.exe."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct

import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM, X86_OP_REG


ROOT = Path.cwd()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
ORIGINAL_SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
FUNCTION = ART / "NativeMapping387Functions/function-005524C0.txt"
IDENTITY = FUNCTION.parent / "identity.json"
SPANS = [(0x5524C0, 0x552546), (0x552550, 0x5525C5), (0x5525D0, 0x5529AA)]
DIRECT_TARGETS = {0x55CA90, 0x556A50, 0x550620, 0x54F920, 0x556EAE}
INDIRECT = {0x55257D: 0x14, 0x552691: 0x1C, 0x552914: 0x18}
REGISTRY_ADDRESSES = {0x5BFDD0: 2, 0x5BFDD8: 1}
COOKIE_ADDRESS = 0x5C6750
ALLOWED_OPS = set('ADD CALL CDQ CMP DEC FADDP FCOM FLD FLDZ FNSTSW FST FSTP FSUBP FSUBRP FXCH INC JGE JL JLE JMP JNS JNE JS JE LEA MOV POP PUSH RET SAR SETNE SHR STOSD SUB TEST XOR'.split())


def sha(blob):
    return hashlib.sha256(blob).hexdigest().upper()


def pin(path):
    blob = path.read_bytes()
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(blob)}


parser = argparse.ArgumentParser()
parser.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
args = parser.parse_args()
output = (ROOT / args.output).resolve()
assert output.is_relative_to((ROOT / "Tools/Artifacts").resolve()) and not output.exists()

# Read-only byte identity and PE layout; no loader, mapping, or execution.
image = (ROOT / "Original Translated Game/age.exe").read_bytes()
assert sha(image) == ORIGINAL_SHA
pe = struct.unpack_from("<I", image, 60)[0]
assert image[pe:pe + 4] == b"PE\0\0" and struct.unpack_from("<H", image, pe + 4)[0] == 0x14C
base = struct.unpack_from("<I", image, pe + 24 + 28)[0]
assert base == 0x400000
section_table = pe + 24 + struct.unpack_from("<H", image, pe + 20)[0]
sections = []
for i in range(struct.unpack_from("<H", image, pe + 6)[0]):
    _, va, virtual_size, raw = struct.unpack_from("<IIII", image, section_table + i * 40 + 8)
    flags = struct.unpack_from("<I", image, section_table + i * 40 + 36)[0]
    sections.append((base + va, virtual_size, raw, flags))


def locate(address, size):
    found = [(raw + address - start, flags) for start, length, raw, flags in sections
             if start <= address and address + size <= start + length]
    assert len(found) == 1 and found[0][0] + size <= len(image)
    return found[0]


identity = json.loads(IDENTITY.read_text(encoding="utf-8-sig"))
assert identity["status"] == "PASS_STATIC_EXPORT" and identity["originalSha256"] == ORIGINAL_SHA
ref = next(item for item in identity["files"] if Path(item["path"]).name == FUNCTION.name)
assert pin(FUNCTION)["sha256"] == ref["sha256"]
listing = FUNCTION.read_text(encoding="utf-8-sig")
span_text = "body=[[" + "] [".join(f"{a:08x}, {b:08x}" for a, b in SPANS) + "]]"
assert span_text in listing
rows = {}
for line in listing.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0].splitlines():
    match = re.fullmatch(r"([0-9a-fA-F]{8})\s+(\S+)\s*(.*)", line)
    if match:
        rows[int(match[1], 16)] = (match[2].upper(), match[3])
    else:
        assert not line.strip()

decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions = []
span_records = []
for start, end in SPANS:
    raw, flags = locate(start, end - start + 1)
    assert flags & 0x20000000
    code = image[raw:raw + end - start + 1]
    decoded = list(decoder.disasm(code, start))
    cursor = start
    for ins in decoded:
        assert ins.address == cursor
        cursor += ins.size
    assert cursor == end + 1
    instructions.extend(decoded)
    span_records.append({"start": start, "end": end, "rawOffset": raw,
                         "length": len(code), "sha256": sha(code),
                         "instructions": len(decoded)})
assert len(instructions) == len(rows)

direct_calls, indirect_calls, reads, writes, branch_targets = [], [], [], [], []
op_histogram = {}
for ins in instructions:
    gh, args_text = rows[ins.address]
    mnemonic = ins.mnemonic.upper()
    op = mnemonic.replace("REP ", "")
    gh_op = gh.replace(".REP", "")
    assert op == {"JZ": "JE", "JNZ": "JNE", "SETNZ": "SETNE"}.get(gh_op, gh_op) and op in ALLOWED_OPS, (hex(ins.address), mnemonic, gh)
    op_histogram[mnemonic] = op_histogram.get(mnemonic, 0) + 1
    if mnemonic.startswith("CALL") or mnemonic.startswith("J"):
        assert len(ins.operands) == 1
        operand = ins.operands[0]
        if operand.type == X86_OP_MEM or (operand.type == X86_OP_REG and mnemonic.startswith("CALL")):
            assert mnemonic.startswith("CALL") and ins.address in INDIRECT
            if operand.type == X86_OP_REG:
                assert ins.reg_name(operand.reg) == "ecx"
            else:
                assert ins.reg_name(operand.mem.base) == "ebp" and not operand.mem.index
                assert operand.mem.disp == INDIRECT[ins.address]
            indirect_calls.append({"instruction": ins.address, "register": "ecx",
                                   "bundleSlotOffset": INDIRECT[ins.address]})
        else:
            assert operand.type == X86_OP_IMM
            target = operand.imm
            assert target == int(args_text, 16)
            if mnemonic.startswith("CALL"):
                assert target in DIRECT_TARGETS and ins.imm_size == 4
                direct_calls.append({"instruction": ins.address, "target": target,
                                     "displacementOffset": ins.imm_offset})
            else:
                assert target in rows, (hex(ins.address), hex(target))
                branch_targets.append({"instruction": ins.address, "target": target})
    for operand in ins.operands:
        if operand.type != X86_OP_MEM:
            continue
        mem = operand.mem
        if op == "STOSD":
            # REP STOSD is the one explicit ES:EDI destination in this body.
            assert ins.address == 0x55298A and ins.prefix[0] == 0xF3
            assert ins.reg_name(mem.base) == "edi" and ins.reg_name(mem.segment) == "es"
            writes.append({"instruction": ins.address, "mnemonic": mnemonic,
                           "segment": ins.reg_name(mem.segment), "base": "edi",
                           "implicitCountRegister": "ecx"})
            continue
        assert not mem.segment, (hex(ins.address), mem.segment)
        absolute = not mem.base and not mem.index
        if absolute and mem.disp == COOKIE_ADDRESS:
            assert ins.address == 0x5524C6 and mnemonic == "MOV" and not operand.access & CS_AC_WRITE
            reads.append({"instruction": ins.address, "address": mem.disp,
                          "displacementOffset": ins.disp_offset, "kind": "security-cookie"})
            continue
        if mem.disp in REGISTRY_ADDRESSES:
            assert mnemonic == "MOV" and not operand.access & CS_AC_WRITE
            assert not mem.base and ins.reg_name(mem.index) == "edx" and mem.scale == 4 and ins.disp_size == 4
            reads.append({"instruction": ins.address, "address": mem.disp,
                          "displacementOffset": ins.disp_offset, "kind": "indexed-registry"})
            continue
        assert mem.base or (mnemonic == "LEA" and mem.index), (hex(ins.address), mnemonic, mem.disp)
        if op != "LEA" and operand.access & CS_AC_WRITE:
            assert mnemonic in {"MOV", "ADD", "SUB", "INC", "DEC", "FST", "FSTP", "STOSD"}, (hex(ins.address),mnemonic)
            if mnemonic == "SUB":
                assert ins.address == 0x5528BE and ins.reg_name(mem.base) == "ebp" and not mem.index and mem.disp == -16
            writes.append({"instruction": ins.address, "mnemonic": mnemonic,
                           "base": ins.reg_name(mem.base) if mem.base else None,
                           "index": ins.reg_name(mem.index) if mem.index else None,
                           "displacement": mem.disp})

assert len(direct_calls) == 8
assert {call["target"] for call in direct_calls} == DIRECT_TARGETS
assert sum(call["target"] == 0x55CA90 for call in direct_calls) == 4
assert len(indirect_calls) == 3
assert {call["instruction"] for call in indirect_calls} == set(INDIRECT)
assert [sum(r["address"] == address for r in reads) for address in REGISTRY_ADDRESSES] == [2, 1]
assert sum(r["address"] == COOKIE_ADDRESS for r in reads) == 1

# Retain and verify prior bounded leaves and the exact static audit evidence.
dependency_names = [
    "NativeWindow389Acceptance.json", "NativeMdct391Acceptance.json",
    "NativeWindowCoefficients396Acceptance.json", "NativeMdctCoefficients398Acceptance.json",
    "NativeFloorInverse415Acceptance.json", "NativeResidue417Acceptance.json",
    "NativeStrided411Acceptance.json",
]
evidence = [pin(FUNCTION), pin(IDENTITY)]
for name in dependency_names:
    manifest = ART / name
    payload = json.loads(manifest.read_text(encoding="utf-8-sig"))
    assert payload["status"].startswith("PASS_SCOPED_")
    for section in ("sources", "static", "reports", "regressions"):
        for item in payload.get(section, []):
            path = ROOT / item["path"]
            assert pin(path)["sha256"] == item["sha256"], (name, section, item["path"])
    evidence.append(pin(manifest))

result = {
    "status": "PASS_STATIC_MAPPING_AUDIT",
    "originalSha256": ORIGINAL_SHA,
    "spans": span_records,
    "instructionCount": len(instructions),
    "mnemonicCounts": op_histogram,
    "directCalls": direct_calls,
    "indirectCalls": indirect_calls,
    "registryReads": [r for r in reads if r["kind"] == "indexed-registry"],
    "cookieReads": [r for r in reads if r["kind"] == "security-cookie"],
    "branchTargets": branch_targets,
    "memoryWrites": writes,
    "evidence": evidence,
    "scope": "Static instruction audit only. No original mapping function, initializer, executable process, or codec code was executed.",
    "requiredDomain": (
        "Only an owned mapping call with validated source-info/setup, mapping-info, backend tables, "
        "per-channel PCM pointers, packet cursor, and callback objects whose native offsets match the pinned layouts. "
        "Source-mode and transform configurations must be explicitly supported; every channel, submap, coupling pair, "
        "floor/residue index, codebook, window, MDCT lookup and PCM extent must be bounded before entry. "
        "Floor type 0 and malformed memo/application paths are excluded until separately audited. "
        "Registry table values are not established by these indexed reads: future callers need owned, pinned construction "
        "or snapshots for floor and residue registries, including callback slots at +0x14/+0x18 and +0x1c. "
        "The function reads one cookie operand at 0x5C6750 and invokes the native cookie helper; the pinned stack/cookie "
        "leaf and a sufficiently committed x86 stack are prerequisites. It performs x87 sign/comparison/arithmetic, so "
        "the inherited 24/53 precision context and full caller FPU restoration must be specified. Writes include scratch "
        "stack arrays, caller channel PCM zeroing, and transform/floor output; native vector helpers may write rounded "
        "whole-vector extents. Static closure does not establish live registry values, full setup construction, or PCM parity."
    ),
}
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
print(f"PASS_STATIC_MAPPING_AUDIT:{len(instructions)} instructions; 8 direct, 3 indirect calls; no execution")
