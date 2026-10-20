"""Retain the schema rejection during583publication, independently of runtime result."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexStartup583PublicationFailure';out.mkdir();raw=r/'Tools/Artifacts/CombatC3Animated/CodexStartup583Publication/exchange.txt'
e=dict(test='583 exchange publication schema',build=None,subsystem='Coordination publication tool',classification='Rejected exclusively owned draft before publication; missing evidence scope corrected in same unpublished draft, recovery separately logged',normalized_signature='exchange evidence requires path/sha256/scope',raw_signature=raw.read_text(encoding='utf-8'),evidence=dict(path=raw.relative_to(r).as_posix(),sha256=hashlib.sha256(raw.read_bytes()).hexdigest(),scope='Complete original schema rejection, no runtime effect'),measurements=dict(runtimeFailure=False),manifests=[])
with (out/'failure-event.json').open('x',encoding='utf-8') as f:json.dump(e,f,indent=2)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],capture_output=True)
with (out/'registration.txt').open('xb') as f:f.write(p.stdout+p.stderr)
assert p.returncode==0,p.stderr.decode(errors='replace');print(p.stdout.decode())
