"""Retain actual controller counterexample and all scoped frame observations."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';run=a/'CodexBootstrap570UnityB';out=a/'CodexBootstrap570BFailure';out.mkdir()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rep=read(run/'canonical-session533.json');assert rep['status']=='FAIL' and rep['releaseStop']=='Waiting:native-short-sleep-pending' and rep['releaseExecuted']==14 and rep['hoverOk'] and rep['pressOk']
raw=(r/'Tools/Artifacts/Workflow/CodexBootstrap570UnityStageB/unity-shared-first-battle.log').read_bytes()+b'\nFULL DRIVER FAILURE:\n'+rep['failure'].encode()
(out/'full-diagnostics.bin').write_bytes(raw)
event=dict(test='570B shared GameSession route release callback controller',build=read(run/'identity.json')['assemblies'],subsystem='C020 Editor route controller asynchronous callback gate',classification='actual integration controller assertion failure',normalized_signature='phase10 callback0 Waiting C8@1052 14instructions falls through StepLimit-only callback wait',raw_signature=raw.decode('utf-8',errors='replace'),evidence=dict(path=(out/'full-diagnostics.bin').relative_to(r).as_posix(),sha256=sha(out/'full-diagnostics.bin')),measurements=dict(passes=rep['passes'],buildMilliseconds=rep['buildMs'],gameSessionSameVm=rep['gameSessionSameVm'],hoverOk=rep['hoverOk'],pressOk=rep['pressOk'],releaseExecuted=14,retired=read(run/'shared-bootstrap-retirement570.json')['status']=='PASS'),manifests=[])
save(out/'failure-event.json',event)
def command(args,name):
    p=subprocess.run([sys.executable,*map(str,args)],stdout=subprocess.PIPE,stderr=subprocess.PIPE);(out/name).write_bytes(p.stdout+p.stderr)
    if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
    return p.stdout.decode('utf-8')
registration=json.loads(command([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'failure-event.json'],'registration.txt'))
for name in ['FrameBudgetLedger.json','FrameBudgetLedger.md']:(out/(name+'.before')).write_bytes((r/'Doc'/name).read_bytes())
command([r/'Tools/Automation/Frame-Budget-Ledger.py','record',run],'ledger-record.txt')
command([r/'Tools/Automation/Frame-Budget-Ledger.py','check',run],'ledger-check.txt')
save(out/'analysis.json',dict(status='FAIL_CONTROLLER_NOT_GAMEPLAY_COMPLETION',failureId=registration['failure_id'],verified=['Same guarded shared canonical VM through actual GameSession ticks','Actual live clock/native constructor/catalog and deployed helpers; startup119377.4613ms','TITLE fade/24idle passes/hover/press; postwait35instructions and expected14/55/62idle bodies','Actual journal35904bytes exported with real input ordinal; graph/Sound/timing retirementPASS'],cause='Phase10 waits for absent callback only on StepLimit. Shared worker yields Waiting/native-short-sleep-pending with14instructions before next50ms callback; controller falsely demands GAMESTART transition. Primary verified source and trace; follow-up independent reviewer confirms missed assumption. Initial no-defect review remains retained as limited.',unknowns=['Actual input count/ordinal fields in B report remain default0 because only Finish populated them; serialized journal has real observations. Do not treat defaults as observed counts. Next version populates failure report too.','GAMESTART/SC/FIELD/battle/default Update/OnGUI/native/audio/persistence/full quarantine/acceptance not reached or proved','Initial first immediate startup prefix is excluded by historical driver metric; existing564/565 FB018first active failures remain open, no implication of performance closure'],next='Correct callback0wait for shared mode and run one meaningful continued functional integration. No retiming optimization or unchanged failed retry.'))
print(registration['failure_id'])
