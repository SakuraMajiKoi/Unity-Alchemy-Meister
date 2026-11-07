using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

if(args.Length!=2)throw new ArgumentException("Frozen768B DLL and fresh isolated output required.");
var binary=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);Directory.CreateDirectory(output);
try
{
    const string expected="3aa84fa515005a64cf1cb5429033318a5119b8eacc9883a398a0bfea7c1b88fb";
    string Hash()=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(binary))).ToLowerInvariant();
    if(Hash()!=expected)throw new InvalidDataException("Frozen768B dependency identity mismatch.");
    var assembly=Assembly.LoadFile(binary);const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    var type=assembly.GetType("Kamidori.Scripting.Sys4NativeScriptLoadGuard",true)!;
    var constructor=type.GetConstructor(flags,null,new[]{typeof(uint),typeof(uint),typeof(Func<int>)},null)!;
    var checkMethod=type.GetMethod("Check",flags)!;int checks=0,cases=0,callbacks=0;
    void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    uint RotateBits(uint value)
    {
        var bits=Convert.ToString(value,2).PadLeft(32,'0');return Convert.ToUInt32(bits[11..]+bits[..11],2);
    }
    foreach(uint encoded in new uint[]{0,1,0x80000000,0xffffffff,0x12345678})
    foreach(uint key in new uint[]{0,1,0x80000000,0xffffffff,RotateBits(encoded)}.Distinct())
    foreach(var callback in new (bool Present,int Value)[]{(false,0),(true,0),(true,1),(true,-1),(true,int.MinValue)})
    {
        int calls=0;Func<int>? read=callback.Present?()=>{calls++;callbacks++;return callback.Value;}:null;
        var guard=constructor.Invoke(new object?[]{key,encoded,read});
        // Independent bit-string specification established by pinned4165C0,
        // also repeated inline in accepted41A0B0. No native DLL API is called.
        bool expectedValid=!(callback.Present&&callback.Value!=0)&&key!=0&&RotateBits(encoded)==key;
        Check((bool)checkMethod.Invoke(guard,null)! == expectedValid,"Managed frozen guard agrees with pinned stable-field contract");
        Check(calls==(callback.Present?1:0),"Callback executes once even when the key is invalid");
        Check((bool)checkMethod.Invoke(guard,null)! == expectedValid,"Repeated checks retain immutable validation fields");
        Check(calls==(callback.Present?2:0),"Repeated checks query callback again; no cached success");cases++;
    }
    Check(Hash()==expected,"Frozen dependency unchanged");
    var result=new{status="PASS_SCOPED_EXISTING_MANAGED_STARTUP_GUARD",checks,cases,callbacks,assemblySha256=expected,
        scope="Existing frozen768B guard only, synthetic callback results, independently bit-string-derived specification from pinned4165C0/41A0B0. No original/module/API invocation, constructor/random draw, native mutable-field callback side effect, thread/lifetime/unwind/caller integration, load adoption or resumed-gameplay acceptance. R17 remains unfinished."};
    using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew))JsonSerializer.Serialize(f,result,new JsonSerializerOptions{WriteIndented=true});
    Console.WriteLine(JsonSerializer.Serialize(result));
}
catch(Exception error)
{
    using(var f=new FileStream(Path.Combine(output,"failure.json"),FileMode.CreateNew))JsonSerializer.Serialize(f,new{status="FAIL",raw=error.ToString()},new JsonSerializerOptions{WriteIndented=true});
    Console.Error.WriteLine(error);return 1;
}
return 0;
