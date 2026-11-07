"""Account private frame costs inside actual Title-load callback, beyond the outer frame journal."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save828'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'actual-title-first-frame-revalidation-A.json';proof=read(p);assert proof['status']=='PASS_REVALIDATED_ACTUAL_TITLE_TOWN_FIRST_PRIVATE_FRAME'
frames=proof['completeFrames'];slow=[x for x in frames if x['milliseconds']>16.67]
report=dict(run=proof['originalRun'],proof=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)),complete=len(frames),slow=slow,
    above33=sum(x['milliseconds']>=33 for x in slow),maximumMs=max(x['milliseconds'] for x in frames),
    scope='Actual Unity828private canonical Town passes inside the Title1A1diagnostic; complete first native composition/readback/clone/Present included. Distinct from outer FB104and constructor14.1s;no representative-gameplay/native/2s/33ms acceptance.')
q=OUT/'actual-private-frame-budget-A.json'
with q.open('x') as f:json.dump(report,f,indent=2);f.write('\n')
ledger=ROOT/'Doc/FrameBudgetLedger.json';d=read(ledger);ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in d['entries'])+1).zfill(3)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
entry=dict(id=ident,status='open',title='Save828 actual private first Town native framebuffer',match=dict(driver='CodexLoad828PlayerA-private'),where=report['scope'],
    likelyCause='First private device composition/GPU synchronization/readback/frame copy/Present; individual attribution unproved.',
    likelySolution='Reuse safely prepared immutable resources and reduce measured first-use GPU/readback cost while retaining native state/order/complete atomic output;2s/hard33ms remain open.',
    failureIds=[],observations=[dict(run=q.relative_to(ROOT).as_posix(),ms=report['maximumMs'],note=json.dumps(dict(complete=len(frames),slow=len(slow),above33=report['above33'])))])
if report['above33']:
    raw=f"Unity828private:{len(frames)}complete,{len(slow)}slow,{report['above33']}>=33,max{report['maximumMs']}ms"
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test='Unity828 private canonical Town frame budget',build='CodexLoad828A',subsystem='performance',
        classification='Retained actual private first-use diagnostic hard-budget observation;acceptance open',normalized_signature=raw,raw_signature=raw,
        evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg))
d['entries'].append(entry);ledger.write_text(json.dumps(d,indent=2)+'\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
print(json.dumps(dict(ledger=ident,complete=len(frames),slow=len(slow),above33=report['above33'],maximumMs=report['maximumMs'])))
