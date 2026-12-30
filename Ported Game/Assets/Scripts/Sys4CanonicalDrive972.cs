#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Linq;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// The player tests of milestone 972, only with --canonical-drive972=<route> and the guarded save test (956), by input only.
// story: a save made inside a story, loaded from the Title. Text state, message and picture of the first message; two more messages. With
//        title:<slot> it is saved there inside the story, the story's Title entry (009) leads back, and the slot is loaded from the new Title.
// map:   a Town save, a map, its Party page with every unit, one move, the page again.
// inside:<slot>[,<slot>] (973, with load:<source>): from the story of the source save, or from the story that its Town starts, a load of the
//        first slot by the story's menu; from the loaded story the next one. The last loaded session shows its picture and ends.
// newgame (974, with new:<slot>): Sys4CanonicalNewGameDrive974 plays the New Game; the session of its load shows the saved message and ends.
internal sealed class Sys4CanonicalDrive972:ISys4CanonicalRestoreDriver932
{
    internal enum Route{None,Story,Map,Inside,NewGame}
    internal const string Flag="--canonical-drive972=";private const int DeadlineSeconds=200; // Bound of a broken route, not a native time.
    private static int loads;private static string state="",message=""; // Between the two sessions of one process.
    internal static Route Read(string[] args)
    {
        var all=args.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(all.Length==0)return Route.None;
        var route=all.Length>1?Route.None:all[0].Substring(Flag.Length) switch{"story"=>Route.Story,"map"=>Route.Map,"newgame"=>Route.NewGame,var x when Targets(x)!=null=>Route.Inside,_=>Route.None};
        if(route==Route.None||Array.IndexOf(args,"--canonical-title-restore836-startup-test")<0||Array.IndexOf(args,"--canonical-diagnostic-quiet")<0||args.Any(x=>x.StartsWith(Sys4CanonicalDrive964.Flag,StringComparison.Ordinal)))
            throw new ArgumentException("Drive972 needs one known route and the guarded startup test.");
        return route;
    }
    private static int[]? Targets(string value)
    {
        if(!value.StartsWith("inside:",StringComparison.Ordinal))return null;var parts=value.Substring(7).Split(',');var slots=new int[parts.Length];
        for(int n=0;n<parts.Length;n++)if(!int.TryParse(parts[n],System.Globalization.NumberStyles.None,System.Globalization.CultureInfo.InvariantCulture,out slots[n])||slots[n]>=Sys4NativeSaveStore949.SlotCount)return null;
        return slots;
    }
    private CanonicalLoadInside973? inside;private int number; // 973: which session of this process this driver runs.
    private readonly Route route;private readonly Sys4DevelopmentSaves956.Request request;private readonly Sys4DevelopmentSaves956 saves;private readonly string report;private readonly System.Diagnostics.Stopwatch clock=new System.Diagnostics.Stopwatch();
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;private Sys4CanonicalRestoreUnity834? candidate;private Sys4CanonicalUnityActivation? activation;
    private Sys4CanonicalDriveFrames964? frames;private CanonicalStoryLoad972? story;private CanonicalMapParty972? map;private string part="";private int stage;
    internal Sys4CanonicalDrive972(Route route,Sys4DevelopmentSaves956.Request request,Sys4DevelopmentSaves956 saves,string report)
    {
        if(route==Route.None||report.Length==0||(route==Route.NewGame?request.Test!=Sys4DevelopmentSaves956.Test.New:request.Test is not (Sys4DevelopmentSaves956.Test.Title or Sys4DevelopmentSaves956.Test.Load))||route is Route.Map or Route.Inside&&request.Test!=Sys4DevelopmentSaves956.Test.Load)throw new ArgumentException("Drive972 needs its route, a report directory and title:<slot> (story), new:<slot> (newgame) or load:<slot>.");
        if(route==Route.NewGame){state=CanonicalNewGame974.State;message=CanonicalNewGame974.Message;}
        this.route=route;this.request=request;this.saves=saves;this.report=report;
    }
    private Sys4CanonicalSession Session=>candidate!.Outcome.Client.Session;
    private bool Saves=>request.Test==Sys4DevelopmentSaves956.Test.Title&&loads==1;
    public Sys4InputSnapshot Capture()=>input;
    public void Bind(Sys4CanonicalRestoreUnity834 value)
    {
        int mode=value.Outcome.Client.Preparation834.SavedMode834??-1;if(mode!=(route==Route.Map?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalStoryRestoreProfile891.Mode)&&!(route==Route.Inside&&mode==Sys4CanonicalRestoreModes837.Town))throw new InvalidOperationException("Drive972 "+route+" does not start in mode "+mode+".");
        candidate=value;number=++loads;UnityEngine.Debug.Log("CANONICAL_DRIVE972_SESSION route="+route+" load="+loads+" mode="+mode+" day="+value.Outcome.Client.ExpectedDays);
    }
    public void Committed(Sys4CanonicalUnityActivation owner){activation=owner;clock.Restart();}
    public void Stopped(GameTickResult tick)
    {
        if(story?.Titling==true&&Sys4CanonicalFieldDevelopment.Restart956(tick,Session.Core.Vm,true))
        {
            frames!.Finish();UnityEngine.Debug.Log("CANONICAL_DRIVE972_TITLE from=story engineReset=True");stage=9;input=Sys4InputSnapshot.AvailableIdle;return;
        }
        throw new InvalidOperationException("The 972 test session stopped: "+tick.Status+"/"+tick.Trace.StopLabel+" at "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X")+" part="+part);
    }
    public void Updated(Sys4CanonicalUnityView view)
    {
        if(stage==9)return;
        if(candidate==null||activation==null||view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("The 972 test lost its session at "+part+".");
        if(clock.Elapsed.TotalSeconds>DeadlineSeconds)throw new TimeoutException("Drive972 deadline at "+part+".");
        var vm=Session.Core.Vm;var t=view.LastTick.Value.Trace;Part(stage==0?"after-load":map?.Part??"story");frames!.Observe(view,vm,t);
        if(stage==0)
        {
            bool talking=route is Route.Story or Route.NewGame||route==Route.Inside&&candidate.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode;
            if(talking?!CanonicalStoryLoad972.Waits(t):!Sys4CanonicalRestoreModes837.Ready(candidate.Outcome.Client.Preparation834,t))return;
            Sys4CanonicalDrive964.Times(loads);Session.Clock!.StopRecordingForDevelopmentLive();stage=1; // The clock policy of the manual session.
            if(route==Route.Map)map=new CanonicalMapParty972(Session,snapshot=>input=snapshot,name=>UnityEngine.Debug.Log("CANONICAL_DRIVE972_PAGE load="+loads+" name="+name+" picture="+Picture(name)));
            else if(route==Route.NewGame){Look("loaded");End();return;}
            else if(route==Route.Story)story=new CanonicalStoryLoad972(Session,snapshot=>input=snapshot,Look,Saves?request.Slot:-1){Saved=Stored};
            else
            {
                var targets=Targets(Environment.GetCommandLineArgs().Single(x=>x.StartsWith(Flag,StringComparison.Ordinal)).Substring(Flag.Length))!;
                Look("loaded");if(number>targets.Length){End();return;}
                inside=new CanonicalLoadInside973(Session,snapshot=>input=snapshot,Look,targets[number-1]);
            }
            return;
        }
        if(inside!=null){inside.Step(t);return;} // The load ends this session: Leaving.
        if(map!=null){map.Step(t);if(!map.Completed)return;Finish(map);return;}
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;
        story!.Step(t);if(story.Completed)End();
    }
    // One journal for each part of a route.
    private void Part(string name)
    {
        if(name==part)return;frames?.Finish();part=name;frames=new Sys4CanonicalDriveFrames964(report,"972-"+loads+"-"+name);
    }
    // 973: called with the last update of a session that a load from its story's menu replaces; that update built the next one.
    internal void Leaving(Sys4CanonicalUnityView view)
    {
        if(route!=Route.Inside)return;frames?.Finish();stage=9;
        UnityEngine.Debug.Log("CANONICAL_DRIVE973_LEAVING load="+number+" loadUpdateMs="+Sys4CanonicalDrive964.Ms(view.LastUpdateMilliseconds)+" insideStory=True");
    }
    private void Look(string name)
    {
        string text=CanonicalStoryLoad972.State(Session),seen=CanonicalStoryLoad972.Message(Session),same="none";
        if(name=="loaded"&&(loads==2&&route==Route.Story||route==Route.NewGame)){same=(text==state&&seen==message).ToString();}
        UnityEngine.Debug.Log("CANONICAL_DRIVE972_MESSAGE load="+loads+" name="+name+" state="+text+" message="+seen+" sameAsSaved="+same+" picture="+Picture(name));if(same=="False")throw new InvalidOperationException("The loaded message differs from the saved one: "+state+" "+message);
        state=text;message=seen;
    }
    // The buffer that the last pass presented, 1024x576 RGBA.
    private string Picture(string name)
    {
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];Session.CaptureNativeRestorePresentation897(pixels);string file="drive972-"+loads+"-"+name+".rgba";File.WriteAllBytes(Path.Combine(report,file),pixels);
        return file+":"+Hash(pixels);
    }
    private void Stored()
    {
        var a=Session.SaveOwner956!.Attempts;string dat=saves.ReadSlot(request.Slot) is {} file?Hash(file):"";
        if(a.Count!=1||a[0].Result!=0||a[0].Picture!=0||a[0].Slot!=request.Slot||dat.Length==0||a[0].Outcome?.DataSha256!=dat)throw new InvalidOperationException("Drive972 did not save slot "+request.Slot+": "+(a.Count==0?"no attempt":a[0].Refusal??a[0].Outcome?.Reason.ToString()));
        UnityEngine.Debug.Log("CANONICAL_DRIVE972_SAVED slot="+request.Slot+" insideStory=True clickToSavedMs="+Sys4CanonicalDrive964.Ms(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress))+" datSha256="+dat);
    }
    private void Finish(CanonicalMapParty972 route)
    {
        foreach(string note in route.Notes)UnityEngine.Debug.Log("CANONICAL_DRIVE972_MAP stage="+route.StageNumber+" note="+note);
        UnityEngine.Debug.Log("CANONICAL_DRIVE972_OPENED clickToControllableMs="+string.Join("/",route.OpenMs.Select(Sys4CanonicalDrive964.Ms)));End();
    }
    private static string Hash(byte[] bytes)=>BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","").ToLowerInvariant();
    private void End()
    {
        stage=9;frames!.Finish();var c=candidate!.Outcome.Client;Sys4CanonicalFieldDevelopment.CloseSaves956();Dispose();activation!.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("The 972 test session did not retire.");
        UnityEngine.Debug.Log("CANONICAL_DRIVE972_COMPLETE loads="+loads+" retired=True");UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_COMPLETE shippingSave=False");UnityEngine.Application.Quit(0);
    }
    public void Dispose(){frames?.Dispose();story?.Dispose();map?.Dispose();inside?.Dispose();}
}
}
#endif
