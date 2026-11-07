#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    internal Sys4NativeSaveBoundary709 NativeSaveBoundary709 { get; private set; }=new();
    // Metadata only. A known native cutoff is necessary, not sufficient, for
    // persistence. No packet write or owner adoption is enabled here.
    internal string SaveBoundaryCensus709()=>
        "known="+NativeSaveBoundary709.Known+" cutoff="+(NativeSaveBoundary709.Known?NativeSaveBoundary709.Cutoff.ToString():"unknown")+
        " current="+_nativeInputSlot+" markers="+NativeSaveBoundary709.Publications+
        " callers="+_externalFrames.Count+" contexts="+_nativeContexts.Count+
        " active="+_activeScriptId+" returns="+_returnStack.Count+
        " pendingCallbacks="+NativeHostCallbackQueueCount+" callbackActive="+NativeHostCallbackActive+
        " atomic="+RenderState.AtomicUpdateDepth+" hostWork="+NativeHostField635D8;
}
}
