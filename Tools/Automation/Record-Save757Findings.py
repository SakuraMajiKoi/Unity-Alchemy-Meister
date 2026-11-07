"""Retain the observation gap and failed first test adapter before correction."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save757';h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('observation-gap','Boundary737original constructor captures RNG/flags/input/frame after Prepare,whileaudio is capturedbefore. An intervening nonaudio mutation can become baseline. CorrectedtofreezeallscopedfieldsbeforeVFSandcheckbeforepublication. Scopeisobservedmanagedfields,notfullcallerhash/nativepreservation.',OUT/'Before/Ported Game/Assets/Scripts/Sys4NativeLoadBoundary737.cs','Code-inspected caller observation ordering gap'),('adapter-failure','HeadlessA built successfully but boundary737 regression failed before intended comparison: new InterveningVfs omitted IReadOnlyVfsAppendMounts, so registered-source admission correctly rejected active append layers without the mount table. Forward the existing mounted namespaces;do not weaken admission or accept unrelated NotSupportedException as mutation proof.',OUT/'HeadlessA/boundary737.stderr.log','Test VFS adapter omitted required append mount capability')]
for key,raw,evidence,norm in events:
    p=OUT/(key+'.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save757 '+key,build='757HeadlessA',subsystem='load-boundary',classification='Retained finding/test failure',normalized_signature=norm,raw_signature=raw,evidence=dict(path=evidence.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(evidence.read_bytes()).hexdigest())),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry);print('Recorded observation gap and failed adapter;no unchanged retry.')
