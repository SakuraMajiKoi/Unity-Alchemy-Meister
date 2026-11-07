"""Fixed native numeric review and three import identities; no image execution."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51b79d6c2cad42b3b2368d09e16f7956'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
result=json.loads((NATIVE/'result.json').read_text());assert result['status']=='PASS' and result['process']['active_processes_after']==0
functions=[]
for fact in result['acceptance']['functions']:
    p=NATIVE/'exports'/('function-'+fact['address']+'.txt');assert sha(p)==fact['disassembly_sha256']
    rows=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text().splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
    assert len(rows)==fact['instructions'];starts={a for a,_,_ in rows}
    functions.append(dict(address=fact['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'],outsideBranches=[dict(at=a,target=v) for a,op,v in rows if op.startswith('J') and v.startswith('0x') and v[2:].zfill(8) not in starts]))
assert len(functions)==4 and sum(r['instructions'] for r in functions)==153 and not any(r['outsideBranches'] for r in functions)
m=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))
data=m['IMAGE'].read_bytes();assert hashlib.sha256(data).hexdigest()==m['PIN']
imports={r['iat']:r for r in m['Pe'](data).imports()}
selected=[imports[key] for key in ('0057408c','005740bc','005743f0')]
print(json.dumps(dict(observedImports=selected)))
assert selected[2]['symbol']=='timeGetTime' # Already pinned by742;first two are observations,not guessed API names.
assert sha(m['IMAGE'])==m['PIN']
create(OUT/'native-review-B.json',dict(status='PARTIAL_NATIVE_DEPENDENCY_REVIEW',instructions=153,functions=functions,imports=selected,imageSha256=m['PIN'],ownedProcessesRetired=result['process']['total_owned_processes'],findings={'407AB0':'49instruction bounded formatting wrapper. Rejects zero/oversized capacity,passes destination/capacity-minus-one/format/varargs to5580EE,terminates output at boundary for exact-capacity/error cases;returns fixed HRESULTvalues. No direct engine receiver access;5580EEformatting and exception/global effects remain unreviewed.', '44ED50':'59instruction catalogue stream-handle close. For valid ID/handle,optional44E710release when42Cnonzero,CloseHandle,catalogue slot424=-1and428=0,success1. Invalid ID/handle readsGetCurrentThreadId,formats stack-local opaque error through407AB0,calls4034E0and returns0.44E710alias/release,4034E0→476650error callback/throweffects remain explicit.', '476EF0':'20instruction nested presentation entry. Already-active458 increments45C and returns1;otherwise calls owner410virtual slotA4,sets458according to signed success. No native interface name guessed or external method behavior certified.', '476F30':'25instruction nested presentation exit. Positive45C decrements and returns1;inactive458 returns0;otherwise clears458beforeowner410virtualslotA8,andsets460=1afterreturn. Virtual/reentrant/device lifetime effects remain unknown.'},scope='Numeric control/receiver and fixed import identities only;not complete transitive effect/alias/error proof. No direct branch gaps in these four listings is not a complete whole-load call graph.',remaining={'A16':['5580EECRT formatting','44E710release/alias effects','native error callback and exception edges','previous loader dependencies and indirect calls'], 'A18/X05/X07':['476EF0/A4 and476F30/A8 actual interface identities and virtual semantics','remaining489C40render/tree/queue/error dependency effects','full native input/sort/host callback conditions and clock order'], 'R03':['native clock epoch and raw/normalized provenance still separate from observed managed packet']}))
print(json.dumps(dict(status='PASS_SCOPED',functions=4,instructions=153,ownedProcessesRetired=4,imports=selected)))
