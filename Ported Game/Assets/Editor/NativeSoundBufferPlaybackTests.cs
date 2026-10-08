#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSoundBufferPlaybackTests
{
    private sealed class Owner : ISys4NativeSoundBufferPlayback
    {
        internal readonly List<string> Calls = new();
        internal readonly Queue<int> Plays = new();
        internal int StopResult, SeekResult, RestoreResult, RefillResult;
        public int StopBuffer() { Calls.Add("stop"); return StopResult; }
        public int SetPositionZero() { Calls.Add("seek0"); return SeekResult; }
        public void RewindDecoder() { Calls.Add("rewind"); }
        public int Refill(int notification, Sys4NativeSoundBufferPlayback state)
        { Calls.Add("fill" + notification); state.Refills2468++; return RefillResult; }
        public int PlayLoopingBuffer() { Calls.Add("play"); return Plays.Count == 0 ? 0 : Plays.Dequeue(); }
        public int RestoreBuffer() { Calls.Add("restore"); return RestoreResult; }
        public void ReportFailure(int result) { Calls.Add("error" + result); }
    }

    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool value, string meaning)
        { checks++; if (!value) throw new InvalidOperationException("Sound368: " + meaning); }
        void Sequence(Owner o, string expected)
        { Check(string.Join(",", o.Calls) == expected, "native call order: " + expected); o.Calls.Clear(); }
        var owner = new Owner();
        var state = new Sys4NativeSoundBufferPlayback(owner, 88200);
        Check(state.Fresh245C == 1 && state.Drain2458 == 1 && state.Playing2460 == 0 &&
            state.Resume2464 == 0 && state.Refills2468 == 0 && state.Loops2470 == 0 &&
            state.SeekBytes246C == 0 && state.LoopMode2450 == 0, "constructor-known fields");
        Check(state.Start(7) == 1, "fresh start");
        Sequence(owner, "fill1,fill2,fill3,play");
        Check(state.Fresh245C == 0 && state.Playing2460 == 1 && state.Refills2468 == 3 &&
            state.LoopMode2450 == 7, "fresh prefill and raw loop mode");
        Check(state.Start(-9) == 1, "repeat start");
        Sequence(owner, "stop,seek0,rewind,fill1,fill2,fill3,play");
        Check(state.Refills2468 == 3 && state.LoopMode2450 == -9, "repeat reset");
        Check(state.Resume() == 1, "resume");
        Sequence(owner, "play");
        Check(state.Resume2464 == 0 && state.Refills2468 == 3 && state.LoopMode2450 == -9,
            "resume preserves decoder/ring/mode");
        owner.StopResult = -31;
        state.Drain2458 = 4;
        Check(state.Stop() == 0 && state.Drain2458 == 1 && state.Playing2460 == 1,
            "failed stop retains playing but writes drain");
        Sequence(owner, "stop,error-31");
        owner.SeekResult = -32; owner.RefillResult = 0;
        Check(state.Start(0) == 1, "start ignores stop/seek/refill failure");
        Sequence(owner, "stop,error-31,seek0,error-32,rewind,fill1,fill2,fill3,play");
        owner.StopResult = 0; owner.SeekResult = 0;
        Check(state.Stop() == 1 && state.Playing2460 == 0, "successful stop clears query");
        Sequence(owner, "stop");
        owner.Plays.Enqueue(-33);
        Check(state.Start(1) == 0 && state.Playing2460 == 0, "failed play cannot publish playing");
        Sequence(owner, "stop,seek0,rewind,fill1,fill2,fill3,play,error-33");
        owner.Plays.Enqueue(Sys4NativeSoundBufferPlayback.BufferLost);
        owner.Plays.Enqueue(Sys4NativeSoundBufferPlayback.BufferLost);
        owner.Plays.Enqueue(0);
        Check(state.Start(1) == 1 && state.Playing2460 == 1, "buffer lost restore/retry");
        var lost = Sys4NativeSoundBufferPlayback.BufferLost.ToString();
        Sequence(owner, "stop,seek0,rewind,fill1,fill2,fill3,play,error" + lost +
            ",restore,play,error" + lost + ",restore,play");
        owner.Plays.Enqueue(-34);
        Check(state.Resume() == 0 && state.Playing2460 == 1, "failed resume retains previous query");
        Sequence(owner, "play,error-34");
        owner.Plays.Enqueue(Sys4NativeSoundBufferPlayback.BufferLost); owner.RestoreResult = -35;
        Check(state.Resume() == 0 && state.Playing2460 == 1 && state.Resume2464 == 0,
            "failed restore retains query and consumes resume");
        Sequence(owner, "play,error" + lost + ",restore,error-35");
        state.AdoptKnownSeekBytes(88200);
        Check(state.Resume() == 1 && state.SeekBytes246C == 0 && state.Refills2468 == 7,
            "resume retained seek prefill uses total buffer quotient");
        Sequence(owner, "fill0,fill1,fill2,fill3,seek0,play");
        state.AdoptKnownSeekBytes(1);
        Check(state.Start(3) == 1 && state.Refills2468 == 3 && state.SeekBytes246C == 0,
            "sub-buffer seek retains three initial refills");
        Sequence(owner, "stop,seek0,rewind,fill1,fill2,fill3,seek0,play");
        // Native unsigned quotient/multiply and signed loop limit overflow.
        var tinyOwner = new Owner();
        var tiny = new Sys4NativeSoundBufferPlayback(tinyOwner, 1);
        tiny.AdoptKnownSeekBytes(0x20000000);
        Check(tiny.Start(1) == 1 && tiny.Refills2468 == 3, "signed wrapped seek limit");
        Sequence(tinyOwner, "fill1,fill2,fill3,seek0,play");
        var zeroOwner = new Owner();
        var zero = new Sys4NativeSoundBufferPlayback(zeroOwner, 0);
        zero.AdoptKnownSeekBytes(1);
        try { zero.Start(1); Check(false, "zero buffer divide trap"); }
        catch (DivideByZeroException) { Check(zero.Fresh245C == 0 && zero.SeekBytes246C == 1,
            "divide trap does not fabricate readiness/consume seek"); }
        Sequence(zeroOwner, "fill1,fill2,fill3");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-sound-buffer368-tests.json"),
            JsonSerializer.Serialize(new { status = "PASS", checks,
                scope = "Pure native buffer start/stop/resume call and field order. Explicit fake refill/device; no decoding, bank synchronization, physical audio or persistence." },
                new JsonSerializerOptions { WriteIndented = true }));
    }
}
