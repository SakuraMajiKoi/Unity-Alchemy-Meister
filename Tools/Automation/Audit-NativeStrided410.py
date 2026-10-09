"""Complete strided-add/stack/security static audit; no execution."""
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
parser = argparse.ArgumentParser()
parser.add_argument('--output', required=True)
output = (root / parser.parse_args().output).resolve()
assert output.is_relative_to((root / 'Tools/Artifacts').resolve()) and not output.exists()
sha = lambda b: hashlib.sha256(b).hexdigest().upper()
data = (root / 'Original Translated Game/age.exe').read_bytes()
original = '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
assert sha(data) == original
pe = struct.unpack_from('<I', data, 60)[0]
assert data[pe:pe+4] == b'PE\0\0' and struct.unpack_from('<H', data, pe+4)[0] == 0x14c
optional = pe+24
base = struct.unpack_from('<I', data, optional+28)[0]
assert base == 0x400000
table = optional+struct.unpack_from('<H', data, pe+20)[0]
sections = []
for i in range(struct.unpack_from('<H', data, pe+6)[0]):
    _, virtual, size, raw = struct.unpack_from('<IIII', data, table+i*40+8)
    sections.append((base+virtual, size, raw, struct.unpack_from('<I', data, table+i*40+36)[0]))


def locate(address, length):
    matches = [(raw+address-start, flags) for start, size, raw, flags in sections
               if start <= address and address+length <= start+size]
    assert len(matches) == 1 and matches[0][0]+length <= len(data)
    return matches[0]


def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=sha(path.read_bytes()))


allowed = set('PUSH POP MOV MOVSX AND SUB ADD XOR OR TEST CALL JMP RET LEA CMP JL JG JLE JGE JE JNE JS JNS JB SHR SHL SAR NEG SBB DEC INC IMUL CDQ IDIV FLD FADD FSTP NOT XCHG'.split())
decoder = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_32)
decoder.detail = True
instructions, spans, evidence, calls, reads, external = {}, [], [], [], [], []
for start, end, folder, parts in [
    (0x551150,0x5513D6,'NativePacket402Functions',[(0x551150,0x5511A9),(0x5511B0,0x5513D6)]),
    (0x55CA90,0x55CAA5,'NativeSynthesis399Functions',[(0x55CA90,0x55CAA5)]),
    (0x556EC0,0x556EEA,'NativeSynthesis399Dependencies',[(0x556EC0,0x556EEA)]),
    (0x556EAE,0x556EBC,'NativeSynthesis399Functions',[(0x556EAE,0x556EBC)])]:
    path = art / folder / f'function-{start:08X}.txt'
    identity_path = path.parent / 'identity.json'
    identity = json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status'] == 'PASS_STATIC_EXPORT' and identity['originalSha256'] == original
    ref = next(r for r in identity['files'] if Path(r['path']).name == path.name)
    assert pin(path)['sha256'] == ref['sha256']
    text = path.read_text(encoding='utf-8-sig')
    body = 'body=['+' '.join(f'[{a:08x}, {b:08x}]' for a,b in parts)+']'
    assert body in text
    rows = {}
    for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match = re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match: rows[int(match[1],16)] = (match[2],match[3])
        else: assert not line.strip()
    decoded_all = []
    for a,b in parts:
        raw,flags = locate(a,b-a+1)
        assert flags & 0x20000000
        code = data[raw:raw+b-a+1]
        decoded = list(decoder.disasm(code,a))
        cursor = a
        for ins in decoded:
            assert ins.address == cursor
            cursor += ins.size
        assert cursor == b+1
        decoded_all += decoded
        spans.append(dict(start=a,end=b,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    assert len(decoded_all) == len(rows)
    for ins in decoded_all:
        op = ins.mnemonic.upper()
        gh,args = rows[ins.address]
        if ins.address==0x556EB6:
            assert op=='REPZ RET' and bytes(ins.bytes)==b'\xf3\xc3' and gh=='RET'
            op='RET'
        assert op == {'JNZ':'JNE','JZ':'JE','JC':'JB'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
        if op == 'CALL' or op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            target = ins.operands[0].imm
            assert target == int(args,16)
            if op == 'CALL':
                assert target in {0x56E930,0x56E9E0,0x549520,0x55CA90,0x556EAE} and ins.imm_size==4
                calls.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
            elif target not in rows:
                assert (ins.address,target) in {(0x55CAA1,0x556EC0),(0x556EB8,0x55DEBC)} and op=='JMP' and ins.imm_size==4
                external.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset,trapOnly=target==0x55DEBC))
        if op=='RET': assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM: continue
            mem=operand.mem
            assert not mem.segment
            if mem.disp==0x5C6750:
                assert not mem.base and not mem.index and op in {'MOV','CMP'} and not operand.access&CS_AC_WRITE and ins.disp_size==4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset))
                continue
            assert mem.base or (op=='LEA' and mem.index)
            if mem.base: assert ins.reg_name(mem.base) in {'ebp','esp','eax','ecx','edx','ebx','esi','edi'}
            if op!='LEA' and operand.access&CS_AC_WRITE:
                assert ins.reg_name(mem.base) in {'ebp','eax','esp'} or (ins.address==0x5512BF and ins.reg_name(mem.base)=='ecx')
                assert ins.reg_name(mem.base)=='ebp' or op in {'MOV','FSTP'}
        instructions[ins.address]=ins
assert len(calls)==11 and len(reads)==2 and len(external)==2,(len(calls),len(reads),len(external))
raw,flags=locate(0x5C6750,4)
for name in ['NativeBook407Acceptance.json','NativeVectors409Acceptance.json']:
    p=art/name
    previous=json.loads(p.read_text(encoding='utf-8-sig'))
    for ref in previous['sources']: assert pin(root/ref['path'])['sha256']==ref['sha256']
    evidence.append(pin(p))
result=dict(status='PASS_STATIC_STRIDED_STACK_AUDIT',originalSha256=original,spans=spans,
    instructionCount=len(instructions),calls=calls,reads=reads,externalBranches=external,evidence=evidence,
    cookie=dict(start=0x5C6750,rawOffset=raw,length=4,sha256=sha(data[raw:raw+4]),originalSectionWritable=bool(flags&0x80000000),liveNativeValueKnown=False),
    scope='Static only. Complete strided add, aligned stack allocator/probe and cookie check. Failure report branch must redirect to owned trap and never execute original CRT/report/OS. No live cookie/init/full PCM/audio/Unity/C3.',
    requiredDomain='Known guarded codebook/packet/value tables as409; dim1..16,count0..64 => step=floor(count/dim)0..64, two4*step<=256-byte16-aligned native stack allocations (each alignment adds0..15). Owned stack must have at least1024 writable bytes below entry, all probe page touches remain owned. No wrap/divide overflow. Cookie read/check use same exact file snapshot; original initializer/live cookie unknown. Writes only step*dim<=count output samples after all step entries decode successfully; EOF preserves output but consumed cursor may change. x8724/53 nearest and full caller restoration.')
output.parent.mkdir(parents=True,exist_ok=True)
output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS:{len(instructions)} complete strided/stack/security instructions,{len(calls)} calls,2 cookie relocations,owned failure trap required; no execution.')
