"""Retain broad indexer's encoding assumption; index only readable pinned results."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758';source=ROOT/'Tools/Automation/Audit-SaveLoadGraph758.py';shutil.copyfile(source,OUT/'Audit-SaveLoadGraph758-before-metadata-fix.py')
raw='Initial graph metadata index failed JSONDecodeError when applying utf-8-sig JSON to a retained older Attempts/result.json. No graph/evidence selection/native process/runtime mutation occurred. Corrected metadata reader to recognize UTF16BOM orUTF8BOM and retain unreadable/malformed/oversized metadata exclusions explicitly;do not repair old results or treat them as accepted evidence. Resume existing exclusive artifactroot once aftercodechange.'
p=OUT/'metadata-reader-failure.json'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save758 graph metadata reader',build='758tooling',subsystem='native-evidence-index',classification='Initial metadata encoding assumption failed',normalized_signature='Attempt result metadata JSONDecodeError',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r);print('Recorded metadata-index failure;prior source retained.')
