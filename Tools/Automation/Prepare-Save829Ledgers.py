"""Retain distinct outer and private native frame timing scopes for the completed829 run."""
from pathlib import Path
import json,re,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save829';RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad829PlayerA'
s=(ROOT/'Tools/Automation/Ledger-Save828.py').read_text().replace('Save828','Save829').replace('CodexLoad828','CodexLoad829').replace('828UnityA','829UnityA')
with (ROOT/'Tools/Automation/Ledger-Save829.py').open('x') as f:f.write(s)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(RUN/'execution.json')['status']=='PASS_ACTUAL_RESTORED_TOWN_INPUT_AND_FRAME'
log=(RUN/'Player.log').read_text(encoding='utf-8-sig');groups=[]
for milestone in ('828','829'):
    rows=[]
    for m in re.finditer(r'CANONICAL_RESTORE'+milestone+r'_COST poll=(\d+) milliseconds=([0-9.]+) presents=(\d+) autoDraw=(True|False) source=(\S+) opcode=([0-9A-F]+) byte=(\d+) complete=True guarded=True adoption=False',log):
        rows.append(dict(poll=int(m[1]),ms=float(m[2]),presents=int(m[3]),auto=m[4]=='True',source=m[5],opcode=m[6],offset=int(m[7])))
    assert rows
    groups.append(dict(scope='Firstprivateframe' if milestone=='828' else 'Ordinaryone-dayaction',logged=len(rows),totalComplete=None if milestone=='829' else int(read(RUN/'execution.json')['boundary']['frame828']['complete']),
        totalUnknownReason='Action log emits first64/every>16.67ms/finalpublication samples but not full fast-pass count' if milestone=='829' else None,
        slow=[r for r in rows if r['ms']>16.67],maximumLoggedMs=max(r['ms'] for r in rows)))
report=dict(run=RUN.relative_to(ROOT).as_posix(),groups=groups,playerLogSha256=sha(RUN/'Player.log'),scope='All emitted private complete samples;every>16.67msretained by source. Firstreadback+ordinaryaction include nativecapture/copy/Present. Denominator unknown where not emitted;not gameplay/native/2s/33msacceptance.')
p=OUT/'actual-private-frame-budget-A.json'
with p.open('x') as f:json.dump(report,f,indent=2);f.write('\n')
ledger=ROOT/'Doc/FrameBudgetLedger.json';d=read(ledger);ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in d['entries'])+1).zfill(3)
slow=[r for g in groups for r in g['slow']];above33=sum(r['ms']>=33 for r in slow);maximum=max(g['maximumLoggedMs'] for g in groups)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
entry=dict(id=ident,status='open',title='Save829 actual private first-frame and ordinary day action',match=dict(driver='CodexLoad829PlayerA-private'),where=report['scope'],
    likelyCause='Private first-use GPU/readback/copy and publication;action and first-frame phases remain separate.',likelySolution='Reduce measured construction/first-use/readback stalls while preserving native input/state/timing/completepublication;2s/hard33msopen.',
    failureIds=[],observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(groups=[dict(scope=g['scope'],logged=g['logged'],total=g['totalComplete'],slow=len(g['slow'])) for g in groups],above33=above33)))])
if above33:
    raw=f"Unity829private:{len(slow)}slow,{above33}>=33,max{maximum}ms"
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test='Unity829 private framebuffer/action budget',build='CodexLoad829A',subsystem='performance',classification='Retained private diagnostic hard-budget observation;acceptanceopen',
        normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
d['entries'].append(entry);ledger.write_text(json.dumps(d,indent=2)+'\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
print(json.dumps(dict(ledger=ident,groups=[dict(scope=g['scope'],logged=g['logged'],total=g['totalComplete'],slow=len(g['slow'])) for g in groups],above33=above33,maximumMs=maximum)))
