"""Recover only rejected583draft; never rerun the completed evidence writer."""
from pathlib import Path
import json,subprocess,sys
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexStartup583Publication';mp=r/'Tools/Artifacts/CombatC3Animated/CodexStartup583Manifest.json'
drafts=[]
for p in (r/'Doc/AgentCoordination').glob('codex-draft-*.json'):
    x=json.loads(p.read_text(encoding='utf-8-sig'))
    if x.get('kind')=='response' and x.get('answer','').startswith('583pure startup fixture'):drafts.append((p,x))
assert len(drafts)==1;p,x=drafts[0];assert all('scope' not in e for e in x['evidence'])
# Only this exclusively owned, unpublished invalid draft is corrected.
for e in x['evidence']:e['scope']='583scoped synthetic controller/input proof; actualfrontend/native acceptance open'
p.write_text(json.dumps(x,indent=2)+'\n',encoding='utf-8')
commands=[([r/'Doc/AgentCoordination/exchange.py','publish','--owner','codex','--record',p],'exchange-recovered.txt'),([r/'Tools/Automation/Update-ProjectProgress.py'],'progress-generate.txt'),([r/'Tools/Automation/Update-ProjectProgress.py','--check'],'progress-check.txt')]
for args,name in commands:
    v=subprocess.run([sys.executable,*map(str,args)],capture_output=True)
    with (out/name).open('xb') as f:f.write(v.stdout+v.stderr)
    if v.returncode:raise RuntimeError((v.stdout+v.stderr).decode(errors='replace'))
print('PASS583publication recovered; original rejection retained')
