"""Verify settled Town after the authored day transition, never accept its intermediate white Present."""
from pathlib import Path
import json,runpy,hashlib,ast
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save830';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save829.py').read_text().replace('Save829','Save830').replace('BUILT829','BUILT830').replace('frozen829','frozen830')
    with (ROOT/f'Tools/Automation/{name}-Save830.py').open('x',encoding='utf-8') as f:f.write(s)
failure=OUT/'premature-outcome829-A.json'
with failure.open('x') as f:json.dump(dict(status='INVALIDATED_SETTLED_OUTCOME_ACCEPTANCE',build='CodexLoad829A',run='Tools/Artifacts/Frontend576/CodexLoad829PlayerA',
    actual={'day':'0→1','click':True,'source':'TOWN.BIN','stop':'21C@8152','frame':'Authored intermediate white graphics transition'},
    retained='Original player PASS input/state/nativePresent remains scoped evidence. Settled/rendered/controllableTown/L2 acceptance is withheld; do not edit original artifacts.',
    correctedGate='Require the existing authoredTownC8@0xBACinput boundary before arming the outcome witness and again after a fresh nativePresent;no wait suppression/force-enable/state injection',
    revealedBy=['R04','E01','X06','I01'],newDependency='R21:post-load/post-action candidate acceptance must reach its authored settled interactive boundary beyond transient Present/graphics waits.'),f,indent=2);f.write('\n')
lookup=OUT/'source-lookup-failure-A.json'
with lookup.open('x') as f:json.dump(dict(status='FAIL_READ_ONLY_LOOKUP',command='rg guessed Scripts/CanonicalRoutePass570.cs',raw='file not found',
    correction='Searched class/method inScripts*.cs;actualfilediscovered without retry;no runtime mutation'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for test,p,signature in [('Save829settledoutcomeoracle',failure,'PrematureTown21CwhiteframeacceptedbeforeC8settledinput'),('Save830read-onlysourcequery',lookup,'GuessedCanonicalRoutePass570.csabsent')]:
    h['record_failure'](ROOT,dict(test=test,build='Save829retained/830correction',subsystem='native-save-load' if p==failure else 'workflow',classification='Retained acceptance-oracle failure' if p==failure else 'Read-only lookup failure',
        normalized_signature=signature,raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
s=(ROOT/'Tools/Automation/Test-TitleRestore829Action.py').read_text()
s=s.replace('click=(True|False) presents=', 'click=(True|False) settled=(True|False) presents=')
# Replace the complete action validation block so capture-group identities stay explicit.
start=s.index('                    action=re.search(');end=s.index("                    if 'callerUnchanged=True",start)
s=s[:start]+r'''                    action=re.search(r'CANONICAL_RESTORE829_ACTION before=(-?\d+) after=(-?\d+) click=(True|False) settled=(True|False) presents=(\d+) hit=(-?\d+) x=(-?\d+) y=(-?\d+) sha256=([0-9a-f]{64}) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) milliseconds=([0-9.]+) completePasses=(\d+) callerUnchanged=True guarded=True adoption=False shippingLoad=False',log)
                    if action is None or int(action[2])!=int(action[1])+1 or action[3]!='True' or action[4]!='True' or int(action[5])<1 or action[10]!='TOWN.BIN' or action[11]!='C8' or int(action[12])!=2988:
                        status='FAIL_SETTLED_RESTORED_ACTION';break
                    boundary['action829']=dict(zip(('before','after','click','settled','presents','hit','x','y','sha256','source','opcode','byte','milliseconds','completePasses'),action.groups()))
                    changed=OUT/'Reference/restore829.rgba'
                    if not changed.is_file() or changed.stat().st_size!=raw.stat().st_size or sha(changed)!=action[9] or action[9]==first[7]:
                        status='FAIL_ACTION_FRAMEBUFFER_WITNESS';break
'''+s[end:]
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore830Action.py').open('x') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changes='Probe-onlysettledacceptanceafterone-dayaction;TownC8boundary+freshcommittedframe,reusingnormalnativewaits/input/state;totalcompletepassmetricemitted',
    discovery='R21concreteacceptance/readinessdependencyrevealedbyR04/E01/X06/I01;829input/state/Presentpassedbutfirstpostactionframewaswhite21Ctransition;L2settledacceptancewithheld',
    tests='Exactfrozen830Townaction+noactionprofilethenactualUnitysettledstate/frame/callerretirement;829firstnativeframe/sourceproofscopeunchanged',
    limits='No Titleadoption/writers/native/performance/wholecorpus acceptance. Retain829originalrecords and all failure evidence.'),indent=2)+'\n')
print('Prepared830settledTownC8outcome gate;829intermediateframe acceptance invalidated,original evidence retained.')
