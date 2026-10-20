using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Legacy;
using Kamidori.Vfs;

internal static class CompatibilityTimer637Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("CompatibilityTimer637: "+why);}
        void Reject(Action action,string why){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,why);}
        foreach(var virtualOrigin in new[]{0ul,(ulong)uint.MaxValue-15})
        foreach(var firstSampleDelay in new[]{0u,7u,32u})
        {
            var timer=new Sys4TimerState();timer.AdvanceHostTime(checked((uint)virtualOrigin));timer.RegisterCallback(50,5272);timer.RequestSleep(18);timer.TakeYieldRequest();
            var physical=uint.MaxValue-15;var reads=0;
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,timer.VirtualTimeMilliseconds,()=>{reads++;return physical;},_=>throw new Exception("Unexpected sleep"));
            var initialReads=reads;timer.AttachCompatibilityClockFromLegacyCallbackPhase(clock.Bind(()=>0));
            Check(timer.UsesCompatibilityCallbackPhase&&timer.NativeClockEnabled&&reads==initialReads,"explicit provenance; attachment does not fabricate a clock observation");
            Check(timer.NativeCallbackOrigin==unchecked((uint)virtualOrigin),"normalized callback origin survives virtual DWORD wrap");
            physical=unchecked(physical+firstSampleDelay);var due=timer.TryDispatchNativeCallback(false,out var target);
            Check(due==(firstSampleDelay>=32)&&target==5272,"first observation preserves deadline including setup elapsed");
            if(!due){physical=unchecked(physical+31-firstSampleDelay);Check(!timer.TryDispatchNativeCallback(false,out _),"not due one millisecond early");physical++;Check(timer.TryDispatchNativeCallback(false,out _),"due at original deadline across host DWORD wrap");}
            Check(timer.CallbackDispatchCount==1,"one callback dispatch");
            Reject(()=>timer.AttachCompatibilityClockFromLegacyCallbackPhase(clock.Bind(()=>0)),"cannot attach twice");
        }
        var absent=new Sys4TimerState();var (_,empty)=WorkspaceHostClockJournal.Record(0,0,()=>0u,_=>{});
        Reject(()=>absent.AttachCompatibilityClockFromLegacyCallbackPhase(empty.Bind(()=>0)),"unregistered callback refused");Check(!absent.NativeClockEnabled,"unregistered refusal precedes attachment");
        var pending=new Sys4TimerState();pending.RegisterCallback(50,1);pending.RequestSleep(1);var (_,pclock)=WorkspaceHostClockJournal.Record(0,1,()=>0u,_=>{});
        Reject(()=>pending.AttachCompatibilityClockFromLegacyCallbackPhase(pclock.Bind(()=>0)),"pending legacy yield refused");Check(!pending.NativeClockEnabled,"pending refusal precedes attachment");
        var mismatch=new Sys4TimerState();mismatch.RegisterCallback(50,1);Reject(()=>mismatch.AttachCompatibilityClockFromLegacyCallbackPhase(pclock.Bind(()=>0)),"wrong clock origin refused");Check(!mismatch.NativeClockEnabled,"origin refusal precedes attachment");
        var native=new Sys4TimerState();native.AttachNativeClock(empty.Bind(()=>0));Check(!native.UsesCompatibilityCallbackPhase,"ordinary native attachment unchanged");
        var noTarget=new Sys4TimerState();noTarget.RegisterCallback(50,-1);Reject(()=>noTarget.AttachCompatibilityClockFromLegacyCallbackPhase(empty.Bind(()=>0)),"absent target requires separate compatibility contract");Check(!noTarget.NativeClockEnabled,"absent target refusal precedes attachment");
        var expired=new Sys4TimerState();expired.RegisterCallback(50,5272);expired.AdvanceHostTime(70);var (_,overdue)=WorkspaceHostClockJournal.Record(0,70,()=>1000u,_=>{});expired.AttachCompatibilityClockFromLegacyCallbackPhase(overdue.Bind(()=>0));Check(expired.TryDispatchNativeCallback(false,out _),"already due callback remains due");
        var excessive=new Sys4TimerState();excessive.RegisterCallback(50,5272);excessive.AdvanceHostTime(uint.MaxValue);var (_,longClock)=WorkspaceHostClockJournal.Record(0,uint.MaxValue,()=>1000u,_=>{});Reject(()=>excessive.AttachCompatibilityClockFromLegacyCallbackPhase(longClock.Bind(()=>0)),"signed elapsed domain refused");Check(!excessive.NativeClockEnabled,"elapsed refusal precedes attachment");
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var prior=TitleAssetResolver.WorkspaceRoot;TitleAssetResolver.WorkspaceRoot=root;
        var session=new GameSession(vfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        try
        {
            WorkspaceSaveService.LoadQuick(session,vfs);var vm=session.ActiveVm!;var trace=session.Prologue!.VmTrace;var rng=vm.RandomState;
            Check(trace.ActiveScriptName=="FIELD.BIN"&&trace.StopOpcode==0xC8&&trace.StopByteOffset==0x5284&&rng==2888055511,"actual selected FIELD boundary");
            Check(vm.TimerState.VirtualTimeMilliseconds==135815&&vm.TimerState.CallbackDuration==50&&vm.TimerState.CallbackTargetWordOffset==5272,"independently observed636 port callback phase");
            uint physical=1000;var (_,live)=WorkspaceHostClockJournal.Record(session.RecordedInputs.Count,vm.TimerState.VirtualTimeMilliseconds,()=>physical,_=>throw new Exception("Unexpected sleep"));
            CompatibilityGraph638Tests.AttachMetadataOnly(vm,live.Bind(()=>session.RecordedInputs.Count));
            Check(!vm.CanPromoteNativeInputBank,"actual same-VM presentation attachment consumes input promotion eligibility");
            Check(vm.TimerState.NativeCallbackOrigin==135797&&vm.TimerState.UsesCompatibilityCallbackPhase,"preserve actual legacy-port phase; explicit compatibility provenance");
            physical+=31;Check(!vm.TimerState.TryDispatchNativeCallback(false,out _),"actual saved callback not early");
            physical++;Check(vm.TimerState.TryDispatchNativeCallback(false,out var target)&&target==5272,"actual saved callback due after32ms");
            Check(ReferenceEquals(vm,session.ActiveVm)&&vm.RandomState==rng&&session.RecordedInputs.Count==142371&&!session.HasCanonicalSession,"same VM/RNG/history; no gameplay authority transfer");
            string? saveError=null;try{session.ValidateNativeSavePolicy();}catch(InvalidOperationException e){saveError=e.Message;}
            Check(saveError=="Development compatibility callback phase has no verified save policy; saving is unavailable.","explicit compatibility saving refusal before writers");
        }
        finally{session.ReturnToTitle();TitleAssetResolver.WorkspaceRoot=prior;}
        File.WriteAllText(Path.Combine(output,"compatibility-timer637.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Explicit legacy-port phase bridge, real recorded-clock implementation, virtual/physical DWORD wraps and initialization delay; actual selected FIELD timer preserves32ms remaining. No historical native timing, record/source aging, owner/gameplay adoption, Unity or user acceptance. No save format/writer/default activation."}));
        Console.WriteLine($"PASS {checks} compatibility timer phase checks including actual selected FIELD");
    }
}
