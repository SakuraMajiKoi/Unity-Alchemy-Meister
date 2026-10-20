using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalBudget562Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("Unexpected resource");
        public VfsEntry Resolve(string id)=>throw new Exception("Unexpected resource");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new Exception("Unexpected resource");
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm{get;}
        internal int Applied,Frames,Visible;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input){Applied++;Vm.InputState.ApplyHostSnapshot(input);}
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){Frames++;Vm.TryGetGlobalInteger(7,out Visible);return null;}
        public void Dispose(){}
    }
    internal static void Run(string output,bool expectGap)
    {
        Directory.CreateDirectory(output);var checks=0;var failures=new List<string>();
        void Check(bool yes,string name){checks++;if(!yes)failures.Add(name);}
        var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
        var header=Sys4Header.Parse(bytes);
        static Sys4Argument L(int n)=>new(0,unchecked((uint)n));static Sys4Argument G(uint n)=>new(3,n);
        var script=new Sys4Script(header,new[]{new Sys4Instruction(60,0x55,"first",new[]{G(7),L(10)}),new Sys4Instruction(80,0x50,"second",new[]{G(7),G(7),L(1)}),new Sys4Instruction(108,2,"end",Array.Empty<Sys4Argument>())},112);
        var vfs=new Vfs();var game=new GameSession(vfs,1){InstructionLimitPerFrame=1};var physical=1000u;var samples=0;
        var recorded=WorkspaceHostClockJournal.Record(0,0,()=>{samples++;return physical++;},_=>throw new Exception("Unexpected sleep"));
        var vm=new Sys4Vm();vm.StartRootScript(script,"NUMERIC562.BIN");vm.TimerState.AttachNativeClock(recorded.Clock.Bind(()=>game.NativeInputOrdinal));var owner=new Owner(vfs,vm);game.AttachCanonicalOwner(owner);
        var rng=vm.RandomState;var first=new Sys4InputSnapshot(true,false,false,false,31,47);
        var one=game.Tick(first);Check(one.Status==GameTickStatus.Advanced&&one.Trace.StopLabel=="step-limit","first chunk exhausted execution budget");
        var rejected=false;try{game.PresentCanonicalFrame();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&owner.Frames==0&&owner.Visible==0,"unfinished first chunk cannot publish partial10");
        var two=game.Tick(new Sys4InputSnapshot(true,false,false,false,99,100));Check(two.Trace.StopLabel=="step-limit","second chunk still awaits authored boundary");
        rejected=false;try{game.PresentCanonicalFrame();}catch(InvalidOperationException){rejected=true;}
        Check(rejected&&owner.Frames==0,"no publication before end boundary");
        var three=game.Tick(default);Check(three.Status==GameTickStatus.Terminal&&three.Trace.StopReason==Sys4VmStopReason.Completed,"numeric burst completes");
        Check(owner.Applied==1&&game.RecordedInputs.Count==1&&game.NativeInputOrdinal==1,"budget continuations share original input pass/ordinal");
        Check(vm.InputState.CursorX==31&&vm.InputState.CursorY==47,"later host snapshots cannot replace input during immediate work");
        game.PresentCanonicalFrame();Check(owner.Frames==1&&owner.Visible==11,"single complete final publication");
        Check(samples==2&&vm.TimerState.VirtualTimeMilliseconds==1,"one native manager sample for entire burst, no repeated host prefix");
        Check(vm.RandomState==rng,"continuation adds no RNG draw");
        // New real host pass after root restart must not inherit continuation.
        vm.StartRootScript(script,"RESTART562.BIN");vm.StepFrame(1);
        Check(samples==3,"root restart resets native continuation ownership");
        game.EndCanonicalSession();
        var legacySamples=0;var legacyClock=WorkspaceHostClockJournal.Record(0,0,()=>{legacySamples++;return (uint)legacySamples;},_=>{});
        var legacy=new Sys4Vm();legacy.StartRootScript(script,"OLD_NATIVE_POLICY.BIN");legacy.TimerState.AttachNativeClock(legacyClock.Clock.Bind(()=>0));
        legacy.StepFrame(1);legacy.StepFrame(1);legacy.StepFrame(1);
        Check(legacySamples==4,"old native policy retains original per-call manager observations; correction is canonical opt-in");
        var status=expectGap?(failures.Count>0?"PASS_GAP_REPRODUCED":"FAIL_GAP_NOT_REPRODUCED"):(failures.Count==0?"PASS":"FAIL");
        File.WriteAllText(Path.Combine(output,"canonical-budget562.json"),JsonSerializer.Serialize(new{status,checks,failures,samples,scope="Actual numeric VM and fake frame owner/native clock: instruction-budget chunks must preserve one host prefix/input ordinal and withhold partial presentation. No GPU/native cadence or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        foreach(var f in failures)Console.WriteLine("CONTRACT GAP: "+f);
        if(status.StartsWith("FAIL"))throw new InvalidOperationException("CanonicalBudget562: "+status);
        Console.WriteLine($"{status} {checks} atomic budget checks; gaps={failures.Count}");
    }
}
