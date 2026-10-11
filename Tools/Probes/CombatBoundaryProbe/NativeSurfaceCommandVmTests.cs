using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeSurfaceCommandVmTests
{
    private sealed class Input : ISys4NativeFlaggedInputHost
    {
        public uint ReadHeldActionMask()=>0;
        public uint ReadFlaggedActionMask()=>0;
        public uint ReadConsumingActionMask()=>0;
        public void ConsumeEdges(){}
    }
    private sealed class WaitHost : ISys4NativeGraphicsOwnerHost
    {
        internal readonly Sys4NativeGraphicsWaitState State;
        public Sys4NativeGraphicsWaitState GraphicsState=>State;
        internal WaitHost(Sys4Vm vm)=>State=new(vm.TransitionState);
        public bool QueryGraphicsPending()=>State.QueryPending();
        public bool QueryMoviesPending()=>false;
        public int ReadEffectSkipOnClick()=>0;
        public void RequestForceCompletion()=>State.RequestForceCompletion();
        public void UpdateForcedManagers(){State.BeginManager(true);State.EndManager();}
        public void CompleteMovieEffects(){}
    }
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native surface VM: "+label);}
        void Reject(Action action,string label){var rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,label);}
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        Sys4Script Script(int opcode,params int[] values)=>new(header,new[]{
            new Sys4Instruction(60,(uint)opcode,"numeric-fixture",values.Select(L).ToArray()),
            new Sys4Instruction(60+4+8*values.Length,2,"end",Array.Empty<Sys4Argument>())},64+8*values.Length);
        var vm=new Sys4Vm();vm.StartRootScript(Script(0x223,-7,70,-11,2,21,3,-40,80),"SURFACE_FIXTURE.BIN");
        var host=new WaitHost(vm);var queue=new Sys4NativeSurfaceTransitionQueue(host.State);
        var preparations=new List<int>();
        var preparationCounts=new List<int>();var failPreparation=false;
        Action<int> prepare=id=>{preparationCounts.Add(queue.Count);if(failPreparation)throw new InvalidOperationException("fixture preparation failure");preparations.Add(id);};
        Reject(()=>vm.AttachNativeSurfaceTransitionQueue(queue,prepare),"unrecorded activation rejected");
        var (journal,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("Unexpected sleep"));
        vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
        Reject(()=>vm.AttachNativeSurfaceTransitionQueue(queue,prepare),"missing input/wait rejected");
        vm.AttachNativeInputHost(clock.BindInput(()=>0,new Input()));
        Reject(()=>vm.AttachNativeSurfaceTransitionQueue(queue,prepare),"missing wait rejected");
        vm.AttachNativeGraphicsWaitHost(host);
        Reject(()=>vm.AttachNativeSurfaceTransitionQueue(new Sys4NativeSurfaceTransitionQueue(new()),prepare),"foreign graphics owner rejected");
        vm.AttachNativeSurfaceTransitionQueue(queue,prepare);
        Reject(()=>vm.AttachNativeSurfaceTransitionQueue(queue,prepare),"duplicate attachment rejected");
        var rng=vm.RandomState;vm.StepFrame(1);
        var command=queue.OrderedCommands.Single();
        Check(command.Key==-7&&command.Surface10==70&&command.FirstA14==-11&&command.CountA1C==2&&
            command.FirstB18==21&&command.CountB20==3&&command.Delay8==-40&&command.DurationC==80&&command.Start4==0,"actual223 eight signed operands");
        Check(preparationCounts.SequenceEqual(new[]{0})&&preparations.SequenceEqual(new[]{70})&&host.State.DirtyB574==1,"new record initialization dirties native owner");
        Check(vm.EntryControlState.Progress==17&&vm.SceneEntityState.Composition223CallCount==0,"native branch avoids compatibility entity state");
        Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"enqueue preserves RNG");
        // Replacement must still prepare the target, but does not initialize/dirty a new record.
        host.State.BeginManager(true);host.State.EndManager();
        queue.Visit(-7,123);
        var replacementVm=new Sys4Vm(); // Verify legacy behavior independently of the native policy.
        replacementVm.StartRootScript(Script(0x223,-7,71,1,2,3,4,5,6),"LEGACY_SURFACE.BIN");
        replacementVm.StepFrame(1);
        Check(replacementVm.SceneEntityState.Composition223CallCount==1,"legacy223 replay remains intact");
        vm.StartRootScript(Script(0x223,-7,71,1,2,3,4,5,6),"SURFACE_REPLACE.BIN");
        vm.StepFrame(1);
        command=queue.OrderedCommands.Single();
        Check(command.Surface10==71&&command.Start4==0&&command.FirstA14==1&&command.CountA1C==2&&
            command.FirstB18==3&&command.CountB20==4&&command.Delay8==5&&command.DurationC==6&&
            preparationCounts.Last()==1&&preparations.Last()==71&&host.State.DirtyB574==1,"actual223 same-key replacement after target preparation dirties B574 (004863C5)");
        queue.Visit(-7,123);failPreparation=true;var dirtyBeforeFailure=host.State.DirtyB574;
        vm.StartRootScript(Script(0x223,-7,72,1,2,3,4,5,6),"SURFACE_FAILED_REPLACE.BIN");
        var threw=false;
        try{vm.StepFrame(1);}catch(InvalidOperationException error)when(error.Message=="fixture preparation failure"){threw=true;}
        Check(threw&&queue.OrderedCommands.Single().Start4==123&&host.State.DirtyB574==dirtyBeforeFailure,"preparation failure retains previous command and dirty state");
        var dirtyBeforeClear=host.State.DirtyB574;
        vm.SceneObjectRegistryState.AddRoot(99).AddChild(100);
        vm.StartRootScript(Script(0x224),"SURFACE_CLEAR.BIN");vm.StepFrame(1);
        Check(queue.Count==0&&host.State.DirtyB574==dirtyBeforeClear,"native224 clears queue without dirtying");
        Check(vm.SceneObjectRegistryState.NativeTopLevelCount==1&&vm.SceneObjectRegistryState.ResetCount==0,"native224 does not retire object registry");
        Check(vm.EntryControlState.Progress==1&&vm.RandomState==rng,"native224 progress/RNG");
        vm.StartRootScript(Script(0x224),"SURFACE_EMPTY_CLEAR.BIN");vm.StepFrame(1);
        Check(queue.Count==0&&host.State.DirtyB574==dirtyBeforeClear,"repeated native empty clear");
        // Direct same-owner queue replacement exercises successful replacement preparation.
        queue.Enqueue(-7,70,1,1,2,1,0,20,preparations.Add);queue.Visit(-7,100);
        host.State.BeginManager(true);host.State.EndManager();
        queue.Enqueue(-7,71,3,4,5,6,7,8,preparations.Add);
        Check(queue.Count==1&&queue.OrderedCommands.Single().Start4==0&&host.State.DirtyB574==1,"successful same-key replacement dirties B574 unconditionally (004863C5;corrects the creation-only rule)");
        vm.StartRootScript(Script(0x223,1,2),"MALFORMED_SURFACE.BIN");var trace=vm.StepFrame(1);
        Check(queue.Count==1&&trace.StopReason!=Sys4VmStopReason.Completed,"malformed223 does not publish partial command");
        replacementVm.SceneObjectRegistryState.AddRoot(99);
        replacementVm.StartRootScript(Script(0x224),"LEGACY_CLEAR.BIN");replacementVm.StepFrame(1);
        Check(replacementVm.SceneObjectRegistryState.NativeTopLevelCount==0&&replacementVm.SceneObjectRegistryState.ResetCount==1,"legacy224 replay remains intact");
        File.WriteAllText(Path.Combine(output,"native-surface-command-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="Actual VM223/224 separate queue ownership, recorded-policy rejection, target preparation ordering, signed operands, unconditional 004863C5 B574 dirty state, RNG and legacy replay preservation",
            remaining="actual target preparation failure policy, full manager/view/movie/session-save activation and native-video acceptance"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
