from pathlib import Path
import json,hashlib,subprocess,time,sys,html
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'/sys.argv[1];a.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(n,x):
 with (a/n).open('x',encoding='utf-8') as f:json.dump(x,f,indent=2)
sources=sorted([*(r/'Ported Game/Assets/Scripts').glob('*.cs'),*(r/'Ported Game/Assets/Scripts/DevelopmentFixtures').glob('*.cs')]);refs=sorted([r/'Ported Game/Build/KamidoriPort_Data/Managed/Unity.Scripting.dll',*(r/'Ported Game/Build/KamidoriPort_Data/Managed').glob('UnityEngine*.dll'),*(r/'Ported Game/Build/KamidoriPort_Data/Managed').glob('I18N*.dll')])
pins=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in sources+refs]
for p in sources:
 q=a/'Sources'/p.relative_to(r);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
esc=lambda p:html.escape(str(p),quote=True)
project='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><Nullable>enable</Nullable><EnableDefaultCompileItems>false</EnableDefaultCompileItems><AllowUnsafeBlocks>true</AllowUnsafeBlocks><DefineConstants>UNITY_5_3_OR_NEWER</DefineConstants></PropertyGroup><ItemGroup>'
project+=''.join('<Compile Include="'+esc(p)+'" />' for p in sources)
project+=''.join('<Reference Include="'+p.stem+'"><HintPath>'+esc(p)+'</HintPath></Reference>' for p in refs)+'</ItemGroup></Project>'
(a/'SourceCheck.csproj').write_text(project,encoding='utf-8')
cmd=['C:/Program Files/dotnet/dotnet.exe','build',str(a/'SourceCheck.csproj'),'-c','Release','-o',str(a/'Build'),'-p:UseSharedCompilation=false','-nodeReuse:false']
save('intent.json',dict(scope='Offline C# type check of runtime Unity branches against read-only existing Unity API references. Does NOT build/run Unity or replace missing Editor licensing or player acceptance.',sources=pins,command=cmd,timeoutSeconds=120))
t=time.perf_counter();p=subprocess.run(cmd,stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=120);(a/'build.stdout.log').write_bytes(p.stdout);(a/'build.stderr.log').write_bytes(p.stderr);stable=all(sha(r/x['path'])==x['sha256'] for x in pins)
save('execution.json',dict(status='PASS' if p.returncode==0 and stable else 'FAIL',exit=p.returncode,sourcePinsStable=stable,seconds=time.perf_counter()-t))
print(json.dumps(dict(status='PASS' if p.returncode==0 and stable else 'FAIL',exit=p.returncode)))
if p.returncode:
 for line in p.stdout.decode('utf-8',errors='replace').splitlines():
  if ': error ' in line:print(line)
sys.exit(p.returncode)
