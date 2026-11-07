"""Retain every complete private composition above16.67ms; no representative-gameplay acceptance."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(OUT/'VerifiedA/execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
rows=[];count=0;maximum=0
for name in ('frame824','townFrame824'):
    p=OUT/'VerifiedA'/name/'restore-frame824.json';d=read(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    for f in d['completeFrames']:
        if f['Milliseconds']>16.67:rows.append(dict(case=name,source=d['source'],sample=f,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))))
report=dict(status='RECORDED_COMPLETE_PRIVATE_FRAMES',count=count,slow=rows,above33=sum(x['sample']['Milliseconds']>=33 for x in rows),maximumMs=maximum,
    scope='Headless native-owned selectedMap/Town complete private passes including first capture/readback/copy/Present; synthetic caller, no Unity/native visual/ordinary interaction or representative gameplay performance acceptance.')
p=OUT/'headless-frame-budget-A.json'
with p.open('x') as f:json.dump(report,f,indent=2);f.write('\n')
ledger=ROOT/'Doc/FrameBudgetLedger.json';d=read(ledger);ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in d['entries'])+1).zfill(3)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
entry=dict(id=ident,status='open',title='Save828 first private native framebuffer Map/Town',match=dict(driver='Save828Headless'),where=report['scope'],
    likelyCause='First-use private composition/readback/CPU frame copy and native Present; phase attribution remains incomplete.',
    likelySolution='Reuse safely prepared immutable data and remove measured loading/readback/compose stalls while preserving complete native state and presentation ordering;2s/33ms gates remain.',failureIds=[],
    observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(rows),above33=report['above33'])))])
if report['above33']:
    raw=f"Save828Headless:{count}complete,{len(rows)}slow,{report['above33']}>=33,max{maximum}ms"
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test='Save828 private first-frame budget',build=read(OUT/'VerifiedA/execution.json')['assemblySha256'],subsystem='performance',
        classification='Retained first-use private diagnostic hard-budget observation;acceptance open',normalized_signature=raw,raw_signature=raw,
        evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg))
d['entries'].append(entry);ledger.write_text(json.dumps(d,indent=2)+'\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
print(json.dumps(dict(ledger=ident,complete=count,slow=len(rows),above33=report['above33'],maximumMs=maximum)))
