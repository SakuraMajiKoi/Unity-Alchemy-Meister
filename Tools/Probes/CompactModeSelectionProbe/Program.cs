using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

if(args.Length!=2)throw new ArgumentException("Workspace and fresh result directory required");
var root=Path.GetFullPath(args[0]);var output=Path.GetFullPath(args[1]);
if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||!Directory.Exists(output)||Directory.EnumerateFileSystemEntries(output).Any())throw new InvalidOperationException("Fresh empty workspace output required");
var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
var bytes=vfs.ReadAllBytes("BTL.BIN");var hash=Convert.ToHexString(SHA256.HashData(bytes));
if(hash!="8687A3D9F18FA8F114E8B01FA010286F0C99CB012F22E3146D845C9C4E1D4404")throw new InvalidDataException("BTL mode fragment identity changed");
var parsed=Sys4ScriptParser.Parse(bytes);var rows=parsed.Instructions.Where(i=>i.ByteOffset>=0x3038&&i.ByteOffset<=0x30cc).ToArray();
if(rows.Length!=8||rows.Any(i=>i.Opcode is not (0x55 or 0x56 or 0x8c or 0xa0)))throw new InvalidDataException("Only the eight numeric selection instructions are allowed");
// Original instruction objects/offsets, plus an explicit fixture-only exit at the authored join.
var script=new Sys4Script(parsed.Header,rows.Concat(new[]{new Sys4Instruction(0x30e0,2,"synthetic-mode-selection-exit",Array.Empty<Sys4Argument>())}).ToArray(),0x30e4);
var checks=0;var cases=new List<object>();void Check(bool x,string name){checks++;if(!x)throw new InvalidOperationException("Mode selection: "+name);}
foreach(var condition in new[]{0,1,-1,int.MinValue})foreach(var preference in new[]{0,1,2,3,-1,int.MinValue,int.MaxValue})
{
    int expected=condition==0||(preference&1)!=0?2:1;int? previous=null;
    foreach(var trace in new[]{false,true})
    {
        var vm=new Sys4Vm();vm.StartRootScript(script,"isolated-authored-numeric-mode-fragment");vm.SetLocalInteger(0xfee,condition);vm.SetGlobalInteger(0x321d,preference);vm.SetRandomSeed(98765);
        var events=0;if(trace)vm.BeforeInstruction+=_=>events++;
        var result=vm.StepFrame(100);Check(result.StopReason==Sys4VmStopReason.Completed,"fragment completes at explicit join exit");
        Check(vm.TryGetLocalInteger(0xfc3,out var mode)&&mode==expected,"A0 sentinel/nonzero rule and AND/mov expected mode");
        Check(vm.TryGetGlobalInteger(0x321d,out var after)&&after==preference,"preference not mutated");
        Check(vm.TryGetLocalInteger(0xfee,out var held)&&held==condition,"condition not mutated");
        Check(vm.RandomState==98765&&vm.RandomModuloCount==0&&vm.TimerState.VirtualTimeMilliseconds==0,"RNG and clock unchanged");
        Check(!trace||events>0&&vm.NativeIntegerInstructionCount==0,"diagnostic run takes managed path");
        if(previous.HasValue)Check(previous.Value==mode,"kernel/managed mode equality");previous=mode;
        cases.Add(new{condition,preference,trace,mode,kernelInstructions=vm.NativeIntegerInstructionCount,result.FrameExecutedInstructionCount});
    }
}
Check(cases.Count==56,"all declared state/method cases covered");
using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write))JsonSerializer.Serialize(f,new{status="PASS",checks,sourceSha256=hash,cases,
    conclusion="For the selected numeric block and supplied legal scalar inputs, bit0 set implies localFC3=2 regardless of condition. The pre-preference branch does not disprove this implication. Bit0 clear alone does not imply mode1.",
    scope="Actual BTL numeric mode-selection fragment in owned managed VM, no movie/native engine/API/render execution. A0 truth/sentinel rule reused from independently documented native evidence; no complete native A0 or whole-BTL branch/dominance proof.",
    unknowns="Meaning/dominance of localFC3 across every movie load and all legal input owners; unknown/missing preference state is not modeled or defaulted; retirement/readiness and canonical compact integration remain open."},new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine($"PASS {checks} checks / {cases.Count} numeric mode cases; no movie graph execution");
