using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeGraphicsWaitTests
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        internal uint Edges;
        internal int Reads;
        public uint ReadHeldActionMask()=>0;
        public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask(){Reads++;var result=Edges;Edges=0;return result;}
        public void ConsumeEdges()=>Edges=0;
    }
    private sealed class Host : ISys4NativeGraphicsWaitHost
    {
        internal readonly Sys4NativeGraphicsWaitState State;
        internal Host(Sys4TransitionState? owner=null)=>State=new(owner);
        internal readonly List<string> Calls=new();
        internal bool Movies;
        internal int Setting=1;
        public bool QueryGraphicsPending(){Calls.Add("graphics-query");return State.QueryPending();}
        public bool QueryMoviesPending(){Calls.Add("cached-movie-query");return Movies;}
        public int ReadEffectSkipOnClick(){Calls.Add("setting");return Setting;}
        public void RequestForceCompletion(){Calls.Add("force");State.RequestForceCompletion();}
        public void UpdateForcedManagers(){Calls.Add("forced-managers");State.BeginManager(true);State.EndManager();}
        public void CompleteMovieEffects(){Calls.Add("movie-effects");Movies=false;}
    }
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native graphics wait: "+name);}
        foreach(var origin in new[]{0u,1000u,uint.MaxValue-20})
        foreach(var delay in new[]{-1,1,20,int.MaxValue})
        foreach(var delta in new[]{0u,1u,20u,21u,uint.MaxValue})
        {
            var state=new Sys4NativeGraphicsWaitState();state.SetDelay(delay);state.ObserveClock(origin);
            var expected=origin<=unchecked(origin+(uint)delay);
            Check(state.QueryPending()==expected,"unsigned initial deadline");
            Check(state.DirtyB574==1,"delay query dirties graphics even when immediately expired");
            var now=unchecked(origin+delta);state.ObserveClock(now);
            // A retained zero origin is a native sentinel, not a separate bool.
            var retained=expected?(origin==0?now:origin):0;
            expected=expected&&now<=unchecked(retained+(uint)delay);
            Check(state.QueryPending()==expected,"repeat/wrap/zero-sentinel deadline");
            Check(expected?state.DelayB584==delay:state.DelayB584==0&&state.OriginB580==0,"expired delay clears both fields");
        }
        foreach(var flags in new[]{0u,2u,0x10000u,0x10002u,0x80010000u})
        {
            var state=new Sys4NativeGraphicsWaitState();state.SetFlags(flags);state.SetDelay(10);state.ObserveClock(100);
            state.QueryPending();state.RequestForceCompletion();
            Check((flags&2)!=0?state.ForceB578==0&&state.DelayB584==10:
                state.ForceB578==1&&state.DelayB584==0&&state.OriginB580==0,"authored force suppression bit2");
            var force=state.ForceB578;state.BeginManager(false);
            Check(state.ForceB578==force,"failed device begin retains force request");
            state.BeginManager(true);
            Check(state.ForceAppliesToRecord(0)==(force==1)&&!state.ForceAppliesToRecord(1),"detached record ignores force");
            state.EndManager();Check(state.ForceB578==0,"successful manager consumes force once");
        }
        foreach(var flags in new[]{0u,1u,2u,3u,4u,5u,7u,0x10003u})
        foreach(var detached in new[]{0,1})
        foreach(var pending in new[]{false,true})
        {
            var state=new Sys4NativeGraphicsWaitState();state.BeginManager(true);
            state.ReportFiniteRecord(flags,detached,pending);state.EndManager();
            var expected=(flags&0x10001)==1&&(flags&2)!=0&&detached==0&&pending;
            Check(state.QueryPending()==expected,"active/hidden/finite/ambient/detached record matrix");
        }
        foreach(var pending in new[]{false,true})
        {
            var state=new Sys4NativeGraphicsWaitState();state.SetFlags(0x10002);state.BeginManager(true);
            state.ReportOtherManagerPending(pending);state.EndManager();
            Check(state.QueryPending()==pending&&state.FlagsB588==(pending?0x10002u:0),"completion clears whole transient flags owner");
        }
        var control=new Sys4TransitionState();var shared=new Sys4NativeGraphicsWaitState(control);
        control.SetNative238(25);shared.ObserveClock(100);
        Check(shared.DelayB584==25&&shared.QueryPending()&&control.NativeField55E04==100,"238 and graphics query share exact embedded owner fields");
        control.SetNative24E(2);shared.RequestForceCompletion();
        Check(shared.ForceB578==0&&control.NativeField55E08==25,"24E force gate shares graphics word");
        control.SetNative24E(0);control.ApplyNative243();
        Check(shared.ForceB578==1&&shared.DelayB584==0&&shared.OriginB580==0,"243 and wait skip share force/origin/delay fields");

        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x21C,"graphics-wait",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(64,0x55,"after-wait",new[]{new Sys4Argument(3,7),L(42)}),
            new Sys4Instruction(84,2,"end",Array.Empty<Sys4Argument>())},88);
        foreach(var graphics in new[]{false,true})
        foreach(var movies in new[]{false,true})
        foreach(var setting in new[]{0,1})
        foreach(var noSkip in new[]{0,1})
        foreach(var confirm in new[]{false,true})
        {
            var physical=1000u;var ordinal=0;
            var (journal,clock)=WorkspaceHostClockJournal.Record(0,100,()=>physical,_=>throw new Exception("graphics wait invented sleep"));
            var vm=new Sys4Vm();vm.StartRootScript(script,"GRAPHICS_WAIT.BIN");vm.TimerState.AdvanceHostTime(100);
            vm.TimerState.AttachNativeClock(clock.Bind(()=>ordinal));
            var input=new Input{Edges=confirm?0x12u:2u};vm.AttachNativeInputHost(clock.BindInput(()=>ordinal,input));
            var host=new Host(vm.TransitionState){Movies=movies,Setting=setting};host.State.BeginManager(true);
            host.State.ReportOtherManagerPending(graphics);host.State.EndManager();vm.AttachNativeGraphicsWaitHost(host);
            vm.TransitionState.SetNative24E(noSkip);vm.NativeHostFlagsA5198=0x200;
            var random=vm.RandomState;var first=vm.StepFrame(100);
            Check(first.StopLabel=="native-graphics-wait-requested"&&!vm.TryGetGlobalInteger(7,out _)&&
                vm.EntryControlState.Progress==1&&vm.NativeHostFlagsA5198==0x600,"21C stops before next instruction and records native progress");
            physical+=16;ordinal++;
            var second=vm.StepFrame(100);
            var busy=graphics||movies;var polled=busy&&setting!=0&&noSkip==0;var skipped=polled&&confirm;
            Check(second.FrameExecutedInstructionCount==0&&!vm.TryGetGlobalInteger(7,out _),"pending/completed/skipped pass executes no later opcode");
            Check(input.Reads==(polled?1:0),"setting/bit1 guards consuming physical poll");
            Check(vm.NativeHostFlagsA5198==(busy&&!skipped?0x600u:0x200u),"completion preserves unrelated host flags");
            Check(second.StopLabel==(skipped?"native-graphics-wait-skipped":busy?"native-graphics-wait-pending":"native-graphics-wait-completed"),"native completion priority");
            Check(vm.TimerState.VirtualTimeMilliseconds==116&&vm.RandomState==random&&vm.RandomModuloCount==0,"observed clock only; RNG unchanged");
            if(skipped)Check(host.Calls.SequenceEqual(new[]{"graphics-query","cached-movie-query","setting","force","forced-managers","movie-effects"}),"forced manager/movie order");
            Check(vm.NativeInputCallbacks!.PendingMask==(polled?2u:0u),"skip consumes only Confirm and preserves other shared edges");
            if(busy&&!skipped)
            {
                host.State.BeginManager(true);host.State.EndManager();host.Movies=false;physical+=16;ordinal++;
                Check(vm.StepFrame(100).StopLabel=="native-graphics-wait-completed","natural completion gets separate manager pass");
            }
            physical+=16;ordinal++;
            Check(vm.StepFrame(100).StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(7,out var value)&&value==42,"next opcode resumes only after completion pass");
            using var bytes=new MemoryStream();
            using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,ordinal);
            bytes.Position=0;WorkspaceHostClockJournal decoded;
            using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))decoded=WorkspaceHostClockJournal.Read(reader,ordinal);
            var replay=decoded.Replay();var replayOrdinal=0;var restored=new Sys4Vm();restored.StartRootScript(script,"GRAPHICS_WAIT.BIN");
            restored.TimerState.AdvanceHostTime(100);restored.TimerState.AttachNativeClock(replay.Bind(()=>replayOrdinal));
            restored.AttachNativeInputHost(replay.BindInput(()=>replayOrdinal));
            var restoredHost=new Host(restored.TransitionState){Movies=movies,Setting=setting};restoredHost.State.BeginManager(true);
            restoredHost.State.ReportOtherManagerPending(graphics);restoredHost.State.EndManager();restored.AttachNativeGraphicsWaitHost(restoredHost);
            restored.TransitionState.SetNative24E(noSkip);restored.NativeHostFlagsA5198=0x200;
            restored.StepFrame(100);replayOrdinal++;restored.StepFrame(100);
            if(busy&&!skipped)
            {
                restoredHost.State.BeginManager(true);restoredHost.State.EndManager();restoredHost.Movies=false;
                replayOrdinal++;restored.StepFrame(100);
            }
            replayOrdinal++;var replayTrace=restored.StepFrame(100);replay.RequireConsumed();
            Check(replayTrace.StopReason==Sys4VmStopReason.Completed&&restored.TryGetGlobalInteger(7,out value)&&value==42&&
                restored.TimerState.VirtualTimeMilliseconds==vm.TimerState.VirtualTimeMilliseconds&&
                restored.NativeHostFlagsA5198==vm.NativeHostFlagsA5198&&restored.NativeInputCallbacks!.PendingMask==vm.NativeInputCallbacks.PendingMask&&
                restored.RandomState==random&&restoredHost.Calls.SequenceEqual(host.Calls),"fresh serialized clock/input replay matches VM, manager order, shared flags and RNG");
            Check(input.Reads==(polled?1:0),"replay makes no physical input calls");
        }
        var legacy=new Sys4Vm();legacy.Start(script);
        Check(legacy.StepFrame(100).StopReason==Sys4VmStopReason.Completed&&legacy.TryGetGlobalInteger(7,out _),"v1-v4 legacy timing retained until recorded policy activation");
        var rejected=false;
        try{legacy.AttachNativeGraphicsWaitHost(new Host());}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"legacy session cannot attach unrecorded graphics wait policy");
        File.WriteAllText(Path.Combine(output,"native-graphics-wait-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="Kamidori delay/force/manager pending state and actual VM21C ordering, unsigned clocks, detached/ambient channels, native skip guards and manager/movie order",
            remaining="coupled retained channels, reached movie pending owner, full native clock/input/audio/save policy and temporal rendered parity"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
