#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// The guarded two-process test in a player. Input only, through the same input
// guards as a user. save: one visible change (Workshop synthesis or one Town
// day; 968: none in Map and Field), the authored save menu, back to the main menu, quit. load: compares the
// loaded state with the first process, then the ordinary action of 834, quit.
// title: both in one process. After the save it presses the Title entry of the
// Town menu; 009 opens a new Title and a second driver loads the slot there.
// Between the processes only a small text file beside the save folder passes:
// slot, file hash and a hash of mode, day, money and the 2000 item counts.
// With --canonical-equip963=<item> the change is the user's party route instead,
// and the second process finds the equipment again and puts the weapon back on.
// With --canonical-drive964=workshop the first process then enters the Workshop and
// saves there; with story it plays the story of the Town's first row and saves
// behind it. Their second process compares the state and opens the next screen.
internal sealed class Sys4CanonicalSaveDriver956:ISys4CanonicalRestoreDriver932
{
    private const uint Money=0x7EA39,Stock=0x7EA4F;private const int Items=2000,DeadlineSeconds=180; // Bound of a broken route.
    private readonly Sys4DevelopmentSaves956.Request request;private readonly Sys4DevelopmentSaves956 saves;private readonly string report;
    private readonly Sys4CanonicalRestoreViewDriver834? action;private readonly Stopwatch clock=new Stopwatch();
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;private Sys4CanonicalRestoreUnity834? candidate;private Sys4CanonicalUnityActivation? activation;
    private CanonicalWorkshopCraft676? craft;private RouteTrace? trace;private RouteTableClick? day;private CanonicalSave956? route;
    private readonly int ring963;private readonly bool back963;private CanonicalPartyEquip963? party;private Sys4CanonicalFrameJournal? partyFrames;private int partyWeapon,partyUpdates,above16,atLeast33;private double partyWorst;private long savePress;
    private readonly Sys4CanonicalDrive964.Route drive964;private readonly bool load,kept963,read964;private CanonicalTravel964? travel;private CanonicalStoryEvent971? event971;private Sys4CanonicalDriveFrames964? frames964;private CanonicalPress964? press964;private string from964="";
    private string before="",held="";private int stage,updates,mark;private double longestHeld;private int heldUpdates;
    private string Expected=>saves.DirectoryPath+".expected956.txt";
    internal Sys4CanonicalSaveDriver956(Sys4DevelopmentSaves956.Request request,Sys4DevelopmentSaves956 saves,string report,bool load)
    {
        this.request=request;this.saves=saves;this.report=report;if(report.Length==0)throw new ArgumentException("The save test requires its report directory.");
        ring963=CanonicalPartyEquip963.Option(Environment.GetCommandLineArgs());drive964=Sys4CanonicalDrive964.Read(Environment.GetCommandLineArgs());
        this.load=load;kept963=load&&ring963!=0;read964=load&&drive964!=Sys4CanonicalDrive964.Route.None;back963=kept963&&!read964;
        if(drive964 is not (Sys4CanonicalDrive964.Route.None or Sys4CanonicalDrive964.Route.Workshop or Sys4CanonicalDrive964.Route.Story)||drive964==Sys4CanonicalDrive964.Route.Story&&ring963!=0)throw new ArgumentException("The save test does not know this 964 route.");
        if(load&&!back963&&!read964)action=new Sys4CanonicalRestoreViewDriver834(report);
        else if(!load&&File.Exists(Expected))throw new IOException("The save test needs a new folder.");
    }
    private Sys4CanonicalSession Session=>candidate!.Outcome.Client.Session;
    private int Mode=>candidate!.Outcome.Client.Preparation834.SavedMode834??-1;
    private int ModeNow=>drive964==Sys4CanonicalDrive964.Route.None?Mode:G(Session.Core.Vm,0); // These routes change the screen.
    private static int G(Sys4Vm vm,uint key)=>vm.TryGetGlobalInteger(key,out int value)?value:0;
    private static string Hash(byte[] bytes){using var sha=SHA256.Create();return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant();}
    private static string State(Sys4Vm vm)=>Hash(Encoding.ASCII.GetBytes(string.Join(",",new[]{G(vm,0),G(vm,Sys4CanonicalRestoreAction829.ElapsedDays),G(vm,Money)}.Concat(Enumerable.Range(0,Items).Select(n=>G(vm,Stock+(uint)n))))));
    private static int Day(Sys4Vm vm)=>G(vm,Sys4CanonicalRestoreAction829.ElapsedDays);
    private static long ItemCount(Sys4Vm vm)=>Enumerable.Range(0,Items).Sum(n=>(long)G(vm,Stock+(uint)n));
    public Sys4InputSnapshot Capture()=>action!=null?action.Capture():input;
    public void Bind(Sys4CanonicalRestoreUnity834 value)
    {
        candidate=value;var vm=Session.Core.Vm;before=State(vm);
        if(!load)
        {
            if(!Sys4Vm.SaveMenuMode956(Mode))throw new InvalidOperationException("The save test starts in Town, Workshop, Map or Field.");
            UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_START slot="+request.Slot+" mode="+G(vm,0)+" day="+Day(vm)+" money="+G(vm,Money)+" items="+ItemCount(vm)+" stateSha256="+before);return;
        }
        var expected=File.ReadAllLines(Expected);string dat=Hash(saves.ReadSlot(request.Slot)??throw new IOException("The saved slot is missing."));
        int member963=0;if(kept963&&(expected.Length!=7||!int.TryParse(expected[3],NumberStyles.None,CultureInfo.InvariantCulture,out partyWeapon)||!int.TryParse(expected[5],NumberStyles.None,CultureInfo.InvariantCulture,out member963)||expected[6]!=CanonicalPartyEquip963.Saved(vm,member963,ring963,partyWeapon)))throw new InvalidOperationException("The loaded equipment differs from the first process: "+CanonicalPartyEquip963.Saved(vm,member963,ring963,partyWeapon));
        bool same=(kept963||expected.Length==3)&&expected[0]=="slot="+request.Slot&&expected[1]=="dat="+dat&&expected[2]=="state="+before;
        UnityEngine.Debug.Log("CANONICAL_SAVE956_LOADED slot="+request.Slot+" mode="+G(vm,0)+" day="+Day(vm)+" money="+G(vm,Money)+" items="+ItemCount(vm)+" datSha256="+dat+" stateSha256="+before+" sameAsSaved="+same);
        if(!same)throw new InvalidOperationException("The loaded slot differs from the state of the first process.");
        if(kept963)UnityEngine.Debug.Log("CANONICAL_EQUIP963_FOUND "+expected[6]+" sameAsSaved=True");
        action?.Bind(value);
    }
    public void Committed(Sys4CanonicalUnityActivation owner){activation=owner;clock.Restart();action?.Committed(owner);}
    public void Stopped(GameTickResult tick)
    {
        if(stage==5&&Sys4CanonicalFieldDevelopment.Restart956(tick,Session.Core.Vm,true)){stage=9;input=Sys4InputSnapshot.AvailableIdle;return;}
        throw new InvalidOperationException("The save test session stopped: "+tick.Status+"/"+tick.Trace.StopLabel);
    }
    public void Updated(Sys4CanonicalUnityView view)
    {
        if(stage==9)return;
        if(action!=null)
        {
            action.Updated(view);if(!action.Finished)return; // It closed the saves before it retired the session.
            stage=9;Quit();return;
        }
        if(candidate==null||activation==null||view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("The save test lost its session.");
        if(clock.Elapsed.TotalSeconds>DeadlineSeconds)throw new TimeoutException("Save956 test deadline at stage "+stage+".");
        var vm=Session.Core.Vm;var t=view.LastTick.Value.Trace;updates++;
        if(t.StopLabel==Sys4Vm.NativeSaveCaptureLabel945){held=State(vm);heldUpdates++;longestHeld=Math.Max(longestHeld,view.LastUpdateMilliseconds);} // One held 19E.
        if(stage==1&&travel!=null)frames964!.Observe(view,vm,t);else if(party!=null&&stage==1)ObserveParty963(view,t);
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;
        bool ready=Sys4CanonicalRestoreModes837.Ready(ModeNow,t);
        if(stage==0){if(!ready)return;if(ring963!=0)LoadTimes963();if(drive964!=Sys4CanonicalDrive964.Route.None)Sys4CanonicalDrive964.Times(1);Session.Clock!.StopRecordingForDevelopmentLive();if(read964){press964=new CanonicalPress964(snapshot=>input=snapshot);stage=6;return;}if(Direct968){BeginSave968();return;}Change(vm,t);stage=1;return;} // The clock policy of the manual session.
        if(stage==1)
        {
            if(travel!=null){travel.Step(t);if(!travel.Completed||!ready)return;FinishTravel964(vm);}
            else if(party!=null){party.Step(t);if(!party.Completed||!ready)return;FinishParty963(vm);if(back963)return;if(drive964!=Sys4CanonicalDrive964.Route.None){Travel964();return;}}
            else if(craft!=null){if(!craft.Completed)craft.Step(t);if(!craft.Completed||!ready)return;}
            else{day!.Step(vm,trace!,updates);if(!day.Complete||!ready||G(vm,Sys4CanonicalRestoreAction829.ElapsedDays)!=candidate.Outcome.Client.ExpectedDays+1)return;}
            string changed=State(vm);if(changed==before&&drive964!=Sys4CanonicalDrive964.Route.Story)throw new InvalidOperationException("The ordinary action changed nothing.");
            UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_CHANGED mode="+G(vm,0)+" day="+Day(vm)+" money="+G(vm,Money)+" items="+ItemCount(vm)+" stateSha256="+changed);before=changed;
            BeginSave968();return;
        }
        if(stage==6){Next964(t);return;}
        if((stage<=3||stage==5)&&!route!.Completed)route.Step(t);
        if(stage==5)return; // 009 ends this session.
        if(stage==2)
        {
            if(savePress==0&&Session.SaveOwner956!.Attempts.Count>0)savePress=CanonicalInputTimes963.LastPress; // The click that the script turned into the save.
            if(!route!.Completed)return;
            if(ring963!=0||drive964!=Sys4CanonicalDrive964.Route.None)UnityEngine.Debug.Log("CANONICAL_EQUIP963_SAVETIME clickToControllableMs="+Ms(CanonicalInputTimes963.Since(savePress)));
            var a=Session.SaveOwner956!.Attempts;string dat=saves.ReadSlot(request.Slot) is {} file?Hash(file):"";
            if(a.Count!=1||a[0].Result!=0||a[0].Picture!=0||a[0].Existed||a[0].Slot!=request.Slot||dat.Length==0||a[0].Outcome?.DataSha256!=dat||held!=before)
                throw new InvalidOperationException("The save test did not save slot "+request.Slot+": "+(a.Count==0?"no attempt":a[0].Refusal??a[0].Outcome?.Reason.ToString()));
            File.WriteAllLines(Expected,ring963==0?new[]{"slot="+request.Slot,"dat="+dat,"state="+held}:new[]{"slot="+request.Slot,"dat="+dat,"state="+held,partyWeapon.ToString(CultureInfo.InvariantCulture),CanonicalPartyEquip963.State(vm,ring963,partyWeapon),CanonicalPartyEquip963.Member(vm).ToString(CultureInfo.InvariantCulture),CanonicalPartyEquip963.Saved(vm,CanonicalPartyEquip963.Member(vm),ring963,partyWeapon)});
            UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_SAVED slot="+request.Slot+" datSha256="+dat+" stateSha256="+held+" asked="+route.Asked+" heldUpdates="+heldUpdates+" longestHeldUpdateMs="+longestHeld.ToString("F1",CultureInfo.InvariantCulture));
            route.Leave();stage=3;return;
        }
        if(stage==3){if(!route!.Completed)return;Session.BeginNextNativeRestoreWitness829();mark=Session.RestoreNativePresents827;stage=4;return;}
        if(!ready||Session.RestoreNativePresents827<=mark||Session.RestoreFirstFrame828.Length==0)return;
        if(State(vm)!=held)throw new InvalidOperationException("The save changed the running game.");
        var raw=Session.RestoreFirstFrame828.ToArray();File.WriteAllBytes(Path.Combine(report,"save956-after.rgba"),raw);
        UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_CONTINUED menu="+route!.Idle+" updates="+updates+" sha256="+Hash(raw)+" sameState=True ordinaryInput=True");
        if(request.Test==Sys4DevelopmentSaves956.Test.Title){route.Title();stage=5;return;}
        stage=9;route.Dispose();End963();Quit();
    }
    // Map and Field are saved as they were loaded; the second process then acts in them (834).
    private bool Direct968=>ring963==0&&drive964==Sys4CanonicalDrive964.Route.None&&Mode is Sys4CanonicalRestoreModes837.Map or Sys4CanonicalRestoreModes837.Field855;
    private void BeginSave968()
    {
        craft?.Dispose();trace?.Detach();route=new CanonicalSave956(Session,CanonicalInputTimes963.Watch(snapshot=>input=snapshot),()=>Session.RestoreNativePresents827);route.Save(request.Slot);stage=2;
    }
    private void Travel964(){frames964=new Sys4CanonicalDriveFrames964(report,"travel");event971=drive964==Sys4CanonicalDrive964.Route.Story?CanonicalStoryEvent971.Read(Environment.GetCommandLineArgs()):null;travel=new CanonicalTravel964(Session,snapshot=>input=snapshot,drive964==Sys4CanonicalDrive964.Route.Story,event971);}
    private void FinishTravel964(Sys4Vm vm)
    {
        frames964!.Finish();var story=Session.RestoredStory964!;
        UnityEngine.Debug.Log("CANONICAL_DRIVE964_TRAVEL mode="+G(vm,0)+" stories="+(story.Admitted.Count==0?"none":string.Join(",",story.Admitted))+" messages="+travel!.Messages+" pictures="+story.Pictures+" pictureWorstMs="+Ms(story.PictureWorstMilliseconds)+" preparationWorstMs="+Ms(story.PreparationWorstMilliseconds));
        if(event971!=null)UnityEngine.Debug.Log("CANONICAL_DRIVE971_EVENT scene="+event971.Scene+" event="+event971.Event+" called="+event971.Called+" testState=True wraps="+event971.Wraps+" stepsBehindUnits="+event971.StepsBehindUnits+" firstWrap="+event971.FirstWrap+" fontSize="+event971.FirstSize);
        travel.Dispose();
    }
    // The second process: one right click from the loaded screen to the next one, Workshop to Town or Town to its menu.
    private void Next964(Sys4VmTrace t)
    {
        if(CanonicalRoutePass570.IsEmptyShortSleepPoll(t)||!press964!.Settled(t))return;string at=t.ActiveScriptName??"";
        if(from964.Length==0){from964=at;press964.Start(true);return;}
        if(at=="MES.BIN"){press964.Start(false);return;}
        if(at!=(drive964==Sys4CanonicalDrive964.Route.Workshop?"TOWN.BIN":"FELLOW.BIN"))throw new InvalidOperationException("The loaded session answered the right click with "+at+".");
        UnityEngine.Debug.Log("CANONICAL_DRIVE964_NEXT from="+from964+" to="+at+" ordinaryInput=True");stage=9;End963();Quit();
    }
    private static string Ms(double value)=>value.ToString("F1",CultureInfo.InvariantCulture);
    private void End963()
    {
        var c=candidate!.Outcome.Client;Sys4CanonicalFieldDevelopment.CloseSaves956();activation!.Dispose();if(ring963==0&&drive964==Sys4CanonicalDrive964.Route.None)return;
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("The equip test session did not retire.");
        UnityEngine.Debug.Log("CANONICAL_EQUIP963_RETIRED session=True sound=True timing=True");
    }
    // Title: from the engine's own start, which begins shortly after the process. Load: from the last press in the Title's Load menu.
    private void LoadTimes963()
    {
        double title=UnityEngine.Time.realtimeSinceStartupAsDouble*1000-CanonicalInputTimes963.Since(CanonicalInputTimes963.TitleReady);
        UnityEngine.Debug.Log("CANONICAL_EQUIP963_LOADTIME phase="+(back963?"second":"first")+" engineStartToTitleMs="+Ms(title)+" clickToControllableMs="+Ms(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress)));
    }
    private void ObserveParty963(Sys4CanonicalUnityView view,Sys4VmTrace t)
    {
        partyFrames??=new Sys4CanonicalFrameJournal(Path.Combine(report,"equip963-frame-journal.tsv"));var vm=Session.Core.Vm;double ms=view.LastUpdateMilliseconds;
        partyFrames.Record(ms,view.LastVmMilliseconds,view.LastFrameMilliseconds,view.LastFrameGate!=null,view.LastTick!.Value.Status.ToString(),t,false,view.LastFrameGate,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,vm.SceneControlState.NativeField9D73C,view.LastHostPasses);
        partyUpdates++;partyWorst=Math.Max(partyWorst,ms);if(ms>16.67)above16++;if(ms<33)return;
        atLeast33++;UnityEngine.Debug.Log("CANONICAL_EQUIP963_SLOW update="+partyUpdates+" milliseconds="+Ms(ms)+" vm="+Ms(view.LastVmMilliseconds)+" present="+Ms(view.LastFrameMilliseconds)+" source="+t.ActiveScriptName+" byte="+t.StopByteOffset.ToString("X"));
    }
    private void FinishParty963(Sys4Vm vm)
    {
        partyFrames?.Dispose();if(!back963)partyWeapon=party!.TakenOff;
        foreach(var a in party!.Actions)UnityEngine.Debug.Log("CANONICAL_EQUIP963_ACTION name="+a.Name+" item="+a.Item+" clickToAcceptedMs="+Ms(a.AcceptedMs)+" clickToControllableMs="+Ms(a.IdleMs)+" movies="+a.Movies);
        UnityEngine.Debug.Log("CANONICAL_EQUIP963_FRAMES updates="+partyUpdates+" above16="+above16+" atLeast33="+atLeast33+" worstMs="+Ms(partyWorst));
        if(!back963)
        {
            File.WriteAllBytes(Path.Combine(report,"equip963.rgba"),party.Picture);
            UnityEngine.Debug.Log("CANONICAL_EQUIP963_WORN "+CanonicalPartyEquip963.State(vm,ring963,partyWeapon)+" sha256="+Hash(party.Picture));return;
        }
        UnityEngine.Debug.Log("CANONICAL_EQUIP963_AGAIN "+CanonicalPartyEquip963.State(vm,ring963,partyWeapon));
        stage=9;party.Dispose();End963();Quit();
    }
    private static void Quit()
    {
        // The quitting handler of the saves has nothing left to do then.
        UnityEngine.Debug.Log("CANONICAL_SAVE956_TEST_COMPLETE shippingSave=False");UnityEngine.Application.Quit(0);
    }
    private void Change(Sys4Vm vm,Sys4VmTrace t)
    {
        var s=Session;
        if(drive964==Sys4CanonicalDrive964.Route.Story){Travel964();return;}
        if(ring963!=0){party=new CanonicalPartyEquip963(s,snapshot=>input=snapshot,ring963,back963?partyWeapon:0);return;}
        if(Mode==Sys4CanonicalRestoreModes837.Town)
        {
            int L(uint at)=>vm.TryGetLocalInteger(at,out int value)?value:throw new InvalidOperationException("Town live geometry missing.");
            trace=new RouteTrace(vm);day=new RouteTableClick("Save956 one day",CanonicalWorkshop674.Point(L,0,0xB,0xF,0x19F,0x203,0x267),0,1,snapshot=>input=snapshot);
            day.Step(vm,trace,updates,false);return;
        }
        Sys4Script Source(string name)=>s.Closure.Values.Single(source=>source.LogicalId==name).Script;
        var reveal=new CanonicalDevelopmentReveal651(down=>s.RestoreDeviceInput788!.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>s.RestoreDeviceInput788!.QueueMouseMessage(0,down));
        craft=new CanonicalWorkshopCraft676(vm,snapshot=>input=snapshot,stage=>{},()=>s.RestoreNativePresents827,Source("SALE.BIN"),Source("ALCHEMY.BIN"),Source("STUDIO.BIN"),
            source=>s.Closure.Values.FirstOrDefault(x=>ReferenceEquals(x.Script,source))?.LogicalId??"",
            pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,s.RestoreDeviceInput788!.MouseBinding(0));messages.Observe(pass);},
            synthesize:true,requireTutorialConsumption:false);
        craft.Logged=message=>{};craft.Begin(t);
    }
    public void Dispose(){action?.Dispose();travel?.Dispose();frames964?.Dispose();party?.Dispose();partyFrames?.Dispose();craft?.Dispose();trace?.Detach();route?.Dispose();}
}
}
#endif
