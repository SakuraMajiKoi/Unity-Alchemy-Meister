#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Guarded player test of loading from the System menu (--canonical-native-save956-test=menu:<slot>),
// by input only, one driver for each of the three sessions of one process. The Title loads an original
// Town save. Session 1: save, one Town day, load the slot from the menu. Session 2: the state is the
// saved one; one day, save the next slot, load the first one again. Session 3: again the saved state;
// one more save, then quit. Every load and save is measured from the click to the controllable screen.
internal sealed class Sys4CanonicalMenuDriver970:ISys4CanonicalRestoreDriver932
{
    private const uint Money=0x7EA39,Stock=0x7EA4F;private const int Items=2000,DeadlineSeconds=180,Loads=2; // Bound of a broken route.
    private static string saved="";private static double loadUpdate; // Between the sessions of this process: the saved state, the longest update of the load.
    private readonly Sys4DevelopmentSaves956.Request request;private readonly Sys4DevelopmentSaves956 saves;private readonly string report;private readonly int session;
    private readonly System.Diagnostics.Stopwatch clock=new System.Diagnostics.Stopwatch();private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;
    private Sys4CanonicalRestoreUnity834? candidate;private Sys4CanonicalUnityActivation? activation;private RouteTrace? trace;private RouteTableClick? day;private CanonicalSave956? route;
    private int stage,updates,above16,atLeast33,from;private double worst;private long savePress;private string held="";
    internal Sys4CanonicalMenuDriver970(Sys4DevelopmentSaves956.Request request,Sys4DevelopmentSaves956 saves,string report,int session)
    {
        if(report.Length==0||session>Loads||request.Slot+1>=Sys4NativeSaveStore949.SlotCount)throw new ArgumentException("The menu test has three sessions, two slots and a report directory.");
        this.request=request;this.saves=saves;this.report=report;this.session=session;
    }
    private Sys4CanonicalSession Session=>candidate!.Outcome.Client.Session;
    private static int G(Sys4Vm vm,uint key)=>vm.TryGetGlobalInteger(key,out int value)?value:0;
    private static int Day(Sys4Vm vm)=>G(vm,Sys4CanonicalRestoreAction829.ElapsedDays);
    private static string Hash(byte[] bytes)=>BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","").ToLowerInvariant();
    private static string State(Sys4Vm vm)=>Hash(Encoding.ASCII.GetBytes(string.Join(",",new[]{G(vm,0),Day(vm),G(vm,Money)}.Concat(Enumerable.Range(0,Items).Select(n=>G(vm,Stock+(uint)n))))));
    private static string Ms(double value)=>value.ToString("F1",CultureInfo.InvariantCulture);
    public Sys4InputSnapshot Capture()=>input;
    public void Bind(Sys4CanonicalRestoreUnity834 value)
    {
        candidate=value;var vm=Session.Core.Vm;string now=State(vm);
        if(G(vm,0)!=Sys4CanonicalRestoreModes837.Town)throw new InvalidOperationException("The menu test starts from a Town save.");
        UnityEngine.Debug.Log("CANONICAL_MENU970_SESSION number="+(session+1)+" day="+Day(vm)+" money="+G(vm,Money)+" stateSha256="+now+" sameAsSaved="+(session==0?"none":(now==saved).ToString()));
        if(session!=0&&now!=saved)throw new InvalidOperationException("The slot loaded from the menu differs from the saved state.");
    }
    public void Committed(Sys4CanonicalUnityActivation owner){activation=owner;clock.Restart();}
    public void Stopped(GameTickResult tick)=>throw new InvalidOperationException("The menu test session stopped: "+tick.Status+"/"+tick.Trace.StopLabel);
    public void Updated(Sys4CanonicalUnityView view)
    {
        if(stage==9)return;
        if(candidate==null||activation==null||view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("The menu test lost its session.");
        if(clock.Elapsed.TotalSeconds>DeadlineSeconds)throw new TimeoutException("Menu970 test deadline in session "+(session+1)+" at stage "+stage+".");
        var vm=Session.Core.Vm;var t=view.LastTick.Value.Trace;double ms=view.LastUpdateMilliseconds;updates++;worst=Math.Max(worst,ms);if(ms>16.67)above16++;
        if(ms>=33){atLeast33++;UnityEngine.Debug.Log("CANONICAL_MENU970_SLOW session="+(session+1)+" stage="+stage+" update="+updates+" milliseconds="+Ms(ms)+" vm="+Ms(view.LastVmMilliseconds)+" present="+Ms(view.LastFrameMilliseconds)+" source="+t.ActiveScriptName+" byte="+t.StopByteOffset.ToString("X"));}
        if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945)held=State(vm);
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;
        bool ready=Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t);
        if(stage==0)
        {
            if(!ready)return;
            UnityEngine.Debug.Log("CANONICAL_MENU970_LOADTIME session="+(session+1)+" from="+(session==0?"title":"menu")+" clickToControllableMs="+Ms(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress))+" loadUpdateMs="+(session==0?"none":Ms(loadUpdate)));
            var raw=Session.RestoreFirstFrame828.ToArray();File.WriteAllBytes(Path.Combine(report,"menu970-session"+(session+1)+".rgba"),raw);
            Session.Clock!.StopRecordingForDevelopmentLive(); // The clock policy of the manual session.
            route=new CanonicalSave956(Session,CanonicalInputTimes963.Watch(snapshot=>input=snapshot),()=>Session.RestoreNativePresents827);
            if(session==1)BeginDay(vm);else BeginSave(session==0?request.Slot:request.Slot+1);return;
        }
        if(stage==1)
        {
            day!.Step(vm,trace!,updates);if(!day.Complete||!ready||Day(vm)!=from+1)return;
            trace!.Detach();trace=null;UnityEngine.Debug.Log("CANONICAL_MENU970_DAY session="+(session+1)+" day="+Day(vm)+" ordinaryInput=True");
            if(session==1)BeginSave(request.Slot+1);else BeginLoad();return;
        }
        route!.Step(t);
        if(stage==2)
        {
            if(savePress==0&&Session.SaveOwner956!.Attempts.Count>0)savePress=CanonicalInputTimes963.LastPress; // The click that the script turned into the save.
            if(!route.Completed)return;
            var a=Session.SaveOwner956!.Attempts;int slot=session==0?request.Slot:request.Slot+1;
            if(a.Count!=1||a[0].Result!=0||a[0].Slot!=slot||a[0].Existed!=(session==2)||held!=State(vm))throw new InvalidOperationException("The menu test did not save slot "+slot+": "+(a.Count==0?"no attempt":a[0].Refusal??a[0].Outcome?.Reason.ToString()));
            UnityEngine.Debug.Log("CANONICAL_MENU970_SAVETIME session="+(session+1)+" slot="+slot+" clickToControllableMs="+Ms(CanonicalInputTimes963.Since(savePress))+" stateSha256="+held);
            if(session==0)saved=held;route.Leave();stage=3;return;
        }
        if(stage==3)
        {
            if(!route.Completed||!ready)return;
            if(session==0)BeginDay(vm);else if(session==1)BeginLoad();else End();return;
        }
        if(route.Completed)throw new InvalidOperationException("The load from the menu was refused."); // Stage 4: a load ends this session.
    }
    private void BeginDay(Sys4Vm vm)
    {
        int L(uint at)=>vm.TryGetLocalInteger(at,out int value)?value:throw new InvalidOperationException("Town live geometry missing.");
        from=Day(vm);trace=new RouteTrace(vm);day=new RouteTableClick("Menu970 one day",CanonicalWorkshop674.Point(L,0,0xB,0xF,0x19F,0x203,0x267),0,1,snapshot=>input=snapshot);day.Step(vm,trace,updates,false);stage=1;
    }
    private void BeginSave(int slot){route!.Save(slot);stage=2;}
    private void BeginLoad(){route!.Load(request.Slot);stage=4;}
    private void Frames()=>UnityEngine.Debug.Log("CANONICAL_MENU970_FRAMES session="+(session+1)+" updates="+updates+" above16="+above16+" atLeast33="+atLeast33+" worstMs="+Ms(worst));
    // This session is replaced: called with its last update, which built the next one.
    internal void Leaving(Sys4CanonicalUnityView view){loadUpdate=view.LastUpdateMilliseconds;Frames();stage=9;}
    private void End()
    {
        stage=9;Frames();var c=candidate!.Outcome.Client;Sys4CanonicalFieldDevelopment.CloseSaves956();activation!.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("The menu test session did not retire.");
        UnityEngine.Debug.Log("CANONICAL_MENU970_RETIRED session=True sound=True timing=True");
        UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_COMPLETE shippingSave=False");UnityEngine.Application.Quit(0);
    }
    public void Dispose(){trace?.Detach();trace=null;route?.Dispose();route=null;}
}
}
#endif
