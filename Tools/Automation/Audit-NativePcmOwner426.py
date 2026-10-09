"""Complete read-only PCM owner audit; no original loader or execution."""
from pathlib import Path
import argparse
import hashlib
import json
import re
import struct
import capstone
from capstone.x86 import X86_OP_IMM, X86_OP_MEM

root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
parser=argparse.ArgumentParser();parser.add_argument('--output',required=True)
output=(root/parser.parse_args().output).resolve()
assert output.is_relative_to((root/'Tools/Artifacts').resolve()) and not output.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(root).as_posix(),sha256=sha(p.read_bytes()))
expected='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
data=(root/'Original Translated Game/age.exe').read_bytes();assert sha(data)==expected
pe=struct.unpack_from('<I',data,60)[0];optional=pe+24
assert data[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',data,pe+4)[0]==0x14C
assert struct.unpack_from('<H',data,optional)[0]==0x10B
base=struct.unpack_from('<I',data,optional+28)[0];assert base==0x400000
table=optional+struct.unpack_from('<H',data,pe+20)[0];sections=[]
for i in range(struct.unpack_from('<H',data,pe+6)[0]):
    _,va,size,raw=struct.unpack_from('<IIII',data,table+i*40+8)
    flags=struct.unpack_from('<I',data,table+i*40+36)[0];sections.append((base+va,size,raw,flags))
def locate(a,n):
    found=[(raw+a-start,flags) for start,size,raw,flags in sections if start<=a and a+n<=start+size]
    assert len(found)==1 and found[0][0]+n<=len(data);return found[0]
def word(a):return struct.unpack_from('<I',data,locate(a,4)[0])[0]
def name(a):
    raw=locate(a,1)[0];end=data.find(b'\0',raw,raw+260);assert end>=raw
    return data[raw:end].decode('ascii')
imports={}
rva,size=struct.unpack_from('<II',data,optional+104)
for i in range(min(size//20,256)):
    raw=locate(base+rva+i*20,20)[0];original,_,_,dll,first=struct.unpack_from('<IIIII',data,raw)
    if not any((original,dll,first)):break
    for j in range(4096):
        value=word(base+(original or first)+j*4)
        if not value:break
        address=base+first+j*4
        if address in (0x5740F0,0x574210,0x574320):
            assert not value&0x80000000;imports[address]=dict(dll=name(base+dll),name=name(base+value+2))
assert imports=={0x5740F0:dict(dll='KERNEL32.dll',name='OutputDebugStringA'),0x574210:dict(dll='KERNEL32.dll',name='ReadFile'),0x574320:dict(dll='USER32.dll',name='wsprintfA')}
listing_path=art/'NativeSound368Decoder/function-0046d9f0.txt';identity_path=listing_path.parent/'identity.json'
identity=json.loads(identity_path.read_text(encoding='utf-8-sig'));assert identity['status']=='PASS_STATIC_EXPORT' and identity['originalSha256']==expected
ref=next(r for r in identity['files'] if Path(r['path']).name.lower()==listing_path.name.lower());assert pin(listing_path)['sha256']==ref['sha256']
listing=listing_path.read_text(encoding='utf-8-sig');assert 'body=[[0046d9f0, 0046dd1c]]' in listing
rows={}
for line in listing.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
    m=re.fullmatch(r'([0-9a-fA-F]{8})\s+(\S+)\s*(.*)',line)
    if m:rows[int(m[1],16)]=(m[2].upper(),m[3])
    else:assert not line.strip()
start,end=0x46D9F0,0x46DD1C;raw,flags=locate(start,end-start+1);assert flags&0x20000000
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
instructions=list(decoder.disasm(data[raw:raw+end-start+1],start));assert len(instructions)==len(rows)==209
allowed=set('PUSH POP MOV SUB XOR CMP LEA ADD TEST JE JNE JNS JS JMP JLE JL JGE FLD FMUL FSTP CALL INC IMUL RET'.split())
direct_expected={0x46DA29:0x5482E0,0x46DA5B:0x547090,0x46DA82:0x5470E0,0x46DA98:0x547480,0x46DAB2:0x548B50,0x46DAC6:0x547C40,0x46DADC:0x548280,0x46DB52:0x557C30,0x46DB73:0x546B90,0x46DB8F:0x46D7C0,0x46DB9E:0x556EAE,0x46DBC0:0x546ED0,0x46DBD7:0x44E650,0x46DC1A:0x44E710,0x46DC27:0x546F50,0x46DCFE:0x556EAE,0x46DD14:0x556EAE}
indirect_expected={0x46DA72:0x5740F0,0x46DBFB:0x574210,0x46DCC0:0x574320,0x46DCD0:0x5740F0}
owner_fields={0x26D4:'pendingPCM',0x26DC:'publishedBytes',0x26D8:'previous/currentFrames',0x26D0:'EOF',0x2408:'frameCapacity',0x25C4:'infoChannels',0x2704:'sourceOwner',0x2708:'sourceHandleKey',0x26E0:'remainingSourceBytes',0x2630:'DSPsequenceLow'}
owner_write={0x46DA0F:0x26DC,0x46DAFE:0x26D8,0x46DB85:0x26D0,0x46DC0D:0x26E0,0x46DC3C:0x26D4,0x46DCEB:0x26DC,0x46DCF1:0x26D4}
stack_fields={-4:'cookie',-0x11C:'PCMreturnedPointerArray',-0x108:'clipped',-0x114:'channelIndex',-0x110:'outputChannelBase',-0x118:'PCMchannelPointer',-0x10C:'readByteCount'}
lea_owner={0x25F0:'DSP',0x2590:'syncPage',0x240C:'sync',0x2428:'stream',0x25A0:'packet',0x2660:'block',0x408:'S16output'}
lea_stack={-0x11C:'PCMarrayOut',-0x10C:'readCountOut',-0x104:'diagnosticBuffer256'}
dynamic={0x46DB30:('ecx','eax',0,4,4,1),0x46DB4D:('eax','edi',0,4,4,1),0x46DC61:('ebx',None,0,1,2,2)}
globals_expected={0x46D9F9:(0x5C6750,4),0x46DB18:(0x57E9F0,8)}
direct=[];indirect=[];globals_=[];memory=[];branches=[];hist={};cursor=start
for ins in instructions:
    op=ins.mnemonic.upper();gh,ghargs=rows[ins.address]
    assert ins.address==cursor and op=={'JZ':'JE','JNZ':'JNE'}.get(gh,gh) and op in allowed,(hex(ins.address),op,gh)
    cursor+=ins.size;hist[op]=hist.get(op,0)+1
    if op.startswith('J'):
        assert len(ins.operands)==1 and ins.operands[0].type==X86_OP_IMM
        target=ins.operands[0].imm;assert target==int(ghargs,16);branches.append(dict(instruction=ins.address,target=target))
    if op=='CALL':
        assert len(ins.operands)==1;o=ins.operands[0]
        if o.type==X86_OP_IMM:
            assert direct_expected.pop(ins.address)==o.imm and int(ghargs,16)==o.imm
            direct.append(dict(instruction=ins.address,target=o.imm,displacementOffset=ins.imm_offset))
        else:
            assert o.type==X86_OP_MEM and not o.mem.base and not o.mem.index and not o.mem.segment
            assert indirect_expected.pop(ins.address)==o.mem.disp
            indirect.append(dict(instruction=ins.address,address=o.mem.disp,displacementOffset=ins.disp_offset,**imports[o.mem.disp]))
        continue
    for o in ins.operands:
        if o.type!=X86_OP_MEM:continue
        m=o.mem;assert not m.segment;bn=ins.reg_name(m.base) if m.base else None;ix=ins.reg_name(m.index) if m.index else None
        item=dict(instruction=ins.address,base=bn,index=ix,displacement=m.disp,scale=m.scale,size=o.size,access=o.access,mnemonic=op)
        if op=='LEA':
            if bn=='esi':assert not ix and m.disp in lea_owner;item['owner']=lea_owner[m.disp]
            elif bn=='ebp':assert not ix and m.disp in lea_stack;item['owner']=lea_stack[m.disp]
            else:assert ins.address==0x46DC6B and (bn,ix,m.disp,m.scale)==('ebx','ecx',0,2);item['owner']='interleavedStride'
        elif not bn:
            assert not ix and globals_expected.pop(ins.address)==(m.disp,o.size) and o.access==1
            globals_.append(dict(instruction=ins.address,address=m.disp,size=o.size,displacementOffset=ins.disp_offset));item['owner']='readonlySnapshot'
        elif bn=='esi':
            assert not ix and m.disp in owner_fields and o.size==4
            if o.access&2:assert owner_write.pop(ins.address)==m.disp
            item['owner']=owner_fields[m.disp]
        elif bn=='ebp':assert not ix and m.disp in stack_fields and o.size==4;item['owner']=stack_fields[m.disp]
        else:
            assert dynamic.pop(ins.address)==(bn,ix,m.disp,m.scale,o.size,o.access);item['owner']='boundedPCMgraphOrOutput'
        memory.append(item)
    if op=='RET':assert not ins.operands
assert cursor==end+1 and not direct_expected and not indirect_expected and not owner_write and not dynamic and not globals_expected
addresses={i.address for i in instructions};assert all(b['target'] in addresses for b in branches)
constants=[]
for address,size in ((0x5C6750,4),(0x57E9F0,8)):
    offset,_=locate(address,size);constants.append(dict(address=address,rawOffset=offset,length=size,sha256=sha(data[offset:offset+size])))
assert struct.unpack_from('<d',data,locate(0x57E9F0,8)[0])[0]==32767.0
evidence=[pin(listing_path),pin(identity_path)]
for name_ in ('NativeTruncation425Acceptance.json','NativeStream423Acceptance.json','NativeStrided411Acceptance.json'):
    p=art/name_;a=json.loads(p.read_text(encoding='utf-8-sig'));assert a['status'].startswith('PASS_SCOPED_')
    for section in ('sources','static','reports','regressions'):
        for ref in a.get(section,[]):assert pin(root/ref['path'])['sha256']==ref['sha256']
    evidence.append(pin(p))
result=dict(status='PASS_STATIC_NATIVE_PCM_OWNER_AUDIT',originalSha256=expected,
    spans=[dict(start=start,end=end,rawOffset=raw,length=end-start+1,sha256=sha(data[raw:raw+end-start+1]),instructions=len(instructions))],
    instructionCount=len(instructions),directCalls=direct,indirectCalls=indirect,globalReads=globals_,constants=constants,memory=memory,branchTargets=branches,mnemonicCounts=hist,evidence=evidence,
    scope='Complete numeric static owner audit only; no original code executed.',
    requiredDomain='Prepared PCM fixture only: HasPCM=1, previousFrames bounded nonnegative<=pending, positive remaining count, channels1/2 consistent between embeddedInfo and DSP.vi; capacity1..4096/ch, max8192bytes at408; all finite scaled samples signed32. Native read/pcmout/truncation/cookie selected helpers owned and audited. Every other direct call traps; every import uses owned IAT callbacks/traps. Clip callback accepts opaque57E9D4 ID, native stack buffer256 and sequence.low at2630, never dereferences original text; no diagnostic string parity. EOF fixture HasPCM=0/EOF=1 may return1 with publishedBytes0. Preserve caller fullFPU; no original CRT/live initializer/profile inferred. All unrelated owner bytes/canaries/input remain checked; pending negative/overflow/empty decoding/source route excluded.')
output.parent.mkdir(parents=True,exist_ok=True);output.write_text(json.dumps(result,indent=2)+'\n')
print('PASS: complete PCM owner209 instructions/813bytes,17direct/4import calls,2readonly globals; no execution.')
