using System.Globalization;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class VmCost902Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Cost902: "+why);}
        long now=0;
        var probe=new Sys4VmFrameCostProbe902(()=>now,()=>new(true,0,0,0,1),1000);
        using(probe.Enter())
        {
            now=3;probe.BeginLoop();now=5;long began=probe.BeginOperation();now=12;probe.Kernel(began);
            now=14;began=probe.BeginOperation();now=22;probe.Managed(began,"NUMERIC902.BIN",0x137,60);
            probe.Trace("NUMERIC902.BIN",2,68,"completed",2);now=30;
        }
        var sample=probe.Last;
        Check(sample.TotalMs==30&&sample.PreLoopMs==3&&sample.KernelMs==7&&sample.ManagedMs==8&&sample.LoopOverheadMs==12,"nonoverlapping independently controlled wall phases");
        Check(sample.AccountingValid&&sample.HasTrace&&sample.Instructions==2&&sample.MaxManagedOpcode==0x137,"trace and slow-handler metadata");
        Check(probe.Samples.Count==1&&probe.Dropped==0&&sample.CpuStatus=="available"&&sample.CpuUserMs==0,"known zero CPU is distinct from missing counters");
        using(probe.Enter())
        {
            now=33;probe.BeginLoop();long began=probe.BeginOperation();
            using(probe.Enter()){now=37;Check(probe.BeginOperation()==-1,"nested work not double counted");probe.Trace("INNER.BIN",2,60,"inner",1);}
            now=40;probe.Managed(began,"OUTER.BIN",3,60);probe.Trace("OUTER.BIN",2,68,"outer",1);now=45;
        }
        Check(probe.Passes==2&&probe.Last.NestedPasses==1&&probe.Last.Source=="OUTER.BIN"&&probe.Last.ManagedMs==7&&probe.Last.AccountingValid,"nested trace cannot replace outer sample");
        var failedCpu=new Sys4VmFrameCostProbe902(()=>++now,()=>throw new IOException("sensor failure"),1000);
        var failure=new InvalidOperationException("fixture handler failure");Exception? caught=null;
        try{using(failedCpu.Enter())throw failure;}catch(Exception e){caught=e;}
        Check(ReferenceEquals(caught,failure)&&!failedCpu.Last.HasTrace&&failedCpu.Last.CpuUserMs==null&&failedCpu.Last.CpuStatus.Contains("IOException"),"sensor failure remains unknown and does not mask handler exception");
        using(failedCpu.Enter()){failedCpu.Trace("AFTER.BIN",2,60,"completed",0);}
        Check(failedCpu.Passes==2&&failedCpu.Last.HasTrace,"faulted measurement releases its scope");
        var live=Sys4VmFrameCostProbe902.CurrentThread();using(live.Enter()){live.Trace("SELF_THREAD.BIN",2,60,"completed",0);}
        Check(live.Last.CpuStatus=="available"&&live.Last.CpuKernelMs>=0&&live.Last.CpuUserMs>=0&&live.Last.AccountingValid,"actual current-thread query available and monotonic;not native timing proof");
        var culture=CultureInfo.CurrentCulture;
        try{CultureInfo.CurrentCulture=CultureInfo.GetCultureInfo("de-DE");Check(sample.ToTsv().Split('\t').Length==Sys4VmFrameCostProbe902.Sample.Header.Split('\t').Length&&double.Parse(sample.ToTsv().Split('\t')[7],CultureInfo.InvariantCulture)==30,"numeric export independent of host locale");}
        finally{CultureInfo.CurrentCulture=culture;}

        // Existing CanonicalBudget562 arithmetic/operand layout and881's
        // successful non-kernel reset. Pure numeric fixtures, no game content.
        // Header tables retain offsets into the full authentic file, as in881.
        var header=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CALLBACK_LOAD.BIN"))).Header;
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        int at=Sys4Header.Size;var instructions=new List<Sys4Instruction>();
        void Add(uint op,params Sys4Argument[] values){instructions.Add(new(at,op,"numeric-fixture",values));at+=4+8*values.Length;}
        Add(0x55,G(7),L(10));Add(0x50,G(7),G(7),L(1));Add(0x137,L(0));Add(2);
        var script=new Sys4Script(header,instructions,at);
        Check(Sys4NativeIntegerKernel.Available,"native integer module required for enabled-path comparison");
        foreach(bool native in new[]{false,true})foreach(int budget in new[]{1,100000})
        {
            var ordinary=new Sys4Vm{UseNativeIntegerKernel=native};var observed=new Sys4Vm{UseNativeIntegerKernel=native};
            Check(ordinary.ExecutionCostProbe902==null&&observed.ExecutionCostProbe902==null,"default profiling disabled");
            long diagnosticTicks=0;var sensor=new Sys4VmFrameCostProbe902(()=>++diagnosticTicks,()=>new(true,0,0,0,1),1000);
            observed.AttachExecutionCostProbe902(sensor);
            int aQueries=0,bQueries=0;
            var aClock=WorkspaceHostClockJournal.Record(0,0,()=>unchecked((uint)++aQueries),_=>throw new Exception("unexpected sleep"));
            var bClock=WorkspaceHostClockJournal.Record(0,0,()=>unchecked((uint)++bQueries),_=>throw new Exception("unexpected sleep"));
            ordinary.StartRootScript(script,"NUMERIC902.BIN");observed.StartRootScript(script,"NUMERIC902.BIN");
            ordinary.TimerState.AttachNativeClock(aClock.Clock.Bind(()=>0));observed.TimerState.AttachNativeClock(bClock.Clock.Bind(()=>0));
            Sys4VmTrace a,b;
            do
            {
                a=ordinary.StepFrame(budget);b=observed.StepFrame(budget);
                foreach(var property in typeof(Sys4VmTrace).GetProperties())Check(Equals(property.GetValue(a),property.GetValue(b)),"on/off trace: "+property.Name);
                Check(ordinary.CaptureGlobalDataSnapshot().Integers.SequenceEqual(observed.CaptureGlobalDataSnapshot().Integers)&&ordinary.RandomState==observed.RandomState,"on/off globals/knownness/order/RNG");
                Check(aQueries==bQueries&&ordinary.TimerState.VirtualTimeMilliseconds==observed.TimerState.VirtualTimeMilliseconds,"probe does not consume native clock samples");
                Check(sensor.Last.HasTrace&&sensor.Last.AccountingValid&&sensor.Dropped==0,"all actual VM passes captured coherently");
            }while(a.StopReason==Sys4VmStopReason.StepLimit);
            Check(a.StopReason==Sys4VmStopReason.Completed&&observed.TryGetGlobalInteger(7,out int value)&&value==11,"same complete numeric outcome");
            Check((sensor.Samples.Sum(x=>x.KernelCalls)>0)==native&&sensor.Samples.Sum(x=>x.ManagedCalls)>0,"native kernel and ordinary service paths attributed");
            bool refused=false;try{observed.AttachExecutionCostProbe902(sensor);}catch(InvalidOperationException){refused=true;}Check(refused,"probe cannot be replaced on active owner");
            ordinary.RetireNativeIndexedOwners881();observed.RetireNativeIndexedOwners881();Check(ordinary.ReadNativeIndexedOwner881(0)!.Retired&&observed.ReadNativeIndexedOwner881(0)!.Retired,"same service retirement");
        }
        File.WriteAllText(Path.Combine(output,"vm-cost902.json"),JsonSerializer.Serialize(new{status="PASS_DIAGNOSTIC_ACCOUNTING_AND_VM_EQUIVALENCE",checks,scope="Controlled wall/CPU-knownness/nesting/fault accounting plus actual self-thread API and on/off numeric VM/nativekernel/managed/budget/clock/RNG/retirement equivalence. No original gameplay/native performance or Mapoutlier resolution."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS902 diagnostic accounting/self-thread CPU/VM on-off equality:{checks}checks");
    }
}
