using System.Diagnostics;
using System.Text.Json;
using Kamidori.Scripting;

internal static class Host480
{
    sealed class Decoder : ISys4NativeSoundStreamDecoder
    {
        internal (int Status,byte[] Data)[] Chunks=Array.Empty<(int,byte[])>();
        internal int Next,Rewinds;internal byte[] Data=Array.Empty<byte>();internal List<int> Calls=new();
        public int DecodeNext(){if(Calls.Count>10000)throw new InvalidOperationException("Bounded fixture decoder exceeded10000 calls;next="+Next+"/"+Chunks.Length);Calls.Add(1);if(Next==Chunks.Length){Data=Array.Empty<byte>();return 0;}var c=Chunks[Next++];Data=c.Data;return c.Status;}
        public int ReadLength(){Calls.Add(2);return Data.Length;}
        public byte[] ReadData(){Calls.Add(3);return Data;}
        public void Rewind(){Calls.Add(4);Next=0;Rewinds++;}
    }
    sealed class Buffer : ISys4NativeSoundBufferPlayback,ISys4NativeSoundStreamBuffer
    {
        internal byte[] Ring=new byte[16];internal List<int> Calls=new();internal Decoder Decoder=null!;internal Sys4NativeSoundStreamRefill Stream=null!;
        public int StopBuffer(){Calls.Add(13);return 0;}
        public int SetPositionZero(){Calls.Add(14);return 0;}
        public void RewindDecoder()=>Decoder.Rewind();
        public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>Stream.Refill(notification);
        public int PlayLoopingBuffer(){Calls.Add(12);return 0;}
        public int RestoreBuffer(){Calls.Add(15);return 0;}
        public void ReportFailure(int value)=>throw new NotSupportedException("Healthy ring fixture produced physical error:"+value);
        public int Lock(int offset,int count,out Sys4NativeSoundBufferLock regions){Calls.AddRange(new[]{10,offset,count});regions=new Sys4NativeSoundBufferLock(Ring,offset,count,0);return 0;}
        public int Unlock(Sys4NativeSoundBufferLock regions){Calls.Add(11);return 0;}
        public int Restore(){Calls.Add(15);return 0;}
    }
    static int Main(string[] args)
    {
        try
        {
            if(args.Length!=3)return 2;string output=args[0],native=args[1],image=args[2];Directory.CreateDirectory(output);
            var expected=new List<object>();string fixture=Path.Combine(output,"owned-ring-input480.bin");
            using(var writer=new BinaryWriter(File.Create(fixture)))
            {
                writer.Write(0x48052494);writer.Write(1);writer.Write(12);
                int caseId=0;
                foreach(int bits in new[]{8,16})foreach(int loop in new[]{0,1})for(int variant=0;variant<3;variant++)
                {
                    var lengths=variant==0?new[]{10}:variant==1?new[]{3,5,7}:new[]{4,4,0};
                    // A sole status0/data-bearing chunk in loop mode has no
                    // progress at count0. Retained rejected fixture proves that
                    // protocol boundary; finite Ogg-style PCM publishes status1.
                    var chunks=lengths.Select((n,i)=>(Status:i==lengths.Length-1&&!(loop==1&&variant==0)?0:1,Data:Enumerable.Range(0,n).Select(x=>(byte)(1+x+i*16)).ToArray())).ToArray();
                    var actions=new[]{(1,loop),(2,0),(2,1),(2,2),(2,3),(2,0),(2,1),(2,2),(2,3),(1,loop),(3,0),(4,32),(1,loop),(0,0),(5,0),(5,0),(0,0)};
                    writer.Write(bits);writer.Write(16);writer.Write(chunks.Length);foreach(var c in chunks){writer.Write(c.Status);writer.Write(c.Data.Length);writer.Write(c.Data);}writer.Write(actions.Length);foreach(var action in actions){writer.Write(action.Item1);writer.Write(action.Item2);}
                    var calls=new List<int>();var decoder=new Decoder{Chunks=chunks,Calls=calls};var buffer=new Buffer{Decoder=decoder,Calls=calls};Array.Fill(buffer.Ring,(byte)0xCC);var gate=new Sys4NativeSoundBankGate();var state=new Sys4NativeSoundBufferPlayback(buffer,16,gate);var stream=new Sys4NativeSoundStreamRefill(buffer,decoder,state,bits);buffer.Stream=stream;
                    for(int i=0;i<actions.Length;i++)
                    {
                        calls.Clear();var (op,arg)=actions[i];int status=1;
                        File.WriteAllText(Path.Combine(output,"current-action480.json"),JsonSerializer.Serialize(new{caseId,bits,loop,variant,action=i,op,arg}));
                        switch(op){case 0:status=state.Stop();break;case 1:status=state.Start(arg);break;case 2:status=stream.Refill(arg);break;case 3:status=state.Resume();break;case 4:state.AdoptKnownSeekBytes((uint)arg);break;case 5:gate.Increment();break;}
                        expected.Add(new{caseId,action=i,status,ring=Convert.ToHexString(buffer.Ring),state=new[]{stream.Leftover244C,state.LoopMode2450,state.Drain2458,state.Fresh245C,state.Playing2460,state.Resume2464,state.Refills2468,unchecked((int)state.SeekBytes246C),state.Loops2470,gate.Counter},decoder=new[]{decoder.Next,decoder.Rewinds},calls=calls.ToArray()});
                    }
                    caseId++;
                }
            }
            File.WriteAllText(Path.Combine(output,"managed-ring480.json"),JsonSerializer.Serialize(expected));
            var start=new ProcessStartInfo(Path.GetFullPath(native)){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,RedirectStandardOutput=true,RedirectStandardError=true};foreach(string arg in new[]{Path.GetFullPath(image),fixture})start.ArgumentList.Add(arg);
            using var process=Process.Start(start)??throw new Exception("Owned native ring process did not start");var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();bool timeout=!process.WaitForExit(60000);if(timeout){process.Kill();process.WaitForExit();}
            string text=stdout.GetAwaiter().GetResult();File.WriteAllText(Path.Combine(output,"native-ring480.json"),text);File.WriteAllText(Path.Combine(output,"native-ring480.stderr.txt"),stderr.GetAwaiter().GetResult());if(timeout||process.ExitCode!=0)throw new Exception("Owned native ring oracle failed");
            using var actual=JsonDocument.Parse(text);using var model=JsonDocument.Parse(JsonSerializer.Serialize(expected));if(actual.RootElement.GetArrayLength()!=expected.Count)throw new Exception("Incomplete native ring rows");int checks=0;
            for(int i=0;i<expected.Count;i++)foreach(var field in model.RootElement[i].EnumerateObject())
            {checks++;if(actual.RootElement[i].GetProperty(field.Name).GetRawText()!=field.Value.GetRawText())throw new Exception("Native ring mismatch at row"+i+":"+field.Name);}
            File.WriteAllText(Path.Combine(output,"comparison480.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_NATIVE_MANAGED_RING_FAMILY",cases=12,actions=expected.Count,checks,scope="Actual native constructor/Stop/Start/refill versus unchanged C# services,healthy owned16-byte rings/scripted decoder8/16bit/loop/drain/restart/resume/seek/nonnegative counter. No actual Ogg/worker/physical audio/persistence/Unity/C3."}));Console.WriteLine("PASS:actual native ring versus managed "+checks+" field checks");return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e.ToString());return 1;}
    }
}
