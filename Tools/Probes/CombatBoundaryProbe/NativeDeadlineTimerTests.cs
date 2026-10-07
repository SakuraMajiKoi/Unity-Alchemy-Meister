using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeDeadlineTimerTests
{
    public static void Run(string output)
    {
        var checks=0;
        void Check(bool condition,string name)
        {checks++;if(!condition)throw new InvalidOperationException("Native deadline timer: "+name);}
        // Independent first-deadline oracle uses mathematical differences,
        // with uint wrap at the clock boundary. No real sleeps or OS input.
        foreach(var origin in new[]{0u,1u,uint.MaxValue-3,uint.MaxValue-31})
        for(var duration=1;duration<=64;duration++)
        for(var elapsed=0;elapsed<=duration*3+8;elapsed++)
        {
            var now=unchecked(origin+(uint)elapsed);
            var timer=new Sys4NativeDeadlineTimer();timer.Start(origin,duration);
            var periodic=timer.PollPeriodic(now);
            var quotient=elapsed/duration;
            Check(periodic==(elapsed>duration?quotient-1:-1),"periodic boundary/wrap");
            Check(timer.Elapsed==elapsed&&timer.NextTick==(elapsed>duration?quotient+1:1),"periodic state");
            timer.Start(origin,duration);
            var remaining=(long)duration-elapsed;
            var tail=0u;var calls=0;
            var completion=timer.PollCompletion(now,ms=>
            {
                Check(timer.NextTick==1&&timer.Elapsed==elapsed,"tail precedes completion");
                calls++;tail=ms;
            });
            var expectedElapsed=remaining is >0 and <5?duration:elapsed;
            var expectedQuotient=expectedElapsed/duration;
            Check(completion==(remaining<5?expectedQuotient-1:-1),"completion result");
            Check(calls==(remaining is >0 and <5?1:0)&&tail==(remaining is >0 and <5?(uint)remaining:0),"exact authored tail");
            Check(timer.Elapsed==expectedElapsed&&timer.NextTick==(remaining<5?expectedQuotient+1:1),"completion state");
        }
        var repeated=new Sys4NativeDeadlineTimer();repeated.Start(uint.MaxValue-10,16);
        Check(repeated.PollPeriodic(5)==-1&&repeated.NextTick==1,"periodic equality");
        Check(repeated.PollPeriodic(6)==0&&repeated.NextTick==2&&repeated.Lateness==1,"periodic first crossing");
        Check(repeated.PollPeriodic(70)==3&&repeated.NextTick==6&&repeated.Lateness==49,"skipped periods");
        repeated.Disabled=true;var priorElapsed=repeated.Elapsed;var priorTick=repeated.NextTick;
        Check(repeated.PollPeriodic(100)==-1&&repeated.Elapsed==priorElapsed,"disabled periodic stable");
        Check(repeated.PollCompletion(100,_=>throw new Exception("disabled sleep"))==-1&&repeated.NextTick==priorTick,"disabled completion stable");
        repeated.Disabled=false;repeated.SetDuration(0);
        Check(repeated.Duration==1&&repeated.NextTick==priorTick,"zero duration change keeps tick");
        repeated.Restart(99);
        Check(repeated.Origin==99&&repeated.NextTick==1&&repeated.Duration==1,"restart retains duration");
        foreach(var duration in new[]{-1,-16,int.MinValue})
        {
            repeated.Start(0,duration);priorElapsed=repeated.Elapsed;
            Check(repeated.PollPeriodic(1)==-1&&repeated.Elapsed==priorElapsed,"nonpositive periodic disabled");
        }
        // Signed32 remaining wrap: this is deliberately not ulong deadline math.
        repeated.Start(0,16);
        Check(repeated.PollCompletion(0x80000020,_=>throw new Exception("wrapped pending sleep"))==-1&&
            repeated.Elapsed==unchecked((int)0x80000020),"signed wrapped completion pending");
        repeated.Start(0,-16);
        Check(repeated.PollCompletion(0,_=>throw new Exception("negative deadline sleep"))==-1&&
            repeated.NextTick==1,"negative completion quotient is native -1 sentinel");
        File.WriteAllText(Path.Combine(output,"native-deadline-timer-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,realSleeps=0,clockBits=32,productionAttached=false,
            evidence="NativeWaitPump/NativeWaitDeadline/NativeWaitCompletion/NativeC8Wait",
            legacyPolicy="unchanged"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
