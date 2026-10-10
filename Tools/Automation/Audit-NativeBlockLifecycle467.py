"""Static native decoder retirement census; inert PE bytes, no execution."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated'
ap=argparse.ArgumentParser();ap.add_argument('--output',required=True);out=(r/ap.parse_args().output).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
image_path=r/'Original Translated Game/age.exe';image=image_path.read_bytes()
assert sha(image)=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',image,60)[0];assert image[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0]==0x14c
opt=pe+24;assert struct.unpack_from('<H',image,opt)[0]==0x10b and struct.unpack_from('<I',image,opt+28)[0]==0x400000
sh=opt+struct.unpack_from('<H',image,pe+20)[0];sections=[]
for i in range(struct.unpack_from('<H',image,pe+6)[0]):
 vs,va,rs,raw=struct.unpack_from('<IIII',image,sh+i*40+8);flags=struct.unpack_from('<I',image,sh+i*40+36)[0];sections.append((va+0x400000,min(vs,rs),raw,flags))
def locate(va,n):
 found=[(raw+va-start,flags) for start,size,raw,flags in sections if start<=va and va+n<=start+size];assert len(found)==1;return found[0]
functions=[(5534880, 'NativeCodecInit429', [(5534880, 5534958)], 33), (5535184, 'NativeStream467BlockClear', [(5535184, 5535273)], 37)]
evidence=[pin(image_path)];spans=[];calls=[];indirect=[];branches=[];memory=[];globals_=[];all_addresses=set();by={};count=0
cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True
for entry,folder,declared,total in functions:
 identity=a/folder/'identity.json';m=json.loads(identity.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_EXPORT' and m['originalSha256']==sha(image)
 p=a/folder/f'function-{entry:08X}.txt';assert any(Path(q['path']).name.lower()==p.name.lower() and q['sha256'].upper()==sha(p.read_bytes()) for q in m['files'])
 evidence.extend([pin(identity),pin(p)]);text=p.read_text(encoding='utf-8-sig');body=text.split('DISASSEMBLY',1)[0]
 assert [(int(x,16),int(y,16)) for x,y in re.findall(r'\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]',body)]==declared
 rows={}
 for line in text.split('DISASSEMBLY\n',1)[1].split('DECOMPILATION',1)[0].splitlines():
  if line.strip():
   parts=line.split(None,2);addr=int(parts[0],16);assert addr not in rows;rows[addr]=(parts[1],parts[2] if len(parts)>2 else '')
 local=0
 for start,end in declared:
  raw,flags=locate(start,end-start+1);assert flags&0x20000000;data=image[raw:raw+end-start+1];ins=list(cs.disasm(data,start));assert sum(i.size for i in ins)==len(data)
  assert {i.address for i in ins}=={x for x in rows if start<=x<=end}
  spans.append(dict(entry=entry,start=start,rawOffset=raw,length=len(data),sha256=sha(data),instructionCount=len(ins)))
  for i in ins:
   gh,args=rows[i.address];assert {'JE':'JZ','JNE':'JNZ'}.get(i.mnemonic.upper(),i.mnemonic.upper())==gh,(hex(i.address),i.mnemonic,gh)
   assert i.address not in all_addresses;all_addresses.add(i.address);by[i.address]=i;count+=1;local+=1
   if i.mnemonic=='call':
    if i.operands[0].type==X86_OP_IMM:
     target=i.operands[0].imm;assert args.lower()==f'0x{target:08x}';calls.append(dict(instruction=i.address,target=target,displacementOffset=i.imm_offset))
    else:indirect.append(dict(instruction=i.address,register=i.reg_name(i.operands[0].reg)))
   if i.mnemonic.startswith('j'):
    assert i.operands[0].type==X86_OP_IMM;branches.append(dict(instruction=i.address,target=i.operands[0].imm,mnemonic=i.mnemonic))
   for o in i.operands:
    if o.type!=X86_OP_MEM:continue
    z=o.mem;rec=dict(instruction=i.address,mnemonic=i.mnemonic,size=o.size,base=i.reg_name(z.base),index=i.reg_name(z.index),scale=z.scale,displacement=z.disp,access=o.access)
    memory.append(rec)
    if not z.base:globals_.append(dict(instruction=i.address,address=z.disp,index=i.reg_name(z.index),scale=z.scale,displacementOffset=i.disp_offset))
 assert local==total
assert not indirect and all(q['target'] in all_addresses for q in branches)
assert globals_==[dict(instruction=0x5474dd,address=0x59e6e8,index=None,scale=1,displacementOffset=2)]
assert by[0x5474ae].operands[0].imm==0x556a50 and by[0x5474c4].operands[0].imm==0x5474e9
assert by[0x5475dc].operands[0].imm==0x5475ef and by[0x5475e1].operands[0].imm==0x5475ef
assert by[0x54761d].operands[0].imm==0x556a50
raw,flags=locate(0x59e6e8,4);seed=dict(start=0x59e6e8,rawOffset=raw,length=4,sha256=sha(image[raw:raw+4]))
assert struct.unpack_from('<f',image,raw)[0]==-9999.0
public=a/'NativeCodec381Sources';ident=public/'identity.json';m=json.loads(ident.read_text(encoding='utf-8-sig'))
for rel in ('vorbis/lib/block.c','vorbis/include/vorbis/codec.h'):
 p=public/rel;assert any(q['path']==p.relative_to(r).as_posix() and q['sha256'].upper()==sha(p.read_bytes()) for q in m['files']);evidence.append(pin(p))
evidence.extend([pin(ident),pin(Path(__file__))])
result=dict(status='PASS_STATIC_NATIVE_BLOCK_LIFECYCLE_AUDIT',instructionCount=count,spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryAccesses=memory,globalOperands=globals_,encodingSeed=seed,evidence=evidence,contracts=dict(init='cdecl DSP,block; memset112, vd at40, zero localstore44/localalloc4c. Decode analysisp0 performs no allocation. Encode path calloc72, bitwriter init and -9999 seed remain excluded.',clear='Non-NULL block; optional bitwriter clear if vd and analysisp!=0; always ripcord547560, frees localstore44 and internal68 if present, memset112 and returns0; encode state outside decode scope.'),scope='Raw-PE/Ghidra/public census only; no runtime/lifetime/original process/Unity/production/C3 acceptance')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(f'PASS block lifecycle census {count} instructions/{len(calls)} calls/{len(branches)} branches; no execution')
