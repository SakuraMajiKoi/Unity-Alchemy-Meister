using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeSpriteTransformTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"oracle-vertices.bin"));
        var cases=BitConverter.ToInt32(input,0);var checks=0;
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native sprite transform: "+message);}
        Check(cases==4096&&input.Length==4+552*cases&&oracle.Length==4+640*cases,"complete independent sprite array oracle");
        Sys4NativeSpriteTransformMath.Prepare();var matrix=new uint[16];var vertices=new uint[120];var denominator=new uint[20];var estimate=new uint[20];
        for(var n=0;n<cases;n++)
        {
            var a=4+552*n;var b=4+640*n;
            for(var i=0;i<16;i++)matrix[i]=BitConverter.ToUInt32(input,a+4*i);
            for(var i=0;i<120;i++)vertices[i]=BitConverter.ToUInt32(input,a+64+4*i);
            Array.Clear(denominator,0,20);Array.Clear(estimate,0,20);
            var count=BitConverter.ToInt32(input,a+544);var threshold=BitConverter.ToInt32(input,a+548);
            Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,count,threshold,denominator,estimate);
            for(var i=0;i<120;i++)Check(vertices[i]==BitConverter.ToUInt32(oracle,b+4*i),"independent vertices/opaque fields/tail "+n+"/"+i);
            for(var i=0;i<20;i++)
            {
                Check(denominator[i]==BitConverter.ToUInt32(oracle,b+480+4*i),"independent W sums");
                Check(estimate[i]==BitConverter.ToUInt32(oracle,b+560+4*i),"native CPU reciprocal estimate witness");
            }
        }
        //Allocation proof with actual sprite counts across both native paths.
        for(var i=0;i<16;i++)matrix[i]=i%5==0?0x3f800000u:0u;
        for(var i=0;i<120;i++)vertices[i]=i%6<3?0x3f800000u:0x12345678u;
        for(var n=0;n<1000;n++)Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,12,10);
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++)Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,12,n%2==0?10:12);
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed hardware/stored32 transform zero allocations");
        var rejected=false;try{Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,12,11);}catch(ArgumentException){rejected=true;}Check(rejected,"unproved threshold rejects");
        rejected=false;try{Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,21,10);}catch(ArgumentException){rejected=true;}Check(rejected,"count bounds reject");
        rejected=false;try{Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,1,10,vertices);}catch(ArgumentException){rejected=true;}Check(rejected,"diagnostic alias cannot corrupt source");
        matrix[15]=0;rejected=false;try{Sys4NativeSpriteTransformMath.TransformCoordinates(matrix,vertices,1,10);}catch(NotSupportedException){rejected=true;}Check(rejected,"unsupported zero W rejects");
        File.WriteAllText(Path.Combine(output,"native-sprite-transform-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+cases+",\"allocationBytes\":"+allocated+",\"scope\":\"Independent rational32 scalar/bulk sums/refinement/XYZ with native CPU reciprocal witnesses; explicit10/12 thresholds, not original dispatch/batch/renderer/production/native-video/FPS acceptance\"}");
    }
}
