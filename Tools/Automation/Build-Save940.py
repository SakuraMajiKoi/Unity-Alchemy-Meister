"""Freeze932 once; named persistent-state and configuration/shared-input audit."""
from pathlib import Path
import hashlib,json,os,runpy,subprocess,time,traceback
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save940/HeadlessA';SDK='C:/Program Files/dotnet/dotnet.exe'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
def main():
    sources=sorted(set([*(ROOT/'Ported Game/Assets/Scripts').rglob('*.cs'),*(ROOT/'Ported Game/Assets/Editor').glob('*.cs'),*(ROOT/'Tools/Probes/CombatBoundaryProbe').glob('*.cs'),ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj',Path(__file__),ROOT/'Doc/Game Systems/OpcodeInventory.json',ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll',ROOT/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.dll',ROOT/'Ported Game/Build/KamidoriPort_Data/Managed/I18N.CJK.dll']))
    pins=[]
    for p in sources:
        dest=OUT/'Sources'/p.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    create('intent.json',dict(scope='Frozen935 Strict opt-in original32-to05 second-load role and complete canonical current-data map comparison falsification; actual Unity/UI/retirement separate. No scene/CG/text lookup/voices, native collection, VM execution, UI/eligibility/newgame/lifetime/writing/restart acceptance.',sources=pins))
    env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(OUT/'CliHome'),NUGET_PACKAGES=str(ROOT/'Tools/Artifacts/Save766/ClockB/Packages'),DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_GENERATE_ASPNET_CERTIFICATE='false',MSBUILDDISABLENODEREUSE='1',DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false')
    stages=[]
    def run(name,args,timeout):
        start=time.perf_counter()
        try:p=subprocess.run(args,cwd=ROOT,env=env,capture_output=True,timeout=timeout)
        except subprocess.TimeoutExpired as e:
            (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'');raise
        (OUT/(name+'.stdout.log')).write_bytes(p.stdout);(OUT/(name+'.stderr.log')).write_bytes(p.stderr);stages.append(dict(stage=name,command=args,exit=p.returncode,seconds=time.perf_counter()-start))
        if p.returncode:
            raw=p.stdout.decode('utf-8',errors='replace')+'\n'+p.stderr.decode('utf-8',errors='replace')
            errors=[line for line in raw.splitlines() if 'error ' in line or 'Error(s)' in line]
            raise RuntimeError(name+' failed;full emitted stdout/stderr retained in '+str(OUT)+'\n'+('\n'.join(errors) if errors else raw))
        return p.stdout.decode('utf-8').strip()
    assert run('sdk',[SDK,'--version'],30)=='8.0.403'
    run('build',[SDK,'build',str(ROOT/'Tools/Probes/CombatBoundaryProbe/CombatBoundaryProbe.csproj'),'-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],180)
    assembly=OUT/'Build/CombatBoundaryProbe.dll';identity=sha(assembly)
    for name,mode in [('textTokens','--text-tokens940'),('immutableGlyph','--immutable-glyph939'),('fontQuery','--font-query936'),('selection','--packet-selection937'),('fontOriginal','--font-region940-original'),('fontRegion','--image-cost938'),('glyphBatch','--glyph-batch935'),('loadCosts','--load-cost934'),('manualRole','--repeat-load-role933'),('secondRole','--second-load932'),('messageRole','--message-preference-role930'),('saveImages','--save663'),('workshopBoundary','--save709-audit')]:
        dest=OUT/name;dest.mkdir();print(run(name,[SDK,str(assembly),str(ROOT),str(dest),mode],180),flush=True);assert sha(assembly)==identity
    assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
    create('execution.json',dict(status='PASS940_TEXT_PREPARATION_AND_DIFFERENTIAL_ORIGINAL_OUTCOMES',assemblySha256=identity,sourcePinsStable=True,stages=stages,scope='936 synthetic native-font query output/ownership/refusal/DPI/cleanup comparison plus145existingaffectedchecks. Bounded canonical Direct and ADV factory route exercised;no real-GDI-failure/native/gameplay/2s/33ms acceptance.'))
    print('PASS936 font-query prototype and affected component regression; no game route/adoption.',flush=True)
if __name__=='__main__':
    OUT.mkdir(exist_ok=False)
    try:main()
    except BaseException:
        raw=traceback.format_exc();create('failure.json',dict(status='FAIL',raw=raw));h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'failure.json'
        h['record_failure'](ROOT,dict(test='940 ordered text preparation/private old-vs-new',build='frozen940HeadlessA',subsystem='native-save-load',classification='Retained build/integration failure',normalized_signature=raw.splitlines()[-1],raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg);print(raw,flush=True);raise SystemExit(1)

