"""Static bounded audit of native PCM retrieval/advance leaves; never executes age.exe."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct

import capstone
from capstone import CS_AC_READ, CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM


ROOT = Path.cwd()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
ORIGINAL_SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
FUNCTIONS = [(0x548280, 0x5482D2), (0x5482E0, 0x548304)]
ALLOWED_OPS = set("PUSH MOV CMP JLE JGE JE TEST XOR ADD LEA INC JL POP SUB RET".split())


def sha(blob):
    return hashlib.sha256(blob).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


def verify_ref(ref, label):
    path = ROOT / ref["path"].replace("\\", "/")
    assert path.is_file() and pin(path)["sha256"] == ref["sha256"].upper(), f"{label}: {ref['path']}"
    return path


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


# Exact effective-address whitelist: (base, index, displacement, scale, access bits).
# Register values are derived only from the two function arguments and bounded channel loop.
MEMORY = {
    0x548283: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x548286: ("ecx", None, 0x18, 1, CS_AC_READ),
    0x548289: ("ecx", None, 0x4, 1, CS_AC_READ),
    0x548291: ("ecx", None, 0x14, 1, CS_AC_READ),
    0x548297: ("ebp", None, 0xc, 1, CS_AC_READ),
    0x5482a0: ("edx", None, 0x4, 1, CS_AC_READ),
    0x5482a7: ("ecx", None, 0x8, 1, CS_AC_READ),
    0x5482aa: ("ecx", None, 0x18, 1, CS_AC_READ),
    0x5482ad: ("edi", "eax", 0, 4, CS_AC_READ),
    0x5482b3: ("ecx", None, 0xc, 1, CS_AC_READ),
    0x5482b6: ("ebx", "eax", 0, 4, CS_AC_WRITE),
    0x5482ba: ("edx", None, 0x4, 1, CS_AC_READ),
    0x5482c1: ("ecx", None, 0xc, 1, CS_AC_READ),
    0x5482c4: ("esi", None, 0, 1, CS_AC_WRITE),
    0x5482c6: ("ecx", None, 0x14, 1, CS_AC_READ),
    0x5482c9: ("ecx", None, 0x18, 1, CS_AC_READ),
    0x5482e3: ("ebp", None, 0xc, 1, CS_AC_READ),
    0x5482e6: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x5482ed: ("eax", None, 0x18, 1, CS_AC_READ),
    0x5482f2: ("eax", None, 0x14, 1, CS_AC_READ),
    0x5482fe: ("eax", None, 0x18, 1, CS_AC_READ | CS_AC_WRITE),
}
LEA = {0x5482b0: ("edi", "ebx", 0, 4)}

decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions, instruction_addresses, spans, evidence, writes, reads, branches, hist = [], set(), [], [], [], [], [], {}
for start, end in FUNCTIONS:
    function = ART / "NativeCodec378Numeric" / f"function-{start:08X}.txt"
    identity_path = function.parent / "identity.json"
    identity = json.loads(identity_path.read_text(encoding="utf-8-sig"))
    assert identity["status"] == "PASS_STATIC_EXPORT" and identity["originalSha256"] == ORIGINAL_SHA
    assert f"{start:08X}" in {address.upper() for address in identity["addresses"]}
    ref = next(r for r in identity["files"] if Path(r["path"]).name.lower() == function.name.lower())
    assert pin(function)["sha256"] == ref["sha256"].upper()
    listing = function.read_text(encoding="utf-8-sig")
    assert f"body=[[{start:08x}, {end:08x}]]" in listing
    rows = {}
    disassembly = listing.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0]
    for line in disassembly.splitlines():
        match = re.fullmatch(r"([0-9a-fA-F]{8})\s+(\S+)\s*(.*)", line)
        if match:
            rows[int(match[1], 16)] = (match[2].upper(), match[3])
        else:
            assert not line.strip()
    raw, flags = locate(start, end - start + 1)
    assert flags & 0x20000000
    code = image[raw:raw + end - start + 1]
    decoded = list(decoder.disasm(code, start))
    cursor = start
    assert len(rows) == len(decoded)
    for ins in decoded:
        assert ins.address == cursor
        cursor += ins.size
        op = ins.mnemonic.upper()
        gh, gh_operands = rows[ins.address]
        assert op == {"JZ": "JE", "JNZ": "JNE"}.get(gh, gh)
        assert op in ALLOWED_OPS, (hex(ins.address), op, gh)
        hist[op] = hist.get(op, 0) + 1
        instructions.append(dict(address=ins.address, size=ins.size, mnemonic=op))
        instruction_addresses.add(ins.address)
        if op.startswith("J"):
            assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
            target = ins.operands[0].imm
            assert target == int(gh_operands, 16)
            branches.append(dict(instruction=ins.address, target=target, mnemonic=op))
        for operand in ins.operands:
            if operand.type != X86_OP_MEM:
                continue
            mem = operand.mem
            assert not mem.segment, (hex(ins.address), "segment override")
            base_name = ins.reg_name(mem.base) if mem.base else None
            index_name = ins.reg_name(mem.index) if mem.index else None
            if op == "LEA":
                assert ins.address in LEA
                expected = LEA.pop(ins.address)
                assert (base_name, index_name, mem.disp, mem.scale) == expected
                continue
            assert ins.address in MEMORY, (hex(ins.address), "unclassified memory reference")
            expected = MEMORY.pop(ins.address)
            assert (base_name, index_name, mem.disp, mem.scale, operand.access) == expected, (hex(ins.address), base_name, index_name, mem.disp, mem.scale, operand.access)
            access = "read+write" if operand.access == (CS_AC_READ | CS_AC_WRITE) else "write" if operand.access & CS_AC_WRITE else "read"
            item = dict(instruction=ins.address, base=base_name, index=index_name, displacement=mem.disp,
                        scale=mem.scale, access=access)
            (writes if operand.access & CS_AC_WRITE else reads).append(item)
        if op == "RET":
            assert not ins.operands
    assert cursor == end + 1
    spans.append(dict(start=start, end=end, rawOffset=raw, length=len(code), sha256=sha(code), instructions=len(decoded)))
    evidence.extend([pin(function), pin(identity_path)])

assert not MEMORY and not LEA
assert len(instructions) == 56
assert len(branches) == 7 and all(branch["target"] in instruction_addresses for branch in branches)
assert all(ins["mnemonic"] != "CALL" for ins in instructions)

# Pin completed Tier-1 packet synthesis and overlap386 evidence without widening this audit's scope.
for name in ("NativeSynthesis421Acceptance.json", "NativeOverlap386Acceptance.json", "NativeOverlap386ClarifiedAcceptance.json"):
    manifest_path = ART / name
    manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))
    assert manifest["status"].startswith("PASS_SCOPED_")
    for section in ("sources", "static", "reports", "regressions"):
        for ref in manifest.get(section, []):
            verify_ref(ref, name)
    evidence.append(pin(manifest_path))

public_root = ART / "NativeCodec381Sources"
source_identity_path = public_root / "identity.json"
source_identity = json.loads(source_identity_path.read_text(encoding="utf-8-sig"))
assert source_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
block = public_root / "vorbis/lib/block.c"
block_ref = next(r for r in source_identity["files"] if r["path"] == block.relative_to(ROOT).as_posix())
assert pin(block)["sha256"] == block_ref["sha256"].upper()
block_text = block.read_text(encoding="utf-8-sig")
pcmout_start = block_text.index("int vorbis_synthesis_pcmout(")
read_start = block_text.index("int vorbis_synthesis_read(", pcmout_start)
pcmout = block_text[pcmout_start:read_start]
read_end = block_text.index("\n}", read_start) + 2
read_source = block_text[read_start:read_end]
assert "v->pcm_returned>-1 && v->pcm_returned<v->pcm_current" in pcmout
assert "for(i=0;i<vi->channels;i++)" in pcmout and "v->pcm_current-v->pcm_returned" in pcmout
assert "if(n && v->pcm_returned+n>v->pcm_current)return(OV_EINVAL);" in read_source
assert "v->pcm_returned+=n;" in read_source and "return(0);" in read_source
evidence.extend([pin(source_identity_path), pin(block)])

result = dict(
    status="PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT",
    originalSha256=ORIGINAL_SHA,
    spans=spans,
    instructionCount=len(instructions),
    instructions=instructions,
    directCalls=[],
    indirectCalls=[],
    memoryReads=reads,
    memoryWrites=writes,
    branchTargets=branches,
    mnemonicCounts=hist,
    evidence=evidence,
    requiredDomain=(
        "For pcmout: x86 DSP/info pointers; pcm_storage is constrained to 2048 by the owned probe domain (these leaves do not read storage); "
        "channels 1..2; PCM and pcmret arrays each contain at least channels pointers; "
        "each channel buffer covers [0,2048); the optional output-pointer argument is either null or a writable pointer to a channels-sized "
        "pcmret array. pcm_current/pcm_returned are signed 32-bit counters, bounded to 0..2048 for ordinary nonnegative sample-window cases "
        "(the native sentinel/negative branches are described below). returned<=-1 yields zero, and returned>=current yields zero, otherwise "
        "the native count is current-returned and each returned channel pointer is pcm[c]+returned. For read/advance: pcm_storage/current/returned "
        "and signed n are x86 int fields; the native branch skips validation when n==0; "
        "when n!=0 it computes signed 32-bit returned+n and rejects with -131 only if that computed value is greater than pcm_current, then adds n to returned. "
        "There is no negative-n or lower-bound check: a negative n can move returned backward when the computed sum does not exceed current. "
        "No independent overflow guard exists; signed 32-bit wrap can affect the comparison, so an oracle must either exclude overflow or explicitly "
        "model that machine arithmetic. Negative returned values at or below -1 make pcmout return zero through its signed JLE; no stronger semantic "
        "meaning is inferred. Public block.c pcmout uses returned>-1 && returned<current; public synthesis_read rejects nonzero n when "
        "returned+n>current, then increments returned. The audited native comparison uses the same current field at DSP+0x14; this bounded leaf "
        "comparison does not establish whole-stream PCM parity. No calls, globals, FPU, segment, OS, or unbounded memory references are present."
    ),
    scope="Static complete leaves only; no native code/process executed. PCMout/read path composition and whole-stream output remain separate gates."
)
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2) + "\n")
print(f"PASS_STATIC_NATIVE_PCM_ACCESS_AUDIT:{len(instructions)} instructions; no calls/globals; no execution")
