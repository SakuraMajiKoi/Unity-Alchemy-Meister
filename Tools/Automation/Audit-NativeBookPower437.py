"""Full native quantvals/power/floor family, bounded numeric metadata only."""
from pathlib import Path
import argparse,hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_MEM,X86_OP_IMM
ROOT=Path.cwd().resolve();ART=ROOT/'Tools/Artifacts/CombatC3Animated';SHA='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
FUNCTIONS={
 0x548EB0:['NativeBookInit431Extra'],0x5579E0:['NativeBookMath433'],0x557A3D:['NativeBookMath433Leaves'],
 0x55F5C0:['NativeBookMath433Leaves'],0x55F5D9:['NativePower435','NativePower435Tail'],
 0x559E80:['NativeBookMath433'],0x56BE02:['NativeBookMath433Leaves'],
 0x55F430:['NativePower435'],0x55F445:['NativePower435'],0x55F475:['NativePower435'],0x55F4CE:['NativePower435'],0x55F519:['NativePower435'],
}
# Inclusive endpoints: ((x & 0xFF)+1)&0x1FE reaches256;
# ((x & 0x1FF)+1)&0x3FE reaches512. Increment precedes second mask.
# Every indexed table extent follows its explicit mask/scale in both normal
# and alternate SSE paths; no image-wide table or unrelated string exposure.
TABLES={0x59EEF0:1032,0x59F300:2064,0x59FB10:1032,0x59FF20:2064,0x5A0730:2056,0x5A0F40:4112,0x5A1F70:2048}
INDEX={0x59EEF0:('', 'eax',4,256),0x59F300:('', 'eax',4,512),0x59FB10:('', 'eax',4,256),0x59FF20:('', 'eax',4,512),0x5A0730:('', 'eax',4,512),0x5A0F40:('', 'eax',8,512),0x5A1F70:('eax','',1,2032)}
FLAGS={0x5CE844:'owned explicit feature-dispatch fixture; live original flag unknown',0x5CC960:'owned explicit CRT math-runtime policy fixture; live original flag unknown'}
EXTERNAL={0x557C30:'pinned425 actual truncation',0x568C52:'pinned434 actual control helper',0x55E40F:'excluded libm error',0x55F3E7:'excluded CRT error',0x55F3D0:'excluded CRT power error',0x560381:'excluded generic CRT power fallback',0x557C02:'excluded negative/zero power integer classification',0x5694D1:'excluded special-value classification',0x569BDE:'excluded NaN handler',0x569C94:'excluded CRT floor exception'}
def sha(b):return hashlib.sha256(b).hexdigest().upper()
def pin(p):return dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p.read_bytes()))
def verify(r):assert sha((ROOT/r['path']).read_bytes())==r['sha256'].upper()
ap=argparse.ArgumentParser();ap.add_argument('--output',required=True);out=(ROOT/ap.parse_args().output).resolve();assert out.is_relative_to(ROOT/'Tools/Artifacts') and not out.exists()
p=ROOT/'Original Translated Game/age.exe';image=p.read_bytes();assert sha(image)==SHA
pe=struct.unpack_from('<I',image,60)[0];assert image[pe:pe+4]==b'PE\0\0' and struct.unpack_from('<H',image,pe+4)[0]==0x14C
table=pe+24+struct.unpack_from('<H',image,pe+20)[0];sections=[]
for i in range(struct.unpack_from('<H',image,pe+6)[0]):
 virtual,va,n,raw=struct.unpack_from('<IIII',image,table+i*40+8);flags=struct.unpack_from('<I',image,table+i*40+36)[0];sections.append((va+0x400000,virtual,n,raw,flags))
def section(a,n):
 found=[s for s in sections if s[0]<=a and a+n<=s[0]+s[1]];assert len(found)==1;return found[0]
def locate(a,n):
 s=section(a,n);assert a+n<=s[0]+s[2];return s[3]+a-s[0]
decoder=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);decoder.detail=True
spans=[];calls=[];branches=[];reads=[];anchors=[];memory=[];evidence=[pin(p)];addresses=set();constants={};seen_folders=set();count=0
aliases={'JE':'JZ','JNE':'JNZ','JAE':'JNC','JB':'JC','SAL':'SHL'}
for entry,folders in FUNCTIONS.items():
 gh={};ranges=None
 for folder in folders:
  identity=ART/folder/'identity.json';m=json.loads(identity.read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_EXPORT' and m['originalSha256']==SHA
  for ref in m['files']:verify(ref)
  listing=ART/folder/f'function-{entry:08X}.txt';text=listing.read_text(encoding='utf-8-sig');decl=[(int(a,16),int(b,16)) for a,b in re.findall(r'\[([0-9a-f]{8}), ([0-9a-f]{8})\]',text.split('DISASSEMBLY')[0])]
  if ranges is None:ranges=decl
  else:assert ranges==decl
  rows={int(a,16):(op,args.strip()) for a,op,args in re.findall(r'^([0-9a-f]{8})[ \t]+([A-Z0-9]+)[ \t]*(.*)$',text.split('DISASSEMBLY')[1].split('DECOMPILATION')[0],re.M)}
  assert not set(gh)&set(rows);gh.update(rows);evidence.extend([pin(identity),pin(listing)])
 local_addresses=set();split_wait=set();local_calls=[]
 for start,end in ranges:
  raw=locate(start,end-start+1);data=image[raw:raw+end-start+1];decoded=list(decoder.disasm(data,start));assert sum(i.size for i in decoded)==len(data)
  spans.append(dict(function=entry,start=start,end=end,rawOffset=raw,length=len(data),sha256=sha(data),instructions=len(decoded)))
  for ordinal,ins in enumerate(decoded):
   count+=1;addresses.add(ins.address);local_addresses.add(ins.address);op=ins.mnemonic.upper()
   if op=='WAIT':
    assert ins.address in gh and gh[ins.address][0] in ('FSTCW','FSTSW','FSAVE') and ins.size==1 and bytes(ins.bytes)==b'\x9B'
    nxt=decoded[ordinal+1];assert nxt.address==ins.address+1 and nxt.mnemonic.upper()=={'FSTCW':'FNSTCW','FSTSW':'FNSTSW','FSAVE':'FNSAVE'}[gh[ins.address][0]];split_wait.add(nxt.address);gh_op,gh_args=gh[ins.address]
   elif ins.address in split_wait:gh_op,gh_args=gh[ins.address-1]
   else:
    assert ins.address in gh,(hex(ins.address),'missing complete Ghidra row');gh_op,gh_args=gh[ins.address];assert aliases.get(op,op)==aliases.get(gh_op,gh_op),(hex(ins.address),op,gh_op)
   if op=='CALL' or op.startswith('J'):
    assert ins.operands[0].type==X86_OP_IMM and (ins.operands[0].imm&0xFFFFFFFF)==int(gh_args,16)
    r=dict(instruction=ins.address,target=ins.operands[0].imm&0xFFFFFFFF,displacementOffset=ins.imm_offset,displacementSize=ins.imm_size,size=ins.size,mnemonic=op)
    if op=='CALL':assert ins.size==5 and ins.imm_offset==1 and ins.imm_size==4;calls.append(r);local_calls.append(r)
    else:branches.append(r)
   for oi,operand in enumerate(ins.operands):
    if operand.type!=X86_OP_MEM:continue
    m=operand.mem;bn=ins.reg_name(m.base) or '';ix=ins.reg_name(m.index) or '';disp=m.disp&0xFFFFFFFF;assert not m.segment
    kind='';direction='read'
    if op=='LEA':
     kind='address-only';direction='none'
     if not bn and not ix:
      assert disp==0x5C6788 and entry==0x557A3D
      anchors.append(dict(instruction=ins.address,address=disp,displacementOffset=ins.disp_offset,kind='opaque CRT error descriptor identity; no bytes read; relocate to owned no-access anchor'))
    elif disp>=0x400000 and (not bn or bn=='eax'):
     assert (not bn and not ix) or disp in TABLES
     if disp in TABLES and (bn or ix):
      expected=INDEX[disp];assert (bn,ix,m.scale)==expected[:3] and operand.size in (8,16);assert expected[3]*m.scale+operand.size<=TABLES[disp];kind='SSE numeric lookup, explicit mask/scale bounded';length=TABLES[disp]
     elif disp in FLAGS:assert not bn and not ix and operand.size==4 and op=='CMP';kind=FLAGS[disp];length=4
     else:assert not bn and not ix and operand.size in (4,8,10,16);kind='private numeric/control snapshot; original live contents unknown';length=operand.size
     if disp not in FLAGS:
      constants[disp]=max(constants.get(disp,0),length)
     reads.append(dict(instruction=ins.address,address=disp,size=operand.size,displacementOffset=ins.disp_offset,base=bn,index=ix,scale=m.scale,kind=kind))
    else:
     assert bn in ('esp','ebp','eax','ecx','edx') and operand.size in (1,2,4,8,10,16,108),(hex(ins.address),op,ins.op_str,operand.size)
     if bn in ('esp','ebp'):kind='owned arguments/aligned scratch/saved FPU state';assert not ix and -16<=m.disp<=0x24
     elif entry==0x548EB0:kind='static book dim/entries';assert bn=='eax' and not ix and m.disp in (0,4) and operand.size==4
     elif entry==0x55F475:kind='double operand pointer';assert bn=='edx' and not ix and m.disp in (0,4)
     else:kind='owned stack-addressed FPU exception scratch; excluded route';assert entry in (0x557A3D,0x559E80)
     if op in ('FST','FSTP','FSTCW','FNSTCW','FSTSW','FNSTSW','FNSAVE','STMXCSR') or (oi==0 and op in ('MOV','MOVQ','MOVLPD','MOVDQU')):direction='write'
     elif oi==0 and op in ('ADD','SUB','AND','OR','SHL','SHR'):direction='read+write'
    memory.append(dict(instruction=ins.address,base=bn,index=ix,displacement=m.disp,scale=m.scale,size=operand.size,rawCapstoneAccess=operand.access,architecturalDirection=direction,kind=kind))
 assert local_addresses==set(gh)|split_wait,(hex(entry),'complete raw/Ghidra coverage')
 assert {c['instruction'] for c in local_calls}=={a for a,(op,args) in gh.items() if op=='CALL'}
for c in calls:assert c['target'] in FUNCTIONS or c['target'] in EXTERNAL,(hex(c['instruction']),hex(c['target']))
for b in branches:assert b['target'] in addresses or b['target'] in EXTERNAL,(hex(b['instruction']),hex(b['target']))
snapshots=[]
for address,n in sorted(constants.items()):
 raw=locate(address,n);s=section(address,n);snapshots.append(dict(address=address,rawOffset=raw,length=n,sha256=sha(image[raw:raw+n]),originalSectionWritable=bool(s[4]&0x80000000),liveNativeValueKnown=False,ownedSnapshotReadOnly=True,indexedTable=address in TABLES))
flag_records=[]
for address,meaning in FLAGS.items():
 s=section(address,4);assert address>=s[0]+s[2];flag_records.append(dict(address=address,length=4,PEVirtualZeroTail=True,liveNativeValueKnown=False,meaning=meaning,requiredOwnedFixtures=[0,1]))
for name,status in [('NativeTruncation425Acceptance.json','PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'),('NativeFloatUnpack434Acceptance.json','PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE')]:
 path=ART/name;m=json.loads(path.read_text(encoding='utf-8-sig'));assert m['status']==status;evidence.append(pin(path))
 for section_name in ('sources','static','reports','regressions','dependencies'):
  for ref in m[section_name]:verify(ref)
public=ART/'NativeCodec381Sources';m=json.loads((public/'identity.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_PUBLIC_SOURCE_EXTRACTION'
for ref in m['files']:verify(ref)
evidence.extend([pin(public/'identity.json'),pin(public/'vorbis/lib/sharedbook.c'),pin(public/'vorbis/lib/codebook.h'),pin(public/'vorbis/COPYING')])
result=dict(status='PASS_STATIC_NATIVE_BOOK_POWER_AUDIT',originalSha256=SHA,spans=spans,instructionCount=count,directCalls=calls,branches=branches,globalReads=reads,constants=snapshots,flags=flag_records,opaqueAnchors=anchors,indexedTableContracts={str(k):dict(length=TABLES[k],base=INDEX[k][0],index=INDEX[k][1],scale=INDEX[k][2],maximumIndex=INDEX[k][3]) for k in TABLES},externalTargets={str(k):v for k,v in EXTERNAL.items()},evidence=evidence,
 scope='Static complete quantvals/native SSE and x87 power/floor family only. Intended owned positive entries1..65536/dim1..16 nearest24/53 and explicit0/1 flags; encoded-domain CRT exception routes must trap. Native math context/policy/live flags unknown; no code execution/audio/header/shared setup/Unity/production/C3 proof. Integer correction requires tested nonoverflow domain and owned timeout; table index bounds derive explicit SSE masks, not guessed content.')
out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
print(f'PASS_STATIC_NATIVE_BOOK_POWER_AUDIT: {count} instructions; {len(calls)} calls; {len(reads)} global/table operands; no execution')
