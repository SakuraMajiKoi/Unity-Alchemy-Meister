"""Audit Huffman packed/original entry and bit-reversal dependencies; no execution."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone import CS_AC_WRITE
from capstone.x86 import X86_OP_IMM,X86_OP_MEM
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output',required=True)
output=(root/parser.parse_args().output).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve()) and not output.exists()
data=(root/'Original Translated Game/age.exe').read_bytes()
sha=lambda b:hashlib.sha256(b).hexdigest().upper()
original='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
assert sha(data)==original
pe=struct.unpack_from('<I',data,60)[0];optional=pe+24
assert data[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',data,pe+4)[0]==0x14c
base=struct.unpack_from('<I',data,optional+28)[0];assert base==0x400000
table=optional+struct.unpack_from('<H',data,pe+20)[0]
sections=[]
for i in range(struct.unpack_from('<H',data,pe+6)[0]):
    _,virtual,size,raw=struct.unpack_from('<IIII',data,table+i*40+8)
    sections.append((base+virtual,size,raw,struct.unpack_from('<I',data,table+i*40+36)[0]))
def locate(a,n):
    matches=[(raw+a-start,flags) for start,size,raw,flags in sections if start<=a and a+n<=start+size]
    assert len(matches)==1 and matches[0][0]+n<=len(data)
    return matches[0]
def payload(a,n):
    raw,_=locate(a,n);return data[raw:raw+n]
def pin(p):return dict(path=p.relative_to(root).as_posix(),sha256=sha(p.read_bytes()))
allowed=set('PUSH POP MOV MOVSX AND SUB ADD XOR OR TEST CALL JMP RET LEA CMP JL JG JLE JE JNE JS JNS SHR SHL SAR ROL NEG SBB DEC'.split())
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions={};spans=[];evidence=[];reads=[];calls=[]
for start,end in [(0x549520,0x54957C),(0x550FF0,0x551112),(0x551120,0x551140)]:
    folder='NativeCodebook405Reverse' if start==0x549520 else 'NativePacket402Functions' if start==0x550FF0 else 'NativeSynthesis399Dependencies'
    path=art/folder/f'function-{start:08X}.txt';identity_path=path.parent/'identity.json'
    identity=json.loads(identity_path.read_text(encoding='utf-8-sig'))
    assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==original
    text=path.read_text(encoding='utf-8-sig');assert f'body=[[{start:08x}, {end:08x}]]' in text
    rows={}
    for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
        match=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
        if match:rows[int(match[1],16)]=(match[2],match[3])
        else:assert not line.strip()
    raw,flags=locate(start,end-start+1);assert flags&0x20000000
    code=data[raw:raw+end-start+1];decoded=list(decoder.disasm(code,start));assert len(decoded)==len(rows)
    cursor=start
    for ins in decoded:
        assert ins.address==cursor;cursor+=ins.size
        op=ins.mnemonic.upper();gh,args=rows[ins.address]
        assert op=={'JNZ':'JNE','JZ':'JE'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
        if op=='CALL' or op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            target=ins.operands[0].imm
            assert target==int(args,16)
            if op=='CALL':
                assert target in {0x56E930,0x56E9E0,0x549520,0x550FF0} and ins.imm_size==4
                calls.append(dict(instruction=ins.address,target=target,displacementOffset=ins.imm_offset))
            else:assert target in rows
        if op=='RET':assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment
            if op=='LEA':
                assert mem.disp in {0,4,-1} and (mem.base or mem.index)
                continue
            assert mem.base and ins.reg_name(mem.base) in {'ebp','eax','ecx','edx','ebx','esi','edi'}
            assert mem.disp in {0,4,8,12,20,24,28,32,36,40,-1,-4,-8}, (hex(ins.address),mem.disp)
            if operand.access&CS_AC_WRITE:
                assert ins.reg_name(mem.base)=='ebp' and mem.index==0
        instructions[ins.address]=ins
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    evidence.extend([pin(path),pin(identity_path)])
assert len(instructions)==172 and len(calls)==8,(len(instructions),len(calls))
packet_path=art/'NativePacket404Acceptance.json'
packet=json.loads(packet_path.read_text(encoding='utf-8-sig'))
assert packet['status']=='PASS_SCOPED_PACKET_INTEGER_ORACLE'
for ref in packet['sources']:
    assert pin(root/ref['path'])['sha256']==ref['sha256']
evidence.append(pin(packet_path))
for public in ['codebook.c','codebook.h','sharedbook.c']:
    path=art/'NativeCodec381Sources/vorbis/lib'/public
    identity=json.loads((path.parents[2]/'identity.json').read_text(encoding='utf-8-sig'))
    ref=next(r for r in identity['files'] if r['path']==path.relative_to(root).as_posix())
    assert pin(path)['sha256']==ref['sha256'];evidence.append(pin(path))
result=dict(status='PASS_STATIC_CODEBOOK_ENTRY_AUDIT',originalSha256=original,spans=spans,
    instructionCount=len(instructions),calls=calls,evidence=evidence,
    scope='Static only. Complete packed/original-entry and pure reverse fragments; only packet look/advance external calls. '
          'No execution or complete codebook setup/vector/floor/residue/PCM/live init/audio/Unity/C3 acceptance.',
    requiredDomain='Owned44byte codebook; used entries1..64, first-table width5..8, maxlength1..32; '
        'guarded sorted codelist/dec_index/codelengths and1<<firstwidth table. '
        'Direct first-table values1..used; hint lo=(entry>>15)&7fff,hi=used-(entry&7fff) must satisfy0<=lo<hi<=used. '
        'Lengths1..32,original indices0..entries-1. Known packet state/padding and widths validated before entry. '
        'A decode may consume at most maxlength32bits; validated packet leaf dependencies reused by identity. '
        'Original setup/tables/live state not inferred from public-owned initialization fixtures.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print('PASS:172 codebook entry/reverse instructions; packet leaf dependencies pinned; no execution.')
