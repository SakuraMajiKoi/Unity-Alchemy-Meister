#nullable enable
using System;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Selected outcome receipt,not a shipping/native/full-corpus certificate.
// No VM execution,VFS resolution,input/clock sampling or state mutation here.
internal sealed class Sys4CanonicalRestoreOutcome834
{
    internal Sys4CanonicalRestoreClient832 Client{get;}
    private readonly Thread thread=Thread.CurrentThread;
    private readonly long frames;
    private readonly uint random;
    private readonly int presents,pointer;
    private readonly ulong time;
    internal bool Claimed{get;private set;}
    internal Sys4CanonicalRestoreOutcome834(Sys4CanonicalRestoreClient832 client)
    {
        Client=client??throw new ArgumentNullException(nameof(client));Client.RequireOwnerThread834();RequireInitial();
        var vm=client.Session.Core.Vm;frames=vm.FrameCount;random=vm.RandomState;
        presents=client.Session.RestoreNativePresents827;pointer=vm.NativeSavedInstructionByte716;time=client.Session.Clock!.Time;
    }
    private void RequireInitial()
    {
        var c=Client;var s=c.Session;var vm=s.Core.Vm;var p=c.Preparation834;
        if(c.HandoffClaimed834||c.Lifetime.Started||c.Sound.Retired729||!c.Game.HasCanonicalSession||!ReferenceEquals(c.Game.ActiveVm,vm)||
            !ReferenceEquals(p.Candidate,vm)||c.Game.NativeInputOrdinal!=0||c.Game.CanonicalWorkPending||!c.Game.CanonicalInteractiveLifetime||
            !vm.NativeSaveCandidateIncomplete712||vm.NativeRestoreFaulted817||vm.NativeLoadHandoffPending834||vm.FrameCount!=c.First.Trace.FrameCount||!p.SavedMode834.HasValue||!p.SavedDays834.HasValue||
            !vm.TryGetGlobalInteger(0,out int mode)||mode!=p.SavedMode834||
            !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=p.SavedDays834||
            c.Entry.Stop!=Sys4NativeInitializationStop718.SequenceComplete806||
            !Sys4CanonicalRestoreModes837.Ready(p,c.First.Trace)||
            s.RestoreFirstFrame828.Length!=checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4)||s.RestoreNativePresents827<1||
            !s.RestoreMovieFrameLive817||s.Movies!.Runtime.CurrentPlaybackCount!=0||s.Movies.Runtime.HasPendingHostWork||
            vm.RenderState.AtomicUpdateDepth!=0||vm.NativeHostField635D8!=0)
            throw new InvalidOperationException("Selected restored mode outcome is not ready for verified handover.");
        if(mode==Sys4CanonicalStoryRestoreProfile891.Mode&&
            (!s.RestoreStoryPrepared899||s.SavedImageReload877 is not {Completed:true}||s.SavedImageReload877.AppliedCount!=p.SavedResources764.SecondaryReloadCount||
             s.RestoreStoryGuard892==null&&s.RestoredStory964 is not {Running:true}||
             !vm.NativeRestoreMessageAlphaKnown882||!vm.NativeRestoreHost59390Known883||!vm.NativeRestoreMessageCloseKnown884||
             !vm.NativeRestoreMouseResetKnown886||!vm.NativeRestorePointerKnown886))
            throw new InvalidOperationException("The saved story lacks its source, picture or observed caller owners.");
        if(mode==Sys4CanonicalRestoreModes837.Field855)
        {
            // Selected Field01's saved background must survive fresh ADV
            // setup. Read-only identity/knownness check before replacement.
            var saved=vm.NativeSavedRecordGraph723!.Input;uint[]? row=null;
            for(int n=0;n<saved.Count;n++)if(saved.IdAt(n)==0){row=new uint[Sys4NativeSavedRecords723.RecordWords];saved.CopyRow(n,row);break;}
            if(row==null||(row[0]&1)==0||s.Core.Registry.QueryActiveSource(0)!=unchecked((int)row[1])||
                !s.Core.Registry.Surfaces.TryReadTextSource(unchecked((int)row[1]),out var geometry)||geometry==null||
                !s.Host.RequireCurrentSourceForRead(unchecked((int)row[1]),geometry).Token.PixelsDefined)
                throw new InvalidOperationException("Selected Field restored background identity/content is incomplete.");
        }
    }
    internal void RequireReady()
    {
        if(Claimed||!ReferenceEquals(thread,Thread.CurrentThread))throw new InvalidOperationException("Restored outcome receipt is consumed or belongs to another thread.");
        RequireInitial();var vm=Client.Session.Core.Vm;
        if(vm.FrameCount!=frames||vm.RandomState!=random||vm.NativeSavedInstructionByte716!=pointer||
            Client.Session.RestoreNativePresents827!=presents||Client.Session.Clock!.Time!=time)
            throw new InvalidOperationException("Restored candidate advanced after outcome verification.");
    }
    internal void Claim(){RequireReady();Client.ClaimHandoff834();Claimed=true;}
}
}
