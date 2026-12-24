#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// The added player tests of milestone 964, only with --canonical-drive964=<route>
// and the guarded startup test. workshop and story extend the save test (956).
// This driver has the other two:
// stop: one synthetic fault inside a pass of the restored Town. The session must
//       close, show its notice once and write nothing (Sys4CanonicalStopTest964).
// lost: a restored FIELD, its Party page, a lost map, the scenario of the lost
//       game, opcode 009, the new Title, the same load again and the page again.
// Input only, except the fault and the state that CanonicalLostMap964 names.
internal sealed class Sys4CanonicalDrive964:ISys4CanonicalRestoreDriver932
{
    internal enum Route{None,Workshop,Story,Stop,Lost}
    internal const string Flag="--canonical-drive964=",Fault="Synthetic fault 964.";
    private const int FirstUpdates=60,LoadsOfLost=2,DeadlineSeconds=200; // Bound of a broken route, not a native time.
    internal static Route Read(string[] args)
    {
        var route=Route.None;
        foreach(string arg in args)
        {
            if(!arg.StartsWith(Flag,StringComparison.Ordinal))continue;
            var value=arg.Substring(Flag.Length) switch{"workshop"=>Route.Workshop,"story"=>Route.Story,"stop"=>Route.Stop,"lost"=>Route.Lost,_=>Route.None};
            if(value==Route.None||route!=Route.None||Array.IndexOf(args,"--canonical-title-restore836-startup-test")<0||Array.IndexOf(args,"--canonical-diagnostic-quiet")<0)throw new ArgumentException("Drive964 needs one known route and the guarded startup test: "+arg);
            route=value;
        }
        return route;
    }
    private static int loads;private static long reset;
    private readonly Route route;private readonly string report;private readonly System.Diagnostics.Stopwatch clock=new System.Diagnostics.Stopwatch();
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;private Sys4CanonicalRestoreUnity834? candidate;private Sys4CanonicalUnityActivation? activation;
    private Sys4CanonicalDriveFrames964? frames;private CanonicalFieldPage964? page;private CanonicalLostMap964? lost;private int stage,idle;
    internal Sys4CanonicalDrive964(Route route,string report)
    {
        if(route is not (Route.Stop or Route.Lost)||report.Length==0)throw new ArgumentException("Drive964 needs its own route and a report directory.");
        this.route=route;this.report=report;
    }
    private Sys4CanonicalSession Session=>candidate!.Outcome.Client.Session;
    public Sys4InputSnapshot Capture()=>input;
    public void Bind(Sys4CanonicalRestoreUnity834 value)
    {
        int mode=value.Outcome.Client.Preparation834.SavedMode834??-1;if(mode!=(route==Route.Stop?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalRestoreModes837.Field855))throw new InvalidOperationException("Drive964 "+route+" does not start in mode "+mode+".");
        candidate=value;loads++;
    }
    public void Committed(Sys4CanonicalUnityActivation owner){activation=owner;clock.Restart();}
    public void Stopped(GameTickResult tick)
    {
        if(stage==3&&lost!.Reached&&Sys4CanonicalFieldDevelopment.Restart956(tick,Session.Core.Vm,true))
        {
            frames!.Finish();UnityEngine.Debug.Log("CANONICAL_DRIVE964_LOST scenario="+CanonicalLostMap964.Scenario+" messages="+lost.Messages+" engineReset=True");
            reset=System.Diagnostics.Stopwatch.GetTimestamp();stage=9;input=Sys4InputSnapshot.AvailableIdle;return;
        }
        throw new InvalidOperationException("The 964 test session stopped: "+tick.Status+"/"+tick.Trace.StopLabel+" at "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X")+" stage="+stage);
    }
    public void Updated(Sys4CanonicalUnityView view)
    {
        if(stage==9)return;
        if(candidate==null||activation==null)throw new InvalidOperationException("The 964 test lost its session.");
        var vm=Session.Core.Vm;
        if(stage==8&&view.LastUpdateFailed) // The view already has the fault; this observer must not add another one.
        {
            stage=9;UnityEngine.Debug.Log("CANONICAL_DRIVE964_FAULT sessionStopped="+vm.Stopped964+" viewRunning="+view.IsRunning+" noticeOpen="+Sys4SessionStopView964.IsOpen);return;
        }
        if(view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("The 964 test lost its Update at stage "+stage+".");
        if(clock.Elapsed.TotalSeconds>DeadlineSeconds)throw new TimeoutException("Drive964 deadline at stage "+stage+".");
        var t=view.LastTick.Value.Trace;frames??=new Sys4CanonicalDriveFrames964(report,"after-load");frames.Observe(view,vm,t);
        if(stage==0)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(candidate.Outcome.Client.Preparation834,t))return;
            Times(loads);Session.Clock!.StopRecordingForDevelopmentLive();stage=1;return;
        }
        if(stage==1)
        {
            if(++idle<FirstUpdates||!Sys4CanonicalRestoreModes837.Ready(candidate.Outcome.Client.Preparation834,t))return;
            frames.Finish();if(route==Route.Stop){stage=8;Sys4CanonicalStopTest964.Arm(report,vm);return;}
            frames=new Sys4CanonicalDriveFrames964(report,"menu-text");page=new CanonicalFieldPage964(Session,snapshot=>input=snapshot);stage=2;return;
        }
        if(stage==2)
        {
            page!.Step(t);if(!page.Completed||!Sys4CanonicalRestoreModes837.Ready(candidate.Outcome.Client.Preparation834,t))return;
            frames.Finish();UnityEngine.Debug.Log("CANONICAL_DRIVE964_PAGE load="+loads+" clickToControllableMs="+Ms(page.OpenMs));
            if(loads==LoadsOfLost){stage=9;End();return;}
            frames=new Sys4CanonicalDriveFrames964(report,"lost-map");lost=new CanonicalLostMap964(Session,snapshot=>input=snapshot);stage=3;return;
        }
        if(stage==3)lost!.Step(t);
    }
    // From the engine's own start and from the start of the process; a double click on the start file adds its own checks. After 009: from the reset.
    internal static void Times(int number)
    {
        double ready=CanonicalInputTimes963.Since(CanonicalInputTimes963.TitleReady),engine=UnityEngine.Time.realtimeSinceStartupAsDouble*1000-ready,process=-1;
        try{process=(DateTime.Now-System.Diagnostics.Process.GetCurrentProcess().StartTime).TotalMilliseconds-ready;}catch(Exception e)when(e is NotSupportedException or InvalidOperationException or System.ComponentModel.Win32Exception){}
        UnityEngine.Debug.Log("CANONICAL_DRIVE964_LOAD number="+number+" processStartToTitleMs="+Ms(process)+" engineStartToTitleMs="+Ms(engine)+" resetToTitleMs="+Ms(reset==0?0:(CanonicalInputTimes963.LastTitle-reset)*1000.0/System.Diagnostics.Stopwatch.Frequency)+
            " clickToControllableMs="+Ms(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress)));
    }
    internal static string Ms(double value)=>value.ToString("F1",CultureInfo.InvariantCulture);
    private void End()
    {
        var c=candidate!.Outcome.Client;Dispose();activation!.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("The 964 test session did not retire.");
        UnityEngine.Debug.Log("CANONICAL_DRIVE964_COMPLETE loads="+loads+" retired=True");UnityEngine.Application.Quit(0);
    }
    public void Dispose(){frames?.Dispose();page?.Dispose();lost?.Dispose();}
}
// The measured frames of one part of a test: a journal, every slow frame up to a bound, and one line at the end. Not a timing acceptance.
internal sealed class Sys4CanonicalDriveFrames964:IDisposable
{
    private const int First=3,SlowLines=40;private readonly string part;private readonly Sys4CanonicalFrameJournal journal;private readonly System.Collections.Generic.List<string> first=new();
    private int updates,above16,atLeast33;private double worst;private bool finished;
    internal Sys4CanonicalDriveFrames964(string report,string part){this.part=part;journal=new Sys4CanonicalFrameJournal(Path.Combine(report,"drive964-"+part+".tsv"));}
    internal void Observe(Sys4CanonicalUnityView view,Sys4Vm vm,Sys4VmTrace t)
    {
        if(finished)return;double ms=view.LastUpdateMilliseconds;
        journal.Record(ms,view.LastVmMilliseconds,view.LastFrameMilliseconds,view.LastFrameGate!=null,view.LastTick!.Value.Status.ToString(),t,false,view.LastFrameGate,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,vm.SceneControlState.NativeField9D73C,view.LastHostPasses);
        updates++;worst=Math.Max(worst,ms);if(first.Count<First)first.Add(Sys4CanonicalDrive964.Ms(ms));if(ms<=16.67)return;
        above16++;if(ms>=33)atLeast33++;if(above16<=SlowLines)UnityEngine.Debug.Log("CANONICAL_DRIVE964_SLOW part="+part+" update="+updates+" milliseconds="+Sys4CanonicalDrive964.Ms(ms)+" vm="+Sys4CanonicalDrive964.Ms(view.LastVmMilliseconds)+" present="+Sys4CanonicalDrive964.Ms(view.LastFrameMilliseconds)+" source="+t.ActiveScriptName+" byte="+t.StopByteOffset.ToString("X"));
    }
    internal void Finish()
    {
        if(finished)return;finished=true;journal.Dispose();
        UnityEngine.Debug.Log("CANONICAL_DRIVE964_FRAMES part="+part+" updates="+updates+" above16="+above16+" atLeast33="+atLeast33+" worstMs="+Sys4CanonicalDrive964.Ms(worst)+" first="+string.Join("/",first));
    }
    public void Dispose(){if(!finished){finished=true;journal.Dispose();}}
}
}
#endif
