#nullable enable
using System;
namespace Kamidori.Scripting
{
//A400 copied-record local channels. No registry/source/draw/writeback owner.
internal sealed partial class Sys4NativeRecordMatrices
{
    private readonly uint[] ambientMatrices=new uint[48];
    private bool ambientReady;
    internal uint AmbientMatrixWord(int block,int coefficient)
    {
        if(!ambientReady)throw new InvalidOperationException("Copied record has no completed ambient preparation.");
        return ambientMatrices[16*block+coefficient];
    }
    internal void ClearAmbient()
    {
        record[0]&=~4u;
        for(var at=0x21c;at<=0x230;at+=4)record[at/4]=0;
        //485C00 does not set dirty for an already-existing record.
    }
    private void SetAmbientChannel(int start,int periodAt,int period)
    {record[0]|=4;record[start/4]=0;record[periodAt/4]=unchecked((uint)period);manager.MarkCommandCreated();}
    internal void SetAmbientColor(int period,uint color)
    {SetAmbientChannel(0x20c,0x220,period);record[0x240/4]=color;}
    internal void SetAmbientAtlas(int interval,int frames,int columns)
    {
        SetAmbientChannel(0x21c,0x230,interval);
        record[0x238/4]=unchecked((uint)frames);record[0x23c/4]=unchecked((uint)columns);
    }
    internal void SetAmbientScale(int period,float x,float y,float z)
    {
        SetAmbientChannel(0x210,0x224,period);Identity(record,0x250/4);
        record[0x250/4]=Raw(x);record[0x264/4]=Raw(y);record[0x278/4]=Raw(z);
    }
    internal void SetAmbientTranslation(int period,float x,float y,float z)
    {
        SetAmbientChannel(0x218,0x22c,period);Identity(record,0x290/4);
        record[0x2c0/4]=Raw(x);record[0x2c4/4]=Raw(y);record[0x2c8/4]=Raw(z);
    }
    internal void SetAmbientRotation(int period,float x,float y,float z)
    {SetAmbientChannel(0x214,0x228,period);record[0x244/4]=Raw(x);record[0x248/4]=Raw(y);record[0x24c/4]=Raw(z);}
    internal void ValidateAmbient(bool requiresPerspectiveTranslation)
    {
        if((record[0]&4)==0)return;
        if(requiresPerspectiveTranslation&&unchecked((int)record[0x22c/4])>0)
            throw new NotSupportedException("Native ambient perspective translation requires separate decomposition owner.");
        if(unchecked((int)record[0x230/4])>0&&
            (unchecked((int)record[0x238/4])<=0||unchecked((int)record[0x23c/4])<=0))
            throw new NotSupportedException("Native ambient atlas requires positive frame count/columns.");
    }
    private uint AmbientElapsed(uint clock,int startAt)
    {if(record[startAt/4]==0)record[startAt/4]=clock;return unchecked(clock-record[startAt/4]);}
    private static int TriangleWeight(uint elapsed,int period)
    {
        var phase=unchecked((int)(elapsed%(uint)period));
        if(phase>=period/2)phase=period-phase;
        return unchecked(phase*2);
    }
    private void PrepareAmbientMatrix(uint clock,int startAt,int periodAt,int targetAt,int outputAt)
    {
        var period=unchecked((int)record[periodAt/4]);if(period<=0)return;
        var elapsed=TriangleWeight(AmbientElapsed(clock,startAt),period);var remaining=unchecked(period-elapsed);
        for(var n=0;n<16;n++)ambientMatrices[outputAt+n]=Raw(Sys4NativeMatrixBlend.SignedWeights24(
            n%5==0?1f:0f,BitConverter.Int32BitsToSingle(unchecked((int)record[targetAt/4+n])),elapsed,remaining,period));
        manager.MarkCommandCreated();
    }
    internal bool PrepareAmbientOutputs(uint capturedClock,bool requiresPerspectiveTranslation)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Ambient record requires active captured graphics manager.");
        RequirePrepared();ambientReady=false;if((record[0]&4)==0)return false;
        ValidateAmbient(requiresPerspectiveTranslation);
        for(var block=0;block<3;block++)Identity(ambientMatrices,block*16);
        var period=unchecked((int)record[0x220/4]);
        if(period>0)
        {
            var weight=unchecked((uint)TriangleWeight(AmbientElapsed(capturedClock,0x20c),period));
            var remaining=unchecked((uint)period-weight);uint color=0;
            for(var shift=0;shift<32;shift+=8)
            {
                var numerator=unchecked(((argb>>shift)&255)*remaining+((record[0x240/4]>>shift)&255)*weight);
                color|=((numerator/(uint)period)&255)<<shift;
            }
            argb=color;manager.MarkCommandCreated();
        }
        PrepareAmbientMatrix(capturedClock,0x210,0x224,0x250,0);
        period=unchecked((int)record[0x228/4]);
        if(period>0)
        {
            var product=unchecked((AmbientElapsed(capturedClock,0x214)%(uint)period)*360u);
            var degrees=product/(uint)period;
            Sys4NativeRotationMath.Matrix24(ambientMatrices,16,
                BitConverter.Int32BitsToSingle(unchecked((int)record[0x244/4])),
                BitConverter.Int32BitsToSingle(unchecked((int)record[0x248/4])),
                BitConverter.Int32BitsToSingle(unchecked((int)record[0x24c/4])),
                Sys4NativeRotationMath.Radians24(degrees),rotationPrimitives);
            manager.MarkCommandCreated();
        }
        PrepareAmbientMatrix(capturedClock,0x218,0x22c,0x290,32);
        period=unchecked((int)record[0x230/4]);
        if(period>0)
        {
            var elapsed=AmbientElapsed(capturedClock,0x21c);
            var frames=record[0x238/4];var frame=elapsed/(uint)period%frames;
            OffsetRectangle(unchecked((int)frame));
            var previous=unchecked(manager.PreviousClockB570-record[0x21c/4])/(uint)period%frames;
            if(frame!=previous)manager.MarkCommandCreated();
        }
        ambientReady=true;return true;
    }
}
}
