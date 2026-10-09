"""Complete numeric raw/Ghidra audit of native floor1 unpack; no execution."""
from pathlib import Path
import argparse,hashlib,json,re,struct,importlib.util
import capstone
from capstone.x86 import X86_OP_IMM,X86_OP_MEM
root=Path.cwd().resolve();art=root/"Tools/Artifacts/CombatC3Animated"
spec=importlib.util.spec_from_file_location("frozen441",root/"Tools/Automation/Audit-NativeStaticBook441.py");helpers=importlib.util.module_from_spec(spec);spec.loader.exec_module(helpers)
sha=helpers.sha;pin=helpers.pin
CALLS={0x5544A3:0x55CA45,0x5544B3:0x56EA10,0x5544D3:0x56EA10,0x55451A:0x56EA10,0x554526:0x56EA10,0x55453E:0x56EA10,0x554579:0x56EA10,0x5545CE:0x56EA10,0x5545DD:0x56EA10,0x554619:0x56EA10,0x554677:0x554260}
STACK={-24:"maxclass+1",-20:"subbook cursor",-16:"borrowed codec_setup then reused rangebits",-12:"allocated info base",-8:"cumulative post count",-4:"partition/subbook cursor",8:"vi argument then partition loop cursor",12:"reader argument"}
# Explicit dynamic pointer identities; match every register-derived dereference.
DYNAMIC={0x554489:("eax","",1,28,"vi.codec_setup"),0x5544DE:("ecx","",1,0,"partitionclass cursor write"),0x554523:("esi","",1,-128,"class_dim indexed cursor write"),0x55452E:("esi","",1,-64,"class_subs indexed cursor write"),0x554546:("esi","",1,0,"class_book cursor write"),0x554548:("esi","",1,0,"class_book cursor read"),0x554555:("ecx","",1,24,"setup.books"),0x55455E:("esi","",1,-64,"class_subs cursor read"),0x554582:("edi","",1,0,"subbook cursor write"),0x554590:("ecx","",1,24,"setup.books"),0x554599:("esi","",1,-64,"class_subs cursor read"),0x5545FD:("ecx","",1,0,"partitionclass cursor read"),0x5545FF:("edi","edx",4,128,"class_dim[partitionclass]"),0x554621:("edi","",1,0,"postlist cursor write")}
FIXED={0x5544BB:(0,"partitions"),0x5544F1:(0,"partitions"),0x5545D7:(832,"mult"),0x5545ED:(0,"partitions"),0x55464C:(0,"partitions"),0x55465A:(836,"postlist[0]"),0x554664:(840,"postlist[1]")}
LEA={0x5544C8:("edi","",1,4,"partitionclass base"),0x554508:("edi","",1,320,"subbook base"),0x554511:("edi","",1,256,"class_book base"),0x5545F1:("edi","",1,4,"partitionclass base"),0x55460D:("edi","esi",4,844,"postlist+2 indexed base")}
def main():
 ap=argparse.ArgumentParser();ap.add_argument("--output",required=True);out=(root/ap.parse_args().output).resolve();assert out.is_relative_to(root/"Tools/Artifacts") and not out.exists()
 original=root/"Original Translated Game/age.exe";image=original.read_bytes();assert sha(image)==helpers.SHA
 pe=struct.unpack_from("<I",image,60)[0];assert image[pe:pe+4]==b"PE\0\0" and struct.unpack_from("<H",image,pe+4)[0]==0x14C
 opt=pe+24;assert struct.unpack_from("<H",image,opt)[0]==0x10B and struct.unpack_from("<I",image,opt+28)[0]==0x400000
 st=opt+struct.unpack_from("<H",image,pe+20)[0];sections=[]
 for n in range(struct.unpack_from("<H",image,pe+6)[0]):
  row=st+n*40;vs,va,rs,raw=struct.unpack_from("<IIII",image,row+8);sections.append((0x400000+va,min(vs,rs),raw,struct.unpack_from("<I",image,row+36)[0]))
 def locate(va,size):
  hits=[(raw+va-start,flags) for start,length,raw,flags in sections if start<=va and va+size<=start+length];assert len(hits)==1;return hits[0]
 identity=art/"NativeCodecLook444/identity.json";m=json.loads(identity.read_text(encoding="utf-8-sig"));assert m["status"]=="PASS_STATIC_EXPORT" and m["originalSha256"]==helpers.SHA
 listing=art/"NativeCodecLook444/function-00554480.txt";assert any(Path(r["path"]).name.lower()==listing.name.lower() and r["sha256"].upper()==sha(listing.read_bytes()) for r in m["files"])
 text=listing.read_text(encoding="utf-8-sig");assert helpers.ranges_from(text)==[(0x554480,0x554687)];gh=helpers.ghidra_insns(text)
 raw,flags=locate(0x554480,520);assert flags&0x20000000
 code=image[raw:raw+520];cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True;insns=list(cs.disasm(code,0x554480));assert sum(i.size for i in insns)==520 and len(insns)==181
 addresses={i.address for i in insns};assert set(gh)==addresses
 calls=[];branches=[];mem=[];rows=[];hist={}
 for i in insns:
  a=i.address;op=i.mnemonic.upper();gop,gargs=gh[a];assert helpers.ALIASES.get(op,op)==helpers.ALIASES.get(gop,gop),(hex(a),op,gop)
  assert op in set("PUSH MOV SUB XOR ADD OR CALL POP INC DEC CMP TEST LEA SHL JLE JL JGE JG JS JZ JE RET".split()),(hex(a),op)
  hist[op]=hist.get(op,0)+1;rows.append(dict(address=a,mnemonic=op,operands=i.op_str,ghidraOperands=gargs))
  if op=="CALL":
   assert i.operands[0].type==X86_OP_IMM and CALLS[a]==i.operands[0].imm==int(gargs,16) and i.imm_size==4
   calls.append(dict(instruction=a,target=CALLS[a],displacementOffset=i.imm_offset,kind={0x55CA45:"calloc1120",0x56EA10:"native bitread",0x554260:"native floor1 free_info"}[CALLS[a]]))
  elif op.startswith("J"):
   assert i.operands[0].type==X86_OP_IMM and i.operands[0].imm==int(gargs,16) and i.operands[0].imm in addresses
   branches.append(dict(instruction=a,target=i.operands[0].imm,mnemonic=op))
  for k,o in enumerate(i.operands):
   if o.type!=X86_OP_MEM:continue
   mm=o.mem;assert not mm.segment and o.size==4;shape=(i.reg_name(mm.base) if mm.base else "",i.reg_name(mm.index) if mm.index else "",mm.scale,mm.disp)
   direction=helpers.operand_direction(i,k)
   if shape[0]=="ebp":assert shape[1:]==("",1,mm.disp) and mm.disp in STACK;meaning=STACK[mm.disp]
   elif op=="LEA":assert a in LEA and shape==LEA[a][:4];meaning=LEA[a][4]
   elif a in DYNAMIC:assert shape==DYNAMIC[a][:4];meaning=DYNAMIC[a][4]
   else:assert a in FIXED and shape==("edi","",1,FIXED[a][0]);meaning=FIXED[a][1]
   mem.append(dict(instruction=a,operandIndex=k,base=shape[0],index=shape[1],scale=shape[2],displacement=shape[3],size=o.size,architecturalDirection=direction,capstoneAccess=o.access,semantics=meaning))
 assert len(calls)==11 and {c["instruction"]:c["target"] for c in calls}==CALLS and len(branches)==19 and len(mem)==66
 fid=art/"NativeFloorLook444Leaves/identity.json";fm=json.loads(fid.read_text(encoding="utf-8-sig"));assert fm["status"]=="PASS_STATIC_EXPORT" and fm["originalSha256"]==helpers.SHA
 fl=fid.parent/"function-00554260.txt";assert any(Path(r["path"]).name.lower()==fl.name.lower() and r["sha256"].upper()==sha(fl.read_bytes()) for r in fm["files"])
 ft=fl.read_text(encoding="utf-8-sig");assert helpers.ranges_from(ft)==[(0x554260,0x554283)];fg=helpers.ghidra_insns(ft)
 fr,ff=locate(0x554260,36);assert ff&0x20000000;fc=image[fr:fr+36];fi=list(cs.disasm(fc,0x554260));assert len(fi)==16 and sum(i.size for i in fi)==36 and set(fg)=={i.address for i in fi}
 for i in fi:
  op=i.mnemonic.upper();assert helpers.ALIASES.get(op,op)==helpers.ALIASES.get(fg[i.address][0],fg[i.address][0])
  if op=="CALL":
   assert i.operands[0].type==X86_OP_IMM and i.imm_size==4 and i.operands[0].imm=={0x554273:0x556A50,0x554279:0x55B5EB}[i.address]
   calls.append(dict(instruction=i.address,target=i.operands[0].imm,displacementOffset=1,kind="native retirement memset/free"))
  elif op.startswith("J"):
   assert i.address==0x554269 and i.operands[0].imm==0x554281
   branches.append(dict(instruction=i.address,target=0x554281,mnemonic=op))
  hist[op]=hist.get(op,0)+1
  for k,o in enumerate(i.operands):
   if o.type==X86_OP_MEM:
    assert i.address==0x554264 and k==1 and i.reg_name(o.mem.base)=="ebp" and not o.mem.index and o.mem.disp==8 and o.size==4
    mem.append(dict(instruction=i.address,operandIndex=1,base="ebp",index="",scale=1,displacement=8,size=4,architecturalDirection="read",capstoneAccess=o.access,semantics="free_info pointer argument"))
 pub=art/"NativeCodec381Sources";pubid=pub/"identity.json";pm=json.loads(pubid.read_text(encoding="utf-8-sig"));assert pm["status"]=="PASS_PUBLIC_SOURCE_EXTRACTION"
 evidence=[pin(original),pin(identity),pin(listing),pin(fid),pin(fl),pin(pubid),pin(root/"Tools/Automation/Audit-NativeStaticBook441.py")]
 for rel in ("vorbis/lib/floor1.c","vorbis/lib/backends.h","vorbis/lib/codec_internal.h","vorbis/COPYING"):
  p=pub/rel;assert any(r["path"]==p.relative_to(root).as_posix() and r["sha256"].upper()==sha(p.read_bytes()) for r in pm["files"]);evidence.append(pin(p))
 src=(pub/"vorbis/lib/floor1.c").read_text(encoding="utf-8-sig");body=helpers.extract_function(src,"static vorbis_info_floor *floor1_unpack")
 for fact in ("info->partitions=oggpack_read(opb,5)","info->class_subs[j]=oggpack_read(opb,2)","info->class_subbook[j][k]=oggpack_read(opb,8)-1", "info->mult=oggpack_read(opb,2)+1", "rangebits=oggpack_read(opb,4)","floor1_free_info(info)"):
  assert fact in body,fact
 result=dict(status="PASS_STATIC_NATIVE_FLOOR_PARSE_AUDIT",originalSha256=helpers.SHA,spans=[dict(start=0x554480,end=0x554687,rawOffset=raw,length=520,sha256=sha(code),instructionCount=181),dict(start=0x554260,end=0x554283,rawOffset=fr,length=36,sha256=sha(fc),instructionCount=16)],instructionCount=197,parserInstructionCount=181,freeInstructionCount=16,mnemonicCounts=hist,directCalls=calls,branchTargets=branches,memoryOperands=mem,globalOperands=[],evidence=evidence,layout=dict(size=1120,partitions=0,partitionclass=4,class_dim=128,class_subs=192,class_book=256,class_subbook=320,mult=832,postlist=836),requiredDomain="Static only. Positive bounded setup.books and valid independently packed header graph. Partitions0..31/classes0..15/dim1..8/subs0..3/post total<=63 for native1120/public VIF_POSIT. Ensure class-book IDs/subbook sentinels and rangebits/post widths valid before look. EOF does not universally reject: partitions=-1 skips loops, mult/read rangebits can produce native masked shifts; truncated class IDs may remain -1 and make negative-index reads. Runtime harness must preflight unsafe prefixes, preserve actual native return/cursor, and distinguish parser acceptance from valid downstream look. Native allocation failure/malformed graph safety/shared setup excluded.")
 out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+"\n",encoding="utf-8");print("PASS_STATIC_NATIVE_FLOOR_PARSE_AUDIT:197 instructions;13 calls;67 memory operands; no execution")
if __name__=="__main__":main()
