using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Read-only adoption audit on the actual restored VM. Never attaches a clock,
// owner, device or native presentation; no callback phase is fabricated.
internal static class SelectedBoundary636Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("SelectedBoundary636: "+why);}
        var path=Path.Combine(root,"Ported Game/Saves/QUICKSAVE.KPS");
        var before=SHA256.HashData(File.ReadAllBytes(path));
        Check(Convert.ToHexString(before)=="00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2","selected fixture identity");
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var prior=TitleAssetResolver.WorkspaceRoot;TitleAssetResolver.WorkspaceRoot=root;
        var session=new GameSession(vfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        var watch=Stopwatch.StartNew();
        try
        {
            WorkspaceSaveService.Load(session,vfs,path);var restoreMs=watch.Elapsed.TotalMilliseconds;
            var vm=session.ActiveVm!;var trace=session.Prologue!.VmTrace;var rng=vm.RandomState;
            Check(trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xC8&&trace.StopByteOffset==0x5284,"exact FIELD boundary");
            Check(ReferenceEquals(vm,session.Prologue.Vm)&&!session.HasCanonicalSession,"one actual gameplay VM; no authority transfer");
            Check(session.RecordedInputs.Count==142371&&rng==2888055511,"saved input/RNG outcome");
            var clockIdle=true;string? clockRefusal=null;
            try{vm.TimerState.ValidateNativeClockOrigin(vm.TimerState.VirtualTimeMilliseconds);}
            catch(InvalidOperationException e){clockIdle=false;clockRefusal=e.Message;}
            var shadow=vm.NativeInputCallbacks;
            var targets=shadow==null?Array.Empty<int>():Enumerable.Range(0,Sys4NativeInputCallbacks.ContextCount)
                .SelectMany(context=>Enumerable.Range(0,Sys4NativeInputCallbacks.SlotsPerContext).Select(action=>shadow.Target(context,action))).ToArray();
            var bytes=targets.SelectMany(BitConverter.GetBytes).ToArray();
            var legacyDeadline=(ulong)typeof(Sys4TimerState).GetField("_nextCallbackTimeMilliseconds",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(vm.TimerState)!;
            var reasons=new List<string>();
            if(!vm.CanPromoteNativeInputBank)reasons.Add("Existing input-bank promotion guard refuses the saved boundary; inspect context/shadow history before any adoption.");
            if(!clockIdle)reasons.Add("Existing idle-clock guard refuses saved boundary: "+clockRefusal);
            if(vm.TimerState.CallbackRegistrationCount>0)reasons.Add("Registered legacy timer callback has a legacy deadline, while native callback origin is separate; explicit compatibility phase reconstruction remains required.");
            reasons.Add("Cold331/635 record/view evidence does not age managers or reconstruct live source pixels/targets/queue/device owners.");
            Check(ReferenceEquals(vm,session.ActiveVm)&&vm.RandomState==rng&&session.RecordedInputs.Count==142371,"audit preserves VM identity/RNG/input history");
            Check(!vm.TimerState.NativeClockEnabled&&SHA256.HashData(File.ReadAllBytes(path)).SequenceEqual(before),"no clock attached and selected fixture unchanged");
            File.WriteAllText(Path.Combine(output,"selected-boundary636.json"),JsonSerializer.Serialize(new{
                status="PASS_READ_ONLY_AUDIT_ADOPTION_OPEN",checks,restoreMs,
                promotable=vm.CanPromoteNativeInputBank,clockIdle,clockRefusal,
                vm.TimerState.VirtualTimeMilliseconds,vm.TimerState.CallbackDuration,vm.TimerState.CallbackTargetWordOffset,
                vm.TimerState.CallbackRegistrationCount,vm.TimerState.NativeCallbackOrigin,legacyDeadline,
                inputShadowPresent=shadow!=null,inputSlot=vm.NativeInputSlot,inputTargetCount=targets.Count(t=>t!=-1),
                inputTargetsSha256=Convert.ToHexString(SHA256.HashData(bytes)),blockers=reasons,
                scope="Actual selected gameplay VM and existing admission predicates, read-only. Port virtual time/deadline are compatibility observations only, never historical native timing. No source decode, new VM, state copy, clock/owner activation, Unity/input/presentation or user acceptance."}));
            Console.WriteLine($"PASS {checks} read-only boundary checks; inputPromotable={vm.CanPromoteNativeInputBank}; idleClock={clockIdle}; adoption remains OPEN");
        }
        finally{session.ReturnToTitle();TitleAssetResolver.WorkspaceRoot=prior;}
    }
}
