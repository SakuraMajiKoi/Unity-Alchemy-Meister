using System.Collections;
using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;

internal static class IntegerOwnerCheckpoint616Tests
{
    private sealed class ReentryStream : MemoryStream
    {
        internal Action? FirstWrite;
        private void Before(){var a=FirstWrite;FirstWrite=null;a?.Invoke();}
        public override void Write(byte[] b,int offset,int count){Before();base.Write(b,offset,count);}
        public override void Write(ReadOnlySpan<byte> b){Before();base.Write(b);}
    }
    private sealed class MutatingStream : MemoryStream
    {
        internal Action? AfterPresence;
        private void WriteOwned(ReadOnlySpan<byte> b){var owned=b.ToArray();base.Write(owned,0,owned.Length);}
        public override void Write(byte[] b,int offset,int count)=>Write(b.AsSpan(offset,count));
        public override void Write(ReadOnlySpan<byte> b)
        {
            const int presenceEnd=333; // 5magic+4tables+4capacity+64*4values+64presence
            if(AfterPresence!=null&&Position<=presenceEnd&&Position+b.Length>=presenceEnd)
            {var take=presenceEnd-(int)Position;WriteOwned(b[..take]);var action=AfterPresence;AfterPresence=null;action();WriteOwned(b[take..]);}
            else WriteOwned(b);
        }
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("IntegerOwner616: "+name);}
        var limits=new Sys4IntegerFrameCheckpoint.Limits(256,32,32,8);
        byte[] Capture(Sys4Vm vm,int tables=16,int roles=8)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);vm.WriteIntegerOwnerCheckpoint(w,limits,tables,roles);return s.ToArray();}
        byte[] Encode(Sys4IntegerOwnerCheckpoint.Graph graph)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);Sys4IntegerOwnerCheckpoint.Write(w,graph,limits,16,8);return s.ToArray();}
        Sys4IntegerOwnerCheckpoint.Graph Decode(byte[] b)
        {using var s=new MemoryStream(b);using var r=new BinaryReader(s);var g=Sys4IntegerOwnerCheckpoint.Read(r,limits,16,8);Check(s.Position==s.Length,"exact graph extent");return g;}
        void Reject(byte[] b,string name)
        {var yes=false;try{Decode(b);}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){yes=true;}Check(yes,name);}
        void Refuse(Sys4Vm vm,string name,int tables=16,int roles=8)
        {using var s=new MemoryStream();using var w=new BinaryWriter(s);var yes=false;try{vm.WriteIntegerOwnerCheckpoint(w,limits,tables,roles);}catch(Exception e)when(e is InvalidOperationException or InvalidDataException){yes=true;}Check(yes&&s.Length==0,name);}
        object Field(Sys4Vm vm,string name)=>typeof(Sys4Vm).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(vm)!;
        var raw=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);raw[0x20]=0x1c;var header=Sys4Header.Parse(raw);
        Sys4Script Script(params (uint Op,Sys4Argument[] Args)[] items)
        {var at=60;var ins=new List<Sys4Instruction>();foreach(var item in items){ins.Add(new(at,item.Op,"owned numeric",item.Args));at+=4+item.Args.Length*8;}return new(header,ins,at);}
        var root=Script((3,new[]{new Sys4Argument(0,1001)}),(2,Array.Empty<Sys4Argument>()));
        var child=Script((3,new[]{new Sys4Argument(0,1002)}),(2,Array.Empty<Sys4Argument>()));
        var grandchild=Script((0x55,new[]{new Sys4Argument(3,7),new Sys4Argument(0,900)}),(2,Array.Empty<Sys4Argument>()));
        var vm=new Sys4Vm{UseNativeIntegerKernel=false};var empty=Capture(vm);
        Check(empty.Length==1114&&empty.AsSpan(0,5).SequenceEqual(new byte[]{75,73,71,49,1}),"fixed empty owner-graph layout");
        var blank=Decode(empty);Check(blank.Cells.Length==2&&blank.Pointers.Length==2&&blank.Returns.Length==1&&blank.Callers.Length==0&&blank.Contexts.Length==0&&blank.ActiveNativeContext==null,"constructor owner set, no inferred VM readiness");
        try{vm.StepFrame();}catch(InvalidOperationException){}
        Check(Capture(vm).SequenceEqual(empty),"execution marker balances unstarted exception");
        vm.ExternalScriptResolver=id=>new(id,"OWNED-"+id+".BIN",id==1001?child:grandchild);
        vm.StartRootScript(root,"OWNED-ROOT.BIN");vm.SetGlobalInteger(7,101);vm.SetLocalInteger(7,11);vm.SetGlobalIntegerPointer(1,7);
        vm.StepFrame(1);vm.SetLocalInteger(7,22);vm.StepFrame(1);vm.SetLocalInteger(7,33);
        var locals=(Sys4IntegerCells)Field(vm,"_localIntegers");var lp=(Sys4IntegerPointers)Field(vm,"_localIntegerPointers");var stack=(Sys4IntegerReturnStack)Field(vm,"_returnStack");
        lp[0]=new(false,7);stack.NativeItems[255]=-123;stack.Push(77);
        // Explicit owned reflection fixture for retained context aliases; this
        // is not native activation evidence or a production restore path.
        var contextType=typeof(Sys4Vm).GetNestedType("Sys4NativeContext",BindingFlags.NonPublic)!;
        object Context(Sys4IntegerCells c,Sys4IntegerPointers p,Sys4IntegerReturnStack s)
        {var ctx=Activator.CreateInstance(contextType,new object[]{new Sys4ResolvedScript(77,"OWNED-CONTEXT.BIN",grandchild)})!;
            contextType.GetProperty("LocalIntegers")!.SetValue(ctx,c);contextType.GetProperty("LocalIntegerPointers")!.SetValue(ctx,p);contextType.GetProperty("ReturnStack")!.SetValue(ctx,s);return ctx;}
        var external=(IEnumerable)Field(vm,"_externalFrames");var top=external.Cast<object>().First();var topType=top.GetType();
        var retainedCells=(Sys4IntegerCells)topType.GetProperty("LocalIntegers")!.GetValue(top)!;
        var retainedPointers=(Sys4IntegerPointers)topType.GetProperty("LocalIntegerPointers")!.GetValue(top)!;
        var retainedStack=(Sys4IntegerReturnStack)topType.GetProperty("ReturnStack")!.GetValue(top)!;
        var contexts=(IDictionary)Field(vm,"_nativeContexts");contexts.Add(88,Context(retainedCells,retainedPointers,retainedStack));contexts.Add(77,Context(locals,lp,stack));
        typeof(Sys4Vm).GetField("_activeNativeContextId",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(vm,77);
        var bytes=Capture(vm);var graph=Decode(bytes);
        Check(graph.Cells.Length==4&&graph.Pointers.Length==4&&graph.Returns.Length==3,"unique identities across all roles");
        Check(graph.Callers.Length==2&&graph.Cells[graph.Active.Cells][7]==33&&graph.Cells[graph.Callers[0].Cells][7]==22&&graph.Cells[graph.Callers[1].Cells][7]==11,"external callers retained top first");
        Check(graph.Cells[graph.GlobalCells][7]==101&&graph.Contexts.Select(x=>x.Key).SequenceEqual(new[]{77,88})&&graph.ActiveNativeContext==77,"global owner and signed sorted context labels");
        var active=graph.Active;var ctx77=graph.Contexts[0].Value;var ctx88=graph.Contexts[1].Value;
        Check(active.Cells==ctx77.Cells&&active.Pointers==ctx77.Pointers&&active.Returns==ctx77.Returns,"active retained-context aliases");
        Check(graph.Callers[0].Cells==ctx88.Cells&&graph.Callers[0].Pointers==ctx88.Pointers&&graph.Callers[0].Returns==ctx88.Returns,"suspended retained-context aliases");
        Check(graph.Returns[active.Returns].Count==1&&graph.Returns[active.Returns].NativeItems[255]==-123,"stack current depth plus stale tail");
        Check(Encode(graph).SequenceEqual(bytes),"deterministic complete graph bytes");
        graph.Cells[active.Cells][7]=44;Check(graph.Cells[ctx77.Cells][7]==44&&locals[7]==33,"fresh graph mutates its aliases, never source VM");
        Check(graph.Pointers[active.Pointers].TryGetValue(0,out var ptr)&&!ptr.IsGlobal&&graph.Cells[active.Cells][ptr.Index]==44,"restored pointer pairs with selected local owner");
        Refuse(vm,"unique table budget before bytes",3);Refuse(vm,"role budget before bytes",16,1);
        var observed=0;var throwing=new IOException("Owned StepFrame observer failure");
        vm.BeforeInstruction+=_=>{Refuse(vm,"callback cannot capture executing VM");observed++;throw throwing;};
        var identity=false;try{vm.StepFrame();}catch(IOException e){identity=ReferenceEquals(e,throwing);}
        Check(identity&&observed==1&&Capture(vm).SequenceEqual(bytes),"throwing execution releases marker and preserves error identity");
        Check(Sys4NativeIntegerKernel.Available,"owned integer ABI available for retained pin-only check");
        vm.UseNativeIntegerKernel=true;using(var lease=vm.PinIntegerBuffersForImmediateWork())
        {Check(lease!=null,"actual retained native pin scope");Refuse(vm,"retained pin scope refused between StepFrames");}
        vm.UseNativeIntegerKernel=false;Check(Capture(vm).SequenceEqual(bytes),"pin disposal reopens capture without state mutation");
        var wrongThread=Task.Run(()=>{Refuse(vm,"foreign construction-thread capture refused before bytes");});wrongThread.GetAwaiter().GetResult();
        using(var reentry=new ReentryStream())using(var w=new BinaryWriter(reentry))
        {
            var frames=vm.FrameCount;var recursive=0;var denied=0;
            reentry.FirstWrite=()=>{Refuse(vm,"recursive capture refused before bytes");recursive++;try{vm.StepFrame();}catch(InvalidOperationException){denied++;}};
            vm.WriteIntegerOwnerCheckpoint(w,limits,16,8);
            Check(recursive==1&&denied==1&&vm.FrameCount==frames&&reentry.ToArray().SequenceEqual(bytes),"capture excludes reentrant StepFrame through writer without changing VM");
        }
        var writeError=new IOException("Owned graph writer failure");var writeIdentity=false;
        using(var broken=new ReentryStream{FirstWrite=()=>throw writeError})using(var w=new BinaryWriter(broken))
        {try{vm.WriteIntegerOwnerCheckpoint(w,limits,16,8);}catch(IOException e){writeIdentity=ReferenceEquals(e,writeError);}}
        Check(writeIdentity&&Capture(vm).SequenceEqual(bytes),"writer exception identity and capture marker recovery");
        using(var mutating=new MutatingStream())using(var w=new BinaryWriter(mutating))
        {
            mutating.AfterPresence=()=>vm.SetGlobalInteger(8,456);
            vm.WriteIntegerOwnerCheckpoint(w,limits,16,8);var stable=Decode(mutating.ToArray());
            Check(mutating.ToArray().SequenceEqual(bytes)&&!stable.Cells[stable.GlobalCells].TryGetValue(8,out _)&&vm.TryGetGlobalInteger(8,out var changed)&&changed==456,
                "direct setter during caller IO cannot tear the fully staged pre-output snapshot");
        }
        for(var n=0;n<bytes.Length;n++)Reject(bytes.AsSpan(0,n).ToArray(),"every truncated graph byte");
        byte[] Patch(byte[] b,int at,int value){var copy=(byte[])b.Clone();BitConverter.GetBytes(value).CopyTo(copy,at);return copy;}
        Reject(Patch(empty,5,int.MaxValue),"cell table count budget");Reject(Patch(empty,33,int.MaxValue),"pointer table count budget");Reject(Patch(empty,53,int.MaxValue),"stack table count budget");
        Reject(Patch(empty,1085,2),"global cell reference");Reject(Patch(empty,1089,-1),"global pointer reference");Reject(Patch(empty,1101,1),"active stack reference");
        Reject(Patch(empty,1106,int.MaxValue),"external role count budget");Reject(Patch(empty,1110,int.MaxValue),"native context count budget");
        var malformed=(byte[])empty.Clone();malformed[1105]=2;Reject(malformed,"nullable context strict marker");malformed=(byte[])empty.Clone();malformed[4]=2;Reject(malformed,"unknown graph version");
        Reject(Patch(bytes,bytes.Length-16,77),"duplicate native context label");
        var operands=Path.Combine(output,"OperandRegression");Directory.CreateDirectory(operands);IntegerOperandPathTests.Run(header,operands);
        File.WriteAllText(Path.Combine(output,"integer-owner-checkpoint616.json"),JsonSerializer.Serialize(new{status="PASS",checks,packetBytes=bytes.Length,
            scope="Numeric integer owner graph with fresh storage and shared reference roles across active, top-first suspended callers and explicitly reflection-seeded retained contexts. Capture excludes StepFrame/reentry and retained native pins; constructor-thread policy. Other direct mutators require external single-thread ownership. No VM adoption/PC/other values/producer/physical/save/Unity/native acceptance."}));
        Console.WriteLine($"PASS {checks} integer-owner graph checks");
    }
}
