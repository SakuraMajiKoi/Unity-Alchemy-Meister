using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;
using UnityEngine;

namespace Kamidori.Editor
{
// Milestone 535 equivalence proof for Sys4NativeOggPreparedStreams: a live stream decoded through a prepared transcript (verified replay, then the adopted worker, or a
// rebuilt worker on mismatch) must write byte-identical PCM into its buffer, refill by refill, to the same stream decoded without preparation. The buffer path is the real
// Sys4NativeSoundBufferPlayback.Start plus Sys4NativeSoundStreamRefill code over an in-memory buffer; codec workers are real owned workers.
internal static class NativeOggPreparedStreamTests
{
    [Serializable] private sealed class Report
    {
        public string status="FAIL",scope="Prepared Ogg stream (535) vs unprepared decode: byte-identical buffer contents after Start and every following refill, on real owned codec workers and the real refill code; four cases: same resource (adoption), different resource (rebuild at first input), same resource altered at 8 KB (inside the transcript: rebuild after claim) and at 64 KB (beyond the transcript: adoption, then live input on the adopted worker).";
        public int cases,refills,comparedBytes,adopted,rebuilt;public string outcomes="";public string failure="";
    }

    private sealed class Memory : ISys4NativeSoundBufferPlayback, ISys4NativeSoundStreamBuffer
    {
        internal readonly byte[] Buffer;internal Sys4NativeSoundStreamRefill Stream=null!;
        internal Memory(int bytes){Buffer=new byte[bytes];}
        public int StopBuffer()=>0;public int SetPositionZero()=>0;
        public void RewindDecoder()=>throw new NotSupportedException("fresh start");
        public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>Stream.Refill(notification);
        public int PlayLoopingBuffer()=>0;public int RestoreBuffer()=>0;
        public void ReportFailure(int hresult)=>throw new InvalidOperationException("buffer failure "+hresult);
        public int Lock(int offset,int count,out Sys4NativeSoundBufferLock regions){regions=new Sys4NativeSoundBufferLock(Buffer,offset,count,0);return 0;}
        public int Restore()=>0;public int Unlock(Sys4NativeSoundBufferLock regions)=>0;
    }

    // One stream: header, Initialize, Start(mode 0), then extra refills cycling the four notifications. Returns the buffer snapshot after Start and after each refill.
    private static List<byte[]> Decode(Sys4NativePcmResource resource,ISys4NativeOggDecodeCodec codec,Sys4NativeDirectSoundBank bank,int extraRefills)
    {
        var cursor=new Sys4NativeResourceCursor(resource,0,()=>{});
        if(cursor.ReadKnownHeader()!=0x5367674fu)throw new InvalidOperationException("not OggS");
        var decoder=Sys4NativeOggSoundFactory.CreateOggDecoder(codec,()=>resource.Length,bank);
        if(!(decoder.Initialize(cursor) is Sys4NativeOggPcmFormat format))throw new InvalidOperationException("initialize");
        var bytes=unchecked((int)((format.AverageBytesPerSecond&0x3fffffffu)<<1));
        var memory=new Memory(bytes);var playback=new Sys4NativeSoundBufferPlayback(memory,bytes);
        memory.Stream=new Sys4NativeSoundStreamRefill(memory,decoder,playback,format.Bits);
        var snapshots=new List<byte[]>();
        if(playback.Start(0)!=1)throw new InvalidOperationException("start");
        snapshots.Add((byte[])memory.Buffer.Clone());
        for(var n=0;n<extraRefills;n++){memory.Stream.Refill(n%4);snapshots.Add((byte[])memory.Buffer.Clone());}
        decoder.Destroy();
        return snapshots;
    }

    internal static void Run(string output,Kamidori.Runtime.Sys4CanonicalSoundHost sound,Sys4NativePcmResource primary,Sys4NativePcmResource other)
    {
        var report=new Report();
        try
        {
            const int extra=24; // six buffer turns past the start: covers the end of the transcript and the adopted worker's continuation
            var bank=sound.Bank;
            void Case(string name,Sys4NativePcmResource prepared,Sys4NativePcmResource live)
            {
                var reference=Decode(live.CopyFresh(),sound.Workers.Take(),bank,extra);
                using var streams=new Sys4NativeOggPreparedStreams(sound.Workers.Take,sound.CodecDiagnostics.Add);
                streams.Prepare(prepared,bank,0);streams.Complete(60000);
                var candidate=Decode(live.CopyFresh(),streams.CreateCodec(),bank,extra);
                if(candidate.Count!=reference.Count)throw new InvalidOperationException(name+": snapshot count");
                for(var k=0;k<reference.Count;k++)
                {
                    if(!candidate[k].AsSpan().SequenceEqual(reference[k]))throw new InvalidOperationException(name+": buffer differs after "+(k==0?"Start":"refill "+k));
                    report.comparedBytes+=reference[k].Length;report.refills++;
                }
                report.adopted+=streams.Adopted;report.rebuilt+=streams.Rebuilt;report.outcomes+=(report.outcomes.Length==0?"":";")+name+"="+string.Join(",",streams.Outcomes);report.cases++;
            }
            Case("same",primary,primary);
            Case("other",other,primary);
            Case("altered-early",primary,AlterAfter(primary,8192));
            Case("altered-late",primary,AlterAfter(primary,65536));
            string Outcome(string name)=>report.outcomes.Split(';').Single(o=>o.StartsWith(name+"="));
            if(!Outcome("same").EndsWith(":adopted")||!Outcome("other").Contains("rebuilt-after-")||!Outcome("altered-early").Contains(":rebuilt-after-")||!Outcome("altered-early").StartsWith("altered-early=BGM")||!Outcome("altered-late").EndsWith(":adopted"))
                throw new InvalidOperationException("unexpected replay outcomes: "+report.outcomes);
            report.status="PASS";
        }
        catch(Exception e){report.failure=e.ToString();}
        File.WriteAllText(Path.Combine(output,"native-ogg-prepared535-tests.json"),JsonUtility.ToJson(report,true));
        if(report.status!="PASS")throw new InvalidOperationException("Prepared Ogg stream equivalence failed: "+report.failure);
    }

    // Same resource with one byte flipped beyond offset: identical header and first input chunks, so the transcript is claimed and then diverges.
    private static Sys4NativePcmResource AlterAfter(Sys4NativePcmResource resource,int offset)
    {
        var bytes=new byte[resource.Length];var copy=resource.CopyFresh();copy.Read(bytes,bytes.Length,out _);
        if(bytes.Length<=offset+16)throw new InvalidOperationException("resource too short for the altered case");
        bytes[offset+7]^=0x5A;
        return new Sys4NativePcmResource(resource.SourceId,resource.LogicalId+"+altered",bytes);
    }
}
}
