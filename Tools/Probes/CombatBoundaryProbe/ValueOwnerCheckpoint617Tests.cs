using System.Collections;
using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;

internal static class ValueOwnerCheckpoint617Tests
{
    private sealed class CallbackStream : MemoryStream
    {
        internal Action? Callback;
        private void Before(){var cb=Callback;Callback=null;cb?.Invoke();}
        public override void Write(byte[] b,int offset,int count){Before();base.Write(b,offset,count);}
        public override void Write(ReadOnlySpan<byte> b){Before();var owned=b.ToArray();base.Write(owned,0,owned.Length);}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("ValueOwner617: "+name);}
        var integer=new Sys4IntegerFrameCheckpoint.Limits(256,32,32,8);
        Sys4ValueOwnerCheckpoint.Limits Limits(int entries=16,int units=128,int total=256)=>new(integer,8,8,entries,units,total);
        var limits=Limits();
        byte[] Capture(Sys4Vm vm,Sys4ValueOwnerCheckpoint.Limits? cap=null)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);vm.WriteValueOwnerCheckpoint(w,cap??limits);return s.ToArray();}
        byte[] Encode(Sys4ValueOwnerCheckpoint.Graph graph)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);Sys4ValueOwnerCheckpoint.Write(w,graph,limits);return s.ToArray();}
        Sys4ValueOwnerCheckpoint.Graph Decode(byte[] b,Sys4ValueOwnerCheckpoint.Limits? cap=null)
        {using var s=new MemoryStream(b);using var r=new BinaryReader(s);var g=Sys4ValueOwnerCheckpoint.Read(r,cap??limits);Check(s.Position==s.Length,"exact enclosing value graph extent");return g;}
        void Reject(byte[] b,string name,Sys4ValueOwnerCheckpoint.Limits? cap=null)
        {var yes=false;try{Decode(b,cap);}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){yes=true;}Check(yes,name);}
        void Refuse(Sys4Vm vm,Sys4ValueOwnerCheckpoint.Limits cap,string name)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var yes=false;try{vm.WriteValueOwnerCheckpoint(w,cap);}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){yes=true;}Check(yes&&s.Length==0,name);}
        object Field(Sys4Vm vm,string name)=>typeof(Sys4Vm).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(vm)!;
        var raw=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);raw[0x20]=0x1c;var header=Sys4Header.Parse(raw);
        Sys4Script Script(params (uint Op,Sys4Argument[] Args)[] items)
        {var at=60;var ins=new List<Sys4Instruction>();foreach(var item in items){ins.Add(new(at,item.Op,"owned metadata",item.Args));at+=4+item.Args.Length*8;}return new(header,ins,at);}
        var vm=new Sys4Vm{UseNativeIntegerKernel=false};var empty=Capture(vm);
        Check(empty.Length==1187&&empty.AsSpan(0,5).SequenceEqual(new byte[]{75,86,71,49,1})&&empty.AsSpan(5,5).SequenceEqual(new byte[]{75,73,71,49,1}),"fixed empty extent and nested format versions");
        var blank=Decode(empty);Check(blank.Floats.Length==2&&blank.Strings.Length==2&&blank.Pointers.Length==2&&blank.Callers.Length==0,"constructor value owners paired with embedded integer graph");
        var root=Script((3,new[]{new Sys4Argument(0,1001)}),(2,Array.Empty<Sys4Argument>()));var child=Script((2,Array.Empty<Sys4Argument>()));
        vm.StartRootScript(root,"OWNED-ROOT.BIN");vm.ExternalScriptResolver=id=>new(id,"OWNED-CHILD.BIN",child);
        var floatBits=new[]{(7u,unchecked((int)0x80000000)),(1u,0x7fa12345),(uint.MaxValue,unchecked((int)0xff800000)),(2u,0x7fc54321)};
        foreach(var (key,bits) in floatBits)vm.SetGlobalFloat(key,BitConverter.Int32BitsToSingle(bits));
        vm.SetGlobalFloat(7,BitConverter.Int32BitsToSingle(unchecked((int)0x80000000)));
        const string unusual="A\0\ud800B\udc00";vm.SetGlobalString(7,unusual);vm.SetGlobalString(uint.MaxValue,null!);vm.SetGlobalString(0,"");
        vm.SetGlobalStringPointer(1,7);vm.SetGlobalStringPointer(uint.MaxValue,uint.MaxValue);
        vm.SetLocalFloat(7,123);vm.SetLocalString(7,"root");vm.SetLocalStringPointer(1,7);vm.SetGlobalInteger(7,101);vm.SetLocalInteger(7,11);
        vm.StepFrame(1);vm.SetLocalInteger(7,22);vm.SetLocalFloat(7,BitConverter.Int32BitsToSingle(unchecked((int)0xffc01234)));vm.SetLocalString(7,"child\0\udfff");vm.SetLocalStringPointer(1,7);
        var ctxType=typeof(Sys4Vm).GetNestedType("Sys4NativeContext",BindingFlags.NonPublic)!;
        var ctx=Activator.CreateInstance(ctxType,new object[]{new Sys4ResolvedScript(42,"OWNED-CONTEXT.BIN",child)})!;
        foreach(var (property,field) in new[]{("LocalIntegers","_localIntegers"),("LocalIntegerPointers","_localIntegerPointers"),("ReturnStack","_returnStack"),("LocalFloats","_localFloats"),("LocalStrings","_localStrings"),("LocalStringPointers","_localStringPointers")})
            ctxType.GetProperty(property)!.SetValue(ctx,Field(vm,field));
        ((IDictionary)Field(vm,"_nativeContexts")).Add(42,ctx);typeof(Sys4Vm).GetField("_activeNativeContextId",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(vm,42);
        var top=((IEnumerable)Field(vm,"_externalFrames")).Cast<object>().First();
        var callerContext=Activator.CreateInstance(ctxType,new object[]{new Sys4ResolvedScript(42,"OWNED-CALLER-CONTEXT.BIN",root)})!;
        foreach(var property in new[]{"LocalIntegers","LocalIntegerPointers","ReturnStack","LocalFloats","LocalStrings","LocalStringPointers"})
            ctxType.GetProperty(property)!.SetValue(callerContext,top.GetType().GetProperty(property)!.GetValue(top));
        ((IDictionary)Field(vm,"_nativeContexts")).Add(-7,callerContext);
        var bytes=Capture(vm);var graph=Decode(bytes);var g=graph.Global;var a=graph.Active;var c=graph.Contexts[1].Value;
        Check(graph.Callers.Length==1&&graph.Contexts.Select(x=>x.Key).SequenceEqual(new[]{-7,42})&&graph.Integer.ActiveNativeContext==42,"paired integer/value caller and signed-sorted context identities");
        Check(graph.Floats.Length==3&&graph.Strings.Length==3&&graph.Pointers.Length==3,"unique global/active/suspended value owners");
        Check(a.Floats==c.Floats&&a.Strings==c.Strings&&a.Pointers==c.Pointers,"retained-context aliases select exact active value banks");
        var callerRole=graph.Callers[0];var callerAlias=graph.Contexts[0].Value;
        Check(callerRole.Floats==callerAlias.Floats&&callerRole.Strings==callerAlias.Strings&&callerRole.Pointers==callerAlias.Pointers,"suspended caller and separate retained context share exact value banks");
        Check(graph.Floats[g.Floats].Select(p=>(p.Key,BitConverter.SingleToInt32Bits(p.Value))).SequenceEqual(floatBits),"raw IEEE NaN payloads/infinity/sign-zero and observed key order");
        Check(graph.Strings[g.Strings].Keys.SequenceEqual(new[]{7u,uint.MaxValue,0u})&&graph.Strings[g.Strings][7].ToCharArray().SequenceEqual(unusual.ToCharArray()),"UTF16 exact code units including NUL/lone surrogates, observed key order");
        Check(graph.Strings[g.Strings].TryGetValue(uint.MaxValue,out var nullValue)&&nullValue==null&&graph.Strings[g.Strings][0]==""&&!graph.Strings[g.Strings].ContainsKey(8),"null, empty and absent strings remain distinct");
        Check(graph.Pointers[g.Pointers][1].IsGlobal&&graph.Pointers[g.Pointers][uint.MaxValue].Index==uint.MaxValue,"global string pointer tags and full uint target");
        var localPointer=graph.Pointers[a.Pointers][1];Check(!localPointer.IsGlobal&&graph.Strings[a.Strings][localPointer.Index]=="child\0\udfff","local pointer pairs with selected local bank");
        Check(graph.Strings[graph.Callers[0].Strings][7]=="root"&&graph.Floats[graph.Callers[0].Floats][7]==123&&graph.Integer.Cells[graph.Integer.Callers[0].Cells][7]==11,"suspended caller scalar banks stay paired with its integer role");
        Check(Encode(graph).SequenceEqual(bytes),"complete value+integer packet deterministic round trip");
        graph.Strings[a.Strings][7]="copy";graph.Floats[a.Floats][7]=7;
        Check(graph.Strings[c.Strings][7]=="copy"&&vm.TryGetLocalString(7,out var original)&&original=="child\0\udfff"&&vm.TryGetLocalFloat(7,out var originalFloat)&&BitConverter.SingleToInt32Bits(originalFloat)==unchecked((int)0xffc01234),"fresh alias mutation never changes original VM banks");
        Refuse(vm,Limits(entries:2),"entry count budget before caller IO");Refuse(vm,Limits(units:4),"per-string codeunit budget before caller IO");Refuse(vm,Limits(total:8),"aggregate string budget before caller IO");
        Reject(bytes,"read entry count budget",Limits(entries:2));Reject(bytes,"read per-string budget",Limits(units:4));Reject(bytes,"read aggregate string budget",Limits(total:8));
        using(var cb=new CallbackStream())using(var w=new BinaryWriter(cb))
        {
            cb.Callback=()=>{vm.SetGlobalInteger(7,999);vm.SetGlobalFloat(7,9);vm.SetGlobalString(7,"changed");};
            vm.WriteValueOwnerCheckpoint(w,limits);var before=Decode(cb.ToArray());
            Check(cb.ToArray().SequenceEqual(bytes)&&before.Integer.Cells[before.Integer.GlobalCells][7]==101&&before.Strings[before.Global.Strings][7]==unusual&&vm.TryGetGlobalInteger(7,out var now)&&now==999,"integer and value graphs staged in one consistent pre-output capture");
        }
        var markerFailure=new IOException("Owned value writer failure");var retained=false;
        using(var cb=new CallbackStream{Callback=()=>throw markerFailure})using(var w=new BinaryWriter(cb))
        {try{vm.WriteValueOwnerCheckpoint(w,limits);}catch(IOException e){retained=ReferenceEquals(e,markerFailure);}}
        Check(retained&&Decode(Capture(vm)).Integer.Cells.Length==3,"writer failure preserves identity and releases shared marker");
        var observerFailure=new IOException("Owned value observer failure");var inside=0;
        vm.BeforeInstruction+=_=>{Refuse(vm,limits,"value capture refused during VM instruction callback");inside++;throw observerFailure;};
        retained=false;try{vm.StepFrame();}catch(IOException e){retained=ReferenceEquals(e,observerFailure);}
        Check(retained&&inside==1&&Decode(Capture(vm)).Contexts.Length==2,"execution failure releases shared value capture marker");
        for(var n=0;n<bytes.Length;n++)Reject(bytes.AsSpan(0,n).ToArray(),"every truncated combined graph byte");
        byte[] Patch(byte[] b,int at,int value){var copy=(byte[])b.Clone();BitConverter.GetBytes(value).CopyTo(copy,at);return copy;}
        Reject(Patch(empty,1119,int.MaxValue),"float table count budget");Reject(Patch(empty,1131,int.MaxValue),"string table count budget");Reject(Patch(empty,1143,int.MaxValue),"pointer table count budget");
        Reject(Patch(empty,1155,2),"global float owner reference");Reject(Patch(empty,1175,-1),"active pointer owner reference");
        var one=new Sys4Vm();one.SetGlobalString(0,"x");var oneBytes=Capture(one);
        Check(BitConverter.ToInt32(oneBytes,1143)==1&&BitConverter.ToUInt16(oneBytes,1147)=='x',"independent string length and UTF16 word offsets");
        Reject(Patch(oneBytes,1143,-2),"invalid negative nullable string length");Reject(Patch(oneBytes,1143,int.MaxValue),"string allocation bounded before chars");
        var duplicate=new Sys4Vm();duplicate.SetGlobalFloat(7,0);duplicate.SetGlobalFloat(8,1);Reject(Patch(Capture(duplicate),1135,7),"duplicate float key");
        var pointerVm=new Sys4Vm();pointerVm.SetGlobalStringPointer(0,uint.MaxValue);var pointerBytes=Capture(pointerVm);pointerBytes[1155]=2;Reject(pointerBytes,"strict string pointer global flag");
        Reject(Patch(bytes,bytes.Length-16,43),"integer/value native context mismatch");
        var wrong=(byte[])empty.Clone();wrong[4]=2;Reject(wrong,"unsupported value version");wrong=(byte[])empty.Clone();wrong[9]=2;Reject(wrong,"unsupported embedded integer version");
        var nullable=new Sys4Vm();nullable.SetGlobalString(0,null!);nullable.SetGlobalString(1,"");
        Check(Decode(Capture(nullable,Limits(units:0,total:0)),Limits(units:0,total:0)).Strings[0].Count==2,"null/empty consume zero codeunit budget");
        File.WriteAllText(Path.Combine(output,"value-owner-checkpoint617.json"),JsonSerializer.Serialize(new{status="PASS",checks,packetBytes=bytes.Length,
            scope="Owned combined integer/float/string/string-pointer graph, raw IEEE/UTF16/null/order/alias/role pairing, budgets/format/truncation and staged reentry checks. Explicit reflection retained-context fixture. No VM PC/control/preferences/RNG/producer/resource/restore/save/Unity/native acceptance; cross-runtime dictionary order unverified."}));
        Console.WriteLine($"PASS {checks} combined value-owner graph checks");
    }
}
