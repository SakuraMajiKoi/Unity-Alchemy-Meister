#nullable enable
using System;

namespace Kamidori.Scripting
{
//00411A40@00411E7C–00411F24. Captured movie-pass inputs, not a display
//refresh heuristic. Physical device/view/copy/new-picture owners stay external.
internal sealed class Sys4NativeFrameRenderGate
{
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Sys4RenderState records;
    internal uint PreviousClockB570=>manager.PreviousClockB570;
    internal Sys4NativeFrameRenderGate(Sys4NativeGraphicsWaitState manager,Sys4RenderState records)
    {this.manager=manager??throw new ArgumentNullException(nameof(manager));this.records=records??throw new ArgumentNullException(nameof(records));}

    internal bool ExecuteCapturedFrame(Sys4NativeRangeRenderPass pass,uint capturedClock,int device9D738,int copy9F6E8,int view9D73C,
        uint hostFlagsA5198,int host635D8,bool copyInterlocked,bool newMoviePicture,out bool clockPrepared,out bool drawRequested)
    {
        if(pass==null||!pass.IsOwnedBy(records,manager))throw new InvalidOperationException("Native frame gate requires captured record/manager pass.");
        clockPrepared=Prepare(capturedClock,device9D738,copy9F6E8,view9D73C,hostFlagsA5198,host635D8,copyInterlocked,newMoviePicture,out drawRequested);
        return drawRequested&&pass.ExecuteFrame(capturedClock);
    }

    internal bool Prepare(uint capturedClock,int device9D738,int copy9F6E8,int view9D73C,
        uint hostFlagsA5198,int host635D8,bool copyInterlocked,bool newMoviePicture,out bool draw)
    {
        draw=false;
        if(device9D738!=1||copy9F6E8!=0||(view9D73C==0&&(hostFlagsA5198&0x2400)==0))return false;
        manager.CaptureManagerClock(capturedClock);
        if((hostFlagsA5198&0x1000000)!=0||copyInterlocked||(host635D8!=0&&(hostFlagsA5198&0x400)==0))return true;
        //0040A660 checks ambient bit4 independently of active/suppressed bits.
        draw=manager.DirtyB574!=0;
        if(!draw)
        {
            var bank=records.Layers;
            for(var index=0;index<bank.Count;index++)
                if((bank[index].NativeFlags&4)!=0){draw=true;break;}
        }
        draw|=newMoviePicture;
        return true;
    }
}
}
