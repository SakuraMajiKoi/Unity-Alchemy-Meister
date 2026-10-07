using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeInputActionCountTests
{
    internal static void Run(Sys4Header header,IReadOnlyVfs vfs,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native input action count: "+name);}
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        foreach(var count in Enumerable.Range(0,32).Concat(new[]{-1,int.MinValue,32,int.MaxValue}))
        foreach(var type in new uint[]{0,3,9,6,12})
        {
            var vm=new Sys4Vm();vm.InputState.TrySetNativeActionCount(7);
            vm.SetGlobalInteger(5,count);vm.SetLocalInteger(5,count);
            vm.SetGlobalIntegerPointer(5,5);vm.SetLocalIntegerPointer(5,5);
            var operand=type==0?Lit(count):new Sys4Argument(type,5);
            var script=new Sys4Script(header,new[]{
                new Sys4Instruction(60,0xFE,"count",new[]{operand}),
                new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>())},76);
            // StartRoot resets locals, so initialize operands after Start.
            vm.Start(script);vm.SetLocalInteger(5,count);vm.SetLocalIntegerPointer(5,5);
            var random=vm.RandomState;var trace=vm.StepFrame(10);
            var valid=count>=0&&count<32;
            Check(trace.StopReason==(valid?Sys4VmStopReason.Completed:Sys4VmStopReason.InvalidOperand)&&
                vm.InputState.NativeActionCount==(valid?count:7),"native unsigned count guard and operand families");
            Check(vm.InputState.NativeActionCountWriteCount==(valid?2:1)&&vm.EntryControlState.Progress==3&&
                vm.RandomState==random&&vm.RandomModuloCount==0,"progress, write count and RNG");
        }
        var bytes=vfs.ReadAllBytes("SYSTEM4.BIN");var initialized=new Sys4Vm();
        AuthoredStartupInput.Initialize(initialized,bytes);
        Check(initialized.InputState.NativeActionCount==10&&initialized.InputState.NativeActionCountWriteCount==1,
            "effective SYSTEM4 literal initializes native action count");
        foreach(var offset in new[]{0x6D0,0x6D4,0x6D8})
        {
            var corrupt=(byte[])bytes.Clone();
            BitConverter.GetBytes(offset==0x6D0?0u:offset==0x6D4?3u:32u).CopyTo(corrupt,offset);
            var rejected=false;
            try{AuthoredStartupInput.Initialize(new Sys4Vm(),corrupt);}catch(InvalidDataException){rejected=true;}
            Check(rejected,"changed opcode/type/out-of-range count fails closed");
        }
        var fresh=new GameSession(vfs);var startup=fresh.StartNewGame();
        Check(startup.Vm.InputState.NativeActionCount==10,"New Game imports authored input count");
        File.WriteAllText(Path.Combine(output,"native-input-action-count-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,opcode="0xFE",nativeHandler="0041F380",nativeField="814",
            systemOffset="0x6D0",systemSha256=Convert.ToHexString(SHA256.HashData(bytes)),
            nativeNeutralDispatchIntegrated=false,legacyInputDispatch="unchanged"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
