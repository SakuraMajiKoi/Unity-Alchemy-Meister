using Kamidori.Scripting;
using Kamidori.Runtime;

internal static class MovieManagerPassTests
{
    internal static async Task RunAsync(string output)
    {
        var renderer=new Sys4RenderState();var completions=new Dictionary<int,TaskCompletionSource<int>>();
        var entered=new Dictionary<int,TaskCompletionSource<bool>>();var owners=new List<Sys4PreparedMovieLifecycle>();
        foreach(var slot in new[]{43,44,46})
        {
            var captured=slot;renderer.CreateTexture(slot,1,1,0);
            var binding=renderer.BindMoviePixelSource(slot,"async-pass",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            var record=renderer.MovieState.BindPreparedMovie(slot,13419,true);
            completions[slot]=new(TaskCreationOptions.RunContinuationsAsynchronously);
            entered[slot]=new(TaskCreationOptions.RunContinuationsAsynchronously);
            var life=new Sys4PreparedMovieLifecycle(renderer,record,binding,
                ()=>{entered[captured].SetResult(true);return completions[captured].Task;},()=>Task.CompletedTask);
            life.Schedule(0,0);owners.Add(life);
        }
        var pass=Sys4PreparedMovieManagerPass.ExecuteAsync(owners,100,true);
        if(!entered[43].Task.IsCompleted||entered[44].Task.IsCompleted||pass.IsCompleted)
            throw new InvalidOperationException("Async pass did not stop at first incomplete Run.");
        foreach(var slot in new[]{43,44,46})
        {
            await entered[slot].Task.WaitAsync(TimeSpan.FromSeconds(5));
            if(renderer.MovieState.Movies.Values.Any(o=>o.IsPlaying))
                throw new InvalidOperationException("Background pass published canonical playing state.");
            completions[slot].SetResult(0);
        }
        if(await pass.WaitAsync(TimeSpan.FromSeconds(5))!=3||owners.Any(o=>o.StartMilliseconds!=100||!o.Starting))
            throw new InvalidOperationException("Async pass lost captured clock/completed submission.");
        foreach(var owner in owners)owner.CompleteStart();
        if(renderer.MovieState.Movies.Values.Any(o=>!o.IsPlaying)||owners.Any(o=>o.Starting))
            throw new InvalidOperationException("Host failed to publish whole completed pass.");
        File.WriteAllText(Path.Combine(output,"movie-async-pass.txt"),"PASS: serial native submissions without display-frame gaps; fixed clock; host-only playing publication.\n");
    }
    internal static void Run(string output)
    {
        var cases=0;
        void Check(bool value,string message) { cases++; if(!value)throw new InvalidOperationException(message); }
        var renderer=new Sys4RenderState();
        var calls=new List<int>();
        var completions=new Dictionary<int,TaskCompletionSource<int>>();
        Sys4PreparedMovieLifecycle Owner(int slot,int delay)
        {
            renderer.CreateTexture(slot,1,1,0);
            var binding=renderer.BindMoviePixelSource(slot,"ordered-test",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            var owner=renderer.MovieState.BindPreparedMovie(slot,13419,true);
            var completion=new TaskCompletionSource<int>();completions.Add(slot,completion);
            var lifecycle=new Sys4PreparedMovieLifecycle(renderer,owner,binding,
                ()=>{calls.Add(slot);return completion.Task;},()=>Task.CompletedTask);
            lifecycle.Schedule(0,delay);return lifecycle;
        }
        var owners=new[]{Owner(43,0),Owner(44,0),Owner(46,100)};
        var manager=new Sys4PreparedMovieManagerPass();var submitted=0;
        Check(!manager.Advance(owners,100,true,()=>submitted++)&&calls.SequenceEqual(new[]{43}),"Later slot started before earlier Run acknowledgment.");
        Check(owners[1].StartMilliseconds==0&&owners[2].StartMilliseconds==0,"Later slot clock initialized before manager reached it.");
        completions[43].SetResult(0);
        Check(!manager.Advance(owners,180,false,()=>submitted++)&&calls.SequenceEqual(new[]{43,44}),"Resumed traversal lost original eligibility/order.");
        Check(owners[1].StartMilliseconds==100,"Resumed traversal replaced captured native pass clock.");
        completions[44].SetResult(0);
        Check(manager.Advance(owners,190,false,()=>submitted++)&&owners[2].StartMilliseconds==100,"Delayed slot did not inherit original manager clock.");
        Check(manager.Advance(owners,199,true,()=>submitted++)&&calls.Count==2,"Delayed owner started early.");
        Check(!manager.Advance(owners,200,true,()=>submitted++)&&calls.SequenceEqual(new[]{43,44,46}),"Delayed owner did not start at unsigned deadline.");
        completions[46].SetResult(0);
        Check(manager.Advance(owners,220,true,()=>submitted++)&&submitted==3,"Completed Run resubmitted.");
        Check(CombatHostClock.RemainingMilliseconds(16,100,116)==0,"16 ms sleep counted as 1 ms.");
        Check(CombatHostClock.RemainingMilliseconds(32,100,116)==16,"Authored sleep budget lost.");
        Check(CombatHostClock.RemainingMilliseconds(16,100,100)==15,"Zero-duration continuation failed to progress bounded budget.");
        File.WriteAllText(Path.Combine(output,"movie-manager-pass.txt"),$"PASS\ncases={cases}\n");
    }
}
