"""Retain every complete measured Title891 row; no restored story frame exists."""
from pathlib import Path
import csv,hashlib,json,math,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save891/BudgetA'
run=ROOT/'Tools/Artifacts/Frontend576/CodexLoad891StoryConstructionA';read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(run/'execution.json')['status']=='PASS_ACTUAL_TITLE_STORY_CONSTRUCTION_ONLY'
OUT.mkdir(exist_ok=False);p=run/'frame-journal.tsv';count=partial=0;slow=[];maximum=0
with p.open(encoding='utf-8-sig',newline='') as f:
    for i,row in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            if not row.get('frameGate') or not all(math.isfinite(x) for x in values):raise ValueError('partial')
        except (KeyError,TypeError,ValueError):partial+=1;continue
        count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
        if ms>16.67:slow.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
above=sum(x['ms']>=33 for x in slow);proof=OUT/'complete-journal-A.json'
scope='All complete measured old Title/native listing journal rows. Private construction is synchronous and ends at the deliberate pre1A1guard;no ordinary restored story frame or normal story performance acceptance. Unemitted final failing observer pass has no per-frame measurement;total run67.73s includes launch/setup/UI/construction/retirement,not a load-readiness timer. Partial rows remain unknown.'
with proof.open('x',encoding='utf-8') as f:json.dump(dict(count=count,slow=slow,above33=above,maximumMs=maximum,partial=partial,scope=scope,evidence=[dict(path=x.relative_to(ROOT).as_posix(),sha256=sha(x)) for x in [p,run/'execution.json']]),f,indent=2)
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');name='Unity891 Title construction journal';assert not any(x['title']==name for x in ledger['entries'])
ident='FB-'+str(max(int(x['id'].split('-')[1]) for x in ledger['entries'])+1).zfill(3)
entry=dict(id=ident,status='open',title=name,match=dict(driver=name),where=scope,likelyCause='Title/cold diagnostic readbacks and managed/GPU scheduling;individual attribution incomplete.',likelySolution='Reduce attributable complete-frame/preparation costs without altering state/order/presentation. 2s/native/wholegame/C3 acceptance remains open.',failureIds=[],observations=[dict(run=proof.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(complete=count,slow=len(slow),above33=above,partial=partial)))])
if above:
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');raw=f'{name}:{count}complete,{len(slow)}slow,{above}>=33,max{maximum}ms;{scope}'
    entry['failureIds'].append(h['record_failure'](ROOT,dict(test=name,build='Unity891',subsystem='performance',classification='Retained Title diagnostic budget observation',normalized_signature=raw,raw_signature=raw,evidence=dict(path=proof.relative_to(ROOT).as_posix(),sha256=sha(proof))),reg));h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
ledger['entries'].append(entry);(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
result=dict(status='PASS_RETAINED_MEASURED_TITLE_SCOPE',ledger=ident,count=count,slow=len(slow),above33=above,maximumMs=maximum,partial=partial,scope=scope)
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps(result))
