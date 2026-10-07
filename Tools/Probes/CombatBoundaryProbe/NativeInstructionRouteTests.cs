using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeInstructionRouteTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native instruction routing: "+name);}
        var early=new[]{0x400000u,0x4000000u,0x100000u,8u,16u,128u,256u,0x400u,0x40u};
        var late=new[]{0x20000000u,0x80000000u,1u,0x20u,0x10000000u,0x800000u};
        var nonblocking=new[]{0u,2u,4u,0x200u,0x800u,0x1000u,0x4000u,0x40000000u};
        foreach(var host in new[]{0,1})
        {
            foreach(var flags in nonblocking)
            {
                Check(Sys4NativeInstructionRouting.Select(flags,host)==Sys4NativeInstructionRoute.Direct,
                    "native tail fallback permits nonblocking flags without held polls");
                Check(Sys4NativeInstructionRouting.Select(flags|0x08000000,host)==Sys4NativeInstructionRoute.SkipInput,
                    "skip selects held/mouse instruction owner after common managers");
            }
            foreach(var flags in early)
            {
                Check(Sys4NativeInstructionRouting.Select(flags,host)==Sys4NativeInstructionRoute.Blocked&&
                    Sys4NativeInstructionRouting.Select(flags|0x08000000,host)==Sys4NativeInstructionRoute.Blocked,
                    "higher priority native wait path blocks before skip owner");
                foreach(var lower in late)
                    Check(Sys4NativeInstructionRouting.Select(flags|lower|0x08000000,host)==Sys4NativeInstructionRoute.Blocked,
                        "higher wait priority remains with skip and lower wait together");
            }
            foreach(var flags in late)
                Check(Sys4NativeInstructionRouting.Select(flags,host)==Sys4NativeInstructionRoute.Blocked&&
                    Sys4NativeInstructionRouting.Select(flags|0x08000000,host)==Sys4NativeInstructionRoute.SkipInput,
                    "skip path outranks C8/text/ack/assets waits in native tail");
        }
        Check(Sys4NativeInstructionRouting.Select(0x2000,0)==Sys4NativeInstructionRoute.Blocked&&
            Sys4NativeInstructionRouting.Select(0x08002000,0)==Sys4NativeInstructionRoute.Blocked&&
            Sys4NativeInstructionRouting.Select(0x2000,1)==Sys4NativeInstructionRoute.Direct&&
            Sys4NativeInstructionRouting.Select(0x08002000,1)==Sys4NativeInstructionRoute.SkipInput,
            "native635D8 gates movie2000 path before instruction tail");
        File.WriteAllText(Path.Combine(output,"native-instruction-route-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            nativeEvidence="NativeFlaggedFlush143/00411A40,00411F49,00412445..00412880",
            scope="instruction tail after reached manager/callback pass; direct versus skip08000000 versus earlier/later waits",
            remaining="actual manager side effects, physical input and session activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
