"""Retain failed synthetic cookie adapter; make its return contract explicit."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save761'
source=ROOT/'Tools/Automation/Test-NativeDefaults761.py';raw=source.read_text();shutil.copyfile(source,OUT/'DefaultsA/source-before.py')
old='0x556eae:lambda mm:(0,0)';assert old in raw
corrected=raw.replace(old,"0x556eae:lambda mm:(0,mm.r['EAX'])").replace("Save761/DefaultsA","Save761/DefaultsB")
corrected=corrected.replace('No native heap/OS/CRT/default-map implementation,','Cookie hook explicitly preserves EAX as a synthetic callee contract,not newly executed native cookie proof. No native heap/OS/CRT/default-map implementation,')
with (ROOT/'Tools/Automation/Test-NativeDefaults761B.py').open('x',encoding='utf-8') as f:f.write(corrected)
error='Traceback (most recent call last):\n  File "'+str(source)+'", line 64, in <module>\n    check(result==owner and m.r[\'ESP\']==sp+4 and m.fs==fs,\'constructor result/stack/temporaryFS\')\n    ~~~~~^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^\n  File "'+str(source)+'", line 24, in check\n    if not ok:raise AssertionError(why)\n              ^^^^^^^^^^^^^^^^^^^^^^^^^\nAssertionError: constructor result/stack/temporaryFS\n'
p=OUT/'DefaultsA/failure.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL_RETAINED',raw=error,sourceSha256=hashlib.sha256(source.read_bytes()).hexdigest(),correction='Initial synthetic cookie hook returned0 after constructor had placed its pointer in EAX. B explicitly preserves that EAX as a callee contract;does not claim newly proved native cookie behavior. Same model otherwise. No unchanged retry;A retained.'),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
print(h['record_failure'](ROOT,dict(test='Save761 constructor fixture',build='761tooling',subsystem='native-numeric-verification',classification='Synthetic cookie adapter clobbered expected return',normalized_signature='constructor synthetic cookie EAX zero',raw_signature=error,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r));h['save'](ROOT,'Doc/WorkflowFailures.json',r)
