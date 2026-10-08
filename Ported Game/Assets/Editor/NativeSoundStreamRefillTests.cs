#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSoundStreamRefillTests
{
    private sealed class Owner : ISys4NativeSoundBufferPlayback, ISys4NativeSoundStreamBuffer
    {
        internal readonly byte[] Ring = Enumerable.Repeat((byte)0xcc, 16).ToArray();
        internal readonly List<string> Calls = new();
        internal readonly Queue<int> Locks = new();
        internal int StopResult, RestoreResult, UnlockResult, LengthDelta, SecondLength;
        internal Sys4NativeSoundStreamRefill? Stream;
        internal ISys4NativeSoundStreamDecoder? StreamDecoder;
        public int StopBuffer() { Calls.Add("stop"); return StopResult; }
        public int SetPositionZero() => 0;
        public void RewindDecoder() { StreamDecoder?.Rewind(); }
        public int Refill(int notification, Sys4NativeSoundBufferPlayback state) => Stream?.Refill(notification) ?? 1;
        public int PlayLoopingBuffer() => 0;
        public int RestoreBuffer() => Restore();
        public int Restore() { Calls.Add("restore"); return RestoreResult; }
        public void ReportFailure(int result) { Calls.Add("error" + result); }
        public int Lock(int offset, int count, out Sys4NativeSoundBufferLock regions)
        {
            Calls.Add("lock" + offset + ":" + count);
            regions = new Sys4NativeSoundBufferLock(Ring, offset, count + LengthDelta, SecondLength);
            return Locks.Count == 0 ? 0 : Locks.Dequeue();
        }
        public int Unlock(Sys4NativeSoundBufferLock regions) { Calls.Add("unlock"); return UnlockResult; }
    }
    private sealed class Decoder : ISys4NativeSoundStreamDecoder
    {
        internal readonly List<string> Calls = new();
        internal readonly (int Status, byte[] Data)[] Chunks;
        internal int Next, Rewinds;
        private byte[] data = Array.Empty<byte>();
        internal Decoder(params (int Status, byte[] Data)[] chunks) { Chunks = chunks; }
        public int DecodeNext()
        {
            Calls.Add("decode");
            if (Next == Chunks.Length) { data = Array.Empty<byte>(); return 0; }
            var chunk = Chunks[Next++]; data = chunk.Data; return chunk.Status;
        }
        public int ReadLength() { Calls.Add("length"); return data.Length; }
        public byte[] ReadData() { Calls.Add("data"); return data; }
        public void Rewind() { Calls.Add("rewind"); Rewinds++; Next = 0; }
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string meaning) { checks++; if (!v) throw new InvalidOperationException("Sound369: " + meaning); }
        void Sequence(IEnumerable<string> calls, string expected)
        { Check(string.Join(",", calls) == expected, "native order " + expected); }
        void Bytes(Owner o, params byte[] expected)
        { Check(o.Ring.SequenceEqual(expected), "independent ring byte oracle"); }
        var o = new Owner(); var s = new Sys4NativeSoundBufferPlayback(o, 16); s.Start(0);
        var d = new Decoder((0, new byte[] { 1,2,3,4,5,6,7,8,9,10 }));
        var r = new Sys4NativeSoundStreamRefill(o, d, s, 16);
        Check(r.Refill(1) == 1 && r.Leftover244C == 6 && s.Drain2458 == 1 && s.Playing2460 == 1,
            "EOF status with oversized tail keeps playing and stage1");
        Sequence(d.Calls, "decode,length,data");
        Check(r.Refill(2) == 1 && r.Leftover244C == 2, "leftover memmove, no decode");
        Sequence(d.Calls, "decode,length,data");
        Check(r.Refill(3) == 1 && r.Leftover244C == 0 && s.Drain2458 == 2 &&
            s.Refills2468 == 1 && d.Rewinds == 1 && s.Playing2460 == 1, "EOF drain and rewind");
        Sequence(d.Calls, "decode,length,data,decode,length,data,rewind");
        Bytes(o, 1,2,3,4,5,6,7,8,9,10,0,0,0xcc,0xcc,0xcc,0xcc);
        Check(r.Refill(0) == 1 && s.Drain2458 == 3 && s.Playing2460 == 1, "drain2 to3");
        Check(r.Refill(1) == 1 && s.Drain2458 == 4 && s.Playing2460 == 1, "drain3 to4");
        Check(r.Refill(2) == 1 && s.Drain2458 == 0 && s.Playing2460 == 1, "drain4 to0 remains playing");
        o.Calls.Clear();
        Check(r.Refill(3) == 1 && s.Drain2458 == 1 && s.Playing2460 == 0, "following notification Stop");
        Sequence(o.Calls, "stop");
        Bytes(o, 0,0,0,0,0,0,0,0,9,10,0,0,0,0,0,0);
        // Native ignores Stop result in stage0 and returns1.
        s.Start(0); s.Drain2458 = 0; o.StopResult = -41; o.Calls.Clear();
        Check(r.Refill(0) == 1 && s.Playing2460 == 1 && s.Drain2458 == 1, "failed retirement Stop retained query");
        Sequence(o.Calls, "stop,error-41");

        var eight = new Owner(); var es = new Sys4NativeSoundBufferPlayback(eight, 16);
        var ed = new Decoder((0, new byte[] { 11,12 }));
        var er = new Sys4NativeSoundStreamRefill(eight, ed, es, 8);
        Check(er.Refill(1) == 1 && es.Drain2458 == 2, "8-bit partial EOF");
        Bytes(eight, 11,12,0x80,0x80,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc);
        Check(er.Refill(2) == 1 && es.Drain2458 == 3, "8-bit drain silence");
        Bytes(eight, 11,12,0x80,0x80,0x80,0x80,0x80,0x80,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc);

        var loop = new Owner(); var ls = new Sys4NativeSoundBufferPlayback(loop, 16); ls.Start(-1);
        var ld = new Decoder((0, new byte[] { 21,22,23 }));
        var lr = new Sys4NativeSoundStreamRefill(loop, ld, ls, 16);
        Check(lr.Refill(1) == 1 && ls.Loops2470 == 1 && lr.Leftover244C == 2 && ls.Drain2458 == 1,
            "raw nonzero loop rewinds EOF then preserves oversized new tail");
        Sequence(ld.Calls, "decode,length,data,rewind,decode,length,data");
        Bytes(loop, 21,22,23,21,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc,0xcc);
        // Exact-full successful chunk still samples next decode before EOF.
        var exact = new Owner(); var xs = new Sys4NativeSoundBufferPlayback(exact, 16);
        var xd = new Decoder((1, new byte[] { 31,32,33,34 }), (0, Array.Empty<byte>()));
        var xr = new Sys4NativeSoundStreamRefill(exact, xd, xs, 16);
        Check(xr.Refill(1) == 1 && xs.Drain2458 == 2 && xs.Refills2468 == 1, "exact full then EOF");
        Sequence(xd.Calls, "decode,length,data,decode,rewind");

        var faults = new Owner(); var fs = new Sys4NativeSoundBufferPlayback(faults,16);
        var fd = new Decoder((0,new byte[] {41,42}));
        var fr = new Sys4NativeSoundStreamRefill(faults,fd,fs,16);
        faults.Locks.Enqueue(-42);
        Check(fr.Refill(1) == 0 && fs.Refills2468 == 0 && fd.Next == 0, "generic Lock failure no decoding");
        Sequence(faults.Calls,"lock0:4,error-42"); faults.Calls.Clear();
        faults.Locks.Enqueue(Sys4NativeSoundBufferPlayback.BufferLost);
        faults.UnlockResult = -43;
        Check(fr.Refill(1) == 0 && fs.Refills2468 == 1 && fs.Drain2458 == 2,
            "restored Lock then failed Unlock retains bytes/state changes");
        Sequence(faults.Calls,"lock0:4,restore,error0,lock0:4,unlock,error-43"); faults.Calls.Clear();
        faults.Locks.Enqueue(Sys4NativeSoundBufferPlayback.BufferLost); faults.RestoreResult = -44;
        try { fr.Refill(2); Check(false,"unknown Restore outputs reject"); }
        catch(NotSupportedException) { Check(fs.Refills2468 == 1,"failed Restore cannot invent outputs"); }
        Sequence(faults.Calls,"lock4:4,restore,error-44,error-44"); faults.Calls.Clear();
        faults.LengthDelta = 1; faults.UnlockResult = 0;
        var before = (byte[])faults.Ring.Clone();
        Check(fr.Refill(2) == 1 && fs.Refills2468 == 2 && fs.Drain2458 == 2 && before.SequenceEqual(faults.Ring),
            "first Lock length greater than request skips filling");
        Sequence(faults.Calls,"lock4:4,unlock"); faults.Calls.Clear();
        faults.LengthDelta = -1; faults.SecondLength = 1;
        try { fr.Refill(2); Check(false,"split Lock capability rejected"); }
        catch(NotSupportedException) { Check(fs.Refills2468 == 2,"split Lock cannot write uncaptured first memory"); }
        Sequence(faults.Calls,"lock4:4,unlock");
        try { fr.Refill(-1); Check(false,"negative index uncaptured"); }
        catch(NotSupportedException) { Check(fs.Refills2468 == 2,"negative index failclosed"); }
        // Same playback and refill owners: startup prefill publishes every byte
        // before Play, EOF drain retires the exact owner on its later callback.
        var joined = new Owner(); var js = new Sys4NativeSoundBufferPlayback(joined,16);
        var jd = new Decoder((0,new byte[]{51,52,53,54,55,56,57,58,59,60}));
        var jr = new Sys4NativeSoundStreamRefill(joined,jd,js,16);
        joined.Stream=jr; joined.StreamDecoder=jd;
        Check(js.Start(0)==1 && js.Playing2460==1 && js.Drain2458==2 && js.Refills2468==1,
            "joined native startup prefill before Play");
        Bytes(joined,51,52,53,54,55,56,57,58,59,60,0,0,0xcc,0xcc,0xcc,0xcc);
        Check(jr.Refill(0)==1 && jr.Refill(1)==1 && jr.Refill(2)==1 && js.Playing2460==1,
            "joined stream holds query until drain completes");
        Check(jr.Refill(3)==1 && js.Playing2460==0 && js.Drain2458==1,
            "joined stream stops same physical playback owner");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-sound-refill369-tests.json"),JsonSerializer.Serialize(new {
            status="PASS",checks,scope="Native contiguous-ring refill/EOF tails, drain, loop and error ordering with independent literal bytes. Fake buffer/decoder; no actual codec, physical notification cadence, bank synchronization, Unity audio or persistence." },new JsonSerializerOptions{WriteIndented=true}));
    }
}
