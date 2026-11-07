"""Persistent verified profile manifest. Agents may use --check-only only."""
from pathlib import Path
import argparse,hashlib,json,re,subprocess,time
ROOT=Path(__file__).resolve().parents[2]
parser=argparse.ArgumentParser();parser.add_argument('--manifest',required=True)
parser.add_argument('--profile',choices=('field','map','town','workshop','story'),required=True)
parser.add_argument('--check-only',action='store_true');args=parser.parse_args()
assert re.fullmatch(r'Tools/Artifacts/Save[0-9]+/adopted-user-profiles-A.json',args.manifest)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(ROOT/args.manifest);assert adopt['status']=='VERIFIED_SELECTED_PROFILES'
build=ROOT/adopt['build'];identity=read(build/'execution.json')
assert identity['status']=='PASS' and not identity['violations']
assert sha(build/'Build/KamidoriPort.exe')==identity['executableSha256']
assert sha(build/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256']
for pin in adopt['pins']:assert sha(ROOT/pin['path'])==pin['sha256'],pin['path']
for path in adopt['verificationRuns']:
    run=ROOT/path;e=read(run/'execution.json');i=read(run/'intent.json')
    assert e['status'] in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY') and e['ownedProcessRetired'] and not e['changedPins']
    assert all(i['buildIdentity'][k]==identity[k] for k in ('assemblySha256','executableSha256'))
cmd=list(adopt['commands'][args.profile])
assert Path(cmd[0])==build/'Build/KamidoriPort.exe'
assert all(x in cmd for x in ('--canonical-title-development','--canonical-title-restore835-manual'))
for profile,flag in [('field','--canonical-original-field855'),('map','--canonical-original-map837'),('workshop','--canonical-original-workshop873'),('story','--canonical-original-story897')]:assert (flag in cmd)==(args.profile==profile)
assert ('--user-original-story-presentation899' in cmd)==(args.profile=='story')
assert not any(x.endswith('-test') or x.endswith('-repro') or x in ('-batchmode','-nographics','--canonical-field-report','--canonical-diagnostic-quiet') for x in cmd)
selection={'field':('01','a4796b5146c1fa2357e969efeb403f183a4c96696620ca5855e41b7ec5fa6fdf'),
    'map':('02','e2b3e9074cf0b984938e5470cb0a1d3965248de524ebfb763dc5ddc68f4b7edb'),
    'town':('05','55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e'),
    'workshop':('32','4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b'),
    'story':('66','81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f')}
slot,digest=selection[args.profile];fixture=ROOT/'Ported Game/Saves/NativeImport710/InputsA'
assert sha(fixture/'SAVE'/('SAVE'+slot+'.DAT'))==digest
if args.check_only:
    print('PASS original '+args.profile+' profile/exact verified binary/persistent args/fixtures;no player launched');raise SystemExit(0)
for name in ('Unity.exe','KamidoriPort.exe'):
    p=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    assert p.returncode==0 and name.lower().encode() not in p.stdout.lower(),'Close the existing Unity/player first.'
out=ROOT/'Tools/Artifacts/Frontend576'/(build.name.removesuffix('A')+'User-'+args.profile+'-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd[cmd.index('-logFile')+1]=str(out/'Quarantined-User-Player.log')
with (out/'launch.json').open('x',encoding='utf-8') as f:
    json.dump(dict(command=cmd,identity=identity,userOwnsLifetime=True,scope='Persistent development-only selected original save;unsupported actions/shipping writers refused.2s loading remains open.',agentMustNotInspect=['Quarantined-User-Player.log','user gameplay/protected output']),f,indent=2)
p=subprocess.Popen(cmd,cwd=ROOT,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
instructions={'field':'first page SAVE01 (second row);hide/restore minimap','map':'first page SAVE02 (third row);enter Town','town':'first page SAVE05 (sixth row);try 1Day','workshop':'fourth page SAVE32 (third row);Workshop should appear,then try its return-to-Town control','story':'seventh page SAVE66 (seventh row);Visual Novel Mode should appear,then click once to reach the next dialogue/choice'}
print('Opening verified original-save profile. At Title choose Load Data, '+instructions[args.profile]+'. Startup/loading still take tens of seconds. Close the window when finished;shipping saving remains disabled.')
