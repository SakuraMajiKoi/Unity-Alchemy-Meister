#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime.Fixtures;
using UnityEngine;
namespace Kamidori.Runtime
{
// Opt-in authored startup driver. Normal native startup/default selection stays
// independent. No checkpoint is read, restored or constructed by this provider.
internal static class Sys4CanonicalFieldDevelopment
{
    private static Sys4CanonicalBootstrapClient client=null!;
    private static Sys4CanonicalUnityActivation.Prepared prepared=null!;
    private static Sys4NativeDeviceInput device=null!;
    private static Sys4CanonicalDevelopmentInput input=null!;
    private static Sys4CanonicalUnityLiveInput? live;
    private static CanonicalFieldInitialization642 controller=null!;
    private static Sys4InputSnapshot staged=Sys4InputSnapshot.AvailableIdle;
    private static bool handedOff,reference;
    private static bool partySmokeRequested,partyActionsRequested,missionRequested,infoRequested,controlsRequested,configRequested,saveRequested,saveEventsWritten,configEventsWritten,infoEventsWritten,referenceWritten,partyEventsWritten,missionEventsWritten;
    private static CanonicalPartySmoke652? partySmoke;
    private static CanonicalMission659? mission;
    private static CanonicalInfo660? info;
    private static CanonicalFieldControls661? controls;
    private static CanonicalConfig662? config;
    private static CanonicalSave663? saveDiagnostic;
    private static Sys4CanonicalFontSelection? fontSelection;
    // 665 Debug Field Map entry (authored TITLE debug branch; Doc/DebugFieldMap665.md).
    private static Sys4CanonicalDebugFieldEntry.Variant? debugMap;
    private static bool debugWritten;
    private static int oldTarget,oldVsync;
    private static string reportDirectory="";
    private static int fieldPublicationBefore=-1;
    private static int arrivalPublication=-1;
    private static IntPtr ownedWindow;
    private static readonly Stopwatch elapsed=new();
    private static long lastDiagnosticMilliseconds;
    [DllImport("user32.dll")]private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    private delegate bool ThreadWindow(IntPtr window,IntPtr argument);
    [DllImport("user32.dll")]private static extern bool EnumThreadWindows(uint thread,ThreadWindow callback,IntPtr argument);
    [StructLayout(LayoutKind.Sequential)]private struct ClientRect{internal int left,top,right,bottom;}
    [DllImport("user32.dll")]private static extern bool GetClientRect(IntPtr window,out ClientRect rectangle);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        var args=Environment.GetCommandLineArgs();
        if(Array.IndexOf(args,"--canonical-field-development")<0)return;
        reference=Array.IndexOf(args,"--canonical-field-reference")>=0;
        partyActionsRequested=Array.IndexOf(args,"--canonical-field-party-actions")>=0;
        partySmokeRequested=partyActionsRequested||Array.IndexOf(args,"--canonical-field-party-smoke")>=0;
        missionRequested=Array.IndexOf(args,"--canonical-field-mission")>=0;
        infoRequested=Array.IndexOf(args,"--canonical-field-info")>=0;
        controlsRequested=Array.IndexOf(args,"--canonical-field-controls")>=0;
        configRequested=Array.IndexOf(args,"--canonical-field-config")>=0;
        saveRequested=Array.IndexOf(args,"--canonical-field-save")>=0;
        if(Array.IndexOf(args,"--canonical-field-debug-map-shina")>=0)debugMap=Sys4CanonicalDebugFieldEntry.Variant.DungeonShina;
        else if(Array.IndexOf(args,"--canonical-field-debug-map")>=0)debugMap=Sys4CanonicalDebugFieldEntry.Variant.Dungeon;
        var at=Array.IndexOf(args,"--canonical-field-report");
        if(at>=0){if(at+1>=args.Length)throw new ArgumentException("FIELD report directory required.");reportDirectory=Path.GetFullPath(args[at+1]);}
        if((reference||partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested)&&reportDirectory.Length==0)throw new ArgumentException("Reference/menu diagnostics require a fresh report directory.");
        if(reference&&debugMap!=null)throw new ArgumentException("Reference observation follows the ordinary New Game route only.");
        if(reference&&(partySmokeRequested||missionRequested||infoRequested||controlsRequested||configRequested))throw new ArgumentException("Reference observation and menu smoke profiles are separate.");
        Application.runInBackground=true;
        Sys4CanonicalFrontendSelection.Configure(Prepare);
    }
    private sealed class UnusedBgm:ISys4NativeBgmFadeBackend
    {
        private static Exception Denied()=>new InvalidOperationException("Development FIELD requires the shared native Sound owner.");
        public int ReadStoredBaseVolume()=>throw Denied();public bool IsPlaying()=>throw Denied();
        public void SetBaseAndPhysicalVolume(int x)=>throw Denied();public void StoreBaseVolume(int x)=>throw Denied();
        public void ApplyPhysicalVolume(int x)=>throw Denied();public void Start(int id,int mode)=>throw Denied();public void Stop()=>throw Denied();
    }
    // Opaque numeric diagnostic of the last unprepared ADV draw unit; no character content.
    private static string AdvUnprepared()
    {
        try
        {
            var text=client?.Prepared.Adv?.Text;
            return text==null||text.UnpreparedNode<0?"":" advUnpreparedNode="+text.UnpreparedNode+" unitBytes="+text.UnpreparedUnitBytes;
        }
        catch(InvalidOperationException){return "";}
    }
    private static IntPtr OwnedWindow()
    {
        using var process=Process.GetCurrentProcess();process.Refresh();var handle=process.MainWindowHandle;
        bool Owned(IntPtr candidate)=>candidate!=IntPtr.Zero&&GetWindowThreadProcessId(candidate,out var owner)!=0&&owner==(uint)process.Id;
        if(Owned(handle))return handle;
        // Process.MainWindowHandle excludes hidden batch windows. Read only
        // this process's thread windows; never inspect/focus another app.
        var candidates=new HashSet<IntPtr>();
        ThreadWindow visit=(candidate,_)=>{if(Owned(candidate)&&GetClientRect(candidate,out var rect)&&rect.right-rect.left==Screen.width&&rect.bottom-rect.top==Screen.height)candidates.Add(candidate);return true;};
        foreach(ProcessThread thread in process.Threads){using(thread)EnumThreadWindows((uint)thread.Id,visit,IntPtr.Zero);}
        if(candidates.Count==1)foreach(var candidate in candidates)return candidate;
        throw new InvalidOperationException("Canonical development requires one unambiguous process-owned player window; matching client areas="+candidates.Count);
    }
    private static Sys4CanonicalUnityActivation.Prepared Prepare()
    {
        var root=WorkspaceContentRoot.Resolve(Application.dataPath,File.Exists);
        if(reportDirectory.Length!=0)
        {
            var allowed=Path.GetFullPath(Path.Combine(root,"../Tools/Artifacts/Frontend576"))+Path.DirectorySeparatorChar;
            if(!reportDirectory.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||Directory.Exists(reportDirectory))throw new InvalidOperationException("Fresh workspace FIELD report directory required.");
            Directory.CreateDirectory(reportDirectory);
        }
        var window=ownedWindow=OwnedWindow();device=new Sys4NativeDeviceInput(false,false);input=new Sys4CanonicalDevelopmentInput(device);
        var host=new Sys4CanonicalBootstrapClient.Host {
            DeviceInput=input,FallbackBgm=new UnusedBgm(),RangeHost=Sys4CanonicalSetupRange.Create,
            SoundWindow=window,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
            Development=new Sys4CanonicalDevelopmentProfile(0,16,!reference,"Explicit paired constructor input0/pass16; authored route and unrecorded development clock; not native timing acceptance",recordInitializationObservations:false){DebugFieldScript=debugMap is {} v?Sys4CanonicalDebugFieldEntry.Of(v).Script:0},
            OriginProvenance="Development paired constructor RNG input0; no transplanted game state",
            InputProvenance="Authored route initialization then real local Unity player input; no global input",
            RangeProvenance="Shared setup range replaced by canonical native device range"
        };
        Sys4CanonicalRuntimeFiles.LoadMovieVideo657(Path.Combine(Application.streamingAssetsPath,Sys4CanonicalRuntimeFiles.MovieVideo657Directory)).Configure(host);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Original Game"),Path.Combine(root,"Mods"),Path.Combine(root,"Remaster"));
        oldTarget=Application.targetFrameRate;oldVsync=QualitySettings.vSyncCount;
        if(!reference){Application.targetFrameRate=-1;QualitySettings.vSyncCount=0;}
        elapsed.Restart();
        try{return PrepareOwned(vfs,host);}catch{Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;throw;}
    }
    private static Sys4CanonicalUnityActivation.Prepared PrepareOwned(IReadOnlyVfs vfs,Sys4CanonicalBootstrapClient.Host host)
    {
        prepared=Sys4CanonicalUnityBootstrap.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FieldDevelopment,250000,int.MaxValue,
            ()=>input.Observe(handedOff?live!.Capture():staged),
            ()=>{controls?.Dispose();saveDiagnostic?.Dispose();config?.Dispose();info?.Dispose();mission?.Dispose();partySmoke?.Dispose();controller?.Dispose();live?.Dispose();Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;},
            tick=>throw new InvalidOperationException("Canonical development session stopped: "+tick.Status+" reason="+tick.Trace.StopReason+" script="+tick.Trace.ActiveScriptId+" opcode="+tick.Trace.StopOpcode.ToString("X")+" offset="+tick.Trace.StopByteOffset.ToString("X")+" label="+tick.Trace.StopLabel+AdvUnprepared()),
            Observe,()=>{
                if(handedOff)live!.Sample();
                else client.DevelopmentTiming!.BeginInitializationPass(client.Game.CanonicalWorkPending,client.Prepared.Movies!.Runtime.HasPendingHostWork);
            },interactiveLifetime:true);
        try{
        client=(Sys4CanonicalBootstrapClient)prepared.Client;
        // 663 listing-only Save/Load: SAVE17529 may run with a read-only 0x1A0 owner on the workspace save root.
        // The live input gate (Sys4CanonicalDevelopmentInput) passes only page tabs, cancel and right click inside
        // SAVE; this pre-effect guard is the hard backup for every save/load/slot/thumbnail operation and every
        // commit/confirm path (Doc/Game Systems/SaveScreenListing-Claude-2026-10-20.md).
        var vm=client.Prepared.Core.Vm;
        var field=client.Prepared.Closure[17735].Script;
        if(!client.Prepared.Closure.TryGetValue(17529,out var saveEntry))throw new InvalidOperationException("SAVE17529 is not in the prepared closure.");
        var save=Sys4CanonicalSaveListingGuard.ValidateSource(field,saveEntry);
        // Same workspace save root as TitleAssetResolver.ResolveWorkspaceSaveDirectory (the only writable root; read here only).
        vm.AttachNativeSaveListing(new Sys4NativeSaveListing(Path.Combine(WorkspaceContentRoot.Resolve(Application.dataPath,File.Exists),"Saves")));
        input.EnableSaveListing(save);
        // 664 development font selection: CONFIG2 font chooser (SELFONT17647) faces are prepared at selection time (user decision 2026-10-20).
        {
            var session=client.Prepared;
            if(session.Fonts==null||session.Direct==null||!client.Prepared.Closure.TryGetValue(Sys4CanonicalFontSelection.SelFont,out var selfont))
                throw new InvalidOperationException("Font selection requires the prepared font session, direct text and SELFONT17647.");
            fontSelection=new Sys4CanonicalFontSelection(vm,session.Fonts,session.Direct,session.Adv,selfont.Script)
                {Logged=e=>UnityEngine.Debug.Log("CANONICAL_FONT_SELECTION_EXTENSION "+e)};
        }
        if(!field.TryGetInstruction(0x31528,out var publication)||publication.Opcode!=0x20C)
            throw new InvalidOperationException("Development FIELD publication source contract changed.");
        vm.ManagedInstruction+=(script,instruction)=>{
            if(ReferenceEquals(script,save)&&Sys4CanonicalSaveListingGuard.Forbidden(instruction))
                throw new InvalidOperationException("Development SAVE listing guard failed closed before authored effects: opcode 0x"+instruction.Opcode.ToString("X")+" at 0x"+instruction.ByteOffset.ToString("X"));
            if(ReferenceEquals(script,field)&&ReferenceEquals(instruction,publication)&&arrivalPublication>=0)
                fieldPublicationBefore=prepared.Presenter.Publication.PublishedFrames;
        };
        if(debugMap is {} variant)
        {
            var entry=Sys4CanonicalDebugFieldEntry.Of(variant);
            if(!client.Prepared.Closure.TryGetValue(Sys4CanonicalDebugFieldEntry.Title,out var title)||!client.Prepared.Closure.TryGetValue(entry.Script,out var debugScript))
                throw new InvalidOperationException("Debug FIELD entry requires TITLE and the debug script in the prepared closure.");
            Sys4CanonicalDebugFieldEntry.ValidateSource(title,debugScript,variant);
        }
        controller=new CanonicalFieldInitialization642(client,device,snapshot=>staged=snapshot,!reference,debugMap);
        if(reportDirectory.Length!=0)
        {
            string N(double value)=>value.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
            var session=client.Prepared;
            using var timings=new StreamWriter(new FileStream(Path.Combine(reportDirectory,"preparation-timing.txt"),FileMode.CreateNew));
            timings.WriteLine("totalSetupMs="+N(elapsed.Elapsed.TotalMilliseconds));timings.WriteLine("fontClosureMs="+N(session.Fonts?.ClosureMilliseconds??0));
            timings.WriteLine("directPlannerMs="+N(session.Direct?.PlannerMilliseconds??0));timings.WriteLine("directPacketsMs="+N(session.Direct?.PacketsMilliseconds??0));
            timings.WriteLine("directProfilesMs="+N(session.Direct?.ProfilesMilliseconds??0));timings.WriteLine("directTotalMs="+N(session.Direct?.TotalMilliseconds??0));
            timings.WriteLine("advSc0000Ms="+N(session.Adv?.Sc0000Milliseconds??0));
            timings.WriteLine("configImagesMs="+N(session.ConfigImagesMilliseconds)+" configReused="+(session.ConfigImages?.Reused??false)+" configPixels="+(session.ConfigImages?.Pixels??0));
            timings.WriteLine("saveImagesMs="+N(session.SaveImagesMilliseconds)+" saveReused="+(session.SaveImages?.Reused??false)+" savePixels="+(session.SaveImages?.Pixels??0));
            if(session.Adv is {} adv)timings.WriteLine("advPartyMs="+N(adv.PartyMilliseconds)+" partyShows="+adv.PartyShows+" partyRefused="+adv.PartyRefused+" partyRuby="+adv.PartyRuby+" partyRubyRefused="+adv.PartyRubyRefused+" partyNodes="+string.Join(",",adv.PartyNodes)+" packets="+adv.PartyPackets+" reasons="+string.Join(";",adv.PartyReasons));if(session.Direct is {} direct)timings.WriteLine("directInfoUnresolved="+string.Join(",",direct.Consumers.Where(c=>c.NumericId is >=17656 and <=17663 or 17528).Select(c=>c.NumericId+":"+c.Unresolved)));if(session.Direct is {} directConfig)timings.WriteLine("directConfigUnresolved="+string.Join(",",directConfig.Consumers.Where(c=>c.NumericId is >=17638 and <=17642 or 17530).Select(c=>c.NumericId+":"+c.Unresolved)));timings.WriteLine("infoImagesMs="+N(session.InfoImagesMilliseconds)+" infoPrepared="+(session.InfoImages?.Prepared??0)+" infoReused="+(session.InfoImages?.Reused??0)+" infoPixels="+(session.InfoImages?.Pixels??0)+" infoAppendUnprepared="+(session.InfoImages?.AppendUnprepared.Count??0));timings.WriteLine("preloadMs="+N(session.PreloadMilliseconds));
            timings.WriteLine("scope=Existing preparation counters; overlapping stages are not additive; no gameplay/frame performance acceptance.");
        }
        UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_PREPARED setupMs="+elapsed.Elapsed.TotalMilliseconds);
        return prepared;
        }catch(Exception setup){
            try{prepared.Game.EndCanonicalSession();prepared.Presenter.Dispose();prepared.Client.Dispose();prepared.ReleaseBorrowed();}
            catch(Exception cleanup){throw new AggregateException("Development post-bootstrap setup failed; native dependencies retained.",setup,cleanup);}
            throw;
        }
    }
    private static void Capture(string label)
    {
        var frame=prepared.Presenter.CurrentFrame??throw new InvalidOperationException("Menu capture requires complete owned frame.");
        using var file=new FileStream(Path.Combine(reportDirectory,label+".png"),FileMode.CreateNew);var bytes=frame.EncodeToPNG();file.Write(bytes,0,bytes.Length);
    }
    private static void WriteEvents(string name,IEnumerable<string> events)
    {using var file=new StreamWriter(new FileStream(Path.Combine(reportDirectory,name),FileMode.CreateNew));foreach(var item in events)file.WriteLine(item);}
    private static void Observe(Sys4CanonicalUnityView view)
    {
        view.DevelopmentInitializing=!handedOff;
        if(view.LastUpdateFailed||!view.LastTick.HasValue)throw new InvalidOperationException("Canonical development Update failed.");
        var tick=view.LastTick.Value;var trace=tick.Trace;
        if(handedOff)return;
        controller.Observe(trace);
        if(partySmoke!=null&&!partySmoke.Completed)partySmoke.Step(trace);
        else if(mission!=null&&!mission.Completed)mission.Step(trace);
        else if(info!=null&&!info.Completed)info.Step(trace);
        else if(config!=null&&!config.Completed)config.Step(trace);
        else if(saveDiagnostic!=null&&!saveDiagnostic.Completed)saveDiagnostic.Step(trace);
        else if(controls!=null&&!controls.Completed)controls.Step(trace);
        // Explicit report sessions only: bounded metadata heartbeat makes a
        // stalled diagnostic actionable without dumping dialogue or images.
        if(reportDirectory.Length!=0&&elapsed.ElapsedMilliseconds-lastDiagnosticMilliseconds>=5000)
        {
            lastDiagnosticMilliseconds=elapsed.ElapsedMilliseconds;
            UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_PROGRESS elapsedMs="+lastDiagnosticMilliseconds+" stage="+controller.Stage+" menu="+(controls?.DiagnosticStage??saveDiagnostic?.DiagnosticStage??config?.DiagnosticStage??info?.DiagnosticStage??mission?.DiagnosticStage??partySmoke?.DiagnosticStage)+
                " script="+trace.ActiveScriptId+" offset="+trace.StopByteOffset.ToString("X")+" stop="+trace.StopLabel+
                " publications="+prepared.Presenter.Publication.PublishedFrames+" reveals="+controller.RevealClicks+
                (Sys4CanonicalDiagnosticQuiet.Active?" quietHideCalls="+Sys4CanonicalDiagnosticQuiet.HideCalls+" quietAudio="+Sys4CanonicalDiagnosticQuiet.AudioStatus+" quietHelperSessionsMuted="+Sys4CanonicalDiagnosticQuiet.HelperSessionsMuted:""));
        }
        if(controller.Completed&&arrivalPublication<0)arrivalPublication=prepared.Presenter.Publication.PublishedFrames;
        var vm=client.Prepared.Core.Vm;var timer=vm.TimerState;
        if(!controller.Completed||client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||
            !vm.IsExecutingScript(client.Prepared.Closure[17735].Script)||trace.StopByteOffset!=0x5284||trace.StopOpcode!=0xC8||
            !Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(reference,timer.HasYieldRequest,timer.NativeSleepPending,timer.NativeShortSleepPending)||vm.NativeHostCallbackActive)return;
        if(fieldPublicationBefore<arrivalPublication||prepared.Presenter.Publication.PublishedFrames<=fieldPublicationBefore)return;
        if(prepared.Presenter.CurrentFrame==null)throw new InvalidOperationException("FIELD input readiness lacks complete presentation.");
        if(!referenceWritten&&reportDirectory.Length!=0)
        {CanonicalFieldReference642.Write(reportDirectory,client,trace,prepared.Presenter,reference,elapsed.Elapsed.TotalMilliseconds);referenceWritten=true;}
        if(debugMap!=null&&!debugWritten)
        {
            debugWritten=true;
            UnityEngine.Debug.Log("CANONICAL_DEBUG_FIELD_READY variant="+debugMap+" "+string.Join(" | ",controller.DebugEvents));
            if(reportDirectory.Length!=0){WriteEvents("debug-field-events.txt",controller.DebugEvents);Capture("debug-field-ready");}
        }
        if(reference)
        {
            controller.Dispose();view.enabled=false;
            UnityEngine.Debug.Log("CANONICAL_FIELD_REFERENCE_READY elapsedMs="+elapsed.Elapsed.TotalMilliseconds+"; read-only observation; no live handoff");return;
        }
        input.EnableFieldGuard(vm,client.Prepared.Closure[17735].Script);
        if(partyActionsRequested)CanonicalPartyActions654.ValidateClosure(client.Prepared.Closure);
        if(partySmokeRequested)
        {
            if(partySmoke==null)
            {
                partySmoke=new CanonicalPartySmoke652(vm,client.Prepared.Closure[17735],client.Prepared.Closure[17527],client.Prepared.Closure[17507],snapshot=>staged=snapshot,
                    ()=>prepared.Presenter.Publication.PublishedFrames,Capture,verifyActions:partyActionsRequested);
                partySmoke.Begin(trace);return;
            }
            if(!partySmoke.Completed)return;
            if(!partyEventsWritten){WriteEvents("party-smoke-events.txt",partySmoke.Events);partyEventsWritten=true;}
        }
        // 659 Mission (FIELD focus11 → AIM17524) runs after Party when both are requested,
        // so it observes the font/texture state FELLOW leaves on the same VM.
        if(missionRequested)
        {
            if(mission==null)
            {
                mission=new CanonicalMission659(vm,client.Prepared.Closure[17735],client.Prepared.Closure[17524],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture);
                mission.Begin(trace);return;
            }
            if(!mission.Completed)return;
            if(!missionEventsWritten){WriteEvents("mission-events.txt",mission.Events);missionEventsWritten=true;}
        }
        // 660 Info (FIELD focus12 → INFO17528 pages 1..8) after Party/Mission when requested.
        if(infoRequested)
        {
            if(info==null)
            {
                var c=client.Prepared.Closure;
                info=new CanonicalInfo660(vm,c[17735],c[CanonicalInfo660.Info],CanonicalInfo660.Pages.Select(id=>c[id]).ToArray(),id=>c.TryGetValue(id,out var r)?r:null,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture);
                info.Begin(trace);return;
            }
            if(!info.Completed)return;
            if(!infoEventsWritten){WriteEvents("info-events.txt",info.Events);infoEventsWritten=true;}
        }
        // 662 Config (FIELD focus15 → CONFIG17530 pages 1..5) after Info, before the turn-advancing controls, when requested.
        if(configRequested)
        {
            if(config==null)
            {
                var c=client.Prepared.Closure;var sound=client.Sound??throw new InvalidOperationException("Config diagnostic requires the shared native Sound owner.");
                config=new CanonicalConfig662(vm,c[17735],c[CanonicalConfig662.Config],CanonicalConfig662.Pages.Select(id=>c[id]).ToArray(),id=>c.TryGetValue(id,out var r)?r:null,
                    sound.Protocol,sound.Se,snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture,()=>fontSelection?.Extensions.Count??0);
                config.Begin(trace);return;
            }
            if(!config.Completed)return;
            if(!configEventsWritten){WriteEvents("config-events.txt",config.Events);configEventsWritten=true;}
        }
        // 663 listing-only Save then Load (FIELD focus13/14 → SAVE17529) after Config, before the controls, when requested.
        if(saveRequested)
        {
            if(saveDiagnostic==null)
            {
                var c=client.Prepared.Closure;var listing=vm.NativeSaveListing as Sys4NativeSaveListing??throw new InvalidOperationException("Save diagnostic requires the read-only listing owner.");
                saveDiagnostic=new CanonicalSave663(vm,c[17735],c[CanonicalSave663.Save],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,()=>input.DeniedGestures,()=>listing.Queries,Capture);
                saveDiagnostic.Begin(trace);return;
            }
            if(!saveDiagnostic.Completed)return;
            if(!saveEventsWritten){WriteEvents("save-events.txt",saveDiagnostic.Events);saveEventsWritten=true;}
        }
        // 661 FIELD map controls (focus 16..21, then turn advance 9) after the menus when requested.
        if(controlsRequested)
        {
            if(controls==null)
            {
                var c=client.Prepared.Closure;
                var reveal=new CanonicalDevelopmentReveal651(down=>device.QueueMouseMessage(0,down));var messages=new CanonicalMessageInput586(down=>device.QueueMouseMessage(0,down));
                controls=new CanonicalFieldControls661(vm,c[17735],c[17466],snapshot=>staged=snapshot,()=>prepared.Presenter.Publication.PublishedFrames,Capture,
                    pass=>{if(vm.NativeAdvText is Sys4NativeAdvText adv)reveal.Observe(pass.StopLabel,pass.StopOpcode,adv.TimedShowCount,adv.Native59394,vm.NativeHostFlagsA5198,device.MouseBinding(0));messages.Observe(pass);},
                    ()=>"reveal"+reveal.Clicks+"/message"+messages.Clicks);
                controls.Begin(trace);return;
            }
            if(!controls.Completed)return;
            WriteEvents("controls-events.txt",controls.Events);
        }
        device.CaptureMouseLevels(false,false,false);device.CaptureKeyboard(0,0);device.ConsumeEdges();vm.FlushNativeInput();
        controller.Dispose();live=new Sys4CanonicalUnityLiveInput(ownedWindow,device);
        input.AttachLive(live.DeviceInput,vm,client.Prepared.Closure[17735].Script);
        client.DevelopmentTiming!.CompleteInitialization(timer);client.Game.StopRecordingCanonicalDevelopmentInputs();
        handedOff=true;view.DevelopmentInitializing=false;
        Application.targetFrameRate=oldTarget;QualitySettings.vSyncCount=oldVsync;
        UnityEngine.Debug.Log("CANONICAL_FIELD_DEVELOPMENT_READY elapsedMs="+elapsed.Elapsed.TotalMilliseconds+" revealClicks="+controller.RevealClicks+" guardConfirmations="+input.GuardConfirmations+"; real local input; Save/Load disabled; user owns lifetime");
    }
}
}
#endif
