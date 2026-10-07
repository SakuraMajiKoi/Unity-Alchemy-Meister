#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;

internal static class PreparedMutableSourceTests
{
    internal static void Run(string output)
    {
        const int width=17,height=13;var checks=0;var pixels=0;
        void Check(bool value,string reason){checks++;if(!value)throw new InvalidOperationException("Mutable source: "+reason);}
        void Reject(Action action,string reason){var rejected=false;try{action();}catch(ArgumentException){rejected=true;}catch(InvalidOperationException){rejected=true;}Check(rejected,reason);}
        var initial=new byte[width*height*4];for(var n=0;n<initial.Length;n++)initial[n]=(byte)(n*53+11);
        var expected=(byte[])initial.Clone();var actual=new byte[initial.Length];var reference=new byte[initial.Length];
        using(var raster=new Sys4PreparedTargetRaster())
        {
            raster.PrepareMutableSource(1,width,height,initial);var token=raster.PreparedSource(1);
            raster.PrepareSource(2,width,height,0,initial);var immutable=raster.PreparedSource(2);
            raster.PrepareSource(3,width,height,8,initial);var divided=raster.PreparedSource(3);
            raster.PrepareTarget(10,width,height);raster.PrepareTarget(11,width,height);
            Reject(()=>raster.BeginSourceWrite(2,immutable),"shared immutable source cannot lock");
            Reject(()=>raster.BeginSourceWrite(3,divided),"divided source cannot lock");
            Reject(()=>raster.BeginSourceWrite(1,immutable),"foreign token cannot lock");
            Reject(()=>raster.WriteSourceRgba(1,token,0,0,1,1,new byte[4]),"write requires successful native lock");
            var draw=new[]{new Sys4PreparedTargetRaster.Draw{Source=1,Width=width,Height=height,M11=1,M22=1,Argb=uint.MaxValue}};
            var referenceDraw=new[]{new Sys4PreparedTargetRaster.Draw{Source=2,Width=width,Height=height,M11=1,M22=1,Argb=uint.MaxValue}};
            var alphaCases=new[]{-1,int.MinValue,0,1,127,255,256,511};
            for(var test=0;test<64;test++)
            {
                var x=test%9;var y=(test*3)%7;var w=1+(test*5)%(width-x);var h=1+(test*7)%(height-y);
                var patch=new byte[w*h*4];for(var n=0;n<patch.Length;n++)patch[n]=(byte)(test*17+n*37);
                var beforeUpload=raster.SourcePreparationCount;var version=token.ContentVersion;
                Check(raster.BeginSourceWrite(1,token)>=width*4,"actual D3D pitch covers ordinary source");
                raster.WriteSourceRgba(1,token,x,y,w,h,patch);
                for(var row=0;row<h;row++)for(var column=0;column<w;column++)for(var channel=0;channel<4;channel++)
                    expected[((y+row)*width+x+column)*4+channel]=patch[(row*w+column)*4+channel];
                var fx=(test*7)%width;var fy=(test*11)%height;var fw=width-fx;var fh=height-fy;
                var rgb=unchecked(0xab000000u+(uint)test*0x176b3u);var alpha=alphaCases[test%alphaCases.Length];
                raster.FillSourceRgb(1,token,fx,fy,fw,fh,rgb,alpha);
                for(var row=fy;row<height;row++)for(var column=fx;column<width;column++)
                {var at=(row*width+column)*4;expected[at]=(byte)(rgb>>16);expected[at+1]=(byte)(rgb>>8);expected[at+2]=(byte)rgb;if(alpha>=0)expected[at+3]=unchecked((byte)alpha);}
                raster.EndSourceWrite(1,token);
                Check(!token.WriteLocked&&token.ContentVersion==version+1&&ReferenceEquals(token,raster.PreparedSource(1))&&raster.SourcePreparationCount==beforeUpload,"successful write preserves texture/token and increments content once");
                raster.ReadSource(1,token,actual);
                for(var at=0;at<actual.Length;at+=4){pixels++;Check(actual.AsSpan(at,4).SequenceEqual(expected.AsSpan(at,4)),"exact RGBA/hiddenRGB/partial-alpha/rectangle/fill output");}
                raster.PrepareSource(2,width,height,0,expected);raster.Clear(10);raster.Clear(11);
                raster.Render(10,draw);raster.Render(11,referenceDraw);raster.Read(10,actual);raster.Read(11,reference);
                for(var at=0;at<actual.Length;at+=4){pixels++;Check(actual.AsSpan(at,4).SequenceEqual(reference.AsSpan(at,4)),"GPU samples new bytes from existing source");}
            }
            raster.BeginSourceWrite(1,token);var beforeEmpty=token.ContentVersion;
            raster.WriteSourceRgba(1,token,width,height,0,0,Array.Empty<byte>());
            Reject(()=>raster.BeginSourceWrite(1,token),"second native lock rejected");
            Reject(()=>raster.PrepareMutableSource(1,width,height,initial),"locked texture replacement rejected before allocation");
            Reject(()=>raster.ReadSource(1,token,actual),"numeric read cannot cross writer");
            Reject(()=>raster.FillSourceRgb(1,token,-1,0,1,1,0,0),"negative rectangle rejected");
            Reject(()=>raster.FillSourceRgb(1,token,0,0,int.MaxValue,1,0,0),"wrapped rectangle cannot escape source");
            Reject(()=>raster.WriteSourceRgba(1,token,0,0,1,1,Array.Empty<byte>()),"incomplete byte packet rejected");
            raster.EndSourceWrite(1,token);Check(token.ContentVersion==beforeEmpty,"empty/invalid writes leave content epoch unchanged");
            Reject(()=>raster.EndSourceWrite(1,token),"unlock requires matching live lock");
            void Write(){raster.BeginSourceWrite(1,token);raster.FillSourceRgb(1,token,0,0,width,height,0x224466,255);raster.EndSourceWrite(1,token);}
            for(var n=0;n<100;n++)Write();var preparationCount=raster.SourcePreparationCount;var times=new double[128];
            var allocation=GC.GetAllocatedBytesForCurrentThread();
            for(var n=0;n<times.Length;n++){var start=Stopwatch.GetTimestamp();Write();times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
            allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);
            Check(allocation==0&&raster.SourcePreparationCount==preparationCount,"warm writes allocate no managed bytes or GPU textures");
            Check(times[121]<=16.67,"repeatable immediate writer p95 stays in frame budget");
            raster.ReadSource(1,token,actual);Check(actual[0]==0x22&&actual[1]==0x44&&actual[2]==0x66&&actual[3]==255,"last warmed write visible immediately");
            raster.PrepareMutableSource(1,width,height,initial);Reject(()=>raster.BeginSourceWrite(1,token),"retired source token rejected");
            File.WriteAllText(Path.Combine(output,"prepared-mutable-source-tests.json"),"{\"status\":\"PASS\",\"cases\":64,\"checks\":"+checks+",\"pixels\":"+pixels+",\"samples\":128,\"allocationBytes\":"+allocation+",\"sourcePreparationDelta\":0,\"writeP95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"writeMaxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Explicit private ordinary32-bit existing GPU LockRect/write/fill/UnlockRect transport; immutable/divided/token guards; no source-table/text/movie/created/factory/native-video/gameplay acceptance\"}");
        }
    }
}
