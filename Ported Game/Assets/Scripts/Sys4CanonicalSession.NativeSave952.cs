#nullable enable
using System;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    private sealed class PendingSave952
    {
        internal readonly Sys4NativeSaveStore949 Store;internal readonly Sys4NativeSaveRequest949 Request;internal readonly Sys4NativeSharedCapture952 Owners;internal readonly Sys4NativeSaveCapture948 Numbered;internal readonly Func<ushort[]> LocalTime;
        internal PendingSave952(Sys4NativeSaveStore949 store,Sys4NativeSaveRequest949 request,Sys4NativeSharedCapture952 owners,Sys4NativeSaveCapture948 numbered,Func<ushort[]> localTime)
        {Store=store;Request=request;Owners=owners;Numbered=numbered;LocalTime=localTime;}
    }
    private PendingSave952? pendingSave952;
    internal bool NativeSavePending952=>pendingSave952!=null;
    // At session retirement, also repeated. Poll still returns the outcome.
    private void AbandonNativeSave952()=>pendingSave952?.Store.Abandon952(pendingSave952.Request);

    // The complete live save at the held 19E command, on the game thread. Begin
    // once, then call Poll in every pass until it returns the outcome; the
    // command must stay held until then, because native 19E returns only then.
    // Random draws, as in 40D1E0: none if Begin throws or does not accept; three
    // once it accepts (430500 draws before any file work); six once the numbered
    // file was written and verified (40DF61). Later failures leave them drawn.
    // thumbnail makes the complete STH file. It is called once, on the worker.
    // slotExists956: what the authored list showed for this row (956). Null
    // keeps the store's rule that an existing slot is refused.
    internal Sys4NativeSaveStore949.Admission BeginNativeSave952(Sys4NativeSaveStore949 store,int slot,Func<ushort[]> localTime,Func<byte[]> thumbnail,bool? slotExists956=null)
    {
        if(store==null||localTime==null||thumbnail==null)throw new ArgumentNullException();
        if(pendingSave952!=null)return Sys4NativeSaveStore949.Admission.Busy;
        var admission=store.Check(slot);if(admission!=Sys4NativeSaveStore949.Admission.Accepted)return admission;
        var owners=Core.Vm.CaptureNativeSharedOwners952();owners.RequireOwners();
        var numbered=ProduceNativeSave948(localTime);
        var request=Sys4NativeSaveRequest949.FromCapture(slot,numbered,default).AwaitingSharedFiles952(owners.Origin!,thumbnail).WithEarlyShared963(owners.Packet963);
        if(slotExists956.HasValue)request=request.WithSlotState956(slotExists956.Value);
        admission=store.Submit(request);
        if(admission==Sys4NativeSaveStore949.Admission.Accepted)pendingSave952=new PendingSave952(store,request,owners,numbered,localTime);
        return admission;
    }
    // Null while the save runs, or when none was begun. Problems of the shared
    // files end in the outcome, not in an exception. After Saved, SavedUnverified
    // or Pending the session stands on the new shared files; the next save
    // compares their hashes, so a wrong assumption only refuses it.
    internal Sys4NativeSaveStore949.Outcome? PollNativeSave952()
    {
        var save=pendingSave952;if(save==null)return null;
        if(save.Store.AwaitsSharedFiles952)
        {
            Sys4NativeSharedFiles952? files=null;Exception? refusal=null;
            try{files=Core.Vm.CompleteNativeSharedSave952(save.Owners,save.Numbered,save.LocalTime);}catch(Exception e){refusal=e;}
            if(files!=null)save.Store.SupplySharedFiles952(files);else save.Store.RefuseSharedFiles952(refusal!);
        }
        var outcome=save.Store.Poll();if(outcome==null)return null;
        pendingSave952=null;
        if(outcome.State is Sys4NativeSaveStore949.State.Saved or Sys4NativeSaveStore949.State.SavedUnverified or Sys4NativeSaveStore949.State.Pending)
            Core.Vm.AcceptNativeSharedSave952(outcome.SharedSha256,outcome.ReadTextSha256);
        return outcome;
    }
    // The shared files alone, as the closing native window writes them (48E0D2).
    // The caller collects the outcome with store.Poll and reports it here.
    internal Sys4NativeSaveStore949.Admission BeginNativeSharedClose956(Sys4NativeSaveStore949 store,Func<ushort[]> localTime)
    {
        if(store==null||localTime==null)throw new ArgumentNullException();
        if(pendingSave952!=null)return Sys4NativeSaveStore949.Admission.Busy;
        var admission=store.Check(0);if(admission!=Sys4NativeSaveStore949.Admission.Accepted)return admission;
        return store.Submit(Sys4NativeSaveRequest949.ForSharedOnly956(Core.Vm.CaptureNativeSharedClose956(Sys4NativeGameAdmission711.FromIndex(seams.Settings),NativeEngine954,localTime)));
    }
}
}
