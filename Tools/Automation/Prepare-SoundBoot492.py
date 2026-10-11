"""Prepare the canonical Sound boot492 host;compile list is the unchanged runtime Sound sources."""
from pathlib import Path
import argparse,hashlib,json
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve()
assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
s=r/'Ported Game/Assets/Scripts'
names=['Sys4NativeSoundBoot.cs','Sys4NativeSoundGain.cs','Sys4NativeDirectSound.cs','Sys4NativeOggSoundFactory.cs','Sys4NativeOggCodecWorker.cs','Sys4NativeSoundBankProtocol.cs','Sys4NativeSoundBankGate.cs','Sys4NativeSoundPlayingQuery.cs','Sys4NativeSoundBufferPlayback.cs','Sys4NativeSoundStreamRefill.cs','Sys4NativeSoundOwnedChannel.cs','Sys4NativeWavePcm.cs','Sys4NativeOggInitialization.cs','Sys4NativeOggDecode.cs','Sys4NativePcmQuantization.cs','Sys4NativeResourceCursor.cs']
files=[s/n for n in names]+[r/'Tools/Probes/SoundBoot492/Host.cs']
xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'
(o/'Host.csproj').write_text(xml+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>',encoding='utf-8')
pins=[dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()) for f in files+[Path(__file__).resolve()]]
(o/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n',encoding='utf-8');print('PREPARED boot492 host')
