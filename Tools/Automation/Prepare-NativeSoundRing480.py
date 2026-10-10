"""Numeric relocation metadata and isolated existing-C# comparison project."""
from pathlib import Path
import argparse,json,hashlib
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve();assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
audit=r/'Tools/Artifacts/CombatC3Animated/NativeSoundRing479Audit.json';a=json.loads(audit.read_text());assert a['status']=='PASS_STATIC_NATIVE_SOUND_RING_FAMILY_AUDIT'
for q in a['evidence']:assert pin(r/q['path'])['sha256']==q['sha256'].upper()
h=['#pragma once','struct Span480{unsigned start;size_t raw,length;const char*sha;};','static const Span480 Spans480[]={']+[f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},' for q in a['spans']]+['};']
for name,records,address,offset in [('Calls',a['directCalls'],'target','displacementOffset'),('Globals',a['globalOperands'],'address','displacementOffset'),('Literals',a['literalPointers'],'value','immediateOffset')]:
 h+=['struct '+name+'480{unsigned instruction,target;size_t offset;};','static const '+name+'480 '+name+'Rows480[]={']+[f'{{{q["instruction"]}u,{q[address]}u,{q[offset]}u}},' for q in records]+['};']
q=a['constants'][0];h += [f'static constexpr size_t CookieRaw480={q["rawOffset"]}u;',f'static const char*CookieHash480="{q["sha256"]}";'];(o/'audit480.h').write_text('\n'.join(h)+'\n',encoding='utf-8')
scripts=r/'Ported Game/Assets/Scripts';files=[scripts/'Sys4NativeSoundBankGate.cs',scripts/'Sys4NativeSoundBufferPlayback.cs',scripts/'Sys4NativeSoundStreamRefill.cs',r/'Tools/Probes/NativeSoundRing480/Host.cs']
xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>';(o/'Host.csproj').write_text(xml,encoding='utf-8')
(o/'source-pins.json').write_text(json.dumps([pin(p) for p in files+[Path(__file__).resolve(),audit]]+a['evidence'],indent=2)+'\n',encoding='utf-8')
print('PASS native ring metadata and unchanged C# comparison project prepared; no execution')
