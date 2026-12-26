#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// One numbered load out of a running restored session: the paused caller, the
// private preparation, and what the next session has to continue with. Everything
// is taken from the live session, never from the Title that once loaded it: shared
// values, read marks, sound settings, message alpha, fonts. Moved out of 932, which
// uses it too. It reads the live session only; it writes no file and starts no device.
internal sealed class Sys4CanonicalLiveLoad970
{
    private const int Budget=64*1024*1024; // Host allocation ceiling of the existing private load, not a native constant.
    internal Sys4NativeLoadBoundary737 Boundary{get;}
    internal Sys4CanonicalFonts.CatalogInputs CatalogInputs{get;}
    internal Sys4PreparedNativeFontCatalog.Snapshot794 Catalog{get;}
    internal int Page{get;}internal int Master{get;}internal int Bank{get;}internal bool BankKnown{get;}internal int Alpha{get;}
    private readonly Sys4Vm vm;private readonly Sys4NativeSharedSnapshot762 shared;private readonly Sys4NativeReadTextDb.Snapshot764 history;
    private Sys4CanonicalLiveLoad970(Sys4CanonicalRestoreClient832 current,Sys4Script source,Sys4Instruction at,IReadOnlyVfs vfs,byte[] dat,byte[] ini,int slot,Sys4CanonicalLoadAdmission946? admission)
    {
        var s=current.Session;vm=s.Core.Vm;
        if(current.Lifetime.Started||!current.Game.HasCanonicalSession||!ReferenceEquals(current.Game.ActiveVm,vm))throw new InvalidOperationException("A load in play needs its live restored session.");
        Master=current.Sound.Protocol.Master530;Alpha=vm.MessageWindowAlpha;BankKnown=vm.AudioState.TryGetNativeVolumeBank(0,out int bank);Bank=bank;
        Sys4NativeLoadSoundCoherence739.Require(vm,current.Sound,current.Preparation834.SoundInput);
        shared=vm.CaptureNativeLoadShared762(source,at,Budget);history=vm.CaptureNativeLoadReadText764(source,at,Budget);
        if(!vm.TryReadNativeSharedInteger762(0x4F1,out int page)||page!=Sys4CanonicalLoadCaller736.Page873(slot))throw new InvalidOperationException("The authored shared page does not show the chosen slot.");
        Page=page;
        Boundary=Sys4NativeLoadBoundary737.Prepare(vm,source,at,vfs,dat,ini,Budget,Budget,s.RestoreDeviceInput788,s.Core.View,slot,admission);
        Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,current.Sound,Boundary.Preparation);
        RequireShared(Boundary.Preparation.Candidate);
        var fonts=s.Fonts??throw new InvalidOperationException("Current restored fonts unavailable.");
        var inputs=fonts.Inputs??throw new InvalidOperationException("Current restored catalogue inputs unavailable.");
        CatalogInputs=new Sys4CanonicalFonts.CatalogInputs{Blocked=Array.ConvertAll(inputs.Blocked,x=>(byte[])x.Clone()),Glyphs=(uint[])inputs.Glyphs.Clone()};
        Catalog=fonts.Catalog.Capture794(Budget);
    }
    internal static Sys4CanonicalLiveLoad970 Prepare(Sys4CanonicalRestoreClient832 current,Sys4Script source,Sys4Instruction at,IReadOnlyVfs vfs,byte[] dat,byte[] ini,int slot,Sys4CanonicalLoadAdmission946? admission)
        =>new Sys4CanonicalLiveLoad970(current??throw new ArgumentNullException(nameof(current)),source,at,vfs,dat,ini,slot,admission);
    private void RequireShared(Sys4Vm next)
    {
        if(!next.MatchesNativeSharedSnapshot932(shared)||!history.Matches(next.NativeReadText764)||ReferenceEquals(vm.NativeReadText764,next.NativeReadText764))
            throw new InvalidOperationException("The shared values or read marks of the running game did not reach the loaded one.");
    }
    // The complete candidate after its first frame, before anything is replaced. No button or key that is down now, or was
    // pressed and released meanwhile, belongs to it.
    internal void RequireContinued(Sys4CanonicalRestoreClient832 fresh)
    {
        var next=fresh.Session.Core.Vm;if(!ReferenceEquals(fresh.Preparation834,Boundary.Preparation))throw new InvalidOperationException("Foreign candidate for this load.");
        RequireShared(next);
        if(fresh.Sound.Protocol.Master530!=Master||next.AudioState.TryGetNativeVolumeBank(0,out int bank)!=BankKnown||BankKnown&&bank!=Bank||
            !next.NativeRestoreMessageAlphaKnown882||next.MessageWindowAlpha!=Alpha)
            throw new InvalidOperationException("The sound settings or message alpha of the running game did not reach the loaded one.");
        (fresh.Session.RestoreInputBridge834??throw new InvalidOperationException("The candidate has no input guard.")).SuppressEntering970();
        Boundary.RequireCallerUnchanged();
    }
}
}
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private Sys4Script? nativeLoadRefused970;
    internal int NativeLoadRefusals970{get;private set;}
    // From the observer of 1A1, after the candidate was given up. The command
    // answers as natively for a file that it cannot open (428A70: 428B07 falls to
    // 426750(1,1)): progress 5, result 1. PORT DIVERGENCE: SAVE never reads that
    // result and goes on under the timer callback of SBUNKI, which natively is
    // error 10007 at A60. L0=3 is the script's own value for "No" (26B8) and for a
    // slot that it blocks itself (2168): AF0 then sets its list up again.
    internal void RefuseNativeLoad970(Sys4Script source,Sys4Instruction at)
    {
        CaptureNativeLoadCaller737(source,at);
        if(nativeLoadHandoff834!=null||nativeLoadRefused970!=null)throw new InvalidOperationException("A load was already answered.");
        nativeLoadRefused970=source;
    }
    private bool TryNativeLoadRefused970(Sys4Script source,Sys4Instruction i,out string? error)
    {
        error=null;var refused=nativeLoadRefused970;nativeLoadRefused970=null;
        if(refused==null||!ReferenceEquals(refused,source)||i.ByteOffset!=0x2D28){error="1A1 has no loaded candidate and no refusal";return false;}
        EntryControlState.SetProgress(5);if(!TryWrite(i.Argument(0),1,ref error)||!TryWrite(new Sys4Argument(9,0),3,ref error))return false;
        NativeLoadRefusals970++;return true;
    }
}
}
