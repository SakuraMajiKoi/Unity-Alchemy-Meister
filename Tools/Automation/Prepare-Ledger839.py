"""Keep838failed-case limits distinct from839corrected measurements."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
base=(ROOT/'Tools/Automation/Ledger-Save838.py').read_text()
prefix=base.split("root=ROOT/('Tools/Artifacts/Save'")[0]
s=prefix.replace("'Tools/Artifacts/Save838'","'Tools/Artifacts/Save839'").replace("milestone='837' if sys.argv[1]=='retained837' else '838'","milestone='838'")
s+='''
root=ROOT/'Tools/Artifacts/Save838/VerifiedA';assert (root/'failure.json').exists()
samples=[];count=0;maximum=0;files=[]
for name in ('restore-frame824.json','restore-action829.json'):
    p=root/'townRegression'/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
    samples.extend(dict(phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
p=root/'townRegression/restore-game831.json';d=read(p);files.append(p);count+=d['budgetFrames832'];maximum=max(maximum,d['maxBudgetMs832'])
samples.extend(dict(phase='budget',ms=x['ms'],sample=x) for x in d['budgetSamples832'])
record('Save838 retained Town component passes',count,samples,maximum,'Measured838Town regression passes.838Map failed later and its local samples were not exported;that gap is retained separately,never inferred from another run.',files)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\\n')
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
'''
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Retained838.py').open('x',encoding='utf-8') as f:f.write(s)
s=base.replace("'Tools/Artifacts/Save838'","'Tools/Artifacts/Save839'").replace("milestone='837' if sys.argv[1]=='retained837' else '838'","milestone='839'")
s=s.replace("if milestone=='838':","if milestone=='839':").replace('CodexLoad838MapPlayerA','CodexLoad839MapPlayerA').replace('CodexLoad838TownPlayerA','CodexLoad839TownPlayerA')
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Save839.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared retained838Town-only and corrected839ledger scopes;failedMap measurements remain explicitly unknown.')
