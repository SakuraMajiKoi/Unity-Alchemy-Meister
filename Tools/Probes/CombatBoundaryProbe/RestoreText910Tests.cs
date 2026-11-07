using System.Reflection;
using System.Text.Json;
using Kamidori.Scripting;

internal static class RestoreText910Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("RestoreText910: "+why);}
        var header=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.BIN"))).Header;
        var native=typeof(Sys4Vm).GetMethod("RunNativeRestoreMemory792",BindingFlags.NonPublic|BindingFlags.Instance)!;
        Sys4Script Script(Sys4Argument destination,Sys4Argument source,int arity=2,string? text=null)
        {
            var args=arity==2?new[]{destination,source}:new[]{destination};int next=Sys4Header.Size+4+args.Length*8;
            return new Sys4Script(header,new[]{new Sys4Instruction(Sys4Header.Size,0x1a6,"synthetic-byte-length",args),new Sys4Instruction(next,2,"return",Array.Empty<Sys4Argument>())},next+4,
                dataStrings:text==null?null:new Dictionary<uint,string>{{0,text}});
        }
        // Explicit CP932 bytes are the independent byte-count oracle. No game
        // text is read/exported and the opaque presentation token has a different length.
        foreach(var bytes in new[]{Array.Empty<byte>(),new byte[]{0x41},new byte[]{0x41,0x42,0x43},new byte[]{0x82,0xa0},new byte[]{0x82,0xa0,0x41,0xb1,0x42}})
        foreach(bool opaque in new[]{false,true})foreach(uint tag in new uint[]{2,5})
        {
            string value=Sys4TextEncoding.ShiftJis.GetString(bytes);
            var script=Script(new(3,7),new(tag,0),text:value);
            var vm=new Sys4Vm{OpaqueNativePresentation698=opaque?()=>true:null};vm.StartRootScript(script,"NUMERIC910.BIN");
            vm.SetGlobalInteger(7,99);vm.SetGlobalString(0,value);uint rng=vm.RandomState;
            var trace=vm.StepFrame(10);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out int length)&&length==bytes.Length/2,"exact CP932 byte count/truncation under ordinary and opaque origins");
            Check(vm.TextState.HalfLengthCount==1&&vm.RandomState==rng&&vm.TryGetGlobalString(0,out string stored)&&stored==value,"single handler,no RNG or string storage mutation");
        }
        // Invoke the actual restoration preflight. Each refusal happens before
        // any write/progress/PC publication, so no native context is fabricated.
        foreach(var sample in new[]{
            (destination:new Sys4Argument(3,8),source:new Sys4Argument(5,0),arity:2),
            (destination:new Sys4Argument(3,7),source:new Sys4Argument(5,1),arity:2),
            (destination:new Sys4Argument(3,7),source:new Sys4Argument(14,0),arity:2),
            (destination:new Sys4Argument(3,7),source:new Sys4Argument(2,1),arity:2),
            (destination:new Sys4Argument(3,7),source:new Sys4Argument(0,1),arity:2),
            (destination:new Sys4Argument(3,7),source:new Sys4Argument(5,0),arity:1)})
        {
            var vm=new Sys4Vm();vm.StartRootScript(Script(sample.destination,sample.source,sample.arity),"NUMERIC910.BIN");
            vm.SetGlobalInteger(7,99);vm.SetGlobalString(0,"ABC");uint rng=vm.RandomState;
            var result=(Sys4NativeInitializationResult718)native.Invoke(vm,new object[]{1,4096})!;
            Check(result.Stop==Sys4NativeInitializationStop718.UnadmittedOperand&&result.Executed==0&&result.ByteOffset==Sys4Header.Size,"unknown destination/string/pointer/literal/numeric conversion/malformed framing refused before execution");
            Check(vm.TryGetGlobalInteger(7,out int value)&&value==99&&vm.TextState.HalfLengthCount==0&&vm.RandomState==rng&&vm.EntryControlState.Progress==0,"refusal leaves known state/RNG/progress untouched");
        }
        File.WriteAllText(Path.Combine(output,"restore-text910.json"),JsonSerializer.Serialize(new{status="PASS_NARROW_TEXT_ADMISSION_COMPONENT",checks,scope="Actual existing1A6 ordinaryhandler CP932 byte oracle with guard on/off and real restoration preflight negative knownness/framing. Positive restoration execution is verified separately on genuineSAVE61;not native/Unity/full-string-format acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS910 narrow1A6/guarded byte-state/preflight refusal:{checks}checks");
    }
}
