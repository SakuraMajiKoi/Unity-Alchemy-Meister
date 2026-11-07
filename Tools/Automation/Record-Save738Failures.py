from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save738'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
def record(path,test,raw):
    relative=path.relative_to(ROOT).as_posix()
    if any(o['evidence']['path']==relative for e in registry['entries'].values() for o in e.get('occurrences',{}).values()):return
    print(h['record_failure'](ROOT,dict(test='Save738 '+test,build=None,subsystem='workflow/load',classification='Retained failure or expected unresolved native boundary',normalized_signature=raw[:1800],raw_signature=raw,evidence=dict(path=relative,sha256=hashlib.sha256(path.read_bytes()).hexdigest())),registry))
p=OUT/'native-review-parser-A-failure.json';record(p,'native review parser',p.read_text())
for stage in sorted(OUT.glob('Headless*')):
    p=stage/'execution.json'
    if not p.is_file():continue
    result=json.loads(p.read_text())
    if result['status']=='FAIL':
        for item in result['stages']:
            if item.get('exit',0)!=0 or item.get('status')=='TIMEOUT':
                log=stage/(item['stage']+('.stdout.log' if item['stage']=='build' else '.stderr.log'));record(log,stage.name+' '+item['stage'],log.read_text(encoding='utf-8',errors='replace')[-6000:])
for stage in sorted((ROOT/'Tools/Artifacts/Frontend576').glob('CodexLoad738*')):
    p=stage/'execution.json'
    if not p.is_file():continue
    result=json.loads(p.read_text())
    if result['status'].startswith('FAIL') or result['status']=='PASS_STORED_GAINS_PRIVATE_PREFIX':
        log=stage/('build.log' if (stage/'build.log').is_file() else 'Player.log');lines=log.read_text(encoding='utf-8',errors='replace').splitlines()
        raw='\n'.join(s for s in lines if 'Exception:' in s or 'error CS' in s or 'CANONICAL_TITLE_LOAD738_SOUND' in s);record(log,stage.name,raw or result['status'])
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
