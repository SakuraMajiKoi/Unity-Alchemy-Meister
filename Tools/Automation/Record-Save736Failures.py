from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save736'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));d=h['load'](ROOT,'Doc/WorkflowFailures.json')
def create(name,value):
    p=OUT/name
    if not p.exists():
        with p.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
    return p
p=create('lookup-failure-3.json',dict(raw='rg: Ported Game/Assets/Scripts/Sys4Script.cs: file does not exist. Correct class located by symbol in Sys4ScriptParser.cs before compilation.',scope='Read-only failed guessed source path.'))
events=[(p,'discovery','Undiscovered optional script type filename',json.loads(p.read_text())['raw'])]
p=create('baseline-metric-finding.json',dict(observed='First736checklist publication includes newly discoveredI05, so old counting method reported start79instead of78inherited outstanding.',cause='Counts used first session snapshot without excluding requirements introduced during that session.',correction='Exclude rows introduced in current session from baseline;3synthetic arrival/completion casesPASS. Never rewrite prior history. RequirementI05retained;current and subsequent reports use78start+1new.',evidence='Tools/Artifacts/Save736/ChecklistMetricsA/result.json'))
events.append((p,'checklist metric','Current-session discovery incorrectly counted in inherited baseline','Start79observed;expected78inherited plus1new. Corrected generator;prior history retained.'))
for stage in OUT.glob('Headless*'):
    result=stage/'execution.json'
    if not result.is_file():continue
    r=json.loads(result.read_text())
    if r['status']=='FAIL':
        for s in r['stages']:
            if s.get('exit',0)!=0 or s.get('status')=='TIMEOUT':
                p=stage/(s['stage']+('.stdout.log' if s['stage']=='build' else '.stderr.log'));text=p.read_text(encoding='utf-8',errors='replace')
                signature=';'.join(line for line in text.splitlines() if 'error ' in line)[:1800] or text[-2000:]
                events.append((p,stage.name+' '+s['stage'],signature,signature))
for stage in (ROOT/'Tools/Artifacts/Frontend576').glob('CodexLoad736*'):
    result=stage/'execution.json'
    if not result.is_file():continue
    r=json.loads(result.read_text())
    if r['status'].startswith('FAIL') or r['status']=='PASS_EXPECTED_LOAD_CALLER_GUARD':
        p=stage/('build.log' if (stage/'build.log').exists() else 'Player.log');text=p.read_text(encoding='utf-8',errors='replace')
        signature=';'.join(line for line in text.splitlines() if 'error CS' in line or 'Exception:' in line)[:2000] or r['status']
        events.append((p,stage.name,signature,signature))
for p,test,sig,raw in events:
    relative=p.relative_to(ROOT).as_posix()
    if any(o['evidence']['path']==relative for e in d['entries'].values() for o in e.get('occurrences',{}).values()):continue
    print(h['record_failure'](ROOT,dict(test='Save736 '+test,build=None,subsystem='workflow/caller',classification='Retained failure or expected unresolved caller gate;no gameplay acceptance',normalized_signature=sig,raw_signature=raw,evidence=dict(path=relative,sha256=hashlib.sha256(p.read_bytes()).hexdigest())),d))
h['save'](ROOT,'Doc/WorkflowFailures.json',d)
