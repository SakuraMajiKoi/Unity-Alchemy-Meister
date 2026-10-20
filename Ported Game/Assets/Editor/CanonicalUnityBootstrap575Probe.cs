using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalUnityBootstrap575Probe
{
    private sealed class CountingVfs:IReadOnlyVfs
    {
        internal int Reads;
        public VfsEntry ResolveNumeric(int id){Reads++;throw new Exception("No preflight VFS reads");}
        public VfsEntry Resolve(string id){Reads++;throw new Exception("No preflight VFS reads");}
        public bool TryResolve(string id,out VfsEntry entry){Reads++;entry=null;return false;}
        public byte[] ReadAllBytes(string id){Reads++;throw new Exception("No preflight VFS reads");}
    }
    private sealed class LogoBgm:ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int x)=>throw new Exception("LOGO has no BGM");
        public void StoreBaseVolume(int x)=>throw new Exception("LOGO has no BGM");
        public void ApplyPhysicalVolume(int x)=>throw new Exception("LOGO has no BGM");
        public void Start(int id,int mode)=>throw new Exception("LOGO has no BGM");public void Stop()=>throw new Exception("LOGO has no BGM");
    }
    [Serializable] private sealed class Row{public int attempt,update,script,offset;public double milliseconds,vmMs,frameMs;}
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",scope="575shared runtime bootstrap/presenter/activation factory, LOGO profile, deployed helper, native clock and actual engine Update/texture/retirement. Pure fixture input and LOGO BGM; no TitleScreen/default/player/window/audible/firstbattle/native/save/manual acceptance.";
        public int checks,attempts,updates,inputs,ordinals,observations,publications,beforeHooks,afterHooks;public bool functional,retired;public double setupMilliseconds,maxUpdateMilliseconds;public List<Row> overTarget=new();
    }
    private static Result result;private static string output;private static Stopwatch live;
    private static Sys4CanonicalUnityActivation activation;private static Sys4CanonicalUnityActivation.Prepared prepared;
    private static Sys4CanonicalBootstrapClient client;private static GameObject instance;
    private static bool gated;private static int releases,resumes;private static List<string> hookOrder;
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalBootstrap575Artifacts");if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            var count=new CountingVfs();var invalid=new Sys4CanonicalBootstrapClient.Host();
            try{Sys4CanonicalUnityBootstrap.Prepare(count,invalid,Sys4CanonicalBootstrapClient.Profile.Logo,1,1,()=>default,()=>{},_=>{});throw new Exception("Invalid host was accepted");}
            catch(ArgumentException){Check(count.Reads==0,"invalid host refuses before VFS/native/texture setup");}
            hookOrder=new List<string>();var original=new Sys4CanonicalDeviceStack.PresentHooks {
                BeforePresent=()=>{Check(gated,"borrowed before hook under authority");hookOrder.Add("before");result.beforeHooks++;},
                Presented=(before,duration)=>{Check(gated&&before>=0&&duration>=0,"borrowed after hook under authority");hookOrder.Add("after");result.afterHooks++;}
            };
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new LogoBgm(),RangeHost=Sys4CanonicalSetupRange.Create,PresentHooks=original,
                InitialHostTimeAdvance=0,OriginProvenance="Explicit development projection0; actual constructor/native journal, native absolute epoch unproved",
                InputProvenance="Pure owned device fixture; injected available idle pointer, no OS input",RangeProvenance="Shared fail-on-draw setup host replaced by actual prepared device range"
            };
            var beforeCallback=original.BeforePresent;var afterCallback=original.Presented;
            Sys4CanonicalRuntimeFiles.Load(Path.Combine(Application.streamingAssetsPath,"CanonicalRuntime/Win32")).Configure(host);
            var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            instance=new GameObject("Owned shared runtime Unity bootstrap575 fixture"){hideFlags=HideFlags.HideAndDontSave};activation=instance.AddComponent<Sys4CanonicalUnityActivation>();activation.runInEditMode=true;
            var setup=Stopwatch.StartNew();activation.Initialize(()=>gated=true,()=>{
                prepared=Sys4CanonicalUnityBootstrap.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.Logo,250000,10000,()=>{Check(gated,"capture under single canonical authority");return Sys4InputSnapshot.AvailableIdle;},()=>{
                    Check(!client.Game.HasCanonicalSession&&prepared.Presenter.CurrentFrame==null,"borrowed dependencies release after native graph and presentation");releases++;
                },_=>{},Observe);
                client=(Sys4CanonicalBootstrapClient)prepared.Client;return prepared;
            },()=>{Check(releases==1,"legacy resumes after borrowed release");resumes++;gated=false;});result.setupMilliseconds=setup.Elapsed.TotalMilliseconds;
            Check(ReferenceEquals(host.PresentHooks,original)&&ReferenceEquals(original.BeforePresent,beforeCallback)&&ReferenceEquals(original.Presented,afterCallback),"borrowed host and nested hook delegates unchanged");
            Check(ReferenceEquals(client.Game.ActiveVm,client.Prepared.Core.Vm)&&client.Game.Prologue==null&&client.Game.NativeInputOrdinal==0,"fresh same canonical VM, no legacy transplant");
            activation.View.runInEditMode=true;live=Stopwatch.StartNew();EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("UnityBootstrap575: "+name);}
    private static void Observe(Sys4CanonicalUnityView view)
    {
        result.observations++;Check(view.UpdateAttempts==result.observations&&gated,"exact once-per-Update observation under canonical authority");
        if(view.LastUpdateMilliseconds>16.67){var trace=view.LastTick?.Trace;result.overTarget.Add(new Row{attempt=view.UpdateAttempts,update=view.HostUpdates,script=trace?.ActiveScriptId??-1,offset=trace?.StopByteOffset??-1,milliseconds=view.LastUpdateMilliseconds,vmMs=view.LastVmMilliseconds,frameMs=view.LastFrameMilliseconds});}
    }
    private static void Poll()
    {
        try
        {
            if(live.Elapsed.TotalSeconds>45)throw new TimeoutException("Owned shared Unity bootstrap publication deadline");
            if(activation.View.LastUpdateFailed||!activation.View.IsRunning)throw new InvalidOperationException("Shared view stopped before first complete publication; inspect retained Unity log");
            if(prepared.Presenter.Publication.PublishedFrames==0){EditorApplication.QueuePlayerLoopUpdate();return;}
            activation.View.enabled=false;result.attempts=activation.View.UpdateAttempts;result.updates=activation.View.HostUpdates;result.inputs=client.Game.RecordedInputs.Count;result.ordinals=client.Game.NativeInputOrdinal;result.publications=prepared.Presenter.Publication.PublishedFrames;result.maxUpdateMilliseconds=activation.View.MaximumUpdateMilliseconds;
            Check(result.attempts==result.observations&&result.updates==result.attempts&&result.updates==result.inputs&&result.inputs==result.ordinals,"complete observation/input/VM pass coverage");
            Check(result.beforeHooks==result.afterHooks&&result.afterHooks==result.publications&&string.Join(",",hookOrder)==string.Join(",",System.Linq.Enumerable.Repeat("before,after",result.publications)),"original hooks composed once in native Present order");
            Check(client.Game.CanonicalContinuationCount==0&&!client.Game.CanonicalWorkPending,"no partial budget publication");
            var raw=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,raw);
            CanonicalFrontendUnity557Probe.VerifyViewport(output,prepared.Presenter,raw,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height);
            using(var file=File.Create(Path.Combine(output,"host-clock-journal575.bin")))using(var writer=new BinaryWriter(file))client.Journal.Write(writer,client.Game.NativeInputOrdinal);
            Check(client.Journal.Count>0,"actual native startup clock observations retained");
            result.functional=true;activation.Dispose();Check(!gated&&!activation.HoldsFrontendAuthority&&releases==1&&resumes==1,"joined native/presenter/client/borrowed retirement then authority release");activation.Dispose();
            UnityEngine.Object.DestroyImmediate(instance);instance=null;Check(releases==1&&resumes==1,"destruction and repeated retirement idempotent");result.retired=true;
            if(result.maxUpdateMilliseconds>=33){result.status="FAIL";result.failure="Raw active Update exceeded unchanged33ms hard gate: "+result.maxUpdateMilliseconds;}
            Finish();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Fail(Exception e){if(result==null)result=new Result();result.status="FAIL";result.failure+=e.ToString();UnityEngine.Debug.LogException(e);Finish();}
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        try{if(instance!=null){UnityEngine.Object.DestroyImmediate(instance);instance=null;}}catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;UnityEngine.Debug.LogException(e);}
        if(!string.IsNullOrEmpty(output))File.WriteAllText(Path.Combine(output,"canonical-unity-bootstrap575.json"),JsonUtility.ToJson(result,true));EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
