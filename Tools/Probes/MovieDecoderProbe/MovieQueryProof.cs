using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

static class MovieQueryProof
{
    public static async Task<object> Run(string root,string oracle,string output)
    {
        int checks=0,converted=0,rejected=0,precisionDifferences=0,fallbackDifferences=0;
        void Check(bool ok,string message){if(!ok)throw new Exception(message);checks++;}
        foreach(var line in File.ReadLines(oracle).Skip(1))
        {
            var f=line.Split('\t');var bits=ulong.Parse(f[0],NumberStyles.HexNumber);
            var seconds=BitConverter.Int64BitsToDouble(unchecked((long)bits));var product=seconds*1000.0;
            var supported=double.IsFinite(product)&&Math.Truncate(product)>=int.MinValue&&Math.Truncate(product)<=int.MaxValue;
            if(supported){Check(Sys4MovieQueryConversion.StoredDoubleMilliseconds(seconds)==int.Parse(f[1]),"Native conversion profile differs: "+f[0]);converted++;}
            else{var failed=false;try{Sys4MovieQueryConversion.StoredDoubleMilliseconds(seconds);}catch(NotSupportedException){failed=true;}Check(failed,"Exceptional value silently converted");rejected++;}
            if(f[1]!=f[2])precisionDifferences++;if(f[1]!=f[4])fallbackDifferences++;
        }
        (Sys4RenderState R,Sys4MovieRecord O,Sys4MovieSurfaceBinding B,Sys4PreparedMovieLifecycle L) Prepare()
        {
            var r=new Sys4RenderState();r.CreateTexture(43,1,1,0);var b=r.BindMoviePixelSource(43,"query-proof",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            var o=r.MovieState.BindPreparedMovie(43,13419,true);return(r,o,b,new Sys4PreparedMovieLifecycle(r,o,b,()=>Task.FromResult(0),()=>Task.CompletedTask));
        }
        {
            var p=Prepare();var task=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();long pass=1;var calls=0;
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,p.L,()=>pass,()=>{calls++;return task.Task;});
            Check(q.Submit()&&!q.TryConsume(out _,out _,out _)&&calls==1,"Pending query fabricated output");
            var failed=false;try{q.Submit();}catch(InvalidOperationException){failed=true;}Check(failed,"Overlapping query accepted");
            task.SetResult(new(.997,.9970056));Check(!p.O.IsPlaying,"Query completion mutated playing");
            Check(q.TryConsume(out var value,out var now,out var end)&&now==997&&end==997,"Completed query conversion differs");
            p.L.Schedule(2,0);p.L.AdvanceStart(1,true);
            Check(!p.L.ObserveNonloopPosition(value.CurrentSeconds,value.StopSeconds)&&!p.O.IsRetired,"Truncated integer equality invented EOF");
            Check(!q.TryConsume(out _,out _,out _),"Completed query reused");await p.L.Retire(2);
        }
        foreach(var invalidation in new[]{"pass","owner","pixels","retire"})
        {
            var p=Prepare();long pass=1;var done=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,p.L,()=>pass,()=>done.Task);q.Submit();
            if(invalidation=="pass")pass++;
            if(invalidation=="owner")p.R.MovieState.BindPreparedMovie(43,13419,true);
            if(invalidation=="pixels")p.R.BindMoviePixelSource(43,"replacement",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            if(invalidation=="retire")await p.L.Retire(0);
            done.SetResult(new(1,1));Check(!q.TryConsume(out _,out _,out _)&&q.Pending==null,"Stale query consumed: "+invalidation);await p.L.Retire(0);
        }
        foreach(var cancel in new[]{false,true})
        {
            var p=Prepare();var done=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,p.L,()=>1,()=>done.Task);q.Submit();
            if(cancel)done.SetCanceled();else done.SetException(new IOException("synthetic failed backend query"));
            var failed=false;try{q.TryConsume(out _,out _,out _);}catch(Exception e)when(e is IOException or TaskCanceledException){failed=true;}
            Check(failed,"Backend failure supplied query value");await p.L.Retire(0);
        }
        {
            var p=Prepare();var start=new TaskCompletionSource<int>();var l=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>start.Task,()=>Task.CompletedTask);
            var calls=0;var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,l,()=>1,()=>{calls++;return Task.FromResult(new Sys4PreparedMovieQueries.Position(0,1));});
            l.Schedule(0,0);l.AdvanceStart(1,true);var failed=false;try{q.Submit();}catch(InvalidOperationException){failed=true;}
            Check(failed&&calls==0,"Fresh query interleaved outstanding Run");start.SetResult(0);l.CompleteStart();Check(q.Submit()&&q.TryConsume(out _,out _,out _)&&calls==1,"Post-Run query failed");await l.Retire(0);
        }
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game","Original Game"),Path.Combine(root,"Ported Game","Mods"),Path.Combine(root,"Ported Game","Remaster"));
        var bytes=vfs.ReadAllBytes("BTL.BIN");var header=Sys4Header.Parse(bytes);
        var arities=File.ReadLines(Path.Combine(root,"Tools","Artifacts","OpcodeCensus","opcode-ledger.csv")).Skip(1).Select(l=>l.Split(',')).ToDictionary(f=>Convert.ToUInt32(f[0].Trim('"')[2..],16),f=>int.Parse(f[3].Trim('"')));
        var endOffset=header.Tables.Take(3).Min(t=>t.ByteOffset);var instructions=new List<Sys4Instruction>();
        for(var offset=Sys4Header.Size;offset<endOffset;)
        {
            var begin=offset;var op=BitConverter.ToUInt32(bytes,offset);offset+=4;var args=new List<Sys4Argument>();
            for(var i=0;i<arities[op];i++,offset+=8){var type=BitConverter.ToUInt32(bytes,offset);var raw=BitConverter.ToUInt32(bytes,offset+4);args.Add(new(type,raw));if(type==2||(op==0x64&&i==1))endOffset=Math.Min(endOffset,checked(Sys4Header.Size+(int)raw*4));}
            if(offset>endOffset)throw new InvalidDataException("Numeric instruction exceeds code extent");instructions.Add(new(begin,op,"numeric-only",args));
        }
        var selected=instructions.Select((instruction,index)=>(instruction,index)).Where(x=>x.instruction.Opcode is 0x23E or 0x23F or 0x23A or 0x236).ToArray();
        File.WriteAllText(Path.Combine(output,"authored-query-waits.json"),JsonSerializer.Serialize(new{script="BTL.BIN",sha256=Convert.ToHexString(SHA256.HashData(bytes)),instructions=instructions.Count,currentQueries=selected.Count(x=>x.instruction.Opcode==0x23E),stopQueries=selected.Count(x=>x.instruction.Opcode==0x23F),contexts=selected.Select(x=>instructions.Skip(Math.Max(0,x.index-3)).Take(23).Select(i=>new{offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,a.RawValue})}))},new JsonSerializerOptions{WriteIndented=true}));
        var hostFeature=File.ReadAllText(Path.Combine(Path.GetDirectoryName(oracle)!,"probe.stderr.log")).Contains("feature_10=1");
        Check(hostFeature,"Host SSE2 feature unavailable for named conversion profile");
        return new{status="PASS",checks,converted,rejected,precisionDifferences,fallbackDifferences,profile="stored-double-SSE32:finite-in-range",startupSelector="native-initializer-IsProcessorFeaturePresent10:host-supported:execution-inferred",authoredInventory="numeric-only"};
    }
}
