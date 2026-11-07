#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//00411A40 local768 is sampled per slot AFTER scheduled Run acknowledgment,
// BEFORE current/stop EOF handling. It belongs to one whole manager pass.
internal sealed class Sys4NativeMovieWaitManagerPass
{
    private readonly Sys4MovieState? nativeBank;
    internal Sys4NativeMovieWaitManagerPass(Sys4MovieState? nativeBank=null)=>this.nativeBank=nativeBank;
    private IReadOnlyList<Sys4PreparedMovieLifecycle>? bank;
    private int count,next;
    private uint clock;
    private bool eligible,sampled,pending,cachedPending,hasCompletedPass;
    private bool picture,copyInterlocked,cachedPicture,cachedCopyInterlocked;
    internal bool Active=>bank!=null;
    // 669V diagnostic (frame journal): completed manager passes and those that consumed a new picture.
    internal static long CompletedPasses,PicturePasses;
    internal bool QueryCachedGraphicsWaitPending()
    {
        if(Active)throw new InvalidOperationException("Native graphics wait cannot observe a partial movie manager pass.");
        if(!hasCompletedPass)throw new InvalidOperationException("Native movie manager has no completed pending observation.");
        return cachedPending;
    }
    internal void QueryCachedFrameSignals(out bool newPicture,out bool busyCopy)
    {
        if(Active||!hasCompletedPass)throw new InvalidOperationException("Native frame signals require completed movie manager pass.");
        newPicture=cachedPicture;busyCopy=cachedCopyInterlocked;
    }
    internal bool Advance(IReadOnlyList<Sys4PreparedMovieLifecycle> owners,uint now,bool startEligible,
        Action<Sys4PreparedMovieLifecycle> submitted,Func<Sys4PreparedMovieLifecycle,bool> advancePositionAndEof)
    {
        if(owners==null||submitted==null||advancePositionAndEof==null)throw new ArgumentNullException();
        if(bank==null)
        {
            var previous=-1;
            for(var index=0;index<owners.Count;index++)
            {
                var owner=owners[index];
                if(owner.SurfaceId<=previous||owner.SurfaceId>=1000)
                    throw new InvalidOperationException("Native movie manager requires distinct ascending slots0..999.");
                previous=owner.SurfaceId;
            }
            if(nativeBank!=null)
            {
                //00411CE2 zero skips the bank, publishing zero local aggregates.
                if(nativeBank.NativePresence9F6EC==0)
                {
                    cachedPending=cachedPicture=cachedCopyInterlocked=false;hasCompletedPass=true;return true;
                }
                //A concrete runtime must cover the complete retained native bank.
                //Never infer missing source/backend ownership from list lengths.
                nativeBank.ValidatePreparedNativeOwners(owners);
                nativeBank.ClearNativePresenceForScan();
            }
            bank=owners;count=owners.Count;next=0;clock=now;eligible=startEligible;sampled=false;pending=false;picture=false;copyInterlocked=false;
        }
        else if(!ReferenceEquals(bank,owners)||count!=owners.Count)
            throw new InvalidOperationException("Native movie bank changed during an outstanding manager pass.");
        while(next<count)
        {
            var owner=owners[next];
            if(!owner.IsCurrent){next++;sampled=false;continue;}
            //00411D1F precedes eligibility/Run and all ready/pending/EOF work.
            nativeBank?.MarkNativePresence();
            if(!sampled)
            {
                owner.CompleteStart();
                if(owner.Starting)return false;
                if(owner.AdvanceStart(clock,eligible))submitted(owner);
                if(owner.Starting)return false;
                if(!owner.IsCurrent){next++;continue;}
                //00411D54 ready consumption,00411D6C pending,00411D81 interlock;
                //all precede fresh position/EOF. Retain sampled signals across
                //async continuations rather than consuming a second time.
                owner.ServiceNativePicture?.Invoke();
                picture|=owner.ConsumeNativeNewPicture();
                pending|=owner.QueryNativeGraphicsWaitPending();
                copyInterlocked|=owner.QueryNativeCopyInterlocked();sampled=true;
            }
            // Callback owns fresh ordered position observations and exact EOF
            // ownership. A pending asynchronous query keeps this slot current;
            // sampled flags cannot be replaced by decoder/IsPlaying state.
            if(!advancePositionAndEof(owner))return false;
            next++;sampled=false;
        }
        cachedPending=pending;cachedPicture=picture;cachedCopyInterlocked=copyInterlocked;hasCompletedPass=true;bank=null;
        CompletedPasses++;if(picture)PicturePasses++;
        return true;
    }
}
}
