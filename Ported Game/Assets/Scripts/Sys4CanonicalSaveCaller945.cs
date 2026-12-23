#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Capture-only, selected empty row0. Ordinary listing/load policies unchanged.
// No post19E instruction is admitted and no filesystem owner is attached.
internal static class Sys4CanonicalSaveCaller945
{
    internal static bool Context(Sys4Vm vm)=>vm.TryGetGlobalInteger(0,out int mode)&&mode==vm.SaveMenuCaptureMode954&&
        vm.TryGetGlobalInteger(0xFD40F,out int action)&&action==0&&vm.TryGetGlobalInteger(0x4F1,out int page)&&page==0;
    internal static bool EntryAllowed(Sys4Vm vm,int hit)=>Sys4CanonicalDevelopmentInput.SaveEntryAllowed(hit)||hit==0&&Context(vm);
    private static bool Selected(Sys4Vm vm)=>Context(vm)&&vm.TryGetLocalInteger(0x13B,out int slot)&&slot==0&&vm.TryGetLocalInteger(0x272,out int empty)&&empty==1;
    internal static bool EffectAllowed(Sys4Vm vm,Sys4Script source,Sys4Instruction i)
    {
        if(!vm.OwnsWorkshopSaveCapture945(source)||!Selected(vm))return false;
        if(i.Opcode==0x19E)return i.ByteOffset==0x33F0;
        if(i.Opcode==0x32)return i.ByteOffset==0x2F14;
        if(i.Opcode==0x8F)return i.ByteOffset==0x27C8&&i.ArgumentCount==1&&i.Argument(0).Type==0&&i.Argument(0).RawValue==0xB41;
        if(i.Opcode!=3||i.ArgumentCount!=1||i.Argument(0).Type!=0)return false;
        return i.ByteOffset==0x2674&&i.Argument(0).RawValue==17466||i.ByteOffset==0x2DFC&&i.Argument(0).RawValue==17499||i.ByteOffset==0x2E08&&i.Argument(0).RawValue==17467;
    }
    internal static void Attach(Sys4CanonicalSession session,string emptyRoot,int mode=Sys4CanonicalRestoreModes837.Workshop871)
    {
        var vm=session.Core.Vm;var field=session.Closure[Sys4CanonicalSaveListingGuard.Field].Script;
        var source=Sys4CanonicalSaveListingGuard.ValidateSource(field,session.Closure[Sys4CanonicalSaveListingGuard.Save]);
        Sys4CanonicalLoadCaller736.RequireSources(session.Vfs);
        Sys4CanonicalLoadCaller736.ValidateConfirmation(session.Closure[17466].Script);
        // Listing reads only this caller-supplied isolated empty root. The
        // selected row is rechecked as empty before every exceptional effect.
        vm.AttachNativeSaveListing(new Sys4NativeSaveListing(emptyRoot));
        var bridge=session.RestoreInputBridge834??throw new InvalidOperationException("Save945 requires its normal production input bridge.");
        bridge.EnableFieldGuard(vm,field);bridge.EnableSaveListing(source);bridge.SuppressEnteringConfirm834();
        vm.ArmNativeWorkshopSaveCapture945(source,mode);bridge.EnableGuardedSaveCapture945(vm,source);
        vm.ManagedInstruction+=(actual,i)=>{
            if(ReferenceEquals(actual,source)&&Sys4CanonicalSaveListingGuard.Forbidden(i)&&!EffectAllowed(vm,actual,i))
                throw new InvalidOperationException("Save945 effect refused: "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));
        };
    }
}
}
