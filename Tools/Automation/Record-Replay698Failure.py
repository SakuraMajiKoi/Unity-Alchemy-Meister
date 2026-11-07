from pathlib import Path
import json,hashlib,runpy,sys
r=Path.cwd();name,why=sys.argv[1:];a=r/'Tools/Artifacts/Room698';p=r/'Tools/Artifacts/Frontend576'/name/'Player.log'
s=p.read_text(encoding='utf-8');start=s.index('InvalidOperationException:') if 'InvalidOperationException:' in s else s.index('Exception:')
block=s[start:];out=a/(name+'-failure.txt');assert not out.exists();out.write_text(block,encoding='utf-8')
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](r,'Doc/WorkflowFailures.json')
event=dict(test=name,subsystem='Room698',build=None,classification='observed-failure',normalized_signature=block.splitlines()[0],raw_signature=block,evidence=dict(path=out.relative_to(r).as_posix(),sha256=hashlib.sha256(out.read_bytes()).hexdigest()))
ident=h['record_failure'](r,event,d);h['save'](r,'Doc/WorkflowFailures.json',d)
(a/(name+'-triage.json')).write_text(json.dumps(dict(failureId=ident,analysis=why,scope='Failure/triage only; preserve unchanged originals and prior attempt, no native acceptance or scene export.'),indent=2),encoding='utf-8');print(ident)
