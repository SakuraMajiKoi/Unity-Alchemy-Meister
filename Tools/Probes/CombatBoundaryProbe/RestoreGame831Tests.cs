using System.Reflection;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreGame831Tests
{
    internal static void Run(GameSession game,Sys4CanonicalSession session,Sys4CanonicalRestoreProbe828.Result first,string output,bool alreadyAttached832=false)
    {
        int checks=0;void Check(bool c,string why){checks++;if(!c)throw new InvalidDataException("RestoreGame831: "+why);}
        void Refuse(Action a,string why){bool no=false;try{a();}catch(InvalidOperationException){no=true;}Check(no,why);}
        try
        {
            if(!alreadyAttached832)Sys4CanonicalRestoreGame831.Attach(game,session,first);
            Check(ReferenceEquals(game.ActiveVm,session.Core.Vm)&&game.HasCanonicalSession&&game.CanonicalInteractiveLifetime,"same restored VM in fresh canonical GameSession");
            Refuse(()=>Sys4CanonicalRestoreGame831.Attach(game,session,first),"duplicate join rejected");
            Refuse(game.ValidateNativeSavePolicy,"restored GameSession cannot save");
            Refuse(()=>session.Core.Vm.StepFrame(),"public VM candidate guard remains");
            // Force an actual authored instruction-budget continuation through
            // this genuine restored graph. Diagnostic budget,not native timing.
            game.InstructionLimitPerFrame=1;bool budgetSeen=false;int polls=0,budgetFrames832=0;double maxBudgetMs832=0;
            var budgetSamples832=new List<object>();var timer=System.Diagnostics.Stopwatch.StartNew();
            do
            {
                var frameWatch832=System.Diagnostics.Stopwatch.StartNew();bool pending=game.CanonicalWorkPending;int ordinal=game.NativeInputOrdinal;
                var tick=game.Tick(new Sys4InputSnapshot(true,false,false,false,0,0));polls++;
                Check(tick.Status==GameTickStatus.Advanced&&game.NativeInputOrdinal==ordinal+(pending?0:1),"Tick input epoch and status");
                if(game.CanonicalWorkPending)
                {
                    if(!budgetSeen)Refuse(()=>game.PresentCanonicalFrame(),"partial instruction pass cannot publish");
                    budgetSeen=true;
                }
                else
                {
                    var frame832=game.PresentCanonicalFrame();
                    if(frame832.HasValue)
                    {
                        double ms=frameWatch832.Elapsed.TotalMilliseconds;budgetFrames832++;maxBudgetMs832=Math.Max(maxBudgetMs832,ms);
                        if(budgetFrames832<=64||ms>16.67||budgetSeen)
                            budgetSamples832.Add(new{poll=polls,ms,source=tick.Trace.ActiveScriptName,tick.Trace.StopOpcode,tick.Trace.StopByteOffset,complete=true});
                    }
                }
                if(timer.Elapsed.TotalSeconds>10)throw new TimeoutException("RestoreGame831 budget probe deadline");
            }while(!budgetSeen||game.CanonicalWorkPending);
            Check(budgetSeen&&game.CanonicalContinuationCount>0,"genuine graph exercised ordinary budget continuation");
            game.InstructionLimitPerFrame=100000;
            RestoreAction829Tests.Run(session,first,output,game);
            Check(session.Core.Vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)&&days==1,"ordinary GameSession day outcome");
            Check(game.RecordedInputs.Count==0&&game.NativeInputOrdinal>0,"development history detached but ordinary input ordinal live");
            // Read only the existing recorder's numeric last observation index;
            // no synthetic journal mutation or new runtime diagnostic service.
            int last=(int)typeof(WorkspaceHostClockJournal.Clock).GetField("lastInput",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(session.Clock!)!;
            Check(last>0&&last==game.NativeInputOrdinal,"raw clock/input/audio recorder observes this GameSession epoch");
            int ordinalEnd=game.NativeInputOrdinal,continuations=game.CanonicalContinuationCount;
            game.EndCanonicalSession();game.EndCanonicalSession();
            Check(!game.HasCanonicalSession&&game.ActiveVm==null,"same owner retires through ordinary GameSession exactly once");
            File.WriteAllText(Path.Combine(output,"restore-game831.json"),JsonSerializer.Serialize(new{status="PASS_PRIVATE_RESTORED_GAMESESSION_CONTINUATION",checks,polls,ordinalEnd,continuations,lastRecordedInput=last,
                budgetFrames832,maxBudgetMs832,budgetSamples832,
                scope="Genuine Town05/synthetic caller;fresh GameSession bound before clock/input/audio construction,same private owner joined;normal Tick/input ordinal/budget/Present,ordinary day+settledframe,save/publicguard refusal,GameSession retirement. No activeTitle replacement/normalUnityUpdate/native/persistence/2s/33ms acceptance."},new JsonSerializerOptions{WriteIndented=true}));
            Console.WriteLine("PASS831 restored private canonical owner continues through ordinary GameSession Tick/input/budget/Present and retirement; activeTitle adoption separate.");
        }
        finally{if(game.HasCanonicalSession)game.EndCanonicalSession();}
    }
}
