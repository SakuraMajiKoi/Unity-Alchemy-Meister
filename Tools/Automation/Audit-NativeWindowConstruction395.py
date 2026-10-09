"""Static window constructor with explicitly classified external dependencies.

No execution. Any experiment must replace dependencies with independently
reviewed owned callbacks and remain separate from complete native initialization.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct
import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
expected = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
data = (root / 'Original Translated Game/age.exe').read_bytes()
assert hashlib.sha256(data).hexdigest().upper() == expected
pe = struct.unpack_from('<I', data, 60)[0]
assert data[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', data, pe+4)[0] == 0x14c
optional = pe+24
assert struct.unpack_from('<H', data, optional)[0] == 0x10b
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000
table = optional+struct.unpack_from('<H', data, pe+20)[0]
sections = []
for i in range(struct.unpack_from('<H', data, pe+6)[0]):
    _, virtual, size, raw = struct.unpack_from('<IIII', data, table+i*40+8)
    sections.append((base+virtual, size, raw, struct.unpack_from('<I', data, table+i*40+36)[0]))


def locate(address, length):
    found = [(raw+address-start, flags) for start, size, raw, flags in sections if start <= address and address+length <= start+size]
    assert len(found) == 1 and found[0][0]+length <= len(data)
    return found[0]


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())


start, end = 0x54F880, 0x54F913
path = art / 'NativeMapping387Functions/function-0054F880.txt'
text = path.read_text(encoding='utf-8-sig')
identity_path = path.parent / 'identity.json'
identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == expected
assert f'body=[[{start:08x}, {end:08x}]]' in text
rows = {}
for line in text.split('DISASSEMBLY\n', 1)[1].split('DECOMPILATION', 1)[0].splitlines():
    match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)', line)
    if not match:
        assert not line.strip()
        continue
    rows[int(match[1], 16)] = (match[2], match[3])
raw, flags = locate(start, end-start+1)
assert flags & 0x20000000
code = data[raw:raw+end-start+1]
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
decoded = list(decoder.disasm(code, start))
assert len(decoded) == len(rows)
allowed = set('ADD CALL CMP FADD FDIV FILD FLD FMUL FMULP FSTP INC JE JLE JL LEA MOV POP PUSH RET TEST XOR'.split())
calls, reads, branches = [], [], []
cursor = start
for instruction in decoded:
    address = instruction.address
    assert address == cursor
    cursor += instruction.size
    op = instruction.mnemonic.upper()
    ghidra, operands = rows[address]
    assert op == {'JZ': 'JE'}.get(ghidra, ghidra) and op in allowed
    if op == 'CALL' or op.startswith('J'):
        assert len(instruction.operands) == 1 and instruction.operands[0].type == X86_OP_IMM
        target = instruction.operands[0].imm
        assert target == int(operands, 16)
        if op == 'CALL':
            assert target in {0x55CA45, 0x55B5EB, 0x559650}
            assert instruction.imm_size == 4
            calls.append(dict(instruction=address, target=target, displacementOffset=instruction.imm_offset,
                              contract={0x55CA45: 'calloc(left,4)', 0x55B5EB: 'free(returned allocation)',
                                        0x559650: 'x87 ST0 sine callback'}[target]))
        else:
            assert target in rows
            branches.append(dict(source=address, target=target))
    if op == 'RET':
        assert not instruction.operands
    for operand in instruction.operands:
        if operand.type != X86_OP_MEM:
            continue
        memory = operand.mem
        assert memory.segment == 0
        if not memory.base and not memory.index:
            assert op in {'FLD', 'FMUL'} and operand.size == 8 and memory.disp in {0x574620, 0x57FDD0, 0x5816F8}
            assert not operand.access & CS_AC_WRITE and instruction.disp_size == 4
            reads.append(dict(instruction=address, address=memory.disp, displacementOffset=instruction.disp_offset))
        else:
            assert instruction.reg_name(memory.base) in {'ebp', 'ebx', 'ecx'}
            if operand.access & CS_AC_WRITE:
                assert instruction.reg_name(memory.base) in {'ebp', 'ebx'}
assert cursor == end+1 and len(calls) == 4 and len(reads) == 3
constants = []
for address in sorted({r['address'] for r in reads}):
    constant_raw, constant_flags = locate(address, 8)
    payload = data[constant_raw:constant_raw+8]
    constants.append(dict(address=address, rawOffset=constant_raw, length=8,
                          sha256=hashlib.sha256(payload).hexdigest().upper(), numericValue=struct.unpack('<d', payload)[0],
                          originalSectionWritable=bool(constant_flags & 0x80000000), liveNativeValueKnown=False))
result = dict(status='PASS_STATIC_WINDOW_CONSTRUCTION_DEPENDENCIES', originalSha256=expected,
              span=dict(start=start, end=end, rawOffset=raw, length=len(code), sha256=hashlib.sha256(code).hexdigest().upper()),
              instructionCount=len(decoded), calls=calls, constantReads=reads, constants=constants,
              branches=branches, evidence=[pin(path), pin(identity_path)],
              scope='Static constructor only; four external allocator/free/sine calls remain dependencies. No original execution.',
              requiredBeforeExperiment=[
                  'Independent argument/control/memory/owned callback review',
                  'Bounded left128/1024 and type0/-1/1, owned guarded arrays; no original allocator/free/CRT calls',
                  'Original calldata calloc(left,4), matching pointer/free and x87 ST0 sine callback ABI',
                  'Chosen SSE2 profile only, every sine input finite and bounded, explicit x87/MXCSR restored',
                  'Hash-pinned code/constants and reviewed operand relocation to owned callbacks/snapshots',
                  'Do not call this complete native allocation/CRT/init or live context proof'],
              acceptance='No full native coefficient initialization/synthesis/PCM/audio/Unity/production/C3 acceptance')
output.parent.mkdir(parents=True, exist_ok=True)
output.write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
print(f'PASS: static window construction {len(decoded)} instructions/{len(code)} bytes; no execution.')
