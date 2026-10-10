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
functions=[(5540336, 'NativeCodec378Numeric', [(5540336, 5540673)], 129), (5539216, 'NativeHeader441', [(5539216, 5539412)], 77), (5539424, 'NativeHeader441', [(5539424, 5539644)], 87), (5538576, 'NativeHeader441', [(5538576, 5538611)], 18), (5538624, 'NativeCodecInit429', [(5538624, 5538644)], 10), (5538656, 'NativeOuterHeader465CommentClear', [(5538656, 5538766)], 48), (5695536, 'NativeSynthesis420ReadInit', [(5695536, 5695565)], 13)]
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
assert globals_==[dict(instruction=0x5489f6,address=0x5c6750,index=None,scale=1,displacementOffset=1)], globals_
assert by[0x548a07].op_str=='esi, dword ptr [ebp + 0x10]'
assert by[0x548591].op_str=='ebx, dword ptr [edi + 0x1c]'
assert by[0x548668].operands[0].imm==32
assert by[0x548316].op_str=='esi, esi' and by[0x548311].op_str=='esi, eax'
# Comment clear skips guarded frees on NULL, but still dereferences ESI in
# the common zero tail: caller must supply a non-NULL context.
assert by[0x548369].operands[0].imm==0x5483bf and by[0x5483c1].op_str=='dword ptr [esi], eax'
public=a/'NativeCodec381Sources';ident=public/'identity.json';m=json.loads(ident.read_text(encoding='utf-8-sig'))
for rel in ('vorbis/lib/info.c','ogg/src/bitwise.c','vorbis/include/vorbis/codec.h'):
 p=public/rel;assert any(q['path']==p.relative_to(r).as_posix() and q['sha256'].upper()==sha(p.read_bytes()) for q in m['files']);evidence.append(pin(p))
evidence.extend([pin(ident),pin(Path(__file__))])
result=dict(status='PASS_STATIC_NATIVE_OUTER_HEADER_AUDIT',instructionCount=count,spans=spans,directCalls=calls,indirectCalls=indirect,branches=branches,memoryAccesses=memory,globalOperands=globals_,evidence=evidence,contracts=dict(dispatch='cdecl info/comment/ogg_packet; NULL packet returns -133; six Vorbis signature bytes read; types1/3/5 require native ordering/BOS/rate/vendor; errors -132/-133/-134/-129 remain distinct',identification='EDI info, ESI reader; version/channel/rate/bitrate/block exponents/framing; setup absence -129; version nonzero -134 without cleanup; invalid remaining info clears info/setup',comment='ESI comment, cdecl reader; positive bounded lengths allocate N+1 zero bytes, pointer/length arrays count+1; error routes actual comment clear',readstring='EAX nonnegative byte count, ECX destination, EBX reader; bytewise bitread8; negative count unsafe/excluded',commentClear='NON-NULL context required; frees entries, pointers, lengths, vendor then explicitly zeroes16 bytes; apparent NULL guard does not protect zero tail',readinit='cdecl reader/buffer/length; writes five32-bit reader fields'),scope='Static raw-PE/Ghidra/public census only; no runtime/original process/managed/Unity/C3 acceptance')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(f'PASS outer header census {count} instructions/{len(calls)} calls/{len(branches)} branches; no execution')
