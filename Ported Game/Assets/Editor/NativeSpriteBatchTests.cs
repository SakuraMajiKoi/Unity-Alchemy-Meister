using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSpriteBatchTests
{
    private sealed class Sink:ISys4PreparedSpriteBatchSink
    {
        internal readonly uint[] Captured;
        internal int Words,Calls;
        internal bool Fail;
        internal Sink(int capacity){Captured=new uint[capacity*24];}
        public void Submit(object texture,uint[] vertices,int offset,int quads)
        {
            if(Fail)throw new InvalidOperationException("Controlled submission failure");
            Array.Copy(vertices,offset,Captured,Words,quads*24);Words+=quads*24;Calls++;
        }
        internal void Reset(){Words=Calls=0;}
    }
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-vertices.bin"));
        var total=BitConverter.ToInt32(input,0);var checks=0;var cases=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native sprite batch: "+message);}
        Check(total==4096&&input.Length==4+552*total&&oracle.Length==4+640*total,"complete independent transform fixture");
        var matrix=new uint[16];var words=new uint[120];var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0x80000000u;
        var texture=new object();var other=new object();
        for(var n=0;n<total;n++)
        {
            var at=4+n*552;var count=BitConverter.ToInt32(input,at+544);var threshold=BitConverter.ToInt32(input,at+548);
            if(count==0||count%4!=0)continue;cases++;
            Buffer.BlockCopy(input,at,matrix,0,64);Buffer.BlockCopy(input,at+64,words,0,480);
            var sink=new Sink(6);var batch=new Sys4NativeSpriteBatchState(6,threshold,matrix,sink);batch.Begin16();
            for(var quad=0;quad<count/4;quad++)batch.DrawPreparedQuad(texture,words,quad*24);
            Check(batch.Transformed==0&&batch.Queued==count/4,"pending vertices await ownership boundary");
            batch.SetTransform(identity);Check(batch.Transformed==count/4,"old matrix completed before replacement");
            batch.DrawPreparedQuad(other,words,0);batch.End();
            Check(!batch.Active&&batch.Queued==0&&batch.Transformed==0&&sink.Calls==2,"End groups contiguous texture identity and resets cursor");
            for(var j=0;j<count*6;j++)Check(sink.Captured[j]==BitConverter.ToUInt32(oracle,4+640*n+4*j),"previous matrix fixture case "+n+" word "+j);
            for(var j=0;j<24;j++)Check(sink.Captured[count*6+j]==words[j],"numeric identity skips reciprocal transform");
            if(count==4)
            {
                sink.Reset();batch.SetTransform(identity);batch.Begin16();batch.DrawPreparedQuad(texture,words,0);
                batch.SetTransform(matrix);batch.DrawPreparedQuad(other,words,0);batch.End();
                for(var j=0;j<24;j++)
                {
                    Check(sink.Captured[j]==words[j],"range transform preserves preceding identity quad");
                    Check(sink.Captured[24+j]==BitConverter.ToUInt32(oracle,4+640*n+4*j),"nonzero cursor uses exact independent scalar transform");
                }
            }
        }
        var capture=new Sink(6);var prepared=new Sys4NativeSpriteBatchState(6,10,identity,capture);
        prepared.Begin16();prepared.DrawPreparedQuad(texture,words,0);prepared.DrawPreparedQuad(other,words,0);prepared.DrawPreparedQuad(texture,words,0);prepared.Flush();
        Check(capture.Calls==3&&prepared.Active&&prepared.Queued==0,"nonconsecutive textures never regroup under Begin16");prepared.End();
        Check(capture.Calls==3,"empty End does not submit");
        // Reached nonzero offset: one old-matrix quad, then another matrix owns remaining three.
        var translation=(uint[])identity.Clone();translation[12]=0x3f800000;
        capture.Reset();prepared.SetTransform(translation);prepared.Begin16();prepared.DrawPreparedQuad(texture,words,0);prepared.SetTransform(identity);
        prepared.DrawPreparedQuad(other,words,24);prepared.SetTransform(translation);prepared.DrawPreparedQuad(texture,words,48);prepared.End();
        Check(capture.Captured[24]==words[24]&&capture.Captured[25]==words[25]&&capture.Captured[26]==words[26],"incremental cursor leaves earlier identity quad untouched");
        var rejected=false;try{prepared.End();}catch(InvalidOperationException){rejected=true;}Check(rejected,"inactive End rejects");
        capture.Reset();prepared.SetTransform(translation);
        for(var n=0;n<1000;n++){prepared.Begin16();prepared.DrawPreparedQuad(texture,words,0);prepared.End();capture.Reset();}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){prepared.Begin16();prepared.DrawPreparedQuad(texture,words,0);prepared.End();capture.Reset();}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prepared CPU queue/synchronous sink zero allocations");
        prepared.Begin16();capture.Fail=true;prepared.DrawPreparedQuad(texture,words,0);
        rejected=false;try{prepared.Flush();}catch(InvalidOperationException){rejected=true;}Check(rejected&&prepared.Queued==1,"failed sink cannot publish completed queue reset");
        rejected=false;try{prepared.Begin16();}catch(InvalidOperationException){rejected=true;}Check(rejected,"failed preparation/submission owner requires retirement");
        File.WriteAllText(Path.Combine(output,"native-sprite-batch-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Prepared CPU Begin16 cursor/previous matrix/identity/contiguous source grouping against229 x86/rational fixtures; borrowed synchronous sink, not source/device state/ring buffer/physical/native-video/FPS acceptance\"}");
    }
}
