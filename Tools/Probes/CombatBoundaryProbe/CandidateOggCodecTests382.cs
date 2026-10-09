#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class CandidateOggCodecTests382
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        internal readonly byte[] Bytes;
        internal int Position,Reads,Closes;
        internal bool Closed;
        internal Handle(byte[] bytes){Bytes=bytes;}
        public uint Seek(int value,int origin){if(Closed)throw new InvalidOperationException("Closed fixture handle");Position=origin==0?value:checked(Position+value);return unchecked((uint)Position);}
        public bool Read(byte[] destination,int count,out uint read){if(Closed)throw new InvalidOperationException("Closed fixture handle");int n=Math.Min(count,Bytes.Length-Position);Buffer.BlockCopy(Bytes,Position,destination,0,n);Position+=n;read=(uint)n;Reads++;return true;}
        public bool Close(){Closed=true;Closes++;return true;}
    }
    internal static void Run(string output,string dll)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidOperationException("Candidate382: "+why);}
        void Reject<T>(Action action,string why) where T:Exception
        {bool rejected=false;try{action();}catch(T){rejected=true;}Check(rejected,why);}
        var rows=new List<object>();
        foreach(int precision in new[]{24,53})
        {
            var diagnostics=new List<string>();using var codec=new CandidateOggCodec382(dll,precision,diagnostics.Add);
            uint before=codec.ReadWord();Check(codec.OwnerCount==1&&codec.LiveFlags==0,"owned allocation has no assumed initialized library state");
            string fixture=Path.Combine(output,"owned-silence-"+precision+".ogg");int size=codec.WriteOwnedFixture(fixture);var data=File.ReadAllBytes(fixture);
            Check(size==data.Length&&size>0&&codec.ReadWord()==before&&codec.LiveFlags==0,"owned encoded fixture does not alter caller CW or owner state");
            var handle=new Handle(data);var cursor=new Sys4NativeResourceCursor(handle,0,()=>throw new Exception("unexpected invalid close"));
            var decoder=new Sys4NativeOggInitialization(codec,()=>data.Length);
            Check(codec.LiveFlags==1&&decoder.OutputLength26DC==null&&decoder.HasPcm26D4==null,"same managed constructor initializes sync only; class knownness retained");
            var format=decoder.Initialize(cursor) as Sys4NativeOggPcmFormat;
            Check(format!=null&&format.Channels==1&&format.Rate==44100&&format.BlockAlignment==2&&format.AverageBytesPerSecond==88200,"genuine header state produces literal fixture format");
            Check(codec.LiveFlags==63&&decoder.Initialized26FC==1&&decoder.Start2700==0&&decoder.FrameTarget2408==4096&&decoder.Remaining26E0==0&&cursor.SavedPosition428==data.Length&&cursor.Active42C==0&&handle.Reads==2,"real header callbacks/cursor plus native extra zero read");
            var hashes=new List<string>();var blocks=new List<int>();
            for(int pass=0;pass<2;pass++)
            {
                using var pcm=new MemoryStream();int count=0,status;
                while((status=decoder.DecodeNext())!=0){if(++count>32)throw new Exception("bounded candidate stream");var bytes=decoder.ReadData();Check(bytes.Length==decoder.ReadLength()&&bytes.All(b=>b==0),"real sample copies feed managed quantization into literal silence");pcm.Write(bytes);}
                var result=pcm.ToArray();string hash=Convert.ToHexString(SHA256.HashData(result));
                Check(status==0&&result.Length==9344&&count==5&&hash==Convert.ToHexString(SHA256.HashData(new byte[9344])),"independent381 old granule oracle4672 frames and exact PCM bytes");
                Check(decoder.Eof26D0==1&&decoder.Initialized26FC==0&&decoder.HasPcm26D4==1&&decoder.ReadLength()==0&&codec.LiveFlags==1&&cursor.Active42C==0,"native EOF cleanup retains class PCM ownership, codec sync remains live");
                Check(codec.ReadWord()==before,"all genuine codec callbacks restore caller FPU control");
                hashes.Add(hash);blocks.Add(count);
                if(pass==0){Check(decoder.Rewind()!=null&&decoder.Eof26D0==0&&decoder.HasPcm26D4==0&&codec.LiveFlags==63&&handle.Reads==4,"rewind reinitializes same real codec/resource and extra read");}
            }
            Check(hashes[0]==hashes[1],"same real owner rewind reproduces byte-exact PCM");
            decoder.Destroy();Check(codec.LiveFlags==0&&handle.Closed&&handle.Closes==1&&!cursor.HandlePresent&&codec.ReadWord()==before,"recovered destroy releases sync then closes owned resource");
            codec.Dispose();Check(codec.RetiredOwnerCount==0,"bridge ownership retires before library unload");
            Reject<ObjectDisposedException>(()=>codec.ReadWord(),"disposed CW getter must not call unloaded export");
            Reject<ObjectDisposedException>(()=>{_=codec.LiveFlags;},"disposed live flags must not call unloaded export");
            Reject<ObjectDisposedException>(()=>{_=codec.OwnerCount;},"disposed owner getter must not call unloaded export");
            Reject<ObjectDisposedException>(()=>codec.WriteOwnedFixture(Path.Combine(output,"forbidden-after-dispose.ogg")),"disposed fixture writer must not call unloaded export");
            Reject<ObjectDisposedException>(()=>codec.CommitInput(1),"disposed commit must reject before pointer query/copy");
            Reject<ObjectDisposedException>(()=>codec.InitializeSync(),"disposed general codec call must not call unloaded export");
            using(var safety=new CandidateOggCodec382(dll,precision,diagnostics.Add))
            {
                Reject<InvalidOperationException>(()=>safety.CommitInput(1),"no sync allocation means no writable input pointer");
                safety.InitializeSync();
                Reject<InvalidOperationException>(()=>safety.CommitInput(1),"sync initialization alone does not reserve input");
                safety.ReserveInput4096();safety.CommitInput(0);
                Reject<InvalidOperationException>(()=>safety.CommitInput(1),"completed reservation cannot be reused");
                safety.ReserveInput4096();safety.ResetSync();
                Reject<InvalidOperationException>(()=>safety.CommitInput(1),"reset retires pending input reservation");
                safety.ReserveInput4096();safety.ClearSyncStorage();
                Reject<InvalidOperationException>(()=>safety.CommitInput(1),"freed sync pointer rejected before managed copy");
                Reject<NotSupportedException>(()=>safety.PageEof(),"freed sync storage has no live page view");
                Check(safety.LiveFlags==0,"invalid sequences do not leave live codec allocations");
                safety.Dispose();Check(safety.RetiredOwnerCount==0,"invalid-sequence owner retires before library unload");
            }
            using(var packet=new CandidateOggCodec382(dll,precision,diagnostics.Add))
            {
                packet.InitializeSync();var reserved=packet.ReserveInput4096();Buffer.BlockCopy(data,0,reserved,0,data.Length);packet.CommitInput((uint)data.Length);
                if(packet.PageOut()!=1)throw new Exception("owned BOS page missing");int serial=packet.PageSerial();packet.InitializeStream(serial);packet.InitializeInfo();packet.InitializeComments();
                packet.PageIn();if(packet.PacketOut()!=1||packet.HeaderIn()!=0)throw new Exception("owned first header missing");
                packet.ClearStream();Reject<NotSupportedException>(()=>packet.HeaderIn(),"stream free invalidates packet storage before header parser");
                packet.InitializeStream(serial);Reject<NotSupportedException>(()=>packet.HeaderIn(),"new stream cannot reuse freed old packet");
                packet.PageIn();Reject<NotSupportedException>(()=>packet.HeaderIn(),"page body mutation requires a fresh packet view");
                packet.ClearStream();packet.ClearComments();packet.ClearInfo();packet.ClearSyncStorage();
                Check(packet.LiveFlags==0,"packet safety fixture retires every owned allocation");
            }
            using(var pcmSafety=new CandidateOggCodec382(dll,precision,diagnostics.Add))
            {
                var pcmHandle=new Handle(data);var pcmCursor=new Sys4NativeResourceCursor(pcmHandle,0,()=>throw new Exception("unexpected close"));
                var pcmDecoder=new Sys4NativeOggInitialization(pcmSafety,()=>data.Length);pcmDecoder.Initialize(pcmCursor);
                if(pcmDecoder.DecodeNext()!=1||pcmSafety.ReadPcmChannel(0)==IntPtr.Zero)throw new Exception("owned PCM view missing");
                pcmSafety.ClearBlock();pcmSafety.ClearSynthesis();
                Check(pcmSafety.ReadPcmChannel(0)==IntPtr.Zero&&pcmSafety.PcmOut(out _)<=0,"freed DSP cannot expose prior PCM even while Info remains live");
                pcmSafety.ConsumeFrames(1); // Native cleared-DSP consume/query early returns remain callable.
                pcmSafety.ClearStream();pcmSafety.ClearComments();pcmSafety.ClearInfo();pcmSafety.ClearSyncStorage();pcmCursor.Close();
                Check(pcmSafety.LiveFlags==0&&pcmHandle.Closes==1,"PCM guard fixture retires codec and resource without implicit cleanup");
            }
            rows.Add(new{precision,fixtureBytes=size,fixtureSha256=Convert.ToHexString(SHA256.HashData(data)),callerCW=before,pcmSha256=hashes[0],frames=4672,blocks,diagnostics});
        }
        File.WriteAllText(Path.Combine(output,"candidate-ogg382-tests.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_MANAGED_REAL_CODEC_CANDIDATE",checks,rows,
            scope="Actual public1.0 x86 codec state through shared managed native initializer/decode/resource lifecycle, explicit owned24/53 round-to-nearest precision, owned silence/repeat/rewind/retirement and invalid input/packet/PCM/disposed guards. Not original entire codec/FPU/game PCM/physical audio/persistence/Unity/production/C3 acceptance."}));
        Console.WriteLine("PASS: managed real codec candidate382 checks="+checks);
    }
    internal static void RunSignal384(string output,string dll)
    {
        Directory.CreateDirectory(output);int checks=0;var rows=new List<object>();
        void Check(bool value,string why){checks++;if(!value){File.WriteAllText(Path.Combine(output,"signal-failure384.json"),JsonSerializer.Serialize(new{status="FAIL_SCOPED_SIGNAL_BINDING",checks,why}));throw new InvalidOperationException("Signal384: "+why);}}
        foreach(int initial in new[]{24,53})
        {
            using var codec=new CandidateOggCodec382(dll,initial,_=>{});uint caller=codec.ReadWord();
            try{
            string malformed=Path.Combine(output,"owned-invalid-"+initial+".ogg"),missingOutput=Path.Combine(output,"invalid-output-"+initial+".pcm");File.WriteAllBytes(malformed,new byte[13]);
            Check(codec.WriteSignalReference(malformed,missingOutput,initial,initial)==0&&codec.SignalStateCount==0&&!File.Exists(missingOutput)&&codec.ReadWord()==caller,"reference failure clears its allocated sync state, restores caller CW and publishes no PCM");
            string encoded=Path.Combine(output,"owned-stereo-"+initial+".ogg");int size=codec.WriteOwnedSignal(encoded);byte[] source=File.ReadAllBytes(encoded);
            Check(size==source.Length&&size>4096&&codec.LiveFlags==0&&codec.SignalStateCount==0&&codec.ReadWord()==caller,"owned stereo signal exercises multiple input reservations and preserves caller");
            var handle=new Handle(source);var cursor=new Sys4NativeResourceCursor(handle,0,()=>throw new Exception("unexpected close"));
            var decoder=new Sys4NativeOggInitialization(codec,()=>source.Length);var format=decoder.Initialize(cursor) as Sys4NativeOggPcmFormat;
            Check(format!=null&&format.Channels==2&&format.Rate==44100&&format.BlockAlignment==4&&format.AverageBytesPerSecond==176400&&decoder.FrameTarget2408==2048,"real stereo header/format/frame target");
            var passes=new List<object>();
            foreach(int bits in new[]{initial,initial==24?53:24})
            {
                codec.SetOwnedPrecision(bits);
                Check(codec.ReadKnownPrecision()==(bits==24?Sys4NativePcmPrecision.Single24:Sys4NativePcmPrecision.Double53)&&codec.ReadWord()==caller,"owned context change updates conversion profile without changing caller CW");
                string reference=Path.Combine(output,"reference-"+initial+"-"+bits+".pcm");int length=codec.WriteSignalReference(encoded,reference,initial,bits);byte[] expected=File.ReadAllBytes(reference);
                Check(length==expected.Length&&length>0&&codec.SignalStateCount==0&&codec.ReadWord()==caller,"direct public C codec plus x87 multiply/SSE2 truncate reference preserves caller");
                using var pcm=new MemoryStream();int blocks=0,status;
                while((status=decoder.DecodeNext())!=0){if(++blocks>256)throw new Exception("bounded signal stream");byte[] part=decoder.ReadData();if(part.Length!=decoder.ReadLength()||part.Length%4!=0)throw new Exception("stereo known-prefix alignment");pcm.Write(part);}
                byte[] actual=pcm.ToArray();
                File.WriteAllBytes(Path.Combine(output,"managed-"+initial+"-"+bits+".pcm"),actual);
                Check(actual.SequenceEqual(expected),"managed callbacks/resource/refill/interleaving/quantization match direct C hardware reference byte-exactly");
                Check(actual.Any(b=>b!=0)&&Enumerable.Range(0,actual.Length/4).Any(i=>actual[i*4]!=actual[i*4+2]||actual[i*4+1]!=actual[i*4+3]),"non-silent distinguishable channels exercise actual sample conversion");
                Check(status==0&&blocks>1&&codec.LiveFlags==1&&decoder.Eof26D0==1&&decoder.Initialized26FC==0&&handle.Reads>2&&cursor.Active42C==0&&codec.ReadWord()==caller,"actual streaming EOF/cleanup across multiple4096 input reads");
                passes.Add(new{bits,bytes=actual.Length,blocks,reads=handle.Reads,sha256=Convert.ToHexString(SHA256.HashData(actual))});
                if(bits==initial)Check(decoder.Rewind()!=null&&codec.LiveFlags==63,"same real owner rewinds before explicit alternate precision");
            }
            decoder.Destroy();Check(codec.LiveFlags==0&&handle.Closes==1&&codec.ReadWord()==caller,"signal decoder/resource retire with caller CW restored");
            bool unsupported=false;try{codec.SetOwnedPrecision(64);}catch(NotSupportedException){unsupported=true;}
            Check(unsupported&&codec.LiveFlags==0,"unsupported owned precision rejected rather than silently selected");
            codec.Dispose();Check(codec.RetiredOwnerCount==0,"signal library unload follows complete owner retirement");
            rows.Add(new{initial,encodedBytes=size,encodedSha256=Convert.ToHexString(SHA256.HashData(source)),callerCW=caller,passes});
            }catch(Exception error){File.WriteAllText(Path.Combine(output,"signal-exception384.json"),JsonSerializer.Serialize(new{status="FAIL_SCOPED_SIGNAL_BINDING",initial,checks,error=error.ToString()}));throw;}
        }
        File.WriteAllText(Path.Combine(output,"candidate-signal384-tests.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NON_SILENT_CODEC_BINDING",checks,rows,
            scope="Owned synthetic stereo sawtooth; real candidate public1.0 C codec direct hardware conversion versus shared managed native protocol. Explicit24/53 contexts switched on same owner after rewind. Not independent native synthesis/math/PCM, original caller/thread observation, physical audio, Unity, persistence, production or C3 acceptance."}));
        Console.WriteLine("PASS: candidate non-silent stereo binding384 checks="+checks);
    }
}
