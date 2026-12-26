#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Kamidori.Runtime.Fixtures;
namespace Kamidori.Runtime
{
// Bounded opt-in observation. This controller owns input/diagnostics, never a
// second gameplay state. Activation/Client832 own both successive sessions.
internal sealed class Sys4CanonicalSecondLoad932:ISys4CanonicalRestoreDriver932
{
    private const int Budget=64*1024*1024; // Existing private diagnostic ceiling.
    private readonly string report,saveRoot,fixture;
    private readonly IntPtr window;
    private readonly IReadOnlyVfs vfs;
    private readonly byte[] index;
    private readonly int drawMode;
    private readonly Sys4CanonicalRuntimeFiles files;
    private readonly Sys4NativeLoadPreparation733 firstPreparation;
    private readonly Func<Sys4NativeLoadPreparation733,Sys4CanonicalSoundHost> soundFactory;
    private readonly Stopwatch elapsed=Stopwatch.StartNew();
    private readonly Sys4CanonicalFrameJournal? journal;
    internal bool ManualUser933{get;}
    private Sys4CanonicalRestoreUnity834? first,second;
    private Sys4CanonicalUnityActivation? activation;
    private Sys4CanonicalRestoreLive835? secondLive;
    private Sys4CanonicalRestoreViewDriver834? secondDriver;
    private Sys4CanonicalSession? attached;
    private Sys4Script? save,studio,system;
    private Action<Sys4Script,Sys4Instruction>? managed;
    private RouteTrace? trace;
    private RouteTableClick? click;
    private CanonicalTitleLoad736? select;
    private Sys4InputSnapshot input=Sys4InputSnapshot.AvailableIdle;
    private int phase,updates,studioPublication=-1,systemPublication=-1,savePublication=-1,clickedPublication;
    private bool changed,disposed;
    private readonly Sys4CanonicalWorkshopSaveProbe945? save945;
    internal Sys4CanonicalSecondLoad932(string report,string saveRoot,IntPtr window,IReadOnlyVfs vfs,byte[] settings,int drawMode,
        Sys4CanonicalRuntimeFiles files,Sys4NativeLoadPreparation733 firstPreparation,Func<Sys4NativeLoadPreparation733,Sys4CanonicalSoundHost> soundFactory)
    {
        ManualUser933=Sys4CanonicalRepeatedLoadRequest933.Read(Environment.GetCommandLineArgs());
        if((!ManualUser933&&!Sys4CanonicalSecondLoadRequest932.Read(Environment.GetCommandLineArgs()))||(!ManualUser933&&string.IsNullOrEmpty(report))||window==IntPtr.Zero)
            throw new InvalidOperationException("Second932 requires its explicit guarded diagnostic and owned window.");
        this.report=report;this.saveRoot=saveRoot;this.window=window;this.vfs=vfs;index=(byte[])settings.Clone();this.drawMode=drawMode;this.files=files;this.firstPreparation=firstPreparation;this.soundFactory=soundFactory;
        fixture=Path.Combine(saveRoot,"NativeImport710","InputsA");
        if(Sys4CanonicalWorkshopSaveProbe945.Requested)save945=new Sys4CanonicalWorkshopSaveProbe945(report,s=>input=s);
        if(report.Length!=0)journal=new Sys4CanonicalFrameJournal(Path.Combine(report,"restore932-first-frame-journal.tsv"));
    }
    public Sys4InputSnapshot Capture()=>input;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Second932: "+why);}
    private int Publications=>first==null?0:first.Prepared.Presenter.Publication.PublishedFrames;
    internal void AttachFirstUi(Sys4CanonicalSession s,Sys4Script source)
    {
        Require(attached==null&&source!=null,"one first-session UI attachment");
        Require(ReferenceEquals(firstPreparation.Candidate,s.Core.Vm),"exact first prepared VM");
        attached=s;save=source;var vm=s.Core.Vm;
        if(!ManualUser933)vm.AttachExecutionCostProbe902(Sys4VmFrameCostProbe902.CurrentThread());
        // STUDIO is resumed from the saved source, not the separately parsed
        // external closure. Match the actual executing source instance.
        studio=firstPreparation.ReadPinnedSource788("STUDIO.BIN");system=s.Closure[17576].Script;
        CanonicalWorkshopSave709.ValidateSources(studio,system);Sys4CanonicalLoadCaller736.Validate(source);
        if(save945!=null){save945.Attach(s);return;}
        Sys4CanonicalLoadCaller736.RequireSources(vfs);
        Sys4CanonicalLoadCaller736.ValidateConfirmation(s.Closure[17466].Script);
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(fixture,"SAVE"),Sys4CanonicalSecondLoadRequest932.SecondSlot);
        vm.AttachNativeSaveListing(new Sys4NativeSaveMetadataListing734(Path.Combine(fixture,"SAVE"),Sys4NativeGameAdmission711.FromIndex(index)));
        // Same header-only, generated-black thumbnail owner as735. No STH
        // pixel payload is decoded; every source stays in this session's host.
        var surfaces=s.Core.Registry.Surfaces;var opaque=new Sys4PreparedCachedImageLoader(surfaces,s.Host);
        var thumbs=new Sys4NativeSaveThumbnail735(Path.Combine(fixture,"SAVE"),drawMode,surfaces,opaque);
        var payloads=new Dictionary<(int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload>();
        thumbs.Prepare((token,header)=>{
            if(!payloads.TryGetValue((header.Width,header.Height),out var payload))
            {
                var pixels=new byte[checked(header.Width*header.Height*4)];for(int n=3;n<pixels.Length;n+=4)pixels[n]=255;
                var key=s.Keys.Next();var edge=Math.Max(header.Width,header.Height);
                s.Raster.PrepareSource(key,header.Width,header.Height,edge,pixels);
                payload=s.Host.PrepareSourcePayload(key,s.Raster.PreparedSource(key),edge);payloads.Add((header.Width,header.Height),payload);
            }
            opaque.PrepareQuarantined693(token,header.Width,header.Height,header.Sha256,payload);
        });
        vm.AttachNativeSaveThumbnail735(thumbs);
        var bridge=s.RestoreInputBridge834!;bridge.EnableGuardedLoadSelection736(vm,source,Sys4CanonicalSecondLoadRequest932.SecondSlot);
        managed=(actual,i)=>{
            if(i.Opcode==0x20C)
            {if(ReferenceEquals(actual,studio))studioPublication=Publications;else if(ReferenceEquals(actual,system))systemPublication=Publications;else if(ReferenceEquals(actual,save))savePublication=Publications;}
            if(!ReferenceEquals(actual,save)||!Sys4CanonicalSaveListingGuard.Forbidden(i))return;
            if(i.Opcode==0x1AF&&i.ByteOffset==0x6C5C&&vm.NativeSaveThumbnail735!=null)return;
            if(Sys4CanonicalLoadCaller736.InternalCallAllowed(vm,i,Sys4CanonicalSecondLoadRequest932.SecondSlot)||
                Sys4CanonicalLoadCaller736.ConfirmationCallAllowed(vm,i,Sys4CanonicalSecondLoadRequest932.SecondSlot))return;
            if(i.Opcode==0x1A1&&i.ByteOffset==0x2D28){PrepareSecond(vm,actual,i);return;}
            throw new InvalidOperationException("Second932 SAVE effect refused: "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"));
        };
        vm.ManagedInstruction+=managed;
        UnityEngine.Debug.Log("CANONICAL_SECOND932_UI attached=True thumbnailHeaders="+thumbs.PreparedHeaders+" slot="+Sys4CanonicalSecondLoadRequest932.SecondSlot+" guarded=True shippingSave=False");
    }
    public void Bind(Sys4CanonicalRestoreUnity834 value)
    {
        Require(first==null&&ReferenceEquals(attached,value.Outcome.Client.Session)&&value.Outcome.Client.Preparation834.SavedMode834==Sys4CanonicalRestoreModes837.Workshop871,"exact original32 first owner");
        first=value;trace=new RouteTrace(attached!.Core.Vm);
        save945?.Bind(value);
    }
    public void Committed(Sys4CanonicalUnityActivation owner)
    {
        Require(first!=null&&ReferenceEquals(owner.Game,first!.Prepared.Game),"first active restored owner");activation=owner;elapsed.Restart();
        // Exercise the same existing indefinite-live clock policy as the user
        // profile, without claiming a recording/persistence certificate.
        if(!ManualUser933)first!.Outcome.Client.Session.Clock!.StopRecordingForDevelopmentLive();
        UnityEngine.Debug.Log("CANONICAL_SECOND932_FIRST_COMMITTED mode=6 firstSlot=32 guarded=True");
    }
    public void Stopped(GameTickResult tick)
    {
        if(second!=null&&tick.Trace.StopLabel==Sys4Vm.NativeLoadHandoffLabel834)return;
        throw new InvalidOperationException("Second932 first session stopped: "+tick.Status+"/"+tick.Trace.StopLabel);
    }
    private void Click(int row,bool systemMenu)
    {
        // 709 validates the exact12E table. Only its four inset cells may use
        // the VM's existing sparse-local operand semantics, as in871; origins,
        // rectangles and count still require actual authored values.
        uint bounds=systemMenu?1u:0u;var vm=attached!.Core.Vm;
        int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:
            key>=bounds&&key<bounds+4?vm.ReadReplayOperand698(new Sys4Argument(9,key)):
            throw new InvalidOperationException("Second932 authored menu geometry unavailable: "+key.ToString("X"));
        var point=systemMenu?CanonicalWorkshop674.Point(L,row,1,5,0x195,0x1F9,0):CanonicalWorkshop674.Point(L,row,0,0xCC,4,0x68,0x25C);
        click=new RouteTableClick("Second932 menu row"+row,point,row,1,s=>input=s);clickedPublication=Publications;
        click.Step(attached!.Core.Vm,trace!,updates,false);
    }
    public void Updated(Sys4CanonicalUnityView view)
    {
        Require(!disposed&&first!=null&&activation!=null&&!view.LastUpdateFailed&&view.LastTick.HasValue,"current first view");
        var vm=attached!.Core.Vm;var t=view.LastTick!.Value.Trace;updates++;
        journal?.Record(view.LastUpdateMilliseconds,view.LastVmMilliseconds,view.LastFrameMilliseconds,view.LastFrameGate!=null,
            view.LastTick.Value.Status.ToString(),t,false,view.LastFrameGate,vm.NativeHostFlagsA5198,vm.NativeHostField635D8,vm.SceneControlState.NativeField9D73C,view.LastHostPasses);
        if(save945!=null){save945.Updated(view,activation!,first!);return;}
        if(second!=null)
        {
            Require(t.StopLabel==Sys4Vm.NativeLoadHandoffLabel834,"second candidate requires exact paused caller");CommitSecond();return;
        }
        if(ManualUser933)return; // Observe only; Capture uses the real window owner.
        Require(elapsed.Elapsed.TotalSeconds<120,"bounded first-session menu action"); // Agent timeout, not native pacing.
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(click!=null&&!click.Complete){click.Step(vm,trace!,updates);return;}
        bool studioReady=t.ActiveScriptName=="STUDIO.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x10C0);
        bool systemReady=t.ActiveScriptName=="STUDIO5.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x1C8);
        bool saveReady=t.ActiveScriptName=="SAVE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xB0C);
        if(phase==0&&studioReady&&Publications>studioPublication)
        {
            Require(first!.Outcome.Client.ExpectedDays==0,"original32 day witness");
            Require(vm.AudioState.TrySetNativeVolumeBank(Sys4CanonicalSoundPreferenceRequest922.MasterBank,Sys4CanonicalSoundPreferenceRequest922.MutePreset),"live C6 master mutation");
            vm.MessageWindowAlpha=Sys4CanonicalMessagePreference930.Alpha;
            Require(first.Outcome.Client.Sound.Protocol.Master530==0&&vm.TryReadNativeSharedInteger762(0x4F1,out int oldPage)&&oldPage==Sys4CanonicalLoadCaller736.Page873(Sys4CanonicalSecondLoadRequest932.FirstSlot),"live preference/shared page witness");
            changed=true;phase=1;Click(4,false);
            UnityEngine.Debug.Log("CANONICAL_SECOND932_CHANGED currentRestoredOwner=True master=0 alpha=16 sharedPage=3 nativeC6=True diagnosticAlpha=True diskWrite=False guarded=True");
        }
        else if(phase==1&&systemReady&&systemPublication>=clickedPublication&&Publications>systemPublication){phase=2;Click(1,true);}
        else if(phase>=2&&saveReady&&savePublication>=clickedPublication&&Publications>savePublication)
        {
            select??=new CanonicalTitleLoad736(vm,attached.RestoreInputBridge834!,s=>input=s,false,m=>UnityEngine.Debug.Log(m),Sys4CanonicalSecondLoadRequest932.SecondSlot);
            phase=3;select.Observe(t,true);
        }
        else if(phase==3)select!.Observe(t,true);
    }
    private void PrepareSecond(Sys4Vm vm,Sys4Script source,Sys4Instruction instruction)
    {
        Require((ManualUser933||changed)&&second==null&&first!=null&&activation!=null&&ReferenceEquals(activation.Game.ActiveVm,vm)&&!first!.Outcome.Client.Lifetime.Started,"live exclusive second caller");
        var current=first!.Outcome.Client;var s=current.Session;
        int expectedMaster=current.Sound.Protocol.Master530,expectedAlpha=vm.MessageWindowAlpha;
        Require(vm.AudioState.TryGetNativeVolumeBank(0,out int expectedBank),"current native master bank known");
        Sys4NativeLoadSoundCoherence739.Require(vm,current.Sound,current.Preparation834.SoundInput);
        var shared=vm.CaptureNativeLoadShared762(source,instruction,Budget);var history=vm.CaptureNativeLoadReadText764(source,instruction,Budget);
        Require(vm.TryReadNativeSharedInteger762(0x4F1,out int page)&&page==Sys4CanonicalLoadCaller736.Page873(Sys4CanonicalSecondLoadRequest932.SecondSlot),"authored shared page changed to second selection");
        var boundary=Sys4NativeLoadBoundary737.Prepare(vm,source,instruction,vfs,
            File.ReadAllBytes(Path.Combine(fixture,"SAVE",Sys4NativeSaveListing.SlotFileName(Sys4CanonicalSecondLoadRequest932.SecondSlot))),
            File.ReadAllBytes(Path.Combine(fixture,"SYS4REG.INI")),Budget,Budget,s.RestoreDeviceInput788,s.Core.View,Sys4CanonicalSecondLoadRequest932.SecondSlot);
        Sys4NativeLoadSoundCoherence739.RequirePrepared740(vm,current.Sound,boundary.Preparation);
        var prepared=boundary.Preparation;var candidate=prepared.Candidate;
        Require(candidate.MatchesNativeSharedSnapshot932(shared)&&history.Matches(candidate.NativeReadText764)&&!ReferenceEquals(vm.NativeReadText764,candidate.NativeReadText764),"all current shared maps/independent read history transferred");
        string secondReport=report.Length==0?"":Path.Combine(report,"second932");if(secondReport.Length!=0)Directory.CreateDirectory(secondReport);
        var driver=ManualUser933?null:new Sys4CanonicalRestoreViewDriver834(secondReport);
        var live=new Sys4CanonicalRestoreLive835(window,driver,releaseAudioAfterRetirement969:ManualUser933);
        Sys4CanonicalRestoreUnity834? next=null;
        try
        {
            var fonts=s.Fonts??throw new InvalidOperationException("Current restored fonts unavailable.");
            var inputs=fonts.Inputs??throw new InvalidOperationException("Current restored catalogue inputs unavailable.");
            var frozenInputs=new Sys4CanonicalFonts.CatalogInputs{Blocked=Array.ConvertAll(inputs.Blocked,x=>(byte[])x.Clone()),Glyphs=(uint[])inputs.Glyphs.Clone()};
            next=Sys4CanonicalRestoreUnity834.Prepare(boundary,()=>soundFactory(prepared),files,frozenInputs,fonts.Catalog.Capture794(Budget),saveRoot,
                live.Capture,live.Stopped,live.Updated,afterPreviousRetired:live.AfterPreviousRetired,sampleInput:live.Sample,releaseBorrowed:live.Dispose);
            var fresh=next.Outcome.Client;var restored=fresh.Session.Core.Vm;
            Require(restored.MatchesNativeSharedSnapshot932(shared)&&history.Matches(restored.NativeReadText764)&&!ReferenceEquals(vm.NativeReadText764,restored.NativeReadText764),"whole current maps/history survive actual second first outcome");
            Require(fresh.Sound.Protocol.Master530==expectedMaster&&restored.AudioState.TryGetNativeVolumeBank(0,out int master)&&master==expectedBank&&
                restored.NativeRestoreMessageAlphaKnown882&&restored.MessageWindowAlpha==expectedAlpha,"current master/alpha survive before second replacement");
            if(Sys4CanonicalFrameCapture944Probe.Requested)Sys4CanonicalFrameCapture944Probe.Record(fresh,report,"before",fresh.ExpectedDays);
            boundary.RequireCallerUnchanged();live.Bind(next);boundary.RequireCallerUnchanged();
            if(report.Length!=0)using(var f=new StreamWriter(new FileStream(Path.Combine(report,"second932-before-replacement.txt"),FileMode.CreateNew)))
                f.Write("schema=1\nfirstSlot=32\nsecondSlot=5\nmaster="+expectedMaster+"\nalpha="+expectedAlpha+"\nsharedPage="+page+"\nsharedIntegers="+vm.NativeSharedIntegerCount762+"\nsharedStrings="+vm.NativeSharedStringCount762+"\nreadTextScripts="+vm.NativeReadText764.Capture764(Budget).ScriptCount+"\nallSharedMatch=True\nindependentHistory=True\ncurrentCallerUnchanged=True\nbeforeReplacement=True\nguarded=True\nshippingSave=False\n");
            UnityEngine.Debug.Log("CANONICAL_SECOND932_VERIFIED firstSlot=32 secondSlot=5 master="+expectedMaster+" alpha="+expectedAlpha+" sharedPage="+page+" sharedIntegers="+vm.NativeSharedIntegerCount762+" sharedStrings="+vm.NativeSharedStringCount762+" allSharedMatch=True independentHistory=True beforeReplacement=True currentCallerUnchanged=True guarded=True");
            UnityEngine.Debug.Log("CANONICAL_SECOND932_FIRST_COST complete="+fresh.First.CompleteFrameCount+" milliseconds="+fresh.First.Milliseconds.ToString("R",CultureInfo.InvariantCulture));
            foreach(var cost in fresh.First.CompleteFrames)UnityEngine.Debug.Log("CANONICAL_SECOND932_COST milliseconds="+cost.Milliseconds.ToString("R",CultureInfo.InvariantCulture)+" source="+cost.Trace.ActiveScriptName+" opcode="+cost.Trace.StopOpcode.ToString("X")+" byte="+cost.Trace.StopByteOffset+" complete=True guarded=True");
            vm.RequestNativeLoadHandoff834(boundary,next.Outcome);second=next;secondLive=live;secondDriver=driver;
        }
        catch(Exception operation)
        {try{next?.DisposeBeforeTransfer();live.Dispose();driver?.Dispose();}catch(Exception cleanup){throw new AggregateException(operation,cleanup);}throw;}
    }
    private void CommitSecond()
    {
        var old=first!.Outcome.Client;var vm=old.Session.Core.Vm;var next=second!;var owner=activation!;
        if(!ManualUser933)ExportCosts(report,"first-restored932-vm-cost.tsv",vm);
        var fresh=next.Outcome.Client;var candidate=fresh.Session.Core.Vm;
        long frames=vm.FrameCount;uint random=vm.RandomState;int ordinal=old.Game.NativeInputOrdinal;
        Require(candidate.TryGetGlobalInteger(0,out int mode),"second candidate mode known");
        bool refused=false;
        try{if(!ManualUser933){candidate.SetGlobalInteger(0,mode+1);owner.ReplaceVerifiedNativeLoad834(next);}}catch(InvalidOperationException){refused=true;}
        finally{if(!ManualUser933)candidate.SetGlobalInteger(0,mode);}
        Require((ManualUser933||refused)&&old.Game.HasCanonicalSession&&!old.Sound.Retired729&&!fresh.Lifetime.Started&&vm.FrameCount==frames&&vm.RandomState==random&&old.Game.NativeInputOrdinal==ordinal,"invalid second candidate preserves actual first owner");
        owner.ReplaceVerifiedNativeLoad834(next);
        Require(old.Lifetime.Complete&&!old.Game.HasCanonicalSession&&old.Sound.Retired729&&ReferenceEquals(owner.Game,next.Prepared.Game)&&!fresh.Lifetime.Started,"retirement and exclusive second activation");
        refused=false;try{if(!ManualUser933)owner.ReplaceVerifiedNativeLoad834(next);}catch(InvalidOperationException){refused=true;}
        Require((ManualUser933||refused)&&!fresh.Lifetime.Started&&ReferenceEquals(owner.Game,next.Prepared.Game),"duplicate second replacement refused");
        secondLive!.Committed(owner);
        UnityEngine.Debug.Log(ManualUser933?"CANONICAL_RELOAD933_USER_COMMITTED previousRestoredOwnerRetired=True secondFirstFrameReady=True sameWindow=True persistent=True shippingSave=False":
            "CANONICAL_SECOND932_COMMITTED previousRestoredOwnerRetired=True session=True sound=True timing=True invalidCandidateRejected=True duplicateRejected=True secondFirstFrameReady=True sameWindow=True guarded=True");
    }
    internal static void ExportCosts(string directory,string file,Sys4Vm vm)
    {
        var probe=vm.ExecutionCostProbe902??throw new InvalidOperationException("Second932 cost probe unavailable.");
        using(var writer=new StreamWriter(new FileStream(Path.Combine(directory,file),FileMode.CreateNew)))
        {writer.WriteLine(Sys4VmFrameCostProbe902.Sample.Header);foreach(var sample in probe.Samples)writer.WriteLine(sample.ToTsv());}
        UnityEngine.Debug.Log("CANONICAL_COST932 samples="+probe.Samples.Count+" dropped="+probe.Dropped+" file="+file+" numericOnly=True diagnostic=True guarded=True");
    }
    public void Dispose()
    {
        if(disposed)return;disposed=true;select?.Dispose();trace?.Detach();journal?.Dispose();save945?.Dispose();
        if(attached!=null&&managed!=null)attached.Core.Vm.ManagedInstruction-=managed;
    }
}
}
#endif
