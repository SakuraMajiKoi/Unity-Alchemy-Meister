"""Check the four actual CMD wrappers without launching their user-only players."""
from pathlib import Path
import hashlib,json,runpy,subprocess,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
checks=[]
try:
    for profile,name in [('workshop','Play Original Saves Workshop Mode Development.cmd'),('field','Play Original Saves Field Mode Development.cmd'),('map','Play Original Saves Map Mode Development.cmd'),('town','Play Original Saves Development.cmd')]:
        cmd=['C:/Program Files/PowerShell/7/pwsh.exe','-NoProfile','-NonInteractive','-Command',"& '.\\"+name+"' --check-only"]
        p=subprocess.run(cmd,cwd=ROOT,capture_output=True,timeout=30,creationflags=subprocess.CREATE_NO_WINDOW)
        (OUT/('launcher-'+profile+'-B.stdout.log')).write_bytes(p.stdout);(OUT/('launcher-'+profile+'-B.stderr.log')).write_bytes(p.stderr)
        raw=p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
        assert p.returncode==0 and 'PASS original '+profile+' ' in raw and 'no player launched' in raw,raw
        checks.append(dict(profile=profile,path=name,sha256=sha(ROOT/name),exit=p.returncode,command=cmd))
    with (OUT/'user-launcher-check-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_FOUR_PERSISTENT_COMMANDS_CHECK_ONLY',checks=checks,scope='Real rootCMDwrappers/exact875binary/proof/fixture/persistentargument checks only. No user player started or protected output read;no physical input acceptance.'),f,indent=2)
    print('Four875persistent command checks pass;no user-only player launched.')
except BaseException:
    raw=traceback.format_exc();p=OUT/'user-launcher-check-failure-B.json'
    with p.open('x',encoding='utf-8') as f:json.dump(dict(status='FAIL',raw=raw,completed=checks),f,indent=2)
    h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
    h['record_failure'](ROOT,dict(test='875actual persistent CMD checks',build='CodexLoad875A',subsystem='workflow',classification='Retained launcher check failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
    print(raw);raise SystemExit(1)
