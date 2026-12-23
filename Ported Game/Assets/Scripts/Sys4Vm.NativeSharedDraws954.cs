#nullable enable
using System;

namespace Kamidori.Scripting
{
// Three consecutive values of routine00558368, in native order: XOR high,
// XOR low, divisor. Running the same generator from RandomBefore gives the same
// values and ends at RandomAfter.
internal readonly struct Sys4NativeSharedDraws954
{
    internal readonly int High,Low,Divisor;
    internal readonly uint RandomBefore,RandomAfter;
    internal Sys4NativeSharedDraws954(int high,int low,int divisor,uint before,uint after)
    {High=high;Low=low;Divisor=divisor;RandomBefore=before;RandomAfter=after;}
}
public sealed partial class Sys4Vm
{
    private Sys4NativeSaveCapture948? committedSave954;private long committedSaveExecuted954=-1;

    //40D1E0 calls40C7C0 (40DF61) only after the numbered file was written.
    // Its shared-file writer4312B0 enters430500 again (43155C), which takes three
    // more draws from the same stream. Call this once, after the numbered write
    // succeeded and before the held command continues. A refused call draws nothing.
    internal Sys4NativeSharedDraws954 TakeNativeSharedDraws954(Sys4NativeSaveCapture948 numbered)
    {
        if(numbered==null)throw new ArgumentNullException(nameof(numbered));
        using var lease=EnterOwnerCapture();RequireNativeSaveCaptureHeld945();
        if(!ReferenceEquals(numbered,committedSave954)||committedSaveExecuted954!=_cumulativeExecuted)
            throw new InvalidOperationException("The shared-file draws need the committed numbered save of this command, and are taken once.");
        if(_randomState!=numbered.RandomAfter)throw new InvalidOperationException("The random stream changed after the numbered save.");
        uint before=_randomState,state=before;
        int high=Sys4NativeSaveCapture948.Draw(ref state),low=Sys4NativeSaveCapture948.Draw(ref state),divisor=Sys4NativeSaveCapture948.Draw(ref state);
        _randomState=state;committedSave954=null;
        return new Sys4NativeSharedDraws954(high,low,divisor,before,state);
    }
}
}
