#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSoundBankProtocolTests
{
    private sealed class Channel : ISys4NativeSoundBankChannel
    {
        internal readonly List<string> Calls = new();
        internal Action? OnSeek, OnRefill;
        internal int Result = -7;
        public int Playing2460 => 19;
        public int Start(int mode) { Calls.Add("start:" + mode); return Result; }
        public int Stop() { Calls.Add("stop"); return Result; }
        public int Resume() { Calls.Add("resume"); return Result; }
        public void SeekTime(int milliseconds) { Calls.Add("seek:" + milliseconds); OnSeek?.Invoke(); }
        public int Refill(int notification) { Calls.Add("refill:" + notification); OnRefill?.Invoke(); return Result; }
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string why) { checks++; if (!v) throw new InvalidOperationException("Sound372: " + why); }
        void Reject(Action action, string why)
        {
            var rejected = false;
            try { action(); } catch (NotSupportedException) { rejected = true; }
            Check(rejected, why);
        }
        var calls = new List<string>();
        var bank = new Sys4NativeSoundBankProtocol(
            (channel, start) => calls.Add("invalid:" + channel + ":" + start),
            (channel, mode) => calls.Add("unavailable:" + channel),
            (channel, gain) => { calls.Add("gain:" + channel + ":" + gain); return -9; });
        for (var i = 0; i < 13; i++)
            Check(bank.ReadBaseVolume(i) == 10000 && bank.ReadPendingSeek(i) == 0 &&
                bank.ReadCounter(i) == 0 && bank.Query(i) == 0, "constructor known fields/channel" + i);
        Check(!bank.Control408Present && bank.Disabled538 == 0, "constructor does not invent device readiness");
        var owner = new Channel(); bank.AdoptKnownChannel(11, owner);
        bank.AdoptKnownPendingSeek(11, 123);
        Check(bank.Start(11, 2) == 0 && owner.Calls.Count == 0 && bank.ReadPendingSeek(11) == 123,
            "absent control retains pending/channel");
        Check(calls.Count == 1 && calls[0] == "unavailable:11", "start unavailable diagnostic"); calls.Clear();
        bank.Control408Present = true;
        Check(bank.Query(11) == 19 && bank.Query(12) == 0, "retained raw playing and empty bank");
        owner.OnSeek = () => Check(bank.ReadPendingSeek(11) == 123, "seek callback precedes pending clear");
        Check(bank.Start(11, -3) == -7 && string.Join(",", owner.Calls) == "seek:123,start:-3" &&
            bank.ReadPendingSeek(11) == 0, "seek then clear then raw start"); owner.Calls.Clear();
        Check(bank.Start(11, 4) == -7 && string.Join(",", owner.Calls) == "start:4", "zero pending skips seek"); owner.Calls.Clear();
        Check(bank.Stop(11) == -7 && bank.Resume(11) == -7 && string.Join(",", owner.Calls) == "stop,resume",
            "wrappers preserve raw return and no substitute query"); owner.Calls.Clear();
        bank.Disabled538 = 1;
        Check(bank.Start(-1, 0) == 1 && bank.Stop(-1) == 1 && bank.Resume(-1) == 1 && bank.Query(-1) == 0 &&
            calls.Count == 0 && owner.Calls.Count == 0, "disabled bypass precedes index and ownership");
        Check(bank.SetBaseAndPhysicalVolume(11, -123) == 1 && bank.ReadBaseVolume(11) == -123 && calls.Count == 0,
            "base write precedes disabled gain bypass");
        Check(bank.SetBaseAndPhysicalVolume(13, 7) == 0 && calls[0] == "invalid:13:False", "gain validates before suppression"); calls.Clear();
        Reject(() => bank.SetBaseAndPhysicalVolume(-1, 7), "uncaptured negative gain write rejected before mutation");
        bank.Disabled538 = 0;
        Check(bank.SetBaseAndPhysicalVolume(11, 101) == -9 && bank.ReadBaseVolume(11) == 101 && calls[0] == "gain:11:101",
            "base retained despite physical gain failure"); calls.Clear();
        Check(bank.Start(-1, 0) == 0 && bank.Start(13, 0) == 0 && string.Join(",", calls) == "invalid:-1:True,invalid:13:True",
            "start unsigned range with diagnostics"); calls.Clear();
        Reject(() => bank.Query(-1), "query signed negative memory unknown");
        Reject(() => bank.Stop(-1), "stop signed negative memory unknown");
        Reject(() => bank.Resume(-1), "resume signed negative memory unknown");
        Check(bank.Query(13) == 0 && bank.Stop(13) == 0 && bank.Resume(13) == 0 && calls.Count == 3,
            "signed upper bound diagnostic"); calls.Clear();
        bank.AdoptKnownPendingSeek(11, 456);
        owner.OnSeek = () => throw new NotSupportedException("Uncaptured seek arithmetic profile.");
        Reject(() => bank.Start(11, 1), "unknown seek fails before clear/start");
        Check(bank.ReadPendingSeek(11) == 456 && string.Join(",", owner.Calls) == "seek:456", "seek failure leaves known state");
        owner.OnSeek = null; owner.Calls.Clear();
        owner.OnRefill = () => Check(bank.ReadCounter(11) == 1, "worker increments before callback");
        Check(bank.DispatchNotification(44) && string.Join(",", owner.Calls) == "refill:0" && bank.ReadCounter(11) == 0,
            "bank11 event44 routes quarter0 then decrements"); owner.Calls.Clear();
        Check(bank.DispatchNotification(47) && string.Join(",", owner.Calls) == "refill:3", "bank11 event47 routes quarter3"); owner.Calls.Clear();
        var last = new Channel(); bank.AdoptKnownChannel(12, last);
        Check(bank.DispatchNotification(51) && string.Join(",", last.Calls) == "refill:3", "last event routes channel12");
        bank.Disabled538 = 1; bank.Control408Present = false;
        Check(bank.DispatchNotification(45) && string.Join(",", owner.Calls) == "refill:1", "worker does not add wrapper suppression/control guards"); owner.Calls.Clear();
        Check(bank.DispatchNotification(0) && bank.ReadCounter(0) == 0, "empty callback has no counter operation");
        Check(!bank.DispatchNotification(52) && owner.Calls.Count == 0, "retirement bypasses channel callbacks");
        Reject(() => bank.DispatchNotification(uint.MaxValue), "failed wait has unknown native memory");
        owner.OnRefill = () => throw new NotSupportedException("Unknown decoder bytes.");
        Reject(() => bank.DispatchNotification(44), "callback error propagated");
        Check(bank.ReadCounter(11) == 0, "owned error unwinds counter/gate safely");
        owner.OnRefill = null;
        Check(bank.DispatchNotification(44) && bank.ReadCounter(11) == 0, "gate remains usable after rejected callback");
        var nested = false;
        owner.OnRefill = () => {
            if (nested) { Check(bank.ReadCounter(11) == 2, "reentrant callback counter nests"); return; }
            nested = true;
            bank.DispatchNotification(45);
            Check(bank.ReadCounter(11) == 1, "inner callback restores outer counter");
        };
        Check(bank.DispatchNotification(44) && bank.ReadCounter(11) == 0, "native critical section reentrancy retained");
        owner.OnRefill = null;
        bank.Disabled538 = 0; bank.Control408Present = true;
        var replacement = new Channel();
        owner.OnSeek = () => bank.AdoptKnownChannel(11, replacement);
        Check(bank.Start(11, 8) == -7 && string.Join(",", replacement.Calls) == "start:8" && bank.ReadPendingSeek(11) == 0,
            "start reloads current bank after seek callback, not stale local owner");
        Reject(() => bank.AdoptKnownChannel(13, last), "adoption cannot invent allocation");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-sound-bank372-tests.json"), JsonSerializer.Serialize(new {
            status = "PASS", checks,
            scope = "Constructor/wrapper/worker bank protocol with explicit fake channel/gain/seek owners; no loader, codec, physical integration, Unity audio or persistence acceptance."
        }));
        Console.WriteLine("PASS: native Sound bank372 checks=" + checks);
    }
}
