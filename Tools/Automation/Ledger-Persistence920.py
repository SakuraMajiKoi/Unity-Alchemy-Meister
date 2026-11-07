"""Retain every exported918-920 complete private persistent-state frame cost."""
from pathlib import Path
import hashlib,json,math,runpy,sys,traceback
ROOT=Path(__file__).resolve().parents[2]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()

def main():
    stage=sys.argv[1] if len(sys.argv)==2 else 'BudgetA'
    if not stage.isalnum():raise ValueError('Simple fresh stage name required')
    out=ROOT/'Tools/Artifacts/Save920'/stage;out.mkdir(exist_ok=False)
    ledger=read(ROOT/'Doc/FrameBudgetLedger.json');h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');records=[]
    files=[]
    for n in (918,919,920,921):
        for path in (ROOT/f'Tools/Artifacts/Save{n}').rglob('*.json'):
            if path.name in ('first-costs918.json','first-costs919.json','action-costs919.json'):files.append(path)
    for path in sorted(files):
        rel=path.relative_to(ROOT).as_posix();title='Persistent restore complete passes '+rel
        if any(e.get('title')==title for e in ledger['entries']):continue
        d=read(path);first=path.name.startswith('first-')
        frames=d['frames' if first else 'samples'];total=d['CompleteFrameCount' if first else 'complete'];maximum=d['MaximumFrameMilliseconds' if first else 'maximum'];field='Milliseconds' if first else 'ms'
        assert total>=len(frames) and len(frames)>=min(64,total)
        assert all(math.isfinite(x[field]) and x[field]>=0 for x in frames)
        observed=max((x[field] for x in frames),default=0);assert observed<=maximum
        if maximum>16.67:assert observed==maximum
        slow=[x for x in frames if x[field]>16.67];above=sum(x[field]>=33 for x in frames)
        sample=out/('sample'+str(len(records))+'.json')
        data=dict(source=rel,sha256=sha(path),completeCount=total,exportedCount=len(frames),maximumMs=maximum,slow=slow,above33=above,scope='Private candidate construction or private GameSession input/effect diagnostics,including failedcases. First64plusallslow;omitted fastpassesnotfabricated. Not normalUnity/native/2s/C3acceptance.')
        with sample.open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
        ident='FB-'+str(max(int(e['id'].split('-')[1]) for e in ledger['entries'])+1).zfill(3)
        entry=dict(id=ident,status='open',title=title,match=dict(driver=title),where=data['scope'],likelyCause='Observed private coldfirstpublication or input/effect owner cost,not independently attributed. Failedsourcepreparation and fixture stops retained separately. No common cause or normalperformance inference.',likelySolution='Keep complete original-value/input/effect proofs;measure normalUnity separately,attribute real slowowner before optimization,retain loading2s/active33ms/native/C3 gates.',failureIds=[],observations=[dict(run=sample.relative_to(ROOT).as_posix(),ms=maximum,note=json.dumps(dict(total=total,slow=len(slow),above33=above)))])
        if above:
            occurrence=out/('occurrence'+str(len(records))+'.json');raw=f'{title}:privatecompletepasses>=33ms={above};maximum={maximum}'
            with occurrence.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,source=rel,scope='Private/setup only,not normalactive acceptance.'),f,indent=2);f.write('\n')
            entry['failureIds'].append(h['record_failure'](ROOT,dict(test=title,build=rel.split('/')[2],subsystem='performance',classification='Retained private/setup complete frame observation',normalized_signature=raw,raw_signature=raw,evidence=dict(path=occurrence.relative_to(ROOT).as_posix(),sha256=sha(occurrence))),reg))
        ledger['entries'].append(entry);records.append(dict(id=ident,source=rel,complete=total,slow=len(slow),above33=above,maximumMs=maximum))
    (ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8');h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
    with (out/'execution.json').open('x',encoding='utf-8') as f:json.dump(dict(status='RETAINED_ALL_AVAILABLE_EXPORTED_PERSISTENCE_COMPLETE_PASS_COSTS',records=records,scope='Private diagnostics only;not normalactive/native/2s/C3 acceptance.'),f,indent=2);f.write('\n')
    print(json.dumps(records))
if __name__=='__main__':main()
