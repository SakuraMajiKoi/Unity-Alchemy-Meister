"""Pin complete numeric collection and receiver scopes without granting transfer."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save747';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
NATIVE=ATT/'b76e75dc1e584854ac30ff86c4b22173';SAFETY=ATT/'a8a1cd79fd484f75975896c0d8bc29f0'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parser=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
result=read(NATIVE/'result.json');assert result['status']=='PASS' and result['process']['active_processes_after']==0
assert read(SAFETY/'result.json')['status']=='PASS' and read(SAFETY/'result.json')['tests']==20
facts=[]
for row in result['acceptance']['functions']:
    p=NATIVE/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256']
    rows=parser(p.read_text(encoding='utf-8'));assert len(rows)==row['instructions'];starts={a for a,_,_ in rows}
    facts.append(dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],outsideBranches=[dict(at=a,operand=v) for a,op,v in rows if op.startswith('J') and re.fullmatch('0x[0-9a-f]+',v) and v[2:].zfill(8) not in starts]))
assert sum(r['instructions'] for r in facts)==652 and all(not r['outsideBranches'] for r in facts)
mod=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=(ROOT/'Original Translated Game/age.exe').read_bytes();assert hashlib.sha256(raw).hexdigest()==mod['PIN']
imports={r['iat']:r for r in mod['Pe'](raw).imports()};requested=('00574210','00574228','0057407c','005740bc','00574094','00574320')
create(OUT/'fixed-imports-A.json',dict(status='PASS_FIXED_PE_METADATA',imageSha256=mod['PIN'],imports=[imports[k] for k in requested],parserSha256=sha(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'),scope='Bounded import names only;no code execution/game strings/assets. Import identity alone is not effects/native preservation proof.'))
create(OUT/'native-review-A.json',dict(status='SCOPED_RECEIVER_REVIEW_NOT_PRESERVATION',functions=facts,instructions=652,ownedProcessesRetired=4,nativeSafetyChecks=20,
    findings={
      '403EA0':'Ten instructions/no calls:clear receiver408/F00/74A8/74A0;setEFC/74AC/74B0to-1.40FAA0passes VM+C720andVM+5238,not musicVM+A4C2C. These direct writes are disjoint from music40C..424and timer636DC;no transitivecallee claim is required for this leaf.',
      '44E1D0':'Thirtyfive instructions:walk resource-catalog entries atreceiver414,stride50,bounded byreceiver40C,compare via55BA8B;return found index or-1. No nonstackstores in listing;55BA8B remains a transitive dependency. Receiver at loader isVM+A0700,not music.',
      '44E710':'Stream slotstride28withhandle+424;SetFilePointer to currentposition,storeposition+428,clear+42C,then LeaveCriticalSection(+434). Badslot/handle error branch callsGetCurrentThreadId/formatter/5581E4. This is stream release/unlock,not a memoryfree or musicfade reset. Wholeerror/CRT/alias behavior remainsunverified.',
      '478590':'Fortysix instructions modular exponent loop;32bit exponentmask loop32iterations,calls559E00unsignedremainder and557CE0wide multiply,already collected738. It has stack stores only;native arithmetic dependencies retain their738scope.',
      '4309C0':'507instructions:read124header+14framingbytes,validateidentity/versions,allocate private transformed buffers/checksums/decode,copyto explicit output. Direct receiverstores4B4/4B8and410 refer to loaderreceiverVM+4D7C,so410isVM+518C;it is not musicControl410atVM+A503C. Globalengine+A506C identityread doesnot prove absence of global effects in callees. Constructors42FE00/42FC20/42F540,checksums42FDB0/42FD60,transform42FEF0/42FAE0,CRT/allocation/virtualdestructors/errors remain namedtransitive dependencies.'},
    scope='All five bounded numeric listings reviewed for direct control/receiver effects,not full helper semantics or pointer/exception/allocation closure.20safetychecks/652instructions do not grant A16native preservation,B7,callerbinding,load/adoption/gameplay/writes or performance acceptance.'))
create(OUT/'risk.json',dict(change='New strict bounded numeric direct-CFG inventory and fixed native dependency evidence only. No runtime/C#source/player/fixture changes;reuse746freshUnity proof within its originalguardedscope instead of repeatingexpensive route.',checks='36synthetic/pinnedinventorychecks and20nativeoperation safetychecks;freshfixedGhidra652instructions/all4ownedprocessesretired.',delegation='Primary retained coupledreceiver/nativeacceptance;no subagent spawned. Explicitmodelselection exists in tool schema,but no freshresolvedchildidentity verification was made;no unknown model claimed Luna.',uncovered='Normal/error/alias/CRT/virtual/callerclock and retained buffers;full dependency graph incomplete;actualsavegameplay remainsunaccepted.'))
print(json.dumps(dict(status='SCOPED_REVIEW',instructions=652,imports=[imports[k] for k in requested])))
