#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Kamidori.Scripting;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

namespace Kamidori.Runtime
{
// The numbered saves of one restored session. The host calls BeforePass before
// every VM pass, because owner captures are refused while the VM executes. At a
// held 19E it starts the store, asks it in every following pass, and gives the
// script its native result: 0 for a published slot, otherwise 4. A problem never
// stops the game; the authored SAVE menu then stays open. 959: before that the
// player is told, while 19E is still held, as the native box does.
internal sealed class Sys4CanonicalSaveOwner956
{
    // One pressed slot. Names, counts and hashes only.
    internal sealed class Attempt
    {
        internal int Slot,Result=-1,Picture=-1,Passes;internal bool Existed,Retired;
        internal string? Refusal;internal Store.Outcome? Outcome;internal double BeginMs,LongestPollMs,TotalMs;
        internal bool Black;
    }
    private const int RetirementWaitMilliseconds=10000; // Host limit for a stuck disk, not a native time.
    private readonly Sys4CanonicalSession session;private readonly Store store;private readonly Func<ushort[]> localTime;
    private readonly bool userPresentation;private readonly Action<string> log;private readonly Action<int> changed;
    private readonly List<Attempt> attempts=new List<Attempt>();private readonly Stopwatch clock=new Stopwatch();
    private Sys4NativeSaveThumbnailCapture955 picture;private Attempt? current;private bool recover,retired;
    // 959: the slot and STH hash of a picture that this owner took from a proved
    // ordinary scene (955 without the user presentation) and that was published.
    internal Action<int,string>? PictureProved959;
    // 959: tells the player about a failed save. Returns the question whether the
    // player has answered; null when nothing is shown.
    internal Func<Attempt,Func<bool>?>? Notify959;
    private Func<bool>? answered959;
    internal IReadOnlyList<Attempt> Attempts=>attempts;internal bool Saving=>current!=null;

    // changed: called with the slot once its files may differ from before.
    internal Sys4CanonicalSaveOwner956(Sys4CanonicalSession session,Store store,Func<ushort[]> localTime,bool userPresentation,Action<int> changed,Action<string> log)
    {
        this.session=session??throw new ArgumentNullException(nameof(session));this.store=store??throw new ArgumentNullException(nameof(store));
        this.localTime=localTime??throw new ArgumentNullException(nameof(localTime));this.changed=changed??throw new ArgumentNullException(nameof(changed));
        this.log=log??throw new ArgumentNullException(nameof(log));this.userPresentation=userPresentation;
        picture=Sys4NativeSaveThumbnailCapture955.Attach(session,userPresentation);
    }
    internal void BeforePass()
    {
        if(retired||!session.Core.Vm.NativeSaveCapturePending945)return;
        if(answered959!=null)
        {
            // Nothing pressed for the notice reaches the script: the guard holds
            // every press until all buttons were released after the answer.
            session.RestoreInputBridge834?.SuppressEnteringConfirm834();
            if(!answered959())return;
            answered959=null;Conclude();return;
        }
        if(current==null)Begin();else Poll();
    }
    private void Begin()
    {
        var vm=session.Core.Vm;var a=current=new Attempt();attempts.Add(a);clock.Restart();
        try
        {
            Settle();
            if(!vm.TryGetLocalInteger(0x13B,out a.Slot)||!vm.TryGetLocalInteger(0x13C,out int row)||(uint)row>=Sys4CanonicalDevelopmentInput.SaveRows||
                !vm.TryGetLocalInteger(0x272+(uint)row,out int status))throw new InvalidOperationException("the selected SAVE row is not known");
            a.Existed=status!=1; //428900: 1 means that the slot file did not open.
            // 2: not a save of this game. Native 428610 asks once more before it replaces such a file; without that question it stays.
            if(status==2)throw new InvalidOperationException("the slot file is not a save of this game");
            Func<byte[]> file;
            try{var taken=picture.TakeAtSave();a.Black=taken.Black;file=taken.EncodeFile;}
            catch(Exception e)when(e is InvalidOperationException or NotSupportedException){file=()=>throw new InvalidOperationException(e.Message);}
            var admission=session.BeginNativeSave952(store,a.Slot,localTime,file,a.Existed);
            a.BeginMs=clock.Elapsed.TotalMilliseconds;
            if(admission!=Store.Admission.Accepted)throw new InvalidOperationException("the save store answered "+admission);
            log("CANONICAL_SAVE956_BEGIN slot="+a.Slot+" existed="+a.Existed+" black="+a.Black+" milliseconds="+a.BeginMs.ToString("F1",System.Globalization.CultureInfo.InvariantCulture));
        }
        catch(Exception e)when(e is not OutOfMemoryException){a.Refusal=e.GetType().Name+": "+e.Message;Complete(false);}
    }
    // A save that could not finish leaves its marker; the next one needs it settled.
    private void Settle()
    {
        if((session.NativeSavePending952?session.PollNativeSave952():store.Poll()) is {} late){log("CANONICAL_SAVE956_LATE state="+late.State+" reason="+late.Reason);recover=true;}
        if(!recover&&!store.Unfinished956)return; // The marker may come from the session before 009.
        foreach(var x in store.Recover())log("CANONICAL_SAVE956_RECOVERED slot="+x.Slot+" action="+x.Action);
        recover=false;
    }
    private void Poll()
    {
        var a=current!;a.Passes++;double before=clock.Elapsed.TotalMilliseconds;
        try{a.Outcome=session.PollNativeSave952();}
        catch(Exception e)when(e is not OutOfMemoryException)
        {
            // Without the game's answer the worker would wait forever.
            a.Refusal=e.GetType().Name+": "+e.Message;store.Cancel();recover=true;Complete(false);return;
        }
        a.LongestPollMs=Math.Max(a.LongestPollMs,clock.Elapsed.TotalMilliseconds-before);
        if(a.Outcome!=null)Complete(Published(a.Outcome));
    }
    private bool Published(Store.Outcome done)
    {
        if(done.State is Store.State.Saved or Store.State.SavedUnverified)return true;
        if(done.State is not(Store.State.Pending or Store.State.Unknown))return false;
        // Committed, but another program held a file. One immediate second try.
        recover=true;bool saved=false;
        try
        {
            foreach(var x in store.Recover())
            {
                log("CANONICAL_SAVE956_RECOVERED slot="+x.Slot+" action="+x.Action);
                saved|=x.Slot==done.Slot&&x.Action is Store.RecoveryAction.RolledForward or Store.RecoveryAction.CompletedEarlier;
            }
            recover=!saved;
        }
        catch(Exception e)when(e is System.IO.IOException or UnauthorizedAccessException or InvalidOperationException){log("CANONICAL_SAVE956_RECOVERY_FAILED "+e.GetType().Name+": "+e.Message);}
        return saved;
    }
    private void Complete(bool saved)
    {
        var a=current!;a.TotalMs=clock.Elapsed.TotalMilliseconds;a.Result=saved?0:4;a.Picture=a.Outcome?.ThumbnailMissing==true?2:0;
        changed(a.Slot);Proved(a);Report(a);
        if(!saved)
        {
            try{answered959=Notify959?.Invoke(a);}
            catch(Exception e)when(e is not OutOfMemoryException){log("CANONICAL_SAVE956_NOTICE_FAILED "+e.GetType().Name+": "+e.Message);}
            if(answered959!=null)return;
        }
        Conclude();
    }
    // The held command returns the result to the script; the next save may begin.
    private void Conclude()
    {
        var a=current!;current=null;session.Core.Vm.CompleteNativeSaveMenu956(a.Result,a.Picture);
        picture=Sys4NativeSaveThumbnailCapture955.Attach(session,userPresentation);
    }
    private void Report(Attempt a)
    {
        var o=a.Outcome;string N(double v)=>v.ToString("F1",System.Globalization.CultureInfo.InvariantCulture);
        log("CANONICAL_SAVE956_RESULT slot="+a.Slot+" result="+a.Result+" picture="+a.Picture+" state="+(o==null?"None":o.State.ToString())+" reason="+(o==null?"None":o.Reason.ToString())+
            " existed="+a.Existed+" retired="+a.Retired+" datSha256="+(o==null||o.DataSha256.Length==0?"none":o.DataSha256)+" passes="+a.Passes+" beginMs="+N(a.BeginMs)+" longestPollMs="+N(a.LongestPollMs)+" totalMs="+N(a.TotalMs)+
            (a.Refusal==null?"":" refusal="+a.Refusal)+(o?.Error==null?"":" error="+o.Error.GetType().Name+": "+(o.Error.InnerException??o.Error).Message)+(o?.ThumbnailError==null?"":" pictureError="+o.ThumbnailError.Message));
    }
    // Quit, 009 or replacement, before the session's owners retire. A save that
    // still needs this session ends as Cancelled; a committed one is finished.
    internal void Retire()
    {
        if(retired)return;retired=true;var a=current;if(a==null)return;a.Retired=true;
        if(answered959!=null){answered959=null;Conclude();return;} // This save has ended and is reported; closing answers its notice.
        current=null;session.AbandonNativeSave956();var wait=Stopwatch.StartNew();
        try{while((a.Outcome=session.PollNativeSave952())==null&&wait.ElapsedMilliseconds<RetirementWaitMilliseconds)Thread.Sleep(1);}
        catch(Exception e)when(e is not OutOfMemoryException){a.Refusal=e.GetType().Name+": "+e.Message;}
        a.TotalMs=clock.Elapsed.TotalMilliseconds;a.Result=a.Outcome!=null&&a.Outcome.State is Store.State.Saved or Store.State.SavedUnverified?0:4;a.Picture=0;
        changed(a.Slot);Proved(a);Report(a);
    }
    private void Proved(Attempt a)
    {if(a.Result==0&&a.Picture==0&&!a.Black&&!userPresentation&&a.Outcome is{ThumbnailMissing:false,ThumbnailSha256:{Length:64} sha})PictureProved959?.Invoke(a.Slot,sha);}
}
}

namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession
{
    // Null outside the development saves of 956; then no pass is changed.
    internal Kamidori.Runtime.Sys4CanonicalSaveOwner956? SaveOwner956{get;private set;}
    internal void AttachNativeSaves956(Kamidori.Runtime.Sys4CanonicalSaveOwner956 owner)
    {
        if(SaveOwner956!=null)throw new InvalidOperationException("One save owner per session.");
        SaveOwner956=owner??throw new ArgumentNullException(nameof(owner));
    }
    internal void AbandonNativeSave956()=>AbandonNativeSave952();
}
}
