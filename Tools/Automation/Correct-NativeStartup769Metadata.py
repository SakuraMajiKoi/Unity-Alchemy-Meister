"""Retain output-cap refusal; count all raw hits, retain bounded per-field windows in fresh B."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=ROOT/'Tools/Automation/Inspect-NativeStartup769.py'
with (OUT/'failed-runtime-metadata-source-A.py').open('x',encoding='utf-8') as f:f.write(source.read_text())
s=source.read_text().replace('hits=[]','hits=[];counts={};retained={}')
s=s.replace("    needle=struct.pack('<I',target)","    counts[target]=0;retained[target]=0\n    needle=struct.pack('<I',target)")
s=s.replace("            if len(hits)>=128:raise ValueError('Host investigation output bound exceeded')","            counts[target]+=1\n            if retained[target]>=32:continue\n            retained[target]+=1")
s=s.replace("configImageWord=dict(address='005b5d00',value=struct.unpack('<I',pe.va_bytes(0x5b5d00,4))[0]),hits=hits,","configImageWord=dict(address='005b5d00',value=struct.unpack('<I',pe.va_bytes(0x5b5d00,4))[0]),rawHitCounts={f'{k:08x}':v for k,v in counts.items()},retainedWindows={f'{k:08x}':v for k,v in retained.items()},hits=hits,")
s=s.replace('128hit host output cap,not engineconstant.','32windowsperfield/128total host output cap,not engineconstant;all raw occurrences counted,truncated windows remainunassessed.')
s=s.replace('native-runtime-owner-metadata-A.json','native-runtime-owner-metadata-B.json').replace("'hits=hits)))'","'hits=hits)))'")
old="configImageWord=result['configImageWord'],hits=hits)))";assert old in s;s=s.replace(old,"configImageWord=result['configImageWord'],rawHitCounts=result['rawHitCounts'],retainedWindows=result['retainedWindows'])))")
with (ROOT/'Tools/Automation/Inspect-NativeStartup769B.py').open('x',encoding='utf-8') as f:f.write(s)
raw='Traceback (most recent call last):\n  File Tools/Automation/Inspect-NativeStartup769.py, line28, in <module>\n    if len(hits)>=128:raise ValueError(Host investigation output bound exceeded)\nValueError: Host investigation output bound exceeded\nNo result/identifiers/raw windows emitted. FreshB counts every occurrence and retains only32numericwindowsperfield, with explicit truncation;does not widen the128total output cap or claim xref completeness.'
p=OUT/'runtime-metadata-output-bound-failure.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save769 fixed runtime metadata output bound',build=None,subsystem='workflow/native research',classification='Retained fail-closed output-bound refusal',normalized_signature='Raw field-displacement appearances exceeded128window bound',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Output-cap refusal retained;freshB counts all appearances/retainsboundedwindows without native-semantic admission.')
