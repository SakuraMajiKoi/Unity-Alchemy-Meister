using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;

var output=Path.GetFullPath(args[0]);Directory.CreateDirectory(output);
var checks=new List<string>();var files=new List<object>();
void Check(string name,bool value){if(!value)throw new InvalidDataException("CHECK FAILED: "+name);checks.Add(name);}
void Refuse(string name,byte[] input)
{try{Sys4NativeSettings710.Read(input);}catch(InvalidDataException){checks.Add(name);return;}throw new InvalidDataException("Expected refusal: "+name);}
byte[] A(string value)=>Encoding.ASCII.GetBytes(value);
var s=Sys4NativeSettings710.Read(A("[ Test ]\r\n Key =  -17 \r\nkey=5\n"));
Check("native edge control-space trim",s.TryGet("Test"u8,"Key"u8,out var value)&&value.Span.SequenceEqual("-17"u8));
Check("case-sensitive keys",s.TryGet("Test"u8,"key"u8,out value)&&value.Span.SequenceEqual("5"u8));
Check("case-sensitive sections",!s.TryGet("test"u8,"Key"u8,out _));
Check("missing key",!s.TryGet("Test"u8,"missing"u8,out _));
var partial=Sys4NativeSettings710.Read(A("k=1\nlast=8"));
Check("EOF drops partial final line",partial.Entries.Length==1&&partial.DroppedFinalBytes==6);
var onlyPartial=Sys4NativeSettings710.Read(A("k=9"));Check("EOF drops first partial line",onlyPartial.Entries.Length==0&&onlyPartial.DroppedFinalBytes==3);
Check("empty file",Sys4NativeSettings710.Read(Array.Empty<byte>()).Entries.Length==0);
var exact=Sys4NativeSettings710.Read(A("k="+new string('7',253)));
Check("exact255-byte chunk without LF processes",exact.Entries.Length==1&&exact.ProcessedChunks==1&&exact.Entries[0].Value.Length==253&&exact.DroppedFinalBytes==0);
var two=Sys4NativeSettings710.Read(A("k="+new string('7',253)+"q=2\n"));
Check("255-byte native chunks retain independent continuation",two.Entries.Length==2&&two.ProcessedChunks==2&&two.TryGet(ReadOnlySpan<byte>.Empty,"q"u8,out value)&&value.Span.SequenceEqual("2"u8));
byte[] opaque={91,83,93,10,75,61,0x83,0x41,13,10};var raw=Sys4NativeSettings710.Read(opaque);
Check("opaque non-ASCII value retained",raw.Entries[0].Value.Span.SequenceEqual(new byte[]{0x83,0x41}));
opaque[6]=0;Check("settings snapshot ownership",raw.Entries[0].Value.Span[0]==0x83);
Check("empty value",Sys4NativeSettings710.Read(A("k=\r\n")).Entries[0].Value.Length==0);
Refuse("NUL admission",new byte[]{107,61,0,10});Refuse("quote admission",A("k=\"1\"\n"));Refuse("parenthesis admission",A("k=(1)\n"));
Refuse("duplicate key admission",A("k=1\nk=2\n"));Refuse("empty key admission",A(" =7\n"));Refuse("missing separator admission",A("key\n"));
Refuse("multiple separator admission",A("k=a=b\n"));Refuse("unclosed section admission",A("[S\n"));Refuse("section suffix admission",A("[S]tail\n"));
Refuse("section ambiguity admission",A("[S[S]\n"));Refuse("raw backslash key admission",A("k\\x=1\n"));
Refuse("non-ASCII key admission",new byte[]{0x83,0x41,61,49,10});Refuse("leading-space section admission",A(" [S]\n"));
foreach(string name in new[]{"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI","Original Save Games/神採りアルケミーマイスター/SYS4REG.INI"})
{
    byte[] bytes=File.ReadAllBytes(name);var parsed=Sys4NativeSettings710.Read(bytes);
    Check("authentic46settings "+name,parsed.Entries.Length==46&&parsed.ProcessedChunks==50&&parsed.DroppedFinalBytes==0);
    Check("authentic immutable "+name,File.ReadAllBytes(name).AsSpan().SequenceEqual(bytes));
    using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    foreach(var e in parsed.Entries){digest.AppendData(e.Section.Span);digest.AppendData(new byte[]{0});digest.AppendData(e.Key.Span);digest.AppendData(new byte[]{0});digest.AppendData(e.Value.Span);digest.AppendData(new byte[]{0});}
    files.Add(new{file=name,sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)),entries=parsed.Entries.Length,parsed.ProcessedChunks,parsed.DroppedFinalBytes,rawFieldsSha256=Convert.ToHexString(digest.GetHashAndReset())});
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_SETTINGS_SUBSET",checks=checks.Count,checksPassed=checks,files,scope="Native LF/chunk/EOF/extraction/trim/case-sensitive raw keys, admitted unquoted grammar only. Unknown/duplicate forms refuse conservatively; opaque values never decoded or applied. No configuration/session adoption or rendered loading."},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS settings checks={checks.Count} files={files.Count}; no application");
