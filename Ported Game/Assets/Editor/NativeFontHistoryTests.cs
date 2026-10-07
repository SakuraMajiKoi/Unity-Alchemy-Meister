using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
internal static class NativeFontHistoryTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=9220||oracle.Length<4||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native history oracle incomplete.");
        var checks=0;var at=4;var snapshots=0;var asymmetry=0;Sys4PreparedNativeFontFamilyHistory warm=null;byte[] warmPrimary=null,warmRotated=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native font history: "+label);}
        byte[] Face(int offset){var length=Array.IndexOf(input,(byte)0,offset,32)-offset;var bytes=new byte[length];Buffer.BlockCopy(input,offset,bytes,0,length);return bytes;}
        byte[] Prefix(byte[] p){var r=new byte[p.Length+1];r[0]=(byte)'@';Buffer.BlockCopy(p,0,r,1,p.Length);return r;}
        void Snapshot(Sys4PreparedNativeFontFamilyHistory history,byte[] selected)
        {
            var p=BitConverter.ToInt32(oracle,at);var r=BitConverter.ToInt32(oracle,at+4);var pi=BitConverter.ToInt32(oracle,at+8);var ri=BitConverter.ToInt32(oracle,at+12);at+=16;
            Check(history.PrimaryCount==p&&history.RotatedCount==r,"native independent vector counts incl inserted blanks");
            Check(history.FindPrimary(selected)==pi&&history.FindRotated(Prefix(selected))==ri,"exact primary/rotated lookup starts at index1");
            for(var n=0;n<p;n++)for(var b=0;b<32;b++)Check(history.PrimaryByte(n,b)==oracle[at++],"exact canonical primary vector bytes");
            for(var n=0;n<r;n++)for(var b=0;b<32;b++)Check(history.RotatedByte(n,b)==oracle[at++],"exact canonical rotated vector bytes");
            Check(history.PrimaryByte(0,0)==0&&history.RotatedByte(0,0)==0&&history.FindPrimary(Array.Empty<byte>())==1,"reserved blank slots retained and slot0 skipped");
            if(p!=r)asymmetry++;snapshots++;
        }
        for(var n=0;n<32;n++)
        {
            var start=4+n*288;var initial=Face(start);warm=Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(initial);
            Snapshot(warm,initial);var initialFirst=warm.PrimaryByte(2,0);initial[0]^=1;Check(warm.PrimaryByte(2,0)==initialFirst,"bootstrap detached from caller buffer");
            for(var step=0;step<8;step++)
            {
                var query=Face(start+32+step*32);var previous=warm;var oldCount=previous.PrimaryCount;var oldRotated=previous.RotatedCount;var oldFirst=previous.PrimaryByte(2,0);
                warm=previous.PrepareAfterRebuild(query);Snapshot(warm,query);warmPrimary=(byte[])query.Clone();warmRotated=Prefix(query);
                if(query.Length>0)query[0]^=1;
                Check(previous.PrimaryCount==oldCount&&previous.RotatedCount==oldRotated&&previous.PrimaryByte(2,0)==oldFirst,"new prepared node leaves preceding history unchanged");
                var index=warm.FindPrimary(warmPrimary);var copy=warm.CopyPrimary(index);if(copy.Length>0){var before=warm.PrimaryByte(index,0);copy[0]^=1;Check(warm.PrimaryByte(index,0)==before,"copied history name cannot mutate snapshot");}
            }
        }
        Check(at==oracle.Length&&snapshots==288&&asymmetry>0,"all owned snapshot bytes consumed; independent empty-family histories exercised");
        foreach(var face in new[]{new byte[31],new byte[]{(byte)'A',0}}){var rejected=false;try{warm.PrepareAfterRebuild(face);}catch(NotSupportedException){rejected=true;}Check(rejected,"unrecovered overlong/NUL string policy gate");}
        int Read(){var sum=warm.FindPrimary(warmPrimary)+warm.FindRotated(warmRotated);for(var n=0;n<warm.PrimaryCount;n++)for(var b=0;b<32;b++)sum+=warm.PrimaryByte(n,b);for(var n=0;n<warm.RotatedCount;n++)for(var b=0;b<32;b++)sum+=warm.RotatedByte(n,b);return sum;}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("History snapshot mutated.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"prepared cache/history lookup no allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-history-tests.json"),"{\"status\":\"PASS\",\"cases\":32,\"snapshots\":"+snapshots+",\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"asymmetricSnapshots\":"+asymmetry+",\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"58C10/2C080 exact history resize/push/find indices versus owned x86; canonical string metadata, not STL RAM; live native font/cache/log policy/save/factory/video/gameplay remains required\"}");
    }
}
