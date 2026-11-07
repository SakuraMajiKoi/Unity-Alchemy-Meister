"""Record supported measured scopes from failed832 and corrected833;missing costs remain missing."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Ledger-Save830.py').read_text().replace('Save830','Save833').replace('CodexLoad830','CodexLoad833')
start=s.index('for milestone in (829,830):');end=s.index("actual=read(RUN/'execution.json')",start)
s=s[:start]+'''for milestone,cases in ((832,('townGame831',)),(833,('owned832','townGame831'))):
    root=ROOT/f'Tools/Artifacts/Save{milestone}/VerifiedA'
    if milestone==833:assert read(root/'execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
    else:assert (root/'failure.json').is_file() #aggregate failed;only completed default scope below
    samples=[];count=0;maximum=0;files=[]
    for case in cases:
        game=read(root/case/'restore-game831.json');assert game['status']=='PASS_PRIVATE_RESTORED_GAMESESSION_CONTINUATION'
        for name in ('restore-frame824.json','restore-action829.json'):
            p=root/case/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
            samples.extend(dict(case=case,phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
        p=root/case/'restore-game831.json';files.append(p);count+=game['budgetFrames832'];maximum=max(maximum,game['maxBudgetMs832'])
        samples.extend(dict(case=case,phase='forced-budget-preflight',ms=x['ms'],sample=x) for x in game['budgetSamples832'])
    record(f'Save{milestone} measured headless graph and budget passes',f'Save{milestone}A',count,samples,maximum,'Complete measured first-frame/action/forced-budget passes;synthetic caller. Failed832owned probe costs not exported and remain explicit unknown;never inferred from passed833 or default case. No native/Unity/representativegameplay performance acceptance.',files)
'''+s[end:]
s=s.replace('Save830 actual','Save833 actual').replace('Save830 outer','Save833 outer')
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Save833.py').open('x') as f:f.write(s)
print('Prepared832/833ledger of every retained measured slow scope;failed832owned costs explicitly unrecovered.')
