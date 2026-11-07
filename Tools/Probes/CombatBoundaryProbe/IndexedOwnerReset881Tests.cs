using System.Text.Json;
using Kamidori.Scripting;
internal static class IndexedOwnerReset881Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("Indexed881: "+why);}
        var header=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.BIN"))).Header;
        Sys4Script Script(params Sys4Argument[] args)=>new(header,new[]{new Sys4Instruction(60,0x137,"numeric-fixture",args),new Sys4Instruction(64+8*args.Length,2,"end",Array.Empty<Sys4Argument>())},68+8*args.Length);
        var vm=new Sys4Vm();var rng=vm.RandomState;
        foreach(int index in new[]{0,10})
        {
            vm.StartRootScript(Script(new Sys4Argument(0,(uint)index)),"OWNER_FIXTURE.BIN");vm.StepFrame(1);
            var first=vm.ReadNativeIndexedOwner881(index)!;
            Check(first is {Bound4:256,Increment8:256,Top10:-1,Retired:false},"native fresh header and sentinel");
            Check(!first.TryReadBuffer(0,out _)&&!first.TryReadBuffer(255,out _),"allocated backing bytes stay unknown");
            vm.StartRootScript(Script(new Sys4Argument(3,1)),"OWNER_POINTER_FIXTURE.BIN");vm.SetGlobalInteger(1,index);vm.StepFrame(1);
            Check(first.Retired&&!ReferenceEquals(first,vm.ReadNativeIndexedOwner881(index)),"reset retires old owner and publishes distinct owner through bank operand");
            Check(vm.EntryControlState.Progress==3&&vm.RandomState==rng,"progress and RNG");
        }
        int before=vm.NativeIndexedOwnerResets881;
        foreach(uint index in new[]{11u,0xFFFFFFFFu})
        {
            vm.StartRootScript(Script(new Sys4Argument(0,index)),"OWNER_INVALID_FIXTURE.BIN");var result=vm.StepFrame(1);
            Check(result.StopReason!=Sys4VmStopReason.Completed&&vm.NativeIndexedOwnerResets881==before,"unsigned index refusal before replacement");
        }
        vm.StartRootScript(Script(),"OWNER_ARITY_FIXTURE.BIN");vm.StepFrame(1);Check(vm.NativeIndexedOwnerResets881==before,"wrong arity leaves owners unchanged");
        var last=vm.ReadNativeIndexedOwner881(0)!;vm.RetireNativeIndexedOwners881();vm.RetireNativeIndexedOwners881();
        Check(last.Retired&&vm.ReadNativeIndexedOwner881(10)!.Retired,"all owned buffers retire once");
        bool refused=false;try{last.TryReadBuffer(0,out _);}catch(InvalidOperationException){refused=true;}Check(refused,"retired storage cannot be read");
        File.WriteAllText(Path.Combine(output,"indexed-owner-reset881.json"),JsonSerializer.Serialize(new{status="PASS_RESET_OWNER_VM_ONLY",checks,
            scope="Native41F980/407840successful reset through normal VM dispatch;replacement/range/knownness/retirement. Sibling operations,allocation failures,full native opcode and Unity/gameplay acceptance remain open."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS881 indexed owner reset/unsigned bound/replacement/knownness/retirement:{checks}checks");
    }
}
