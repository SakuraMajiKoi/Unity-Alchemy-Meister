using System.Text.Json;
using Kamidori.Scripting;
internal static class EraseSpan866Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Erase866: "+why);}
        var keys=new[]{int.MinValue,-2,-1,0,1,2,13,int.MaxValue};
        foreach(var pair in new[]{(0,0),(0,1),(0,2),(0,-1),(int.MaxValue,2),(int.MinValue,-1),(int.MinValue,int.MaxValue),(2,-1)})
        {
            var manager=new Sys4NativeGraphicsWaitState();var records=new Sys4NativeRecordRegistry(manager);var words=new uint[185];for(int n=0;n<words.Length;n++)words[n]=unchecked(0x87654321u+(uint)n);words[0]=1;words[1]=3;
            foreach(int key in keys)records.AddRetainedForSetup(key,words);
            int end=unchecked(pair.Item1+pair.Item2);var expected=keys.Where(k=>!(pair.Item1<=k&&k<end)).ToArray();
            records.EraseRangeForOwner(pair.Item1,pair.Item2);
            Check(records.Count==expected.Length,"native signed half-open endpoint membership");
            for(int n=0;n<expected.Length;n++){Check(records.IdAt(n)==expected[n],"ordered sparse keys");var actual=new uint[185];records.RequireExisting(expected[n]).CopyWordsTo(actual);Check(actual.SequenceEqual(words),"all retained words unchanged outside range");}
            Check(manager.DirtyB574==(expected.Length==keys.Length?0:1),"dirty only on actual removal");
        }
        {
            var manager=new Sys4NativeGraphicsWaitState();var records=new Sys4NativeRecordRegistry(manager);records.EnsureForCommand(0);
            records.EraseRangeForCommand(0,0);Check(records.Count==0,"1F7 wrapper still erases one key for zero count");
            records.EnsureForCommand(0);records.EnsureForCommand(1);var sources=records.Surfaces;sources.InitializeFreshNativeOwnership();sources.InitializeFreshNativeDescriptors();
            var layouts=new Sys4NativeAdvLayouts(sources,1,1f,1f,new Sys4NativeReadTextDb());layouts.InitializeFreshBlockOwnership();
            layouts.ResetPristineBlock(1,0,0x80000000u,records);Check(records.Count==2&&records.IdAt(0)==0,"actual empty ADV reset preserves existing record0");
            layouts.SetGlyphRange(1,0,1);layouts.ResetPristineBlock(1,0,0x80000000u,records);Check(records.Count==1&&records.IdAt(0)==1,"actual nonempty ADV range erases only addressed record");
        }
        File.WriteAllText(Path.Combine(output,"erase866.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_RANGE_VS_OPCODE_AND_ADV_RESET",checks,scope="Native4843C0 signed counted-span model,4202A0single-key zero-count distinction,and actual empty/nonempty fresh ADVreset. Pure synthetic records;not Unity/native execution/persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS866 native span/opcode distinction and ADV reset: "+checks+" checks");
    }
}
