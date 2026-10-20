using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalBootstrapPrepare566Probe
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]private static extern IntPtr CreateWindowExW(uint exStyle,string className,string name,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")]private static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")]private static extern bool IsWindow(IntPtr window);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW",SetLastError=true)]private static extern IntPtr GetProcedure(IntPtr window,int index);
    private sealed class UnusedBgm : ISys4NativeBgmFadeBackend
    {
        public int ReadStoredBaseVolume()=>throw new InvalidOperationException("Shared Sound must replace setup BGM");
        public bool IsPlaying()=>throw new InvalidOperationException("Shared Sound must replace setup BGM");
        public void SetBaseAndPhysicalVolume(int v)=>throw new InvalidOperationException("Unused BGM");
        public void StoreBaseVolume(int v)=>throw new InvalidOperationException("Unused BGM");
        public void ApplyPhysicalVolume(int v)=>throw new InvalidOperationException("Unused BGM");
        public void Start(int id,int mode)=>throw new InvalidOperationException("Unused BGM");public void Stop()=>throw new InvalidOperationException("Unused BGM");
    }
    private sealed class Owners
    {
        internal IntPtr Window;internal Sys4NativeWindowInput Input;internal Sys4CanonicalBootstrapClient Client;
        internal void Retire()
        {
            Client?.Dispose();Input?.Dispose();
            if(Window!=IntPtr.Zero){if(!DestroyWindow(Window))throw new InvalidOperationException("Owned hidden fixture window retirement failed");Window=IntPtr.Zero;}
        }
    }
    private static readonly List<Owners> failedRetirements=new();
    [Serializable] private sealed class Identity {public string logicalId,sha256;public int length;}
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public string scope="Shared first-battle bootstrap loading/retirement only, deployed owned/public helpers, actual Sound first-run PCM/catalog/readiness and real owned hidden-window input procedure install/restore. No GameSession Tick, key/physical level polling, input injection, focus, desktop capture, gameplay frame or audio audition; no default activation/native/player acceptance.";
        public int checks,closureScripts,liveCatalogNames,inputHeldPolls,inputEdgePolls,journalObservations,preparedMusic,retainedSe,loopMusicPrepared571;
        public uint constructorMilliseconds;public double setupMilliseconds;
        public string runtimeDirectory,originProvenance,inputProvenance,rangeProvenance;
        public bool retired,borrowedWindowSurvived,nativeWindowProcedureRestored;public Identity[] sources;
        public int registeredSources,registeredAliases;public int[] deferredRegisteredSources;
    }
    public static void Run()
    {
        var result=new Result();var output="";var owners=new Owners();
        try
        {
            var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalPrepare566Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("BootstrapPrepare566: "+name);}
            if(IntPtr.Size!=8)throw new NotSupportedException("Pinned Unity Editor procedure fixture is x64");
            var runtime=Sys4CanonicalRuntimeFiles.Load(Path.Combine(Application.streamingAssetsPath,"CanonicalRuntime/Win32"));result.runtimeDirectory=runtime.DirectoryPath;
            owners.Window=CreateWindowExW(0x08000080,"STATIC",null,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            if(owners.Window==IntPtr.Zero)throw new InvalidOperationException("Owned hidden fixture window unavailable");
            var original=GetProcedure(owners.Window,-4);Check(original!=IntPtr.Zero,"owned window has an original procedure");
            var device=new Sys4NativeDeviceInput(false,false);owners.Input=Sys4NativeWindowInput.CreateNative(owners.Window,device);
            Check(GetProcedure(owners.Window,-4)!=original,"window-local procedure installed on this owned hidden window");
            var host=new Sys4CanonicalBootstrapClient.Host {
                DeviceInput=owners.Input,FallbackBgm=new UnusedBgm(),RangeHost=CanonicalBootstrapUnity564Probe.CreateSetupRange,
                PresentHooks=new Sys4CanonicalDeviceStack.PresentHooks {BeforePresent=()=>throw new InvalidOperationException("Loading fixture cannot publish active frames"),Presented=(_,_)=>throw new InvalidOperationException("Loading fixture cannot present")},
                SoundWindow=owners.Window,AllowHiddenSoundFixtureWindow=false,DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24,
                InitialHostTimeAdvance=0,OriginProvenance="Development projection0; actual native journal/constructor observations, no native epoch equivalence",
                InputProvenance="Owned hidden STATIC fixture window; native local hook installed/restored; no Tick or physical polling",
                RangeProvenance="Setup-only fail-on-draw; actual canonical device owns prepared range"
            };
            runtime.Configure(host);
            var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            var watch=Stopwatch.StartNew();owners.Client=Sys4CanonicalBootstrapClient.Prepare(vfs,host,Sys4CanonicalBootstrapClient.Profile.FirstBattle,250000,10000);
            result.setupMilliseconds=watch.Elapsed.TotalMilliseconds;var client=owners.Client;
            Check(client.Game.HasCanonicalSession&&ReferenceEquals(client.Game.ActiveVm,client.Prepared.Core.Vm),"same prepared first-battle VM adopted by GameSession");
            Check(client.Inputs.Op!=null&&client.Inputs.Title!=null&&client.Inputs.Identities.Count==4,"authored full startup inputs loaded");
            Check(client.Prepared.Frames!=null&&client.Prepared.Movies!=null&&client.Prepared.Device!=null,"one native frame/movie/device graph");
            Check(client.Prepared.Closure.ContainsKey(Sys4CanonicalMapImages.Btl),"prepared closure includes battle script");
            Check(client.Game.NativeInputOrdinal==0&&client.Game.RecordedInputs.Count==0,"cold preparation never executes active GameSession pass");
            Check(device.HeldPollCount==0&&device.EdgePollCount==0,"loading never samples held/edge input levels");
            Check(client.Catalog!=null&&client.Catalog.RequiredGlyphs>0,"live catalog prepared in same client");
            Check(client.StartupMusicPrepared>0,"authored TITLE music eligible preparation completed before activation");
            Check(client.LoopMusicPrepared>=3,"shared factory joins authored SC0000looping music before first use");
            Check(client.RegisteredSources!=null&&client.Prepared.Closure.Keys.All(client.RegisteredSources.CanPrepareCold),"known registered sources remain unprepared before font/text preparation");
            Check(!ReferenceEquals(client.Prepared.Vfs,vfs),"same GameSession/native graph adopts source-admission VFS facade");
            result.registeredSources=client.RegisteredSources.RegisteredCount;result.registeredAliases=client.RegisteredSources.AliasCount;
            result.deferredRegisteredSources=client.RegisteredSources.DeferredColdResources.ToArray();
            result.preparedMusic=client.StartupMusicPrepared;result.retainedSe=client.StartupSeRetained;
            result.loopMusicPrepared571=client.LoopMusicPrepared;
            result.closureScripts=client.Prepared.Closure.Count;result.liveCatalogNames=client.Catalog.EnumeratedNames;
            result.constructorMilliseconds=client.ConstructorMilliseconds;result.journalObservations=client.Journal.Count;
            result.originProvenance=client.OriginProvenance;result.inputProvenance=client.InputProvenance;result.rangeProvenance=client.RangeProvenance;
            result.inputHeldPolls=device.HeldPollCount;result.inputEdgePolls=device.EdgePollCount;
            result.sources=client.Inputs.Identities.Select(x=>new Identity{logicalId=x.LogicalId,sha256=x.Sha256,length=x.Length}).ToArray();
            using(var file=File.Create(Path.Combine(output,"startup-clock-journal.bin")))using(var writer=new BinaryWriter(file))client.Journal.Write(writer,0);
            client.Dispose();Check(!client.Game.HasCanonicalSession,"native graph retired before borrowed window/input");
            result.borrowedWindowSurvived=IsWindow(owners.Window);Check(result.borrowedWindowSurvived,"Sound never destroys borrowed input window");
            owners.Input.Dispose();result.nativeWindowProcedureRestored=GetProcedure(owners.Window,-4)==original;
            Check(result.nativeWindowProcedureRestored,"original procedure restored after native retirement");
            owners.Retire();Check(owners.Window==IntPtr.Zero,"external owner destroys its own hidden window last");result.retired=true;
        }
        catch(Exception e)
        {
            if(e is Sys4CanonicalBootstrapClient.IncompleteRetirement incomplete)owners.Client=incomplete.Client;
            result.status="FAIL";result.failure=e.ToString();UnityEngine.Debug.LogException(e);
        }
        finally
        {
            try{owners.Retire();}
            catch(Exception e){failedRetirements.Add(owners);result.status="FAIL";result.failure+=Environment.NewLine+e;UnityEngine.Debug.LogException(e);}
            if(output!="")File.WriteAllText(Path.Combine(output,"canonical-prepare-unity566.json"),JsonUtility.ToJson(result,true));
            EditorApplication.Exit(result.status=="PASS"?0:1);
        }
    }
}
}
