#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeOggDecodeTests
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        internal readonly List<string> Log;
        internal readonly Queue<uint> Reads = new();
        internal uint Position = 8;
        internal bool ReadStatus = true;
        internal Handle(List<string> log) { Log = log; }
        public uint Seek(int n, int origin) { Log.Add("seek:" + n + ":" + origin); Position = origin == 0 ? unchecked((uint)n) : unchecked(Position + (uint)n); return Position; }
        public bool Read(byte[] b, int count, out uint read) { Log.Add("read:" + count); read = Reads.Count == 0 ? (uint)count : Reads.Dequeue(); Position += read; return ReadStatus; }
        public bool Close() { Log.Add("close"); return true; }
    }
    private sealed class Codec : ISys4NativeOggDecodeCodec
    {
        internal readonly List<string> Log;
        internal readonly Queue<int> Pages = new(), Packets = new(), Syntheses = new(), Eofs = new();
        internal readonly Queue<(int frames, float[][] samples)> Pcm = new();
        internal int PageResult;
        internal Sys4NativePcmPrecision Precision = Sys4NativePcmPrecision.Double53;
        internal Action<string>? Observe;
        internal Codec(List<string> log) { Log = log; Headers(); }
        internal void Headers() { Pages.Clear(); Packets.Clear(); Pages.Enqueue(1); Pages.Enqueue(1); Packets.Enqueue(1); Packets.Enqueue(1); Packets.Enqueue(1); }
        private void Call(string s) { Log.Add(s); Observe?.Invoke(s); }
        private int Take(string s, Queue<int> values) { Call(s); return values.Count == 0 ? 0 : values.Dequeue(); }
        public void InitializeSync() => Call("sync-init");
        public byte[] ReserveInput4096() { Call("reserve"); return new byte[4096]; }
        public void CommitInput(uint n) => Call("commit:" + n);
        public int PageOut() => Take("page", Pages);
        public int PageSerial() { Call("serial"); return 17; }
        public void InitializeStream(int serial) => Call("stream");
        public void InitializeInfo() => Call("info");
        public void InitializeComments() => Call("comments");
        public int PageIn() { Call("page-in"); return PageResult; }
        public int PacketOut() => Take("packet", Packets);
        public int HeaderIn() { Call("header"); return 0; }
        internal int ChannelValue = 2;
        public int Channels => ChannelValue;
        public uint Rate => 44100;
        public void EmitInfoDiagnostics() => Call("diagnostics");
        public void InitializeSynthesis() => Call("synthesis-init");
        public void InitializeBlock() => Call("block-init");
        public void ClearStream() => Call("clear-stream");
        public void ClearBlock() => Call("clear-block");
        public void ClearSynthesis() => Call("clear-synthesis");
        public void ClearComments() => Call("clear-comments");
        public void ClearInfo() => Call("clear-info");
        public void EmitCleanupDiagnostic() => Call("done");
        public void ResetSync() => Call("reset");
        public void ClearSyncStorage() => Call("clear-sync");
        public void ReportHeaderFailure(int branch) => Call("failure");
        public void ConsumeFrames(int n) => Call("consume:" + n);
        public int PcmOut(out float[][] channels) { Call("pcm"); var value = Pcm.Count == 0 ? (0, Array.Empty<float[]>()) : Pcm.Dequeue(); channels = value.Item2; return value.Item1; }
        public int Synthesis() => Take("synthesis", Syntheses);
        public void BlockIn() => Call("block-in");
        public int PageEof() => Take("eof", Eofs);
        public Sys4NativePcmPrecision ReadKnownPrecision() { Call("precision"); return Precision; }
        public void ReportCorruptPage() => Call("corrupt");
        public void ReportClipping() => Call("clip");
    }
    private sealed class Fixture
    {
        internal readonly List<string> Log = new();
        internal readonly Codec Codec;
        internal readonly Handle Handle;
        internal readonly Sys4NativeResourceCursor Resource;
        internal readonly Sys4NativeOggInitialization Decoder;
        internal Fixture(bool initialize = true)
        {
            Codec = new Codec(Log); Handle = new Handle(Log); Resource = new Sys4NativeResourceCursor(Handle, 8, () => {});
            Decoder = new Sys4NativeOggInitialization(Codec, () => 10000);
            if (initialize && Decoder.Initialize(Resource) == null) throw new Exception("fixture initialization");
            Log.Clear();
        }
    }
    internal static void Run(string output)
    {
        int checks = 0;
        void Check(bool yes, string why) { checks++; if (!yes) throw new InvalidOperationException("Ogg377: " + why); }
        bool Reject(Action action) { try { action(); return false; } catch (NotSupportedException) { return true; } }
        var cold = new Fixture(false);
        Check(cold.Decoder.DecodedFrames26D8 == null && cold.Decoder.OutputLength26DC == null, "unwritten output fields remain unknown");
        Check(Reject(() => cold.Decoder.ReadLength()) && Reject(() => cold.Decoder.ReadData()), "unknown output cannot escape as zero bytes");
        Check(Reject(() => cold.Decoder.DecodeNext()) && cold.Decoder.OutputLength26DC == null && cold.Log.Count == 0, "unknown initialization rejects before callbacks or writes");
        var first = new Fixture(); first.Codec.Pages.Enqueue(1); first.Codec.Packets.Enqueue(1);
        first.Codec.Pcm.Enqueue((2, new[] {new[] {0f,1f}, new[] {-.5f,2f}}));
        first.Codec.Observe = call => { if (call == "clip") Check(first.Decoder.OutputLength26DC == 0 && first.Decoder.HasPcm26D4 == 0 && first.Decoder.DecodedFrames26D8 == 2, "clipping diagnostic precedes length/readiness publication"); };
        Check(first.Decoder.DecodeNext() == 1, "first page/packet produces PCM");
        first.Codec.Observe = null;
        Check(string.Join(",", first.Log) == "page,page-in,packet,synthesis,block-in,pcm,precision,clip", "first decode literal native callback order");
        Check(first.Decoder.ReadData().SequenceEqual(new byte[] {0,0,1,192,255,127,255,127}) && first.Decoder.ReadLength() == 8, "independent literal interleaved PCM16 and clipping");
        Check(first.Decoder.DecodedFrames26D8 == 2 && first.Decoder.HasPcm26D4 == 1 && first.Decoder.Eof26D0 == 0 && first.Decoder.Initialized26FC == 1, "PCM owner fields published");
        first.Log.Clear(); first.Codec.Pcm.Enqueue((1, new[] {new[] {-1f},new[] {.5f}}));
        Check(first.Decoder.DecodeNext() == 1 && string.Join(",",first.Log) == "consume:2,pcm,precision", "next decode consumes prior frames before querying residual PCM");
        Check(first.Decoder.ReadData().SequenceEqual(new byte[] {1,128,255,63}) && first.Decoder.ReadLength() == 4, "second known prefix replaces prior output without padding");
        var cap = new Fixture(); cap.Codec.Pages.Enqueue(1); cap.Codec.Packets.Enqueue(1);
        cap.Codec.Pcm.Enqueue((2049,new[] {new float[2049],new float[2049]}));
        Check(cap.Decoder.DecodeNext() == 1 && cap.Decoder.DecodedFrames26D8 == 2048 && cap.Decoder.ReadLength() == 8192, "native frame target caps output before conversion");
        var retry = new Fixture(); retry.Codec.Pages.Enqueue(-1); retry.Codec.Pages.Enqueue(2); retry.Codec.PageResult = -9;
        retry.Codec.Packets.Enqueue(-1); retry.Codec.Packets.Enqueue(1); retry.Codec.Syntheses.Enqueue(-1); retry.Codec.Pcm.Enqueue((0,Array.Empty<float[]>()));
        retry.Codec.Packets.Enqueue(0); retry.Codec.Eofs.Enqueue(0); retry.Codec.Pages.Enqueue(0); retry.Codec.Pages.Enqueue(1); retry.Codec.Packets.Enqueue(1);
        retry.Codec.Pcm.Enqueue((1,new[] {new[] {0f},new[] {0f}})); retry.Handle.ReadStatus = false;
        Check(retry.Decoder.DecodeNext() == 1, "corrupt page/packet and synthesis failure recover through remaining input");
        Check(string.Join(",",retry.Log) == "page,corrupt,page,page-in,packet,packet,synthesis,pcm,packet,eof,page,reserve,seek:8200:0,read:1808,seek:0:1,commit:1808,page,page-in,packet,synthesis,block-in,pcm,precision", "literal retry/read/release/commit order, ignored BOOL/page-in");
        Check(retry.Decoder.Remaining26E0 == 0 && retry.Resource.SavedPosition428 == 10008 && retry.Resource.Active42C == 0 && retry.Decoder.HasPcm26D4 == 1, "input cursor/count and PCM state after refill");
        var shortRead = new Fixture(); shortRead.Codec.Pages.Enqueue(0); shortRead.Handle.Reads.Enqueue(64);
        shortRead.Codec.Pages.Enqueue(1); shortRead.Codec.Packets.Enqueue(1); shortRead.Codec.Pcm.Enqueue((1,new[] {new[] {0f},new[] {0f}}));
        Check(shortRead.Decoder.DecodeNext() == 1 && shortRead.Decoder.Remaining26E0 == 1744 && shortRead.Resource.SavedPosition428 == 8264 && shortRead.Log.Contains("commit:64"), "actual short read updates cursor and remaining count");
        foreach (bool fromPage in new[] {false,true})
        {
            var eof = new Fixture();
            if (fromPage) { eof.Codec.Pages.Enqueue(1); eof.Codec.Packets.Enqueue(0); eof.Codec.Eofs.Enqueue(1); }
            else { eof.Codec.Pages.Enqueue(0); eof.Handle.Reads.Enqueue(0); }
            eof.Codec.Observe = s => { if (s == "reset") Check(eof.Decoder.Eof26D0 == 1 && eof.Decoder.Initialized26FC == 1, "EOF precedes cleanup, readiness clears after reset"); };
            Check(eof.Decoder.DecodeNext() == 0 && eof.Decoder.Eof26D0 == 1 && eof.Decoder.Initialized26FC == 0 && eof.Decoder.ReadLength() == 0, "first EOF returns0 and cleans initialized codec");
            Check(string.Join(",",eof.Log) == (fromPage ? "page,page-in,packet,eof," : "page,reserve,seek:8200:0,read:1808,seek:0:1,commit:0,") + "clear-stream,clear-block,clear-synthesis,clear-comments,clear-info,done,reset", "EOF literal resource and cleanup sequence");
            eof.Log.Clear();
            Check(eof.Decoder.DecodeNext() == 1 && eof.Log.Count == 0 && eof.Decoder.ReadData().Length == 0, "later EOF returns1 with zero output and no callbacks");
            eof.Codec.Headers(); eof.Codec.Observe = null;
            Check(eof.Decoder.Rewind() != null && eof.Decoder.Eof26D0 == 0 && eof.Decoder.HasPcm26D4 == 0 && eof.Decoder.Initialized26FC == 1 && eof.Decoder.ReadLength() == 0, "rewind reinitializes same codec/resource without inventing output reset");
        }
        first.Log.Clear(); first.Codec.Packets.Enqueue(0); first.Codec.Eofs.Enqueue(1);
        Check(first.Decoder.DecodeNext() == 0 && first.Decoder.HasPcm26D4 == 1 && first.Decoder.DecodedFrames26D8 == 1 && first.Decoder.Eof26D0 == 1 && first.Decoder.Initialized26FC == 0,
            "EOF after PCM preserves HasPCM and prior frames through cleanup");
        Check(string.Join(",",first.Log) == "consume:1,pcm,packet,eof,clear-stream,clear-block,clear-synthesis,clear-comments,clear-info,done,reset", "prior PCM EOF consumes before packet EOF and cleanup");
        first.Log.Clear(); first.Codec.Packets.Enqueue(0); first.Codec.Eofs.Enqueue(1);
        Check(first.Decoder.DecodeNext() == 0 && string.Join(",",first.Log) == "consume:1,pcm,packet,eof", "retained HasPCM path precedes already-EOF fast return and skips second cleanup");
        var zero = new Fixture(false); zero.Codec.ChannelValue = 4097;
        zero.Decoder.Initialize(zero.Resource); zero.Log.Clear();
        zero.Codec.Pages.Enqueue(1); zero.Codec.Packets.Enqueue(1);
        zero.Codec.Pcm.Enqueue((1,new float[4097][])); zero.Codec.Precision = (Sys4NativePcmPrecision)99;
        Check(zero.Decoder.DecodeNext() == 1 && zero.Decoder.DecodedFrames26D8 == 0 && zero.Decoder.ReadLength() == 0 && zero.Decoder.HasPcm26D4 == 1
            && string.Join(",",zero.Log) == "page,page-in,packet,synthesis,block-in,pcm", "raw4097 channels produces zero frames without sample dereference or conversion");
        var precision = new Fixture(); precision.Codec.Pages.Enqueue(1); precision.Codec.Packets.Enqueue(1);
        precision.Codec.Pcm.Enqueue((1,new[] {new[] {0f},new[] {0f}})); precision.Codec.Precision = (Sys4NativePcmPrecision)99;
        Check(Reject(() => precision.Decoder.DecodeNext()) && precision.Decoder.ReadLength() == 0 && precision.Decoder.ReadData().Length == 0, "unknown FPU profile cannot publish guessed PCM");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-ogg-decode377-tests.json"),JsonSerializer.Serialize(new {
            status="PASS",checks,scope="Numeric native Ogg decode/EOF/cursor/PCM protocol with fake codec samples and explicit precision. No genuine codec, audio, allocation/persistence/production/native frame acceptance."
        }));
        Console.WriteLine("PASS: native Ogg decode377 checks=" + checks);
    }
}
