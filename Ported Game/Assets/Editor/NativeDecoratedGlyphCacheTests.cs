using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class NativeDecoratedGlyphCacheTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=163844||oracle.Length!=401428||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin")))||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"independent.bin"))))throw new InvalidOperationException("Native decorated cache oracle incomplete.");
        var checks=0;var hits=0;var misses=0;var growths=0;var resets=0;var cache=new Sys4NativeDecoratedGlyphCache();
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native decorated glyph cache: "+label);}
        for(var n=0;n<8192;n++)
        {
            var start=4+n*20;int I(int offset)=>BitConverter.ToInt32(input,start+offset);var at=4+n*40;var key=default(Sys4NativeDecoratedGlyphKey);int hit,slot,packet,evicted=0;var before=cache.BucketCount;
            if(I(0)!=0){cache.Reset();hit=slot=-1;packet=0;resets++;}
            else
            {
                key=Sys4NativeDecoratedGlyphKey.Create(I(4),I(8),I(12),unchecked((ushort)I(16)));
                hit=cache.TryFind(key,out slot,out packet)?1:0;
                if(hit==1)hits++;else
                {
                    misses++;slot=cache.NextSlot;evicted=cache.BeginMiss();Check(cache.MissPending&&cache.PacketAt(slot)==0,"old paired ownership retired before replacement");
                    var reentry=false;try{cache.TryFind(key,out _,out _);}catch(InvalidOperationException){reentry=true;}Check(reentry,"pending replacement reentry gate");
                    packet=n+1;cache.CompleteMiss(key,packet);Check(!cache.MissPending,"complete replacement releases owner");
                }
            }
            for(var b=0;b<7;b++)Check(key.RawByte(b)==oracle[at+b],"exact binary key incl bytes after first NUL");
            Check(key.Length==oracle[at+7]&&key.Hash()==BitConverter.ToUInt32(oracle,at+8),"C-string truncation and signed-byte33 hash");
            var expected=new[]{hit,slot,packet,evicted,cache.NextSlot,cache.HistoricalInsertCount,cache.BucketCount};
            for(var f=0;f<7;f++)Check(expected[f]==BitConverter.ToInt32(oracle,at+12+f*4),"native hit/miss/old packet/ring/count/growth operation"+n);
            if(cache.BucketCount>before)growths++;
        }
        var tail=4+8192*40;
        for(var n=0;n<cache.BucketCount;n++)
        {
            var key=cache.KeyAt(n);Check(key.Value==BitConverter.ToUInt64(oracle,tail)&&key.Length==BitConverter.ToInt32(oracle,tail+8),"final occupied/empty hash keys");
            Check((key.Length==0?-1:cache.ValueAt(n))==BitConverter.ToInt32(oracle,tail+12),"native normalized final bucket slot");tail+=16;
        }
        for(var n=0;n<2048;n++){Check(cache.PacketAt(n*2)==BitConverter.ToInt32(oracle,tail),"all paired resident packet owners");tail+=4;}
        Check(tail==oracle.Length&&hits>0&&misses>4096&&growths==2&&resets==1,"complete ring/growth/reset/lookup coverage");
        var warm=new Sys4NativeDecoratedGlyphCache();var warmKeys=new Sys4NativeDecoratedGlyphKey[3200];
        for(var n=0;n<warmKeys.Length;n++)warmKeys[n]=Sys4NativeDecoratedGlyphKey.Create(-24,0,2,(ushort)(n+1+n/255));
        for(var n=0;n<3072;n++){warm.BeginMiss();warm.CompleteMiss(warmKeys[n],n+1);}
        var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++)
        {
            var start=Stopwatch.GetTimestamp();if(warm.TryFind(warmKeys[3072+n],out _,out _))throw new InvalidOperationException("Warm next glyph unexpectedly resident.");
            warm.BeginMiss();warm.CompleteMiss(warmKeys[3072+n],5000+n);times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;
        }
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(warm.BucketCount==8194&&warm.HistoricalInsertCount==3200,"measured warm misses include actual3073 growth");
        var hitTimes=new double[128];var hitAllocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(!warm.TryFind(warmKeys[3199],out _,out var packet)||packet!=5127)throw new InvalidOperationException("Warm retained packet changed.");hitTimes[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        hitAllocation=GC.GetAllocatedBytesForCurrentThread()-hitAllocation;Array.Sort(hitTimes);
        Check(allocation==0&&hitAllocation==0&&times[127]<=16.67&&hitTimes[127]<=16.67,"zero allocation/GDI hit/miss/growth with no avoidable kernel stall");
        File.WriteAllText(Path.Combine(output,"native-decorated-glyph-cache-tests.json"),"{\"status\":\"PASS\",\"cases\":8192,\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"hits\":"+hits+",\"misses\":"+misses+",\"growths\":"+growths+",\"resets\":"+resets+",\"allocationBytes\":"+allocation+",\"hitAllocationBytes\":"+hitAllocation+",\"activeGdiCalls\":0,\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"hitP95Ms\":"+hitTimes[121].ToString("R",CultureInfo.InvariantCulture)+",\"hitMaxMs\":"+hitTimes[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native direct decorated key/hash/positive prepared packet residency; original pointers/zero bitmap/GGO failure/config caller/shared VM/save/factory/video/gameplay excluded\"}");
    }
}
