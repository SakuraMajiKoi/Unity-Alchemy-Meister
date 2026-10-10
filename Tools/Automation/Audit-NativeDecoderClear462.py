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
functions=[(0x5479d0,'NativeSharedDecoder462DspClear',[(0x5479d0,0x547b79),(0x547b80,0x547c0c)],210),
           (0x550470,'NativeSharedDecoder462ClearLeaves',[(0x550470,0x5504ad)],27),
           (0x550ba0,'NativeSharedDecoder462ClearLeaves',[(0x550ba0,0x550c75)],87),
           (0x54f840,'NativeSharedDecoder462ClearLeaves',[(0x54f840,0x54f877)],25),
           (0x56e800,'NativeSharedDecoder462BitWriterClear',[(0x56e800,0x56e825)],17)]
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
assert count==366 and len(calls)==42 and len(indirect)==2 and len(branches)==48
assert all(q['target'] in all_addresses for q in branches)
assert indirect==[dict(instruction=0x547aa8,register='ecx'),dict(instruction=0x547ae8,register='ecx')]
assert globals_==[dict(instruction=0x547a97,address=0x5bfdd0,index='eax',scale=4,displacementOffset=3),dict(instruction=0x547ad7,address=0x5bfdd8,index='eax',scale=4,displacementOffset=3)]
# Distinguish null-safe lookup clear from the non-null bitwriter context contract.
assert by[0x550479].operands[0].imm==0x5504ab and by[0x54f849].operands[0].imm==0x54f875
assert by[0x56e807].op_str=='eax, dword ptr [esi + 8]' and by[0x56e80b].operands[0].imm==0x55b5eb
assert by[0x550c66].operands[0].imm==104 and by[0x547bf9].operands[0].imm==112
public=a/'NativeCodec381Sources';ident=public/'identity.json';pids=json.loads(ident.read_text(encoding='utf-8-sig'));assert pids['status']=='PASS_PUBLIC_SOURCE_EXTRACTION'
for rel in ['vorbis/lib/block.c','vorbis/lib/mdct.c','vorbis/lib/smallft.c','vorbis/lib/bitrate.c','vorbis/lib/bitrate.h','ogg/src/bitwise.c']:
 p=public/rel;assert any(q['path']==p.relative_to(r).as_posix() and q['sha256'].upper()==sha(p.read_bytes()) for q in pids['files']);evidence.append(pin(p))
evidence.extend([pin(ident),pin(Path(__file__))])
result=dict(status='PASS_STATIC_NATIVE_DECODER_CLEAR_AUDIT',instructionCount=count,spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryAccesses=memory,globalOperands=globals_,evidence=evidence,
 contracts=dict(dsp='cdecl pointer; NULL returns; backend windows, transforms, floor/residue lookups, encode-only owners and PCM/header/backend allocations retired; then memset112. Nested encode callees and callback targets still require independent binding proof.',mdct='NULL safe; frees +8 trig, then +12 bitrev; five explicit dword zero stores (20 bytes), no root free.',fft='NULL safe; frees +4 trigcache then +8 splitcache; three explicit dword zero stores (12 bytes), no root free.',bitrate='NULL safe; conditional frees offsets0/4/14/30/34/38, bitwriter vector at60 with count8 (zero invokes one entry, positive stride20); frees60 then64; memset104. Encoding-only allocation provenance remains separate.',bitwriter='Context must be non-NULL; unconditionally calls free(buffer at8), then five explicit zero dwords20; no context free. free(NULL) remains real callback behavior.'),
 scope='Raw-PE/Ghidra/public identity census only; no runtime/free-order oracle/native allocator/registry/live decoder/audio/Unity/production/C3 acceptance')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(f'PASS decoder-clear static census: {count} instructions / {len(calls)} direct / 2 indirect; no execution')
