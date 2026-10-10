"""Independent raw PE census of complete native Ogg decode/lifetime family."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output',required=True);out=(r/p.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=sha(p.read_bytes()))
original=r/'Original Translated Game/age.exe';image=original.read_bytes();assert sha(image)=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',image,60)[0];assert image[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0]==0x14c
opt=pe+24;assert struct.unpack_from('<H',image,opt)[0]==0x10b and struct.unpack_from('<I',image,opt+28)[0]==0x400000
sh=opt+struct.unpack_from('<H',image,pe+20)[0];sections=[]
for n in range(struct.unpack_from('<H',image,pe+6)[0]):
 vs,va,rs,raw=struct.unpack_from('<IIII',image,sh+40*n+8);sections.append((va+0x400000,min(vs,rs),raw,struct.unpack_from('<I',image,sh+40*n+36)[0]))
def locate(addr,n):
 matches=[(raw+addr-start,flags) for start,size,raw,flags in sections if start<=addr and addr+n<=start+size];assert len(matches)==1;return matches[0]
families={'NativeOgg469PageClosure':[0x546B40,0x546B50,0x546B70,0x546BB0,0x546C40,0x546C70,0x546D10,0x546D60,0x546D90,0x546F50,0x546F70,0x547370], 'NativeOgg469Checksum':[0x546DD0], 'NativeOgg379Numeric':[0x546CA0,0x546EA0,0x546ED0,0x547090,0x5470E0,0x547480,0x546B90,0x547350], 'NativeSound375DecoderLifetime':[0x546E70]}
evidence=[pin(original)];spans=[];calls=[];branches=[];globals_=[];memory=[];all_addresses=set();cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True
aliases={'JE':'JZ','JNE':'JNZ','SAL':'SHL','JC':'JB','JNC':'JAE','MOVABS':'MOV'}
for folder,entries in families.items():
 ident=a/folder/'identity.json';m=json.loads(ident.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_EXPORT' and m['originalSha256']==sha(image);evidence.append(pin(ident))
 for entry in entries:
  files=[q for q in m['files'] if Path(q['path']).name.lower()==f'function-{entry:08x}.txt'];assert len(files)==1
  source=r/files[0]['path'];assert sha(source.read_bytes())==files[0]['sha256'].upper();evidence.append(pin(source));text=source.read_text(encoding='utf-8-sig');head,listing=text.split('DISASSEMBLY\n',1);ranges=[(int(x,16),int(y,16)) for x,y in re.findall(r'\[([0-9a-fA-F]{8}), ([0-9a-fA-F]{8})\]',head)];assert ranges
  rows={}
  for line in listing.split('DECOMPILATION',1)[0].splitlines():
   if line.strip():
    parts=line.split(None,2);addr=int(parts[0],16);assert addr not in rows;rows[addr]=(parts[1],parts[2] if len(parts)>2 else '')
  observed=set()
  for start,end in ranges:
   raw,flags=locate(start,end-start+1);assert flags&0x20000000;data=image[raw:raw+end-start+1];instructions=list(cs.disasm(data,start));assert sum(i.size for i in instructions)==len(data)
   spans.append(dict(entry=entry,start=start,rawOffset=raw,length=len(data),sha256=sha(data),instructionCount=len(instructions)))
   for i in instructions:
    assert i.address not in all_addresses;all_addresses.add(i.address);observed.add(i.address);gh,args=rows[i.address];assert aliases.get(i.mnemonic.upper(),i.mnemonic.upper())==gh,(hex(i.address),i.mnemonic,gh)
    if i.mnemonic=='call':
     assert i.operands[0].type==X86_OP_IMM;target=i.operands[0].imm;assert args.lower()==f'0x{target:08x}';calls.append(dict(instruction=i.address,target=target,displacementOffset=i.imm_offset))
    if i.mnemonic.startswith('j'):
     assert i.operands[0].type==X86_OP_IMM;branches.append(dict(instruction=i.address,target=i.operands[0].imm,mnemonic=i.mnemonic))
    for o in i.operands:
     if o.type!=X86_OP_MEM:continue
     z=o.mem;memory.append(dict(instruction=i.address,size=o.size,base=i.reg_name(z.base),index=i.reg_name(z.index),scale=z.scale,displacement=z.disp,access=o.access))
     if not z.base:globals_.append(dict(instruction=i.address,address=z.disp,index=i.reg_name(z.index),scale=z.scale,displacementOffset=i.disp_offset))
  assert observed==set(rows)
assert all(q['target'] in all_addresses for q in branches)
externals={0x556A50,0x55C713,0x55C998,0x55B5EB,0x557260,0x556EF0,0x559740}
assert all(q['target'] in all_addresses or q['target'] in externals for q in calls)
assert len(globals_)==2 and all(q['address']==0x5BF9D0 and q['scale']==4 and q['index']=='edi' for q in globals_)
raw,_=locate(0x5BF9D0,1024);table=image[raw:raw+1024];values=[]
for i in range(256):
 value=i<<24
 for bit in range(8):value=((value<<1)^(0x04C11DB7 if value&0x80000000 else 0))&0xFFFFFFFF
 values.append(value)
assert struct.unpack('<256I',table)==tuple(values)
public=a/'NativeCodec381Sources';ident=public/'identity.json';m=json.loads(ident.read_text(encoding='utf-8-sig'));evidence.append(pin(ident))
for name in ('ogg/src/framing.c','ogg/include/ogg/ogg.h'):
 source=public/name;q=next(q for q in m['files'] if q['path']==source.relative_to(r).as_posix());assert sha(source.read_bytes())==q['sha256'].upper();evidence.append(pin(source))
evidence.append(pin(Path(__file__)))
result=dict(status='PASS_STATIC_NATIVE_OGG_FAMILY_AUDIT',instructionCount=len(all_addresses),functionCount=sum(map(len,families.values())),spans=spans,directCalls=calls,branches=branches,globalOperands=globals_,memoryAccesses=memory,crcTable=dict(address=0x5BF9D0,rawOffset=raw,length=1024,sha256=sha(table),polynomial=0x04C11DB7),externalTargets=sorted(externals),evidence=evidence,contracts=dict(packetout='547480 cdecl wrapper binds EAX stream and ESI packet then calls547370 with advance1; internal ABI is not cdecl.',stream='546CA0 nonnull memset360 then malloc16384/4096/8192, serial; NULL returns-1. Clear546D10 frees existing arrays then memset360.',sync='546E70 nullable zero28; reserve546ED0 moves unread prefix and malloc/realloc fill+request+4096; commit546F50 checks remaining capacity; clear546EA0 frees then calls native init; reset547350 preserves storage.',pages='Native checksum writes checksum bytes during seek, then restores original checksum. Pagein uses native neighboring page attributes and growth helpers; packetout preserves raw BOS/EOS bit masks. Public parity not established by this census.'),scope='Static raw-PE/Ghidra/public and independent CRC polynomial only; no runtime/page/packet/lifetime/integration/C3 acceptance')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8');print(f'PASS native Ogg family census {len(all_addresses)} instructions/{result["functionCount"]} functions/{len(calls)} calls/{len(branches)} branches; no execution')
