using System.Text.Json;
using Kamidori.Scripting;

internal static class CombatMediaContractTests
{
    public static void Run(Sys4Header header, string output)
    {
        var cases = 0;
        void Check(bool condition, string message)
        {
            cases++;
            if (!condition) throw new InvalidOperationException(message);
        }
        static Sys4Argument Literal(int value) => new(0, unchecked((uint)value));
        var defaults=new Sys4AudioState();
        for(var bank=0;bank<5;bank++)
            Check(defaults.TryGetNativeVolumeBank(bank,out var volume)&&volume==10000,"Native initialized volume default differs.");
        for(var bank=1;bank<5;bank++)
            Check(defaults.TryGetNativeEnableBank(bank,out var enabled)&&enabled==(bank==1?0:1),"Native music mode/enable default differs.");
        Check(defaults.VolumeBankWriteCount==0&&defaults.EnableBankWriteCount==0,"Constructor counted script writes.");
        Check(Sys4MovieAudioPolicy.TryMixerAmplitude(10000,10000,true,out var gain)&&gain==1f,"Full native mixer gain differs.");
        Check(Sys4MovieAudioPolicy.TryMixerAmplitude(5000,5000,true,out gain)&&Math.Abs(gain-0.1f)<0.00001f,"Native perceptual gain was treated as linear volume.");
        Check(Sys4MovieAudioPolicy.TryMixerAmplitude(10000,0,true,out gain)&&gain==0f,"Native mute gain differs.");
        Check(Sys4MovieAudioPolicy.TryMixerAmplitude(10000,10000,false,out gain)&&gain==0f,"Disabled category gain differs.");
        Check(!Sys4MovieAudioPolicy.TryMixerAmplitude(10000,20000,true,out _),"Invalid DirectSound gain was clamped.");
        Check(!Sys4MovieAudioPolicy.TryMixerAmplitude(10000,-1,true,out _),"Negative native volume was guessed.");
        static Sys4Argument Local(uint index) => new(9, index);
        static Sys4Script Script(Sys4Header h, uint opcode, params Sys4Argument[] operands) =>
            new(h, new[] { new Sys4Instruction(Sys4Header.Size, opcode, "test", operands),
                new Sys4Instruction(Sys4Header.Size + 4 + 8 * operands.Length, 2, "return", Array.Empty<Sys4Argument>()) },
                Sys4Header.Size + 8 + 8 * operands.Length);
        var vm = new Sys4Vm();
        var rng = vm.RandomState;
        var trace = vm.Run(Script(header, 0x23A, Local(0), Literal(44)));
        Check(trace.StopReason == Sys4VmStopReason.Completed && vm.TryGetLocalInteger(0,out var missing) && missing == 0,
            "Null surface status differs.");
        vm.RenderState.CreateTexture(44,512,200,0);
        Check(vm.RenderState.QuerySurfaceMovieStatus(44) == 0, "Blank surface reports movie playback.");
        vm.RenderState.MovieState.BindPreparedMovie(44,77,true);
        Check(vm.RenderState.MovieState.BeginBackendPlayback(44), "Prepared movie did not start.");
        // Destination aliases the operand supplying surface ID.
        vm.SetLocalInteger(0,44);
        trace = vm.Run(Script(header,0x23A,Local(0),Local(0)));
        Check(trace.StopReason == Sys4VmStopReason.Completed && vm.TryGetLocalInteger(0,out var active) && active == 1,
            "Surface query alias/source order differs.");
        vm.RenderState.MovieState.StopBackendPlayback(44);
        Check(vm.RenderState.QuerySurfaceMovieStatus(44) == 0 && vm.RenderState.MovieState.TryGet(44,out _),
            "Stop must retain movie object and clear canonical status.");
        foreach (var percent in new[] { 200,0,-1,int.MinValue,int.MaxValue })
        {
            trace = vm.Run(Script(header,0x246,Literal(44),Literal(percent)));
            Check(trace.StopReason == Sys4VmStopReason.Completed && vm.RenderState.MovieState.TryGet(44,out var movie) &&
                movie.PlaybackRate == (double)percent/100.0, "Signed movie rate differs.");
        }
        vm.RenderState.LoadTexture(88,44,-1,64,96,1);
        Check(!vm.RenderState.MovieState.TryGet(44,out _) && vm.RenderState.QuerySurfaceMovieStatus(44) == 0,
            "Image replacement retained movie ownership.");
        // Type 12 unseeded pointer would fail Read. Null slot must never read it.
        trace = vm.Run(Script(header,0x246,Literal(44),new Sys4Argument(12,999)));
        Check(trace.StopReason == Sys4VmStopReason.Completed, "Absent movie evaluated rate operand.");
        vm.RenderState.MovieState.BindPreparedMovie(44,77,true);
        trace = vm.Run(Script(header,0x246,Literal(44),new Sys4Argument(12,999)));
        Check(trace.StopReason == Sys4VmStopReason.InvalidOperand, "Live movie skipped rate operand.");
        vm.RenderState.MovieState.BeginBackendPlayback(44);
        vm.RenderState.ReleaseTexture(44);
        Check(!vm.RenderState.MovieState.TryGet(44,out _) && vm.RenderState.QuerySurfaceMovieStatus(44)==0,
            "Release retained movie owner/status.");
        Check(vm.RandomState == rng, "Media opcodes changed RNG.");
        trace = vm.Run(Script(header,0x2C0,new Sys4Argument(97,0),new Sys4Argument(98,0),new Sys4Argument(99,0)));
        Check(trace.StopReason == Sys4VmStopReason.InvalidOperand && trace.StopLabel.Contains("0x63") && !vm.DelayedVoiceState.Active,
            "Delayed voice did not evaluate operand 3 first.");
        trace = vm.Run(Script(header,0x2C0,new Sys4Argument(97,0),new Sys4Argument(98,0),Literal(0)));
        Check(trace.StopReason == Sys4VmStopReason.InvalidOperand && trace.StopLabel.Contains("0x62") && !vm.DelayedVoiceState.Active,
            "Delayed voice did not evaluate operand 2 before operand 1.");
        vm.RenderState.CreateTexture(44,512,200,0);
        vm.RenderState.MovieState.BindPreparedMovie(44,77,false);
        trace = vm.Run(Script(header,0x246,Literal(44),Literal(200)));
        Check(trace.StopReason == Sys4VmStopReason.InvalidOperand, "Unavailable movie interface was silently accepted.");

        var voice = new Sys4VoiceTextPlaybackState { NativeField14914 = 1 };
        var audio = new Sys4AudioState();
        var pending = new Sys4DelayedVoiceState();
        voice.SetNativeFields(1,0x10003,0,0,0);
        pending.Schedule(77,0,10,false);
        Check(!pending.Advance(0,voice,audio) && pending.StartMilliseconds==0, "Clock-zero sentinel differs.");
        Check(!pending.Advance(5,voice,audio) && pending.StartMilliseconds==5, "First nonzero capture differs.");
        Check(!pending.Advance(14,voice,audio) && audio.VoicePlayRequestCount==0, "Voice fired before threshold.");
        Check(pending.Advance(15,voice,audio) && !pending.Active && voice.NativeField14934==0 &&
            audio.VoiceSoundId==77 && audio.VoiceLoopMode==0, "Threshold/whole-field clear differs.");
        Check(!pending.Advance(100,voice,audio) && audio.VoicePlayRequestCount==1, "Voice dispatched twice.");
        pending.Schedule(88,1,20,false);
        pending.Advance(100,voice,audio);
        pending.Schedule(99,0,3,true);
        Check(!pending.Advance(101,voice,audio) && pending.StartMilliseconds==101, "Replacement retained earlier start.");
        var snapshot = pending.Capture();
        var resumed = new Sys4DelayedVoiceState();
        resumed.Restore(snapshot);
        var resumedVoice = new Sys4VoiceTextPlaybackState { NativeField14914 = 1 };
        var resumedAudio = new Sys4AudioState();
        Check(resumed.Advance(104,resumedVoice,resumedAudio) && pending.Advance(104,voice,audio) &&
            resumedAudio.VoiceSoundId==audio.VoiceSoundId && audio.VoiceSoundId==99 && audio.LastVoiceRequestSuppressed,
            "Pending snapshot/protected request differs.");
        pending.Schedule(101,0,0,false);
        var cancelled = pending.Capture();
        pending.Cancel();
        Check(!pending.Advance(105,voice,audio) && pending.ResourceId==cancelled.ResourceId &&
            pending.DelayMilliseconds==cancelled.DelayMilliseconds, "Cancellation changed retained operands.");
        pending.Schedule(102,0,10,false);
        pending.Advance(uint.MaxValue-4,voice,audio);
        Check(!pending.Advance(4,voice,audio) && pending.Advance(5,voice,audio), "Unsigned clock wrap differs.");
        pending.Schedule(103,0,-1,false);
        pending.Advance(1,voice,audio);
        Check(!pending.Advance(uint.MaxValue,voice,audio) && pending.Advance(0,voice,audio), "Unsigned negative delay differs.");
        voice.SetNativeFields(1,2,0,0,0);
        voice.NativeField14914=0;
        var oldRequests = audio.VoicePlayRequestCount;
        pending.Schedule(104,1,0,false);
        Check(pending.Advance(10,voice,audio) && voice.NativeField14934==2 && voice.NativeField14930==104 &&
            voice.NativeField14918==1 && audio.VoicePlayRequestCount==oldRequests, "Disabled voice/retained flags differ.");
        voice.NativeField14914=1;
        audio.VoiceIndexAvailable=false;
        pending.Schedule(105,0,0,false);
        Check(pending.Advance(11,voice,audio) && voice.NativeField14930==104, "Absent index must bypass manager writes.");

        var host = new Sys4Vm();
        host.VoiceTextPlaybackState.NativeField14914=1;
        host.Start(Script(header,0x2C0,Literal(106),Literal(0),Literal(0)));
        host.StepFrame();
        Check(host.DelayedVoiceState.Active && host.AudioState.VoicePlayRequestCount==0 && host.EntryControlState.Progress==7,
            "Schedule dispatched inside instruction instead of next host service.");
        host.NativeHostField635D8=1;
        host.StepFrame();
        Check(host.DelayedVoiceState.Active, "Suspended host dispatched voice.");
        host.NativeHostFlagsA5198=0x400;
        host.StepFrame();
        Check(!host.DelayedVoiceState.Active && host.AudioState.VoiceSoundId==106 && host.VoiceTextPlaybackState.NativeField72094==1,
            "Host override/service activity differs.");
        File.WriteAllText(Path.Combine(output,"combat-media-contracts.json"),JsonSerializer.Serialize(new { status="PASS", cases },
            new JsonSerializerOptions { WriteIndented=true }));
    }
}
