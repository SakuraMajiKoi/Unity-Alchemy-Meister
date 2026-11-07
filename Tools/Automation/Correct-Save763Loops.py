"""Retain failed signed-versus-DWORD oracle expectation; compare receiver bits."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763/LoopA';p=ROOT/'Tools/Automation/Test-Save763ResourceLoops.py'
shutil.copyfile(p,OUT/p.name)
raw='''Traceback (most recent call last):
  File "Tools/Automation/Test-Save763ResourceLoops.py", line 71, in <module>
    evaluate(raw,[(x['Index'],x['Id']) for x in f['primary']],[(x['Index'],x['Id'],x['Parameter']) for x in f['secondary']],f['prefix'])
  File "Tools/Automation/Test-Save763ResourceLoops.py", line 59, in evaluate
    check(loaded==[('A',tuple(x)) for x in expectedA]+[('B',tuple(x)) for x in expectedB],'full ordered selected receiver arguments')
  File "Tools/Automation/Test-Save763ResourceLoops.py", line 22, in check
    if not ok:raise AssertionError(why)
AssertionError: full ordered selected receiver arguments
'''
q=OUT/'failure.json'
with q.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,scope='All emitted frames retained with workspace prefix elided;no protected content. Trace shows failure in actual corpus loop,not synthetic loop. Root cause remains to be diagnosed;bit normalization correction and richer diagnostic in freshB.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save763 resource-loop oracleA',build='MetadataA',subsystem='native-save-load',classification='Ordered receiver argument mismatch;needs diagnostic',normalized_signature='763LoopA ordered selected receiver arguments',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(q.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
s=p.read_text().replace("Save763/LoopA","Save763/LoopB")
old="check(loaded==[('A',tuple(x)) for x in expectedA]+[('B',tuple(x)) for x in expectedB],'full ordered selected receiver arguments')"
new="""expected=[('A',tuple(v&0xffffffff for v in x)) for x in expectedA]+[('B',tuple(v&0xffffffff for v in x)) for x in expectedB]
        if loaded!=expected:
            create('mismatch.json',dict(name=name,actual=loaded,expected=expected,events=events))
        check(loaded==expected,'full ordered selected receiver arguments:'+name)"""
assert old in s;s=s.replace(old,new)
with (ROOT/'Tools/Automation/Test-Save763ResourceLoopsB.py').open('x',encoding='utf-8') as f:f.write(s)
print('FailedA retained/registered;freshB compares DWORD argument bits and retains full mismatch if any.')
