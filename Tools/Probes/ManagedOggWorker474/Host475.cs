using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class Host475
{
    sealed class Handle : ISys4NativeResourceHandle
    {
        readonly byte[] bytes; internal int Position, Reads, Closes;
        internal Handle(byte[] bytes) { this.bytes = bytes; }
        public uint Seek(int value,int origin) { Position=origin==0?value:checked(Position+value);return (uint)Position; }
        public bool Read(byte[] output,int count,out uint read) { int n=Math.Min(count,bytes.Length-Position);Buffer.BlockCopy(bytes,Position,output,0,n);Position+=n;Reads++;read=(uint)n;return true; }
        public bool Close() { Closes++;return true; }
    }
    static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data));
    static int Main(string[] args)
    {
        try
        {
            if(args.Length!=5||IntPtr.Size!=8)return 2;
            string output=args[0],dll=args[1],worker=args[2],fixtures=args[3];Directory.CreateDirectory(output);
            using var native=JsonDocument.Parse(File.ReadAllBytes(args[4]));var gold=native.RootElement;
            int cases=0,streams=0,checks=0,publications=0,totalBytes=0,totalFrames=0;var rows=new List<object>();
            void Check(bool value,string why){checks++;if(!value)throw new InvalidOperationException("Context475:"+why);}
            for(int f=0;f<4;f++)foreach(int initial in new[]{24,53})foreach(int decode in new[]{24,53})
            {
                string name="owned-"+(f<2?"stereo":"silence")+"-"+(f%2==0?24:53)+".ogg";byte[] encoded=File.ReadAllBytes(Path.Combine(fixtures,name));
                using var codec=new OwnedOggWorker475(worker,dll,output,initial,_=>{});
                uint caller=codec.ReadWord();var handle=new Handle(encoded);var cursor=new Sys4NativeResourceCursor(handle,0,()=>throw new Exception("invalid close"));
                var owner=new Sys4NativeOggInitialization(codec,()=>encoded.Length);
                Check(owner.Initialize(cursor) is Sys4NativeOggPcmFormat,"genuine managed initialization");
                codec.SetOwnedPrecision(decode);
                for(int epoch=0;epoch<2;epoch++)
                {
                    using var floats=new MemoryStream();using var raw=new BinaryWriter(floats,System.Text.Encoding.UTF8,true);using var pcm=new MemoryStream();int frames=0,blocks=0;
                    codec.ObservePcm=(channels,count)=>{Check(count<=4096/channels.Length,"whole native available PCM publication in fixture");for(int i=0;i<count;i++)foreach(var channel in channels)raw.Write(channel[i]);frames+=count;};
                    int status;while((status=owner.DecodeNext())!=0){if(++blocks>256)throw new Exception("bounded stream");byte[] data=owner.ReadData();Check(data.Length==owner.ReadLength(),"known written prefix");pcm.Write(data);}
                    byte[] actual=pcm.ToArray();raw.Flush();string integerHash=Hash(actual),floatHash=Hash(floats.ToArray());
                    // Native473: fixture/initial/decode/rawflag/pass. Flag1 is the independently proved SSE2 conversion route.
                    int index=f*16+(initial==24?0:8)+(decode==24?0:4)+2+epoch;
                    Check(integerHash==gold.GetProperty("integerHashes")[index].GetString(),"native complete S16 context hash");
                    Check(floatHash==gold.GetProperty("pcmHashes")[index].GetString(),"native complete float coefficient context hash");
                    Check(codec.ReadWord()==caller&&codec.LiveFlags==1&&owner.Initialized26FC==0&&owner.Eof26D0==1&&owner.HasPcm26D4==1&&cursor.Active42C==0,"EOF native fields and restored worker caller context");
                    int reads=handle.Reads;Check(owner.DecodeNext()==0&&owner.ReadLength()==0&&handle.Reads==reads&&codec.LiveFlags==1,"native retained-HasPCM post-EOF poll performs no read/implicit initialization");
                    rows.Add(new{fixture=f,initial,decode,epoch,nativeIndex=index,integerHash,floatHash,frames,bytes=actual.Length,blocks,reads});streams++;publications+=blocks;totalBytes+=actual.Length;totalFrames+=frames;
                    codec.ObservePcm=null;
                    if(epoch==0)Check(owner.Rewind()!=null&&codec.ReadKnownPrecision()==(decode==24?Sys4NativePcmPrecision.Single24:Sys4NativePcmPrecision.Double53)&&codec.LiveFlags==63,"reconstruct coefficients at current decode context,not initial context");
                }
                owner.Destroy();Check(handle.Closes==1&&codec.LiveFlags==0&&!cursor.HandlePresent,"same managed owner cleanup");codec.Dispose();Check(codec.RetiredOwnerCount==0,"codec worker logical retirement");cases++;
            }
            File.WriteAllText(Path.Combine(output,"contexts475.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_MANAGED_WORKER_CONTEXT_MATRIX",hostPointerBytes=IntPtr.Size,cases,streams,checks,publications,totalBytes,totalFrames,rows,scope="Unchanged managed native protocol and public codec worker versus actual native473 float/S16/context reconstruction across four owned384 fixtures. Explicit fixture contexts only; no live FPU scheduling/physical audio/persistence/Unity/production/C3 acceptance."}));
            Console.WriteLine("PASS:managed context matrix16cases/32streams; all native float and S16 hashes.");return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.GetType().Name+":"+e.Message);return 1;}
    }
}
