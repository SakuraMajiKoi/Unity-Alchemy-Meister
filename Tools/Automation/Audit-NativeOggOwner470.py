"""Raw native owner census: ABI, imports, SEH, globals and write provenance."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM,X86_OP_REG
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';ap=argparse.ArgumentParser();ap.add_argument('--output',required=True);out=(r/ap.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
original=r/'Original Translated Game/age.exe';image=original.read_bytes();assert sha(image)=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',image,60)[0];assert image[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0]==0x14c
opt=pe+24;assert struct.unpack_from('<H',image,opt)[0]==0x10b and struct.unpack_from('<I',image,opt+28)[0]==0x400000
sh=opt+struct.unpack_from('<H',image,pe+20)[0];sections=[]
for n in range(struct.unpack_from('<H',image,pe+6)[0]):
 vs,va,rs,raw=struct.unpack_from('<IIII',image,sh+n*40+8);sections.append((0x400000+va,min(vs,rs),raw,struct.unpack_from('<I',image,sh+n*40+36)[0]))
def locate(addr,n):
 found=[(raw+addr-start,flags) for start,size,raw,flags in sections if start<=addr and addr+n<=start+size];assert len(found)==1;return found[0]
def word(addr):return struct.unpack_from('<I',image,locate(addr,4)[0])[0]
def import_name(addr):
 at=locate(addr,1)[0];end=image.find(b'\0',at,at+260);assert end>=at;return image[at:end].decode('ascii')
imports={};rva,size=struct.unpack_from('<II',image,opt+104)
for n in range(min(size//20,256)):
 at=locate(0x400000+rva+n*20,20)[0];thunk,_,_,dll,first=struct.unpack_from('<IIIII',image,at)
 if not any((thunk,dll,first)):break
 for j in range(4096):
  value=word(0x400000+(thunk or first)+j*4)
  if not value:break
  if not value&0x80000000:imports[0x400000+first+j*4]=dict(dll=import_name(0x400000+dll),name=import_name(0x400000+value+2))
families={'NativeStartup340FontStringCopy':[0x4034C0], 'NativeOgg470BaseOwner':[0x4034D0], 'NativeSound368Streaming':[0x46D840], 'NativeSound368Decoder':[0x46D350,0x46D9F0,0x46D910], 'NativeSound375DecoderLifetime':[0x46D7C0,0x46D970]}
cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True;evidence=[pin(original)];spans=[];calls=[];indirect=[];branches=[];memory=[];globals_=[];literals=[];seh=[];addresses=set();by={}
aliases={'JE':'JZ','JNE':'JNZ','SAL':'SHL','JC':'JB','JNC':'JAE'}
for folder,entries in families.items():
 ident=a/folder/'identity.json';m=json.loads(ident.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_EXPORT' and m['originalSha256']==sha(image);evidence.append(pin(ident))
 for entry in entries:
  q=next(q for q in m['files'] if Path(q['path']).name.lower()==f'function-{entry:08x}.txt');p=r/q['path'];assert sha(p.read_bytes())==q['sha256'].upper();evidence.append(pin(p));text=p.read_text(encoding='utf-8-sig');head,body=text.split('DISASSEMBLY\n',1);ranges=[(int(x,16),int(y,16)) for x,y in re.findall(r'\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]',head)];rows={}
  for line in body.split('DECOMPILATION',1)[0].splitlines():
   if line.strip():
    z=line.split(None,2);addr=int(z[0],16);assert addr not in rows;rows[addr]=(z[1],z[2] if len(z)>2 else '')
  seen=set()
  for start,end in ranges:
   raw,flags=locate(start,end-start+1);assert flags&0x20000000;data=image[raw:raw+end-start+1];ins=list(cs.disasm(data,start));assert sum(i.size for i in ins)==len(data);spans.append(dict(entry=entry,start=start,rawOffset=raw,length=len(data),sha256=sha(data),instructionCount=len(ins)))
   for i in ins:
    assert i.address not in addresses;addresses.add(i.address);seen.add(i.address);by[i.address]=i;gh,args=rows[i.address];assert aliases.get(i.mnemonic.upper(),i.mnemonic.upper())==gh,(hex(i.address),i.mnemonic,gh)
    if i.mnemonic=='call':
     o=i.operands[0]
     if o.type==X86_OP_IMM:
      assert args.lower()==f'0x{o.imm:08x}';calls.append(dict(instruction=i.address,target=o.imm,displacementOffset=i.imm_offset))
     elif o.type==X86_OP_MEM:
      z=o.mem;assert not z.base and not z.index and not z.segment and z.disp in imports;indirect.append(dict(instruction=i.address,address=z.disp,displacementOffset=i.disp_offset,**imports[z.disp]))
     else:assert o.type==X86_OP_REG;indirect.append(dict(instruction=i.address,register=i.reg_name(o.reg)))
    if i.mnemonic.startswith('j'):
     assert i.operands[0].type==X86_OP_IMM;branches.append(dict(instruction=i.address,target=i.operands[0].imm,mnemonic=i.mnemonic))
    for o in i.operands:
     if o.type==X86_OP_IMM and i.mnemonic!='call' and not i.mnemonic.startswith('j') and 0x400000<=o.imm<0x5D2000:literals.append(dict(instruction=i.address,value=o.imm,immediateOffset=i.imm_offset,immediateSize=i.imm_size))
     if o.type!=X86_OP_MEM:continue
     z=o.mem;rec=dict(instruction=i.address,mnemonic=i.mnemonic,size=o.size,base=i.reg_name(z.base),index=i.reg_name(z.index),segment=i.reg_name(z.segment),scale=z.scale,displacement=z.disp,access=o.access);memory.append(rec)
     if z.segment:assert i.reg_name(z.segment)=='fs' and not z.base and not z.index and z.disp==0;seh.append(rec)
     elif not z.base:globals_.append(dict(instruction=i.address,address=z.disp,index=i.reg_name(z.index),scale=z.scale,size=o.size,access=o.access,displacementOffset=i.disp_offset))
  assert seen==set(rows)
assert all(q['target'] in addresses for q in branches)
global_addresses={q['address'] for q in globals_};assert global_addresses=={0x5C6750,0x57E9F0,0x574228,0x574210,0x5740F0,0x574320}
assert len(seh)==6 and all(q['size']==4 for q in seh)
register_calls={q['instruction']:q['register'] for q in indirect if 'register' in q};assert register_calls=={0x46D64D:'ebx',0x46D680:'edi',0x46D68C:'ebx',0x46D6A1:'edi',0x46D6AD:'ebx',0x46D963:'eax'}
assert by[0x46D61E].operands[1].mem.disp==0x5740F0 and by[0x46D66B].operands[1].mem.disp==0x574320 and by[0x46D95C].operands[1].mem.disp==4
import_map={addr:imports[addr] for addr in sorted(global_addresses&set(imports))};assert {q['name'] for q in import_map.values()}=={'SetFilePointer','ReadFile','OutputDebugStringA','wsprintfA'}
constants=[]
for addr,n in ((0x5C6750,4),(0x57E9F0,8)):
 raw,_=locate(addr,n);constants.append(dict(address=addr,rawOffset=raw,length=n,sha256=sha(image[raw:raw+n])))
assert struct.unpack_from('<d',image,locate(0x57E9F0,8)[0])[0]==32767.0
vtable=[]
for j in range(7):vtable.append(dict(slotAddress=0x57E9B4+j*4,target=word(0x57E9B4+j*4)))
assert vtable[1]['target']==0x46D350
for name in ('NativeOgg469Acceptance.json','NativeGenuineInteger468Acceptance.json','NativeOgg376Acceptance.json','NativeOgg377Acceptance.json'):
 p=a/name;m=json.loads(p.read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS');evidence.append(pin(p))
evidence.append(pin(Path(__file__)))
result=dict(status='PASS_STATIC_NATIVE_OGG_OWNER_AUDIT',functionCount=8,instructionCount=len(addresses),spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryAccesses=memory,globalOperands=globals_,literalPointers=literals,sehOperations=seh,imports=import_map,constants=constants,vtable=vtable,evidence=evidence,contracts=dict(constructor='thiscall owner; base4034C0 writes vtable/global identity only; sets index2708=-1, capacity2408=4096, sync28 initialization, initialized26FC=0/remaining26E0=0. Other codec/readiness/frame/output fields retain unknown prior storage.',initialize='thiscall source/index, ret8; acquire; current file cursor recorded; entry length430 read; native sync/page/stream and three headers; mandatory extra read even after final header; capacity4096/channels; actual DSP/block initialization, PCM16 format; release before HasPCM0/readiness1/remaining snapshot.',cleanup='thiscall, only if initialized; stream/block/DSP/comments/info, opaque diagnostic, sync reset, readiness0 in that order; retains prior frames/HasPCM/EOF/output fields.',decode='thiscall: consumes previous frames before PCM query if HasPCM; otherwise page path before packets. Positive PCM caps and native S16 publication; EOF clears actual codec via cleanup. resource reserve/acquire/read/release/commit ordering.',rewind='cleanup; acquire/seek original start/release; calls current vtable slot+4 with source/index, not a hardwired substitute initializer.',destroy='native SEH owner; same Ogg vtable, cleanup, sync clear, resource close at original index, base destructor; constructor/destructor preserve FS chain on valid path. Exception/unwind dependencies remain unassessed.'),limitations=['Static only; complete resource/Ogg owner execution and genuine page/codec binding remain open','Literal vtables/base global/diagnostic IDs and SEH handler pointers need safe owned relocation before execution; original imports/handlers must never execute','Resource callbacks or prepared roots do not prove actual live resource/locking/FPU/audio/persistence/Unity/C3'])
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(f'PASS native Ogg owner census {len(addresses)} instructions/8functions/{len(calls)} direct/{len(indirect)} indirect; static only')
