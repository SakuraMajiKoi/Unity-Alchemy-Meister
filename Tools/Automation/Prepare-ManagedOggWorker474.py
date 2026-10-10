"""Prepare isolated 64-bit host / x86 public codec transport proof. No runtime activation."""
from pathlib import Path
import argparse, hashlib, json
p=argparse.ArgumentParser();p.add_argument('--output',required=True);a=p.parse_args()
r=Path.cwd();o=Path(a.output).resolve();assert not o.exists();o.mkdir(parents=True)
base=r/'Tools/Probes/ManagedOggWorker474'
def block(path,name):
 s=path.read_text(encoding='utf-8-sig');start=s.index('internal interface '+name);pos=s.index('{',start);depth=1;end=pos+1
 while depth:
  if s[end]=='{':depth+=1
  elif s[end]=='}':depth-=1
  end+=1
 return s[start:end]
scripts=r/'Ported Game/Assets/Scripts'
contracts=[]
for file,name in [('Sys4NativeSoundBankProtocol.cs','ISys4NativeSoundLoadDecoder'),('Sys4NativeSoundStreamRefill.cs','ISys4NativeSoundStreamDecoder')]:contracts.append(block(scripts/file,name))
(o/'Contracts.cs').write_text('#nullable enable\nusing System;\nnamespace Kamidori.Scripting {\n'+'\n'.join(contracts)+'\n}\n',encoding='utf-8')
tests=(r/'Tools/Probes/CombatBoundaryProbe/CandidateOggCodecTests382.cs').read_text(encoding='utf-8-sig')
tests=tests.replace('string output,string dll','string output,string dll,string worker').replace('new CandidateOggCodec382(dll,','new OwnedOggWorker474(worker,dll,output,').replace('pcmSafety.ReadPcmChannel(0)==IntPtr.Zero','!pcmSafety.HasPcmChannel(0)').replace('pcmSafety.ReadPcmChannel(0)!=IntPtr.Zero','pcmSafety.HasPcmChannel(0)')
# No cross-process pointer surrogate: tests query presence, never addresses.
assert 'ReadPcmChannel' not in tests
(o/'TransportTests.cs').write_text(tests,encoding='utf-8')
common=[o/'Contracts.cs',scripts/'Sys4NativePcmQuantization.cs',scripts/'Sys4NativeResourceCursor.cs',scripts/'Sys4NativeOggInitialization.cs',scripts/'Sys4NativeOggDecode.cs']
def project(name,files):
 d=o/name;d.mkdir();xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'
 xml+=''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)
 (d/(name+'.csproj')).write_text(xml+'</ItemGroup></Project>',encoding='utf-8')
project('Worker',common+[base/'Worker.cs',r/'Tools/Probes/CombatBoundaryProbe/CandidateOggCodec382.cs'])
project('Host',common+[base/'OwnedOggWorker474.cs',base/'Host.cs',o/'TransportTests.cs'])
pins=[]
for f in [Path(__file__).resolve(),*base.glob('*.cs'),*common[1:],r/'Tools/Probes/CombatBoundaryProbe/CandidateOggCodec382.cs',r/'Tools/Probes/CombatBoundaryProbe/CandidateOggCodecTests382.cs',scripts/'Sys4NativeSoundBankProtocol.cs',scripts/'Sys4NativeSoundStreamRefill.cs']:
 pins.append(dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()))
(o/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n',encoding='utf-8')
print('Prepared isolated host/worker contracts and pinned unchanged managed protocol')
