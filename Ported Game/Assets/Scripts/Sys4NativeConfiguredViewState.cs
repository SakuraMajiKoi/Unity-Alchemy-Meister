#nullable enable
using System;

namespace Kamidori.Scripting
{
// Embedded record430 and raw signed428/42C. Reached scale/rotation/translation state only.
// Pivot/window adjustment and matrix composition must be separately prepared.
// Opt-in typed VM binding; no production factory. Ordinary FIELD preview retains legacy policy.
internal sealed partial class Sys4NativeConfiguredViewState
{
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly uint[] record=new uint[185];
    private readonly uint[] prepared=new uint[48];
    private readonly uint[] rotationScratch=new uint[16];
    private readonly float[] rotationPrimitives=new float[5];
    internal int First428 {get;private set;}
    internal int Count42C {get;private set;}
    internal Sys4NativeConfiguredViewState(Sys4NativeGraphicsWaitState manager)
    {this.manager=manager;Reset();}
    // 40FAA0@410AA6/410AB7/410AC6: graphics base VM+4A884,
    // range at +428/+42C and embedded record at +430. No Reset/dirty event.
    private Sys4NativeConfiguredViewState(Sys4NativeGraphicsWaitState manager,Sys4NativeSavedRecords723 saved)
    {
        this.manager=manager;
        First428=unchecked((int)saved.Manager4ACAC);Count42C=unchecked((int)saved.Manager4ACB0);
        saved.CopyCopiedRecord(record);
    }
    internal static Sys4NativeConfiguredViewState FromSaved783(Sys4NativeGraphicsWaitState manager,Sys4NativeSavedRecords723 saved)
        =>new(manager??throw new ArgumentNullException(nameof(manager)),saved??throw new ArgumentNullException(nameof(saved)));
    internal bool IsOwnedBy(Sys4NativeGraphicsWaitState owner)=>ReferenceEquals(manager,owner);
    internal uint RecordWord(int byteOffset)=>record[byteOffset/4];
    internal uint PreparedWord(int matrix,int coefficient)=>prepared[16*matrix+coefficient];
    internal void RestoreRecordWord(int byteOffset,uint word)=>record[byteOffset/4]=word;
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static void Identity(uint[] words,int offset)
    {for(var n=0;n<16;n++)words[offset+n]=n%5==0?0x3f800000u:0u;}
    internal void Reset()
    {
        Sys4NativeRecordInitializer.ResetWords(record);
        First428=Count42C=0;manager.MarkCommandCreated();
        // Reset does not touch retained physical B5D0 or publish prepared matrices.
    }
    internal void SetRange(int first,int count)
    {First428=first;Count42C=count;manager.MarkCommandCreated();}
    internal void SetPivot(float x,float y,float z)
    {record[6]=Raw(x);record[7]=Raw(y);record[8]=Raw(z);manager.MarkCommandCreated();}
    private void SetMatrix(int offset,float x,float y,float z,bool scale)
    {
        Identity(record,offset/4);
        if(scale){record[offset/4]=Raw(x);record[offset/4+5]=Raw(y);record[offset/4+10]=Raw(z);}
        else{record[offset/4+12]=Raw(x);record[offset/4+13]=Raw(y);record[offset/4+14]=Raw(z);}
        record[0x68/4]=1;manager.MarkCommandCreated();
    }
    internal void SetScale(float x,float y,float z)=>SetMatrix(0x6c,x,y,z,true);
    internal void SetTranslation(float x,float y,float z)=>SetMatrix(0x16c,x,y,z,false);
    private void SetTimed(int delay,int duration,float x,float y,float z,bool scale)
    {
        record[0]|=2;record[0x34/4]=0;
        record[(scale?0x3c:0x44)/4]=unchecked((uint)delay);
        record[(scale?0x50:0x58)/4]=unchecked((uint)duration);
        SetMatrix(scale?0xac:0x1ac,x,y,z,scale);
        manager.ReportOtherManagerPending(true);
    }
    internal void SetTimedScale(int delay,int duration,float x,float y,float z)=>SetTimed(delay,duration,x,y,z,true);
    internal void SetTimedTranslation(int delay,int duration,float x,float y,float z)=>SetTimed(delay,duration,x,y,z,false);
    //00479020 (0x22E): the words of 0x21F in the embedded record, without a test of the active bit.
    internal void SetTimedRotation(int delay,int duration,float x,float y,float z,float degrees)
    {
        Sys4NativeRecordMatrices.WriteTimedRotation(record,rotationScratch,rotationPrimitives,delay,duration,x,y,z,degrees);
        manager.MarkCommandCreated();manager.ReportOtherManagerPending(true);
    }

    internal bool PrepareFiniteMatrices(uint clock)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=clock)
            throw new InvalidOperationException("Configured view requires active captured graphics manager.");
        if(Count42C==0)return false;
        var finite=(record[0]&2)!=0;
        if(finite&&(unchecked((int)record[0x4c/4])>0||unchecked((int)record[0x5c/4])>0))
            throw new NotSupportedException("Configured view color/atlas requires separate channel recovery.");
        Array.Copy(record,0x6c/4,prepared,0,16);
        Array.Copy(record,0xec/4,prepared,16,16);
        Array.Copy(record,0x16c/4,prepared,32,16);
        if(!finite)return true;
        if(record[0x34/4]==0)record[0x34/4]=clock;
        var force=manager.ForceAppliesToRecord(unchecked((int)record[0x2d0/4]));
        var pending=PrepareChannel(clock,force,0x3c,0x50,0x6c,0xac,0);
        pending|=Sys4NativeRecordMatrices.PrepareRotation(record,prepared,rotationScratch,rotationPrimitives,clock,force);
        pending|=PrepareChannel(clock,force,0x44,0x58,0x16c,0x1ac,32);
        if(!pending){record[0]&=~2u;record[0x2d0/4]&=~1u;record[0x34/4]=0;}
        manager.ReportEmbeddedFiniteRecord(pending&&(record[0x2d0/4]&1)==0);
        return true;
    }
    private bool PrepareChannel(uint clock,bool force,int delayOffset,int durationOffset,int currentOffset,int targetOffset,int outputOffset)
    {
        var duration=unchecked((int)record[durationOffset/4]);
        if(duration<=0)return false;
        var delayed=unchecked(record[0x34/4]+record[delayOffset/4]);
        var end=unchecked(delayed+(uint)duration);
        if(clock<end&&!force)
        {
            if(clock>delayed)
            {
                var elapsed=unchecked((int)(clock-delayed));var remaining=unchecked((int)(end-clock));
                for(var n=0;n<16;n++)
                    prepared[outputOffset+n]=Raw(Sys4NativeMatrixBlend.Coefficient24(
                        BitConverter.Int32BitsToSingle(unchecked((int)record[currentOffset/4+n])),
                        BitConverter.Int32BitsToSingle(unchecked((int)record[targetOffset/4+n])),elapsed,remaining,duration));
            }
            return true;
        }
        record[delayOffset/4]=record[durationOffset/4]=0;
        Array.Copy(record,targetOffset/4,record,currentOffset/4,16);
        Identity(record,targetOffset/4);
        Array.Copy(record,currentOffset/4,prepared,outputOffset,16);
        return false;
    }
}
}
