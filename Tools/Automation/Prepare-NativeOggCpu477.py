"""Derive actual complete owner profile with observed SSE flag and PE-origin policy."""
from pathlib import Path
import hashlib,json,re,struct
import capstone
from capstone.x86 import X86_OP_MEM,X86_OP_IMM
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
m=read(a/'NativeOggContexts473Acceptance.json')
for key in ('sources','static','reports','regressions','dependencies'):
 for q in m.get(key,[]):assert pin(r/q['path'])['sha256']==q['sha256'].upper(),q['path']
policy=a/'NativeMathPolicy477References/data-005cc960.txt';text=policy.read_text(encoding='utf-8-sig');source=r/'Original Translated Game/age.exe';data=source.read_bytes();assert pin(source)['sha256']=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',data,60)[0];opt=pe+24;sh=opt+struct.unpack_from('<H',data,pe+20)[0];base=struct.unpack_from('<I',data,opt+28)[0];sections=[]
for n in range(struct.unpack_from('<H',data,pe+6)[0]):
 vs,va,rs,raw=struct.unpack_from('<IIII',data,sh+n*40+8);flags=struct.unpack_from('<I',data,sh+n*40+36)[0];sections.append((base+va,vs,rs,raw,flags))
address=0x5cc960;owner=[q for q in sections if q[0]+q[2]<=address and address+4<=q[0]+q[1]];assert len(owner)==1 and 'initialWord=0x00000000' in text
refs=[int(q,16) for q in re.findall(r'^([0-9a-fA-F]{8}) type=READ ',text,re.M)];assert len(refs)==17
cs=capstone.Cs(capstone.CS_ARCH_X86,capstone.CS_MODE_32);cs.detail=True;locations=[]
for at in refs:
 section=next(q for q in sections if q[0]<=at<q[0]+min(q[1],q[2]));raw=section[3]+at-section[0];i=next(cs.disasm(data[raw:raw+15],at));assert i.mnemonic=='cmp' and i.operands[0].type==X86_OP_MEM and i.operands[0].mem.disp==address and not i.operands[0].mem.base and not i.operands[0].mem.index and i.operands[1].type==X86_OP_IMM and i.operands[1].imm==0;locations.append(raw+i.disp_offset)
literal=[]
for start,vs,rs,raw,flags in sections:
 if flags&0x20000000:
  pos=raw;end=raw+min(vs,rs)
  while True:
   pos=data.find(struct.pack('<I',address),pos,end)
   if pos<0:break
   literal.append(pos);pos+=1
assert sorted(literal)==sorted(locations)
audit=a/'NativeMathPolicy477Audit.json';assert not audit.exists();audit.write_text(json.dumps(dict(status='PASS_STATIC_NATIVE_CRT_POLICY_STORAGE_AUDIT',address=address,initialValue=0,provenance='PE loader zero-filled virtual tail,not raw file bytes',section=dict(start=owner[0][0],virtualSize=owner[0][1],rawSize=owner[0][2],rawOffset=owner[0][3]),directReferences=17,rawExecutableLiteralOccurrences=17,allReferencesAreReads=True,evidence=[pin(source),pin(policy),pin(a/'NativeMathPolicy477References/identity.json'),pin(Path(__file__))],limitations='No direct setter or executable address-taking literal found;dynamic aliases/external writes and actual canonical startup live value remain unproved.'),indent=2)+'\n',encoding='utf-8')
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_contexts_oracle473.cpp').read_text(encoding='utf-8')
needle='header.root.math.initialize(0,0,1);residue.math.initialize(0,0,1);';assert s.count(needle)==1
s=s.replace(needle,'header.root.math.initialize(observedFeature477,0,1);residue.math.initialize(observedFeature477,0,1);')
needle='    size_t cases=0,';assert s.count(needle)==1;s=s.replace(needle,'    int observedFeature477=IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE);require(observedFeature477==1,"observed host SSE2 raw BOOL profile");\n'+needle)
s=s.replace('PASS_SCOPED_NATIVE_OGG_CONTEXT_MATRIX_ORACLE','PASS_SCOPED_NATIVE_OGG_CPU_CONTEXT_ORACLE').replace('Independent public page/packet/float/PCM and two integer conversion routes.','Observed host raw SSE2 flag1;explicit CRT runtime policy0 from PE initial storage,not captured live policy. Independent public page/packet/float/PCM and two integer conversion routes.')
p=r/'Tools/Native/CodecOverlapOracle/codec_ogg_cpu_oracle477.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeOggContexts473.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeOggContexts473','Build-NativeOggCpu477').replace('codec_ogg_contexts_oracle473.cpp','codec_ogg_cpu_oracle477.cpp').replace('codec_ogg_contexts473.exe','codec_ogg_cpu477.exe')
needle='$sourcePins=$files|';assert s.count(needle)==1;s=s.replace(needle,"$files+=@('Tools/Automation/Prepare-NativeOggCpu477.py','Tools/Native/CodecOverlapOracle/codec_ogg_contexts_oracle473.cpp','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477Audit.json','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477References/data-005cc960.txt','Tools/Artifacts/CombatC3Animated/NativeMathPolicy477References/identity.json')\n"+needle)
p=r/'Tools/Automation/Build-NativeOggCpu477.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeOggContexts473.ps1').read_text(encoding='utf-8-sig').replace('Test-NativeOggContexts473','Test-NativeOggCpu477').replace('PASS_SCOPED_NATIVE_OGG_CONTEXT_MATRIX_ORACLE','PASS_SCOPED_NATIVE_OGG_CPU_CONTEXT_ORACLE')
needle='    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json")';assert s.count(needle)==1
s=s.replace(needle,"    $cpuBaseline=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json' -Raw|ConvertFrom-Json\n    for($i=0;$i -lt 64;$i++){if($result.pcmHashes[$i] -ne $cpuBaseline.pcmHashes[$i]-or$result.integerHashes[$i] -ne $cpuBaseline.integerHashes[$i]){throw 'Host SSE2 profile changed native whole float/S16 state'}}\n"+needle)
needle='$baselinePins=@()';s=s.replace(needle,"$baselinePins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json';sha256=(Get-FileHash 'Tools/Artifacts/CombatC3Animated/NativeOggContexts473Compared/repeat-0.json').Hash})")
p=r/'Tools/Automation/Test-NativeOggCpu477.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS PE-origin policy0/read-only direct reference audit and observed SSE2 profile source prepared')
