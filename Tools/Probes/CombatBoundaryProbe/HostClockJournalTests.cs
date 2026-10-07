using System.Text.Json;
using Kamidori.Runtime;

internal static class HostClockJournalTests
{
    public static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Host-clock journal: "+name);}
        void Reject(Action action,string name)
        {
            var rejected=false;
            try{action();}catch(Exception exception)when(exception is InvalidDataException or ArgumentException or EndOfStreamException)
            {rejected=true;}
            Check(rejected,name);
        }
        using var bytes=new MemoryStream();
        var physical=uint.MaxValue-15;var sleeps=new List<uint>();var sampleCount=0;
        var (journal,clock)=WorkspaceHostClockJournal.Record(5,136531,()=>{sampleCount++;return physical;},sleeps.Add);
        physical+=4;
        Check(clock.Observe(5,WorkspaceHostClockJournal.Purpose.Manager)==136535,"activation translates origin");
        physical+=2;
        Check(clock.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin)==136537,"origin sampled within same input");
        clock.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,3);
        Check(clock.Time==136537&&sleeps.SequenceEqual(new[]{3u}),"sleep does not invent elapsed");
        physical=5;
        Check(clock.Observe(6,WorkspaceHostClockJournal.Purpose.Manager)==136552,"uint clock wrap");
        clock.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,0);
        physical=12;
        Check(clock.Observe(6,WorkspaceHostClockJournal.Purpose.SystemClock)==136559,"clock read includes actual elapsed");
        Check(journal.Count==6&&sampleCount==5,"one anchor plus actual samples only");
        using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,6);
        bytes.Position=0;
        WorkspaceHostClockJournal restored;
        using(var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true))restored=WorkspaceHostClockJournal.Read(reader,6);
        var replay=restored.Replay();
        Check(replay.Observe(5,WorkspaceHostClockJournal.Purpose.Manager)==136535,"fresh replay manager");
        Check(replay.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin)==136537,"fresh replay origin");
        replay.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,3);
        Check(replay.Observe(6,WorkspaceHostClockJournal.Purpose.Manager)==136552,"fresh replay wrapped sample");
        replay.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,0);
        Check(replay.Observe(6,WorkspaceHostClockJournal.Purpose.SystemClock)==136559&&replay.Time==clock.Time,"fresh replay final time");
        replay.RequireConsumed();Check(sleeps.Count==2&&sampleCount==5,"replay performs no host calls");
        Reject(()=>replay.Observe(6,WorkspaceHostClockJournal.Purpose.Manager),"missing sample");
        Reject(()=>restored.Replay().RequireConsumed(),"surplus samples");
        Reject(()=>restored.Replay().Observe(4,WorkspaceHostClockJournal.Purpose.Manager),"before activation");
        Reject(()=>restored.Replay().Observe(5,WorkspaceHostClockJournal.Purpose.SystemClock),"purpose mismatch");
        var wrongSleep=restored.Replay();wrongSleep.Observe(5,WorkspaceHostClockJournal.Purpose.Manager);
        wrongSleep.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin);
        Reject(()=>wrongSleep.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,4),"duration mismatch");
        Check(journal.Count==6,"failed replay does not modify journal");
        foreach(var duration in new[]{-1,int.MinValue,10,int.MaxValue})
            Reject(()=>clock.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,duration),"unsupported DWORD short sleep");
        foreach(var duration in new[]{-1,0,5,int.MaxValue})
            Reject(()=>clock.Sleep(6,WorkspaceHostClockJournal.Purpose.CompletionTail,duration),"invalid tail");
        Check(journal.Count==6&&sleeps.Count==2,"invalid sleeps create no side effects");
        // Mutate format fields independently; reject before returning a usable clock.
        var serialized=bytes.ToArray();
        foreach(var change in new (int Offset,int Width,long Value)[]{(0,1,2L),(1,4,-1L),(1,4,7L),(17,4,-1L),(17,4,100001L),
            (21,4,4L),(25,1,255L),(39,4,4L),(48,4,7L)})
        {
            var corrupt=(byte[])serialized.Clone();
            for(var n=0;n<change.Width;n++)corrupt[change.Offset+n]=(byte)(change.Value>>(n*8));
            Reject(()=>{using var reader=new BinaryReader(new MemoryStream(corrupt));WorkspaceHostClockJournal.Read(reader,6);},"invalid serialized field");
        }
        for(var length=0;length<serialized.Length;length++)
            Reject(()=>{using var reader=new BinaryReader(new MemoryStream(serialized,0,length));WorkspaceHostClockJournal.Read(reader,6);},"truncated journal");
        physical=100000;
        var resumed=replay.Resume(6,()=>{sampleCount++;return physical;},sleeps.Add);
        Check(resumed.Time==136559&&resumed.NativeSample==100000,"restore rebases physical uptime without aging gameplay");
        physical+=7;
        Check(resumed.Observe(7,WorkspaceHostClockJournal.Purpose.Manager)==136566,"resumed elapsed starts at new physical origin");
        var twice=restored.Replay();
        twice.Observe(5,WorkspaceHostClockJournal.Purpose.Manager);
        twice.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin);
        twice.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,3);
        twice.Observe(6,WorkspaceHostClockJournal.Purpose.Manager);
        twice.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,0);
        twice.Observe(6,WorkspaceHostClockJournal.Purpose.SystemClock);
        Check(twice.Observe(7,WorkspaceHostClockJournal.Purpose.Manager)==136566,"fresh replay crosses recorded restore boundary");
        twice.RequireConsumed();
        Reject(()=>twice.Observe(7,WorkspaceHostClockJournal.Purpose.Rebase),"rebase cannot masquerade as time sample");
        // A save taken immediately after restoration can end with only a rebase.
        var paused=twice.Resume(7,()=>200000,sleeps.Add);
        Check(paused.Time==136566,"second restore keeps VM time");
        var endOnly=restored.Replay();
        endOnly.Observe(5,WorkspaceHostClockJournal.Purpose.Manager);
        endOnly.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin);
        endOnly.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,3);
        endOnly.Observe(6,WorkspaceHostClockJournal.Purpose.Manager);
        endOnly.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,0);
        endOnly.Observe(6,WorkspaceHostClockJournal.Purpose.SystemClock);
        endOnly.Observe(7,WorkspaceHostClockJournal.Purpose.Manager);
        endOnly.RequireConsumed(7);
        Check(endOnly.Time==136566,"end-boundary rebase fully consumed");
        using var resumedBytes=new MemoryStream();
        using(var writer=new BinaryWriter(resumedBytes,System.Text.Encoding.UTF8,true))restored.Write(writer,7);
        resumedBytes.Position=0;
        WorkspaceHostClockJournal fresh;
        using(var reader=new BinaryReader(resumedBytes,System.Text.Encoding.UTF8,true))fresh=WorkspaceHostClockJournal.Read(reader,7);
        var freshReplay=fresh.Replay();
        freshReplay.Observe(5,WorkspaceHostClockJournal.Purpose.Manager);
        freshReplay.Observe(5,WorkspaceHostClockJournal.Purpose.SleepOrigin);
        freshReplay.Sleep(5,WorkspaceHostClockJournal.Purpose.CompletionTail,3);
        freshReplay.Observe(6,WorkspaceHostClockJournal.Purpose.Manager);
        freshReplay.Sleep(6,WorkspaceHostClockJournal.Purpose.ShortSleep,0);
        freshReplay.Observe(6,WorkspaceHostClockJournal.Purpose.SystemClock);
        freshReplay.Observe(7,WorkspaceHostClockJournal.Purpose.Manager);
        freshReplay.RequireConsumed(7);
        Check(freshReplay.Time==136566&&fresh.Count==9,"serialized resume and end boundaries replay independently");
        var callsBeforeInvalidResume=sampleCount;
        Reject(()=>freshReplay.Resume(6,()=>{sampleCount++;return physical;},sleeps.Add),"regressed resume rejected");
        Check(sampleCount==callsBeforeInvalidResume&&fresh.Count==9,"invalid resume performs no host observation");
        File.WriteAllText(Path.Combine(output,"host-clock-journal-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,observations=journal.Count,replayHostCalls=0,
            legacySaveVersions="v1-v4 unchanged",saveV5Integrated=false,productionAttached=false},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
