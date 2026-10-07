using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeAudioJournalTests
{
    private sealed class Backend : ISys4NativeBgmFadeBackend
    {
        internal int Base=7500,Physical=7500,Calls;
        internal bool Playing;
        public int ReadStoredBaseVolume(){Calls++;return Base;}
        public void SetBaseAndPhysicalVolume(int volume){Calls++;Base=Physical=volume;}
        public void StoreBaseVolume(int volume){Calls++;Base=volume;}
        public void ApplyPhysicalVolume(int volume){Calls++;Physical=volume;}
        public void Start(int soundId,int loopMode){Calls++;Playing=true;}
        public bool IsPlaying(){Calls++;return Playing;}
        public void Stop(){Calls++;Playing=false;}
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native audio journal: "+name);}
        void Reject(Action action,string name)
        {try{action();}catch(Exception e)when(e is InvalidDataException or EndOfStreamException){checks++;return;}throw new InvalidOperationException(name);}
        var input=0;uint host=100;var backend=new Backend();var voiceQueries=0;
        var (journal,clock)=WorkspaceHostClockJournal.Record(0,1000,()=>host,_=>throw new InvalidOperationException("Unexpected sleep"));
        var bound=clock.BindBgm(()=>input,backend);
        var fade=new Sys4NativeBgmFade(bound){DesiredTrack=29,LoopMode=1};
        clock.Observe(input,WorkspaceHostClockJournal.Purpose.Manager);
        fade.Start(5000,1);
        Check(backend.Base==7500&&backend.Physical==0&&backend.Playing,"actual ordered zero onset");
        host=111;input=1;clock.Observe(input,WorkspaceHostClockJournal.Purpose.Manager);
        fade.Advance(99);
        Check(backend.Base==7500&&backend.Physical==3750&&fade.SourceFactor==5000,"actual physical duck retains base");
        Check(!clock.VoiceEnded(input,()=>{voiceQueries++;return false;}),"actual running voice query");
        Check(clock.VoiceEnded(input,()=>{voiceQueries++;return true;}),"actual ended voice query");
        fade.Start(10000,1);fade.Advance(99);
        Check(backend.Physical==7500&&voiceQueries==2&&clock.Time==1011,"actual restore and no time age from audio");
        using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))journal.Write(writer,2);
        var serialized=bytes.ToArray();
        WorkspaceHostClockJournal Decode(byte[] data)
        {using var stream=new MemoryStream(data);using var reader=new BinaryReader(stream);return WorkspaceHostClockJournal.Read(reader,2);}
        var decoded=Decode(serialized);var replay=decoded.Replay();input=0;
        var physicalCalls=backend.Calls;
        // Even a supplied physical backend must receive no calls during replay.
        var restored=new Sys4NativeBgmFade(replay.BindBgm(()=>input,backend)){DesiredTrack=29,LoopMode=1};
        replay.Observe(input,WorkspaceHostClockJournal.Purpose.Manager);restored.Start(5000,1);
        input=1;replay.Observe(input,WorkspaceHostClockJournal.Purpose.Manager);restored.Advance(99);
        Check(!replay.VoiceEnded(input,()=>throw new InvalidOperationException("Replay queried voice")),"recorded false voice completion");
        Check(replay.VoiceEnded(input,()=>throw new InvalidOperationException("Replay queried voice")),"recorded true voice completion");
        restored.Start(10000,1);restored.Advance(99);replay.RequireConsumed();
        Check(restored.Progress==fade.Progress&&restored.SourceFactor==fade.SourceFactor&&
            restored.LastAppliedPhysicalVolume==fade.LastAppliedPhysicalVolume&&replay.Time==clock.Time&&
            backend.Calls==physicalCalls,"fresh replay fade state, clock and zero physical calls");
        var wrong=decoded.Replay();Reject(()=>wrong.BindBgm(()=>0).ReadStoredBaseVolume(),"cross-family order must reject");
        wrong=decoded.Replay();wrong.Observe(0,WorkspaceHostClockJournal.Purpose.Manager);
        Reject(()=>wrong.BindBgm(()=>0).ApplyPhysicalVolume(7500),"wrong command order must reject");
        foreach(var length in new[]{0,1,10,serialized.Length-1})Reject(()=>Decode(serialized.AsSpan(0,length).ToArray()),"truncated audio journal");
        var (commands,commandClock)=WorkspaceHostClockJournal.Record(0,0,()=>0,_=>{});
        var commandBackend=commandClock.BindBgm(()=>0,backend);
        commandBackend.SetBaseAndPhysicalVolume(int.MinValue);commandBackend.StoreBaseVolume(int.MaxValue);
        commandBackend.ApplyPhysicalVolume(-1);commandBackend.Start(-29,int.MinValue);commandBackend.Stop();
        Check(backend.Base==int.MaxValue&&backend.Physical==-1&&!backend.Playing,"signed payloads retain bit patterns");
        using var commandBytes=new MemoryStream();using(var writer=new BinaryWriter(commandBytes,System.Text.Encoding.UTF8,true))commands.Write(writer,0);
        var commandData=commandBytes.ToArray();var commandReplay=Decode(commandData).Replay();var replayBackend=commandReplay.BindBgm(()=>0);
        Reject(()=>replayBackend.SetBaseAndPhysicalVolume(0),"changed signed command rejects");
        commandReplay=Decode(commandData).Replay();replayBackend=commandReplay.BindBgm(()=>0);
        replayBackend.SetBaseAndPhysicalVolume(int.MinValue);replayBackend.StoreBaseVolume(int.MaxValue);
        replayBackend.ApplyPhysicalVolume(-1);replayBackend.Start(-29,int.MinValue);replayBackend.Stop();commandReplay.RequireConsumed();
        Check(true,"all signed commands fresh replay");
        // Header21 bytes, each ordinary record9 bytes. Start/loop must form a pair.
        var malformed=(byte[])commandData.Clone();malformed[21+3*9+4]=(byte)WorkspaceHostClockJournal.Purpose.BgmStartLoop;
        Reject(()=>Decode(malformed),"orphan start loop rejects");
        malformed=(byte[])commandData.Clone();malformed[21+4*9+4]=(byte)WorkspaceHostClockJournal.Purpose.BgmStop;
        Reject(()=>Decode(malformed),"missing start loop rejects");
        File.WriteAllText(Path.Combine(output,"native-audio-journal-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="combined exact clock/audio order, real backend invocation, physical-query playback completion, signed request payloads, serialized device-free replay and corruption rejection",
            remaining="GameSession/save-policy activation, Unity PCM binding and actual audible comparison"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
