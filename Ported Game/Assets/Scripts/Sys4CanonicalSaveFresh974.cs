#nullable enable
using System;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// 974: the save menu of a session that was started, not loaded: the Title and the New Game that START makes of it. One owner
// from the setup of the Title on, as a restored session has one from its restore hook on. Saving is the 956 menu itself;
// loading stays the Title's own command 1A1, so the host's Title handover also serves a load out of the New Game.
internal static class Sys4CanonicalSaveFresh974
{
    // After the setup of the session, before its first frame. handOver: the host's part of 1A1 for an admitted slot;
    // null: the host has its own observer of that command.
    internal static void Attach(Sys4CanonicalSession session,Sys4Script save,Sys4DevelopmentSaves956 saves,Sys4CanonicalDevelopmentInput input,Action<Sys4Script,Sys4Instruction,int>? handOver=null)
    {
        if(session==null||save==null||saves==null||input==null)throw new ArgumentNullException();
        var vm=session.Core.Vm;if(!vm.FreshSaves974)throw new InvalidOperationException("Save974 requires a session started with the shared profile of the development saves.");
        Func<int,bool>? stories=null;if(session.Adv is {} adv)stories=id=>adv.EventScenarios946.Contains(id);
        vm.ArmNativeSaveMenu956(save,slot=>slot>=0&&slot<Sys4NativeSaveStore949.SlotCount,stories);
        Func<int,bool> loads=slot=>saves.Admission(slot)!=null;
        input.EnableSaveMenu956(vm,save,loads,slot=>saves.RefusedRow970(vm,slot,true),(slot,reason)=>saves.RefusedSave974(slot,reason),true);
        session.BindSaveInput974(input);saves.Bind(session);
        vm.ManagedInstruction+=(actual,i)=>{
            if(!ReferenceEquals(actual,save)||!Sys4CanonicalSaveListingGuard.Forbidden(i))return;
            if(!Sys4CanonicalSaveCaller956.EffectAllowed(vm,actual,i,loads,true))
                throw new InvalidOperationException("Save974 effect refused: "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));
            if(i.Opcode==0x1A1)handOver?.Invoke(actual,i,Sys4CanonicalSaveCaller956.LoadSlot(vm,loads));
        };
    }
    // For the host's own observer of the Title's Load menu: true for everything that Attach has already decided, so that only
    // the load itself (question, internal call, 1A1) is left to it.
    internal static bool Decided(Sys4Vm vm,Sys4Script source,Sys4Instruction i)=>vm.FreshSaves974&&vm.OwnsSaveMenu956(source)&&
        (!vm.TryGetGlobalInteger(0xFD40F,out int side)||side!=1||i.Opcode==3&&i.ByteOffset==0x2290);
}
}
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    // The input guard that holds a press for a notice; a restored session has RestoreInputBridge834.
    internal Sys4CanonicalDevelopmentInput? SaveInput974{get;private set;}
    internal void BindSaveInput974(Sys4CanonicalDevelopmentInput input)
    {
        if(SaveInput974!=null||RestoreInputBridge834!=null)throw new InvalidOperationException("One save input per session.");
        SaveInput974=input??throw new ArgumentNullException(nameof(input));
    }
}
}
