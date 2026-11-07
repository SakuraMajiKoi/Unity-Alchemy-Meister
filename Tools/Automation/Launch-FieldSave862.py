"""Persistent verified original Field save; agents may use --check-only only."""
from pathlib import Path
import argparse,hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2]
parser=argparse.ArgumentParser();parser.add_argument('--check-only',action='store_true');args=parser.parse_args()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(ROOT/'Tools/Artifacts/Save862/adopted-field-profile-A.json')
assert adopt['status']=='VERIFIED_SELECTED_FIELD_PROFILE'
build=ROOT/adopt['build'];identity=read(build/'execution.json')
assert identity['status']=='PASS' and not identity['violations']
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
for pin in adopt['pins']:assert sha(ROOT/pin['path'])==pin['sha256'],pin['path']
for path in adopt['verificationRuns']:
    run=ROOT/path;result=read(run/'execution.json');intent=read(run/'intent.json')
    assert result['status']=='PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY'
    assert result['ownedProcessRetired'] and not result['changedPins']
    assert all(intent['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
cmd=list(adopt['command'])
assert Path(cmd[0])==build/'Build/KamidoriPort.exe'
assert all(x in cmd for x in ('--canonical-title-development','--canonical-title-restore835-manual','--canonical-original-field855'))
assert '--canonical-original-map837' not in cmd
assert not any(x.endswith('-test') or x.endswith('-repro') or x in ('-batchmode','-nographics','--canonical-field-report','--canonical-diagnostic-quiet') for x in cmd)
fixture=ROOT/'Ported Game/Saves/NativeImport710/InputsA'
assert sha(fixture/'SAVE/SAVE01.DAT')=='a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf'
if args.check_only:
    print('PASS862 Field persistent command/exact verified binary/guarded startup and Field action proofs/immutable fixture; no player launched')
    raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
    p=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    assert p.returncode==0 and name.lower().encode() not in p.stdout.lower(),'Close the existing Unity/player first.'
out=ROOT/'Tools/Artifacts/Frontend576'/('CodexLoad862User-field-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd[cmd.index('-logFile')+1]=str(out/'Quarantined-User-Player.log')
with (out/'launch.json').open('x',encoding='utf-8') as f:
    json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Persistent development-only Title/original Field01 (second row). Shipping saving/other slots refused; loading2s unaccepted.',agentMustNotInspect=['Quarantined-User-Player.log','user gameplay/protected output']),f,indent=2)
p=subprocess.Popen(cmd,cwd=ROOT,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
print('Opening verified original Field save development profile. At Title choose Load Data, first page SAVE01 (second row), then toggle the minimap off and on. Day should remain1. Startup/loading still exceed the2-second target. Close the window when finished; shipping saving remains disabled.')
