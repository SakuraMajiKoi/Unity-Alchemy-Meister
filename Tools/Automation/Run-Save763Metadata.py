"""Build one minimal frozen metadata probe, then execute that exact DLL."""
from pathlib import Path
import hashlib,json,subprocess,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save763/MetadataA';OUT.mkdir(exist_ok=False)
SDK='C:/Program Files/dotnet/dotnet.exe';PROJ=ROOT/'Tools/Probes/NativeSaveResources763/NativeSaveResources763.csproj'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
sources=[*PROJ.parent.glob('*'),ROOT/'Ported Game/Assets/Scripts/Sys4NativeSaveContainer710.cs',ROOT/'Ported Game/Assets/Scripts/Sys4NativeSaveSlot710.cs',Path(__file__)]
sources=[p for p in sources if p.is_file()];pins=[]
for p in sources:
    dest=OUT/'Sources'/p.relative_to(ROOT);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(p.read_bytes());pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
create('intent.json',dict(sources=pins,scope='Only transport/slot parser and numeric resource prefix DTO. No VFS/Unity/native renderer/audio/source code linked. Outputs isolated763;immutable331DAT inputs. Primary direct;no delegation.'))
stages=[]
def run(name,args,timeout):
    began=time.perf_counter()
    try:r=subprocess.run(args,cwd=ROOT,capture_output=True,timeout=timeout)
    except subprocess.TimeoutExpired as e:
        (OUT/(name+'.stdout.log')).write_bytes(e.stdout or b'');(OUT/(name+'.stderr.log')).write_bytes(e.stderr or b'');create('execution.json',dict(status='FAIL_TIMEOUT',stage=name,stages=stages));raise
    (OUT/(name+'.stdout.log')).write_bytes(r.stdout);(OUT/(name+'.stderr.log')).write_bytes(r.stderr)
    stages.append(dict(stage=name,exit=r.returncode,seconds=time.perf_counter()-began,command=args))
    if r.returncode:create('execution.json',dict(status='FAIL',stages=stages));raise RuntimeError('Full failure retained:'+name)
    return r.stdout.decode('utf-8').strip()
assert run('sdk',[SDK,'--version'],30)=='8.0.403'
run('build',[SDK,'build',str(PROJ),'-c','Release','-o',str(OUT/'Build'),'-p:BaseIntermediateOutputPath='+str(OUT/'Obj')+'/', '-p:DefaultItemExcludes=**/obj/**','-p:UseSharedCompilation=false','-nodeReuse:false'],120)
assembly=OUT/'Build/NativeSaveResources763.dll';identity=sha(assembly)
print(run('metadata',[SDK,str(assembly),str(ROOT),str(OUT/'Corpus')],180),flush=True)
assert sha(assembly)==identity and all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
create('execution.json',dict(status='PASS_SCOPED_METADATA_ONLY',assemblySha256=identity,sourcePinsStable=True,stages=stages))
