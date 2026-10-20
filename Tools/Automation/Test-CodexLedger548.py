"""Focused precise-stop matching and unchanged hard-gate proof, no engine run."""
from pathlib import Path
import importlib.util,json,subprocess,sys,hashlib
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated/CodexLedger548';out.mkdir()
p=r/'Tools/Automation/Frame-Budget-Ledger.py';spec=importlib.util.spec_from_file_location('owned_ledger548',p);module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
def entry(**match):return dict(status='open',match=dict(driver='unity-canonical-session',**match))
f=dict(script=17551,phase=19,stopOffset=0x49e8,loading=False);checks=0
def check(x,name):
    global checks
    checks+=1
    if not x:raise AssertionError(name)
check(module.matches(entry(phase=19),f),'legacy phase fallback')
check(module.matches(entry(phase=19,script=17551),f),'legacy script')
check(module.matches(entry(phase=19,script=17551,stopOffset=0x49e8),f),'exact stop')
check(not module.matches(entry(phase=19,script=17551,stopOffset=0x3f8c),f),'other stop excluded')
check(not module.matches(entry(phase=17),f),'other phase excluded')
check(not module.matches(entry(phase=19,script=1),f),'other owner excluded')
closed=entry(phase=19);closed['status']='closed';check(not module.matches(closed,f),'closed excluded')
foreign=entry(phase=19);foreign['match']['driver']='unity-canonical-session-presentation';check(not module.matches(foreign,f),'presentation scope excluded')
loading=dict(f,loading=True);check(module.matches(entry(loading=True),loading),'legacy generic loading')
check(module.matches(entry(loading=True,script=17551),loading),'legacy owner loading')
check(not module.matches(entry(phase=19,script=17551),loading),'active entry excludes loading')
check(not module.matches(entry(loading=True),f),'loading entry excludes active')
check(not module.matches(entry(loading=True,script=1),loading),'loading owner excluded')
check(not module.matches(entry(loading=True,stopOffset=0x3f8c),loading),'precise loading stop excluded')
q=subprocess.run([sys.executable,str(p),'check',str(r/'Tools/Artifacts/CombatC3Animated/CodexBattle548C')],capture_output=True,text=True)
(out/'hard-gate-check.txt').write_text(q.stdout+q.stderr,encoding='utf-8');check(q.returncode==1 and 'FAIL hard gate' in q.stdout and '86.547' in q.stdout,'actual failed hard gate unchanged')
with (out/'result.json').open('x',encoding='utf-8') as stream:json.dump(dict(status='PASS',checks=checks,ledgerSourceSha256=hashlib.sha256(p.read_bytes()).hexdigest(),scope='Precise optional stop matching plus old phase/script/loading/status/driver controls. Existing548hardgate still FAIL; no game/run acceptance.'),stream,indent=2)
print(f'PASS {checks} ledger matcher checks; actual548 hardgate remains FAIL')
