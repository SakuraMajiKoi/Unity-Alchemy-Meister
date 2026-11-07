"""Pin bounded control/host evidence and preserve the pre-fix reproducer."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
NATIVE=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/7b5d2c964cdd44f1b5f706200395127d'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
assert json.loads((NATIVE/'result.json').read_text())['status']=='PASS'
rows=[]
for fact in json.loads((NATIVE/'exports/save742a.json').read_text())['functions']:
    p=NATIVE/'exports'/('function-'+fact['address']+'.txt');assert sha(p)==fact['disassembly_sha256']
    parsed=[re.fullmatch(r'([0-9a-f]{8})\s+(\S+)\s*(.*)',s).groups() for s in p.read_text().splitlines() if re.match(r'^[0-9a-f]{8}  ',s)]
    assert len(parsed)==fact['instructions'];starts={a for a,_,_ in parsed}
    rows.append(dict(address=fact['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(parsed),calls=[dict(at=a,operand=v) for a,op,v in parsed if op=='CALL'],directBranchesOutsideListing=[dict(at=a,target=v) for a,op,v in parsed if op.startswith('J') and v.startswith('0x') and v[2:].zfill(8) not in starts]))
assert sum(x['instructions'] for x in rows)==1108
host=(NATIVE/'exports/function-00411a40.txt').read_text()
for line in ('00412048  TEST EAX,0x4000','004120b1  TEST dword ptr [ESI + 0xa5198],0x200','00412732  TEST AL,0x40','00412738  CALL 0x004085d0','0041273d  JMP 0x00411ba0'):assert line in host
create(OUT/'native-review-A.json',dict(status='PARTIAL_CONTROL_HOST_EFFECT_REVIEW',functions=rows,
    findings={'411a40':'882instruction export now contains previously truncated host40tail. Voice restoration4000 and periodic fade200 stages precede40timed-manager dispatch412738;return backedge41273D→411BA0 returns to host loop. Other flag branches/virtual callbacks/dependencies remain open.',
    '425450':'94instruction sort driver over16byte row range;calls424C90/423830/423720/425070 and self. Full comparator/tie/alias/error closure remains open;no missing helper silently classified harmless.',
    '425320':'65instruction vector capacity/reserve path;46A340allocation/4251A0relocation/556960free helpers remain transitive dependencies.',
    '418ec0/4236b0':'33/34instruction row copy constructors;copy four words from supplied row into supplied destination under SEH bookkeeping. No direct audio/clock query.',
    '425FC0→44C8F0':'RetainedD5at42606Asamplesrestarttimer63688before425450sortat426085. BGMperiodictimer636DCis a different native receiver;direct separation alone is not full preservation.',
    'managed-origin':'Before742TryWaitTimedBranch used previous TimerState.VirtualTimeMilliseconds. ReproducerA25checks/14failedconditions proves early expiry after workbeforeD5. Fixed B27checks passes with fresh recordedSleepOrigin before sorting;legacy clock path and journal codec remain separate.'},
    unresolved='A18notclosed:transitive input/control/vector/sort helpers,fullhostcallback/flag/clock/audio ordering and otherentryroutes. A16/X10loaderalias/error/CRT/clock transfer gates retained. No B7/AE/fullcallback/adoption/gameplay acceptance.',scope='1108numericinstructions collected;selective critical-path/receiver review,not complete semantics for all5functions.20safetychecks andall4ownednativeprocessesretired;source/input/install/research metadata stable.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'HeadlessA/origin742.stderr.log'
h['record_failure'](ROOT,dict(test='Save742 pre-fix D5origin reproduction',build='742HeadlessA',subsystem='VM/native timed control',classification='Expected pre-fix regression reproducer',normalized_signature='D5uses previous host-pass sample instead of fresh timer restart observation',raw_signature=p.read_text(encoding='utf-8'),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
create(OUT/'risk.json',dict(change='Only recorded-clock D5initialization obtains one fresh SleepOrigin after operand read,before sort. Same wait keeps origin;legacy synthetic-clock behavior unchanged. New per-wait counter/log is diagnostic only. No guessed native epoch,clock rebase or load-knownness grant.',verification='Apre-fix failed14/25conditions;B27originchecks+989timing/preparedSound/boundary/guardchecks. Fresh exact Unity required. Native1108instructions selectively reviewed;host ordering and transitive preservation remain open.',replay='Existing clock purposeSleepOrigin and binary codec reused. Corrected recordings include required origin sample;strict operation matching must not silently consume old D5sequences lacking it. General original-save clocks/replay acceptance remains open.',delegation='Primary owns coupled clock/VM/host integration and acceptance;no delegated session.'))
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Retained1108instruction partialnative review and pre-fix D5failure;B7/native preservation remainblocked.')
