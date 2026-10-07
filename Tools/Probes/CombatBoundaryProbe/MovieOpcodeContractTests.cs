using Kamidori.Scripting;

internal static class MovieOpcodeContractTests
{
    private sealed class Backend : ISys4MovieRuntime, ISys4MovieHostWork,ISys4AuthoredMoviePass
    {
        internal readonly List<string> Calls = new();
        public bool HasPendingHostWork {get;set;}
        public bool DeferInstructionContinuation {get;set;}
        public List<int> ManagerCallCounts {get;}=new();
        public void Load(int resourceId,int surfaceId) => Calls.Add($"load:{resourceId}:{surfaceId}");
        public void Configure(int surfaceId,int flags,Sys4AudioState audio) => Calls.Add($"configure:{surfaceId}:{flags}");
        public void Schedule(int surfaceId,int flags,int rawDelay) => Calls.Add($"schedule:{surfaceId}:{flags}:{rawDelay}");
        public double QueryCurrentSeconds(int surfaceId) { Calls.Add("current"); return .1239; }
        public double QueryStopSeconds(int surfaceId) { Calls.Add("stop"); return .9970056; }
        public void Update(uint clock,bool startEligible) { ManagerCallCounts.Add(Calls.Count); }
    }
    internal static void Run(Sys4Header header,string output)
    {
        var cases=0;
        void Check(bool ok,string message) { cases++; if(!ok)throw new InvalidOperationException(message); }
        Sys4Argument Lit(int n)=>new(0,unchecked((uint)n));
        var bad=new Sys4Argument(12,999);
        Sys4Script Script(uint opcode, params Sys4Argument[] args)=>new(header,new[]{
            new Sys4Instruction(Sys4Header.Size,opcode,"movie-contract",args),
            new Sys4Instruction(Sys4Header.Size+4+args.Length*8,2,"return",Array.Empty<Sys4Argument>())},Sys4Header.Size+8+args.Length*8);
        var vm=new Sys4Vm();var backend=new Backend();vm.MovieRuntime=backend;
        var rng=vm.RandomState;
        var trace=vm.Run(Script(0x236,bad,Lit(43),bad,bad));
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&trace.StopLabel.Contains("destination")&&
            vm.RenderState.MovieState.TryGet(43,out _)&&backend.Calls.Count==0,"Allocation/destination precedence differs.");
        vm.RenderState.CreateTexture(43,304,304,0);
        trace=vm.Run(Script(0x236,Lit(17),Lit(43),bad,Lit(0)));
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&backend.Calls.SequenceEqual(new[]{"load:17:43"}),"Flags evaluated before load.");
        backend.Calls.Clear();
        trace=vm.Run(Script(0x236,Lit(18),Lit(43),Lit(2),bad));
        Check(trace.StopReason==Sys4VmStopReason.InvalidOperand&&backend.Calls.SequenceEqual(new[]{"load:18:43","configure:43:2"}),"Delay evaluated before configure.");
        backend.Calls.Clear();
        trace=vm.Run(Script(0x236,Lit(19),Lit(43),Lit(2),Lit(-1)));
        Check(trace.StopReason==Sys4VmStopReason.Completed&&backend.Calls.SequenceEqual(new[]{"load:19:43","configure:43:2","schedule:43:2:-1"}),"Movie order/raw delay differs.");
        foreach(var opcode in new[]{0x23Eu,0x23Fu})
        {
            backend.Calls.Clear();vm.SetLocalInteger(0,44);
            trace=vm.Run(Script(opcode,new(9,0),new(9,0)));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(0,out var value)&&value==-1&&backend.Calls.Count==0,"Absent query evaluated backend.");
            vm.SetLocalInteger(0,43);
            trace=vm.Run(Script(opcode,new(9,0),new(9,0)));
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(0,out value)&&value==(opcode==0x23E?123:997),"Query alias or conversion differs.");
        }
        Check(vm.RandomState==rng,"Movie hooks advanced RNG.");
        backend.HasPendingHostWork=true;backend.Calls.Clear();
        vm.StartRootScript(Script(0x55,new(3,42),Lit(17)),"host-barrier");
        trace=vm.StepFrame();
        Check(trace.StopLabel=="movie-host-work"&&trace.ExecutedInstructionCount==0&&
            !vm.TryGetGlobalInteger(42,out _)&&backend.Calls.Count==0,"Host work executed/published script state prematurely.");
        backend.HasPendingHostWork=false;trace=vm.StepFrame();
        Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(42,out var stored)&&stored==17,
            "Completed host work failed to resume same instruction.");
        backend.DeferInstructionContinuation=true;backend.Calls.Clear();backend.ManagerCallCounts.Clear();
        vm.RenderState.CreateTexture(44,1,1,0);vm.RenderState.CreateTexture(46,1,1,0);
        var sequence=new List<Sys4Instruction>();var offset=Sys4Header.Size;
        void Add(uint op,params Sys4Argument[] operands)
        {sequence.Add(new Sys4Instruction(offset,op,"authored-pass-test",operands));offset+=4+operands.Length*8;}
        Add(0x236,Lit(13419),Lit(43),Lit(0),Lit(0));
        for(var n=0;n<600;n++)Add(0x55,new(9,0),Lit(n));
        Add(0x236,Lit(13422),Lit(44),Lit(0),Lit(0));Add(0x236,Lit(13412),Lit(46),Lit(0),Lit(100));
        Add(0xC8,Lit(16));Add(2);
        vm.StartRootScript(new Sys4Script(header,sequence,offset),"BTL.BIN");
        trace=vm.StepFrame(500);
        Check(trace.StopReason==Sys4VmStopReason.StepLimit&&backend.ManagerCallCounts.SequenceEqual(new[]{0}),
            "Initial manager boundary differed.");
        trace=vm.StepFrame(500);
        Check(trace.StopOpcode==0xC8&&backend.ManagerCallCounts.Count==1&&backend.Calls.Count==9,
            "Budget continuation started a partial movie setup.");
        trace=vm.StepFrame(500);
        Check(trace.StopReason==Sys4VmStopReason.Completed&&backend.ManagerCallCounts.SequenceEqual(new[]{0,9}),
            "Authored wait failed to resume complete movie manager pass.");
        vm.MovieRuntime=null;trace=vm.Run(Script(0x236,Lit(19),Lit(43),Lit(2),Lit(0)));
        Check(trace.StopReason==Sys4VmStopReason.UnsupportedOpcode,"Unattached movie backend hid frontier.");
        File.WriteAllText(Path.Combine(output,"movie-opcode-contract.txt"),$"PASS\ncases={cases}\n");
    }
}
