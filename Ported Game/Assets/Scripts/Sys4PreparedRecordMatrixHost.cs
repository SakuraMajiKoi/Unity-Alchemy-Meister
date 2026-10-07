#nullable enable
using System;

namespace Kamidori.Scripting
{
//4864E0/79170 local B590 composition. Required reached window/projection inputs.
// Does not append view, draw or commit copied raw record.
internal sealed class Sys4PreparedRecordMatrixHost
{
    private readonly Sys4NativeRecordMatrices record;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<Sys4NativeAdjustedPivot> adjustedAnchor;
    private readonly Func<bool> perspectiveTranslation;
    private readonly uint[] matrix=new uint[16],translation=new uint[16],channel=new uint[16],scratch=new uint[16];
    private bool ready;
    private readonly Sys4PreparedAmbientWindowPivotHost? ambientAnchor;
    private readonly Func<bool>? ambientPerspectiveTranslation;
    internal Sys4PreparedRecordMatrixHost(Sys4NativeRecordMatrices record,Sys4NativeGraphicsWaitState manager,
        Func<Sys4NativeAdjustedPivot> adjustedAnchor,Func<bool> perspectiveTranslation,
        Sys4PreparedAmbientWindowPivotHost? ambientAnchor=null,Func<bool>? ambientPerspectiveTranslation=null)
    {
        if(record==null||!record.IsOwnedBy(manager))throw new ArgumentException("Record composition requires matching manager.");
        if((ambientAnchor==null)!=(ambientPerspectiveTranslation==null)||ambientAnchor!=null&&!ambientAnchor.IsOwnedBy(record,manager))
            throw new ArgumentException("Ambient composition requires paired matching pivot/projection owners.");
        this.ambientAnchor=ambientAnchor;this.ambientPerspectiveTranslation=ambientPerspectiveTranslation;
        this.record=record;this.manager=manager;
        this.adjustedAnchor=adjustedAnchor??throw new ArgumentNullException(nameof(adjustedAnchor));
        this.perspectiveTranslation=perspectiveTranslation??throw new ArgumentNullException(nameof(perspectiveTranslation));
    }
    internal bool MatrixReady=>ready;
    internal uint MatrixWord(int coefficient)
    {if(!ready)throw new InvalidOperationException("Record matrix has no completed owner pass.");return matrix[coefficient];}
    internal bool IsOwnedBy(Sys4NativeRecordMatrices state,Sys4NativeGraphicsWaitState owner)
        =>ReferenceEquals(record,state)&&ReferenceEquals(manager,owner);
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static void Identity(uint[] words)
    {for(var n=0;n<16;n++)words[n]=n%5==0?0x3f800000u:0u;}
    private void Translation(float x,float y,float z)
    {Identity(translation);translation[12]=Raw(x);translation[13]=Raw(y);translation[14]=Raw(z);}
    internal bool Update(uint capturedClock)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Record composition requires active captured manager.");
        if((record.Word(0)&1)==0)return false;
        ready=false;
        var ambient=(record.Word(0)&4)!=0;
        if(ambient&&ambientAnchor==null)throw new InvalidOperationException("Reached ambient record requires its native window/projection owners.");
        var ambientPerspective=ambient&&ambientPerspectiveTranslation!();
        if(ambient)record.ValidateAmbient(ambientPerspective);
        Identity(matrix);
        var anchor=adjustedAnchor();
        Translation(-anchor.X,-anchor.Y,-anchor.Z);
        Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        record.PrepareFiniteMatrices(capturedClock,perspectiveTranslation());
        for(var block=0;block<3;block++)
        {
            for(var n=0;n<16;n++)channel[n]=record.PreparedWord(block,n);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,channel,0,scratch);
        }
        Translation(anchor.X,anchor.Y,anchor.Z);
        Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        if(ambient)
        {
            anchor=ambientAnchor!.AdjustRecord();
            Translation(-anchor.X,-anchor.Y,-anchor.Z);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
            record.PrepareAmbientOutputs(capturedClock,ambientPerspective);
            for(var block=0;block<3;block++)
            {
                //A400 multiplies only channels with positive periods.
                if(unchecked((int)record.Word(block==0?0x224:block==1?0x228:0x22c))<=0)continue;
                for(var n=0;n<16;n++)channel[n]=record.AmbientMatrixWord(block,n);
                Sys4NativeMatrixMath.MultiplySse(matrix,matrix,channel,0,scratch);
            }
            Translation(anchor.X,anchor.Y,anchor.Z);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        }
        ready=true;return true;
    }
}
}
