using Kamidori.Runtime.Fixtures;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
// Bounded integration of the full guarded development graph with real engine
// Update/publication. Stop at TITLE item0 hover; no menu entry is selected.
public static class CanonicalFirstBattleView572Probe
{
    private sealed class UnusedBgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>throw new InvalidOperationException("Shared Sound required");
        public bool IsPlaying()=>throw new InvalidOperationException("Shared Sound required");
        public void SetBaseAndPhysicalVolume(int x)=>throw new InvalidOperationException("Shared Sound required");
        public void StoreBaseVolume(int x)=>throw new InvalidOperationException("Shared Sound required");
        public void ApplyPhysicalVolume(int x)=>throw new InvalidOperationException("Shared Sound required");
        public void Start(int id,int mode)=>throw new InvalidOperationException("Shared Sound required");
        public void Stop()=>throw new InvalidOperationException("Shared Sound required");
    }
    [Serializable] private sealed class UpdateRow
    {
        public int update,attempt,script,offset;public uint opcode;public string stop;public bool hasTick;
        public double milliseconds,vmMs,frameMs;
    }
    [Serializable] private sealed class Result
    {
        public string status="FAIL",failure="",unity=Application.unityVersion;
        public string scope="572 actual engine Update for shared guarded FirstBattle graph, deployed helpers, muted Sound, deterministic fixture pointer/queued OP edge, TITLE idle/item0hover only, exact game-owned texture publication and joined retirement. No entry selected, protected scene, physical/global input, desktop/OnGUI/player/default/audible/native/save acceptance. Every above-target update retained; prior timing gates remain open.";
        public bool functional,retired,opSkipQueued,titleHover,observationGap;public int checks,updates,observedUpdates,inputs,ordinals,publications,idlePasses,hoverPasses,loopMusicPrepared,closureScripts;
        public int selectX,selectY;public double setupMilliseconds,maxUpdateMilliseconds;public string frameSha256;
        public List<UpdateRow> overTarget=new();
    }
    private static Result result;private static string output;
    private static Sys4CanonicalBootstrapClient client;
    private static Sys4CanonicalUnityPresenter presenter;private static Sys4CanonicalUnityView view;
    private static Sys4NativeDeviceInput input;private static GameObject instance;
    private static Stopwatch live;private static byte[] expected;private static int observed,phase,opPublishedBefore;
    private static bool opSeen,titlePostWait;private static int hoverCallbacks;
    private static Sys4InputSnapshot snapshot=Sys4InputSnapshot.AvailableIdle;
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalView572Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            expected=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
            presenter=new Sys4CanonicalUnityPresenter(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,bytes=>{
                client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);Buffer.BlockCopy(bytes,0,expected,0,bytes.Length);
            });
            input=new Sys4NativeDeviceInput(false,false);
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=input,FallbackBgm=new UnusedBgm(),RangeHost=CanonicalBootstrapUnity564Probe.CreateSetupRange,
                PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks{BeforePresent=presenter.BeforePresent,Presented=presenter.Presented},
                AllowHiddenSoundFixtureWindow=true,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
                InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; actual constructor/native clock observations, native absolute epoch unproved",
                InputProvenance="Pure native device fixture plus current injected pointer state; no physical/OS polling; owned OP edge only",
                RangeProvenance="Existing fail-on-unexpected-draw setup capability, same actual prepared native device/raster graph"
            };
            Sys4CanonicalRuntimeFiles.Load(Path.Combine(Application.streamingAssetsPath,"CanonicalRuntime/Win32")).Configure(host);
            IReadOnlyVfs vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            var setup=Stopwatch.StartNew();client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,250000,10000);
            result.setupMilliseconds=setup.Elapsed.TotalMilliseconds;
            Check(client.Game.HasCanonicalSession&&ReferenceEquals(client.Game.ActiveVm,client.Prepared.Core.Vm),"same VM adopted by full-profile GameSession");
            Check(client.RegisteredSources!=null&&!ReferenceEquals(vfs,client.Prepared.Vfs),"guarded source facade retained");
            Check(client.Game.NativeInputOrdinal==0&&client.Game.Prologue==null,"fresh canonical input epoch, no legacy bootstrap");
            Check(client.LoopMusicPrepared>=3&&client.Sound!=null,"full shared Sound and eligible looping music prepared");
            result.loopMusicPrepared=client.LoopMusicPrepared;result.closureScripts=client.Prepared.Closure.Count;
            instance=new GameObject("Owned full-profile canonical view572 fixture"){hideFlags=HideFlags.HideAndDontSave};
            view=instance.AddComponent<Sys4CanonicalUnityView>();view.enabled=false;view.runInEditMode=true;
            view.Attach(client.Game,presenter,()=>snapshot,_=>{},ObserveUpdate);
            live=Stopwatch.StartNew();phase=observed=0;view.enabled=true;
            EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("FirstBattleView572: "+name);}
    private static int L(Sys4Vm vm,uint index)=>vm.TryGetLocalInteger(index,out var value)?value:throw new InvalidOperationException("Required authored TITLE local is unavailable: "+index.ToString("X"));
    private static void ObserveUpdate(Sys4CanonicalUnityView current)
    {
        result.observedUpdates++;result.observationGap|=result.observedUpdates!=current.UpdateAttempts;
        if(current.LastUpdateMilliseconds<=16.67)return;
        var t=current.LastTick?.Trace;
        result.overTarget.Add(new UpdateRow{update=current.HostUpdates,attempt=current.UpdateAttempts,hasTick=t!=null,script=t?.ActiveScriptId??-1,offset=t?.StopByteOffset??-1,opcode=t?.StopOpcode??0,stop=t==null?"failed-before-tick":t.StopReason+":"+t.StopLabel,milliseconds=current.LastUpdateMilliseconds,vmMs=current.LastVmMilliseconds,frameMs=current.LastFrameMilliseconds});
    }
    private static void Poll()
    {
        try
        {
            if(live.Elapsed.TotalSeconds>90)throw new TimeoutException("Owned startup-to-TITLE view deadline");
            if(!view.LastTick.HasValue){EditorApplication.QueuePlayerLoopUpdate();return;}
            if(!view.IsRunning)throw new InvalidOperationException("View became inert before TITLE hover; inspect retained Unity exception log");
            if(view.HostUpdates==observed){EditorApplication.QueuePlayerLoopUpdate();return;}
            observed=view.HostUpdates;var tick=view.LastTick.Value;var trace=tick.Trace;var vm=client.Prepared.Core.Vm;
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("View stopped before TITLE hover: "+tick.Status+":"+trace.StopLabel);
            if(!opSeen&&trace.ActiveScriptId!=client.Inputs.OpScriptResource)opPublishedBefore=client.Prepared.Movies.Runtime.PublishedFrameCount;
            if(trace.ActiveScriptId==client.Inputs.OpScriptResource)opSeen=true;
            if(trace.ActiveScriptId==client.Inputs.OpScriptResource&&trace.StopOpcode==0x20f&&!result.opSkipQueued&&client.Prepared.Movies.Runtime.PublishedFrameCount>opPublishedBefore&&(vm.NativeHostFlagsA5198&0x2000)!=0&&!client.Prepared.Movies.Runtime.HasPendingHostWork)
            {Check(input.MouseBinding(0)==0,"authored left-button native binding before owned OP edge");input.QueueMouseMessage(0,true);result.opSkipQueued=true;}
            if(trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052))
            {
                if(!titlePostWait){titlePostWait=true;EditorApplication.QueuePlayerLoopUpdate();return;}
                if(phase==0&&++result.idlePasses==24)
                {
                    Check(Enumerable.Range(0x24,4).All(i=>!vm.TryGetLocalInteger((uint)i,out _)),"TITLE inset block remains authored unwritten zero");
                    var h=Enumerable.Range(0,0x28).Select(i=>i>=0x24?0:L(vm,(uint)i)).ToArray();
                    var x=h[0]+((h[0x0c]-h[0x25])+(h[0x0d]-h[0x24]))/2;
                    var y=h[6]+((h[0x0e]-h[0x27])+(h[0x0f]-h[0x26]))/2;
                    bool Inside(int i)=>x-h[i]>=h[0x0c+4*i]-h[0x25]&&x-h[i]<=h[0x0d+4*i]-h[0x24]&&y-h[6+i]>=h[0x0e+4*i]-h[0x27]&&y-h[6+i]<=h[0x0f+4*i]-h[0x26];
                    Check(Inside(0)&&!Enumerable.Range(1,5).Any(Inside),"pointer belongs only to authored item0, never protected item2");
                    result.selectX=x;result.selectY=y;snapshot=new Sys4InputSnapshot(true,false,false,false,x,y);hoverCallbacks=vm.TimerState.CallbackDispatchCount;phase=1;
                }
                else if(phase==1)
                {
                    result.hoverPasses++;
                    if(vm.TimerState.CallbackDispatchCount>hoverCallbacks&&L(vm,0x39)==result.selectX&&L(vm,0x3a)==result.selectY&&L(vm,0x31)==0&&L(vm,0x32)==0&&L(vm,0x33)==0&&L(vm,0x35)==0)
                    {result.titleHover=true;Complete();return;}
                    if(result.hoverPasses>64)throw new InvalidOperationException("TITLE item0hover callback not observed");
                }
            }
            EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Complete()
    {
        view.enabled=false;var vm=client.Prepared.Core.Vm;
        Check(result.opSkipQueued&&result.titleHover,"authored OP skip and TITLE hover reached");
        Check(client.Prepared.Movies.Runtime.RunCount==2&&client.Prepared.Movies.Runtime.EofCount==2,"LOGO and OP modal owners completed before TITLE");
        Check(input.EdgePollCount>0&&input.QueuedMouseEdges==0,"owned OP edge consumed without leaking into TITLE selection");
        Check(!vm.InputState.PhysicalLeftButtonDown&&!vm.InputState.PhysicalRightButtonDown&&vm.InputState.HeldActionMask==0,"hover never presses/selects an entry or duplicates actions");
        Check(client.Game.CanonicalContinuationCount==0&&!client.Game.CanonicalWorkPending,"no partial budget publication accepted");
        result.updates=view.HostUpdates;result.inputs=client.Game.RecordedInputs.Count;result.ordinals=client.Game.NativeInputOrdinal;result.publications=presenter.Publication.PublishedFrames;result.maxUpdateMilliseconds=view.MaximumUpdateMilliseconds;
        Check(result.inputs==result.ordinals&&result.inputs==result.updates&&result.updates==vm.FrameCount,"one GameSession input/VM pass per real engine Update");
        Check(result.observedUpdates==view.UpdateAttempts&&view.UpdateAttempts==view.HostUpdates&&!result.observationGap,"timing collector sees every entered actual Update");
        Check(presenter.CurrentFrame!=null&&result.publications>0,"complete native texture published through actual view");
        CanonicalFrontendUnity557Probe.VerifyViewport(output,presenter,expected,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height);
        File.WriteAllBytes(Path.Combine(output,"title-hover.rgba"),expected);
        using(var hash=SHA256.Create())result.frameSha256=BitConverter.ToString(hash.ComputeHash(expected)).Replace("-","").ToLowerInvariant();
        using(var file=File.Create(Path.Combine(output,"live-clock-journal572.bin")))using(var writer=new BinaryWriter(file))client.Journal.Write(writer,client.Game.NativeInputOrdinal);
        view.Release();Check(!client.Game.HasCanonicalSession&&presenter.CurrentFrame==null,"view joined full native/Sound/timing graph before presenter retirement");
        client.Dispose();Check(!client.Game.HasCanonicalSession,"client disposal after view release is idempotent");result.retired=true;result.functional=true;
        result.status=result.maxUpdateMilliseconds<33?"PASS":"FAIL";
        if(result.status=="FAIL")result.failure="Raw active Update exceeds unchanged33ms hard gate: "+result.maxUpdateMilliseconds;
        Finish();
    }
    private static void Fail(Exception e)
    {
        if(result==null)result=new Result();if(e is Sys4CanonicalBootstrapClient.IncompleteRetirement retained)client=retained.Client;
        result.status="FAIL";result.failure+=e+Environment.NewLine;UnityEngine.Debug.LogException(e);Finish();
    }
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        if(view!=null){result.updates=view.HostUpdates;result.maxUpdateMilliseconds=view.MaximumUpdateMilliseconds;}
        if(client!=null){result.inputs=client.Game.RecordedInputs.Count;result.ordinals=client.Game.NativeInputOrdinal;}
        try{if(instance!=null){view.enabled=false;view.Release();UnityEngine.Object.DestroyImmediate(instance);instance=null;}client?.Dispose();presenter?.Dispose();}
        catch(Exception e){result.status="FAIL";result.failure+=e+Environment.NewLine;UnityEngine.Debug.LogException(e);}
        if(!string.IsNullOrEmpty(output))File.WriteAllText(Path.Combine(output,"canonical-first-battle-view572.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
