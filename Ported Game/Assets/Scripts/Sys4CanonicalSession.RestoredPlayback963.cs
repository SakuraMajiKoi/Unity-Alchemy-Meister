#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Runtime;
namespace Kamidori.Scripting
{
// A load needs an empty movie backend for its first frame (817). The game that
// follows is ordinary play: the authored feedback, map and battle movies (0x236)
// need the same movie owner as in a session that began at the Title. Without it the
// first accepted Party action stopped the restored VM at FELLOW@F2C0.
// The modal 0x20F (opening, ending) stays unattached and is refused as before.
internal sealed partial class Sys4CanonicalSession
{
    private ISys4MovieRuntime? restoredPlayback963;
    private IReadOnlyList<Sys4BattleMovieCatalog.Source> feedbackMovies963=Array.Empty<Sys4BattleMovieCatalog.Source>();
    private readonly HashSet<int> feedbackStarted963=new HashSet<int>();private IReadOnlyList<int> feedbackAfterBattle964=Array.Empty<int>();private System.Threading.Tasks.Task? feedbackWork963;private bool fieldReached963;
    internal Exception? RestoredMovieFailure963{get;private set;}
    internal IReadOnlyList<Sys4BattleMovieCatalog.Source> FeedbackMovies963=>feedbackMovies963;
    internal bool FeedbackMoviesReady963=>feedbackStarted963.Count>=feedbackMovies963.Count&&feedbackWork963==null;
    private bool OwnsMovieRuntime963=>Core.Vm.MovieRuntime==null||ReferenceEquals(Core.Vm.MovieRuntime,restoredPlayback963);
    // Once, after the verified first frame and before the first gameplay pass.
    internal void AttachRestoredPlayback963()
    {
        if(restoredPlayback963!=null||!RestoreMovieFrameLive817||Core.Vm.FrameCount==0||restoreFirstFrame828==null||
            Movies!.Runtime.HasPendingHostWork||Movies.Runtime.CurrentPlaybackCount!=0||Movies.Runtime.LoadCount!=0)
            throw new InvalidOperationException("Restored movie playback requires the unused movie owner of a completed first frame.");
        if(Closure.ContainsKey(Sys4CanonicalFieldMovies.Field)&&Closure.ContainsKey(Sys4CanonicalFieldMovies.CdInit2))
            FieldMovies=Sys4CanonicalFieldMovies.Inspect(Closure);
        AdmitFirstUseMovies963(Movies);
        restoredPlayback963=Movies.AttachRestoredPlayback963(Core.Vm,seams.Vfs);
        if(Closure.TryGetValue(Sys4CanonicalMapImages.Btl,out var btl))AttachBattleMovies963(Movies,btl);
    }
    // A source that is not ready when its command arrives is waited for once (667). Only audited sources are admitted.
    private void AdmitFirstUseMovies963(Sys4CanonicalMovieStack movies)
    {
        feedbackMovies963=Sys4CanonicalAuthoredMovies963.Inspect(Closure);feedbackAfterBattle964=Sys4CanonicalAuthoredMovies963.AfterBattle(Closure);
        if(feedbackAfterBattle964.Count==2)movies.Runtime.RepeatedResource964=feedbackAfterBattle964[1]; // SHOWGROW
        var allowed=new HashSet<(int,int,int)>();
        foreach(var s in feedbackMovies963)allowed.Add((s.ResourceId,s.Width,s.Height));
        if(FieldMovies!=null)foreach(var s in FieldMovies.Sources)allowed.Add((s.ResourceId,s.Width,s.Height));
        movies.Runtime.DevelopmentLoadWaitMilliseconds=15000;
        movies.Runtime.DevelopmentWaitAllowed=(id,w,h)=>allowed.Contains((id,w,h));
    }
    internal Sys4CanonicalRestoredMusic964? RestoredMusic964{get;set;}
    internal Sys4CanonicalRestoredPictures964? RestoredPictures964{get;set;}
    internal Sys4CanonicalStoryAhead971? StoryAhead971{get;set;}
    // After a pass that started its authored sleep: the feedback movies one after another, the FIELD movies once FIELD runs.
    // A failure is kept and ends the early preparation; the command that needs the movie reports its own error.
    internal void AfterPass963(Sys4VmTrace trace)
    {
        RestoredMusic964?.AfterPass(trace);RestoredPictures964?.AfterPass();StoryAhead971?.AfterPass(trace);
        if(restoredPlayback963==null||RestoredMovieFailure963!=null||trace.StopOpcode!=0xC8||trace.FrameExecutedInstructionCount==0)return;
        if(trace.ActiveScriptName=="FIELD.BIN")fieldReached963=true;
        try
        {
            if(feedbackWork963!=null){if(!feedbackWork963.IsCompleted)return;feedbackWork963.GetAwaiter().GetResult();feedbackWork963=null;}
            if(feedbackStarted963.Count<feedbackMovies963.Count)
            {
                // In the Field a battle can end within seconds, so its two movies go first there.
                int next=-1;
                for(int i=0;i<feedbackMovies963.Count;i++)
                    if(!feedbackStarted963.Contains(i)&&(next<0||trace.ActiveScriptName=="FIELD.BIN"&&feedbackAfterBattle964.Contains(feedbackMovies963[i].ResourceId)&&!feedbackAfterBattle964.Contains(feedbackMovies963[next].ResourceId)))next=i;
                var source=feedbackMovies963[next];feedbackStarted963.Add(next);
                if(!Movies!.Runtime.HasPool(source))_=Movies.Runtime.PrepareSourcesAsync(new[]{source});
                feedbackWork963=Movies.Runtime.SourceReady(source);return;
            }
            if(fieldReached963)PumpFieldMoviePreparation();
        }
        catch(Exception failure){RestoredMovieFailure963=failure;feedbackWork963=null;}
    }
}
}
