"""Extract only pinned numeric pre-load callbacks;never decode strings."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save742'
path=ROOT/'Tools/Artifacts/Save709/PolicyH/SAVE.BIN.numeric.json'
d=json.loads(path.read_text());source=ROOT/'Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN'
assert d['sha256']==hashlib.sha256(source.read_bytes()).hexdigest()=='95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06'
rows=[x for x in d['instructions'] if 0x8138<=x['at']<=0x8160]
with (OUT/'preload-callbacks-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(sourceSha256=d['sha256'],numericExportSha256=hashlib.sha256(path.read_bytes()).hexdigest(),rows=rows,scope='Only numeric callback neighborhood reached by D4word8259/8262;source identity matches Readable and current effective730/736pins. No full graph or runtime helper effect closure.'),f,indent=2);f.write('\n')
print(json.dumps(rows))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('publication-path','An optional Get-Content of CodexTimedManager553Publication/result.json failed with missing path,suppressed by ErrorActionSilentlyContinue. Test-Path later confirmed false. Corrected research used actual553test source and exact timingRegression result paths. No runtime effect.'),('numeric-output-scope','Get-Content -TotalCount15 was unsuitable for the one-line SAVE numeric JSON and produced excessive truncated output. The file contains numeric/menu metadata only;no protected scene text/CG/voice. Replaced by this bounded key/range extraction;no unchanged read retry.')]
for name,raw in events:
    p=OUT/(name+'-failure.json')
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
    h['record_failure'](ROOT,dict(test='Save742 workflow '+name,build=None,subsystem='workflow',classification='Retained research tool failure',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
