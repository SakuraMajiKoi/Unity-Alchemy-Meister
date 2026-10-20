using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Editor;

if(args.Length != 1) throw new ArgumentException("Fresh result directory required");
var output = Path.GetFullPath(args[0]);
if(!Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any()) throw new InvalidOperationException("Existing empty artifact directory required");
var checks = 0; var cases = 0;
void Check(bool ok, string name) { checks++; if(!ok) throw new InvalidOperationException(name); }
void Verify(byte[] bytes, string name)
{
    cases++;
    var before = (byte[])bytes.Clone();
    var expected = SHA256.HashData(bytes);
    var digest = CanonicalCaptureFrameHash.ComputeSha256(bytes);
    Check(digest.SequenceEqual(expected), name + " digest differs from .NET oracle");
    Check(bytes.SequenceEqual(before), name + " input mutated");
    Check(digest.Length == 32 && !ReferenceEquals(bytes, digest), name + " output ownership");
    var again = CanonicalCaptureFrameHash.ComputeSha256(bytes);
    Check(again.SequenceEqual(digest) && !ReferenceEquals(again, digest), name + " repeated call aliases or differs");
}
Verify(Array.Empty<byte>(), "empty");
Verify(Encoding.ASCII.GetBytes("abc"), "abc");
foreach(var length in new[]{1,2,31,32,55,56,63,64,65,127,128,129,1024,4096,2359296})
foreach(var pattern in new[]{0,1,2,3})
{
    var bytes = new byte[length];
    for(int i=0;i<length;i++) bytes[i] = pattern switch { 0 => (byte)0, 1 => (byte)255, 2 => unchecked((byte)(i*37+(i>>10))), _ => unchecked((byte)(i*i+13*i+71)) };
    Verify(bytes, $"length{length}/pattern{pattern}");
}
var rejected = false;
try { CanonicalCaptureFrameHash.ComputeSha256(null); } catch(ArgumentNullException) { rejected = true; }
Check(rejected,"null input rejected before provider open");
var result = new { status="PASS", cases, checks, scope="Owned Windows public CNG SHA256 versus .NET8 oracle; exact linked editor helper, input/output ownership; no Unity cost, game/raster/native/frame acceptance",
    helperSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"helper-source.cs")))).ToLowerInvariant() };
using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write)) JsonSerializer.Serialize(f,result,new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine($"PASS {cases} hash cases / {checks} checks");
