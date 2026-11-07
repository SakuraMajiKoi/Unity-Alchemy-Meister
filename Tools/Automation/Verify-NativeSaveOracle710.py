"""Compare full decoded hashes with a frozen adapter of the older bitwise probe."""
from pathlib import Path
import hashlib,json,subprocess,time
r=Path(__file__).resolve().parents[2];a=r/'Tools/Artifacts/Save710/OracleA';a.mkdir()
old=r/'Tools/Probes/NativeSaveProbe/Program.cs';source=old.read_text(encoding='utf-8')
assert source.startswith('using System.Buffers.Binary;')
needle='Console.WriteLine($"PASS type='
assert source.count(needle)==1
source=source.replace(needle,'LastPayloadHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(payload));\n'+needle)
source=source.replace('using System.Buffers.Binary;','',1)
adapter='using System.Buffers.Binary;\ninternal static class Probe { internal static string? LastPayloadHash; internal static int Run(string[] args) {\n'+source+'\n}}\n'
(a/'Probe.cs').write_text(adapter,encoding='utf-8')
(a/'Oracle.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup></Project>',encoding='utf-8')
(a/'Program.cs').write_text('''using System.Text.Json;
int checkedSlots=0;var original=Console.Out;Console.SetOut(TextWriter.Null);
foreach(var pair in new[]{("Ported Game/Saves/NativeImport710/InputsA","Run"),("Original Save Games/神採りアルケミーマイスター","ReferenceRun")})
{
 using var doc=JsonDocument.Parse(File.ReadAllText("Tools/Artifacts/Save710/HeadlessA/"+pair.Item2+"/result.json"));
 foreach(var row in doc.RootElement.GetProperty("slots").EnumerateArray())
 {
  string name=row.GetProperty("file").GetString()!;
  if(Probe.Run(new[]{Path.Combine(pair.Item1,"SAVE",name)})!=0||Probe.LastPayloadHash!=row.GetProperty("payloadSha256").GetString())throw new InvalidDataException("Whole-payload hash mismatch: "+pair.Item2+"/"+name);
  checkedSlots++;
 }
}
Console.SetOut(original);File.WriteAllText("Tools/Artifacts/Save710/OracleA/result.json",JsonSerializer.Serialize(new{status="PASS",checkedSlots,scope="Older bitwise CRC/transport/LZSS implementation versus new table CRC reader; entire decoded payload hashes only, no owner adoption or independent native execution."}));Console.WriteLine("PASS whole-payload hash comparisons="+checkedSlots);
''',encoding='utf-8')
intent=dict(reference=dict(path=old.relative_to(r).as_posix(),sha256=hashlib.sha256(old.read_bytes()).hexdigest()),adapterSha256=hashlib.sha256((a/'Probe.cs').read_bytes()).hexdigest(),scope='Old probe algorithm unchanged; only payload hashing injected, Console output suppressed by driver. No proprietary payload files emitted.')
(a/'intent.json').write_text(json.dumps(intent,indent=2),encoding='utf-8')
jobs=[['dotnet','build',str(a/'Oracle.csproj'),'-c','Release','-o',str(a/'Build'),'--disable-build-servers','--ignore-failed-sources','-nodeReuse:false'],['dotnet',str(a/'Build/Oracle.dll')]]
for n,cmd in enumerate(jobs):
 start=time.monotonic()
 with (a/f'stage{n}.log').open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=600)
 print('oracle',n,'exit',x.returncode,'seconds',round(time.monotonic()-start,2),flush=True)
 if x.returncode:raise SystemExit(x.returncode)
assert hashlib.sha256(old.read_bytes()).hexdigest()==intent['reference']['sha256']
