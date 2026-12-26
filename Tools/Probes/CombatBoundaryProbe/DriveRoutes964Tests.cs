using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// The input routes of the 964 player runs in a restored original save, without
// Unity: the same fixture classes, one pass per step. Numbers and states only.
internal static class DriveRoutes964Tests
{
    // The player runs with a 1 ms host timer; without it one short sleep takes about 15 ms here and hides a press that is too short.
    [System.Runtime.InteropServices.DllImport("winmm.dll")]private static extern uint timeBeginPeriod(uint milliseconds);
    internal static void Run(string root,string output,string route)
    {
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        int slot=route=="wheel"?66:route=="lost"?24:route=="back"?32:5;timeBeginPeriod(1);
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Drive"+slot),slot,(client,mode)=>
        {
            var s=client.Session;var vm=s.Core.Vm;var input=Sys4InputSnapshot.AvailableIdle;var clock=System.Diagnostics.Stopwatch.StartNew();int passes=0;int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
            GameTickResult Pass()
            {
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:s.RestoreInputBridge834!.Observe(input));passes++;
                if(tick.Status==GameTickStatus.Advanced&&!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                if(tick.Trace.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace))Thread.Sleep(1);return tick;
            }
            Sys4VmTrace Go(string what,double seconds=150)
            {
                if(clock.Elapsed.TotalSeconds>seconds)throw new TimeoutException("Drive964 "+what);var tick=Pass();
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("Drive964 "+what+" stopped "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X")+"/"+tick.Trace.StopLabel);return tick.Trace;
            }
            void Ready(){while(!Sys4CanonicalRestoreModes837.Ready(mode,Go("first idle place"))){}}
            void Stage(Sys4InputSnapshot value)=>input=value;
            if(route=="wheel")
            {
                // The message log by the wheel, as the player test of 966 opens it: the driver gives a turn to one pass only.
                var log=new CanonicalStoryWheel966(s);int turns=0;
                while(!log.Completed){input=log.Once();if(input.WheelDelta!=0)turns++;log.Step(Go("message log at "+log.OpenMs,40));}
                if(turns!=1||vm.NativeRestoreFaulted817)throw new InvalidDataException("Drive964 wheel turns "+turns);
                Console.WriteLine("WHEEL openMs="+log.OpenMs.ToString("F0")+" passes="+passes+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));return;
            }
            Ready();
            if(route=="back")
            {
                // A right click leaves the Workshop (STUDIO.BIN label BB5): once after the load of the original Workshop save, then after ordinary entries.
                for(int n=0;n<8;n++)
                {
                    if(n>0){using var again=new CanonicalTravel964(s,Stage,false);while(!again.Completed)again.Step(Go("again"));}
                    if(G(0)!=Sys4CanonicalRestoreModes837.Workshop871)throw new InvalidDataException("Drive964 is not in the Workshop");
                    var one=new CanonicalPress964(Stage);bool pressed=false;clock.Restart();
                    while(true)
                    {
                        var t=Go("back");if(!CanonicalPress964.Deciding(t)||!one.Settled(t))continue;
                        if(!pressed){pressed=true;one.Start(true);continue;}
                        if(t.ActiveScriptName!="TOWN.BIN"||G(0)!=Sys4CanonicalRestoreModes837.Town)throw new InvalidDataException("Drive964 right click "+n+" stayed in "+t.ActiveScriptName);
                        break;
                    }
                }
                Console.WriteLine("BACK 8 of 8 right clicks return to the Town");return;
            }
            if(route=="lost")
            {
                using(var page=new CanonicalFieldPage964(s,Stage)){while(!page.Completed)page.Step(Go("page"));Console.WriteLine("PAGE openMs="+page.OpenMs.ToString("F0")+" passes="+passes);}
                Ready();using var lost=new CanonicalLostMap964(s,Stage);
                while(true)
                {
                    if(clock.Elapsed.TotalSeconds>150)throw new TimeoutException("Drive964 lost: reached="+lost.Reached);
                    var tick=Pass();if(tick.Status==GameTickStatus.Advanced){lost.Step(tick.Trace);continue;}
                    if(!lost.Reached||!vm.EngineResetRequested||tick.Trace.StopLabel!="native-engine-reset")throw new InvalidDataException("Drive964 lost map stopped elsewhere: "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopLabel);
                    Console.WriteLine("LOST messages="+lost.Messages+" passes="+passes+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));return;
                }
            }
            var event971=route.StartsWith("story971:",StringComparison.Ordinal)?new CanonicalStoryEvent971(route[9..]):null;bool story=route=="story"||event971!=null;using var travel=new CanonicalTravel964(s,Stage,story,event971);while(!travel.Completed)travel.Step(Go(route));
            Console.WriteLine("TRAVEL "+route+" mode="+G(0)+" day="+G(Sys4CanonicalRestoreAction829.ElapsedDays)+" stories="+string.Join(",",s.RestoredStory964!.Admitted)+" messages="+travel.Messages+" presses="+travel.Presses+" passes="+travel.Passes+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));
            if(event971!=null)Console.WriteLine("EVENT971 called="+event971.Called+" wraps="+event971.Wraps+" stepsBehindUnits="+event971.StepsBehindUnits+" firstWrap="+event971.FirstWrap+" fontSize="+event971.FirstSize);
            if(G(0)!=(story&&event971==null?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalRestoreModes837.Workshop871)||vm.NativeRestoreFaulted817)throw new InvalidDataException("Drive964 ended in another place");
        });
        Console.WriteLine("PASS964_DRIVE_ROUTE "+route);
    }
}
