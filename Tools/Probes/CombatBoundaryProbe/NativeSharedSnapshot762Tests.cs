using Kamidori.Scripting;
using System.Text.Json;

internal static class NativeSharedSnapshot762Tests
{
    internal static void Run(string output)
    {
        int checks=0;
        void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("Shared762: "+why);}
        void Refuse(Action action,string why)
        {try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        var integers=new Dictionary<uint,int>{{0,0},{uint.MaxValue,int.MinValue}};
        var strings=new Dictionary<uint,string>{{2,"synthetic762"},{uint.MaxValue,""}};
        int logical=integers.Count*8+strings.Count*4+strings.Values.Sum(s=>s.Length*2);
        var snapshot=Sys4NativeSharedSnapshot762.Capture(integers,strings,logical);
        Check(snapshot.IntegerCount==2&&snapshot.StringCount==2&&snapshot.Matches(integers,strings),"complete opaque initial maps");
        Refuse(()=>Sys4NativeSharedSnapshot762.Capture(integers,strings,logical-1),"logical byte budget includes strings");
        Refuse(()=>Sys4NativeSharedSnapshot762.Capture(integers,strings,-1),"negative host budget");
        var targetIntegers=new Dictionary<uint,int>();var targetStrings=new Dictionary<uint,string>();
        snapshot.CopyToFresh(targetIntegers,targetStrings);
        Check(targetIntegers[0]==0&&targetIntegers[uint.MaxValue]==int.MinValue&&targetStrings[2]=="synthetic762"&&targetStrings[uint.MaxValue]=="","zero/unsigned address/signed bits/string values retained");
        integers[0]=99;strings[2]="changed source";
        Check(!snapshot.Matches(integers,strings)&&targetIntegers[0]==0&&targetStrings[2]=="synthetic762","input mutation cannot alter snapshot or candidate maps");
        targetIntegers[0]=71;targetStrings[2]="changed target";
        var secondIntegers=new Dictionary<uint,int>();var secondStrings=new Dictionary<uint,string>();snapshot.CopyToFresh(secondIntegers,secondStrings);
        Check(secondIntegers[0]==0&&secondStrings[2]=="synthetic762","independent candidate mutation does not alter retained packet");
        Refuse(()=>snapshot.CopyToFresh(secondIntegers,new Dictionary<uint,string>()),"nonempty integer destination");
        Refuse(()=>snapshot.CopyToFresh(new Dictionary<uint,int>(),secondStrings),"nonempty string destination");
        Check(secondIntegers.Count==2&&secondStrings.Count==2,"preflight refusal leaves prior candidate maps intact");
        var empty=Sys4NativeSharedSnapshot762.Capture(new Dictionary<uint,int>(),new Dictionary<uint,string>(),0);
        Check(empty.IntegerCount==0&&empty.StringCount==0,"empty logical payload budget");
        Refuse(()=>Sys4NativeSharedSnapshot762.Capture(new Dictionary<uint,int>(),new Dictionary<uint,string>{{0,null!}},64),"invalid null string is not normalized");
        Refuse(()=>new Sys4Vm().BindNativeSavedShared762(snapshot),"ordinary VM cannot import private restore packet");
        File.WriteAllText(Path.Combine(output,"shared762.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,
            scope="Observed canonical shared-map packet logical budgets,copy isolation,zero/signed/unsigned/string retention and fresh private-candidate admission. No native preservation,profile-file precedence/read-text/B7/adoption/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS shared762: {checks} checks; canonical map snapshot isolation, no adoption.");
    }
}
