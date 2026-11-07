from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save737'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
def record(path,test,raw):
    relative=path.relative_to(ROOT).as_posix()
    if any(o['evidence']['path']==relative for e in registry['entries'].values() for o in e.get('occurrences',{}).values()):return
    print(h['record_failure'](ROOT,dict(test='Save737 '+test,build=None,subsystem='workflow/load',classification='Retained failure or explicit unresolved native boundary',normalized_signature=raw[:1800],raw_signature=raw,evidence=dict(path=relative,sha256=hashlib.sha256(path.read_bytes()).hexdigest())),registry))
p=OUT/'premature-log-read.json'
if not p.exists():
    with p.open('x',encoding='utf-8') as f:json.dump(dict(raw='Read build.stdout.log before subprocess completed and published it; file not yet present. Read-only error; completed stage log retained later.'),f)
record(p,'premature log read',json.loads(p.read_text())['raw'])
finalizer=OUT/'prepare-finalizer-A-failure.json'
if finalizer.is_file():record(finalizer,'prepare finalizer A',finalizer.read_text())
for stage in sorted(OUT.glob('Headless*')):
    p=stage/'execution.json'
    if not p.is_file():continue
    result=json.loads(p.read_text())
    if result['status']=='FAIL':
        for item in result['stages']:
            if item.get('exit',0)!=0 or item.get('status')=='TIMEOUT':
                log=stage/(item['stage']+('.stdout.log' if item['stage']=='build' else '.stderr.log'))
                record(log,stage.name+' '+item['stage'],log.read_text(encoding='utf-8',errors='replace')[-6000:])
for stage in sorted((ROOT/'Tools/Artifacts/Frontend576').glob('CodexLoad737*')):
    p=stage/'execution.json'
    if not p.is_file():continue
    result=json.loads(p.read_text())
    if result['status'].startswith('FAIL') or result['status']=='PASS_PRIVATE_PREFIX_AND_CALLER_GUARD':
        log=stage/('build.log' if (stage/'build.log').is_file() else 'Player.log')
        lines=log.read_text(encoding='utf-8',errors='replace').splitlines()
        raw='\n'.join(s for s in lines if 'Exception:' in s or 'error CS' in s or 'CANONICAL_TITLE_LOAD737_PRIVATE' in s)
        record(log,stage.name,raw or result['status'])
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
