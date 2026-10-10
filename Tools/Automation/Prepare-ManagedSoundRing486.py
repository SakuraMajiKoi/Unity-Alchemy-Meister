"""Compile existing C# owners together; frozen public worker474 is reused."""
from pathlib import Path
import argparse,json,hashlib
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve();assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
scripts=r/'Ported Game/Assets/Scripts';files=[scripts/(name+'.cs') for name in ['Sys4NativePcmQuantization','Sys4NativeResourceCursor','Sys4NativeOggInitialization','Sys4NativeOggDecode','Sys4NativeSoundBankProtocol','Sys4NativeSoundPlayingQuery','Sys4NativeSoundBankGate','Sys4NativeSoundBufferPlayback','Sys4NativeSoundStreamRefill']]+[r/'Tools/Probes/ManagedOggWorker474/OwnedOggWorker474.cs',r/'Tools/Probes/ManagedSoundRing486/Host.cs']
xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>'
(o/'Host.csproj').write_text(xml,encoding='utf-8')
pins=[dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()) for f in files+[Path(__file__).resolve()]]
(o/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n',encoding='utf-8');print('PASS unchanged C# resource/codec/ring/bank owner project prepared')
