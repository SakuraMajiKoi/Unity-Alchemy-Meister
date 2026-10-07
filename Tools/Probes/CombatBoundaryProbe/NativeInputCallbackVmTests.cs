using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeInputCallbackVmTests
{
    private sealed class Host : ISys4NativeInputHost
    {
        internal uint Mask;internal int Polls,Consumes;
        public uint ReadHeldActionMask(){Polls++;return Mask;}
        public void ConsumeEdges()=>Consumes++;
    }
    internal static void Run(Sys4Header header,string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native input VM: "+name);}
        static Sys4Argument Lit(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        Sys4Vm Native(Sys4Script script,Host host)
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"INPUT.BIN");
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));vm.AttachNativeInputHost(host);return vm;
        }
        foreach(var count in new[]{0,1,2,10,31})
        foreach(var mask in new[]{0u,1u,3u,1u<<30,1u<<31,uint.MaxValue})
        {
            var records=new List<Sys4Instruction>();var offset=60;
            void Add(uint op,params Sys4Argument[] args)
            {records.Add(new Sys4Instruction(offset,op,"numeric",args));offset+=4+args.Length*8;}
            Add(0xFE,Lit(count));
            for(var slot=0;slot<32;slot++)Add(0xFB,Lit(slot),Lit(slot<16?497:513));
            Add(0xFF);var dispatchOffset=offset;Add(0x100);Add(0x101);Add(2);
            // Callback targets are disjoint from the registration body.
            records.Add(new Sys4Instruction(2048,0x50,"first",new[]{G(7),G(7),Lit(1)}));
            records.Add(new Sys4Instruction(2076,5,"ret",Array.Empty<Sys4Argument>()));
            records.Add(new Sys4Instruction(2112,0x50,"second",new[]{G(8),G(8),Lit(1)}));
            records.Add(new Sys4Instruction(2140,5,"ret",Array.Empty<Sys4Argument>()));
            var host=new Host{Mask=mask};var vm=Native(new Sys4Script(header,records,2144),host);
            var trace=vm.StepFrame(1000);
            var first=0;var second=0;
            if(mask==0){if(count<16)first++;else second++;}
            else for(var bit=0;bit<count;bit++)if((mask&(1u<<bit))!=0){if(bit<16)first++;else second++;}
            vm.TryGetGlobalInteger(7,out var a);vm.TryGetGlobalInteger(8,out var b);
            Check(trace.StopReason==Sys4VmStopReason.Completed&&a==first&&b==second&&
                trace.SubroutineCallCount==first+second&&trace.ReturnCount==first+second,
                "actual VM multi-bit/neutral returns and bounds");
            Check(host.Polls==1&&host.Consumes==1&&vm.NativeInputCallbacks!.PendingMask==0&&
                vm.NativeInputCallbacks.NativeField71F1C==1,"held and consuming polls distinct, once");
            Check(vm.RandomModuloCount==0,"dispatch does not draw RNG");
        }
        var invalid=new Sys4Script(header,new[]{new Sys4Instruction(60,0xFB,"invalid",new[]{
            Lit(32),new Sys4Argument(1,0)})},80);
        var bad=Native(invalid,new Host());var badTrace=bad.StepFrame(1);
        Check(badTrace.StopReason==Sys4VmStopReason.InvalidOperand&&badTrace.StopLabel.Contains("10005")&&
            bad.EntryControlState.Progress==5,"invalid index rejects before invalid target operand");
        var flush=new Sys4Script(header,new[]{new Sys4Instruction(60,0x101,"flush",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(64,2,"end",Array.Empty<Sys4Argument>())},68);
        var flushHost=new Host();var flushed=Native(flush,flushHost);flushed.NativeHostFlagsA5198=0x08000201;
        flushed.StepFrame(1);
        Check(flushed.NativeHostFlagsA5198==0x201&&flushHost.Consumes==1&&flushed.EntryControlState.Progress==1,
            "flush clears skip only and records native progress");
        // A fresh external child is current native slot+1; retained activation is explicit29.
        var child=new Sys4Script(header,new[]{new Sys4Instruction(60,0xFB,"register",new[]{Lit(7),Lit(9)}),
            new Sys4Instruction(80,2,"end",Array.Empty<Sys4Argument>())},84);
        var call=new Sys4Script(header,new[]{new Sys4Instruction(60,3,"call",new[]{Lit(99)}),
            new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>())},76);
        var caller=Native(call,new Host());caller.ExternalScriptResolver=_=>new Sys4ResolvedScript(99,"CHILD.BIN",child);
        caller.NativeInputCallbacks!.Register(0,7,111);caller.NativeInputCallbacks.Register(1,7,222);
        caller.StepFrame(1);
        Check(caller.NativeInputSlot==1&&caller.NativeInputCallbacks.Target(1,7)==-1&&
            caller.NativeInputCallbacks.Target(0,7)==111,"external load clears child only");
        caller.StepFrame(1);Check(caller.NativeInputCallbacks.Target(1,7)==9,"child registers its bank");
        caller.StepFrame(1);
        Check(caller.NativeInputSlot==0&&caller.NativeInputCallbacks.Target(1,7)==-1&&
            caller.NativeInputCallbacks.Target(0,7)==111,"external return disposes child, preserves parent");
        var activate=new Sys4Script(header,new[]{new Sys4Instruction(60,8,"activate",new[]{Lit(29)}),
            new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>())},76);
        var retained=Native(activate,new Host());retained.NativeContextResolver=_=>new Sys4ResolvedScript(99,"RETAINED.BIN",child);
        retained.NativeInputCallbacks!.Register(29,7,333);retained.StepFrame(1);
        Check(retained.NativeInputSlot==29&&retained.NativeInputCallbacks.Target(29,7)==333,
            "explicit activation preserves loaded callback bank");
        retained.StepFrame(2);
        Check(retained.NativeInputSlot==0&&retained.NativeInputCallbacks.Target(29,7)==9,
            "nonadjacent retained return preserves bank");
        retained.StartRootScript(activate,"NEXT.BIN");
        Check(retained.NativeInputCallbacks.Target(0,7)==-1&&retained.NativeInputCallbacks.Target(29,7)==9,
            "root reload clears root, preserves retained bank");
        // Clock and input share one strict observation order. Replay never polls
        // or consumes the physical host, and input operations do not age time.
        var journalScript=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0xFF,"poll",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(64,0x100,"dispatch",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(68,0x101,"flush",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(128,0x55,"move",new[]{G(7),Lit(3)}),
            new Sys4Instruction(148,5,"return",Array.Empty<Sys4Argument>())},152);
        var journalHost=new Host{Mask=1};var (journal,record)=WorkspaceHostClockJournal.Record(0,0,
            ()=>1000u,_=>throw new Exception("input replay sleep"));
        Sys4Vm Attach(WorkspaceHostClockJournal.Clock clock,ISys4NativeInputHost inputHost)
        {
            var vm=new Sys4Vm();vm.StartRootScript(journalScript,"JOURNAL.BIN");
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));vm.AttachNativeInputHost(inputHost);
            vm.InputState.TrySetNativeActionCount(1);vm.NativeInputCallbacks!.Register(0,0,17);return vm;
        }
        var recorded=Attach(record,record.BindInput(()=>0,journalHost));var recordedTrace=recorded.StepFrame(20);
        Check(journal.Count==3&&record.Time==0&&journalHost.Polls==1&&journalHost.Consumes==1,
            "manager/held/consume journal exact and input does not age clock");
        using var serialized=new MemoryStream();
        using(var writer=new BinaryWriter(serialized,System.Text.Encoding.UTF8,true))journal.Write(writer,0);
        var bytes=serialized.ToArray();serialized.Position=0;
        WorkspaceHostClockJournal fresh;
        using(var reader=new BinaryReader(serialized,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,0);
        var replayClock=fresh.Replay();var replayed=Attach(replayClock,replayClock.BindInput(()=>0));
        var replayTrace=replayed.StepFrame(20);replayClock.RequireConsumed();
        Check(replayTrace.StopReason==recordedTrace.StopReason&&replayTrace.ExecutedInstructionCount==
            recordedTrace.ExecutedInstructionCount&&replayed.TryGetGlobalInteger(7,out var restored)&&restored==3&&
            replayed.TimerState.VirtualTimeMilliseconds==0&&journalHost.Polls==1&&journalHost.Consumes==1,
            "fresh combined clock/input replay reproduces state without host calls");
        var wrong=fresh.Replay();var rejected=false;
        try{wrong.BindInput(()=>0).ReadHeldActionMask();}catch(InvalidDataException){rejected=true;}
        Check(rejected,"input cannot consume manager observation");
        rejected=false;try{fresh.Replay().RequireConsumed();}catch(InvalidDataException){rejected=true;}
        Check(rejected,"surplus input/clock observations rejected");
        bytes[^4]=1; // Last observation is a zero-valued ConsumeInput marker.
        rejected=false;
        using(var corrupt=new BinaryReader(new MemoryStream(bytes)))
            try{WorkspaceHostClockJournal.Read(corrupt,0);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"corrupt consume marker rejected before replay");
        File.WriteAllText(Path.Combine(output,"native-input-callback-vm-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,hostInputJournalIntegrated=true,
            nativeEvidence="00419F90/0041A1F0/0040E6B0/00418360/NativeInputBankLifecycle139",
            legacyPolicy="unchanged",remaining="physical device queue/held owner and versioned session activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
