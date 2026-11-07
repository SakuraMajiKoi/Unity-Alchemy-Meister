"""Build one isolated reflection probe, then test the immutable768B implementation."""
from pathlib import Path
import hashlib,json,os,shutil,subprocess,time,traceback,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769/ManagedGuardA';DOTNET=Path('C:/Program Files/dotnet/dotnet.exe');sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
def main():
    snap=OUT/'Sources';snap.mkdir()
    for name in ('Program.cs','NativeStartupGuard769.csproj'):shutil.copyfile(ROOT/'Tools/Probes/NativeStartupGuard769'/name,snap/name)
    (snap/'NuGet.Config').write_text('<configuration><packageSources><clear /></packageSources></configuration>\n',encoding='utf-8')
    dll=ROOT/'Tools/Artifacts/Save768/HeadlessB/Build/CombatBoundaryProbe.dll';assert sha(dll)=='3aa84fa515005a64cf1cb5429033318a5119b8eacc9883a398a0bfea7c1b88fb'
    pins=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (*snap.iterdir(),dll)]
    create('intent.json',dict(scope='Actual frozen768B guard, cheap isolated reflection probe;no runtime edits/broadUnityrun or duplicated constructorcodec implementation. Native769 numeric fixtures/source pins are separate,not a complete nativeCPU oracle.',sources=pins))
    env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(OUT/'CliHome'),NUGET_PACKAGES=str(OUT/'Packages'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false',MSBUILDDISABLENODEREUSE='1')
    stages=[]
    def run(name,args):
        start=time.perf_counter();p=subprocess.run([str(DOTNET),*map(str,args)],cwd=ROOT,env=env,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=120)
        (OUT/(name+'.stdout.log')).write_text(p.stdout,encoding='utf-8');(OUT/(name+'.stderr.log')).write_text(p.stderr,encoding='utf-8');stages.append(dict(stage=name,command=list(map(str,args)),exit=p.returncode,seconds=time.perf_counter()-start))
        if p.returncode:raise RuntimeError(name+' failed\n'+p.stdout+'\n'+p.stderr)
    build=OUT/'Build';run('build',['build',snap/'NativeStartupGuard769.csproj','-c','Release','-o',build,'--disable-build-servers','-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+os.sep,'-v:quiet'])
    binary=build/'NativeStartupGuard769.dll';assert binary.is_file();identity=sha(binary)
    run('test',[binary,dll,OUT/'Result']);assert sha(binary)==identity
    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)
    result=json.loads((OUT/'Result/result.json').read_text());assert result['status']=='PASS_SCOPED_EXISTING_MANAGED_STARTUP_GUARD'
    create('execution.json',dict(status=result['status'],checks=result['checks'],cases=result['cases'],probeAssemblySha256=identity,dependencySha256=sha(dll),stages=stages,sourcesUnchanged=True,scope=result['scope']))
    print(json.dumps(dict(status=result['status'],checks=result['checks'],cases=result['cases'],probeAssemblySha256=identity)))
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='Save769 existing managed startup guard',build='standalone769 against frozen768B',subsystem='native-save-load',classification='Scoped guard verification failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)
