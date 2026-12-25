#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Guarded in-player input-only proof after actual canonical activation swap.
// Runs at ordinary Unity Update cadence;never recursively steps the owner.
internal sealed class Sys4CanonicalRestoreViewDriver834:ISys4CanonicalRestoreDriver932
{
    private readonly string report;
    private readonly bool minimapPixels863;
    private readonly bool workshopEffects919;
    private readonly Stopwatch elapsed=Stopwatch.StartNew();
    private readonly List<string> costs=new();
    private readonly Sys4CanonicalFrameJournal? journal;
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;
    private Sys4CanonicalRestoreUnity834? candidate;
    private Sys4CanonicalUnityActivation? activation;
    private RouteTrace? route;
    private RouteTableClick? click;
    private CanonicalMap681? map837;
    private CanonicalRestoreField855? field855;
    private CanonicalRestoreWorkshop871? workshop871;
    private CanonicalWorkshopCraft676? workshopCraft919;
    private int[]? workshopStock919;
    private int workshopMoney919;
    private int coldFontExtensions838;
    private int coldSurfaceOccurrences842;
    private int before,mark,updates,complete;
    private bool armed,finished;
    private int storyBefore897,storyTextBefore897,storyCaptureMark897;
    private int storyExpectedAfterDay916;
    private bool storyQueued897;
    // --canonical-story-wheel966: before the click, the message log by the wheel and back to the same line.
    private static readonly bool WheelRequested966=Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-story-wheel966")>=0;
    private CanonicalStoryWheel966? wheel966;private int wheelSlow966,wheelUpdates966;private double wheelWorst966,lastUpdate966;
    private Sys4VmFrameCostProbe902? costProbe902;
    private long firstActiveCostPass902;
    private bool costsWritten902;
    internal Sys4CanonicalRestoreViewDriver834(string reportDirectory)
    {
        report=reportDirectory;
        var args=Environment.GetCommandLineArgs();minimapPixels863=Array.IndexOf(args,"--canonical-minimap863-pixel-test")>=0;
        if(minimapPixels863&&Array.IndexOf(args,"--canonical-title-restore836-startup-test")<0)
            throw new ArgumentException("Minimap pixel diagnostics require the guarded startup test.");
        workshopEffects919=Array.IndexOf(args,"--canonical-workshop919-effects")>=0;
        if(workshopEffects919&&(report.Length==0||Array.IndexOf(args,"--canonical-original-workshop873")<0||
            Array.IndexOf(args,"--canonical-title-restore790-test")<0||Array.IndexOf(args,"--canonical-title-restore836-startup-test")<0||
            Array.Exists(args,a=>a.StartsWith("--canonical-user-",StringComparison.Ordinal))))
            throw new ArgumentException("Workshop919 requires its exclusive guarded original32 Title-load diagnostic.");
        if(report.Length!=0)journal=new Sys4CanonicalFrameJournal(Path.Combine(report,"restore834-frame-journal.tsv"));
    }
    public Sys4InputSnapshot Capture()=>wheel966 is {Completed:false} wheel?wheel.Once():input;
    internal bool Finished=>finished;
    public void Bind(Sys4CanonicalRestoreUnity834 next)
    {
        if(candidate!=null)throw new InvalidOperationException("Restore view driver already bound.");
        candidate=next;before=next.Outcome.Client.ExpectedDays;
        if(workshopEffects919&&next.Outcome.Client.Preparation834.SavedMode834!=Sys4CanonicalRestoreModes837.Workshop871)
            throw new InvalidOperationException("Workshop919 cannot bind another restored mode.");
        costProbe902=next.Outcome.Client.Session.Core.Vm.ExecutionCostProbe902;
        if(costProbe902!=null)
        {
            if(report.Length==0)throw new InvalidOperationException("Cost902 requires its isolated numeric report directory.");
            firstActiveCostPass902=costProbe902.Passes;
        }
        if(next.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode)
        {
            var s=next.Outcome.Client.Session;var vm=s.Core.Vm;
            // 965: the ordinary form of a save made inside a story, or the diagnostic form with its guard.
            var guard=s.RestoreStoryGuard892;
            if(minimapPixels863||(guard==null?!s.RestoreUserStoryPrepared899:!guard.Owns(s)))throw new InvalidOperationException("The story test requires its restored story.");
            storyExpectedAfterDay916=before;
            if(Sys4CanonicalStoryRequest916.Read(Environment.GetCommandLineArgs()))
            {
                if(before!=0||guard?.Profile.RequiredSuccessor915!=Sys4CanonicalStoryRestoreProfile907.SuccessorId915)
                    throw new InvalidOperationException("Story916bound a different original fixture/day.");
                storyExpectedAfterDay916=Sys4CanonicalStoryRequest916.ExpectedAfterDay;
            }
            storyBefore897=vm.NativeMessageWaitCompletions;storyTextBefore897=StoryTexts965(s);storyCaptureMark897=StoryCaptures965(s);
            var point=Sys4CanonicalRestoreStoryAction896.FindDialoguePoint897(vm);input=new Sys4InputSnapshot(true,false,false,false,point[0],point[1]);
            var choice=s.Closure.Values.Single(source=>source.LogicalId=="BUNKI.BIN").Script;
            if(!choice.TryGetInstruction(0xCC8,out var wait)||wait.Opcode!=0xC8)throw new InvalidOperationException("Story897choice source differs from the authored canonical wait.");
        }
        if(next.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871)
        {
            var raw=next.Outcome.Client.Session.RestoreFirstFrame828.ToArray();
            if(report.Length!=0)File.WriteAllBytes(Path.Combine(report,"restore873-first-workshop.rgba"),raw);
            using var sha=System.Security.Cryptography.SHA256.Create();
            UnityEngine.Debug.Log("CANONICAL_RESTORE873_FIRST_WORKSHOP savedMode=6 day="+before+" sha256="+BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","").ToLowerInvariant()+" guarded=True beforeReplacement=True");
        }
        if(next.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Field855)
        {
            if(minimapPixels863)UnityEngine.Debug.Log("CANONICAL_MINIMAP863 stage=before "+CanonicalMinimapWitness863.Capture(next.Outcome.Client.Session,next.Outcome.Client.Preparation834.ReadPinnedSource788("FIELD.BIN"),report,"before")+" guarded=True");
            var raw=next.Outcome.Client.Session.RestoreFirstFrame828.ToArray();
            if(report.Length!=0)File.WriteAllBytes(Path.Combine(report,"restore855-first-field.rgba"),raw);
            using var sha=System.Security.Cryptography.SHA256.Create();
            UnityEngine.Debug.Log("CANONICAL_RESTORE855_FIRST_FIELD savedMode=4 day="+before+" sha256="+BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","").ToLowerInvariant()+" guarded=True beforeReplacement=True");
        }
        if(next.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Map)
        {
            coldFontExtensions838=next.Outcome.Client.Session.RestoreFontSelection838?.Extensions.Count??throw new InvalidOperationException("Map font preparation owner missing.");
            coldSurfaceOccurrences842=next.Outcome.Client.Session.Creator.ConsumedOccurrenceCount;
            var raw=next.Outcome.Client.Session.RestoreFirstFrame828.ToArray();
            if(report.Length!=0)File.WriteAllBytes(Path.Combine(report,"restore837-first-map.rgba"),raw);
            using var sha=System.Security.Cryptography.SHA256.Create();
            UnityEngine.Debug.Log("CANONICAL_RESTORE837_FIRST_MAP savedMode=2 day="+before+" sha256="+BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","").ToLowerInvariant()+" guarded=True beforeReplacement=True");
        }
    }
    public void Committed(Sys4CanonicalUnityActivation owner)
    {
        activation=owner;elapsed.Restart();
        UnityEngine.Debug.Log("CANONICAL_RESTORE834_COMMITTED oldOwnerRetired=True firstFrameReady=True guarded=True shippingLoad=False");
    }
    public void Stopped(GameTickResult tick)=>throw new InvalidOperationException("Restored Unity gameplay stopped: "+tick.Status+"/"+tick.Trace.StopLabel);
    public void Dispose(){WriteExecutionCosts902();route?.Detach();map837?.Dispose();field855?.Dispose();workshop871?.Dispose();workshopCraft919?.Dispose();journal?.Dispose();}
    private void WriteExecutionCosts902()
    {
        if(costProbe902==null||costsWritten902)return;
        using(var file=new StreamWriter(new FileStream(Path.Combine(report,"restore902-vm-costs.tsv"),FileMode.CreateNew)))
        {
            file.WriteLine("phase\t"+Sys4VmFrameCostProbe902.Sample.Header);
            foreach(var sample in costProbe902.Samples)
                file.WriteLine((sample.Pass<=firstActiveCostPass902?"private-precommit":"active")+"\t"+sample.ToTsv());
        }
        var imageCosts=candidate?.Outcome.Client.Session.RestoreStoryGuard892?.ImageCosts917;
        if(imageCosts!=null)
        {
            using var images=new StreamWriter(new FileStream(Path.Combine(report,"restore917-image-costs.tsv"),FileMode.CreateNew));
            images.WriteLine(Sys4CanonicalImageCost917.Header);
            foreach(var sample in imageCosts.Samples)images.WriteLine(sample.ToTsv());
            UnityEngine.Debug.Log("CANONICAL_RESTORE917_IMAGES samples="+imageCosts.Samples.Count+" dropped="+imageCosts.Dropped+" numericOnly=True diagnostic=True guarded=True");
        }
        costsWritten902=true;
        UnityEngine.Debug.Log("CANONICAL_RESTORE902_COST samples="+costProbe902.Samples.Count+" privatePasses="+firstActiveCostPass902+
            " dropped="+costProbe902.Dropped+" numericOnly=True diagnostic=True guarded=True");
    }
    public void Updated(Sys4CanonicalUnityView view)
    {
        if(finished)return;lastUpdate966=view.LastUpdateMilliseconds;
        if(candidate==null||activation==null||view.LastUpdateFailed||!view.LastTick.HasValue)
            throw new InvalidOperationException("Restored Unity view/driver ownership unavailable.");
        var c=candidate.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;var t=view.LastTick.Value.Trace;updates++;
        journal?.Record(view.LastUpdateMilliseconds,view.LastVmMilliseconds,view.LastFrameMilliseconds,view.LastFrameGate!=null,
            view.LastTick.Value.Status.ToString(),t,false,view.LastFrameGate,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,vm.SceneControlState.NativeField9D73C,view.LastHostPasses);
        if(elapsed.Elapsed.TotalSeconds>15)throw new TimeoutException("Restored Unity ordinary action deadline.");
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;
        complete++;
        if(complete<=64||view.LastUpdateMilliseconds>16.67)
            costs.Add("update="+updates+" milliseconds="+view.LastUpdateMilliseconds.ToString("R",CultureInfo.InvariantCulture)+" source="+t.ActiveScriptName+" opcode="+t.StopOpcode.ToString("X")+" byte="+t.StopByteOffset);
        if(c.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Map){UpdateMap837(view,t);return;}
        if(c.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Field855){UpdateField855(t);return;}
        if(c.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871){UpdateWorkshop871(t);return;}
        if(c.Preparation834.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode){UpdateStory897(t);return;}
        bool ready=t.ActiveScriptName=="TOWN.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xBAC);
        if(route==null)
        {
            if(!ready)return;
            int L(uint at)=>vm.TryGetLocalInteger(at,out int value)?value:throw new InvalidOperationException("Town live geometry missing.");
            var point=CanonicalWorkshop674.Point(L,0,0xB,0xF,0x19F,0x203,0x267);
            route=new RouteTrace(vm);click=new RouteTableClick("Restored Unity one-day action",point,0,1,snapshot=>input=snapshot);
            click.Step(vm,route,updates,false);return;
        }
        click!.Step(vm,route,updates);
        if(!vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=before&&days!=before+1)
            throw new InvalidOperationException("Restored Unity day outcome invalid.");
        if(!armed&&ready&&click.Complete&&days==before+1)
        {s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;armed=true;return;}
        if(!armed||!ready||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        Finish837(t,days);
    }
    private void UpdateMap837(Sys4CanonicalUnityView view,Sys4VmTrace t)
    {
        var c=candidate!.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;
        if(map837==null)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Map,t))return;
            map837=new CanonicalMap681(vm,snapshot=>input=snapshot,
                name=>UnityEngine.Debug.Log("CANONICAL_RESTORE837_MAP_STAGE id="+name+" guarded=True"),_=>{},startsInMap:true);
        }
        map837.Step(t);
        if(!map837.Completed)return;
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Town||
            !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=before)
            throw new InvalidOperationException("Restored Map Mode authored town navigation changed its saved day or failed its mode transition.");
        if(!armed){s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;armed=true;return;}
        if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t)||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        if(s.RestoreFontSelection838!.Extensions.Count!=coldFontExtensions838||s.Creator.ConsumedOccurrenceCount<=coldSurfaceOccurrences842)
            throw new InvalidOperationException("Map navigation deferred font preparation or lost its canonical fresh allocator.");
        UnityEngine.Debug.Log("CANONICAL_RESTORE841_SERVICES coldFontExtensions="+coldFontExtensions838+" lateFontExtensions=0 freshAllocations="+(s.Creator.ConsumedOccurrenceCount-coldSurfaceOccurrences842)+" sameOwners=True guarded=True");
        if(!vm.DevelopmentMapSavePolicyBound849)throw new InvalidOperationException("Map navigation lacks its conditional no-write automatic-save policy.");
        UnityEngine.Debug.Log("CANONICAL_RESTORE849_SAVE_POLICY refusals="+vm.DevelopmentMapSaveRefusals681+" beforeIoGuardBound=True shippingSave=False guarded=True");
        UnityEngine.Debug.Log("CANONICAL_RESTORE837_MAP_ACTION beforeMode=2 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False");
        Finish837(t,days);
    }
    private void UpdateField855(Sys4VmTrace t)
    {
        var c=candidate!.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;
        if(field855==null)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Field855,t))return;
            var field=c.Preparation834.ReadPinnedSource788("FIELD.BIN");
            field855=new CanonicalRestoreField855(vm,field,snapshot=>input=snapshot,()=>s.RestoreNativePresents827,phase=>
            {
                if(!minimapPixels863)
                {
                    int count=0;for(int n=0;n<field855!.MinimapRecordCount;n++)if(s.Core.Registry.QueryActiveSource(checked(field855.MinimapFirstRecord+n))!=-1)count++;
                    //Same authored range validated by the pixel
                    //diagnostic; omit only diagnostic GPU readbacks here.
                    if(phase==0?count!=0:count==0)throw new InvalidOperationException("Restored Field minimap record state differs.");
                    UnityEngine.Debug.Log("CANONICAL_MINIMAP868_STATE phase="+phase+" activeRecords="+count+" diagnosticReadbacks=False guarded=True");return;
                }
                var observed=CanonicalMinimapWitness863.Capture(s,field,report,"phase"+phase);
                UnityEngine.Debug.Log("CANONICAL_MINIMAP863 stage=phase"+phase+" "+observed+" guarded=True");
                if(!observed.BackdropPresent||!observed.SavedBackdropPresent||!observed.CanvasAllWhite||
                    (phase==0? !observed.Hidden||observed.ActiveRecords!=0||!observed.CanCheckUniformBackdrop||!observed.UniformBackdrop:
                        observed.Hidden||observed.ActiveRecords<=0||observed.UniformBackdrop))
                    throw new InvalidOperationException("Restored Field intermediate minimap pixels/records did not hide and restore.");
            });
        }
        if(!field855.Completed)field855.Step(t);
        if(!field855.Completed)return;
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Field855||
            !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=before)
            throw new InvalidOperationException("Restored Field action changed its saved mode/day.");
        if(!armed){s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;armed=true;return;}
        if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Field855,t)||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        UnityEngine.Debug.Log("CANONICAL_RESTORE855_FIELD_ACTION savedMode=4 minimapToggleRestored=True daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False");
        Finish837(t,days);
    }
    private void UpdateWorkshop871(Sys4VmTrace t)
    {
        if(workshopEffects919){UpdateWorkshopEffects919(t);return;}
        var c=candidate!.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;
        if(workshop871==null)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,t))return;
            workshop871=new CanonicalRestoreWorkshop871(vm,c.Preparation834.ReadPinnedSource788("STUDIO.BIN"),snapshot=>input=snapshot,()=>s.RestoreNativePresents827);
        }
        if(!workshop871.Completed)workshop871.Step(t);
        if(!workshop871.Completed)return;
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Town||
            !vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=before)
            throw new InvalidOperationException("Restored Workshop return changed its saved day or failed its Town transition.");
        if(!armed){s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;armed=true;return;}
        if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Town,t)||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        UnityEngine.Debug.Log("CANONICAL_RESTORE873_WORKSHOP_ACTION savedMode=6 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False");
        Finish837(t,days);
    }
    private void UpdateWorkshopEffects919(Sys4VmTrace t)
    {
        var c=candidate!.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;
        int G(uint key)=>vm.TryGetGlobalInteger(key,out int value)?value:throw new InvalidOperationException("Workshop919 required field missing "+key.ToString("X"));
        if(workshopCraft919==null)
        {
            if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,t))return;
            workshopStock919=Enumerable.Range(0,2000).Select(i=>G(0x7EA4Fu+(uint)i)).ToArray();workshopMoney919=G(0x7EA39);
            Sys4Script Source(string name)=>s.Closure.Values.Single(source=>source.LogicalId==name).Script;
            var reveal=new CanonicalDevelopmentReveal651(down=>s.RestoreDeviceInput788!.QueueMouseMessage(0,down));
            var messages=new CanonicalMessageInput586(down=>s.RestoreDeviceInput788!.QueueMouseMessage(0,down));
            workshopCraft919=new CanonicalWorkshopCraft676(vm,snapshot=>input=snapshot,stage=>UnityEngine.Debug.Log("CANONICAL_WORKSHOP919_STAGE id="+stage+" guarded=True"),()=>s.RestoreNativePresents827,
                Source("SALE.BIN"),Source("ALCHEMY.BIN"),Source("STUDIO.BIN"),source=>s.Closure.Values.FirstOrDefault(x=>ReferenceEquals(x.Script,source))?.LogicalId??"",
                pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,s.RestoreDeviceInput788!.MouseBinding(0));messages.Observe(pass);},
                synthesize:true,requireTutorialConsumption:false);
            workshopCraft919.Logged=message=>UnityEngine.Debug.Log("CANONICAL_WORKSHOP919_EVENT "+message);
            workshopCraft919.Begin(t);return;
        }
        if(!workshopCraft919.Completed)workshopCraft919.Step(t);
        if(!workshopCraft919.Completed)return;
        int changed=Enumerable.Range(0,2000).Count(i=>G(0x7EA4Fu+(uint)i)!=workshopStock919![i]);
        if(workshopCraft919.CommitCount919<=0||changed<=0||G(0x7EA39)!=workshopMoney919||G(Sys4CanonicalRestoreAction829.ElapsedDays)!=before||G(0)!=Sys4CanonicalRestoreModes837.Workshop871)
            throw new InvalidOperationException("Original Workshop919 synthesis lost stock/money/day/mode accounting.");
        if(!armed){s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;armed=true;return;}
        if(!Sys4CanonicalRestoreModes837.Ready(Sys4CanonicalRestoreModes837.Workshop871,t)||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        UnityEngine.Debug.Log("CANONICAL_WORKSHOP919_EFFECT savedMode=6 afterMode=6 changedItems="+changed+" commits="+workshopCraft919.CommitCount919+
            " moneyBefore="+workshopMoney919+" moneyAfter="+G(0x7EA39)+" all2000Accounted=True daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False");
        Finish837(t,before);
    }
    // Shown lines and published pictures of the story: with the guard its own counters.
    private static int StoryTexts965(Sys4CanonicalSession s)=>s.RestoreStoryGuard892!=null?s.Core.Vm.OpaqueNativeTextReads698:((Sys4NativeAdvText)s.Core.Vm.NativeAdvText!).TimedShowCount;
    private static int StoryCaptures965(Sys4CanonicalSession s)=>s.RestoreStoryGuard892?.Captures??s.RestoreNativePresents827;
    private bool ObserveWheel966(Sys4CanonicalSession s,Sys4VmTrace t)
    {
        if(wheel966 is {Completed:true})return false;
        if(wheel966==null){if(t.StopLabel!="native-message-wait-pending")return true;Sys4CanonicalDrive964.Times(1);wheel966=new CanonicalStoryWheel966(s);}
        else
        {
            wheelUpdates966++;wheelWorst966=Math.Max(wheelWorst966,lastUpdate966);
            if(lastUpdate966>16.67){wheelSlow966++;UnityEngine.Debug.Log("CANONICAL_TEST966_SLOW part=message-log update="+wheelUpdates966+" milliseconds="+Sys4CanonicalDrive964.Ms(lastUpdate966)+" source="+t.ActiveScriptName+" byte="+t.StopByteOffset.ToString("X"));}
        }
        wheel966.Step(t);
        if(wheel966.Completed)UnityEngine.Debug.Log("CANONICAL_TEST966_LOG openedByWheel=True openMs="+Sys4CanonicalDrive964.Ms(wheel966.OpenMs)+" sameLine=True updates="+wheelUpdates966+" above16="+wheelSlow966+" worstMs="+Sys4CanonicalDrive964.Ms(wheelWorst966));
        return true;
    }
    private void UpdateStory897(Sys4VmTrace t)
    {
        var c=candidate!.Outcome.Client;var s=c.Session;var vm=s.Core.Vm;var guard=s.RestoreStoryGuard892;
        if(guard!=null&&(!guard.Owns(s)||vm.OpaqueNativePresentation698?.Invoke()!=true))throw new InvalidOperationException("Adopted story presentation guard changed.");
        if(WheelRequested966&&ObserveWheel966(s,t))return;
        if(!storyQueued897&&t.StopLabel=="native-message-wait-pending")
        {
            if(vm.NativeMessageWaitCompletions!=storyBefore897||vm.MouseRegionState.ActiveRegionIndex!=-1)
                throw new InvalidOperationException("Adopted story dialogue/input boundary changed.");
            if(guard==null&&wheel966==null)Sys4CanonicalDrive964.Times(1); // 965: the loaded line is shown and waits for its click.
            s.RestoreDeviceInput788!.QueueMouseMessage(0,true);s.RestoreDeviceInput788.QueueMouseMessage(0,false);storyQueued897=true;
            s.BeginNextNativeRestoreWitness829();mark=s.RestoreNativePresents827;return;
        }
        if(vm.NativeMessageWaitCompletions>storyBefore897+1)throw new InvalidOperationException("One adopted story click acknowledged multiple messages.");
        bool choice=t.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xCC8);
        bool dialogue=StoryTexts965(s)>storyTextBefore897&&t.StopLabel=="native-message-wait-pending";
        if(!storyQueued897||vm.NativeMessageWaitCompletions!=storyBefore897+1||!(choice||dialogue)||s.RestoreNativePresents827<=mark||s.RestoreFirstFrame828.Length==0)return;
        if(!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalStoryRestoreProfile891.Mode||!vm.TryGetGlobalInteger(Sys4CanonicalRestoreAction829.ElapsedDays,out int days)||days!=storyExpectedAfterDay916||StoryCaptures965(s)<=storyCaptureMark897)
            throw new InvalidOperationException("Adopted story saved mode/day/live capture owner changed.");
        UnityEngine.Debug.Log("CANONICAL_RESTORE897_STORY_ACTION savedMode=1 before="+storyBefore897+" after="+vm.NativeMessageWaitCompletions+
            " outcome="+(choice?"authored-choice-wait":"next-dialogue-wait")+" captures="+StoryCaptures965(s)+" ordinaryInput=True livePublisherGuarded="+(guard!=null)+" sceneReadback=False guarded=True shippingLoad=False");
        Finish837(t,days);
    }
    private void Finish837(Sys4VmTrace t,int days)
    {
        var c=candidate!.Outcome.Client;var s=c.Session;
        if(c.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Town&&Sys4CanonicalFrameCapture944Probe.Requested)
            Sys4CanonicalFrameCapture944Probe.Record(c,report,"after",days);
        finished=true;route?.Detach();map837?.Dispose();field855?.Dispose();workshop871?.Dispose();workshopCraft919?.Dispose();journal?.Dispose();
        WriteExecutionCosts902();
        var raw=s.RestoreFirstFrame828.ToArray();string hash;
        using(var sha=System.Security.Cryptography.SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","").ToLowerInvariant();
        if(report.Length!=0)
        {
            if(c.Preparation834.SavedMode834!=Sys4CanonicalStoryRestoreProfile891.Mode)
                using(var f=new FileStream(Path.Combine(report,"restore834.rgba"),FileMode.CreateNew))f.Write(raw,0,raw.Length);
            File.WriteAllLines(Path.Combine(report,"restore834-complete-costs.txt"),costs);
        }
        long publications=candidate.Prepared.Presenter.Publication.PublishedFrames;
        int ordinal=c.Game.NativeInputOrdinal;
        UnityEngine.Debug.Log("CANONICAL_RESTORE834_OUTCOME before="+before+" after="+days+" updates="+updates+" complete="+complete+" ordinal="+ordinal+
            " publications="+publications+" source="+t.ActiveScriptName+" opcode="+t.StopOpcode.ToString("X")+" byte="+t.StopByteOffset+" sha256="+hash+
            " milliseconds="+elapsed.Elapsed.TotalMilliseconds.ToString("R",CultureInfo.InvariantCulture)+" ordinaryUnityUpdate=True guarded=True shippingLoad=False");
        Sys4CanonicalFieldDevelopment.CloseSaves956(); // Writes the shared files while the session lives; nothing without that flag.
        activation.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729)throw new InvalidOperationException("Restored activated hosts did not retire.");
        UnityEngine.Debug.Log("CANONICAL_RESTORE834_COMPLETE newOwnerRetired=True soundRetired=True timingRetired=True guarded=True shippingLoad=False");
    }
}
}
#endif
