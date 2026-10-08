#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSoundBankGateTests
{
    private sealed class Channel : ISys4NativeSoundBufferPlayback, ISys4NativeSoundOwnedBankChannel
    {
        internal readonly List<string> Calls = new();
        internal readonly Sys4NativeSoundBufferPlayback State;
        internal Action<string>? Observe;
        internal int StopResult, PlayResult;
        internal bool ThrowStop;
        internal Channel(Sys4NativeSoundBankGate gate) { State = new Sys4NativeSoundBufferPlayback(this, 16, gate); }
        private void Call(string s) { Calls.Add(s); Observe?.Invoke(s); }
        public int StopBuffer() { Call("stop"); if (ThrowStop) throw new NotSupportedException("Unknown buffer status."); return StopResult; }
        public int PlayLoopingBuffer() { Call("play"); return PlayResult; }
        public int SetPositionZero() { Call("seek"); return 0; }
        public void RewindDecoder() { Call("rewind"); }
        public int Refill(int notification, Sys4NativeSoundBufferPlayback state) { Call("prefill:" + notification); return 1; }
        public int RestoreBuffer() => 0;
        public void ReportFailure(int result) { Call("error:" + result); }
        public int Playing2460 => State.Playing2460;
        public int Start(int mode) => State.Start(mode);
        public int Stop() => State.Stop();
        public int Resume() => State.Resume();
        public void SeekTime(int milliseconds) => throw new NotSupportedException("Seek arithmetic not owned.");
        public int Refill(int notification) { Call("notification:" + notification); return State.Stop(); }
        public void Destroy() { Call("destroy"); State.Stop(); }
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string why) { checks++; if (!v) throw new InvalidOperationException("Sound373: " + why); }
        var reports = new List<string>();
        var bank = new Sys4NativeSoundBankProtocol((c, s) => reports.Add("invalid:" + c),
            (c, m) => reports.Add("unavailable:" + c), (c, v) => 1);
        bank.Control408Present = true;
        var gate = bank.ReadGate(11); var owner = new Channel(gate);
        bank.AdoptKnownChannel(11, owner);
        owner.Observe = call => {
            if (call.StartsWith("prefill:") || call == "play")
                Check(gate.Counter == -1 && System.Threading.Monitor.IsEntered(gate.Sync), "fresh start owns negative counter/gate");
        };
        Check(bank.Start(11, 0) == 1 && gate.Counter == 0 && bank.Query(11) == 1, "fresh Start returns counter0 and publishes playing");
        Check(string.Join(",", owner.Calls) == "prefill:1,prefill:2,prefill:3,play", "native initial ordering joined gate"); owner.Calls.Clear();
        owner.Observe = call => {
            if (call == "stop") Check(gate.Counter == -2 && System.Threading.Monitor.IsEntered(gate.Sync), "restart nested Stop decrements/enters again");
            if (call == "play") Check(gate.Counter == -1, "nested Stop restores its negative decrement");
        };
        Check(bank.Start(11, 7) == 1 && gate.Counter == 0 && owner.State.LoopMode2450 == 7, "restart restores outer gate only");
        Check(string.Join(",", owner.Calls) == "stop,seek,rewind,prefill:1,prefill:2,prefill:3,play", "restart protocol unchanged"); owner.Calls.Clear();
        owner.Observe = call => { if (call == "stop") Check(gate.Counter == -1, "standalone stop owns gate"); };
        owner.StopResult = -5;
        Check(bank.Stop(11) == 0 && gate.Counter == 0 && owner.Playing2460 == 1 && owner.State.Drain2458 == 1,
            "failed Stop returns gate and retains playing"); owner.Calls.Clear(); owner.StopResult = 0;
        owner.PlayResult = -6; owner.Observe = null;
        Check(bank.Start(11, 7) == 0 && gate.Counter == 0 && owner.Playing2460 == 0,
            "failed restart Play retains preceding successful Stop and balanced negative gates");
        owner.PlayResult = 0; owner.Observe = null; bank.Start(11, 7); owner.Calls.Clear();
        owner.Observe = call => {
            if (call.StartsWith("notification:")) Check(gate.Counter == 1, "worker increments before notification");
            if (call == "stop") Check(gate.Counter == 0 && System.Threading.Monitor.IsEntered(gate.Sync), "worker Stop decrement0 skips new gate");
        };
        Check(bank.DispatchNotification(44) && gate.Counter == -1 && bank.Query(11) == 0,
            "worker final decrement preserves native negative counter drift");
        Check(string.Join(",", owner.Calls) == "notification:0,stop", "worker Stop sequence"); owner.Calls.Clear();
        owner.Observe = call => { if (call == "play") Check(gate.Counter == -2, "next Start begins from retained minus1"); };
        Check(bank.Start(11, 7) == 1 && gate.Counter == -1, "next Start retains negative history"); owner.Calls.Clear();
        owner.Observe = call => {
            if (call == "destroy") Check(gate.Counter == 0 && System.Threading.Monitor.IsEntered(gate.Sync), "unload acquires gate then increments existing negative history");
            if (call == "stop") Check(gate.Counter == -1, "destruction Stop sees negative and reenters");
        };
        bank.Disabled538 = 1;
        Check(bank.Unload(11) == 1 && gate.Counter == -1, "unload ignores suppression and preserves nested decrement history");
        bank.Disabled538 = 0;
        Check(bank.Query(11) == 0 && string.Join(",", owner.Calls) == "destroy,stop", "unload destroys then clears retained pointer");
        Check(bank.Unload(11) == 1 && bank.Unload(12) == 1, "empty unload succeeds without callbacks");
        Check(bank.Unload(13) == 0 && reports[0] == "invalid:13", "unload signed upper bound logs");
        var rejected = false; try { bank.Unload(-1); } catch (NotSupportedException) { rejected = true; }
        Check(rejected, "negative unload allocation unknown");
        var freshGate = bank.ReadGate(12); var fresh = new Channel(freshGate); bank.AdoptKnownChannel(12, fresh);
        bank.Control408Present = false;
        Check(bank.Unload(12) == 1 && fresh.Calls.Count == 0, "unready unload leaves channel untouched");
        bank.Control408Present = true; fresh.ThrowStop = true;
        rejected = false; try { bank.Stop(12); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && freshGate.Counter == 0 && !System.Threading.Monitor.IsEntered(freshGate.Sync), "owned unknown status unwinds negative gate safely");
        fresh.ThrowStop = false;
        Check(bank.Stop(12) == 1 && freshGate.Counter == 0, "gate usable after rejected status");
        // Counter>=0 skips the native lock and intentionally keeps decrement.
        freshGate.Increment(); freshGate.Increment();
        fresh.Observe = call => { if (call == "stop") Check(freshGate.Counter == 1 && !System.Threading.Monitor.IsEntered(freshGate.Sync), "positive counter skips EnterCriticalSection"); };
        Check(bank.Stop(12) == 1 && freshGate.Counter == 1, "nonnegative decrement is not restored");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-sound-gates373-tests.json"), JsonSerializer.Serialize(new {
            status = "PASS", checks, scope = "Same bank/buffer gate/counter and unload protocol; explicit fake physical callbacks. Native nonnegative decrement retained. No decoder/audio/resource-loader/persistence/production acceptance."
        }));
        Console.WriteLine("PASS: native Sound gates373 checks=" + checks);
    }
}
