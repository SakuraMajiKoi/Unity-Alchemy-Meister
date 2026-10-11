"""Rebind frozen accepted474/475/488 hosts to the portable client and owned native x86 worker489.
Only codec construction changes; every check, oracle and fixture stays as accepted."""
from pathlib import Path
import argparse,hashlib,json,re,subprocess,xml.etree.ElementTree as ET
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve()
assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
scripts=r/'Ported Game/Assets/Scripts';client=scripts/'Sys4NativeOggCodecWorker.cs';probes=r/'Tools/Probes/ManagedOggWorker474'
def pin(f):return dict(path=f.resolve().relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper())
def rebind(s,old,new):
 pattern=r'new '+old+r'\(\s*worker,\s*dll,\s*output,'
 s,n=re.subn(pattern,new+'.StartFixture(worker,WorkerPin489.Sha256(worker),dll,output,',s);assert n>0,old
 s,types=re.subn(r'\b'+old+r'\b',new,s)
 if 'using Kamidori.Scripting;' not in s:s='using Kamidori.Scripting;\n'+s
 return s,dict(constructors=n,typeReferences=types)
def project(d,files):
 d.mkdir(parents=True,exist_ok=True)
 xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'
 (d/'Host.csproj').write_text(xml+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>',encoding='utf-8')
helper=o/'WorkerPin489.cs'
helper.write_text('using System.Security.Cryptography;\n// Test hosts read the worker identity the runner pinned before and after execution.\ninternal static class WorkerPin489 { internal static string Sha256(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))); }\n',encoding='utf-8')
counts={}
# 474: frozen generator output, unchanged transport tests and host.
t=o/'t474';subprocess.run(['python','-I',str(r/'Tools/Automation/Prepare-ManagedOggWorker474.py'),'--output',str(t/'frozen')],check=True)
tests,counts['tests474']=rebind((t/'frozen/TransportTests.cs').read_text(encoding='utf-8'),'OwnedOggWorker474','Sys4NativeOggCodecWorker');(t/'TransportTests.cs').write_text(tests,encoding='utf-8')
host,counts['host474']=rebind((probes/'Host.cs').read_text(encoding='utf-8-sig'),'OwnedOggWorker474','Sys4NativeOggCodecWorker');(t/'Host.cs').write_text(host,encoding='utf-8')
common=[t/'frozen/Contracts.cs',scripts/'Sys4NativePcmQuantization.cs',scripts/'Sys4NativeResourceCursor.cs',scripts/'Sys4NativeOggInitialization.cs',scripts/'Sys4NativeOggDecode.cs']
project(t/'Host',common+[client,helper,t/'Host.cs',t/'TransportTests.cs'])
# 475: observed copy of the same client, mirroring the accepted475 derivation.
t=o/'t475';t.mkdir()
s=client.read_text(encoding='utf-8-sig').replace('Sys4NativeOggCodecWorker','ObservedOggCodecWorker489')
needle='    public int PcmOut(out float[][] samples)';assert s.count(needle)==1;s=s.replace(needle,'    internal Action<float[][],int>? ObservePcm;\n'+needle)
needle='            return count;';assert s.count(needle)==1;s=s.replace(needle,'            if (count > 0) ObservePcm?.Invoke(samples,count);\n'+needle)
(t/'ObservedOggCodecWorker489.cs').write_text(s,encoding='utf-8')
host,counts['host475']=rebind((probes/'Host475.cs').read_text(encoding='utf-8-sig'),'OwnedOggWorker475','ObservedOggCodecWorker489');(t/'Host.cs').write_text(host,encoding='utf-8')
project(t/'Host',common+[t/'ObservedOggCodecWorker489.cs',helper,t/'Host.cs'])
# 488: frozen accepted channel host and its exact compile list.
t=o/'t488';t.mkdir();frozen=r/'Tools/Artifacts/CombatC3Animated/ManagedSoundChannel488Compared/prepared'
host,counts['host488']=rebind((frozen/'Host.cs').read_text(encoding='utf-8-sig'),'OwnedOggWorker474','Sys4NativeOggCodecWorker');(t/'Host.cs').write_text(host,encoding='utf-8')
items=[Path(e.get('Include')) for e in ET.parse(frozen/'Host.csproj').getroot().iter('Compile')]
assert sum(f.name=='OwnedOggWorker474.cs' for f in items)==1 and sum(f.name=='Host.cs' for f in items)==1
files=[]
for f in items:
 if f.name=='OwnedOggWorker474.cs':files+=[client,helper]
 elif f.name=='Host.cs':files.append(t/'Host.cs')
 elif f.name=='Sys4NativeSoundOwnedChannel.cs':files+=[f,f.with_name('Sys4NativeWavePcm.cs')] # 496: channel accepts the raw WavePCM fmt.
 else:files.append(f)
project(t/'Host',files)
pins=[pin(f) for f in sorted({*common[1:],client,probes/'Host.cs',probes/'Host475.cs',frozen/'Host.cs',frozen/'Host.csproj',Path(__file__).resolve(),*[f for f in files if f.is_relative_to(r) and not f.is_relative_to(o)]},key=str)]
(o/'source-pins.json').write_text(json.dumps(dict(pins=pins,rebound=counts),indent=2)+'\n',encoding='utf-8')
print('PREPARED',json.dumps(counts))
