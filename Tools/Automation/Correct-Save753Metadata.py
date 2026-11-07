"""Preserve failedUnitymetadata and diagnostics before a corrected freshbuild."""
from pathlib import Path
import hashlib,json,re,runpy,shutil,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save753';meta=ROOT/'Ported Game/Assets/Scripts/Sys4NativeLoadBufferPlan753.cs.meta'
shutil.copyfile(meta,OUT/'Sys4NativeLoadBufferPlan753-before-guid-fix.cs.meta')
before=meta.read_text(encoding='utf-8');match=re.search(r'guid: (\S+)',before);assert match and len(match[1])!=32
ident=uuid.uuid4().hex;assert re.fullmatch('[0-9a-f]{32}',ident)
meta.write_text('fileFormatVersion: 2\nguid: '+ident+'\n',encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('unity-meta','Unity753Aignored newsource because its .meta GUID had33characters;CS0246inpreparation. Beforemetadata/build.log retained;corrected to validateduuid4hex32characters. No native/runtime test usedfailedoutput.', 'Malformed new Unity script metadata GUID','Tools/Artifacts/Frontend576/CodexLoad753A/build.log'),('generated-csproj','rg on unverified Ported Game/Assembly-CSharp.csproj failed OSerror2; Unity-generated project was absent. Build.log had already identified invalidmetadata;no further projectlookup required.','Unverified generated Unity project path',None)]
for key,raw,norm,evidence in events:
    p=OUT/(key+'-failure.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw,originalEvidence=evidence),f,indent=2);f.write('\n')
    ep=ROOT/evidence if evidence else p
    h['record_failure'](ROOT,dict(test='Save753 '+key,build='753UnityA' if key=='unity-meta' else '753tooling',subsystem='Unity/build' if key=='unity-meta' else 'workflow',classification='Retained failure corrected before fresh build' if key=='unity-meta' else 'Retained avoidable lookup failure',normalized_signature=norm,raw_signature=raw,evidence=dict(path=ep.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(ep.read_bytes()).hexdigest())),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Recorded753Ametadatafailure andprojectlookup;validated32hexGUID;noC#change/no unchangedretry.')
