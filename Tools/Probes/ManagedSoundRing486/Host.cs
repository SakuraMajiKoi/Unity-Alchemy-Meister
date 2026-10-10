using System.Collections.Concurrent;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Kamidori.Scripting;

internal static class Host486
{
    sealed class Handle : ISys4NativeResourceHandle
    {
        readonly byte[] bytes;internal int Position,Reads,Closes;
        internal Handle(byte[] bytes){this.bytes=bytes;}
        public uint Seek(int value,int origin){Position=origin==0?value:checked(Position+value);return (uint)Position;}
        public bool Read(byte[] output,int count,out uint read){int n=Math.Min(count,bytes.Length-Position);System.Buffer.BlockCopy(bytes,Position,output,0,n);Position+=n;Reads++;read=(uint)n;return true;}
        public bool Close(){Closes++;return true;}
    }
    sealed class ThreadOwner : IDisposable
    {
        readonly BlockingCollection<Action> queue=new();readonly Thread thread;
        internal ThreadOwner(){thread=new Thread(()=>{foreach(var operation in queue.GetConsumingEnumerable())operation();}){IsBackground=true,Name="Owned managed audio486"};thread.Start();}
        internal void Run(Action operation)
        {
            using var done=new ManualResetEventSlim();Exception? error=null;
            queue.Add(()=>{try{operation();}catch(Exception e){error=e;}finally{done.Set();}});
            if(!done.Wait(30000))throw new Exception("Owned managed audio callback timeout");
            if(error!=null)ExceptionDispatchInfo.Capture(error).Throw();
        }
        public void Dispose(){queue.CompleteAdding();if(!thread.Join(30000))throw new Exception("Owned managed audio retirement timeout");queue.Dispose();}
    }
    sealed class Decoder : ISys4NativeSoundStreamDecoder
    {
        internal Sys4NativeOggInitialization Owner=null!;internal List<int> Calls=new();
        internal List<(int Status,byte[] Data)> Publications=new();
        public int DecodeNext(){Calls.Add(1);int status=Owner.DecodeNext();Publications.Add((status,Owner.ReadData().ToArray()));return status;}
        public int ReadLength(){Calls.Add(2);return Owner.ReadLength();}
        public byte[] ReadData(){Calls.Add(3);return Owner.ReadData();}
        public void Rewind(){Calls.Add(4);if(Owner.Rewind()==null)throw new Exception("Genuine managed rewind failed");}
    }
    sealed class Buffer : ISys4NativeSoundBufferPlayback,ISys4NativeSoundStreamBuffer
    {
        internal byte[] Ring=Array.Empty<byte>();internal List<int> Calls=new();internal Decoder Decoder=null!;
        internal Sys4NativeSoundStreamRefill Stream=null!;
        public int StopBuffer(){Calls.Add(13);return 0;}
        public int SetPositionZero(){Calls.Add(14);return 0;}
        public void RewindDecoder()=>Decoder.Rewind();
        public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>Stream.Refill(notification);
        public int PlayLoopingBuffer(){Calls.Add(12);return 0;}
        public int RestoreBuffer()=>throw new NotSupportedException("Unassessed physical restore");
        public void ReportFailure(int result)=>throw new NotSupportedException("Unassessed physical error:"+result);
        public int Lock(int offset,int count,out Sys4NativeSoundBufferLock regions){Calls.AddRange(new[]{10,offset,count});regions=new Sys4NativeSoundBufferLock(Ring,offset,count,0);return 0;}
        public int Unlock(Sys4NativeSoundBufferLock regions){Calls.Add(11);return 0;}
        public int Restore()=>throw new NotSupportedException("Unassessed physical restore");
    }
    sealed class Channel : ISys4NativeSoundBankChannel
    {
        internal Sys4NativeSoundBufferPlayback State=null!;internal Sys4NativeSoundStreamRefill Stream=null!;
        public int Playing2460=>State.Playing2460;
        public int Start(int mode)=>State.Start(mode);public int Stop()=>State.Stop();
        public int Resume()=>State.Resume();public void SeekTime(int milliseconds)=>throw new NotSupportedException("Unassessed seek producer");
        public int Refill(int notification)=>Stream.Refill(notification);
    }
    static int Main(string[] args)
    {
        try
        {
            if(args.Length!=5||IntPtr.Size!=8)return 2;
            string output=args[0],dll=args[1],worker=args[2],fixtures=args[3];Directory.CreateDirectory(output);
            using var oracle=JsonDocument.Parse(File.ReadAllBytes(args[4]));var nativeRows=oracle.RootElement.GetProperty("rows").EnumerateArray().GroupBy(row=>row.GetProperty("caseId").GetInt32());
            int cases=0,actions=0,checks=0,notifications=0,decodeCalls=0,positive=0,totalBytes=0,rewinds=0;var results=new List<object>();
            void Check(bool value,string why){checks++;if(!value)throw new Exception("Managed genuine ring486:"+why);}
            foreach(var nativeCase in nativeRows)
            {
                var first=nativeCase.First();int f=first.GetProperty("fixture").GetInt32(),initial=first.GetProperty("initial").GetInt32();
                string name="owned-"+(f<2?"stereo":"silence")+"-"+(f%2==0?24:53)+".ogg";byte[] encoded=File.ReadAllBytes(Path.Combine(fixtures,name));
                var diagnostics=new List<string>();using var codec=new OwnedOggWorker474(worker,dll,output,initial,diagnostics.Add);
                var handle=new Handle(encoded);var resource=new Sys4NativeResourceCursor(handle,0,()=>throw new Exception("Unknown resource close"));
                var owner=new Sys4NativeOggInitialization(codec,()=>encoded.Length);Check(owner.Initialize(resource) is Sys4NativeOggPcmFormat,"live managed genuine initialization");
                var format=owner.Format!;int size=unchecked((int)((format.AverageBytesPerSecond&0x3fffffffu)<<1));Check(size==first.GetProperty("bufferBytes").GetInt32(),"native PCM format determines ring size");
                var calls=new List<int>();var decoder=new Decoder{Owner=owner,Calls=calls};var buffer=new Buffer{Decoder=decoder,Calls=calls,Ring=new byte[size]};Array.Fill(buffer.Ring,(byte)0xCC);
                var bank=new Sys4NativeSoundBankProtocol((_,_)=>throw new Exception("Unexpected bank bounds"),(_,_)=>throw new Exception("Unexpected bank readiness"),(_,_)=>throw new Exception("Unassessed physical gain")){Control408Present=true};
                var gate=bank.ReadGate(0);var state=new Sys4NativeSoundBufferPlayback(buffer,size,gate);var stream=new Sys4NativeSoundStreamRefill(buffer,decoder,state,format.Bits);buffer.Stream=stream;bank.AdoptKnownChannel(0,new Channel{State=state,Stream=stream});
                using(var audioThread=new ThreadOwner())
                {
                    foreach(var row in nativeCase)
                    {
                        int op=row.GetProperty("op").GetInt32(),arg=row.GetProperty("arg").GetInt32(),status=1;
                        calls.Clear();decoder.Publications.Clear();
                        if(op==1)status=bank.Start(0,arg);
                        else if(op==0)status=bank.Stop(0);
                        else if(op==2){audioThread.Run(()=>{codec.SetOwnedPrecision(53);Check(bank.DispatchNotification((uint)arg),"actual shared managed bank dispatch");});notifications++;}
                        else throw new Exception("Unknown actual native action");
                        int[] fields={stream.Leftover244C,state.LoopMode2450,state.Drain2458,state.Fresh245C,state.Playing2460,state.Resume2464,state.Refills2468,unchecked((int)state.SeekBytes246C),state.Loops2470,gate.Counter};
                        Check(status==row.GetProperty("status").GetInt32(),"native action return");Check(Convert.ToHexString(buffer.Ring)==row.GetProperty("ring").GetString(),"complete native ring bytes");Check(fields.SequenceEqual(row.GetProperty("state").EnumerateArray().Select(x=>x.GetInt32())),"complete known state/counter");Check(calls.SequenceEqual(row.GetProperty("calls").EnumerateArray().Select(x=>x.GetInt32())),"native decoder/buffer callback order");
                        var chunks=row.GetProperty("chunks").EnumerateArray().ToArray();Check(chunks.Length==decoder.Publications.Count,"genuine decode call count");
                        for(int i=0;i<chunks.Length;i++){var chunk=decoder.Publications[i];Check(chunk.Status==chunks[i].GetProperty("status").GetInt32(),"native decode status");Check(Convert.ToHexString(chunk.Data)==chunks[i].GetProperty("data").GetString(),"each actual native S16 publication");decodeCalls++;if(chunk.Status!=0){positive++;totalBytes+=chunk.Data.Length;}}
                        rewinds+=calls.Count(value=>value==4);Check(resource.Active42C==0&&owner.Remaining26E0==encoded.Length-handle.Position,"managed cursor/remaining ownership after ring action");
                        results.Add(new{caseId=cases,action=row.GetProperty("action").GetInt32(),op,arg,remaining=owner.Remaining26E0,position=handle.Position,reads=handle.Reads,playing=bank.Query(0),state=fields,publications=chunks.Length});actions++;
                    }
                }
                owner.Destroy();Check(handle.Closes==1&&!resource.HandlePresent&&codec.LiveFlags==0,"genuine managed resource/codec retirement after callback thread");codec.Dispose();Check(codec.RetiredOwnerCount==0,"public codec worker logical release");cases++;
            }
            Check(cases==32&&actions==96&&notifications==48&&decodeCalls==7544&&positive==7344&&totalBytes==4845568,"complete actual native484 workload");
            File.WriteAllText(Path.Combine(output,"managed-ring486.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_LIVE_MANAGED_GENUINE_RING_BANK",cases,actions,notifications,decodeCalls,positive,totalBytes,rewinds,checks,rows=results,scope="Unchanged shared C# resource/Ogg/quantizer/ring/playback/bank services with genuine public x86 codec worker,explicit main24/53 and owned managed notification-thread53 requests. Each native484 publication/full ring/state/callback matches across32cases. Native conversion flag0/1 are oracle routes;managed exact quantization has no hardware-route selection. Owned memory buffers/synthetic notifications;not native physical cadence,portable Unity binding,canonical Sound,persistence,production,C3."}));Console.WriteLine("PASS:live managed genuine ring/bank versus native484;"+checks+" checks");return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetType().Name+":"+e.Message);return 1;}
    }
}
