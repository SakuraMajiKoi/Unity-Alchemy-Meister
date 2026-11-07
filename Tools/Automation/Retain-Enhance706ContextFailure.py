from pathlib import Path
import json,subprocess,hashlib,runpy,time
r=Path.cwd();a=r/'Tools/Artifacts/Frontend576/CodexEnhance706PlayerB';d=json.loads((a/'owned-process.json').read_text());pid=d['pid'];exe=d['command'][0]
query=subprocess.run(['pwsh','-NoProfile','-NonInteractive','-Command',f"$p=Get-CimInstance Win32_Process -Filter 'ProcessId={pid}'; if($p){{$p.ExecutablePath}}"],capture_output=True,timeout=20)
assert query.returncode==0
observed=query.stdout.decode().strip()
assert not observed or Path(observed)==Path(exe),(observed,exe)
if observed:
 x=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(pid),'/T','/F'],capture_output=True,timeout=20);(a/'owned-context-cleanup.log').write_bytes(x.stdout+x.stderr);assert x.returncode==0
for attempt in range(40):
 check=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','PID eq '+str(pid),'/FO','CSV','/NH'],capture_output=True,timeout=20)
 if b'KamidoriPort.exe' not in check.stdout:break
 time.sleep(.25)
else:raise RuntimeError('Owned player did not retire after bounded termination polling')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
i=json.loads((a/'intent.json').read_text());changed=[p for p,h in i['pins'].items() if sha(Path(p))!=h]
(a/'execution.json').write_text(json.dumps(dict(status='FAIL_CONTEXT_DEVICE_AND_CLEANUP',ownedProcessRetired=True,seconds=None,changedPins=changed,frames=[],scope='Restricted D3D initialization HRESULT8876086A; denied taskkill followed by approved exact-PID normal-user retirement. No gameplay reached.'),indent=2))
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](r,'Doc/WorkflowFailures.json')
for filename,sig in [('Player.log','Restricted player context: prepared target stage3 HRESULT8876086A'),('owned-cleanup.log','Restricted exact-owned taskkill denied and Python cleanup timeout')]:
 p=a/filename;h['record_failure'](r,dict(test='Enhance706-context',subsystem='Enhance706',build='CodexEnhance706B',classification='observed-failure',normalized_signature=sig,raw_signature=sig,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),reg)
h['save'](r,'Doc/WorkflowFailures.json',reg);print('Owned failed player retired, full diagnostic/context failures retained')
