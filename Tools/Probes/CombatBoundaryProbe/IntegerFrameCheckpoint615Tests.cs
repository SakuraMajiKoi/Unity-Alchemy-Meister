using System.Text.Json;
using Kamidori.Scripting;

internal static class IntegerFrameCheckpoint615Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("IntegerFrame615: "+name);}
        var limits=new Sys4IntegerFrameCheckpoint.Limits(256,32,32,8);
        Sys4IntegerFrameCheckpoint.Frame Fresh()=>new(new(),new(),new(),new(),new());
        byte[] Encode(Sys4IntegerFrameCheckpoint.Frame frame,Sys4IntegerFrameCheckpoint.Limits? cap=null)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);Sys4IntegerFrameCheckpoint.Write(w,frame,cap??limits);return s.ToArray();}
        Sys4IntegerFrameCheckpoint.Frame Decode(byte[] bytes,Sys4IntegerFrameCheckpoint.Limits? cap=null)
        {using var s=new MemoryStream(bytes);using var r=new BinaryReader(s);var f=Sys4IntegerFrameCheckpoint.Read(r,cap??limits);Check(s.Position==s.Length,"exact complete packet extent");return f;}
        void Reject(byte[] bytes,string name,Sys4IntegerFrameCheckpoint.Limits? cap=null)
        {var yes=false;try{Decode(bytes,cap);}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){yes=true;}Check(yes,name);}
        void Refuse(Sys4IntegerFrameCheckpoint.Frame frame,Sys4IntegerFrameCheckpoint.Limits cap,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var yes=false;try{Sys4IntegerFrameCheckpoint.Write(w,frame,cap);}catch(InvalidOperationException){yes=true;}Check(yes&&s.Length==0,name);}
        var empty=Encode(Fresh());Check(empty.Length==1073&&empty.AsSpan(0,5).SequenceEqual(new byte[]{75,73,70,49,1}),"independent empty fixed extent and magic/version");
        var blank=Decode(empty);Check(blank.Global.Count==0&&blank.Local.Count==0&&blank.Returns.Count==0,"fresh empty owners");
        var f=Fresh();var expected=new Dictionary<uint,int>();
        foreach(var pair in new[]{(7u,0),(0x1000000u,-7),(1u,int.MinValue),(uint.MaxValue,int.MaxValue),(200u,42)})
        {f.Global[pair.Item1]=pair.Item2;expected[pair.Item1]=pair.Item2;}
        f.Global[7]=expected[7]=99;f.Global[7]=expected[7]=0;f.Local[7]=-9;f.Local[3]=0;
        // Raw absent storage is preserved too; never infer it from dictionary enumeration.
        f.Global.NativeValues[8]=unchecked((int)0x89abcdef);f.Global.NativePresence[1]=255;
        f.GlobalPointers[1]=new Sys4IntegerAddress(true,7);f.GlobalPointers[7]=new Sys4IntegerAddress(false,7);
        f.GlobalPointers[uint.MaxValue]=new Sys4IntegerAddress(true,uint.MaxValue);f.GlobalPointers[4096]=new Sys4IntegerAddress(false,3);
        f.LocalPointers[0]=new Sys4IntegerAddress(true,0x1000000);
        f.LocalPointers.NativeEntries[2]=new Sys4IntegerPointers.Entry{Present=0,Global=0xabcdef12,Index=uint.MaxValue};
        f.GlobalPointers.NativeEntries[1].Global=uint.MaxValue; // raw nonzero boolean semantics, not normalized
        for(var n=0;n<256;n++)f.Returns.NativeItems[n]=unchecked((int)(0x81234567u+(uint)n*37));f.Returns.ApplyNativeCount(2);
        var bytes=Encode(f);var restored=Decode(bytes);
        Check(!ReferenceEquals(f.Global,restored.Global)&&!ReferenceEquals(f.Local,restored.Local)&&!ReferenceEquals(f.GlobalPointers,restored.GlobalPointers)&&!ReferenceEquals(f.Returns,restored.Returns),"fresh container identities");
        Check(restored.Global.SequenceEqual(expected)&&restored.Local.SequenceEqual(f.Local),"values, present zero and first insertion order retained");
        Check(!restored.Global.TryGetValue(8,out var rawAbsent)&&rawAbsent==unchecked((int)0x89abcdef)&&restored.Global.ValueOrZero(8)==rawAbsent,"absent raw value and presence remain distinct");
        Check(restored.Global.TryGetValue(7,out var zero)&&zero==0,"explicit zero retained");
        Check(restored.Global.NativeValues.SequenceEqual(f.Global.NativeValues)&&restored.Global.NativePresence.SequenceEqual(f.Global.NativePresence),"exact native cell capacity/values/presence");
        Check(restored.GlobalPointers.NativeEntries.SequenceEqual(f.GlobalPointers.NativeEntries)&&restored.LocalPointers.NativeEntries.SequenceEqual(f.LocalPointers.NativeEntries),"exact pointer capacity and absent raw tails");
        foreach(var key in new uint[]{1,7,4096,uint.MaxValue})
        {Check(restored.GlobalPointers.TryGetValue(key,out var a)&&f.GlobalPointers.TryGetValue(key,out var b)&&a.IsGlobal==b.IsGlobal&&a.Index==b.Index,"dense/sparse pointer unsigned tag/target");}
        Check(restored.GlobalPointers.TryGetValue(1,out var alias)&&restored.Global[alias.Index]==0&&restored.GlobalPointers.TryGetValue(7,out alias)&&!alias.IsGlobal&&restored.Local[alias.Index]==-9,"global/local pointers bind paired fresh cells");
        Check(restored.Returns.Count==2&&restored.Returns.NativeItems.SequenceEqual(f.Returns.NativeItems),"all256 stack words and current depth retained");
        Check(Encode(restored).SequenceEqual(bytes),"deterministic whole packet round trip");
        restored.Global.FillRange(uint.MaxValue,2,123);restored.Global[7]=11;
        Check(f.Global[7]==0&&f.Global[uint.MaxValue]==int.MaxValue&&!f.Global.TryGetValue(0,out _),"new mutations cannot affect old owners");
        Check(restored.Global[uint.MaxValue]==123&&restored.Global[0]==123,"uint wrapped fill continuation");
        for(var depth=0;depth<=256;depth++)
        {
            f.Returns.ApplyNativeCount(depth);var s=Decode(Encode(f)).Returns;
            Check(s.Count==depth&&s.NativeItems.SequenceEqual(f.Returns.NativeItems),"every stack depth and stale tail");
            if(depth>0)Check(s.Pop()==f.Returns.NativeItems[depth-1]&&s.Count==depth-1,"restored stack pop exact");
            else{s.Push(-42);Check(s.Pop()==-42&&s.Count==0,"empty stack push/pop continuation");}
        }
        f.Returns.ApplyNativeCount(2);
        Refuse(f,new(128,32,32,8),"dense capacity budget before output");Refuse(f,new(256,4,32,8),"cell key budget before output");
        Refuse(f,new(256,32,4,8),"pointer dense capacity before output");Refuse(f,new(256,32,32,1),"pointer sparse count before output");
        Refuse(new(f.Global,f.Global,new(),new(),new()),limits,"global/local graph alias requires parent format");
        Refuse(new(new(),new(),f.GlobalPointers,f.GlobalPointers,new()),limits,"pointer owner alias requires parent format");
        var unsynced=Fresh();unsynced.Global[1]=1;unsynced.Global.NativePresence[2]=1;Refuse(unsynced,limits,"unflushed native insertion rejected before bytes");
        for(var n=0;n<bytes.Length;n++)Reject(bytes.AsSpan(0,n).ToArray(),"every truncated byte");
        byte[] Patch(byte[] original,int offset,int value){var b=(byte[])original.Clone();BitConverter.GetBytes(value).CopyTo(b,offset);return b;}
        Reject(Patch(empty,5,-1),"negative dense capacity");Reject(Patch(empty,5,int.MaxValue),"dense capacity bounded before allocation");
        Reject(Patch(empty,9,int.MaxValue),"sparse cell count bounded");Reject(Patch(empty,13,int.MaxValue),"insertion key count bounded");
        Reject(Patch(empty,29,int.MaxValue),"pointer capacity bounded before allocation");Reject(Patch(empty,33,int.MaxValue),"pointer sparse count bounded");
        Reject(Patch(empty,45,-1),"negative return depth");Reject(Patch(empty,45,257),"over-capacity return depth");
        var wrong=(byte[])empty.Clone();wrong[4]=2;Reject(wrong,"unsupported packet version");
        Reject(bytes,"read dense budget",new(128,32,32,8));Reject(bytes,"read cell count budget",new(256,4,32,8));
        Reject(bytes,"read pointer capacity budget",new(256,32,4,8));Reject(bytes,"read sparse pointer budget",new(256,32,32,1));
        // Single-cell fixture gives independent offsets for duplicate/absent keys.
        var one=Fresh();one.Global[0]=3;var oneBytes=Encode(one);
        Check(BitConverter.ToInt32(oneBytes,5)==64&&oneBytes[265]==1&&BitConverter.ToUInt32(oneBytes,337)==0,"fixed dense/presence/key offsets");
        Reject(Patch(oneBytes,337,1),"insertion key without presence");
        var two=Fresh();two.Global[0]=1;two.Global[1]=2;var twoBytes=Encode(two);Reject(Patch(twoBytes,341,0),"duplicate insertion key");
        var high=Fresh();high.Global[uint.MaxValue]=7;var hb=Encode(high);Reject(Patch(hb,13,1),"sparse cell key cannot enter dense range");
        var pointer=Fresh();pointer.GlobalPointers[4096]=new(true,1);var pb=Encode(pointer);var bad=(byte[])pb.Clone();bad[41]=2;Reject(bad,"strict sparse pointer boolean");
        File.WriteAllText(Path.Combine(output,"integer-frame-checkpoint615.json"),JsonSerializer.Serialize(new{status="PASS",checks,packetBytes=bytes.Length,
            scope="Owned integer container raw storage/capacity/presence/order/uint pointers/all256stack words. Fresh owners, budgets, parse failures and managed continuation only. No active VM/context alias graph, execution PC, native kernel/physical/clock/audio/Unity/save activation or acceptance."}));
        Console.WriteLine($"PASS {checks} integer-frame component checks");
    }
}
