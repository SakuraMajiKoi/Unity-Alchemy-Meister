using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
internal static class NativeFontBootstrapTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle.bin"));
        if(input.Length!=5892||oracle.Length!=17412||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin")))||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native bootstrap fixture incomplete.");
        var checks=0;Sys4PreparedNativeFontBootstrap warm=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native font bootstrap: "+label);}
        for(var n=0;n<64;n++)
        {
            var at=4+n*92;var previous=new byte[60];Buffer.BlockCopy(input,at,previous,0,60);
            var length=Array.IndexOf(input,(byte)0,at+60,32)-(at+60);var face=new byte[length];Buffer.BlockCopy(input,at+60,face,0,length);
            warm=Sys4PreparedNativeFontBootstrap.Prepare(previous,face);
            for(var b=0;b<272;b++)Check(warm.ReadByte(b)==oracle[4+n*272+b],"every raw/scalar byte incl retained string tails");
            var constructorKnown=new bool[60];constructorKnown[28]=true;
            var partial=Sys4PreparedNativeFontBootstrap.Prepare(previous,constructorKnown,face);
            for(var b=0;b<272;b++)Check(partial.ReadByte(b)==oracle[4+n*272+b],"partial knownness preserves independent native CRT opaque bytes");
            var different=new byte[60];for(var b=0;b<60;b++)different[b]=(byte)(previous[b]^0xff);
            var varied=Sys4PreparedNativeFontBootstrap.Prepare(different,constructorKnown,face);
            for(var b=0;b<272;b++){
                if(partial.IsByteKnown(b))Check(partial.ReadKnownByte(b)==varied.ReadByte(b),"all known native outputs invariant under adversarial unwritten storage");
                else {var rejectedUnknown=false;try{partial.ReadKnownByte(b);}catch(NotSupportedException){rejectedUnknown=true;}Check(rejectedUnknown&&partial.ReadByte(b)!=varied.ReadByte(b),"unknown native tail preserved opaquely and rejects known-value query");}
            }
            for(var f=0;f<8;f++)Check(warm.Scalar(f)==BitConverter.ToInt32(oracle,4+n*272+240+f*4),"native pre-rebuild scalar");
            var before=warm.ReadByte(28);previous[28]^=1;face[0]^=1;Check(warm.ReadByte(28)==before,"snapshot detached from supplied buffers");
            var copy=warm.CopyRecord(0);copy[28]^=1;Check(warm.ReadByte(28)==before,"copy cannot change prepared record");
            Check(warm.ReadByte(148)==(byte)'@'&&warm.ReadByte(208)==0x82,"only primary rotated face receives prefix");
        }
        foreach(var face in new[]{Array.Empty<byte>(),new byte[31],new byte[]{(byte)'A',0}})
        {
            var rejected=false;try{Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],face);}catch(NotSupportedException){rejected=true;}Check(rejected,"unrecovered empty/overlong/NUL error policy gates");
        }
        int Read(){var total=0;for(var b=0;b<272;b++)total+=warm.ReadByte(b);return total;}
        var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Bootstrap snapshot changed.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Array.Sort(times);Check(allocated==0&&times[121]<=16.67,"warm read allocation/frame budget");
        File.WriteAllText(Path.Combine(output,"native-font-bootstrap-tests.json"),"{\"status\":\"PASS\",\"cases\":64,\"checks\":"+checks+",\"bytes\":17412,\"allocationBytes\":"+allocated+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"58C10 raw record/scalar boundary before52320, independent Python plus owned x86 CRT copies; no whole startup/font GDI/cache/aspect/save/factory/video/gameplay claim\"}");
    }
}
