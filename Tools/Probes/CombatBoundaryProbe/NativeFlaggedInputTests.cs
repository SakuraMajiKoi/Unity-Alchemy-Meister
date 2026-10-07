using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeFlaggedInputTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native flagged input: "+name);}
        void Reject(Action action,string name)
        {
            var rejected=false;
            try{action();}catch(Exception exception)when(exception is InvalidDataException or EndOfStreamException)
            {rejected=true;}
            Check(rejected,name);
        }
        var heldPolls=0;var edgePolls=0;
        var device=new Sys4NativeDeviceInput(false,false,()=>{heldPolls++;return 1;},()=>{edgePolls++;return 2;});
        device.CaptureKeyboard(128,256);device.QueueMouseMessage(0,true);device.SkipActive=true;
        Check(device.ReadFlaggedActionMask()==209&&device.QueuedKeyboardEdges==256&&edgePolls==0&&heldPolls==1,
            "flagged held/skip/mouse family preserves keyboard and joystick queued edge families");
        Check(device.ReadFlaggedActionMask()==193&&heldPolls==2&&edgePolls==0,"mouse edge consumes once, held and skip remain");
        Check(device.ReadConsumingActionMask()==322&&edgePolls==1&&device.QueuedKeyboardEdges==0,
            "manager consumes preserved keyboard/controller edges and skip");
        foreach(var cancel in new[]{0,1,2})
        foreach(var unrelated in new[]{0u,1u,64u,128u,0x80000000u})
        {
            var bank=new Sys4NativeInputCallbacks();
            Check(!bank.ProcessFlaggedMask(unrelated,cancel,out var cleared)&&!cleared&&
                bank.NativeField71F28==(cancel==0?0:1),"idle arms cancellation phase only when configured");
            Check(!bank.ProcessFlaggedMask(16,cancel,out cleared)&&!cleared&&
                bank.NativeField71F28==(cancel==0?0:2)&&bank.PendingMask==(cancel==0?(unrelated|16):unrelated),
                "confirm removed before opcode and armed phase transitions to2");
            var callback=bank.ProcessFlaggedMask(0,cancel,out cleared);
            Check(callback==(cancel==2)&&cleared==(cancel!=0)&&bank.NativeField71F28==0,
                "release clears skip and requests setting callback only for configured2");
            bank.FinishFlush();
            Check(bank.PendingMask==0&&bank.NativeField71F28==0&&bank.NativeField71F1C==1,
                "101 flush shares cancellation phase owner");
        }
        // Record every actual poll, compress storage only. No polling omission.
        var live=new Sys4NativeDeviceInput(false,false);live.CaptureKeyboard(8,32);
        uint physical=20;var samples=0;var inputIndex=0;
        var (journal,clock)=WorkspaceHostClockJournal.Record(0,100,()=>{samples++;return physical;},_=>{});
        var host=(ISys4NativeFlaggedInputHost)clock.BindInput(()=>inputIndex,live);
        const int repetitions=200000;
        for(var index=0;index<repetitions;index++)Check(host.ReadFlaggedActionMask()==8,"every flagged sample retained");
        Check(journal.Count==1&&live.HeldPollCount==repetitions&&clock.Time==100&&samples==1,
            "200000 genuine polls compress to one run without aging time or exceeding unique observation bound");
        live.QueueMouseMessage(0,true);
        Check(host.ReadFlaggedActionMask()==24&&host.ReadFlaggedActionMask()==8&&journal.Count==3,
            "single queued mouse observation splits repeated run");
        Check(host.ReadConsumingActionMask()==32&&journal.Count==4,"consuming family remains distinct typed observation");
        inputIndex=1;
        Check(host.ReadFlaggedActionMask()==8&&journal.Count==5,"input boundary never merges repeated samples");
        physical=30;clock.Observe(1,WorkspaceHostClockJournal.Purpose.Manager);
        using var stream=new MemoryStream();
        using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))journal.Write(writer,1);
        var bytes=stream.ToArray();stream.Position=0;
        WorkspaceHostClockJournal decoded;
        using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true))decoded=WorkspaceHostClockJournal.Read(reader,1);
        Check(stream.Position==stream.Length,"typed repeated journal consumes exact serialized bytes");
        var replay=decoded.Replay();inputIndex=0;
        var replayHost=(ISys4NativeFlaggedInputHost)replay.BindInput(()=>inputIndex);
        for(var index=0;index<repetitions;index++)Check(replayHost.ReadFlaggedActionMask()==8,"fresh replay preserves each repeated call");
        Reject(()=>replayHost.ReadConsumingActionMask(),"wrong kind does not consume following mouse observation");
        Check(replayHost.ReadFlaggedActionMask()==24&&replayHost.ReadFlaggedActionMask()==8&&
            replayHost.ReadConsumingActionMask()==32,"fresh replay exact family/order/edge results");
        inputIndex=1;Check(replayHost.ReadFlaggedActionMask()==8,"fresh replay distinct input boundary");
        replay.Observe(1,WorkspaceHostClockJournal.Purpose.Manager);replay.RequireConsumed(1);
        Check(replay.Time==110&&samples==2&&live.HeldPollCount==repetitions+3,
            "serialized replay uses no live host polls or consumption");
        var unfinished=decoded.Replay();((ISys4NativeFlaggedInputHost)unfinished.BindInput(()=>0)).ReadFlaggedActionMask();
        Reject(()=>unfinished.RequireConsumed(),"partially consumed repeated run rejects checkpoint");
        var corrupt=(byte[])bytes.Clone();Array.Clear(corrupt,30,4);
        Reject(()=>{using var reader=new BinaryReader(new MemoryStream(corrupt));WorkspaceHostClockJournal.Read(reader,1);},
            "zero repeated count rejects before usable replay");
        for(var length=21;length<34;length++)
            Reject(()=>{using var reader=new BinaryReader(new MemoryStream(bytes,0,length));WorkspaceHostClockJournal.Read(reader,1);},
                "truncated flagged repeated observation rejects");
        File.WriteAllText(Path.Combine(output,"native-flagged-input-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,repetitions,productionActivated=false,vmInstructionPollingIntegrated=false,
            nativeEvidence="NativeWaitInput117/004110F0,NativeWaitInput117/004661C0",
            scope="held/skip/mouse versus full consuming families, shared cancellation phase, typed order/exact repeated observation storage and fresh replay",
            remaining="VM instruction dispatch/callback side effects, physical polling, session/save activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
