from pathlib import Path
import json,hashlib,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Enhance706'
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
failures=['Guessed RouteTableClick.cs path absent; definition found via rg in CanonicalRouteDrivers.cs','Guessed CanonicalWorkshop676.cs absent; rg files resolves CanonicalWorkshopCraft676.cs','Failure registration rejected combined evidence path with two distinct occurrence identities; use separate retained evidence files.']
for n,s in enumerate(failures,1):
 p=a/f'discovery-failure-{n}.json'
 assert not p.exists();p.write_text(json.dumps(dict(failure=s,scope='Read-only tooling/path discovery; no reference or runtime mutation.'),indent=2))
 h['record_failure'](r,dict(test='Enhance706-discovery',subsystem='Enhance706',build=None,classification='observed-failure',normalized_signature=s,raw_signature=s,evidence=dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg)
for path in ['Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalEnhance705.cs']:
 p=r/path;(a/(p.name+'.before')).write_bytes(p.read_bytes())
print('Prepared immutable failure records and source backups')
