"""Generate one complete retained batch ledger;no inferred failed-case timings."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Ledger-Save836.py').read_text().split("for name,expected in ")[0]
s=s.replace("ROOT/'Tools/Artifacts/Save836'","ROOT/'Tools/Artifacts/Save848/BudgetA';OUT.mkdir(exist_ok=False);milestone='848'")
s=s.replace("build='CodexLoad836A'","build='Save'+milestone")
s+='''
for milestone in ['838','839','840','841','843','844','845','846','847','848']:
    root=ROOT/('Tools/Artifacts/Save'+milestone+'/VerifiedA')
    if not root.exists():continue
    samples=[];count=0;maximum=0;files=[]
    p=root/'map837/restore-map839-first.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(phase='Mapfirst',ms=x['Milliseconds'],sample=x) for x in d['frames'])
    p=root/'map837/restore-map838-action.json'
    if p.exists():
        d=read(p);files.append(p);count+=d['complete'];maximum=max(maximum,d['maximum'])
        samples.extend(dict(phase='Mapaction',ms=x['ms'],sample=x) for x in d['samples'])
    if (root/'townRegression/restore-owned832.json').exists():
        for name in ['restore-frame824.json','restore-action829.json']:
            p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
        samples.extend(dict(phase='Townbudget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
    if files:
        record('Save'+milestone+' retained headless complete passes',count,samples,maximum,'Every exported complete first/action/budget pass from this frozen build. Failed actions remain failed.838Mapfirst/action measurements were lost before exception export and remain explicitly unknown;not reconstructed from other runs. Diagnostic managed selector observation/poll scheduling is not native/Unity/performance acceptance.',files)
milestone='848'
for name in ['CodexLoad848MapPlayerA','CodexLoad848TownPlayerA']:
    run=ROOT/'Tools/Artifacts/Frontend576'/name;e=read(run/'execution.json')
    assert e['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY' and e['ownedProcessRetired'] and not e['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig')
    first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\\d+) milliseconds=([0-9.]+)',log);assert first
    samples=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\\S+) opcode=([0-9A-F]+) byte=(\\d+) complete=True guarded=True',log)]
    assert samples
    record(name+' private precommit probe',int(first[1]),samples,max(x['ms'] for x in samples),'Complete private candidate passes before verified replacement;native readback/Unity upload included. Setup/loading2s acceptance remains open.',[run/'Player.log',run/'execution.json'])
    for relative,phase in [('frame-journal.tsv','oldTitle'),('Reference/restore834-frame-journal.tsv','restoredUpdate')]:
        p=run/relative;count=partial=0;samples=[];maximum=0
        with p.open(encoding='utf-8-sig',newline='') as f:
            for i,row in enumerate(csv.DictReader(f,delimiter='\\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
                except (KeyError,ValueError,TypeError):partial+=1;continue
                count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
                if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
        record(name+' '+phase,count,samples,maximum,'Every complete measured row;oldTitle includes construction/loading. RestoredUpdate includes full native/Unity action publication. Partial rows remain unknown. Not native/whole-game/2s/C3 acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
'''
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Save848.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared848batch ledger;execute only after both final exactUnity results complete.837was alreadyledgeredFB132–135;838gap retained.')
