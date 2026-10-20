using System;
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
public static class CanonicalBootstrapUnity564Probe
{
    private sealed class Bgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>0;public bool IsPlaying()=>false;
        public void SetBaseAndPhysicalVolume(int value)=>throw new InvalidOperationException("LOGO has no BGM");
        public void StoreBaseVolume(int value)=>throw new InvalidOperationException("LOGO has no BGM");
        public void ApplyPhysicalVolume(int value)=>throw new InvalidOperationException("LOGO has no BGM");
        public void Start(int id,int mode)=>throw new InvalidOperationException("LOGO has no BGM");public void Stop()=>throw new InvalidOperationException("LOGO has no BGM");
    }
    [Serializable] private sealed class InputIdentity {public string logicalId,path,sha256;public int length;public long offset;}
    [Serializable] private sealed class ActiveUpdate {public int update,script,offset;public uint opcode;public double milliseconds,vmMs,frameMs,captureMs,uploadMs,nativePresentMs;}
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public string scope="Shared runtime bootstrap, actual timeGetTime constructor observation/native journal/live catalog, same GameSession/native graph through actual engine Update and first complete GPU publication/retirement. LOGO only; injected pure input, setup-only range, explicit origin0 projection, pinned Tools helper. No production activation, Sound/first battle, OnGUI/player/physical input/native timing acceptance.";
        public int checks,updates,inputs,publications,budgetChunks,journalObservations,catalogNames;
        public uint constructorMilliseconds;public ulong virtualOrigin;
        public double maxActiveMs;public bool retired;public InputIdentity[] sources;
        public string originProvenance,inputProvenance,rangeProvenance,movieHelper,movieHelperSha256,frameSha256;
        public System.Collections.Generic.List<ActiveUpdate> activeUpdates=new();
    }
    private static Result result;private static string output="";private static Stopwatch elapsed;
    private static Sys4CanonicalBootstrapClient client;private static Sys4CanonicalUnityPresenter presenter;
    private static Sys4CanonicalUnityView view;private static GameObject instance;private static byte[] expected;
    private static double captureMs,uploadMs,nativePresentMs;
    internal static ISys4NativeRangeRenderHost CreateSetupRange(Sys4PreparedConfiguredViewHost view,Sys4NativeGraphicsWaitState manager,Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry records)
        =>Sys4CanonicalSetupRange.Create(view,manager,state,records);
    public static void Run()
    {
        try
        {
            result=new Result();var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalBootstrap564Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            expected=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];
            presenter=new Sys4CanonicalUnityPresenter(Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height,bytes=>{
                client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);Buffer.BlockCopy(bytes,0,expected,0,bytes.Length);
            });
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=new Sys4NativeDeviceInput(false,false),FallbackBgm=new Bgm(),
                RangeHost=Sys4CanonicalSetupRange.Create,PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks {
                    BeforePresent=()=>{var atCapture=Stopwatch.GetTimestamp();presenter.BeforePresent();captureMs+=(Stopwatch.GetTimestamp()-atCapture)*1000.0/Stopwatch.Frequency;},
                    Presented=(before,present)=>{nativePresentMs+=present*1000.0/Stopwatch.Frequency;var atUpload=Stopwatch.GetTimestamp();presenter.Presented(before,present);uploadMs+=(Stopwatch.GetTimestamp()-atUpload)*1000.0/Stopwatch.Frequency;}
                },
                MovieHelper=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeMovieTiming547C/Native/x86/movie_graph_probe.exe"),
                MovieHelperSha256="1457c48ceac1caa09812a5f9d09c28991ecb4347ac1c8b3da36fed43a4a5c1cb",
                InitialHostTimeAdvance=0,OriginProvenance="Development journal projection0; live clock never held during cold setup; native absolute epoch unproved",
                InputProvenance="Pure native input fixture; no physical polls",RangeProvenance="Setup-only fail-on-draw range; prepared device owns actual range"
            };
            client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.Logo,250000,10000);
            Check(ReferenceEquals(client.Game.ActiveVm,client.Prepared.Core.Vm)&&ReferenceEquals(client.Prepared.Vfs,vfs),"same VM and VFS adopted");
            Check(client.Game.Prologue==null&&client.Game.NativeInputOrdinal==0,"fresh canonical input epoch, no legacy bootstrap");
            Check(client.Journal!=null&&client.Prepared.Clock!=null&&!client.Prepared.Clock.IsReplay,"live native clock journal");
            Check(client.Catalog!=null&&client.Catalog.RequiredGlyphs>0,"live read-only font catalog");
            result.constructorMilliseconds=client.ConstructorMilliseconds;result.virtualOrigin=client.Journal.VirtualOrigin;
            result.catalogNames=client.Catalog.EnumeratedNames;
            result.originProvenance=client.OriginProvenance;result.inputProvenance=client.InputProvenance;result.rangeProvenance=client.RangeProvenance;
            result.movieHelper=host.MovieHelper;result.movieHelperSha256=host.MovieHelperSha256;
            result.sources=client.Inputs.Identities.Select(x=>new InputIdentity{logicalId=x.LogicalId,path=x.SourcePath,sha256=x.Sha256,length=x.Length,offset=x.Offset}).ToArray();
            instance=new GameObject("Owned runtime bootstrap564 fixture"){hideFlags=HideFlags.HideAndDontSave};
            view=instance.AddComponent<Sys4CanonicalUnityView>();view.enabled=false;view.runInEditMode=true;
            view.Attach(client.Game,presenter,()=>default,tick=>{if(presenter.Publication.PublishedFrames==0)throw new InvalidOperationException("Stopped before first complete publication: "+tick.Status);});
            elapsed=Stopwatch.StartNew();view.enabled=true;EditorApplication.update+=Poll;EditorApplication.QueuePlayerLoopUpdate();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Check(bool condition,string name){result.checks++;if(!condition)throw new InvalidOperationException("BootstrapUnity564: "+name);}
    private static void Poll()
    {
        try
        {
            if(view.LastTick.HasValue&&(result.activeUpdates.Count==0||result.activeUpdates[result.activeUpdates.Count-1].update!=view.HostUpdates))
            {
                var trace=view.LastTick.Value.Trace;
                result.activeUpdates.Add(new ActiveUpdate{update=view.HostUpdates,script=trace.ActiveScriptId??-1,offset=trace.StopByteOffset,opcode=trace.StopOpcode,milliseconds=view.LastUpdateMilliseconds,
                    vmMs=view.LastVmMilliseconds,frameMs=view.LastFrameMilliseconds,captureMs=captureMs,uploadMs=uploadMs,nativePresentMs=nativePresentMs});
                captureMs=uploadMs=nativePresentMs=0;
            }
            if(elapsed.Elapsed.TotalSeconds>45)throw new TimeoutException("Owned first complete publication deadline");
            if(presenter.Publication.PublishedFrames==0){EditorApplication.QueuePlayerLoopUpdate();return;}
            view.enabled=false;result.updates=view.HostUpdates;result.inputs=client.Game.RecordedInputs.Count;
            result.publications=presenter.Publication.PublishedFrames;result.budgetChunks=client.Game.CanonicalContinuationCount;
            result.journalObservations=client.Journal.Count;result.maxActiveMs=view.MaximumUpdateMilliseconds;
            Check(view.HostUpdates>0&&client.Game.NativeInputOrdinal>0,"actual engine Update/input owner");
            Check(presenter.CurrentFrame!=null&&result.publications>0,"first complete texture published");
            Check(!client.Game.CanonicalWorkPending&&result.budgetChunks==0,"no partial/budget frame acceptance");
            CanonicalFrontendUnity557Probe.VerifyViewport(output,presenter,expected,Sys4CanonicalDeviceStack.Width,Sys4CanonicalDeviceStack.Height);
            File.WriteAllBytes(Path.Combine(output,"first-published.rgba"),expected);
            using(var hash=SHA256.Create())result.frameSha256=BitConverter.ToString(hash.ComputeHash(expected)).Replace("-","").ToLowerInvariant();
            using(var file=File.Create(Path.Combine(output,"host-clock-journal.bin")))using(var writer=new BinaryWriter(file))client.Journal.Write(writer,client.Game.NativeInputOrdinal);
            Check(result.journalObservations>0,"actual clock observations retained");
            view.Release();Check(!client.Game.HasCanonicalSession&&presenter.CurrentFrame==null,"view retires adopted native graph and presentation");
            client.Dispose();Check(!client.Game.HasCanonicalSession,"client retirement idempotent after view");result.retired=true;
            UnityEngine.Object.DestroyImmediate(instance);instance=null;Finish();
        }
        catch(Exception e){Fail(e);}
    }
    private static void Fail(Exception e){if(result==null)result=new Result();result.status="FAIL";result.failure+=e+Environment.NewLine;UnityEngine.Debug.LogException(e);Finish();}
    private static void Finish()
    {
        EditorApplication.update-=Poll;
        try{if(instance!=null){view.enabled=false;view.Release();UnityEngine.Object.DestroyImmediate(instance);instance=null;}client?.Dispose();presenter?.Dispose();}
        catch(Exception e){result.status="FAIL";result.failure+=e+Environment.NewLine;UnityEngine.Debug.LogException(e);}
        if(output!="")File.WriteAllText(Path.Combine(output,"canonical-bootstrap-unity564.json"),JsonUtility.ToJson(result,true));
        EditorApplication.Exit(result.status=="PASS"?0:1);
    }
}
}
