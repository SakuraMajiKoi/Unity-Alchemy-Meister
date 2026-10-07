using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeHostFlagOwnerTests
{
    public static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native host flags: "+name);}
        var vm=new Sys4Vm();
        for(var bit=0;bit<32;bit++)
        {
            var mask=1u<<bit;var others=~mask;
            vm.NativeHostFlagsA5198=others;
            Check(vm.TransitionState.NativeControlFlags==others,"host assignment shares native word");
            vm.TransitionState.SetNativeControlFlag(mask);
            Check(vm.NativeHostFlagsA5198==uint.MaxValue,"transition set preserves other bits");
            Check(vm.TransitionState.ClearNativeControlFlag(mask)&&vm.NativeHostFlagsA5198==others,"transition clear shares native word");
            Check(!vm.TransitionState.ClearNativeControlFlag(mask)&&vm.NativeHostFlagsA5198==others,"absent clear preserves native word");
            vm.NativeHostFlagsA5198=mask;
            Check(vm.TransitionState.NativeControlFlags==mask,"host replacement replaces exact word");
        }
        // Authentic manager flag400 originates from transition21C. This fixture
        // creates delayed-channel work, then changes only the shared control bit.
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(0x3C,0xC8,"numeric-wait",new[]{Lit(1)}),
            new Sys4Instruction(0x48,0xC8,"numeric-wait",new[]{Lit(1)}),
            new Sys4Instruction(0x54,2,"numeric-end",Array.Empty<Sys4Argument>())},0x58);
        vm=new Sys4Vm();vm.Start(script);
        vm.AudioState.Play(123,1);
        Check(vm.AudioState.DelayedChannels.Schedule(1,0,0,out _),"synthetic channel schedule");
        vm.NativeHostField635D8=1;
        vm.StepFrame(10);
        Check(vm.AudioState.DelayedChannels.HasPendingWork&&!vm.AudioState.QueryChannelPlaying(1),"manager blocked without flag400");
        vm.TransitionState.SetNativeControlFlag(0x400);
        vm.StepFrame(10);
        Check(!vm.AudioState.DelayedChannels.HasPendingWork&&vm.AudioState.QueryChannelPlaying(1),"transition flag400 opens manager gate");
        File.WriteAllText(Path.Combine(output,"native-host-flag-owner-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,nativeField="A5198",evidence="00411A40/0041EFB0/00417DF0/00469F80",
            clockPolicy="legacy unchanged"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
