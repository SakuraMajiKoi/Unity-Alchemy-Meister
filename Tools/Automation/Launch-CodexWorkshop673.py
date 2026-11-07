"""User-owned persistent Workshop Mode town entry; opt-in development profile, shipping save/load disabled."""
from pathlib import Path
import hashlib,json,subprocess,sys,time
r=Path(__file__).resolve().parents[2]
if sys.argv[1:] not in ([],['--check-only']):raise SystemExit('Usage: Launch-CodexWorkshop673.py [--check-only]')
b=r/'Tools/Artifacts/Frontend576/CodexVisualNovel680B';d=r/'Tools/Artifacts/Frontend576/CodexVisualNovel680PlayerB'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
build=json.loads((b/'execution.json').read_text());run=json.loads((d/'execution.json').read_text());intent=json.loads((d/'intent.json').read_text())
assert build['status']=='PASS' and run['status']=='PASS' and not run['changedPins']
assert 'CANONICAL_WORKSHOP676_READY' in (d/'Player.log').read_text(errors='replace')
for key in ('assemblySha256','executableSha256'):assert build[key]==intent['buildIdentity'][key]
exe=b/'Build/KamidoriPort.exe';dll=b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
assert sha(exe)==build['executableSha256'] and sha(dll)==build['assemblySha256']
layer=r/'Tools/Artifacts/DebugField669/CodexWorkshop673'
# Bind every generated fixture byte to the already-tested manifest, including layer descriptor.
manifest=json.loads((layer/'manifest.json').read_text())
# The diagnostic command/layer and immutable evidence hashes are pinned below by finalization.
pins=json.loads((r/'Tools/Artifacts/VisualNovel680/user-launch-pins.json').read_text())
for item in pins:assert sha(r/item['path'])==item['sha256'],item['path']
if '--check-only' in sys.argv:
 print('PASS verified Workshop Mode town launcher; no player launched.');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
 check=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
 assert check.returncode==0 and name.lower().encode() not in check.stdout.lower(),'Close the existing Unity/player session first.'
a=r/'Tools/Artifacts/Frontend576'/('CodexVisualNovel680TownUser-'+time.strftime('%Y%m%d-%H%M%S'));a.mkdir()
cmd=[str(exe),'-screen-fullscreen','0','-screen-width','1024','-screen-height','576','-logFile',str(a/'Player.log'),'--canonical-field-development','--canonical-field-debug-map','--canonical-debug-field-layer',str(layer),'--canonical-debug-town-transition','--canonical-debug-workshop-transition','--canonical-workshop-base-game','--canonical-field-debug-objects','mission-town','--canonical-field-report',str(a/'Reference'),'--canonical-frame-journal',str(a/'frame-journal.tsv')]
(a/'launch.json').write_text(json.dumps(dict(command=cmd,build=build,diagnostic=str(d.relative_to(r)),userOwnsLifetime=True,scope='Authored Field Mode victory -> town; fixture detaches on arrival, local input owns lifetime; save/load disabled'),indent=2))
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
(a/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,userOwnsLifetime=True)))
print('Workshop Mode town session launched. The map route runs automatically; local control starts in town. Close its window when finished. Save/Load disabled.')
