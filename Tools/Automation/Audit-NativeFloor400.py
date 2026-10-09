"""Audit pure floor1 point/line leaves and file lookup identity; no execution."""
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
allowed=set('PUSH POP MOV AND SUB ADD XOR CDQ IMUL IDIV TEST JNS JMP RET LEA CMP JGE JL JNE INC DEC SHR FLD FMUL FSTP'.split())
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions={};spans=[];evidence=[];reads=[]
for start,end in [(0x554900,0x554942),(0x554980,0x554AD8)]:
    path=art/'NativeSynthesis399Dependencies'/f'function-{start:08X}.txt';identity_path=path.parent/'identity.json'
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
        assert op=={'JNZ':'JNE'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
        if op.startswith('J'):
            assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
            assert ins.operands[0].imm in rows and ins.operands[0].imm==int(args,16)
        if op=='RET':assert not ins.operands
        for operand in ins.operands:
            if operand.type!=X86_OP_MEM:continue
            mem=operand.mem;assert not mem.segment
            if mem.disp==0x5C5DF0:
                assert start==0x554980 and not mem.base and ins.reg_name(mem.index) in {'eax','edi'} and mem.scale==4
                assert op in {'FLD','LEA'} and not operand.access&CS_AC_WRITE and ins.disp_size==4
                reads.append(dict(instruction=ins.address,address=mem.disp,displacementOffset=ins.disp_offset,operation=op))
            else:
                assert ins.reg_name(mem.base) in {'ebp','esp','eax','edx','ecx','edi','ebx'}
                if op!='LEA' and operand.access&CS_AC_WRITE:
                    assert ins.reg_name(mem.base) in {'ebp','eax','edx'}
        instructions[ins.address]=ins
    assert cursor==end+1
    spans.append(dict(start=start,end=end,rawOffset=raw,length=len(code),sha256=sha(code),instructions=len(decoded)))
    evidence.extend([pin(path),pin(identity_path)])
assert len(instructions)==167 and len(reads)==6,(len(instructions),len(reads))
public=art/'NativeCodec381Sources/vorbis/lib/floor1.c'
public_identity=json.loads((public.parents[2]/'identity.json').read_text(encoding='utf-8-sig'))
ref=next(r for r in public_identity['files'] if r['path']==public.relative_to(root).as_posix())
assert pin(public)['sha256']==ref['sha256']
lookup_text=re.search(r'FLOOR1_fromdB_LOOKUP\[256\]=\{(.*?)\};',public.read_text(),re.S)[1]
values=[float(v.strip().removesuffix('F')) for v in lookup_text.split(',') if v.strip()]
assert len(values)==256
lookup=b''.join(struct.pack('<f',v) for v in values)
raw,flags=locate(0x5C5DF0,1024)
assert payload(0x5C5DF0,1024)==lookup,'Native file LUT differs from pinned public1.0'
evidence.append(pin(public))
# Numeric dispatch inventory only. Slots match public backend declarations and mapping uses.
registries=[]
for name,address,count,words in [('floor',0x5BFDD0,2,7),('residue',0x5BFDD8,3,8)]:
    entries=[]
    for kind,bundle in enumerate(struct.unpack('<'+'I'*count,payload(address,count*4))):
        callbacks=list(struct.unpack('<'+'I'*words,payload(bundle,words*4)))
        entries.append(dict(kind=kind,bundle=bundle,callbacks=callbacks,sha256=sha(payload(bundle,words*4))))
    registries.append(dict(name=name,address=address,entries=entries,sha256=sha(payload(address,count*4))))
result=dict(status='PASS_STATIC_FLOOR_POINT_LINE_AUDIT',originalSha256=original,spans=spans,
    instructionCount=len(instructions),reads=reads,evidence=evidence,registries=registries,
    snapshot=dict(start=0x5C5DF0,rawOffset=raw,length=1024,sha256=sha(lookup),
                  publicFloatEntries=256,originalSectionWritable=bool(flags&0x80000000),liveNativeValueKnown=False),
    scope='No original execution. Pure point/line leaves, no calls or external branches; file LUT matches public1.0. '
          'Floor/residue registry metadata does not prove complete inverse callbacks, live values or full PCM/C3.',
    requiredDomain='0<=x0<x1<=1024, x0<=x<=x1; line0<=y0,y1<=255; point y0/y1 mask15bits. '
        'Point product<=32767*1024=33553408, positive divisor. Line interpolation indices remain endpoint range0..255. '
        'Writes only samples[x0..x1), complete guarded arrays compared; first sample written even width1. '
        'Register ABI bridges required; nearest explicit x8724/53/MXCSR and full caller restoration.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print('PASS:167 pure floor point/line instructions;256 file/public LUT entries; no execution.')
