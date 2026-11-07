"""Opt-in named Workshop development state; reconstructed and verified before local input."""
from pathlib import Path
import json,hashlib,subprocess,sys,time
r=Path(__file__).resolve().parents[2]
assert sys.argv[1:] in ([],['--check-only'])
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
pins=json.loads((r/'Tools/Artifacts/VisualNovel680/state-launch-pins.json').read_text())
for item in pins:assert sha(r/item['path'])==item['sha256'],item['path']
b=r/'Tools/Artifacts/Frontend576/CodexVisualNovel680B';d=r/'Tools/Artifacts/Frontend576/CodexVisualNovel680StateReadB'
build=json.loads((b/'execution.json').read_text());run=json.loads((d/'execution.json').read_text());intent=json.loads((d/'intent.json').read_text())
assert build['status']=='PASS' and run['status']=='PASS' and not run['changedPins']
assert 'CANONICAL_WORKSHOP675_READY' in (d/'Player.log').read_text(errors='replace')
exe=b/'Build/KamidoriPort.exe';dll=b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
assert sha(exe)==build['executableSha256'] and sha(dll)==build['assemblySha256']
if '--check-only' in sys.argv:print('PASS verified named Workshop development recipe; no player launched.');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 x=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert x.returncode==0 and name.lower().encode() not in x.stdout.lower(),'Close the current Unity/player before starting a separate development state.'
a=r/'Tools/Artifacts/Frontend576'/('CodexVisualNovel680User-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
cmd=list(intent['command']);cmd.remove('--canonical-diagnostic-quiet')
for switch,value in [('-logFile',a/'Player.log'),('--canonical-field-report',a/'Reference'),('--canonical-frame-journal',a/'frame-journal.tsv')]:cmd[cmd.index(switch)+1]=str(value)
(a/'launch.json').write_text(json.dumps(dict(command=cmd,build=build,diagnostic=str(d.relative_to(r)),userOwnsLifetime=True,scope='Base-game named first Workshop boundary; authored reconstruction and complete recorded-outcome equality before local input. Generated debug append only; fixed day30/Home/final-choice recipe. Arbitrary user progress and active-session replacement unsupported. Shipping save/load disabled.'),indent=2))
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)))
print('Reconstructing the verified Workshop development state (~110 seconds). Local control begins in Workshop Mode after verification. Close its window when finished. Shipping Save/Load disabled.')
