using System.Text.Json;
using Kamidori.Scripting;
internal static class SceneSlotInitialization884Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Slots884: "+why);}
        var header=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.BIN"))).Header;
        Sys4Script Script(uint opcode,params int[] values)=>new(header,new[]{new Sys4Instruction(60,opcode,"numeric-fixture",values.Select(v=>new Sys4Argument(0,unchecked((uint)v))).ToArray()),new Sys4Instruction(64+8*values.Length,2,"end",Array.Empty<Sys4Argument>())},68+8*values.Length);
        var vm=new Sys4Vm();var rng=vm.RandomState;var slots=vm.SceneSlotState;
        foreach(int index in new[]{0,999})foreach(int mask in new[]{0,1,2,3,-1})
        {
            vm.StartRootScript(Script(0x258,index,mask),"SLOT_FIXTURE.BIN");vm.StepFrame(1);
            Check(slots.PrimaryFlags(index)==(mask&3)&&slots.MirrorFlags(index)==(mask&3),"normal VM exact two mirrored low mask bits");
            Check(vm.EntryControlState.Progress==5&&vm.RandomState==rng,"native setter progress/RNG");
        }
        int sets=slots.SetCount;
        foreach(int index in new[]{-1,1000})
        {vm.StartRootScript(Script(0x258,index,3),"SLOT_INVALID_FIXTURE.BIN");vm.StepFrame(1);Check(slots.SetCount==sets,"managed capacity refusal preserves both native tables");}
        vm.StartRootScript(Script(0x259),"SLOT_RESET_FIXTURE.BIN");vm.StepFrame(1);
        Check(Enumerable.Range(0,Sys4SceneSlotState.Capacity).All(n=>slots.PrimaryFlags(n)==0&&slots.MirrorFlags(n)==0),"reset clears all1000paired fields");
        Check(slots.ResetCount==1&&vm.EntryControlState.Progress==1&&vm.RandomState==rng,"native reset progress/counter/RNG");
        File.WriteAllText(Path.Combine(output,"scene-slots884.json"),JsonSerializer.Serialize(new{status="PASS_NORMAL_VM_SLOT_INITIALIZATION_ONLY",checks,
            scope="Existing native258/259mirrored owner through normal dispatch,progress/masks/capacity/reset. Source initializer/actual Unity/gameplay/nativefull acceptance remains distinct."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS884 mirrored slots/reset/progress/masks/capacity:{checks}checks");
    }
}
