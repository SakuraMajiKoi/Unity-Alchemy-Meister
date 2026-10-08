using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class NativeSoundPlayingQueryTests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool condition,string message)
        {checks++;if(!condition)throw new InvalidOperationException("Native Sound query: "+message);}
        var disabled=0;var control=1;var disableReads=0;var controlReads=0;var bankReads=0;
        var values=new int?[13];
        var owner=new Sys4NativeSoundPlayingQuery(()=>{disableReads++;return disabled;},
            ()=>{controlReads++;return control;},channel=>{bankReads++;return values[channel];});
        foreach(var disabledValue in new[]{0,1,-1})
        foreach(var controlValue in new[]{0,1,-1})
        foreach(var backendValue in new int?[]{null,0,1,-7,int.MaxValue})
        {
            disabled=disabledValue;control=controlValue;
            for(var channel=0;channel<13;channel++)
            {
                values[channel]=backendValue;var beforeControls=controlReads;var beforeBanks=bankReads;
                var actual=owner.Query(channel);var expected=disabledValue!=0||controlValue==0?0:backendValue??0;
                Check(actual==expected,"raw backend2460 preserved through native readiness/absent-owner gates");
                Check(controlReads-beforeControls==(disabledValue==0?1:0)&&bankReads-beforeBanks==(disabledValue==0&&controlValue!=0?1:0),"native suppression order avoids unreached field reads");
            }
        }
        disabled=0;control=1;values[11]=-7;
        Check(owner.QueryWrappedPcmBgm(),"PCM wrapper reads same Sound owner/channel11, nonzero raw state");
        values[11]=0;Check(!owner.QueryWrappedPcmBgm(),"PCM wrapper observes current backend completion, not requested BGM identity");
        var previousControls=controlReads;var previousBanks=bankReads;Check(owner.Query(13)==0&&controlReads==previousControls&&bankReads==previousBanks,"out-of-range positive query returns0 before control/bank");
        var negativeRejected=false;try{owner.Query(-1);}catch(NotSupportedException){negativeRejected=true;}
        Check(negativeRejected&&controlReads==previousControls&&bankReads==previousBanks,"negative uncaptured native index fails before bank read");
        disabled=1;Check(owner.Query(-1)==0,"native disabled field suppresses even unknown negative bank");disabled=0;
        var audio=new Sys4AudioState();audio.Play(123,11);audio.Restart(11);
        audio.AttachNativeSoundPlaying(owner);Check(!audio.QueryChannelPlaying(11),"explicit shared owner overrides stale SFX request state");
        values[11]=-7;Check(audio.QueryChannelPlaying(11),"PCM channel11 uses same raw owner as direct Sound query");
        var rejected=false;try{audio.AttachNativeSoundPlaying(owner);}catch(InvalidOperationException){rejected=true;}Check(rejected,"owner replacement rejected");
        rejected=false;try{audio.ValidateNativeSoundSave();}catch(NotSupportedException){rejected=true;}Check(rejected,"unpersisted full Sound producer rejects save, not clock-only fidelity");
        new Sys4AudioState().ValidateNativeSoundSave();Check(true,"legacy save policy remains available");
        var physicalSamples=0;var input=0;
        foreach(var malformed in new[]{
            new[]{(0,(byte)26,11u)},new[]{(0,(byte)27,1u)},
            new[]{(0,(byte)26,11u),(0,(byte)25,0u),(0,(byte)27,1u)},
            new[]{(0,(byte)26,11u),(1,(byte)27,1u)}})
        {
            using var packet=new MemoryStream();using(var writer=new BinaryWriter(packet,System.Text.Encoding.UTF8,true)){
                writer.Write((byte)1);writer.Write(0);writer.Write(500u);writer.Write(0ul);writer.Write(malformed.Length);
                foreach(var item in malformed){writer.Write(item.Item1);writer.Write(item.Item2);writer.Write(item.Item3);}}
            packet.Position=0;rejected=false;using(var reader=new BinaryReader(packet,System.Text.Encoding.UTF8,true))
            try{WorkspaceHostClockJournal.Read(reader,1);}catch(InvalidDataException){rejected=true;}
            Check(rejected,"malformed channel/result pair rejected at codec read boundary");
        }
        var faultRecord=WorkspaceHostClockJournal.Record(0,0,()=>500u,_=>{});
        rejected=false;try{faultRecord.Clock.BindSoundPlaying(()=>0,owner).Query(-1);}catch(NotSupportedException){rejected=true;}Check(rejected,"unknown native bank stops live query");
        using(var packet=new MemoryStream()){
            using var writer=new BinaryWriter(packet,System.Text.Encoding.UTF8,true);rejected=false;
            try{faultRecord.Journal.Write(writer,0);}catch(InvalidDataException){rejected=true;}
            Check(rejected&&packet.Length==0,"failed partial query cannot serialize any bytes");}
        var record=WorkspaceHostClockJournal.Record(0,0,()=>{physicalSamples++;return 500;},_=>throw new InvalidOperationException("No authored sleep"));
        var recordedQuery=record.Clock.BindSoundPlaying(()=>input,owner);var rawValues=new int[13];
        for(var channel=0;channel<13;channel++)
        {values[channel]=channel%2==0?0:-channel;rawValues[channel]=recordedQuery.Query(channel);Check(rawValues[channel]==values[channel],"typed journal captures raw physical channel result");}
        Check(physicalSamples==1&&record.Journal.Count==26&&record.Clock.Time==0,"sound queries do not sample or synthesize host elapsed time");
        using(var stream=new MemoryStream())
        {
            using(var writer=new BinaryWriter(stream,System.Text.Encoding.UTF8,true))record.Journal.Write(writer,0);
            stream.Position=0;WorkspaceHostClockJournal recovered;
            using(var reader=new BinaryReader(stream,System.Text.Encoding.UTF8,true))recovered=WorkspaceHostClockJournal.Read(reader,0);
            var replay=recovered.Replay();var replayQuery=replay.BindSoundPlaying(()=>input);
            for(var channel=0;channel<13;channel++)Check(replayQuery.Query(channel)==rawValues[channel],"replay retains exact channel/result order with no physical backend");
            replay.RequireConsumed(0);Check(stream.Position==stream.Length&&physicalSamples==1,"codec/replay consumes complete journal without live audio");
            var mismatched=recovered.Replay().BindSoundPlaying(()=>0);rejected=false;
            try{mismatched.Query(1);}catch(InvalidDataException){rejected=true;}Check(rejected,"different channel rejects before recorded output adoption");
        }
        var headerBytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(headerBytes,0);headerBytes[32]=28;
        var script=new Sys4Script(Sys4Header.Parse(headerBytes),new[]{
            new Sys4Instruction(60,0x1be,"query-sound",new[]{new Sys4Argument(9,0),new Sys4Argument(0,11)}),
            new Sys4Instruction(80,2,"exit",Array.Empty<Sys4Argument>())},84);
        var vm=new Sys4Vm();vm.StartRootScript(script,"NUMERIC_SOUND_QUERY.BIN");
        vm.TimerState.AttachNativeClock(record.Clock.Bind(()=>input));
        var unbound=vm.StepFrame();Check(unbound.StopReason==Sys4VmStopReason.InvalidOperand&&vm.EntryControlState.Progress==5&&!vm.TryGetLocalInteger(0,out _),"native1BE never falls through unbound SFX-only compatibility owner");
        vm.AudioState.AttachNativeSoundPlaying(recordedQuery);vm.StartRootScript(script,"NUMERIC_SOUND_QUERY.BIN");
        var bound=vm.StepFrame();Check(bound.StopReason==Sys4VmStopReason.Completed&&vm.TryGetLocalInteger(0,out var result)&&result==1&&vm.EntryControlState.Progress==5,"native1BE publishes boolean of recorded shared raw channel state");
        var rawVm=new Sys4Vm();rawVm.StartRootScript(script,"UNRECORDED_SOUND_QUERY.BIN");rawVm.TimerState.AttachNativeClock(record.Clock.Bind(()=>input));rawVm.AudioState.AttachNativeSoundPlaying(owner);
        var priorReads=disableReads;var rawTrace=rawVm.StepFrame();Check(rawTrace.StopReason==Sys4VmStopReason.InvalidOperand&&!rawVm.TryGetLocalInteger(0,out _)&&disableReads==priorReads,"canonical query rejects unrecorded physical owner before backend/output");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-sound-playing363-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native0048ABF0/PCM0046DE00 pure shared-field contract, explicit VM query owner, typed channel/raw-result codec/replay and save rejection. No physical PCM/Unity producer, title audio, native save/factory/gameplay acceptance.\"}");
    }
}
