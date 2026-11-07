"""Retain all926 costs and the explicitly overlapping settled-menu subset."""
from pathlib import Path
import csv,hashlib,json,math,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save928/BudgetA';OUT.mkdir(exist_ok=False)
RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad928SharedOptionsPlayerA'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert read(RUN/'execution.json')['status']in ('PASS_ACTUAL_ORIGINAL_SHARED_NEWGAME_MENU_OPTIONS','FAIL_EXCEPTION')
samples=[];partial=0
with (RUN/'frame-journal.tsv').open(encoding='utf-8-sig',newline='') as f:
    for ordinal,r in enumerate(csv.DictReader(f,delimiter='\t'),1):
        try:
            values=[float(r[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
            assert all(math.isfinite(v) for v in values) and r['frameGate']
        except (KeyError,ValueError,TypeError,AssertionError):partial+=1;continue
        samples.append(dict(frame=ordinal,ms=max(values[:2]),values=values,source=r['name'],offset=r['offset'],label=r['stopLabel'],frameGate=r['frameGate'],presented=r['presented']))
menu=[s for s in samples if s['source']=='GAMESTART.BIN' and s['offset']=='C34' and 'A5198=0;' in s['frameGate']]
assert menu
ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
for name,rows,scope,active,missing in [('all',samples,'All Title/bootstrap/NewGame preparation,transition and menu journal rows;setup includes initial construction. Do not sum with overlapping menu subset.',False,partial),('settled-menu',menu,'Explicitly overlapping subset: GAMESTART C34 with host flags0;normal settled menu Update/interval rows, including idle polling. Not entire first-publication/load performance.',True,0)]:
    slow=[s for s in rows if s['ms']>16.67];above=sum(s['ms']>=33 for s in rows);maximum=max(s['ms'] for s in rows)
    p=OUT/(name+'.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(count=len(rows),maximumMs=maximum,above33=above,partial=missing,slow=slow,scope=scope,journal=dict(path=(RUN/'frame-journal.tsv').relative_to(ROOT).as_posix(),sha256=sha(RUN/'frame-journal.tsv'))),f,indent=2)
    ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3)
    title='Shared928 '+name;entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=scope,likelyCause='Observed construction/transition/settled-menu cost;owner attribution not established. Setup and overlapping menu subset remain separate.',likelySolution='Retain all slow frames and attribute before optimizing;no native/wholecorpus/2s/C3 or earlier-failure resolution.',failureIds=[],observations=[dict(run=p.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(count=len(rows),slow=len(slow),above33=above,partial=missing)))])
    if above or missing:
        q=OUT/(name+'-failure.json');raw=f'{title}:above33={above},max={maximum},partial={missing},active={active}'
        with q.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,scope=scope),f)
        entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build='CodexLoad926A',subsystem='performance',classification='Retained active hardinterval failure' if active else 'Retained setup/transition cost',normalized_signature=raw,raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg))
    ledger['entries'].append(entry);records.append(dict(id=ident,name=name,count=len(rows),slow=len(slow),above33=above,partial=missing,maximumMs=maximum,active=active))
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
with (OUT/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_ALL_926_COSTS_AND_OVERLAPPING_MENU_SUBSET',records=records,scope='No summing overlapping sample totals. Settled menu is not whole-load/native performance.'),f,indent=2)
print(json.dumps(records))
