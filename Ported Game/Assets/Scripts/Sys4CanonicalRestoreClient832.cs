#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Selected guarded Workshop Mode restoration. Owns every physical private
// host until GameSession retirement succeeds; never replaces the Title caller.
internal sealed class Sys4CanonicalRestoreClient832 : IDisposable
{
    internal sealed class IncompleteRetirement : AggregateException
    {
        internal Sys4CanonicalRestoreClient832 Client {get;}
        internal IncompleteRetirement(Sys4CanonicalRestoreClient832 client,params Exception[] failures)
            :base("Private restored canonical ownership remains retained.",failures){Client=client;}
    }
    internal sealed class Retirement
    {
        private readonly Action session,sound,timing;
        internal bool Started{get;private set;}internal bool Complete{get;private set;}
        internal Exception? Failure{get;private set;}
        internal readonly List<string> Stages=new();
        internal Retirement(Action session,Action sound,Action timing)
        {this.session=session??throw new ArgumentNullException(nameof(session));this.sound=sound??throw new ArgumentNullException(nameof(sound));this.timing=timing??throw new ArgumentNullException(nameof(timing));}
        internal void RetainPriorFailure(Exception failure)
        {if(Started)throw new InvalidOperationException("Retirement already entered.");Started=true;Failure=failure??throw new ArgumentNullException(nameof(failure));}
        internal void Run()
        {
            if(Started)
            {
                if(Failure!=null)throw new InvalidOperationException("Private restored retirement previously failed;no retry.",Failure);
                if(!Complete)throw new InvalidOperationException("Private restored retirement is already running.");
                return;
            }
            Started=true;
            try{Stages.Add("session");session();Stages.Add("sound");sound();Stages.Add("timing");timing();Complete=true;}
            catch(Exception failure){Failure=failure;throw;}
        }
    }
    private static readonly List<Sys4CanonicalRestoreClient832> retainedFailures=new();
    private readonly System.Threading.Thread ownerThread834=System.Threading.Thread.CurrentThread;
    private Sys4CanonicalSession? session;
    private Sys4CanonicalSoundHost? sound;
    private Sys4NativeTimingHost? timing;
    internal GameSession Game{get;}
    internal Sys4NativeLoadPreparation733 Preparation834{get;}
    internal Sys4CanonicalSession Session=>session??throw new InvalidOperationException("Restored session unavailable.");
    internal Sys4CanonicalSoundHost Sound=>sound??throw new InvalidOperationException("Restored Sound unavailable.");
    internal Retirement Lifetime{get;}
    internal Sys4CanonicalRestoreProbe828.Result First{get;private set;}=null!;
    internal Sys4NativeInitializationResult718 Entry{get;private set;}
    internal int SourceInstructions{get;private set;}
    internal int ExpectedDays{get;private set;}
    internal Sys4CanonicalLoopMusicPreparation? TransitionMusic851{get;private set;}
    internal int RetainedTransitionSe851{get;private set;}
    internal IReadOnlyList<int> TransitionMusicIds851{get;private set;}=Array.Empty<int>();
    internal bool HandoffClaimed834{get;private set;}
    internal void RequireOwnerThread834()
    {if(!ReferenceEquals(ownerThread834,System.Threading.Thread.CurrentThread))throw new InvalidOperationException("Restored client belongs to another thread.");}
    internal void ClaimHandoff834()
    {RequireOwnerThread834();if(HandoffClaimed834)throw new InvalidOperationException("Restored client handover already claimed.");HandoffClaimed834=true;}
    private Sys4CanonicalRestoreClient832(Sys4NativeLoadPreparation733 preparation,int instructionBudget)
    {
        Preparation834=preparation;Game=Sys4CanonicalRestoreGame831.Create(preparation,instructionBudget);
        Lifetime=new Retirement(()=>session?.Dispose(),()=>sound?.Dispose(),()=>{
            if(timing==null)return;
            var completion=timing.RetireAsync();
            if(!completion.Wait(5000))throw new TimeoutException("Private restored Timing retirement deadline.");
            completion.GetAwaiter().GetResult();
        });
    }
    // On entry the sound factory promises a fresh, exclusively owned host.
    // A factory cleanup failure retains all dependencies;never blindly dispose
    // a partial device/stream owner or clock beneath an unretired session.
    internal static Sys4CanonicalRestoreClient832 Prepare(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,
        Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> createSound,Sys4CanonicalRuntimeFiles files,
        Sys4CanonicalFonts.CatalogInputs? catalog,Sys4PreparedNativeFontCatalog.Snapshot794? observedCatalog=null,Action<Sys4CanonicalSession>? beforeFirst834=null,bool prepareHostInput834=false,Action<Sys4CanonicalRestoreProbe828.Result>? observedFirst855=null,bool story897=false,Sys4CanonicalLoadCosts934? costs934=null,Action<Sys4Vm>? heldSave945=null,bool sceneSafety964=false)
    {
        if(preparation==null||caller==null||music==null||createSound==null||files==null)throw new ArgumentNullException();
        var r=new Sys4CanonicalRestoreClient832(preparation,100000);
        using var facts953=Sys4GdiFontFacts953.Begin(true); // 963: all installed fonts are checked beside the load's first stages
        using var stamps963=(preparation.GuardedVfs788 as Kamidori.Vfs.IReadOnlyVfsFileStamps953)?.KeepFileStamps953(); // one metadata read per file for the whole load
        using var sources972=preparation.ReadSourcesAhead972(); // 972: helpers read the script files while the first owners are made
        try
        {
            var vm=preparation.Candidate;
            // 965: the save says whether it was made inside a story. story897 only selects the diagnostic form with a black picture.
            bool story=preparation.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode;
            if(story897&&!story)throw new NotSupportedException("The guarded story diagnostic requires a save made inside a story.");
            if(!preparation.SavedMode834.HasValue||!preparation.SavedDays834.HasValue||
                !vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.RequireSaved(preparation)||
                !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=preparation.SavedDays834.Value||days<0||days>30)
                throw new NotSupportedException("Owned restoration requires its admitted saved mode/day state.");
            r.ExpectedDays=days;
            r.timing=new Sys4NativeTimingHost();
            if(!r.timing.Ready.Wait(5000))throw new TimeoutException("Private restored Timing readiness deadline.");
            var clock=r.timing.RecordRawData770(0,caller.Time);
            costs934?.Record("timing");
            r.sound=createSound()??throw new InvalidOperationException("Private Sound factory returned no owner.");
            costs934?.Record("sound");
            // 963: the callback starts the saved music. Its first buffers are decoded meanwhile; a live start that asks for anything else decodes for itself as before.
            if(vm.AudioState.NativeSavedMusicTrackKnown724)r.sound.Streams.PrepareAhead964(r.sound.Pcm.ResolveForPreparation(vm.AudioState.NativeSavedMusicIdentity785),r.sound.Bank,1);
            r.session=Sys4CanonicalSession.CreateNativeRestore788(preparation,caller,clock.Clock,r.sound,music,()=>r.Game.NativeInputOrdinal,
                catalog793:catalog,observedCatalog794:observedCatalog,prepareContinuation820:true,prepareHostInput834:prepareHostInput834,
                guardedStory907:story897,costs934:costs934);
            costs934?.Record("session-ready");
            var early972=r.StartTransitionMusic972(); // the codec workers begin before the source initializers run
            var prefix=preparation.RunAdmittedPrefix(r.sound,r.session.RestoreGraphics788!,64,4096);
            costs934?.Record("prefix");
            if(prefix.Stop!=Sys4NativeInitializationStop718.UnadmittedAudio||prefix.Opcode!=0xb7)
                throw new InvalidOperationException("Owned restoration lost its default B7 prefix guard.");
            var callback=story?vm.RunNativeRestoreCalls791(r.session,preparation,1024,4096):vm.RunNativeRestoreShared790(r.session,1024,4096);
            if(callback.Stop!=Sys4NativeInitializationStop718.ReturnBoundary||callback.Opcode!=2)
                throw new InvalidOperationException("Owned restoration callback did not return: source="+vm.NativeRestoreActiveSource857+
                    " stop="+callback.Stop+" opcode="+callback.Opcode.ToString("X")+" byte="+callback.ByteOffset+" executed="+callback.Executed);
            preparation.CompleteCallback788(vm.TimerState.RecordedClock!);
            costs934?.Record("callback");
            var entry=vm.RunNativeRestoreSequence806(r.session,preparation,1024,4096);int steps=entry.Executed;
            while(entry.Stop==Sys4NativeInitializationStop718.Budget&&steps<1000000)
            {entry=vm.RunNativeRestoreSequence806(r.session,preparation,1024,4096);steps+=entry.Executed;}
            if(entry.Stop!=Sys4NativeInitializationStop718.SequenceComplete806)
                throw new InvalidOperationException("Owned restoration source initialization stopped at "+vm.NativeRestoreActiveSource857+"/"+entry.ByteOffset+"/"+entry.Opcode+"/"+entry.Stop);
            r.Entry=entry;r.SourceInstructions=steps;
            costs934?.Record("source-init");
            vm.StageNativeRestoreCallers815(r.session);
            costs934?.Record("saved-callers");
            if(story897)r.session.PrepareNativeRestoreStory892(preparation);
            else if(story)r.session.PrepareNativeRestoreUserStory899(preparation);
            r.session.AttachNativeRestoreMovieFrame817(preparation,files);
            costs934?.Record("movies");
            // 970: a story save goes on with its next voice in the first frame. It is decoded while the fonts are prepared.
            r.session.VoiceAhead968=new Sys4CanonicalVoiceAhead968(r.session,r.sound);
            if(story&&vm.NativeSavedSource716(1) is {} voiced)r.session.VoiceAhead968.PrepareStory(voiced.Script,vm.NativeSavedInstructionByte716);
            // 963: the codec workers decode the first music buffers while the fonts are prepared; no VM step lies between.
            var music963=r.StartTransitionAudio963(early972);
            r.session.PrepareNativeRestoreFontRegion838();
            costs934?.Record("font-region");
            r.PrepareTransitionAudio851(music963);
            costs934?.Record("transition-audio");
            r.session.RestoredMusic964=new Sys4CanonicalRestoredMusic964(r.session,r.sound,r.TransitionMusicIds851);
            r.session.RestoredPictures964=Sys4CanonicalRestoredPictures964.Create(r.session);
            if(r.session.RestoreStoryGuard892==null)r.session.AttachRestoredStory964(preparation,sceneSafety964,story965=>{r.session.RestoredMusic964!.PrepareStory(story965);r.session.VoiceAhead968!.PrepareStory(story965,-1);});
            if(r.session.RestoreStoryGuard892==null)r.session.StoryAhead971=Sys4CanonicalStoryAhead971.Create(r.session);
            if(story&&!story897)
            {
                r.session.RestoredStory964!.AdmitSaved965(unchecked((int)preparation.StoryProfile907.Source.Id),vm.NativeSavedInstructionByte716);
                costs934?.Record("saved-story");
            }
            beforeFirst834?.Invoke(r.session);
            costs934?.Record("load-ui");
            r.First=Sys4CanonicalRestoreProbe828.FirstFrame(r.session,preparation,r.RetireResources,observedFirst855,heldSave945);
            costs934?.Record("first-frame");
            if(!vm.TryGetGlobalInteger(0,out int restoredMode)||restoredMode!=mode||
                !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int restoredDays)||restoredDays!=days)
                throw new InvalidOperationException("Owned restored first outcome changed the saved town/day witness.");
            r.session.AttachRestoredPlayback963();
            Sys4CanonicalRestoreGame831.Attach(r.Game,r.session,r.First);
            costs934?.Record("game-ready");
            return r;
        }
        catch(Sys4CanonicalSession.ConstructionCleanupFailure failure)
        {r.session=failure.PartialOwner;r.Lifetime.RetainPriorFailure(failure);retainedFailures.Add(r);throw new IncompleteRetirement(r,failure);}
        catch(Sys4CanonicalSoundHost.ConstructionCleanupFailure failure)
        {r.sound=failure.PartialOwner;r.Lifetime.RetainPriorFailure(failure);retainedFailures.Add(r);throw new IncompleteRetirement(r,failure);}
        catch(Exception setup)
        {
            try{r.Dispose();}catch(Exception cleanup){throw new IncompleteRetirement(r,setup,cleanup);}
            throw;
        }
    }
    private (Sys4CanonicalLoopMusicPreparation Loops,int[] Ids,List<System.Threading.Tasks.Task> Joins,int Track,int Mode) StartTransitionAudio963((Sys4CanonicalLoopMusicPreparation Loops,int[] Ids) early)
    {
        var s=Session;var host=Sound;
        int track=s.Core.Vm.AudioState.BgmSoundId,mode=host.Pcm.Mode40C;
        // 972: again, over the same coordinator: a copy that the restored music start has taken meanwhile is replaced, the others are the ones begun before.
        return (early.Loops,early.Ids,early.Loops.Start(early.Ids),track,mode);
    }
    private (Sys4CanonicalLoopMusicPreparation Loops,int[] Ids) StartTransitionMusic972()
    {
        var host=Sound;var ids=Sys4CanonicalTownTransition673.PlanTransitionMusic851(Session.Closure);
        // Same owned coordinator, candidate cache and setup deadline as the
        // canonical bootstrap. No live start, VM step, input or clock sample.
        var loops=new Sys4CanonicalLoopMusicPreparation(host.PrepareBattleMusicCandidate,host.Streams.IsPendingOrUnclaimed,60000);
        loops.Start(ids);return (loops,ids);
    }
    private void PrepareTransitionAudio851((Sys4CanonicalLoopMusicPreparation Loops,int[] Ids,List<System.Threading.Tasks.Task> Joins,int Track,int Mode) started)
    {
        var s=Session;var host=Sound;var vm=s.Core.Vm;var (loops,ids,joins,track,mode)=started;
        loops.JoinAll(joins);
        var retained=new HashSet<int>();
        foreach(var source in s.Closure.Values.Where(x=>x.LogicalId is "TOWN.BIN" or "ALLMAP.BIN"))
        foreach(var i in source.Script.Instructions)
            if(i.Opcode==0xB4&&i.ArgumentCount>=1&&i.Argument(0).Type==0&&retained.Add(unchecked((int)i.Argument(0).RawValue)))
                if(host.Catalog.RetainResource(unchecked((int)i.Argument(0).RawValue)))RetainedTransitionSe851++;
        if(vm.AudioState.BgmSoundId!=track||host.Pcm.Mode40C!=mode)
            throw new InvalidOperationException("Transition audio preparation changed live music state.");
        TransitionMusicIds851=Array.AsReadOnly(ids);TransitionMusic851=loops;
    }
    private void RetireResources()
    {try{Lifetime.Run();}catch{retainedFailures.Add(this);throw;}}
    public void Dispose(){if(Game.HasCanonicalSession)Game.EndCanonicalSession();else RetireResources();}
}
}
