"""Freeze/build once; verify fresh shared-map import and affected guarded owners."""
from pathlib import Path
import hashlib,json,os,runpy,subprocess,time,traceback,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save778/HeadlessA';SDK='C:/Program Files/dotnet/dotnet.exe'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    sources=sorted(set([*(ROOT/'Ported Game/Assets/Scripts').rglob('*.cs'),*(ROOT/'Ported Game/Assets/Editor').glob('*.cs'),*(ROOT/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__),ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll']))
    pins=[]
    for p in sources:
        dest=OUT/'Sources'/p.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    fixture=[]
    for corpus in ('Ported Game/Saves/NativeImport710/InputsA','Original Save Games/神採りアルケミーマイスター'):
        for name in ('SAVE.DAT','SAVE.BAK'):
            p=ROOT/corpus/'SAVE'/name;fixture.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(scope='770opt-inrawData-clock/journal2/provenance/refusal,legacyjournal1byteidentity andmixednormalized/rawtime;actualownedWinMMsource/journalcomponent. Affectedclock558manager/timer/wait/callback/sleep/replayandnativeaudio/developmenttiming/guardregressionsonsamefrozenbinary. VM-owned Data fields and candidate header staging;no source-entry activation/native constructor parity/full restore/adoption/Unity/gameplay/performance acceptance. Prior unchanged shared-map tests reused by pinned768B rather than repeated.',sources=pins,fixtures=fixture))
    env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(OUT/'CliHome'),NUGET_PACKAGES=str(ROOT/'Tools/Artifacts/Save766/ClockB/Packages'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',MSBUILDDISABLENODEREUSE='1',DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false')
    stages=[]
    def run(name,args,timeout):
        start=time.perf_counter()
        try:p=subprocess.run(args,cwd=ROOT,env=env,capture_output=True,timeout=timeout)
        except subprocess.TimeoutExpired as e:
            (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'');raise
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr);stages.append(dict(stage=name,command=args,exit=p.returncode,seconds=time.perf_counter()-start))
        if p.returncode:raise RuntimeError(name+' failed\n'+p.stdout.decode('utf-8',errors='replace')+'\n'+p.stderr.decode('utf-8',errors='replace'))
        return p.stdout.decode('utf-8').strip()
    assert run('sdk',[SDK,'--version'],30)=='8.0.403'
    run('build',[SDK,'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
    assembly=OUT/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)
    for name,mode in [('transaction778','--data-transaction778'),('lifetime775','--raw-clock-lifetime775'),('data773','--data-owner773'),('raw770','--raw-data-clock770'),('clock558','--live-clock558'),('guard','--canonical-guard567')]:
        dest=OUT/name;dest.mkdir();print(run(name,[SDK,str(assembly),str(ROOT),str(dest),mode],180),flush=True);assert sha(assembly)==identity
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins+fixture)
    create('execution.json',dict(status='PASS_SCOPED_DATA_TRANSACTION778',assemblySha256=identity,sourceAndFixturePinsStable=True,stages=stages,scope='Opt-in rawclock and affected normal-clock/audio/development/guard components only;HostleasecoversData pre-stores/query/journal/Clock.Time/NativeSample/TimerState/Data success and fault publication;privateclock/sourceentry/persistence/nativeepochresume/Unityremainunfinished. Single-ownerprotocol,nogeneralconcurrentcallbackAPI. Defaultpolicy1/nativebootstrapselectionunchanged.'))
    print('PASS778 frozen component binary, source and immutable fixtures unchanged.',flush=True)
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save778 Data publication batch',build='frozen778HeadlessA',subsystem='native-save-load',classification='Retained build/component failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
