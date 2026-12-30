#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
internal static partial class Sys4CanonicalFieldDevelopment
{
    private static bool restoreStartupTest836,restoreStartupLegacy836,restoreStartupReady836;
    private static bool restorePreferences922,restorePreferenceChanged922;
    private static bool restoreMessagePreference930,restoreMessageChanged930;
    private static bool secondLoad932Requested;
    private static bool repeatedLoadUser933;
    private static int restoreMessageBefore930;
    private static int restorePreferenceBefore922,restorePreferenceExpected922;
    private static string restoreStartupSource836="";
    private static bool restoreMap837,restoreField855,restoreWorkshop873,restoreStory888,restoreStory897,sceneSafety964,restoreStory911,restoreStory916;
    private static int? originalSlot946;
    private static Sys4CanonicalLoadAdmission946? admission946;
    private static int RestoreSlot837=>OwnSlots956?ownSlot956:originalSlot946??(restoreStory916?Sys4CanonicalStoryRequest916.Slot:restoreStory911?Sys4CanonicalStoryRequest911.Slot:restoreStory888||restoreStory897?Sys4CanonicalLoadCaller736.SafeStorySlot888:restoreWorkshop873?Sys4CanonicalLoadCaller736.SafeWorkshopSlot873:restoreField855?Sys4CanonicalLoadCaller736.SafeFieldSlot855:restoreMap837?Sys4CanonicalLoadCaller736.SafeMapSlot837:Sys4CanonicalLoadCaller736.SafeTownSlot);
    // Guarded diagnostic counterpart of the manual branch. Before handoff it
    // follows that branch exactly;after visible TITLE it injects snapshots
    // through the same capture/admission path while retaining real window bind.
    // Options of player tests only: a wait at the Title before the driver's first click, and the disclaimer in real time as a person has it.
    private const string TitleHold966="--canonical-title-hold966",RealTime966="--canonical-start966-real-time";private const int TitleHoldMilliseconds966=5000;
    private static System.Diagnostics.Stopwatch? titleHeld966;
    private static bool ObserveManualStartup836(Sys4CanonicalUnityView view)
    {
        if(!restoreStartupTest836||!view.LastTick.HasValue)return false;
        var t=view.LastTick.Value.Trace;
        if(restoreStartupSource836!=t.ActiveScriptName)
        {
            restoreStartupSource836=t.ActiveScriptName;
            UnityEngine.Debug.Log("CANONICAL_MANUAL836_STAGE source="+t.ActiveScriptName+" opcode="+t.StopOpcode.ToString("X")+" byte="+t.StopByteOffset+
                " initializing="+view.DevelopmentInitializing+" handedOff="+handedOff+" publications="+prepared.Presenter.Publication.PublishedFrames+" legacy="+restoreStartupLegacy836+" guarded=True");
        }
        if(!handedOff)return false;
        if(!restoreStartupReady836)
        {
            if(t.ActiveScriptName!="TITLE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(t,1052)||view.DevelopmentInitializing||prepared.Presenter.CurrentFrame==null)
                return true;
            restoreStartupReady836=true;
            if(restoreMessagePreference930)
            {
                if(restoreMessageChanged930||reportDirectory.Length==0)
                    throw new InvalidOperationException("Message930 requires one guarded live Title owner and report root.");
                var vm=client.Prepared.Core.Vm;restoreMessageBefore930=vm.MessageWindowAlpha;
                if(restoreMessageBefore930==Sys4CanonicalMessagePreference930.Alpha)
                    throw new InvalidOperationException("Message930 requires a distinct nondefault alpha witness.");
                vm.MessageWindowAlpha=Sys4CanonicalMessagePreference930.Alpha;
                restoreMessageChanged930=true;
                UnityEngine.Debug.Log("CANONICAL_MESSAGE930_CHANGED before="+restoreMessageBefore930+" changed="+vm.MessageWindowAlpha+" sameLiveTitleOwner=True diagnosticPreference=True configMouseInput=False diskWrite=False guarded=True");
            }
            if(restorePreferences922)
            {
                if(restorePreferenceChanged922||reportDirectory.Length==0||client.Sound==null)
                    throw new InvalidOperationException("Sound922requires one live guarded Title/global settings owner and report root.");
                var vm=client.Prepared.Core.Vm;var sound=client.Sound;
                restorePreferenceBefore922=sound.Protocol.Master530;
                restorePreferenceExpected922=restorePreferenceBefore922==Sys4CanonicalSoundPreferenceRequest922.MutePreset?
                    Sys4CanonicalSoundPreferenceRequest922.LowPreset:Sys4CanonicalSoundPreferenceRequest922.MutePreset;
                if(!vm.AudioState.TrySetNativeVolumeBank(Sys4CanonicalSoundPreferenceRequest922.MasterBank,restorePreferenceExpected922)||
                    sound.Protocol.Master530!=restorePreferenceExpected922||!vm.AudioState.TryGetNativeVolumeBank(Sys4CanonicalSoundPreferenceRequest922.MasterBank,out int query)||query!=restorePreferenceExpected922)
                    throw new InvalidOperationException("Sound922existing native setting dispatch didnotchange the actual live Title owner.");
                restorePreferenceChanged922=true;
                UnityEngine.Debug.Log("CANONICAL_PREFERENCES922_CHANGED key=sound_Volume0 before="+restorePreferenceBefore922+" changed="+restorePreferenceExpected922+" nativeSetter=True sameLiveSound=True diskWrite=False guarded=True");
            }
            UnityEngine.Debug.Log("CANONICAL_MANUAL836_TITLE_READY visible=True initializing=False inputHandedOff=True manualStartupBranch=True guarded=True");
            LoadAhead966();if(Array.IndexOf(Environment.GetCommandLineArgs(),TitleHold966)>=0)titleHeld966=System.Diagnostics.Stopwatch.StartNew();
        }
        if(sharedTitle926Requested){ObserveSharedTitle926(view,t);return true;}
        if(titleHeld966!=null)
        {
            // Player test: as long at the Title as a person may need before the first click; the work that the ready Title starts runs meanwhile.
            if(titleHeld966.ElapsedMilliseconds<TitleHoldMilliseconds966)return true;
            double held=titleHeld966.Elapsed.TotalMilliseconds;titleHeld966=null;
            UnityEngine.Debug.Log("CANONICAL_TEST966_TITLE engineStartToTitleMs="+Sys4CanonicalDrive964.Ms(UnityEngine.Time.realtimeSinceStartupAsDouble*1000-held)+
                " processStartToTitleMs="+Sys4CanonicalDrive964.Ms((DateTime.Now-System.Diagnostics.Process.GetCurrentProcess().StartTime).TotalMilliseconds-held)+" heldMs="+Sys4CanonicalDrive964.Ms(held)+" ahead=["+Sys4CanonicalLoadAhead965.Done966+"]");
        }
        if(DriveNewGame974(view,t))return false; // The rest of the pass is that of a player's New Game.
        if(titleLoad734==null)
        {
            titleLoad734=new CanonicalTitleLoad734(client,snapshot=>staged=snapshot);
            titleLoad736=new CanonicalTitleLoad736(client.Prepared.Core.Vm,input,snapshot=>staged=snapshot,false,message=>UnityEngine.Debug.Log(message),RestoreSlot837);
        }
        titleLoad734.Observe(t);
        if(!thumbnail735Poll&&t.ActiveScriptName=="SAVE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xb0c)&&thumbnail735Publication>=0&&
            prepared.Presenter.Publication.PublishedFrames>thumbnail735Publication&&client.Prepared.Core.Vm.NativeSaveThumbnail735 is {Answered956:true})
            thumbnail735Poll=true;
        titleLoad736!.Observe(t,thumbnail735Poll);
        return true;
    }
    private static void RequireRestoredPreference922(Sys4CanonicalRestoreClient832 candidate)
    {
        if(!restorePreferences922)return;
        if(!restorePreferenceChanged922||reportDirectory.Length==0)throw new InvalidOperationException("Sound922lost its observed live preference change.");
        int master=candidate.Sound.Protocol.Master530;
        bool known=candidate.Session.Core.Vm.AudioState.TryGetNativeVolumeBank(Sys4CanonicalSoundPreferenceRequest922.MasterBank,out int query);
        using(var output=new StreamWriter(new FileStream(Path.Combine(reportDirectory,"restore922-preference-result.txt"),FileMode.CreateNew)))
            output.Write("schema=1\nkey=sound_Volume0\ncallerBefore="+restorePreferenceBefore922+"\nchanged="+restorePreferenceExpected922+"\nrestoredPhysical="+master+"\nrestoredQueryKnown="+known+"\nrestoredQuery="+query+"\nbeforeReplacement=True\ndiskWrite=False\nguarded=True\n");
        UnityEngine.Debug.Log("CANONICAL_PREFERENCES922_RESTORED expected="+restorePreferenceExpected922+" physical="+master+" queryKnown="+known+" query="+query+" beforeReplacement=True diskWrite=False guarded=True");
        if(master!=restorePreferenceExpected922||!known||query!=restorePreferenceExpected922)
            throw new InvalidOperationException("Restored global master preference differs:expected="+restorePreferenceExpected922+" physical="+master+" query="+query+" beforeReplacement=True");
    }
    // Every restored session is handed over with its live story owner.
    private static void RequireStory964(Sys4CanonicalRestoreClient832 candidate)
    {
        var s=candidate.Session;if(s.RestoreStoryGuard892!=null)return;
        // 965: only a save made inside a story continues one; its source is the save's.
        int saved=candidate.Preparation834.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode?1:0;
        if(s.RestoredStory964 is not {} stories||stories.Admitted.Count!=saved||saved!=0&&!stories.Running||(s.SceneSafety964!=null)!=sceneSafety964)
            throw new InvalidOperationException("A restored session cannot be handed over without its story owner.");
        UnityEngine.Debug.Log("CANONICAL_LOAD964_STORY events="+s.Adv!.EventScenarios946.Count+" registeredScenes=ordinary sceneSafety="+sceneSafety964+" beforeReplacement=True shippingLoad=False");
        if(s.RestoreUserStorySource965!=null)UnityEngine.Debug.Log("CANONICAL_LOAD965_SAVED_STORY source="+s.RestoreUserStorySource965+" pictures="+candidate.Preparation834.SavedResources764.SecondaryReloadCount+" running=True beforeReplacement=True shippingLoad=False");
    }
    private static void RequireRestoredMessage930(Sys4CanonicalRestoreClient832 candidate)
    {
        if(!restoreMessagePreference930)return;
        var vm=candidate.Session.Core.Vm;
        bool pass=restoreMessageChanged930&&restoreMessageBefore930!=Sys4CanonicalMessagePreference930.Alpha&&
            vm.NativeRestoreMessageAlphaKnown882&&vm.MessageWindowAlpha==Sys4CanonicalMessagePreference930.Alpha&&vm.MessageWindowAlphaReadCount>0;
        using(var output=new StreamWriter(new FileStream(Path.Combine(reportDirectory,"restore930-message-result.txt"),FileMode.CreateNew)))
            output.Write("schema=1\ncallerBefore="+restoreMessageBefore930+"\nchanged="+Sys4CanonicalMessagePreference930.Alpha+"\nrestored="+vm.MessageWindowAlpha+"\nknown="+vm.NativeRestoreMessageAlphaKnown882+"\ngetterReads="+vm.MessageWindowAlphaReadCount+"\nsetterWrites="+vm.MessageWindowAlphaWriteCount+"\nbeforeReplacement=True\ndiagnosticPreference=True\nconfigMouseInput=False\ndiskWrite=False\nguarded=True\npass="+pass+"\n");
        UnityEngine.Debug.Log("CANONICAL_MESSAGE930_RESTORED expected="+Sys4CanonicalMessagePreference930.Alpha+" actual="+vm.MessageWindowAlpha+" known="+vm.NativeRestoreMessageAlphaKnown882+" getterReads="+vm.MessageWindowAlphaReadCount+" setterWrites="+vm.MessageWindowAlphaWriteCount+" beforeReplacement=True guarded=True");
        if(!pass)throw new InvalidOperationException("Message930 lost the observed caller setting before replacement.");
    }
}
}
#endif
