using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeMovieManagerPendingTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native movie manager pending: "+name);}
        static (Sys4MovieRecord Owner,Sys4PreparedMovieLifecycle Life) Make(int slot,Func<Task<int>> run)
        {
            var render=new Sys4RenderState();render.CreateTexture(slot,1,1,0);
            var binding=render.BindMoviePixelSource(slot,"manager-pending",Sys4NativeMovieBridgeProbe.KnownOrdinaryFixtureSha256,13419);
            var owner=render.MovieState.BindPreparedMovie(slot,13419,true);
            return(owner,new Sys4PreparedMovieLifecycle(render,owner,binding,run,()=>Task.CompletedTask));
        }
        foreach(var eligible in new[]{false,true})
        foreach(var flag in new[]{0,2,4,6,8,int.MinValue+4,int.MaxValue})
        foreach(var eofPending in new[]{false,true})
        {
            var run=new TaskCompletionSource<int>();var (owner,life)=Make(43,()=>run.Task);
            life.Schedule(flag&~1,0);var manager=new Sys4NativeMovieWaitManagerPass();
            var owners=new[]{life};var calls=new List<string>();var eofReady=!eofPending;
            bool Eof(Sys4PreparedMovieLifecycle current)
            {
                calls.Add("position");if(!eofReady)return false;
                // Sample must survive this same-pass source retirement.
                current.Retire(0).GetAwaiter().GetResult();return true;
            }
            void Submitted(Sys4PreparedMovieLifecycle current)=>calls.Add("Run");
            var done=manager.Advance(owners,1000,eligible,Submitted,Eof);
            if(eligible)
            {
                Check(!done&&calls.SequenceEqual(new[]{"Run"}),"outstanding Run precedes flag sample and EOF query");
                var rejected=false;try{manager.QueryCachedGraphicsWaitPending();}catch(InvalidOperationException){rejected=true;}
                Check(rejected,"partial pass cannot publish graphics-wait cache");
                run.SetResult(0);
                Check(!owner.IsPlaying,"background Run acknowledgment cannot publish native owner");
                done=manager.Advance(owners,9999,!eligible,Submitted,Eof);
                Check(owner.NativeRetainedFlags440==(flag&~1),"captured pass eligibility/clock survive continuation");
            }
            if(eofPending)
            {
                Check(!done&&manager.Active&&life.IsCurrent,"pending position retains current sampled slot");
                // A later owner flag mutation cannot revise local768 already sampled.
                owner.NativeRetainedFlags440=0;owner.NativeScheduledFlags430=0;
                eofReady=true;done=manager.Advance(owners,20000,false,Submitted,Eof);
            }
            Check(done&&!manager.Active&&!life.IsCurrent,"whole pass finishes after EOF ownership retirement");
            Check(manager.QueryCachedGraphicsWaitPending()==((flag&4)!=0),"completed pass keeps pre-EOF sampled effect predicate");
            Check(manager.Advance(owners,30000,false,Submitted,Eof)&&!manager.QueryCachedGraphicsWaitPending(),
                "next manager pass clears cached pending after source retirement");
        }
        var submittedOrder=new List<int>();var positionOrder=new List<int>();
        var records=new[]{0,43,999}.Select(slot=>Make(slot,()=>Task.FromResult(0))).ToArray();
        foreach(var pair in records)pair.Life.Schedule(pair.Owner.SurfaceId==43?4:0,50);
        var bank=records.Select(pair=>pair.Life).ToArray();var traversal=new Sys4NativeMovieWaitManagerPass();
        Check(traversal.Advance(bank,1000,true,life=>submittedOrder.Add(life.SurfaceId),life=>{positionOrder.Add(life.SurfaceId);return true;}),
            "delayed Run still samples scheduled pending flags");
        Check(submittedOrder.Count==0&&positionOrder.SequenceEqual(new[]{0,43,999})&&traversal.QueryCachedGraphicsWaitPending(),
            "ascending slots sampled before scheduled delay expires");
        positionOrder.Clear();
        Check(traversal.Advance(bank,1050,true,life=>submittedOrder.Add(life.SurfaceId),life=>{positionOrder.Add(life.SurfaceId);return true;})&&
            submittedOrder.SequenceEqual(new[]{0,43,999})&&positionOrder.SequenceEqual(submittedOrder),"Run and fresh positions preserve native slot order");
        foreach(var bad in new[]{new[]{bank[1],bank[0]},new[]{bank[0],bank[0]}})
        {
            var rejected=false;try{new Sys4NativeMovieWaitManagerPass().Advance(bad,0,true,_=>{},_=>true);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"unordered or duplicate source slots rejected before pass");
        }
        var empty=new Sys4NativeMovieWaitManagerPass();
        Check(empty.Advance(Array.Empty<Sys4PreparedMovieLifecycle>(),0,false,_=>{},_=>true)&&!empty.QueryCachedGraphicsWaitPending(),
            "empty native movie bank publishes zero pending");
        File.WriteAllText(Path.Combine(output,"native-movie-manager-pending-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,scope="00411A40 ascending movie pass; captured clock/eligibility, Run barriers, pre-EOF flag sample, whole-pass pending cache",
            remaining="physical fresh position/EOF and effect completion binding, ordered save journal, atomic session activation and rendered native comparison"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
