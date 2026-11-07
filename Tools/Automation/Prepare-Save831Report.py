"""Reuse admitted ledger contracts for the completed831 cases;never rerun players."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Ledger-Save830.py').read_text().replace('Save830','Save831').replace('CodexLoad830','CodexLoad831')
start=s.index('for milestone in (829,830):');end=s.index("actual=read(RUN/'execution.json')",start)
s=s[:start]+'''root=OUT/'VerifiedA';assert read(root/'execution.json')['status']=='PASS_PARTIAL_CANONICAL_RESTORE'
samples=[];count=0;maximum=0;files=[]
for case in ('townGame831','townAction829'):
    for name in ('restore-frame824.json','restore-action829.json'):
        p=root/case/name;d=read(p);files.append(p);count+=d['CompleteFrameCount'];maximum=max(maximum,d['MaximumFrameMilliseconds'])
        samples.extend(dict(case=case,phase=name,ms=x['Milliseconds'],sample=x) for x in d['completeFrames'])
record('Save831 headless GameSession and default private day action','Save831A',count,samples,maximum,'Complete measured private first-frame and action host passes;syntheticcaller. Forced one-instruction preflight loop was not individually timed;its performance coverage is explicitly unknown,not silently accepted. Not native/Unity/representativegameplay performance acceptance.',files)
'''+s[end:]
s=s.replace('Save830 actual','Save831 actual').replace('Save830 outer','Save831 outer')
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Save831.py').open('x') as f:f.write(s)
print('Prepared831ledgers;untimedforced-budgetpreflight explicitly uncovered.')
