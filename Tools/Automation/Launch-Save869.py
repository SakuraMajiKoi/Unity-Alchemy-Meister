"""Verified persistent original-save profiles. Agents may use --check-only only."""
from pathlib import Path
import argparse,hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2]
parser=argparse.ArgumentParser()
parser.add_argument('--profile',choices=('field','map','town'),default='town')
parser.add_argument('--check-only',action='store_true');args=parser.parse_args()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(ROOT/'Tools/Artifacts/Save869/adopted-user-profiles-A.json')
assert adopt['status']=='VERIFIED_SELECTED_PROFILES'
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
cmd=list(adopt['commands'][args.profile])
assert Path(cmd[0])==build/'Build/KamidoriPort.exe'
assert all(x in cmd for x in ('--canonical-title-development','--canonical-title-restore835-manual'))
assert ('--canonical-original-field855' in cmd)==(args.profile=='field')
assert ('--canonical-original-map837' in cmd)==(args.profile=='map')
assert not any(x.endswith('-test') or x.endswith('-repro') or x in ('-batchmode','-nographics','--canonical-field-report','--canonical-diagnostic-quiet') for x in cmd)
fixture=ROOT/'Ported Game/Saves/NativeImport710/InputsA'
slots=dict(field=('01','a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf'),
    map=('02','e2b3e9074cf0b984938e5470cb0a1d3965248de524ebfb763dc5ddc68f4b7edb'),
    town=('05','55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e'))
slot,expected=slots[args.profile];assert sha(fixture/'SAVE'/('SAVE'+slot+'.DAT'))==expected
assert all((fixture/p).is_file() for p in ('SYS4REG.INI','SAVE/SAVE.DAT','SAVE/SAVE.BAK'))
if args.check_only:
    print('PASS869 '+args.profile+' exact verified persistent command/guarded proofs/fixtures;no player launched')
    raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
    p=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    assert p.returncode==0 and name.lower().encode() not in p.stdout.lower(),'Close the existing Unity/player first.'
out=ROOT/'Tools/Artifacts/Frontend576'/('CodexLoad869User-'+args.profile+'-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd[cmd.index('-logFile')+1]=str(out/'Quarantined-User-Player.log')
with (out/'launch.json').open('x',encoding='utf-8') as f:
    json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,
        scope='Persistent development-only selected original save;Field01/Map02/Town05 only. Shipping writers/unsupported actions refused;2s loading unaccepted.',
        agentMustNotInspect=['Quarantined-User-Player.log','user gameplay/protected output']),f,indent=2)
p=subprocess.Popen(cmd,cwd=ROOT,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
selection=dict(field='SAVE01 (second row), then hide and restore the minimap using the small minus next to None',
    map='SAVE02 (third row), then enter Town',town='SAVE05 (sixth row), then try 1Day in Town')[args.profile]
print('Opening verified original-save development profile. At Title choose Load Data, first page, '+selection+'. Startup/loading still exceed2seconds. Close the window when finished;shipping saving remains disabled.')
