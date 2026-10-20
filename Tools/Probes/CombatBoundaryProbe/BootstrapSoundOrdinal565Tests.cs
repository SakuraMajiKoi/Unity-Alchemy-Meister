using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class BootstrapSoundOrdinal565Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;var samples=0;var ordinal=0;
        void Check(bool condition,string name){checks++;if(!condition)throw new InvalidOperationException("Sound ordinal565: "+name);}
        var bank=new Sys4NativeSoundBankProtocol((_,_)=>throw new Exception("Unexpected invalid channel"),(_,_)=>throw new Exception("Unexpected readiness failure"),(_,_)=>0);
        var record=WorkspaceHostClockJournal.Record(0,0,()=>{samples++;return 100;},_=>throw new Exception("Unexpected sleep"));
        var old=record.Clock.BindSoundPlaying(()=>0,bank);
        ordinal=1;record.Clock.Observe(ordinal,WorkspaceHostClockJournal.Purpose.Manager);
        var rejected=false;try{old.Query(11);}catch(InvalidDataException){rejected=true;}
        Check(rejected,"former constant0 query regresses actual host input epoch");
        var seam=new Sys4CanonicalSession.SoundSeam{Se=new Sys4NativeSeManager(),Protocol=bank};
        var vm=new Sys4Vm();seam.Attach(vm,record.Clock,()=>ordinal,()=>0);
        Check(!vm.AudioState.QueryChannelPlaying(11),"same actual session attach method records query at input1");
        ordinal=2;record.Clock.Observe(ordinal,WorkspaceHostClockJournal.Purpose.Manager);
        Check(!vm.AudioState.QueryChannelPlaying(11),"query tracks subsequent input2 rather than fixed first ordinal");
        Check(samples==3,"Sound query does not fabricate physical clock samples");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))record.Journal.Write(writer,ordinal);
        Check(bytes.Length>0,"ordered query records serialize successfully");
        bytes.Position=0;using var reader=new BinaryReader(bytes,System.Text.Encoding.UTF8,true);var retained=WorkspaceHostClockJournal.Read(reader,2);
        var replay=retained.Replay();ordinal=1;replay.Observe(ordinal,WorkspaceHostClockJournal.Purpose.Manager);
        var replayVm=new Sys4Vm();replayVm.AudioState.AttachNativeSoundPlaying(replay.BindSoundPlaying(()=>ordinal));
        Check(!replayVm.AudioState.QueryChannelPlaying(11),"first recorded raw query replays without physical bank");
        ordinal=2;replay.Observe(ordinal,WorkspaceHostClockJournal.Purpose.Manager);
        Check(!replayVm.AudioState.QueryChannelPlaying(11),"second query input boundary replays");
        Check(replay.IsReplay&&samples==3,"replay consumes no native sample");
        File.WriteAllText(Path.Combine(output,"bootstrap-sound-ordinal565.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Former constant0 ordinal rejected after host input1; actual SoundSeam Attach now records/replays input1 and2 without physical Sound. No first-battle/runtime PCM acceptance."}));
        Console.WriteLine($"PASS {checks} shared Sound input-ordinal checks");
    }
}
