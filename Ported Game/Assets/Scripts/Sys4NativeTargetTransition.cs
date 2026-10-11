#nullable enable
using System;

namespace Kamidori.Scripting
{
// Device callbacks reached by the native transition object (VM+1C38) on the
// D3D device (word9D738==1). Each member is one recovered native call.
internal interface ISys4NativeTargetTransitionHost
{
    int Device9D738 {get;}
    int OuterCompositeB61C {get;}
    int SelectedTargetB548 {get;}
    //0047BA80: retained source410/414. Hosts reject unbound/out-of-table ids.
    (int Width,int Height) ReadSourceSize(int id);
    void BeginDevice();               //00481CC0
    void SaveAndResetOuterMatrix();   //0047B370
    //0047DAC0(id,rect,zero center,position,blend0,argb); 00481FD0 is argb FFFFFFFF.
    void Draw(int id,Sys4NativeSourceRectangle rectangle,float x,float y,uint argb);
    void RestoreOuterMatrix();        //0047B510
    void EndDevice();                 //00484070
    void Present();                   //00478160
    //sprintf(+8,DAT_0057BF20,...) then 004034E0; native continues afterwards.
    void ReportSizeMismatch(int source,int sourceWidth,int sourceHeight,int destination,int destinationWidth,int destinationHeight);
}

// Native transition object case4 (target cross-fade). 0043A780 setup and
// opaque source frame, 0043B180 timed alpha frames, 0043A3D0 skip draw.
// Only the outer-composite (B61C!=0) device path is modelled: the window
// offset 00477350 and target38 begin/end branches fail closed.
internal sealed class Sys4NativeTargetTransition
{
    private readonly ISys4NativeTargetTransitionHost host;
    internal Sys4NativeDeadlineTimer Timer {get;}=new Sys4NativeDeadlineTimer(); //VM+63634
    internal int Left2000 {get;private set;}
    internal int Top2004 {get;private set;}
    internal int Right2008 {get;private set;}
    internal int Bottom200C {get;private set;}
    internal int Alpha1FB8 {get;private set;}
    internal int Mode1FBC {get;private set;}
    internal int Source1FC0 {get;private set;}
    internal int Destination1FC4 {get;private set;}
    internal int Step2028 {get;private set;}
    internal Sys4NativeSourceRectangle Rectangle2010 {get;private set;}
    internal int FrameCount {get;private set;}

    //004063E0 initializes the region from logical a5174/a5178.
    internal Sys4NativeTargetTransition(ISys4NativeTargetTransitionHost host,int logicalWidth,int logicalHeight)
    {
        this.host=host??throw new ArgumentNullException(nameof(host));
        if(logicalWidth<=0||logicalHeight<=0)throw new ArgumentOutOfRangeException(nameof(logicalWidth));
        Left2000=0;Top2004=0;Right2008=logicalWidth;Bottom200C=logicalHeight;
    }

    //0041AE80 timer interval and 0043A780 step from the same duration operand.
    internal static int Interval(int duration)=>duration<0x41?duration:(duration+((duration>>31)&0xF))>>4;
    internal static int StepFor(int duration)=>duration<0x41?16:1;

    private void RequireModelledDevice()
    {
        if(host.Device9D738!=1)throw new NotSupportedException("Native software transition path (9D738!=1) is not modelled.");
        if(host.OuterCompositeB61C==0)throw new NotSupportedException("Native transition window offset/target38 path (B61C==0) is not modelled.");
        if(host.SelectedTargetB548!=-1)throw new NotSupportedException("Native transition into a selected render target is not modelled.");
    }
    private static int Min(int region,int size)=>region<size?region:size;

    // 0041AE80 non-skip tail: timer 0044C8C0, then 0043A780(source,destination,4,step,0).
    internal void Start(int source,int destination,int duration,uint now)
    {
        RequireModelledDevice();
        Timer.Start(now,Interval(duration));
        Setup(source,destination,StepFor(duration));
    }

    private void Setup(int source,int destination,int step)
    {
        var (sw,sh)=host.ReadSourceSize(source);
        Rectangle2010=new Sys4NativeSourceRectangle(0,0,Min(unchecked(Right2008-Left2000),sw),Min(unchecked(Bottom200C-Top2004),sh));
        Source1FC0=source;Destination1FC4=destination;Mode1FBC=4;
        var (dw,dh)=host.ReadSourceSize(destination);
        if(sw!=dw||sh!=dh)host.ReportSizeMismatch(source,sw,sh,destination,dw,dh);
        host.BeginDevice();host.SaveAndResetOuterMatrix();
        host.Draw(source,Rectangle2010,Left2000,Top2004,0xFFFFFFFFu);
        host.RestoreOuterMatrix();host.EndDevice();host.Present();
        Step2028=step;Alpha1FB8=1;FrameCount=1;
    }

    // 0043B180 case4: returns true while the transition remains pending.
    internal bool Advance(int ticks)
    {
        if(Mode1FBC!=4)throw new InvalidOperationException("Native transition object has no case4 setup.");
        RequireModelledDevice();
        var alpha=unchecked(Alpha1FB8+Step2028*ticks);
        if(alpha>0x100)alpha=0x100;
        Alpha1FB8=alpha;
        var drawAlpha=alpha>0xFF?0xFF:alpha;
        host.BeginDevice();host.SaveAndResetOuterMatrix();
        host.Draw(Source1FC0,Rectangle2010,Left2000,Top2004,0xFFFFFFFFu);
        host.Draw(Destination1FC4,Rectangle2010,Left2000,Top2004,unchecked((uint)(drawAlpha<<24)|0xFFFFFFu));
        host.RestoreOuterMatrix();host.EndDevice();
        Alpha1FB8=unchecked(Alpha1FB8+Step2028);
        host.Present();FrameCount++;
        if(Alpha1FB8<0x101)return true;
        host.BeginDevice();host.SaveAndResetOuterMatrix();
        host.Draw(Destination1FC4,Rectangle2010,Left2000,Top2004,0xFFFFFFFFu);
        host.RestoreOuterMatrix();host.EndDevice();host.Present();FrameCount++;
        return false;
    }

    // 0043A3D0(destination,0) when A5198 skip bit 0x08000000 is already set.
    internal void DrawSkipped(int destination)
    {
        RequireModelledDevice();
        if(destination<0)throw new NotSupportedException("Native transition skip to window target0x20 is not modelled.");
        host.BeginDevice();host.SaveAndResetOuterMatrix();
        var (dw,dh)=host.ReadSourceSize(destination);
        Rectangle2010=new Sys4NativeSourceRectangle(0,0,Min(unchecked(Right2008-Left2000),dw),Min(unchecked(Bottom200C-Top2004),dh));
        host.Draw(destination,Rectangle2010,Left2000,Top2004,0xFFFFFFFFu);
        host.RestoreOuterMatrix();host.EndDevice();host.Present();FrameCount++;
    }
}
}
