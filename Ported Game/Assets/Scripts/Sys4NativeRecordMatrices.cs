#nullable enable
using System;

namespace Kamidori.Scripting
{
// Copied ordinary record evaluated by4864E0/79170. Raw retained words REQUIRED.
// Ambient evaluator, resource ownership and projection are separate contracts.
internal sealed partial class Sys4NativeRecordMatrices
{
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly uint[] record,prepared=new uint[48];
    private readonly uint[] rotationScratch=new uint[16];
    private readonly float[] rotationPrimitives=new float[5];
    private readonly uint[] rectangle=new uint[4];
    private uint argb;
    private bool preparedReady;
    internal Sys4NativeRecordMatrices(Sys4NativeGraphicsWaitState manager,uint[] retainedWords)
    {
        this.manager=manager??throw new ArgumentNullException(nameof(manager));
        if(retainedWords==null||retainedWords.Length!=185)
            throw new ArgumentException("Native record requires all185 retained words.");
        record=(uint[])retainedWords.Clone();
    }
    //89DF0 clears suppression after every possible ordinary record draw, without dirtying.
    internal void ClearRangeSuppression()=>record[0]&=~0x10000u;
    //4897A0 marks the original stored record after its queued copied draw.
    internal void SetQueueSuppression()=>record[0]|=0x10000u;
    internal bool IsOwnedBy(Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(manager,owner);
    internal uint Word(int byteOffset)=>record[byteOffset/4];
    internal uint PreparedWord(int block,int coefficient)
    {RequirePrepared();return prepared[16*block+coefficient];}
    internal uint PreparedArgb{get{RequirePrepared();return argb;}}
    internal uint PreparedRectangleWord(int index){RequirePrepared();return rectangle[index];}
    private void RequirePrepared(){if(!preparedReady)throw new InvalidOperationException("Copied record has no completed finite preparation.");}
    internal void CopyWordsTo(uint[] destination)
    {
        if(destination==null||destination.Length!=185)throw new ArgumentException("Complete185-word destination required.");
        Array.Copy(record,destination,185);
    }
    internal void RestoreRetainedWords(uint[] source)
    {
        if(source==null||source.Length!=185)throw new ArgumentException("Complete185 retained words required.");
        Array.Copy(source,record,185);preparedReady=ambientReady=false;
    }
    internal bool RetainedWordsEqual(uint[] source)
    {if(source==null||source.Length!=185)return false;for(var n=0;n<185;n++)if(source[n]!=record[n])return false;return true;}
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static void Identity(uint[] words,int at)
    {for(var n=0;n<16;n++)words[at+n]=n%5==0?0x3f800000u:0u;}
    internal void SetAnchor(float x,float y,float z)
    {record[6]=Raw(x);record[7]=Raw(y);record[8]=Raw(z);manager.MarkCommandCreated();}
    internal void SetPosition(float x,float y,float z)
    {record[9]=Raw(x);record[10]=Raw(y);record[11]=Raw(z);manager.MarkCommandCreated();}
    //486020 dirties only if its preceding ensure creates a missing record.
    internal void SetControlWord(int value)=>record[0x2d0/4]=unchecked((uint)value);
    // Native1FB also activates record and writes source binding/rectangle.
    internal void SetDraw(int sourceId,int left,int top,int right,int bottom,float x,float y,float z)
    {
        record[0]|=1;record[1]=unchecked((uint)sourceId);
        record[2]=unchecked((uint)left);record[3]=unchecked((uint)top);
        record[4]=unchecked((uint)right);record[5]=unchecked((uint)bottom);
        record[9]=Raw(x);record[10]=Raw(y);record[11]=Raw(z);manager.MarkCommandCreated();
    }
    private void SetMatrix(int offset,float x,float y,float z,bool scale)
    {
        Identity(record,offset/4);
        for(var n=0;n<3;n++)record[offset/4+(scale?5*n:12+n)]=Raw(n==0?x:n==1?y:z);
        record[0x68/4]=1;manager.MarkCommandCreated();
    }
    internal void SetScale(float x,float y,float z)=>SetMatrix(0x6c,x,y,z,true);
    internal void SetTranslation(float x,float y,float z)=>SetMatrix(0x16c,x,y,z,false);
    internal void SetColor(int blendMode,uint color)
    {record[0x30/4]=unchecked((uint)blendMode);record[0x60/4]=color;manager.MarkCommandCreated();}
    internal bool SetTimedColor(int delay,int duration,uint color)
    {
        if((record[0]&1)==0)return false;
        record[0]|=2;record[0x34/4]=0;
        record[0x38/4]=unchecked((uint)delay);record[0x4c/4]=unchecked((uint)duration);
        record[0x64/4]=color;manager.MarkCommandCreated();manager.ReportOtherManagerPending(true);return true;
    }
    internal bool SetTimedAtlas(int delay,int duration,int frames,int columns,uint flags)
    {
        if((record[0]&1)==0)return false;
        record[0]|=2;record[0x34/4]=0;
        record[0x48/4]=unchecked((uint)delay);record[0x5c/4]=unchecked((uint)duration);
        record[0x238/4]=unchecked((uint)frames);record[0x23c/4]=unchecked((uint)columns);
        record[0x234/4]=flags;manager.MarkCommandCreated();manager.ReportOtherManagerPending(true);return true;
    }
    private void GenerateRotation(float x,float y,float z,float degrees)
    {
        Sys4NativeRotationMath.Matrix24(rotationScratch,0,x,y,z,
            Sys4NativeRotationMath.Radians24(degrees),rotationPrimitives);
    }
    internal void SetRotation(float x,float y,float z,float degrees)
    {
        // Generate into scratch first: unsupported arithmetic cannot alter raw record.
        GenerateRotation(x,y,z,degrees);
        Array.Copy(rotationScratch,0,record,0xec/4,16);
        record[0x1ec/4]=Raw(x);record[0x1f0/4]=Raw(y);record[0x1f4/4]=Raw(z);
        record[0x204/4]=Raw(degrees);record[0x68/4]=1;manager.MarkCommandCreated();
    }
    internal bool SetTimedRotation(int delay,int duration,float x,float y,float z,float degrees)
    {
        if((record[0]&1)==0)return false;
        WriteTimedRotation(record,rotationScratch,rotationPrimitives,delay,duration,x,y,z,degrees);
        manager.MarkCommandCreated();manager.ReportOtherManagerPending(true);return true;
    }
    // The words of a timed rotation: 0x21F in an ordinary record and 00479020 (0x22E) in the embedded view record.
    internal static void WriteTimedRotation(uint[] record,uint[] scratch,float[] primitives,int delay,int duration,float x,float y,float z,float degrees)
    {
        // Generate first: unsupported arithmetic cannot alter the record.
        Sys4NativeRotationMath.Matrix24(scratch,0,x,y,z,Sys4NativeRotationMath.Radians24(degrees),primitives);
        Array.Copy(scratch,0,record,0x12c/4,16);
        record[0x1f8/4]=Raw(x);record[0x1fc/4]=Raw(y);record[0x200/4]=Raw(z);
        record[0x208/4]=Raw(degrees);record[0x68/4]=1;
        record[0]|=2;record[0x34/4]=0;
        record[0x40/4]=unchecked((uint)delay);record[0x54/4]=unchecked((uint)duration);
    }
    private bool SetTimed(int delay,int duration,float x,float y,float z,bool scale)
    {
        // Unlike embedded view setters, ordinary timed setters ignore inactive records.
        if((record[0]&1)==0)return false;
        record[0]|=2;record[0x34/4]=0;
        record[(scale?0x3c:0x44)/4]=unchecked((uint)delay);
        record[(scale?0x50:0x58)/4]=unchecked((uint)duration);
        SetMatrix(scale?0xac:0x1ac,x,y,z,scale);manager.ReportOtherManagerPending(true);return true;
    }
    internal bool SetTimedScale(int delay,int duration,float x,float y,float z)=>SetTimed(delay,duration,x,y,z,true);
    internal bool SetTimedTranslation(int delay,int duration,float x,float y,float z)=>SetTimed(delay,duration,x,y,z,false);

    internal bool PrepareFiniteMatrices(uint capturedClock,bool requiresPerspectiveTranslation)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Native record requires active captured graphics manager.");
        preparedReady=false;ambientReady=false;if((record[0]&1)==0)return false;
        var finite=(record[0]&2)!=0;
        if(requiresPerspectiveTranslation)
            throw new NotSupportedException("Native record requires separate perspective translation owner.");
        if(finite&&unchecked((int)record[0x5c/4])>0&&
            (unchecked((int)record[0x238/4])<=0||unchecked((int)record[0x23c/4])<=0))
            throw new NotSupportedException("Native positive atlas requires proved positive frame count/columns.");
        Array.Copy(record,2,rectangle,0,4);argb=record[0x60/4];
        Array.Copy(record,0x6c/4,prepared,0,16);
        Array.Copy(record,0xec/4,prepared,16,16);
        Array.Copy(record,0x16c/4,prepared,32,16);
        if(!finite){preparedReady=true;return true;}
        if(record[0x34/4]==0)record[0x34/4]=capturedClock;
        var force=manager.ForceAppliesToRecord(unchecked((int)record[0x2d0/4]));
        var pending=PrepareColor(capturedClock,force);
        pending|=PrepareChannel(capturedClock,force,0x3c,0x50,0x6c,0xac,0);
        pending|=PrepareRotation(record,prepared,rotationScratch,rotationPrimitives,capturedClock,force);
        pending|=PrepareChannel(capturedClock,force,0x44,0x58,0x16c,0x1ac,32);
        pending|=PrepareAtlas(capturedClock,force);
        if(!pending){record[0]&=~2u;record[0x2d0/4]&=~1u;record[0x34/4]=0;}
        //79170 dirties finite work even for ambient/detached records. Caller owns suppression.
        manager.ReportEmbeddedFiniteRecord(pending&&(record[0x2d0/4]&1)==0);
        preparedReady=true;return true;
    }
    private bool PrepareColor(uint clock,bool force)
    {
        var duration=unchecked((int)record[0x4c/4]);if(duration<=0)return false;
        var delayed=unchecked(record[0x34/4]+record[0x38/4]);var end=unchecked(delayed+(uint)duration);
        if(clock<end&&!force)
        {
            if(clock>delayed)
            {
                var elapsed=unchecked(clock-delayed);var remaining=unchecked(end-clock);
                uint value=0;
                for(var shift=0;shift<32;shift+=8)
                {
                    var current=(record[0x60/4]>>shift)&255;var target=(record[0x64/4]>>shift)&255;
                    var numerator=unchecked(current*remaining+target*elapsed);
                    value|=((numerator/(uint)duration)&255)<<shift;
                }
                argb=value;
            }
            return true;
        }
        record[0x38/4]=record[0x4c/4]=0;
        record[0x60/4]=record[0x64/4];record[0x64/4]=uint.MaxValue;argb=record[0x60/4];return false;
    }
    //00479170 rotation channel. 004864E0 passes an ordinary record,0047D450 the embedded view record (+430).
    internal static bool PrepareRotation(uint[] record,uint[] prepared,uint[] rotationScratch,float[] rotationPrimitives,uint clock,bool force)
    {
        var duration=unchecked((int)record[0x54/4]);if(duration<=0)return false;
        var delayed=unchecked(record[0x34/4]+record[0x40/4]);var end=unchecked(delayed+(uint)duration);
        if(clock<end&&!force)
        {
            if(clock>delayed)
            {
                var elapsed=unchecked((int)(clock-delayed));var remaining=unchecked((int)(end-clock));
                float Value(int at)=>BitConverter.Int32BitsToSingle(unchecked((int)record[at/4]));
                var x=Sys4NativeFiniteRotation.Coefficient(Value(0x1ec),Value(0x1f8),elapsed,remaining,duration,false);
                var y=Sys4NativeFiniteRotation.Coefficient(Value(0x1f0),Value(0x1fc),elapsed,remaining,duration,false);
                var z=Sys4NativeFiniteRotation.Coefficient(Value(0x1f4),Value(0x200),elapsed,remaining,duration,false);
                var radians=Sys4NativeFiniteRotation.Coefficient(Value(0x204),Value(0x208),elapsed,remaining,duration,true);
                Sys4NativeRotationMath.Matrix24(rotationScratch,0,x,y,z,radians,rotationPrimitives);
                Array.Copy(rotationScratch,0,prepared,16,16);
                record[0x2d4/4]=Raw(x);record[0x2d8/4]=Raw(y);record[0x2dc/4]=Raw(z);record[0x2e0/4]=Raw(radians);
            }
            return true;
        }
        record[0x40/4]=record[0x54/4]=0;
        for(var n=0;n<3;n++){record[0x1ec/4+n]=record[0x1f8/4+n];record[0x1f8/4+n]=0;record[0x2d4/4+n]=record[0x1ec/4+n];}
        record[0x204/4]=record[0x208/4];record[0x208/4]=0;
        record[0x2e0/4]=Raw(Sys4NativeRotationMath.Radians24(BitConverter.Int32BitsToSingle(unchecked((int)record[0x204/4]))));
        Array.Copy(record,0x12c/4,record,0xec/4,16);Identity(record,0x12c/4);
        Array.Copy(record,0xec/4,prepared,16,16);return false;
    }
    private void OffsetRectangle(int frame)
    {
        var columns=unchecked((int)record[0x23c/4]);
        var dx=unchecked((int)(record[4]-record[2])*(frame%columns));
        var dy=unchecked((int)(record[5]-record[3])*(frame/columns));
        rectangle[0]=unchecked(rectangle[0]+(uint)dx);rectangle[2]=unchecked(rectangle[2]+(uint)dx);
        rectangle[1]=unchecked(rectangle[1]+(uint)dy);rectangle[3]=unchecked(rectangle[3]+(uint)dy);
    }
    private bool PrepareAtlas(uint clock,bool force)
    {
        var duration=unchecked((int)record[0x5c/4]);if(duration<=0)return false;
        var delayed=unchecked(record[0x34/4]+record[0x48/4]);var end=unchecked(delayed+(uint)duration);
        if(clock<end&&!force)
        {
            if(clock>delayed)
            {
                var product=unchecked((clock-delayed)*record[0x238/4]);
                OffsetRectangle(unchecked((int)(product/(uint)duration)));
            }
            else if((record[0x234/4]&2)==0){rectangle[2]=rectangle[0];rectangle[3]=rectangle[1];}
            return true;
        }
        record[0x48/4]=record[0x5c/4]=0;
        if((record[0x234/4]&1)==0){rectangle[2]=rectangle[0];rectangle[3]=rectangle[1];}
        else OffsetRectangle(unchecked((int)record[0x238/4]-1));
        Array.Copy(rectangle,0,record,2,4);return false;
    }
    private bool PrepareChannel(uint clock,bool force,int delayAt,int durationAt,int currentAt,int targetAt,int outputAt)
    {
        var duration=unchecked((int)record[durationAt/4]);if(duration<=0)return false;
        var delayed=unchecked(record[0x34/4]+record[delayAt/4]);
        var end=unchecked(delayed+(uint)duration);
        if(clock<end&&!force)
        {
            if(clock>delayed)
            {
                var elapsed=unchecked((int)(clock-delayed));var remaining=unchecked((int)(end-clock));
                for(var n=0;n<16;n++)prepared[outputAt+n]=Raw(Sys4NativeMatrixBlend.Coefficient24(
                    BitConverter.Int32BitsToSingle(unchecked((int)record[currentAt/4+n])),
                    BitConverter.Int32BitsToSingle(unchecked((int)record[targetAt/4+n])),elapsed,remaining,duration));
            }
            return true;
        }
        record[delayAt/4]=record[durationAt/4]=0;
        Array.Copy(record,targetAt/4,record,currentAt/4,16);Identity(record,targetAt/4);
        Array.Copy(record,currentAt/4,prepared,outputAt,16);return false;
    }
}
}
