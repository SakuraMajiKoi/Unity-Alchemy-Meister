"""Static x86 audit of the native decoder setup prefix; never executes age.exe."""
from pathlib import Path
import argparse
import hashlib
import json
import math
import re
import struct

import capstone
from capstone import CS_AC_READ, CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
ORIGINAL_SHA = "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4"
SPANS = [
    (0x5483D0, 0x548401),  # native info initialization
    (0x548340, 0x548354),  # native comment initialization
    (0x5474A0, 0x5474EE),  # native block initialization
    (0x547C10, 0x547C3B),  # native decoder shared-init wrapper
    (0x5542C0, 0x5542D5),  # unsigned ceil-log2 helper
]
EXPECTED_TARGETS = {0x556A50, 0x55CA45, 0x56E7D0, 0x547630}
EXPECTED_CALLS = {0x5483F4:0x55CA45,0x5474AE:0x556A50,0x5474CA:0x55CA45,
                  0x5474D8:0x56E7D0,0x547C1D:0x547630}
ALLOWED_OPS = set("ADD CALL CMP DEC FLD FSTP INC JE JNE JZ JNZ LEA MOV OR POP PUSH RET SHR SUB TEST XOR".split())


def sha(data):
    return hashlib.sha256(data).hexdigest().upper()


def pin(path):
    return {"path": path.relative_to(ROOT).as_posix(), "sha256": sha(path.read_bytes())}


parser = argparse.ArgumentParser()
parser.add_argument("--output", required=True, help="fresh JSON path under Tools/Artifacts")
args = parser.parse_args()
output = (ROOT / args.output).resolve()
assert output.is_relative_to((ROOT / "Tools/Artifacts").resolve()) and not output.exists()

# Read original bytes only to bind address decoding to the exact executable.
image_path = ROOT / "Original Translated Game/age.exe"
image = image_path.read_bytes()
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
    assert len(found) == 1 and found[0][0] + size <= len(image), hex(address)
    return found[0]


native_identity_path = ART / "NativeCodecInit429/identity.json"
native_identity = json.loads(native_identity_path.read_text(encoding="utf-8-sig"))
assert native_identity["status"] == "PASS_STATIC_EXPORT"
assert native_identity["originalSha256"] == ORIGINAL_SHA
native_files = {Path(ref["path"]).name.lower(): ref for ref in native_identity["files"]}
for ref in native_identity["files"]:
    path = ART / "NativeCodecInit429" / Path(ref["path"]).name
    assert path.is_file() and sha(path.read_bytes()) == ref["sha256"].upper(), ref["path"]
required = {
    0x5483D0: "function-005483d0.txt",
    0x548340: "function-00548340.txt",
    0x5474A0: "function-005474a0.txt",
    0x547C10: "function-00547c10.txt",
    0x5542C0: "function-005542c0.txt",
}
assert set(required.values()) <= set(native_files)
assert {int(address, 16) for address in native_identity["addresses"]} >= set(required)

root_listing_path = ART / "NativeCodec378Numeric/function-00547630.txt"
root_identity_path = ART / "NativeCodec378Numeric/identity.json"
root_identity = json.loads(root_identity_path.read_text(encoding="utf-8-sig"))
assert root_identity["status"] == "PASS_STATIC_EXPORT" and root_identity["originalSha256"] == ORIGINAL_SHA
for ref in root_identity["files"]:
    path = ART / "NativeCodec378Numeric" / Path(ref["path"]).name
    assert path.is_file() and sha(path.read_bytes()) == ref["sha256"].upper(), ref["path"]
root_ref = next(ref for ref in root_identity["files"] if Path(ref["path"]).name.lower() == root_listing_path.name.lower())
assert sha(root_listing_path.read_bytes()) == root_ref["sha256"].upper()

# Each memory operand is explicitly confined to arguments, its pointed-to
# initialization record, the one authored float constant, or a LEA stack NOP.
MEMORY = {
    0x5483D6: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x5483D9: ("esi", None, 0x0, 1, CS_AC_WRITE),
    0x5483DB: ("esi", None, 0x4, 1, CS_AC_WRITE),
    0x5483DE: ("esi", None, 0x8, 1, CS_AC_WRITE),
    0x5483E1: ("esi", None, 0xC, 1, CS_AC_WRITE),
    0x5483E4: ("esi", None, 0x10, 1, CS_AC_WRITE),
    0x5483EC: ("esi", None, 0x14, 1, CS_AC_WRITE),
    0x5483F1: ("esi", None, 0x18, 1, CS_AC_WRITE),
    0x5483FC: ("esi", None, 0x1C, 1, CS_AC_WRITE),
    0x548343: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x548348: ("ecx", None, 0x0, 1, CS_AC_WRITE),
    0x54834A: ("ecx", None, 0x4, 1, CS_AC_WRITE),
    0x54834D: ("ecx", None, 0x8, 1, CS_AC_WRITE),
    0x548350: ("ecx", None, 0xC, 1, CS_AC_WRITE),
    0x5474A4: ("ebp", None, 0xC, 1, CS_AC_READ),
    0x5474B3: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x5474B9: ("esi", None, 0x40, 1, CS_AC_WRITE),
    0x5474BC: ("esi", None, 0x4C, 1, CS_AC_WRITE),
    0x5474BF: ("esi", None, 0x44, 1, CS_AC_WRITE),
    0x5474C2: ("eax", None, 0x0, 1, CS_AC_READ),
    0x5474D1: ("esi", None, 0x68, 1, CS_AC_WRITE),
    0x5474DD: (None, None, 0x59E6E8, 1, CS_AC_READ),
    0x5474E3: ("edi", None, 0x4, 1, CS_AC_WRITE),
    0x547C13: ("ebp", None, 0xC, 1, CS_AC_READ),
    0x547C17: ("ebp", None, 0x8, 1, CS_AC_READ),
    0x547C28: ("ebx", None, 0x18, 1, CS_AC_WRITE),
    0x547C2B: ("ebx", None, 0x38, 1, CS_AC_WRITE),
    0x547C2E: ("ebx", None, 0x3C, 1, CS_AC_WRITE),
    0x547C31: ("ebx", None, 0x40, 1, CS_AC_WRITE),
    0x547C34: ("ebx", None, 0x44, 1, CS_AC_WRITE),
}
STACK_LEA = {0x5542C9: ("esp", None, 0, 1)}

decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
rows_by_span = {}
instructions, instruction_addresses, span_records = [], set(), []
direct_calls, branches, memory_records, global_records = [], [], [], []
histogram = {}
evidence = [pin(image_path), pin(native_identity_path), pin(root_listing_path), pin(root_identity_path)]

for start, end in SPANS:
    function_path = ART / "NativeCodecInit429" / required[start]
    ref = native_files[function_path.name.lower()]
    assert sha(function_path.read_bytes()) == ref["sha256"].upper()
    listing = function_path.read_text(encoding="utf-8-sig")
    assert f"target={start:08x}" in listing.lower()
    assert f"body=[[{start:08x}, {end:08x}]]" in listing.lower()
    rows = {}
    disassembly = listing.split("DISASSEMBLY\n", 1)[1].split("DECOMPILATION", 1)[0]
    for line in disassembly.splitlines():
        match = re.fullmatch(r"([0-9a-fA-F]{8})\s+(\S+)\s*(.*)", line)
        if match:
            rows[int(match[1], 16)] = (match[2].upper(), match[3].strip())
        else:
            assert not line.strip(), (function_path.name, line)

    raw, flags = locate(start, end - start + 1)
    assert flags & 0x20000000
    code = image[raw:raw + end - start + 1]
    decoded = list(decoder.disasm(code, start))
    assert rows and len(rows) == len(decoded), function_path.name
    cursor = start
    for ins in decoded:
        assert ins.address == cursor
        cursor += ins.size
    assert cursor == end + 1
    rows_by_span[start] = rows
    span_records.append({"start": start, "end": end, "rawOffset": raw,
                         "length": len(code), "sha256": sha(code), "instructions": len(decoded)})
    evidence.append(pin(function_path))

    for ins in decoded:
        gh, gh_args = rows[ins.address]
        op = ins.mnemonic.upper()
        gh_op = gh.replace(".REP", "")
        normalized = {"JZ": "JE", "JNZ": "JNE"}.get(gh_op, gh_op)
        assert op == normalized and op in ALLOWED_OPS, (hex(ins.address), op, gh)
        histogram[op] = histogram.get(op, 0) + 1
        instructions.append({"address": ins.address, "size": ins.size, "mnemonic": op})
        instruction_addresses.add(ins.address)

        if op.startswith("CALL"):
            assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
            target = ins.operands[0].imm
            assert target == int(gh_args, 16) and target in EXPECTED_TARGETS
            assert EXPECTED_CALLS.pop(ins.address) == target
            assert ins.imm_size == 4
            direct_calls.append({"instruction": ins.address, "target": target,
                                 "displacementOffset": ins.imm_offset})
        elif op.startswith("J"):
            assert len(ins.operands) == 1 and ins.operands[0].type == X86_OP_IMM
            target = ins.operands[0].imm
            assert target == int(gh_args, 16)
            assert start <= target <= end
            branches.append({"instruction": ins.address, "target": target, "mnemonic": op})

        for operand in ins.operands:
            if operand.type != X86_OP_MEM:
                continue
            mem = operand.mem
            assert operand.size == 4, (hex(ins.address), "memory operand width")
            assert not mem.segment, (hex(ins.address), "segment override")
            base_name = ins.reg_name(mem.base) if mem.base else None
            index_name = ins.reg_name(mem.index) if mem.index else None
            if op == "LEA":
                assert ins.address in STACK_LEA
                expected = STACK_LEA.pop(ins.address)
                assert (base_name, index_name, mem.disp, mem.scale) == expected
                memory_records.append({"instruction": ins.address, "base": base_name,
                                       "index": index_name, "displacement": mem.disp,
                                       "scale": mem.scale, "access": "address-only"})
                continue
            assert ins.address in MEMORY, (hex(ins.address), "unclassified memory")
            expected = MEMORY.pop(ins.address)
            # Capstone reports READ for FSTP's destination; its architectural
            # store is classified explicitly, while preserving raw metadata.
            actual_access = CS_AC_WRITE if op == "FSTP" else operand.access
            if op == "FSTP":
                assert ins.address == 0x5474E3 and operand.access in (CS_AC_READ, CS_AC_WRITE)
            assert (base_name, index_name, mem.disp, mem.scale, actual_access) == expected, (
                hex(ins.address), base_name, index_name, mem.disp, mem.scale, operand.access)
            access = "read+write" if actual_access == (CS_AC_READ | CS_AC_WRITE) else (
                "write" if actual_access & CS_AC_WRITE else "read")
            item = {"instruction": ins.address, "base": base_name, "index": index_name,
                    "displacement": mem.disp, "scale": mem.scale, "access": access,
                    "rawCapstoneAccess": operand.access}
            if not mem.base and not mem.index:
                item["address"] = mem.disp
                item["kind"] = "read-only-analysis-float"
                global_records.append(dict(instruction=ins.address,address=mem.disp,size=operand.size,
                                           displacementOffset=ins.disp_offset,kind="readonly-analysis-ampmax-float"))
            elif ins.address in (0x5483E7, 0x5474E3):
                item["kind"] = "allocator-size-or-internal-field"
            elif ins.address == 0x5474C2:
                item["kind"] = "analysisp-branch-input"
            elif start == 0x5542C0:
                item["kind"] = "stack-only-no-op"
            else:
                item["kind"] = "argument-or-owned-record"
            memory_records.append(item)

assert not MEMORY and not STACK_LEA and not EXPECTED_CALLS
assert len(instructions) == 92
assert len(branches) == 4 and all(item["target"] in instruction_addresses for item in branches)
assert len(direct_calls) == 5
assert {item["target"] for item in direct_calls} == EXPECTED_TARGETS
assert {target: sum(item["target"] == target for item in direct_calls) for target in EXPECTED_TARGETS} == {
    0x556A50: 1, 0x55CA45: 2, 0x56E7D0: 1, 0x547630: 1,
}
assert all(item["target"] not in {0x54F800, 0x54A910, 0x494C0} for item in direct_calls)

# Public API contract comparison: pin actual public declarations/definitions,
# compare behavior without asserting public and native structure sizes match.
public_root = ART / "NativeCodec381Sources"
public_identity_path = public_root / "identity.json"
public_identity = json.loads(public_identity_path.read_text(encoding="utf-8-sig"))
assert public_identity["status"] == "PASS_PUBLIC_SOURCE_EXTRACTION"
public_refs = {ref["path"]: ref for ref in public_identity["files"]}
public_files = [
    public_root / "vorbis/COPYING",
    public_root / "vorbis/lib/info.c",
    public_root / "vorbis/lib/block.c",
    public_root / "vorbis/include/vorbis/codec.h",
    public_root / "vorbis/lib/codec_internal.h",
]
for path in public_files:
    relative = path.relative_to(ROOT).as_posix()
    assert relative in public_refs and pin(path)["sha256"] == public_refs[relative]["sha256"].upper()
    evidence.append(pin(path))
evidence.append(pin(public_identity_path))

info_text = (public_root / "vorbis/lib/info.c").read_text(encoding="utf-8-sig")
block_text = (public_root / "vorbis/lib/block.c").read_text(encoding="utf-8-sig")
codec_header = (public_root / "vorbis/include/vorbis/codec.h").read_text(encoding="utf-8-sig")
internal_header = (public_root / "vorbis/lib/codec_internal.h").read_text(encoding="utf-8-sig")
assert "void vorbis_comment_init(vorbis_comment *vc){\n  memset(vc,0,sizeof(*vc));" in info_text
assert "void vorbis_info_init(vorbis_info *vi){\n  memset(vi,0,sizeof(*vi));\n  vi->codec_setup=_ogg_calloc(1,sizeof(codec_setup_info));" in info_text
block_contract = "int vorbis_block_init(vorbis_dsp_state *v,vorbis_block *vb){ memset(vb,0,sizeof(*vb)); vb->vd=v; vb->localalloc=0; vb->localstore=NULL; if(v->analysisp){"
assert re.sub(r"\s+", "", block_contract) in re.sub(r"\s+", "", block_text)
assert "oggpack_writeinit(&vb->opb);" in block_text and "vbi->ampmax=-9999;" in block_text
dsp_decl = codec_header.split("typedef struct vorbis_dsp_state{", 1)[1].split("} vorbis_dsp_state;", 1)[0]
block_decl = codec_header.split("typedef struct vorbis_block{", 1)[1].split("} vorbis_block;", 1)[0]
setup_decl = internal_header.split("typedef struct codec_setup_info {", 1)[1].split("} codec_setup_info;", 1)[0]
dsp_decl = re.sub(r"\s+", " ", dsp_decl)
block_decl = re.sub(r"\s+", " ", block_decl)
setup_decl = re.sub(r"\s+", " ", setup_decl)
for field in ("analysisp", "vorbis_info *vi", "float **pcm", "float **pcmret", "pcm_storage", "pcm_current", "pcm_returned", "backend_state"):
    assert field in dsp_decl, f"public DSP declaration changed: {field}"
for field in ("oggpack_buffer opb", "vorbis_dsp_state *vd", "localstore", "localalloc", "totaluse", "reap", "void *internal"):
    assert field in block_decl, f"public block declaration changed: {field}"
for field in ("blocksizes[2]", "floors", "residues", "books", "floor_type[64]", "floor_param[64]", "residue_type[64]", "residue_param[64]", "static_codebook *book_param[256]", "codebook *fullbooks"):
    assert field in setup_decl, f"public setup declaration changed: {field}"

global_address = 0x59E6E8
global_raw, global_flags = locate(global_address, 4)
assert not (global_flags & 0x20000000)
initial_ampmax = struct.unpack_from("<f", image, global_raw)[0]
assert initial_ampmax == -9999.0
constants = [{"address": global_address, "rawOffset": global_raw, "length": 4,
              "sha256": sha(image[global_raw:global_raw + 4]), "numericValue": initial_ampmax,
              "use": "analysis-only block initializer"}]

result = {
    "status": "PASS_STATIC_NATIVE_CODEC_INIT_AUDIT",
    "originalSha256": ORIGINAL_SHA,
    "spans": span_records,
    "instructionCount": len(instructions),
    "mnemonicCounts": histogram,
    "directCalls": direct_calls,
    "branchTargets": branches,
    "globalReads": global_records,
    "constants": constants,
    "memoryAccesses": memory_records,
    "evidence": evidence,
    "requiredDomain": (
        "Static initialization contract only. Native info init zeros seven dwords and allocates one zeroed 0xE78-byte setup; "
        "comment init zeros four dwords. Native block init accepts an initialized DSP pointer and block storage, zeros 0x70 bytes, "
        "stores the DSP pointer, and only when DSP.analysisp is nonzero allocates 0x48 bytes, calls writeinit, and reads the "
        "analysis ampmax float. The decoder route requires analysisp==0; encoder-only allocation/writeinit/global-read behavior is "
        "excluded and must trap in a decode fixture. Native 00547C10 invokes the shared root using EBX as DSP, stack arg1=vi and "
        "stack arg2=encp=0, then writes five -1 state fields. The helper 005542C0 takes unsigned input in ECX and returns the bit "
        "length of input-1 for nonzero input (0 for input 0), valid over the full uint32 domain. Public381 info/comment/block code "
        "and public DSP/block/setup declarations are pinned and behavior-compared, but public object sizes and offsets are not asserted equal to native. This audit does not "
        "cover shared initialization 00547630, parsed codec_setup construction, actual codebook/floor/residue tables, native heap "
        "execution, or runtime parity."
    ),
}
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
print(f"PASS_STATIC_NATIVE_CODEC_INIT_AUDIT:{len(instructions)} instructions; {len(direct_calls)} direct calls; no execution")
