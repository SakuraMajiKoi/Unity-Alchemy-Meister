#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeOggInitializationTests
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        internal readonly List<string> Calls;
        internal readonly Queue<uint> Reads = new();
        internal uint Position = 8;
        internal bool ReadStatus = true;
        internal Action<string>? Observe;
        internal Handle(List<string> calls) { Calls = calls; }
        public uint Seek(int distance, int origin) { var s = "seek:" + distance + ":" + origin; Calls.Add(s); Observe?.Invoke(s); Position = origin == 0 ? unchecked((uint)distance) : unchecked(Position + (uint)distance); return Position; }
        public bool Read(byte[] bytes, int count, out uint read) { Calls.Add("read:" + count); read = Reads.Count == 0 ? (uint)count : Reads.Dequeue(); Position += read; return ReadStatus; }
        public bool Close() { Calls.Add("close"); return false; }
    }
    private sealed class Codec : ISys4NativeOggInitializationCodec
    {
        internal readonly List<string> Calls;
        internal readonly Queue<int> Pages = new(), Packets = new(), Headers = new(), PageIns = new();
        internal readonly byte[] Storage = new byte[4096];
        internal int ChannelValue = 2;
        internal Action<string>? Observe;
        internal Codec(List<string> calls) { Calls = calls; Success(); }
        internal void Success() { Pages.Clear(); Packets.Clear(); Headers.Clear(); PageIns.Clear(); foreach (var i in new[] {1,1}) Pages.Enqueue(i); foreach (var i in new[] {1,1,1}) Packets.Enqueue(i); foreach (var i in new[] {0,0,0}) Headers.Enqueue(i); }
        private void Call(string s) { Calls.Add(s); Observe?.Invoke(s); }
        private int Take(string s, Queue<int> q) { Call(s); return q.Count == 0 ? 0 : q.Dequeue(); }
        public void InitializeSync() => Call("sync-init");
        public byte[] ReserveInput4096() { Call("reserve"); return Storage; }
        public void CommitInput(uint bytes) => Call("commit:" + bytes);
        public int PageOut() => Take("page", Pages);
        public int PageSerial() { Call("serial"); return 17; }
        public void InitializeStream(int serial) => Call("stream:" + serial);
        public void InitializeInfo() => Call("info");
        public void InitializeComments() => Call("comments");
        public int PageIn() => Take("page-in", PageIns);
        public int PacketOut() => Take("packet", Packets);
        public int HeaderIn() => Take("header", Headers);
        public int Channels => ChannelValue;
        public uint Rate => 44100;
        public void EmitInfoDiagnostics() => Call("diagnostics");
        public void InitializeSynthesis() => Call("synthesis");
        public void InitializeBlock() => Call("block");
        public void ClearStream() => Call("clear-stream");
        public void ClearBlock() => Call("clear-block");
        public void ClearSynthesis() => Call("clear-synthesis");
        public void ClearComments() => Call("clear-comments");
        public void ClearInfo() => Call("clear-info");
        public void EmitCleanupDiagnostic() => Call("done");
        public void ResetSync() => Call("reset");
        public void ClearSyncStorage() => Call("clear-sync");
        public void ReportHeaderFailure(int branch) => Call("failure:" + branch.ToString("X8"));
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string why) { checks++; if (!v) throw new InvalidOperationException("Ogg376: " + why); }
        var calls = new List<string>(); var codec = new Codec(calls); var handle = new Handle(calls);
        var source = new Sys4NativeResourceCursor(handle, 8, () => calls.Add("invalid-close"));
        var decoder = new Sys4NativeOggInitialization(codec, () => { calls.Add("length"); return 5000; });
        Check(string.Join(",", calls) == "sync-init" && decoder.Initialized26FC == 0 && decoder.Remaining26E0 == 0 && decoder.FrameTarget2408 == 4096,
            "constructor initializes selected fields and sync only");
        Check(decoder.Start2700 == null && decoder.Eof26D0 == null && decoder.HasPcm26D4 == null && decoder.RemainingSnapshot26E4 == null && decoder.Format == null,
            "unwritten constructor fields stay unknown"); calls.Clear();
        handle.Observe = s => { if (s == "seek:0:1" && decoder.Format != null) Check(decoder.Initialized26FC == 0 && decoder.HasPcm26D4 == null, "format written before release, readiness after release"); };
        var format = (Sys4NativeOggPcmFormat?)decoder.Initialize(source);
        Check(format != null && format.Tag == 1 && format.Channels == 2 && format.Rate == 44100 && format.AverageBytesPerSecond == 176400 && format.BlockAlignment == 4 && format.Bits == 16 && format.ExtraSize == 0,
            "literal stereo44100 PCM16 format oracle");
        Check(decoder.Start2700 == 8 && decoder.Remaining26E0 == 0 && decoder.RemainingSnapshot26E4 == 0 && decoder.FrameTarget2408 == 2048 && decoder.Eof26D0 == 0 && decoder.HasPcm26D4 == 0 && decoder.Initialized26FC == 1 && source.SavedPosition428 == 5008,
            "successful exact state/cursor publication");
        Check(string.Join(",", calls) == "seek:8:0,seek:0:1,length,reserve,read:4096,commit:4096,page,serial,stream:17,info,comments,page-in,packet,header,page,page-in,packet,header,packet,header,reserve,read:904,commit:904,diagnostics,synthesis,block,seek:0:1",
            "literal native sequence includes extra read after final header");
        handle.Observe = null; calls.Clear();
        codec.Observe = s => { if (s == "reset") Check(decoder.Initialized26FC == 1, "cleanup flag clears after sync reset"); };
        decoder.Cleanup();
        Check(string.Join(",", calls) == "clear-stream,clear-block,clear-synthesis,clear-comments,clear-info,done,reset" && decoder.Initialized26FC == 0 && ReferenceEquals(format, decoder.Format) && decoder.Start2700 == 8,
            "cleanup exact owner order, retain other fields"); calls.Clear(); decoder.Cleanup();
        Check(calls.Count == 0, "second cleanup has no callback"); codec.Observe = null; codec.Success();
        Check(decoder.Rewind() != null && decoder.Start2700 == 8 && source.SavedPosition428 == 5008,
            "rewind restores original cursor then reinitializes same resource");
        Check(string.Join(",", calls).StartsWith("seek:5008:0,seek:8:0,seek:0:1,seek:8:0,seek:0:1,length,reserve") && !calls.Contains("sync-init"),
            "rewind has no extra constructor/sync initialization"); calls.Clear();
        decoder.Destroy();
        Check(string.Join(",", calls) == "clear-stream,clear-block,clear-synthesis,clear-comments,clear-info,done,reset,clear-sync,close" && !source.HandlePresent && decoder.Initialized26FC == 0,
            "destruction cleanup then sync storage then resource close");
        foreach (var branch in new[] { 0x0046d422, 0x0046d48d, 0x0046d4d4, 0x0046d521, 0x0046d789, 0x0046d7a0 })
        {
            var log = new List<string>(); var c = new Codec(log); var h = new Handle(log);
            var r = new Sys4NativeResourceCursor(h, 8, () => log.Add("invalid-close"));
            var d = new Sys4NativeOggInitialization(c, () => 5000);
            if (branch == 0x0046d422) { c.Pages.Clear(); c.Pages.Enqueue(-1); }
            if (branch == 0x0046d48d) c.PageIns.Enqueue(-1);
            if (branch == 0x0046d4d4) { c.Packets.Clear(); c.Packets.Enqueue(0); }
            if (branch == 0x0046d521) { c.Headers.Clear(); c.Headers.Enqueue(-1); }
            if (branch == 0x0046d789) { c.Packets.Clear(); c.Packets.Enqueue(1); c.Packets.Enqueue(-1); }
            if (branch == 0x0046d7a0) { c.Pages.Clear(); c.Pages.Enqueue(1); c.Pages.Enqueue(0); h.Reads.Enqueue(4096); h.Reads.Enqueue(0); }
            log.Clear();
            Check(d.Initialize(r) == null && d.Initialized26FC == 0 && d.Eof26D0 == 0 && d.HasPcm26D4 == null && d.Format == null && r.Active42C == 0,
                "failure state/unknown fields " + branch.ToString("X8"));
            Check(log[log.Count - 2] == "failure:" + branch.ToString("X8") && log[log.Count - 1] == "seek:0:1" && !log.Contains("synthesis"),
                "failure diagnostic before release " + branch.ToString("X8")); log.Clear();
            d.Destroy();
            Check(string.Join(",", log) == "clear-sync,close", "failed initialization does not invent full codec cleanup");
        }
        var ignoredLog = new List<string>(); var ignored = new Codec(ignoredLog); var ih = new Handle(ignoredLog) { ReadStatus = false };
        ignored.Headers.Clear(); ignored.Headers.Enqueue(0); ignored.Headers.Enqueue(-10); ignored.Headers.Enqueue(-11);
        ignored.PageIns.Enqueue(0); ignored.PageIns.Enqueue(-9);
        var ir = new Sys4NativeResourceCursor(ih, 8, () => {}); var id = new Sys4NativeOggInitialization(ignored, () => 5000);
        Check(id.Initialize(ir) != null && id.Initialized26FC == 1, "secondary page/header returns and Read BOOL ignored");
        var retryLog = new List<string>(); var retry = new Codec(retryLog);
        retry.Pages.Clear(); retry.Pages.Enqueue(1); retry.Pages.Enqueue(-1); retry.Pages.Enqueue(1);
        var rr = new Sys4NativeResourceCursor(new Handle(retryLog), 8, () => {}); var rd = new Sys4NativeOggInitialization(retry, () => 5000);
        Check(rd.Initialize(rr) != null && string.Join(",", retryLog).Contains("header,page,page,page-in"), "secondary negative page retries without extra read");
        var badLog = new List<string>(); var bad = new Codec(badLog) { ChannelValue = 0 };
        var br = new Sys4NativeResourceCursor(new Handle(badLog), 8, () => {}); var bd = new Sys4NativeOggInitialization(bad, () => 5000);
        var rejected = false; try { bd.Initialize(br); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && br.Active42C == 0 && bd.Initialized26FC == 0 && !badLog.Contains("synthesis"), "zero divisor rejects before format/setup and releases owned gate");
        foreach (var channel in new[] {4097, -2})
        {
            var log = new List<string>(); var c = new Codec(log) { ChannelValue = channel };
            var r = new Sys4NativeResourceCursor(new Handle(log), 8, () => {});
            var d = new Sys4NativeOggInitialization(c, () => 5000);
            var f = (Sys4NativeOggPcmFormat?)d.Initialize(r);
            Check(f != null && d.FrameTarget2408 == (channel == 4097 ? 0 : -2048)
                && f.Channels == (channel == 4097 ? 4097 : 65534)
                && f.BlockAlignment == (channel == 4097 ? 8194 : 65532)
                && d.Initialized26FC == 1 && r.Active42C == 0,
                "raw signed channel division and low16 format, codec validity unassessed");
        }
        var raw = new Sys4NativeOggPcmFormat(65537, uint.MaxValue);
        Check(raw.Channels == 1 && raw.BlockAlignment == 2 && raw.AverageBytesPerSecond == 0xfffffffeu && raw.Rate == uint.MaxValue,
            "format widths and average-byte overflow retain raw native bits");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-ogg-init376-tests.json"), JsonSerializer.Serialize(new {
            status = "PASS", checks, scope = "Native Ogg initialization/format/reset/resource lifetime sequence with explicit fake numeric codec callbacks. No genuine codec/PCM/audio/FPU/resource allocation/persistence/production acceptance."
        }));
        Console.WriteLine("PASS: native Ogg init376 checks=" + checks);
    }
}
