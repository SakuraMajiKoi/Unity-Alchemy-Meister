using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;

internal static class Host484
{
    sealed class Decoder : ISys4NativeSoundStreamDecoder
    {
        internal JsonElement[] Chunks=Array.Empty<JsonElement>();
        internal int Next;
        internal byte[] Data=Array.Empty<byte>();
        internal List<int> Calls=new();
        public int DecodeNext()
        {
            Calls.Add(1);
            if(Next>=Chunks.Length)throw new Exception("Managed refill requests unobserved genuine decoder publication");
            var chunk=Chunks[Next++];Data=Convert.FromHexString(chunk.GetProperty("data").GetString()!);
            return chunk.GetProperty("status").GetInt32();
        }
        public int ReadLength(){Calls.Add(2);return Data.Length;}
        public byte[] ReadData(){Calls.Add(3);return Data;}
        public void Rewind(){Calls.Add(4);}
    }
    sealed class Buffer : ISys4NativeSoundBufferPlayback,ISys4NativeSoundStreamBuffer
    {
        internal byte[] Ring=new byte[65536];
        internal List<int> Calls=new();internal Decoder Decoder=null!;
        internal Sys4NativeSoundStreamRefill Stream=null!;
        public int StopBuffer(){Calls.Add(13);return 0;}
        public int SetPositionZero(){Calls.Add(14);return 0;}
        public void RewindDecoder()=>Decoder.Rewind();
        public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>Stream.Refill(notification);
        public int PlayLoopingBuffer(){Calls.Add(12);return 0;}
        public int RestoreBuffer()=>throw new Exception("Unassessed lost-buffer path");
        public void ReportFailure(int value)=>throw new Exception("Unassessed physical HRESULT:"+value);
        public int Lock(int offset,int count,out Sys4NativeSoundBufferLock regions){Calls.AddRange(new[]{10,offset,count});regions=new Sys4NativeSoundBufferLock(Ring,offset,count,0);return 0;}
        public int Unlock(Sys4NativeSoundBufferLock regions){Calls.Add(11);return 0;}
        public int Restore()=>throw new Exception("Unassessed lost-buffer path");
    }
    static int Main(string[] args)
    {
        try
        {
            if(args.Length!=7)return 2;
            string output=Path.GetFullPath(args[0]);Directory.CreateDirectory(output);
            var info=new ProcessStartInfo(Path.GetFullPath(args[1])){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,RedirectStandardOutput=true,RedirectStandardError=true};
            foreach(string argument in args.Skip(2))info.ArgumentList.Add(Path.GetFullPath(argument));
            using var process=Process.Start(info)??throw new Exception("Owned native joined oracle did not start");
            var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
            var timer=Stopwatch.StartNew();bool timeout=!process.WaitForExit(60000);if(timeout){process.Kill();process.WaitForExit();}timer.Stop();
            string text=stdout.GetAwaiter().GetResult();File.WriteAllText(Path.Combine(output,"native-ring484.json"),text);File.WriteAllText(Path.Combine(output,"native-ring484.stderr.txt"),stderr.GetAwaiter().GetResult());
            File.WriteAllText(Path.Combine(output,"native-process484.json"),JsonSerializer.Serialize(new{exitCode=process.ExitCode,timedOut=timeout,seconds=timer.Elapsed.TotalSeconds}));
            if(timeout||process.ExitCode!=0)throw new Exception("Owned native joined oracle failed");
            using var native=JsonDocument.Parse(text);var document=native.RootElement;
            if(document.GetProperty("status").GetString()!="PASS_SCOPED_NATIVE_SOUND_SETUP_DELETING_LIFETIME"||document.GetProperty("cases").GetInt32()!=32)throw new Exception("Incomplete native joined cases");
            int lastCase=-1,checks=0,actions=0,workerCalls=0,decodeCalls=0;
            Decoder decoder=null!;Buffer buffer=null!;Sys4NativeSoundBufferPlayback state=null!;Sys4NativeSoundStreamRefill stream=null!;Sys4NativeSoundBankGate gate=null!;
            var rows=new List<object>();
            foreach(var row in document.GetProperty("rows").EnumerateArray())
            {
                int caseId=row.GetProperty("caseId").GetInt32(),op=row.GetProperty("op").GetInt32(),arg=row.GetProperty("arg").GetInt32();
                if(caseId!=lastCase)
                {
                    if(caseId!=lastCase+1||op!=1)throw new Exception("Joined case must start with genuine initial prefill");
                    lastCase=caseId;var sharedCalls=new List<int>();decoder=new Decoder{Calls=sharedCalls};buffer=new Buffer{Decoder=decoder,Calls=sharedCalls,Ring=new byte[row.GetProperty("bufferBytes").GetInt32()]};Array.Fill(buffer.Ring,(byte)0xCC);
                    gate=new Sys4NativeSoundBankGate();state=new Sys4NativeSoundBufferPlayback(buffer,buffer.Ring.Length,gate);stream=new Sys4NativeSoundStreamRefill(buffer,decoder,state,16);buffer.Stream=stream;
                }
                decoder.Calls.Clear();decoder.Chunks=row.GetProperty("chunks").EnumerateArray().ToArray();decoder.Next=0;
                foreach(var chunk in decoder.Chunks)
                {
                    int precision=chunk.GetProperty("cw").GetInt32()&0x300;
                    if(precision!=(op==2?0x200:row.GetProperty("initial").GetInt32()==24?0:0x200))throw new Exception("Incorrect joined real decode control context");
                }
                int status;
                if(op==1)status=state.Start(arg);
                else if(op==0)status=state.Stop();
                else if(op==2)
                {
                    lock(gate.Sync){gate.Increment();status=stream.Refill(arg);gate.Decrement();}workerCalls++;
                }
                else throw new Exception("Unknown joined action");
                if(decoder.Next!=decoder.Chunks.Length)throw new Exception("Managed refill skips genuine publication");
                decodeCalls+=decoder.Next;
                int[] fields={stream.Leftover244C,state.LoopMode2450,state.Drain2458,state.Fresh245C,state.Playing2460,state.Resume2464,state.Refills2468,unchecked((int)state.SeekBytes246C),state.Loops2470,gate.Counter};
                string ring=Convert.ToHexString(buffer.Ring);int[] calls=decoder.Calls.ToArray();
                checks+=4;
                if(status!=row.GetProperty("status").GetInt32()||ring!=row.GetProperty("ring").GetString()||!fields.SequenceEqual(row.GetProperty("state").EnumerateArray().Select(x=>x.GetInt32()))||!calls.SequenceEqual(row.GetProperty("calls").EnumerateArray().Select(x=>x.GetInt32())))throw new Exception("Joined native/managed ring mismatch case"+caseId+" action"+row.GetProperty("action").GetInt32());
                rows.Add(new{caseId,action=row.GetProperty("action").GetInt32(),status,ring,state=fields,calls});actions++;
            }
            if(actions!=document.GetProperty("actions").GetInt32()||workerCalls!=document.GetProperty("notifications").GetInt32()||workerCalls==0||decodeCalls==0)throw new Exception("Incomplete actual worker workload");
            File.WriteAllText(Path.Combine(output,"managed-ring484.json"),JsonSerializer.Serialize(rows));
            var report=new{status="PASS_SCOPED_NATIVE_MANAGED_SOUND_SETUP_LIFETIME",cases=lastCase+1,actions,workerCalls,decodeCalls,checks,epochs=document.GetProperty("epochs").GetInt32(),publications=document.GetProperty("publications").GetInt32(),integerBytes=document.GetProperty("integerBytes").GetInt32(),comparedBytes=document.GetProperty("comparedBytes").GetInt64(),scope="Actual native constructor/initial prefill/real event-worker native refill/current-context genuine Ogg decode/EOF/rewind versus public codec and independent integer conversion. Existing C# ring/gate/playback replay only genuine observed publication bytes; exact ring/known state/callback order. Native-created two-second176400/352800-byte owned memory buffers with actual buffer/codec deleting destructors, explicit main24/53,unforced worker53,feature1/PE-initial policy0. No physical Sound device/cadence,canonical bootstrap,persistence,Unity,production,C3."};
            File.WriteAllText(Path.Combine(output,"comparison484.json"),JsonSerializer.Serialize(report));Console.WriteLine("PASS:joined native genuine ring/worker;"+checks+" managed comparisons");return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.ToString());return 1;}
    }
}
