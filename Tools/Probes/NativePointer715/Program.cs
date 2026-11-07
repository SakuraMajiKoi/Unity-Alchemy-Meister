using Kamidori.Scripting;
using System.Text.Json;

try
{
    byte[] header=new byte[60];"SYS4433"u8.CopyTo(header);header[0x20]=0x1c;
    var instructions=new[]{
        new Sys4Instruction(60,0x63,"owned-string-pointer-copy715",new[]{new Sys4Argument(8,1),new Sys4Argument(5,3)}),
        new Sys4Instruction(80,0x192,"owned-string-read715",new[]{new Sys4Argument(5,9),new Sys4Argument(8,1)}),
        new Sys4Instruction(100,2,"owned-return715",Array.Empty<Sys4Argument>())};
    var script=new Sys4Script(Sys4Header.Parse(header),instructions,104);
    var vm=new Sys4Vm();vm.BeforeInstruction+=_=>{}; // Owned managed path.
    vm.SetGlobalString(3,"owned-source715");vm.StartRootScript(script,"OWNED-POINTER715.BIN");
    Sys4VmTrace trace;
    if(args.Length==1&&args[0]=="--progress")
    {
        vm.StepFrame(1);
        if(vm.EntryControlState.Progress!=5)
            throw new InvalidDataException("Native0x63 progress mismatch: actual="+vm.EntryControlState.Progress+", expected=5");
        trace=vm.StepFrame(1);
    }
    else trace=vm.StepFrame(2);
    if(trace.StopReason==Sys4VmStopReason.InvalidOperand||!vm.TryGetGlobalString(9,out string value)||value!="owned-source715")
        throw new InvalidDataException("Native-supported0x63 string-address copy refused: stop="+trace.StopReason);
    Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scope="Owned ordinary global-string address copy/read through opcode063 and192; no original scripts/session adoption."}));
}
catch(Exception error){Console.Error.WriteLine(error.ToString());Environment.ExitCode=1;}
