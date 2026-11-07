"""Build once, inspect existing frozen764 journal without host/native clock calls."""
from pathlib import Path
import hashlib,json,os,shutil,subprocess,time,traceback,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766/ClockA';DOTNET=Path('C:/Program Files/dotnet/dotnet.exe');sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    source=ROOT/'Tools/Probes/NativeClockEpoch766';snap=OUT/'Sources';snap.mkdir()
    for name in ('Program.cs','NativeClockEpoch766.csproj'):shutil.copyfile(source/name,snap/name)
    (snap/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n',encoding='utf-8')
    dll=ROOT/'Tools/Artifacts/Save764/HeadlessA/Build/CombatBoundaryProbe.dll';assert sha(dll)=='d13b2fd5a050359f4cb12ea9535f8b9b3d12be58af00c012db0eae28a94f2724'
    pins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (snap/'Program.cs',snap/'NativeClockEpoch766.csproj',snap/'NuGet.Config',dll)]
    create('intent.json',dict(scope='Frozen764clock raw-versus-normalized distinction/counterexample/serialization/replay,12syntheticcases;no runtime/nativehost changes. Cheap standalone reflection probe;no broaddevice/Unityrunneededforunchangeddependency.',sources=pins))
    env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(OUT/'CliHome'),NUGET_PACKAGES=str(OUT/'Packages'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',MSBUILDDISABLENODEREUSE='1')
    stages=[]
    def run(name,args):
        start=time.perf_counter();p=subprocess.run([str(DOTNET),*map(str,args)],cwd=ROOT,env=env,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=120)
        (OUT/(name+'.stdout.log')).write_text(p.stdout,encoding='utf-8');(OUT/(name+'.stderr.log')).write_text(p.stderr,encoding='utf-8');stages.append(dict(stage=name,command=list(map(str,args)),exit=p.returncode,seconds=time.perf_counter()-start))
        if p.returncode:raise RuntimeError(name+' failed\n'+p.stdout+'\n'+p.stderr)
        return p
    build=OUT/'Build';run('build',['build',snap/'NativeClockEpoch766.csproj','-c','Release','-o',build,'--disable-build-servers','-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+os.sep,'-v:quiet'])
    binary=build/'NativeClockEpoch766.dll';assert binary.is_file();identity=sha(binary)
    run('test',[binary,dll,OUT/'Result']);assert sha(binary)==identity and all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    result=json.loads((OUT/'Result/result.json').read_text());assert result['status']=='PASS_SCOPED_EXISTING_RAW_VIRTUAL_CLOCK_DISTINCTION' and result['cases']==12
    create('execution.json',dict(status=result['status'],probeAssemblySha256=identity,dependencySha256=sha(dll),checks=result['checks'],cases=result['cases'],stages=stages,sourcesUnchanged=True,scope=result['scope']))
    print(json.dumps(dict(status=result['status'],checks=result['checks'],cases=result['cases'],probeAssemblySha256=identity)))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save766 existing raw/virtual clock probe',build='standalone766 against frozen764 DLL',subsystem='native-save-load',classification='Clock evidence probe failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
