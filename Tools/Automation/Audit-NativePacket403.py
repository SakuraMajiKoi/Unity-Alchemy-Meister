"""Audit pure packet look/read/advance/bitwidth and file mask identity; no execution."""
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
allowed=set('PUSH POP MOV MOVZX AND SUB ADD XOR OR CDQ TEST JMP RET LEA CMP JL JG JLE JE JNE INC SHR SHL SAR'.split())
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions={};spans=[];evidence=[];reads=[]
for start,end in [(0x56E930,0x56E9D2),(0x56E9E0,0x56EA05),(0x56EA10,0x56EACF),(0x552A60,0x552A6B)]:
    folder='NativePacket402Functions' if start in {0x56E930,0x56E9E0} else 'NativeSynthesis399Dependencies'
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
        if op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            assert ins.operands[0].imm in rows and ins.operands[0].imm==int(args,16)
        if op=='RET':assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment
            if mem.disp==0x5C7B38:
                assert start in {0x56E930,0x56EA10} and not mem.base and ins.reg_name(mem.index) in {'edx','esi'} and mem.scale==4
                assert op=='MOV' and not operand.access&CS_AC_WRITE and ins.disp_size==4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset,operation=op))
            else:
                assert ins.reg_name(mem.base) in {'ebp','esp','eax','edx','ecx','edi','ebx','esi'}
                if op!='LEA' and operand.access&CS_AC_WRITE:
                    assert ins.reg_name(mem.base) in {'ebp','ecx','ebx'}
                    assert mem.index==0 and (ins.reg_name(mem.base)=='ebp' or mem.disp in {0,4,12})
        instructions[ins.address]=ins
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    evidence.extend([pin(path),pin(identity_path)])
assert len(instructions)==170 and len(reads)==2,(len(instructions),len(reads))
public=art/'NativeCodec381Sources/ogg/src/bitwise.c'
public_identity=json.loads((public.parents[2]/'identity.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in public_identity['files'] if r['path']==public.relative_to(root).as_posix())
assert pin(public)['sha256']==ref['sha256']
mask_text=re.search(r'static unsigned long mask\[\]=\s*\{(.*?)\};',public.read_text(),re.S)[1]
values=[int(v.strip(),16) for v in mask_text.split(',') if v.strip()]
assert len(values)==33 and values==[(1<<bits)-1 for bits in range(33)]
lookup=b''.join(struct.pack('<I',v) for v in values)
raw,flags=locate(0x5C7B38,132)
assert payload(0x5C7B38,132)==lookup,'Native file mask differs from pinned publicOgg1.0'
evidence.append(pin(public))
result=dict(status='PASS_STATIC_PACKET_INTEGER_AUDIT',originalSha256=original,spans=spans,
    instructionCount=len(instructions),reads=reads,evidence=evidence,
    snapshot=dict(start=0x5C7B38,rawOffset=raw,length=132,sha256=sha(lookup),
                  publicUInt32Entries=33,originalSectionWritable=bool(flags&0x80000000),liveNativeValueKnown=False),
    scope='Static no execution. Pure look/read/advance and bitwidth, no calls/external branches; file masks match publicOgg1.0. '
          'No complete packet/codebook/floor/residue/PCM/live initialization/audio/Unity/C3 acceptance.',
    requiredDomain='read/look widths0..32, advance0..32, endbit0..7, nonnegative bounded endbyte/storage; '
        '20byte x86oggpack state. ptr=buffer+endbyte within guarded owned192bytes; worst direct readptr[4] bounded. '
        'EOF reads still advance; look never changes state; advance does not consult storage. '
        'Zero-bit exact-end read still touches ptr[0], so explicit owned padding is required. '
        'Bitwidth accepts all uint32 through ECX; no FP instructions.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print('PASS:170 pure packet integer instructions;33 file/public mask entries; no execution.')
