#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    // Bound once by each session constructor from the installed engine image.
    internal Sys4NativeEngineIdentity954? NativeEngine954{get;private set;}
    internal string? NativeEngineRefusal954{get;private set;}
    private void BindNativeEngine954()
    {NativeEngine954=Sys4NativeEngineIdentity954.FromInstallation(seams.Vfs,out var refusal);NativeEngineRefusal954=refusal;}

    // Diagnostic view of all save fields, proved or not. Grants no writer.
    internal Sys4NativeSaveCapture948 InspectNativeSave948(Func<ushort[]>? localTime,byte[]? history=null)=>CaptureNativeSave948(localTime,history,true);

    // The producer. Returns only a capture in which every field is proved and
    // the three native draws are committed; otherwise refuses by field name.
    // Not connected to a command, file writer or the production save gate.
    // The history comes from its live owner (950) at the same held command, so
    // a caller cannot supply a foreign one.
    internal Sys4NativeSaveCapture948 ProduceNativeSave948(Func<ushort[]> localTime)
    {
        if(localTime==null)throw new ArgumentNullException(nameof(localTime));
        Core.Vm.RequireNativeSaveUncommitted954();byte[]? history=null;string? refusal=null;
        try{history=Core.Vm.CaptureNativeHistory950().Write();}
        catch(Exception e) when(e is InvalidDataException||e is InvalidOperationException){refusal=e.Message;}
        var capture=CaptureNativeSave948(localTime,history,false,refusal);
        capture.RequireComplete();Core.Vm.CommitNativeSaveDraws948(capture);return capture;
    }
    private Sys4NativeSaveCapture948 CaptureNativeSave948(Func<ushort[]>? localTime,byte[]? history,bool diagnostic,string? historyRefusal=null)
    {
        var vm=Core.Vm;
        if(!vm.OwnsNativeSourceTable(Core.Registry.Surfaces)||!Core.ViewState.IsOwnedBy(Core.Manager)||!ReferenceEquals(Core.Range.ConfiguredViewState,Core.ViewState)||
            !ReferenceEquals(Core.Range.NativeRecordRegistry,Core.Registry)||!ReferenceEquals(Cold.AdvLayouts.Sources,Core.Registry.Surfaces))
            throw new InvalidOperationException("Native save capture requires one canonical graphics owner graph.");
        return vm.CaptureNativeSavePacket948(Sys4NativeGameAdmission711.FromIndex(seams.Settings),NativeEngine954,localTime,history,diagnostic,historyRefusal);
    }
}
}
