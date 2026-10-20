using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

if(args.Length!=2)throw new ArgumentException("workspace root and fresh output required");
var root=args[0];var output=args[1];if(Directory.Exists(output))throw new InvalidOperationException("Fresh evidence required");Directory.CreateDirectory(output);
var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
var bytes=vfs.ReadAllBytes("BTL.BIN");var hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(hash!="8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404")throw new InvalidOperationException("BTL header identity");
var header=Sys4Header.Parse(bytes);
static Sys4Argument Lit(int n)=>new(0,unchecked((uint)n));
static Sys4Instruction Op(int at,uint code,params Sys4Argument[] args)=>new(at,code,"synthetic-delay552",args);
var script=new Sys4Script(header,new[]{Op(0x3c,0xd5,Lit(-1)),Op(0x48,2),Op(0x100,0x55,new Sys4Argument(9,1),Lit(1)),Op(0x114,5),Op(0x140,0x55,new Sys4Argument(9,1),Lit(2)),Op(0x154,5)},0x158);
var checks=0;var observations=new List<object>();
void Check(bool c,string name){checks++;if(!c)throw new InvalidOperationException("TimedDelay552: "+name);}
foreach(var wakeElapsed in new uint[]{16,32,33}){
    var vm=new Sys4Vm();vm.Start(script);var rng=vm.RandomState;
    vm.TextState.ResetTimedBranches();int Word(int at)=>(at-Sys4Header.Size)/4;
    vm.TextState.AddTimedBranch(16,0,Word(0x100),Word(0x140));vm.TextState.AddTimedBranch(32,0,Word(0x100),Word(0x140));vm.TextState.AddTimedBranch(48,0,Word(0x100),Word(0x140));
    var first=vm.StepFrame(1);Check(vm.TimerState.VirtualTimeMilliseconds==16,"initial requested delay16 advances synthetic clock");
    vm.TimerState.AdvanceHostTime(wakeElapsed-16);
    var dispatch=vm.StepFrame(1);var body=vm.StepFrame(1);vm.TryGetLocalInteger(1,out var chosen);
    var expected=wakeElapsed>32?2:1;Check(chosen==expected,"managed post-yield elapsed selects strict next-overdue");
    Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"RNG unchanged");
    observations.Add(new{initialElapsed=0,current=16,next=32,wakeElapsed,chosen,sourceNativePositiveDelayTarget=1,divergent=chosen!=1,first=first.StopReason.ToString(),dispatch=dispatch.StopReason.ToString(),body=body.StopReason.ToString()});
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_GAP_REPRODUCED",checks,sourceAssembly=typeof(Sys4Vm).Assembly.Location,sourceAssemblySha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(Sys4Vm).Assembly.Location))).ToLowerInvariant(),observations,scope="Current managed VM on numeric synthetic bodies and explicitly advanced legacy synthetic clock. Native target is a source-derived equation, not native execution. Recorded/live host timing and visible mismatch causation remain unknown; no real sleeps, media or device operations."},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine($"PASS {checks} managed delay-boundary checks; source-order gap reproduced; native/live cause unproved");
