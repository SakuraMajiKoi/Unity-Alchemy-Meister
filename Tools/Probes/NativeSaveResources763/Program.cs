using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

if(args.Length!=2)throw new ArgumentException("workspace output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[1]);
if(!output.StartsWith(Path.Combine(root,"Tools","Artifacts","Save763")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Isolated763output required.");
Directory.CreateDirectory(output);int checks=0;
void Check(bool ok,string why){if(!ok)throw new InvalidDataException(why);checks++;}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
void WriteJson(string name,object value)
{using var f=new FileStream(Path.Combine(output,name),FileMode.CreateNew);JsonSerializer.Serialize(f,value,new JsonSerializerOptions{WriteIndented=true});}
var synthetic=new List<object>();
// Signed ID extremes, flags and ignored words are independent synthetic inputs.
int[] ids={int.MinValue,-1,0,1,int.MaxValue},flags={int.MinValue,-1,0,1,2,int.MaxValue};
foreach(int id in ids)foreach(int flag in flags)
{
    byte[] p=new byte[ResourceTables763.PrefixBytes];
    void Put(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(p.AsSpan(at,4),value);
    for(int i=0;i<100;i++){Put(0x34+12*i,id);Put(0x38+12*i,flag);Put(0x3c+12*i,unchecked((int)0xa55a0000)+i);}
    for(int i=0;i<1000;i++){int at=0x4e4+20*i;Put(at,id);Put(at+4,-i);Put(at+8,flag);Put(at+12,unchecked((int)0xface0000)+i);Put(at+16,~i);}
    var t=new ResourceTables763(p);bool selected=flag==1&&id>=0;
    Check(t.A.All(x=>x.Selected==selected&&x.Id==id&&x.Flag==flag&&x.OpaqueWord==unchecked((int)0xa55a0000)+x.Index),"primary synthetic words/selection");
    Check(t.B.All(x=>x.Selected==selected&&x.Id==id&&x.Flag==flag&&x.Parameter==-x.Index&&x.OpaqueWord3==unchecked((int)0xface0000)+x.Index&&x.OpaqueWord4==~x.Index),"secondary synthetic words/selection");
    string file=$"synthetic-{synthetic.Count:D2}.prefix";File.WriteAllBytes(Path.Combine(output,file),p);
    synthetic.Add(new{file,sha256=Hash(p),id,flag,selected});
}
foreach(int size in new[]{0,0x33,0x4e3,0x5303})
{try{_ = new ResourceTables763(new byte[size]);throw new Exception("Expected truncated prefix refusal.");}catch(InvalidDataException){checks++;}}
var facts=new List<object>();
foreach(string relative in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
foreach(string path in Directory.EnumerateFiles(Path.Combine(root,relative,"SAVE")).Where(p=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
{
    byte[] bytes=File.ReadAllBytes(path);string before=Hash(bytes);
    var doc=Sys4NativeSaveContainer710.Read(bytes,64*1024*1024); // Explicit host test budget.
    _=Sys4NativeSaveSlot710.Read(doc);var tables=new ResourceTables763(doc.Payload.Span);
    byte[] prefix=doc.Payload.Slice(0,ResourceTables763.PrefixBytes).ToArray();
    Check(tables.A.Length==100&&tables.B.Length==1000,"fixed native table counts");
    string name=$"slot-{facts.Count:D3}.prefix";File.WriteAllBytes(Path.Combine(output,name),prefix);
    Check(before==Hash(File.ReadAllBytes(path)),"immutable original slot identity");
    facts.Add(new{path=Path.GetRelativePath(root,path).Replace('\\','/'),sha256=before,prefix=name,prefixSha256=Hash(prefix),
        primary=tables.A.Where(x=>x.Selected).ToArray(),secondary=tables.B.Where(x=>x.Selected).ToArray(),
        primaryFlags=tables.A.GroupBy(x=>x.Flag).ToDictionary(g=>g.Key.ToString(),g=>g.Count()),secondaryFlags=tables.B.GroupBy(x=>x.Flag).ToDictionary(g=>g.Key.ToString(),g=>g.Count()),
        ignoredNegativePrimary=tables.A.Count(x=>x.Flag==1&&x.Id<0),ignoredNegativeSecondary=tables.B.Count(x=>x.Flag==1&&x.Id<0)});
}
Check(facts.Count==331,"retained two-root numbered-slot corpus count");
WriteJson("result.json",new{status="PASS_SCOPED_METADATA_ONLY",checks,slots=facts.Count,synthetic,facts,
    scope="Numeric prefix/table metadata only; no resource resolution,protected text/CG/voice decoding,VM adoption,renderer or native callee execution. Unknown words retained,not named as padding. No graphics or resumed-gameplay acceptance."});
Console.WriteLine($"PASS763 metadata: {facts.Count}slots/{synthetic.Count}synthetic/{checks}checks; no assets resolved.");
