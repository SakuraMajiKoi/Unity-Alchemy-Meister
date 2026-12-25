using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Real voices on the game's own Sound, muted by its diagnostic gain: costs of the play command, the end of a voice and the
// loop count. selection: cost:<number of voices> | end | files. Prints ids, sizes and times only.
internal static class VoiceLive968Tests
{
    private static double Ms(long began)=>(Stopwatch.GetTimestamp()-began)*1000.0/Stopwatch.Frequency;
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var ids=Ids(vfs);Console.WriteLine("VOICES distinct="+ids.Length+" append="+ids.Count(x=>(x&0xff000000)!=0));
        if(part[0]=="files"){Files(vfs,ids);return;}
        var files=Sys4CanonicalRuntimeFiles.Load(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"));
        using var sound=new Sys4CanonicalSoundHost(vfs,vfs.ReadAllBytes("SYS4INI.BIN"),files.CodecWorker,Sys4CanonicalRuntimeFiles.WorkerSha256,files.CodecDll,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24);
        if(sound.BootResult!=1||!sound.Bank.DiagnosticMute||!sound.Voice968.IsBoundTo(sound.PcmSound))throw new InvalidDataException("Voice968 live: Sound");
        if(part[0]=="cost")Cost(sound,vfs,ids,int.Parse(part[1]));else End(sound,vfs,ids);
        if(sound.Bank.WorkerFailure!=null)throw new InvalidOperationException("Sound worker",sound.Bank.WorkerFailure);
        Console.WriteLine("PASS968_VOICE_LIVE "+selection);
    }
    private static uint[] Ids(IReadOnlyVfs vfs)
    {
        var names=(IReadOnlyVfsResourceCatalog)vfs;var found=new SortedSet<uint>();
        foreach(int id in Enumerable.Range(1,20000).Concat(Enumerable.Range(1,3).SelectMany(n=>Enumerable.Range(0,3000).Select(k=>n<<24|k))))
        {
            string name;try{name=names.GetNumericLogicalId(id);}catch(Exception e)when(e is FileNotFoundException or DirectoryNotFoundException or ArgumentException or InvalidDataException or NotSupportedException){continue;}
            if(!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)||id<0x1000000&&!Path.GetFileName(name).StartsWith("SC",StringComparison.OrdinalIgnoreCase))continue;
            Sys4Script script;try{script=Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());}catch(Exception e)when(e is InvalidDataException or NotSupportedException or FileNotFoundException){Console.WriteLine("SKIPPED "+id.ToString("X")+" "+e.GetType().Name);continue;}
            foreach(var i in script.Instructions)if(i.Opcode==0xC4&&i.Argument(0).Type==0)found.Add(i.Argument(0).RawValue);
        }
        return found.ToArray();
    }
    private static void Files(IReadOnlyVfs vfs,uint[] ids)
    {
        var kinds=new SortedDictionary<string,int>();var missing=new List<uint>();long most=0;uint mostId=0;var clock=Stopwatch.StartNew();
        foreach(uint id in ids)
        {
            VfsEntry entry;try{entry=vfs.ResolveNumeric(unchecked((int)id));}catch(FileNotFoundException){missing.Add(id);continue;}
            var b=entry.ReadAllBytes();string kind=b.Length<4?"short":System.Text.Encoding.ASCII.GetString(b,0,4);kinds[kind]=kinds.GetValueOrDefault(kind)+1;if(b.Length>most){most=b.Length;mostId=id;}
        }
        Console.WriteLine("FILES "+string.Join(" ",kinds.Select(k=>k.Key+"="+k.Value))+" missing="+missing.Count+" ["+string.Join(",",missing.Take(20).Select(x=>x.ToString("X")))+"] largest="+mostId.ToString("X")+"/"+most+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));
        if(kinds.Keys.Any(k=>k is not("OggS" or "RIFF")))throw new InvalidDataException("Voice968 files: a kind without decoder");Console.WriteLine("PASS968_VOICE_FILES");
    }
    // The command as the game runs it: open, load over the running voice, start. Once decoded there, once prepared ahead.
    private static void Cost(Sys4CanonicalSoundHost sound,IReadOnlyVfs vfs,uint[] ids,int count)
    {
        var pick=Enumerable.Range(0,count).Select(k=>ids[(int)((long)k*(ids.Length-1)/Math.Max(1,count-1))]).Distinct().ToArray();var opens=new List<double>();var makes=new List<double>();
        foreach(bool ahead in new[]{false,true})
        {
            var all=new List<double>();var text=new List<string>();
            foreach(uint id in ahead?pick.Select(x=>ids[Math.Max(0,Array.IndexOf(ids,x)-1)]):pick)
            {
                
                if(ahead){long asked=Stopwatch.GetTimestamp();sound.VoiceStreams968.WantVoices968(new[]{unchecked((int)id)});if(!SpinWait.SpinUntil(()=>{Thread.Sleep(1);return sound.VoiceStreams968.VoicesIdle968;},10000))throw new TimeoutException("prepared voice");makes.Add(Ms(asked));}
                Thread.Sleep(30);double open=0;Array.Clear(Sys4NativeSoundBankProtocol.LoadPartTicks);long began=Stopwatch.GetTimestamp();sound.Voice968.OpenAndLoad(unchecked((int)id),_=>open=Ms(began));double load=Ms(began)-open;int started=sound.Voice968.Start(0);double whole=Ms(began);
                if(started!=1||sound.PcmSound.Query(12)!=1)throw new InvalidDataException("voice "+id.ToString("X")+" does not play");
                if(!ahead)opens.Add(open);all.Add(whole);text.Add(id.ToString("X")+"="+whole.ToString("F1")+"(open "+open.ToString("F1")+" load "+load.ToString("F1")+" start "+(whole-open-load).ToString("F1")+" parts "+string.Join("/",Sys4NativeSoundBankProtocol.LoadPartTicks.Select(x=>(x*1000.0/Stopwatch.Frequency).ToString("F1")))+")");
            }
            var sorted=all.OrderBy(x=>x).ToArray();Console.WriteLine("COST "+(ahead?"ahead":"direct")+" n="+all.Count+" median="+sorted[all.Count/2].ToString("F1")+" p90="+sorted[(int)(all.Count*0.9)].ToString("F1")+" worst="+sorted[^1].ToString("F1")+" above16.67="+all.Count(x=>x>16.67)+" above33="+all.Count(x=>x>=33));
            foreach(string x in text.Where((_,k)=>all[k]>16.67))Console.WriteLine("ABOVE "+(ahead?"ahead ":"direct ")+x);
            Console.WriteLine("FIRST "+string.Join(" ",text.Take(6)));
        }
        var v=sound.VoiceStreams968;Console.WriteLine("STREAMS replayed="+v.Replayed968+" direct="+v.Direct968+" unforeseen="+v.Unforeseen968+" keptMB="+(v.VoiceBytes968/1048576.0).ToString("F1")+" rebuilt="+v.Rebuilt+" makeMedian="+makes.OrderBy(x=>x).ElementAt(makes.Count/2).ToString("F0")+" makeWorst="+makes.Max().ToString("F0")+" worstOpen="+opens.Max().ToString("F1"));
        if(v.Replayed968!=2*pick.Length||v.Direct968!=0||v.Unforeseen968!=pick.Length)throw new InvalidDataException("prepared voices were not used");
        // A click goes to the next voice while the one before still plays: the same prepared voices, back to back and at uneven moments.
        var cut=new List<double>();for(int k=0;k<60;k++){int n=unchecked((int)ids[Array.IndexOf(ids,pick[pick.Length-1-k%Math.Min(pick.Length,20)])-1]);Thread.Sleep(20+k*37%610);long began=Stopwatch.GetTimestamp();sound.Voice968.OpenAndLoad(n,null);sound.Voice968.Start(0);cut.Add(Ms(began));}
        var order=cut.OrderBy(x=>x).ToArray();Console.WriteLine("CUT n=60 median="+order[30].ToString("F1")+" p90="+order[54].ToString("F1")+" worst="+order[^1].ToString("F1")+" above16.67="+cut.Count(x=>x>16.67)+" above33="+cut.Count(x=>x>=33)+" values="+string.Join(" ",order.Where(x=>x>16.67).Select(x=>x.ToString("F1")))+" unforeseen="+(v.Unforeseen968-pick.Length)+" rebuilt="+v.Rebuilt);
        // The heard bytes are those of an unprepared voice: every quarter of the stream, compared by the decoder's output.
        Console.WriteLine("SAME "+Same(sound,vfs,pick.Take(6).Concat(pick.TakeLast(2)).ToArray()));
    }
    private static string Same(Sys4CanonicalSoundHost sound,IReadOnlyVfs vfs,uint[] ids)
    {
        long bytes=0;
        foreach(uint id in ids)
        {
            string Decode(bool kept)
            {
                if(kept){sound.VoiceStreams968.WantVoices968(new[]{unchecked((int)id)});SpinWait.SpinUntil(()=>{Thread.Sleep(1);return sound.VoiceStreams968.VoicesIdle968;},10000);}
                var codec=kept?sound.VoiceStreams968.CreateVoice968(unchecked((int)id)):sound.Workers.Take();using var hash=System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
                Sys4NativeOggPreparedStreams.PlayVoice968(sound.Catalog.Read964(id),codec,sound.Bank,null,b=>{hash.AppendData(b);if(!kept)bytes+=b.Length/4;},null);if(codec is Sys4NativeOggCodecWorker plain)plain.Discard();else((IDisposable)codec).Dispose();return Convert.ToHexString(hash.GetHashAndReset());
            }
            int rebuilt=sound.VoiceStreams968.Rebuilt;string direct=Decode(false),ahead=Decode(true);if(direct!=ahead||sound.VoiceStreams968.Rebuilt!=rebuilt)throw new InvalidDataException("voice "+id.ToString("X")+" differs when prepared");
        }
        return "voices="+ids.Length+" bytes="+bytes;
    }
    // A short voice ends by itself, a looped one does not and counts its rounds.
    private static void End(Sys4CanonicalSoundHost sound,IReadOnlyVfs vfs,uint[] ids)
    {
        uint id=ids.Where((_,k)=>k%200==0).Select(x=>(x,vfs.ResolveNumeric(unchecked((int)x)).ReadAllBytes().Length)).OrderBy(x=>x.Length).First().x;var p=sound.PcmSound;
        sound.Voice968.OpenAndLoad((int)id,null);sound.Voice968.Start(0);long began=Stopwatch.GetTimestamp();if(!SpinWait.SpinUntil(()=>{Thread.Sleep(5);return p.Query(12)==0;},30000))throw new TimeoutException("voice end");double once=Ms(began);
        Console.WriteLine("END voice="+id.ToString("X")+" seconds="+(once/1000).ToString("F2")+" loops="+sound.Protocol.QueryLoops968(12));if(sound.Protocol.QueryLoops968(12)!=0)throw new InvalidDataException("one round counts no loop");
        sound.Voice968.OpenAndLoad((int)id,null);if(sound.Protocol.QueryLoops968(12)!=0||p.Query(12)!=0)throw new InvalidDataException("a load neither starts nor counts");sound.Voice968.Start(1);began=Stopwatch.GetTimestamp();
        if(!SpinWait.SpinUntil(()=>{Thread.Sleep(5);return sound.Protocol.QueryLoops968(12)>=2;},60000))throw new TimeoutException("loop count");
        Console.WriteLine("LOOP seconds="+(Ms(began)/1000).ToString("F2")+" playing="+p.Query(12));if(p.Query(12)!=1)throw new InvalidDataException("looped voice plays on");
        p.StopChannel(12);if(p.Query(12)!=0||sound.Protocol.ReadKnownChannel(12)==null)throw new InvalidDataException("stop keeps the player");
    }
}
