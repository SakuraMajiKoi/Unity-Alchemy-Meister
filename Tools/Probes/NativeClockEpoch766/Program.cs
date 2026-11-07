using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;

if(args.Length!=2)throw new ArgumentException("Frozen764 headless DLL and fresh isolated output directory required.");
var binary=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);
Directory.CreateDirectory(output);
try
{
    const string expected="d13b2fd5a050359f4cb12ea9535f8b9b3d12be58af00c012db0eae28a94f2724";
    string Hash()=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(binary))).ToLowerInvariant();
    if(Hash()!=expected)throw new InvalidDataException("Frozen764 headless assembly pin mismatch.");
    var assembly=Assembly.LoadFile(binary);const BindingFlags flags=BindingFlags.Static|BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    var journalType=assembly.GetType("Kamidori.Runtime.WorkspaceHostClockJournal",true)!;
    var purposeType=journalType.GetNestedType("Purpose",BindingFlags.NonPublic)!;
    object Call(object instance,string name,params object?[] parameters)=>instance.GetType().GetMethods(flags)
        .Single(method=>method.Name==name&&method.GetParameters().Length==parameters.Length)
        .Invoke(instance,parameters)!;
    object Property(object instance,string name)=>instance.GetType().GetProperty(name,flags)!.GetValue(instance)!;
    int checks=0,cases=0;
    void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException(why);}
    foreach(var pair in new (uint Origin,uint Next)[]{(1999,2000),(999,1000),(1001,1999),(uint.MaxValue-5,3)})
    foreach(ulong virtualOrigin in new[]{0UL,999UL,136531UL})
    {
        uint physical=pair.Origin;int calls=0;
        Func<uint> sample=()=>{calls++;return physical;};Action<uint> sleep=_=>throw new InvalidOperationException("Unexpected sleep");
        var tuple=journalType.GetMethod("Record",flags)!.Invoke(null,new object?[]{0,virtualOrigin,sample,sleep,null,null,null,null})!;
        var journal=tuple.GetType().GetField("Item1")!.GetValue(tuple)!;var clock=tuple.GetType().GetField("Item2")!.GetValue(tuple)!;
        physical=pair.Next;var manager=Enum.Parse(purposeType,"Manager");
        uint normalized=(uint)Call(clock,"Observe",0,manager);
        ulong elapsed=unchecked(pair.Next-pair.Origin);
        Check(normalized==unchecked((uint)(virtualOrigin+elapsed)),"Existing journal returns virtual time");
        Check((uint)Property(clock,"NativeSample")==pair.Next,"Raw last observation remains separately available");
        Check(calls==2,"One anchor plus one actual observation");
        if(pair.Origin==1999&&virtualOrigin==0)Check(pair.Next/1000==2&&normalized/1000==0,"Real compiled-code counterexample to virtual seconds as native epoch");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))Call(journal,"Write",writer,0);
        bytes.Position=0;object restored;
        using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))restored=journalType.GetMethod("Read",flags)!.Invoke(null,new object[]{reader,0})!;
        var replay=Call(restored,"Replay");Check((uint)Call(replay,"Observe",0,manager)==normalized,"Serialized normalized replay matches");
        Check((uint)Property(replay,"NativeSample")==pair.Next,"Serialized replay retains raw DWORD independently of normalized time");
        Call(replay,"RequireConsumed");Check(calls==2,"Replay does not sample host");cases++;
    }
    Check(Hash()==expected,"Frozen dependency unchanged");
    var result=new{status="PASS_SCOPED_EXISTING_RAW_VIRTUAL_CLOCK_DISTINCTION",checks,cases,assemblySha256=expected,scope="Actual frozen764 managed journal arithmetic/serialization/replay only. Synthetic raw clocks, no native host sampling, device or gameplay. Existing NativeSample retains raw observation, but no Data-specific recorded operation/provenance/lifecycle binding is proved. R15 remains unfinished."};
    using(var stream=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew))JsonSerializer.Serialize(stream,result,new JsonSerializerOptions{WriteIndented=true});
    Console.WriteLine(JsonSerializer.Serialize(result));
}
catch(Exception error)
{
    using(var stream=new FileStream(Path.Combine(output,"failure.json"),FileMode.CreateNew))JsonSerializer.Serialize(stream,new{status="FAIL",raw=error.ToString()},new JsonSerializerOptions{WriteIndented=true});
    Console.Error.WriteLine(error);return 1;
}
return 0;
