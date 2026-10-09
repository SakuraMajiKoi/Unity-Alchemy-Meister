"""Static MDCT initializer and bounded selected SSE math fragments; no execution."""
from pathlib import Path
import argparse, hashlib, json, re, struct
import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

root = Path.cwd()
art = root / 'Tools/Artifacts/CombatC3Animated'
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
data = (root / 'Original Translated Game/age.exe').read_bytes()
sha = lambda payload: hashlib.sha256(payload).hexdigest().upper()
original = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
assert sha(data) == original
pe = struct.unpack_from('<I', data, 60)[0]
assert data[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', data, pe+4)[0] == 0x14c
optional = pe+24
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000 and struct.unpack_from('<H', data, optional)[0] == 0x10b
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
    return dict(path=path.relative_to(root).as_posix(), sha256=sha(path.read_bytes()))


# Selected fragments are explicit: no original dispatch/global or exceptional path.
definitions = [
    (0x54FB10, 0x54FD03, 'NativeMapping387Functions', 0x54FB10),
    (0x567020, 0x567037, 'NativeCoefficient392MathPaths', 0x567020),
    (0x56703E, 0x56717D, 'NativeCoefficient392MathCore', 0x56703E),
    (0x559EC0, 0x559FA0, 'NativeCoefficient392Crt', 0x559E80),
    (0x557C39, 0x557C4B, 'NativeCoefficient392Crt', 0x557C30)]
snapshots = [(0x5A57D0, 0x5A64C0), (0x59ECC0, 0x59ED10)]
constants = {0x586A98, 0x574620, 0x57FDD0, 0x59C960, 0x599510}
dependencies = {0x55C713:'malloc bounded table bytes', 0x559C20:'x87 ST0 log',
                0x559E80:'cdecl stack-double floor', 0x557C30:'x87 ST0 trunc to EAX',
                0x559520:'x87 ST0 cos', 0x559650:'x87 ST0 sin'}
allowed = set(('PUSH POP MOV MOVAPD MOVQ MOVD MOVLPD SUB ADD AND OR XOR NOT CDQ SAR SHL INC DEC '
    'CMP TEST CALL RET LEAVE LEA JLE JL JNE JE JG JNS JMP JA JNP '
    'FLD FLDZ FILD FST FSTP FDIV FDIVR FIDIV FADD FMUL FCHS CVTTSD2SI '
    'PSRLQ PSLLQ PSUBD ANDPD ORPD CMPLTPD UCOMISD SUBSD '
    'UNPCKLPD UNPCKHPD PEXTRW ADDPD SUBPD MULPD MULSD ADDSD CVTSI2SD CMOVE').split())
aliases = {'JZ':'JE','JNZ':'JNE','CMOVZ':'CMOVE'}
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions, rows, spans, evidence = {}, {}, [], []
for start, end, folder, entry in definitions:
    path = art / folder / f'function-{entry:08X}.txt'
    identity_path = path.parent / 'identity.json'
    identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == original
    text = path.read_text(encoding='utf-8-sig')
    assert f'entry={entry:08x}' in text
    parsed = {}
    for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match and start <= int(match[1],16) <= end:
            parsed[int(match[1],16)] = (aliases.get(match[2],match[2]),match[3])
    raw, flags = locate(start,end-start+1)
    assert flags & 0x20000000
    code = data[raw:raw+end-start+1]
    decoded = list(decoder.disasm(code,start))
    assert len(decoded) == len(parsed)
    cursor = start
    for instruction in decoded:
        assert instruction.address == cursor and instruction.address not in instructions
        cursor += instruction.size
        op = instruction.mnemonic.upper()
        # Capstone names packed comparison pseudo-instructions differently.
        ghidra = parsed[instruction.address][0]
        assert op == ghidra or (op == 'CMPLTSD' and ghidra == 'CMPLTPD'), (hex(instruction.address),op,ghidra)
        assert op in allowed or op == 'CMPLTSD', (hex(instruction.address),op)
        instructions[instruction.address] = instruction
    assert cursor == end+1
    rows.update(parsed)
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    evidence.extend([pin(path),pin(identity_path)])
calls, reads, exits = [], [], []
for address, instruction in instructions.items():
    op = instruction.mnemonic.upper()
    if op == 'CALL' or op.startswith('J'):
        assert len(instruction.operands) == 1 and instruction.operands[0].type == X86_OP_IMM
        target = instruction.operands[0].imm
        assert target == int(rows[address][1],16)
        if address == 0x5670CA or address == 0x559F35:
            assert (address,target) in {(0x5670CA,0x56717E),(0x559F35,0x55E40F)}
            assert instruction.imm_size == 4
            exits.append(dict(instruction=address,target=target,displacementOffset=instruction.imm_offset))
        elif op == 'CALL' and 0x54FB10 <= address <= 0x54FD03:
            assert target in dependencies and instruction.imm_size == 4
            calls.append(dict(instruction=address,target=target,displacementOffset=instruction.imm_offset,contract=dependencies[target]))
        else:
            assert target in instructions, (hex(address),hex(target),'unknown control flow')
    if op == 'RET':
        assert not instruction.operands
    for operand in instruction.operands:
        if operand.type != X86_OP_MEM:
            continue
        memory = operand.mem
        assert not memory.segment
        if op == 'LEA':
            # Address arithmetic without memory access, including n*4.
            assert 0x54FB10 <= address <= 0x54FD03
            assert memory.disp in {0,4,8}
            continue
        indexed_table = op == 'MOVAPD' and memory.disp in {0x5A58B0,0x5A5CC0,0x5A5810}
        if not memory.base or indexed_table:
            if memory.index or indexed_table:
                # Log tables: EAX is masked0x7f0; EDX is0 or16.
                assert not operand.access & CS_AC_WRITE and op == 'MOVAPD'
                index_register = memory.base if indexed_table and memory.base else memory.index
                assert not (memory.base and memory.index)
                assert (instruction.reg_name(index_register),memory.disp,memory.scale) in {
                    ('eax',0x5A58B0,1),('eax',0x5A5CC0,1),('edx',0x5A5810,1)}
                extent = 0x800 if index_register == capstone.x86.X86_REG_EAX else 32
            else:
                assert not operand.access & CS_AC_WRITE
                extent = operand.size
                assert memory.disp in constants or any(a <= memory.disp and memory.disp+extent <= b for a,b in snapshots)
            assert instruction.disp_size == 4
            reads.append(dict(instruction=address,address=memory.disp,displacementOffset=instruction.disp_offset,size=extent))
        else:
            register = instruction.reg_name(memory.base)
            assert register in {'ebp','esp','eax','ebx','ecx','edx','edi'}
            if not 0x54FB10 <= address <= 0x54FD03:
                assert register in {'esp','ebp'}, 'unclassified math pointer access'
            if operand.access & CS_AC_WRITE and not 0x54FB10 <= address <= 0x54FD03:
                assert register == 'esp', 'non-owned math write'
assert len(calls) == 12 and len(exits) == 2, (len(calls),len(exits))
blocks = []
for start,end in snapshots + [(a,a+8) for a in sorted(constants)]:
    raw,flags = locate(start,end-start)
    blocks.append(dict(start=start,end=end,rawOffset=raw,length=end-start,sha256=sha(data[raw:raw+end-start]),
                       originalSectionWritable=bool(flags & 0x80000000),liveNativeValueKnown=False))
for read in reads:
    assert any(b['start'] <= read['address'] and read['address']+read['size'] <= b['end'] for b in blocks)
result = dict(status='PASS_STATIC_CONTROLLED_MDCT_CONSTRUCTION_AUDIT', originalSha256=original,
    spans=spans,instructionCount=len(instructions),calls=calls,reads=reads,exits=exits,snapshots=blocks,evidence=evidence,
    domainProof='Only n256/2048; log inputs exactly2/256/2048, positive normal exponent1..2046: '
        '(exponent-1)<=0x7fd, so JA5670CA false. Floor receives finite positive8.5/11.5: exponent0x402, '
        'positive path59EF4 false,59EFB false,59F06 false; no NaN exceptional call. '
        'Trunc fragment selected directly for integral8/11 in signed32 range. No original dispatch flags observed.',
    memoryProof='MDCT lookup20bytes; bitrev n/4 int32, trig n+n/4 float32. '
        'First loop n/4, second n/8, bitrev n/8 pairs. '
        'Log indexed loads EAX&0x7f0 cover128 aligned16byte rows; EDX0/16 covers32bytes.',
    scope='Static only. Owned allocation and selected finite SSE2 math/trig dependencies require separate audited invocation. '
        'No original allocator/CRT dispatcher/live globals or game process execution; no full PCM/audio/Unity/C3 acceptance.')
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS: controlled MDCT construction static audit {len(instructions)} instructions; no execution.')
