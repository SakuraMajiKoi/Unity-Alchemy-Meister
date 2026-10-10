"""Independent raw-PE/Ghidra audit of the nullable floor0 info destructor."""
from pathlib import Path
import argparse, hashlib, json, struct
import capstone
from capstone.x86 import X86_OP_IMM

r = Path.cwd().resolve()
a = r / 'Tools/Artifacts/CombatC3Animated'
ap = argparse.ArgumentParser()
ap.add_argument('--output', required=True)
out = (r / ap.parse_args().output).resolve()
assert out.is_relative_to(r / 'Tools/Artifacts') and not out.exists()
def sha(b): return hashlib.sha256(b).hexdigest().upper()
def pin(p): return {'path': p.relative_to(r).as_posix(), 'sha256': sha(p.read_bytes())}
image_path = r / 'Original Translated Game/age.exe'
image = image_path.read_bytes()
assert sha(image) == '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe = struct.unpack_from('<I', image, 0x3c)[0]
assert image[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', image, pe+4)[0] == 0x14c
opt = pe+24
assert struct.unpack_from('<H', image, opt)[0] == 0x10b
base = struct.unpack_from('<I', image, opt+28)[0]
assert base == 0x400000
sh = opt+struct.unpack_from('<H', image, pe+20)[0]
matches = []
for i in range(struct.unpack_from('<H', image, pe+6)[0]):
    vs, va, rs, raw = struct.unpack_from('<IIII', image, sh+i*40+8)
    if base+va <= 0x5560a0 and 0x5560c1 <= base+va+min(vs, rs):
        matches.append(raw+0x5560a0-base-va)
assert len(matches) == 1
raw = matches[0]
code = image[raw:raw+33]
cs = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
cs.detail = True
ins = list(cs.disasm(code, 0x5560a0))
assert len(ins) == 16 and sum(i.size for i in ins) == 33
listing = a / 'NativeSetupHeader460Floor0Free/function-005560A0.txt'
rows = listing.read_text(encoding='utf-8').split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0].strip().splitlines()
aliases = {'JE': 'JZ'}
assert len(rows) == len(ins)
for i, row in zip(ins, rows):
    fields = row.split()
    assert int(fields[0], 16) == i.address and fields[1] == aliases.get(i.mnemonic.upper(), i.mnemonic.upper())
by = {i.address:i for i in ins}
assert by[0x5560a4].op_str == 'esi, dword ptr [ebp + 8]'
assert by[0x5560a7].op_str == 'esi, esi'
assert by[0x5560a9].operands[0].imm == 0x5560be
assert by[0x5560ab].operands[0].imm == 96 and by[0x5560ad].operands[0].imm == 0
assert by[0x5560af].op_str == 'esi' and by[0x5560b5].op_str == 'esi'
assert by[0x5560bb].op_str == 'esp, 0x10'
calls = [{'instruction':i.address, 'target':i.operands[0].imm, 'displacementOffset':i.imm_offset} for i in ins if i.mnemonic == 'call']
assert calls == [{'instruction':0x5560b0,'target':0x556a50,'displacementOffset':1}, {'instruction':0x5560b6,'target':0x55b5eb,'displacementOffset':1}]
assert all(not (o.type == capstone.x86.X86_OP_MEM and not o.mem.base) for i in ins for o in i.operands)
m = {'status':'PASS_STATIC_NATIVE_FLOOR0_FREE_AUDIT', 'instructionCount':16,
     'spans':[{'start':0x5560a0,'rawOffset':raw,'length':33,'sha256':sha(code)}],
     'directCalls':calls, 'evidence':[pin(image_path),pin(listing),pin(a/'NativeSetupHeader460Floor0Free/identity.json'),pin(Path(__file__).resolve())],
     'contract':'cdecl pointer; NULL returns; otherwise memset96 then free once. No globals. Static proof only; no floor0 parser/look/shared DSP/runtime acceptance.'}
out.parent.mkdir(parents=True, exist_ok=True)
out.write_text(json.dumps(m,indent=2)+'\n', encoding='utf-8')
print('PASS floor0 nullable destructor audit: 16 instructions / 2 calls; static only')
