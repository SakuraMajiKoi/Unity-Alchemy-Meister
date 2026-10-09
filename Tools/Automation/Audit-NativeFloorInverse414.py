"""Complete floor1 inverse packet/application audit; no execution."""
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


allowed=set('PUSH POP MOV MOVSX AND SUB ADD XOR OR TEST CALL JMP RET LEA CMP JL JG JLE JGE JE JNE JS JNS SHR SHL SAR NEG SBB DEC INC IMUL CDQ FLD FMUL FSTP'.split())
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions,spans,evidence,calls,reads={},[],[],[],[]
for start,end,parts in [(0x555CA0,0x555F38,[(0x555CA0,0x555E58),(0x555E60,0x555F38)]),(0x555F40,0x55609B,[(0x555F40,0x55609B)])]:
    path=art/'NativeSynthesis399Functions'/f'function-{start:08X}.txt';identity_path=path.parent/'identity.json'
    identity=json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==original
    ref=next(r for r in identity['files'] if Path(r['path']).name==path.name)
    assert pin(path)['sha256']==ref['sha256']
    text=path.read_text(encoding='utf-8-sig');assert 'body=['+' '.join(f'[{a:08x}, {b:08x}]' for a,b in parts)+']' in text
    rows={}
    for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match:rows[int(match[1],16)]=(match[2],match[3])
        else:assert not line.strip()
    decoded=[]
    for a,b in parts:
        raw,flags=locate(a,b-a+1);assert flags&0x20000000
        code=data[raw:raw+b-a+1];piece=list(decoder.disasm(code,a));cursor=a
        for ins in piece:
            assert ins.address==cursor;cursor+=ins.size
        assert cursor==b+1
        decoded+=piece
        spans.append(dict(start=a,end=b,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(piece)))
    assert len(decoded)==len(rows)
    for ins in decoded:
        op=ins.mnemonic.upper();gh,args=rows[ins.address]
        assert op=={'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
        if op=='CALL' or op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            target=ins.operands[0].imm;assert target==int(args,16)
            if op=='CALL':
                assert target in {0x56EA10,0x5474F0,0x552A60,0x551120,0x554900,0x554980,0x556A50} and ins.imm_size==4
                calls.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
            else:assert target in rows
        if op=='RET':assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment
            if mem.disp==0x5C5DF0:
                assert start==0x555F40 and not mem.base and ins.reg_name(mem.index)=='ecx' and mem.scale==4 and op in {'FLD','FMUL'} and not operand.access&CS_AC_WRITE and ins.disp_size==4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset))
                continue
            assert mem.base or (op=='LEA' and mem.index)
            if mem.base:assert ins.reg_name(mem.base) in {'ebp','esp','eax','ecx','edx','ebx','esi','edi'}
            if op!='LEA' and operand.access&CS_AC_WRITE:
                assert ins.reg_name(mem.base) in {'ebp','eax','esi','ebx'} and op in {'MOV','AND','ADD','INC','FSTP'}
        instructions[ins.address]=ins
    evidence.extend([pin(path),pin(identity_path)])
assert len(calls)==11 and len(reads)==5,(len(calls),len(reads))
for name in ['NativeFloor401Acceptance.json','NativePacket404Acceptance.json','NativeBook407Acceptance.json','NativeArena413Acceptance.json']:
    path=art/name;prior=json.loads(path.read_text(encoding='utf-8-sig'))
    for ref in prior['sources']:assert pin(root/ref['path'])['sha256']==ref['sha256']
    evidence.append(pin(path))
lookup=json.loads((art/'NativeFloor400Audit/audit.json').read_text(encoding='utf-8-sig'))['snapshot']
raw,flags=locate(lookup['start'],lookup['length']);assert raw==lookup['rawOffset'] and sha(data[raw:raw+lookup['length']])==lookup['sha256']
result=dict(status='PASS_STATIC_FLOOR1_INVERSE_AUDIT',originalSha256=original,spans=spans,instructionCount=len(instructions),calls=calls,reads=reads,evidence=evidence,snapshot=lookup,
    scope='Static only. Complete floor1 memo/application; dependencies pinned packet/book/arena/point/line and owned bounded memset. File LUT snapshot, not live native value. No original floor/setup/live init/full PCM/audio/Unity/C3.',
    requiredDomain='Owned block/DSP/info/codec setup graph, observed x86 offsets blockvd64,dspvi4,infoCodec28,codecFullbooks2848 and positive even blocksizes256/2048. '
        'Floor look posts1284,n1288,quant1292,vi1296; forward260,high780,low1032. Guarded floor config partitions0..31/classes0..15/dim1..8/subs0..3/subbook slots0..7; posts2..65 exactly2+sum partition dimensions. '
        'Book IDs0..books-1,bookstride44,validated nonempty used<=4096,entries<=8192,width5..8,length1..32,full hint/index/sorted-table bounds before native call. '
        'Memo4*posts<=260 bytes from successful owned arena; neighbor indices<current post,strict bracketing positions within0..1024. '
        'Application permits null memo (bounded clear) or independently validated decoded endpoints/unflagged heights0..quant-1 and mult1..4, heights*mult0..255, ordered distinct posts<=half block; complete padded1024sample output. '
        'Malformed/truncated memo values may be invalid for application; do not call unsafe application or synthesize repairs. Native memo decode return/state retained independently of application eligibility. '
        'Only x87 FLD/FMUL/FSTP float operations, explicit24/53 nearest controls and complete caller restore; exact5 indexed LUT operands redirected to private read-only256float file snapshot.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS:{len(instructions)} floor1 inverse instructions,11 dependencies,5 file-LUT operands; no execution.')
