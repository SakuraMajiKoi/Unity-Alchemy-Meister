"""Retain complete read/preflight diagnostics and observed oracle correction."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
raw="""Get-Content:
Cannot find path 'Ported Game/Assets/Scripts/Sys4Vm.NativeSavedMusic724.cs' because it does not exist.
"""
p=OUT/'failed-music-path-read.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,command="Get-Content 'Ported Game/Assets/Scripts/Sys4Vm.NativeSavedMusic724.cs' -TotalCount 90",correction='rg --files discovered actual Sys4Vm.NativeSaveMusic724.cs,then read exact result. No missing-path retry.'),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save763 music source discovery',build='none',subsystem='workflow',classification='Guessed nonexistent native music partial filename',normalized_signature='763guessed NativeSavedMusic724 missing',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
raw="""630000 mapped byte ranges [{'va': '0x630000', 'bytes': 768}]
Traceback (most recent call last):
  File "<stdin>", line 4, in <module>
  File "Tools/Automation/Inspect-NativeLoad741.py", line 32, in va_bytes
    def va_bytes(self,va,n):return self.bytes(self.offset(va-self.base,n),n)
  File "Tools/Automation/Inspect-NativeLoad741.py", line 30, in offset
    if len(matches)!=1:raise ValueError('Ambiguous/unmapped PE section')
ValueError: Ambiguous/unmapped PE section
"""
with (OUT/'native-fragment-preflight-full-diagnostic.txt').open('x',encoding='utf-8') as f:f.write(raw)
d=json.loads((OUT/'MetadataA/Corpus/result.json').read_text());b=json.loads((OUT/'LoopB/result.json').read_text());assert b['status']=='PASS_SCOPED_NUMERIC_RESOURCE_LOOPS'
negative=[dict(prefix=f['prefix'],index=x['Index'],signedParameter=x['Parameter'],rawParameter=x['Parameter']&0xffffffff) for f in d['facts'] for x in f['secondary'] if x['Parameter']<0]
assert negative[0]['prefix']=='slot-140.prefix' and len(negative)==6
with (OUT/'oracle-failure-triage.json').open('x',encoding='utf-8') as f:json.dump(dict(status='CORRECTED_IN_FRESH_B',cause='A compared unsigned emulated DWORD parameters with signed C# DTO ints. Corpus slot140first negative parameter -16711936 has identical raw0xFF00FF00bits. BnormalizesexpectedDWORDbits,all183distinctcorpusprefixes+30synthetic+2errorcases pass;actualparser/loopsemantics unchanged.',negativeRows=negative,failed='Tools/Artifacts/Save763/LoopA/failure.json',corrected='Tools/Artifacts/Save763/LoopB/result.json',scope='Only bit-comparison fixture issue; parameter meaning still unknown,not inferred as color.'),f,indent=2)
print('Four763workflow failures retained:two guessed paths,LoopA signed-bit oracle,patchedwindow preflight. No native/runtimefailure or acceptance relaxation.')
