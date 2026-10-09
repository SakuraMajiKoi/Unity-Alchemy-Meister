"""Pin complete canonical book/lifetime functions; static inspection only."""
from pathlib import Path
import argparse, hashlib, json, re, struct
import capstone
from capstone.x86 import X86_OP_MEM, X86_OP_IMM

ROOT=Path.cwd().resolve(); ART=ROOT/'Tools/Artifacts/CombatC3Animated'
SHA='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
FUNCTIONS={
 0x548CA0:('NativeBookInit431',[(0x548CA0,0x548CB6)],'unsigned stack argument bit length'),
 0x548D00:('NativeBookInit431',[(0x548D00,0x548DCA),(0x548DD0,0x548EA5)],'canonical words, marker33 stack, guarded length and output arrays'),
 0x549360:('NativeBookInit431',[(0x549360,0x54942C)],'static book52 ownership flag48, quantlist32, lengths8, nearest36 and threshold40 trees'),
 0x549430:('NativeCodecInit429',[(0x549430,0x54944E)],'static book52 destroy gated by ownership flag48'),
 0x549450:('NativeBookInit431',[(0x549450,0x5494B6)],'decoded book44 clear; five pointer fields16 through32'),
 0x549580:('NativeBookInit431Extra',[(0x549580,0x54959A)],'two pointer-to-uint32 arguments; unsigned greater comparator'),
}
CALLS={0x548D33:0x55C713,0x548D4E:0x556A50,0x548DC2:0x556EAE,0x548E8B:0x55B5EB,0x548E9D:0x556EAE,
 0x549379:0x55B5EB,0x549389:0x55B5EB,0x54939B:0x55B5EB,0x5493A7:0x55B5EB,0x5493B3:0x55B5EB,
 0x5493BF:0x55B5EB,0x5493DE:0x55B5EB,0x5493F0:0x55B5EB,0x5493FC:0x55B5EB,0x549415:0x55B5EB,
 0x549422:0x556A50,0x54943E:0x549360,0x549444:0x55B5EB,0x54945F:0x55B5EB,0x54946F:0x55B5EB,
 0x54947F:0x55B5EB,0x54948F:0x55B5EB,0x54949F:0x55B5EB,0x5494AC:0x556A50}
OPS=set('PUSH MOV SUB XOR POP LEA TEST JNZ JZ JE JNE JLE JG JL JGE JMP JNS JA JAE JB JBE CALL ADD SHR SHL AND OR INC DEC CMP RET SBB NEG'.split())
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return {'path':p.relative_to(ROOT).as_posix(),'sha256':sha(p.read_bytes())}
def verify(ref):
 p=ROOT/ref['path'];assert sha(p.read_bytes())==ref['sha256'].upper();return p
ap=argparse.ArgumentParser();ap.add_argument('--output',required=True);out=(ROOT/ap.parse_args().output).resolve()
assert out.is_relative_to(ROOT/'Tools/Artifacts') and not out.exists()
original=ROOT/'Original Translated Game/age.exe';image=original.read_bytes();assert sha(image)==SHA
pe=struct.unpack_from('<I',image,60)[0];assert image[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0]==0x14C
base=struct.unpack_from('<I',image,pe+52)[0];assert base==0x400000
table=pe+24+struct.unpack_from('<H',image,pe+20)[0];sections=[]
for i in range(struct.unpack_from('<H',image,pe+6)[0]):
 virtual,va,size,raw=struct.unpack_from('<IIII',image,table+i*40+8);sections.append((base+va,size,raw))
def locate(a,n):
 found=[r+a-v for v,s,r in sections if v<=a and a+n<=v+s];assert len(found)==1;return found[0]
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
spans=[];calls=[];branches=[];reads=[];memory=[];addresses=set();evidence=[pin(original)];count=0
for entry,(folder,ranges,meaning) in FUNCTIONS.items():
 identity=ART/folder/'identity.json';m=json.loads(identity.read_text(encoding='utf-8-sig'))
 assert m['status']=='PASS_STATIC_EXPORT' and m['originalSha256']==SHA
 for ref in m['files']:verify(ref)
 listing=ART/folder/f'function-{entry:08X}.txt';text=listing.read_text(encoding='utf-8-sig')
 gh={int(a,16):(op,args.strip()) for a,op,args in re.findall(r'^([0-9a-f]{8})[ \t]+([A-Z]+)[ \t]*(.*)$',text.split('DISASSEMBLY')[1].split('DECOMPILATION')[0],re.M)}
 assert [[int(a,16),int(b,16)] for a,b in re.findall(r'\[([0-9a-f]{8}), ([0-9a-f]{8})\]',text.split('parameters=')[0])]==[list(r) for r in ranges]
 evidence.extend([pin(identity),pin(listing)]);function_addresses=set()
 for start,end in ranges:
  raw=locate(start,end-start+1);data=image[raw:raw+end-start+1];instructions=list(decoder.disasm(data,start))
  assert sum(i.size for i in instructions)==len(data)
  spans.append(dict(start=start,end=end,rawOffset=raw,length=len(data),sha256=sha(data),function=entry,instructions=len(instructions)))
  for ins in instructions:
   assert ins.address in gh and ins.mnemonic.upper() in OPS,(hex(ins.address),ins.mnemonic)
   op=ins.mnemonic.upper();gh_op,gh_args=gh[ins.address]
   aliases={'JE':'JZ','JNE':'JNZ'};assert aliases.get(op,op)==aliases.get(gh_op,gh_op)
   count+=1;addresses.add(ins.address);function_addresses.add(ins.address)
   if op=='CALL':
    assert ins.operands[0].type==X86_OP_IMM and ins.operands[0].imm==CALLS[ins.address]==int(gh_args,16)
    calls.append(dict(instruction=ins.address,target=ins.operands[0].imm,displacementOffset=ins.imm_offset));assert ins.size==5 and ins.imm_offset==1
   elif op.startswith('J'):
    assert ins.operands[0].type==X86_OP_IMM and ins.operands[0].imm==int(gh_args,16)
    branches.append(dict(instruction=ins.address,target=ins.operands[0].imm,function=entry))
   for operand in ins.operands:
    if operand.type!=X86_OP_MEM:continue
    mm=operand.mem;bn=ins.reg_name(mm.base) or '';ix=ins.reg_name(mm.index) or ''
    assert not mm.segment and operand.size==4
    d=mm.disp if mm.disp<0x80000000 else mm.disp-0x100000000
    kind=''
    if not bn and not ix:
     assert ins.address==0x548D09 and mm.disp==0x5C6750 and operand.access==1
     kind='private cookie snapshot; original mutable live value unknown';reads.append(dict(instruction=ins.address,address=mm.disp,displacementOffset=ins.disp_offset))
    elif op=='LEA':kind='address arithmetic only'
    elif bn=='ebp':
     assert -148<=d<=16 and ix in ('','eax','ecx') and (not ix or (entry==0x548D00 and mm.scale==4 and d in (-136,-140)))
     kind='bounded arguments/locals; indexed canonical marker33'
    elif entry==0x548D00:
     if ins.address==0x548E3B:
      assert (bn,ix,d,mm.scale)==('eax','',0,1);kind='marker33 address derived by LEA548E32'
     else:
      assert (bn,ix,d,mm.scale) in {('edi','',0,1),('ebx','',0,1),('eax','edi',0,4),('edx','esi',0,4)}
      kind='bounded canonical input lengths or compact/full output'
    elif entry==0x549360:
     assert not ix and ((bn=='esi' and d in (8,32,36,40,48)) or (bn in ('eax','ecx','edx') and d in (0,4,8,12,16,20)))
     kind='static book field or owned nearest24/threshold16 tree'
    elif entry==0x549430:assert bn=='esi' and not ix and d==48;kind='static book allocation flag'
    elif entry==0x549450:assert bn=='esi' and not ix and d in (16,20,24,28,32);kind='decoded book allocation field'
    elif entry==0x549580:assert bn in ('eax','ecx','edx') and not ix and d==0;kind='comparator pointer table and uint32 code'
    else:raise AssertionError((hex(ins.address),'unclassified memory'))
    memory.append(dict(instruction=ins.address,base=bn,index=ix,displacement=d,scale=mm.scale,size=operand.size,access=operand.access,kind=kind))
 assert set(gh)==function_addresses,(hex(entry),'complete listing')
 assert all(b['target'] in function_addresses for b in branches if b['function']==entry)
assert {c['instruction'] for c in calls}==set(CALLS)
public=ART/'NativeCodec381Sources';identity=public/'identity.json';m=json.loads(identity.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_PUBLIC_SOURCE_EXTRACTION'
for ref in m['files']:verify(ref)
evidence.append(pin(identity))
for name in ('vorbis/COPYING','vorbis/lib/sharedbook.c','vorbis/lib/codebook.h'):evidence.append(pin(public/name))
stack=ART/'NativeStrided410CompleteAudit/audit.json';s=json.loads(stack.read_text(encoding='utf-8-sig'));assert s['status']=='PASS_STATIC_STRIDED_STACK_AUDIT'
for ref in s['evidence']:verify(ref)
evidence.append(pin(stack));cookie=next(p for p in s['spans'] if p['start']==0x556EAE);assert cookie['length']==15
snapshot=s['cookie'];assert snapshot['start']==0x5C6750 and snapshot['length']==4
result=dict(status='PASS_STATIC_NATIVE_BOOK_SETUP_AUDIT',originalSha256=SHA,spans=spans,instructionCount=count,directCalls=calls,branchTargets=branches,globalReads=reads,memoryAccesses=memory,cookieSpan=cookie,cookieSnapshot=snapshot,evidence=evidence,
 scope='Complete canonical words, unsigned ilog, unsigned code comparator, static clear/destroy and decoded clear. Static byte/operand/control-flow audit only. Integer native book setup dependencies; excludes root/unquantize/float unpack/quantvals/native math/allocators/header/shared DSP/live context/Unity/production/C3. Domain lengths0..32 and exact compact count; allocation callbacks owned; invalid overfull tested separately. Comparator equal returns -1; valid-code uniqueness must be checked before qsort.')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS_STATIC_NATIVE_BOOK_SETUP_AUDIT: {count} instructions; {len(calls)} calls; no execution')
