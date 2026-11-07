"""Reuse accepted numeric windows before collecting startup/retirement helpers."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769'
targets=['0055c1fe','00557dca','00557ee7','0041a0b0','0041efd1','00424673','00412d91']
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets,OUT/'restoration-graph-R.json')
windows=json.loads((ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json').read_text())
matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in json.loads(p.read_text())['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:
                matches[a].append(dict(path=job['export']['path'],sha256=sha(p),start=w['start'],instructions=w['instructions']))
result=dict(full=d,numericWindowJobs=len(windows['jobs']),numericWindows=count,matches=matches,
            scope='Instruction-address reuse only; interior hits are not function entries or full semantic closure. No original execution.')
with (OUT/'remaining-export-admission-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps(dict(full=d,windows=count,matches={a:[dict(path=x['path'],start=x['start'],instructions=len(x['instructions'])) for x in xs] for a,xs in matches.items()})))
