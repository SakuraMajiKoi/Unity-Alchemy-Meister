using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class MovieEntryCoordinatorProof
{
    public static async Task<object> Run()
    {
        var checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException(message);}
        static bool Reject(Action action){try{action();return false;}catch(InvalidOperationException){return true;}}
        (Sys4RenderState R,Sys4MovieRecord O,Sys4MovieSurfaceBinding B) Prepare()
        {
            var r=new Sys4RenderState();r.CreateTexture(43,1,1,0);
            var b=r.BindMoviePixelSource(43,"entry-contract",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            return(r,r.MovieState.BindPreparedMovie(43,13419,true),b);
        }
        foreach(var hr in new[]{0,unchecked((int)0x80004005)})
        {
            var p=Prepare();var reply=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();var run=new TaskCompletionSource<int>();
            var cleanup=new TaskCompletionSource<object?>();var events=new List<string>();var writes=new List<int>();var calls=0;
            var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{Check(writes.Count==1,"Run before duration write");events.Add("Run");calls++;return run.Task;},()=>cleanup.Task);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>1,()=>{Check(life.PendingStart&&!p.O.IsPlaying,"Query before schedule");events.Add("query");return reply.Task;});
            var entry=new Sys4PreparedMovieEntry(life,q);
            Check(Reject(()=>entry.Begin(2,0))&&!life.PendingStart,"Entry without first picture accepted");
            Check(entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255}),"Ready picture rejected");
            Check(entry.Begin(2,10)&&entry.State==Sys4PreparedMovieEntry.Phase.QueryPending,"Begin rejected");
            Check(Reject(()=>entry.Begin(2,0)),"Repeated entry accepted");
            Check(!entry.AdvanceStart(100,true)&&life.StartMilliseconds==0&&calls==0,"Query pending advanced start clock");
            Check(!entry.TryCommitDuration(writes.Add)&&writes.Count==0,"Incomplete query wrote destination");
            var copy=new byte[4];Check(p.R.TryCopyMoviePixels(43,copy)&&copy.SequenceEqual(new byte[]{1,2,3,255})&&p.R.QuerySurfaceMovieStatus(43)==0,"Pending query lost ready pixels/status");
            reply.SetResult(new(0,.9970056));Check(writes.Count==0&&!p.O.IsPlaying,"Worker completion mutated host");
            Check(entry.TryCommitDuration(v=>{events.Add("destination");writes.Add(v);Check(!entry.TryCommitDuration(writes.Add),"Reentrant write accepted");}),"Completed query commit rejected");
            Check(entry.DurationMilliseconds==997&&entry.DurationWriteCount==1&&writes.SequenceEqual(new[]{997}),"Duration write differs");
            Check(!entry.TryCommitDuration(writes.Add),"Duration committed twice");
            Check(!entry.AdvanceStart(100,false)&&life.StartMilliseconds==0,"Ineligible host captured origin");
            Check(!entry.AdvanceStart(100,true)&&!entry.AdvanceStart(109,true)&&calls==0,"Authored delay ignored");
            Check(entry.AdvanceStart(110,true)&&calls==1&&life.Starting&&!p.O.IsPlaying,"Run submission committed playing");
            Check(events.SequenceEqual(new[]{"query","destination","Run"}),"Native entry-query-start order differs");
            Check(!entry.CompleteStart()&&life.RetainedFlags==null,"Incomplete Run acknowledged");
            run.SetResult(hr);Check(!p.O.IsPlaying,"Worker Run reply mutated host");
            Check(entry.CompleteStart()&&p.O.IsPlaying&&p.R.QuerySurfaceMovieStatus(43)==1&&life.CompletedRunHresult==hr,"Completed Run/HRESULT order differs");
            Check(!entry.CompleteStart(),"Run acknowledged twice");
            var retirement=entry.Retire(2);
            Check(entry.State==Sys4PreparedMovieEntry.Phase.Retired&&!life.IsCurrent&&!retirement.IsCompleted&&!entry.AdvanceStart(120,true),"Retirement waited to invalidate");
            cleanup.SetResult(null);await retirement;
        }
        foreach(var invalidation in new[]{"pass","owner","pixels","retire"})
        {
            var p=Prepare();long pass=1;var calls=0;var writes=0;var reply=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();
            var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{calls++;return Task.FromResult(0);},()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>pass,()=>reply.Task);var entry=new Sys4PreparedMovieEntry(life,q);
            entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);
            if(invalidation=="pass")pass++;
            if(invalidation=="owner")p.R.MovieState.BindPreparedMovie(43,13419,true);
            if(invalidation=="pixels")p.R.BindMoviePixelSource(43,"replacement",p.B.Key.PayloadSha256,13419);
            if(invalidation=="retire")await entry.Retire(2);
            reply.SetResult(new(0,1));
            Check(!entry.TryCommitDuration(_=>writes++)&&!entry.AdvanceStart(10,true)&&writes==0&&calls==0,"Stale entry published: "+invalidation);
            await entry.Retire(2);
        }
        foreach(var failure in new[]{"query-fault","query-cancel","writer","Run-fault","Run-cancel"})
        {
            var p=Prepare();var reply=new TaskCompletionSource<Sys4PreparedMovieQueries.Position>();var run=new TaskCompletionSource<int>();
            var calls=0;var writes=0;var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{calls++;return run.Task;},()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>1,()=>reply.Task);var entry=new Sys4PreparedMovieEntry(life,q);
            entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);
            if(failure=="query-fault")reply.SetException(new IOException("synthetic query fault"));
            else if(failure=="query-cancel")reply.SetCanceled();
            else reply.SetResult(new(0,1));
            var observed=false;
            try
            {
                entry.TryCommitDuration(_=>{if(failure=="writer")throw new IOException("synthetic writer fault");writes++;});
                if(failure.StartsWith("Run"))
                {
                    entry.AdvanceStart(10,true);
                    if(failure=="Run-fault")run.SetException(new IOException("synthetic Run fault"));else run.SetCanceled();
                    entry.CompleteStart();
                }
            }
            catch(Exception e)when(e is IOException or TaskCanceledException){observed=true;}
            Check(observed&&entry.State==Sys4PreparedMovieEntry.Phase.Faulted&&!p.O.IsPlaying&&!entry.AdvanceStart(11,true),"Failure invented successful entry: "+failure);
            Check(calls==(failure.StartsWith("Run")?1:0)&&writes==(failure.StartsWith("Run")?1:0),"Failure order differs: "+failure);
            await entry.Retire(0);
        }
        {
            var p=Prepare();long pass=1;var calls=0;
            var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{calls++;return Task.FromResult(0);},()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>pass,()=>Task.FromResult(new Sys4PreparedMovieQueries.Position(0,1)));
            var entry=new Sys4PreparedMovieEntry(life,q);entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);entry.TryCommitDuration(_=>{});
            pass++;q.Submit();q.TryConsume(out _,out _,out _); // New query must not rewrite entry's captured pass.
            Check(!entry.AdvanceStart(10,true)&&calls==0&&entry.State==Sys4PreparedMovieEntry.Phase.Invalidated,"Later query replaced entry pass guard");
            await entry.Retire(2);
            var other=Prepare();var wrong=new Sys4PreparedMovieLifecycle(other.R,other.O,other.B,()=>Task.FromResult(0),()=>Task.CompletedTask);
            var rejected=false;try{new Sys4PreparedMovieEntry(wrong,q);}catch(ArgumentException){rejected=true;}
            Check(rejected,"Foreign query lifecycle accepted");await wrong.Retire(0);
        }
        foreach(var replacement in new[]{false,true})
        {
            var p=Prepare();var calls=0;var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{calls++;return Task.FromResult(0);},()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>1,()=>Task.FromResult(new Sys4PreparedMovieQueries.Position(0,1)));
            var entry=new Sys4PreparedMovieEntry(life,q);entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);
            q.TryConsume(out _,out _,out _);if(replacement)q.Submit();
            Check(!entry.TryCommitDuration(_=>throw new Exception("Consumed foreign query"))&&!entry.AdvanceStart(1,true)&&calls==0,"Externally consumed/replaced query accepted");
            await entry.Retire(2);
        }
        {
            var p=Prepare();long pass=1;var run=new TaskCompletionSource<int>();
            var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>{pass++;return run.Task;},()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>pass,()=>Task.FromResult(new Sys4PreparedMovieQueries.Position(0,1)));
            var entry=new Sys4PreparedMovieEntry(life,q);entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);entry.TryCommitDuration(_=>{});
            Check(entry.AdvanceStart(1,true)&&pass==2&&!entry.AdvanceStart(2,true)&&entry.State==Sys4PreparedMovieEntry.Phase.Committed,"Run pass change invalidated acknowledgment polling");
            run.SetResult(0);Check(entry.CompleteStart()&&p.O.IsPlaying,"New Run pass rejected completed acknowledgment");
            await entry.Retire(2);
        }
        {
            var p=Prepare();var life=new Sys4PreparedMovieLifecycle(p.R,p.O,p.B,()=>Task.FromResult(0),()=>Task.CompletedTask);
            var q=new Sys4PreparedMovieQueries(p.R.MovieState,p.O,life,()=>1,()=>Task.FromResult(new Sys4PreparedMovieQueries.Position(0,1)));
            var entry=new Sys4PreparedMovieEntry(life,q);entry.PublishReadyFrame(p.B.Key,new byte[]{1,2,3,255});entry.Begin(2,0);
            Check(!entry.TryCommitDuration(_=>entry.Retire(2))&&entry.State==Sys4PreparedMovieEntry.Phase.Retired&&!entry.AdvanceStart(1,true),"Reentrant retirement overwritten by commit");
            await entry.Retire(2);
        }
        return new{status="PASS",checks,scope="prepared-entry-only:synthetic-queries-and-destination:not-VM-opcodes",order="schedule-query-destination-eligible-start-completed-ack",nativeFailureRecovery="not-claimed"};
    }
}
