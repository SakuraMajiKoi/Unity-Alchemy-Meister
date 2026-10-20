using System;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEditor;
using UnityEngine;

namespace Kamidori.Editor
{
public static class CanonicalSoundUnity561Probe
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]private static extern IntPtr CreateWindowExW(uint exStyle,string className,string name,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")]private static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")]private static extern bool IsWindow(IntPtr window);
    [Serializable] private sealed class Result
    {
        public string status="PASS",failure="",unity=Application.unityVersion;
        public int checks;
        public bool diagnosticMute=true,originalExecuted=false,productionActivated=false;
        public string scope="Unity Mono Editor wrapper inherits one shared runtime first-run Sound graph. Prepared BGM32/SE020 playback under diagnostic mute, selected task readiness/reuse, worker health, normal owned/borrowed hidden-window retirement. No audition, full native failure/destructor equivalence, game route/performance or production acceptance.";
    }
    public static void Run()
    {
        var result=new Result();var output="";CanonicalSessionSound owned=null;IntPtr external=IntPtr.Zero;
        try
        {
            var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-canonicalSound561Artifacts");
            if(at<0||at+1>=args.Length)throw new InvalidOperationException("Owned artifact path required");
            output=Path.GetFullPath(args[at+1]);var root=Directory.GetParent(Application.dataPath).Parent.FullName;
            if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Output outside workspace");
            void Check(bool yes,string name){result.checks++;if(!yes)throw new InvalidOperationException("UnitySound561: "+name);}
            var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
            var settings=vfs.ReadAllBytes("SYS4INI.BIN");var artifacts=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
            var worker=Path.Combine(artifacts,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe");var codec=Path.Combine(artifacts,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
            const string workerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
            owned=new CanonicalSessionSound(vfs,settings,worker,workerSha,codec);var window=owned.WindowHandle;
            Check(owned is Sys4CanonicalSoundHost&&owned.OwnsWindow&&owned.Bank.DiagnosticMute&&owned.BootResult==1,"Editor fixture reuses shared graph with explicit mute/window profile");
            Check(owned.PrepareBattleMusicCandidate(32,1)&&owned.PrepareSelectedBattleMusic(32,1,out var task,out var reused)&&reused&&task!=null,"selected candidate exact task reused");
            // Separate lookup avoids short-circuit definite-assignment assumptions.
            owned.PrepareSelectedBattleMusic(32,1,out var completion,out _);
            Check(completion.Wait(60000)&&completion.IsCompletedSuccessfully,"cold media readiness joined");
            owned.Pcm.Start(32,1);Check(owned.Protocol.ReadKnownChannel(11)!=null,"existing PCM backend loads native channel");
            Check(owned.Se.Load(2,13380)==1&&owned.Se.Start(2,0)==1,"ordinary SE020 existing loader/player");
            Check(owned.Bank.WorkerFailure==null&&owned.Bank.DiagnosticMute,"owned notification healthy and inaudible");
            owned.Dispose();Check(!IsWindow(window)&&owned.Bank.Device408==IntPtr.Zero,"joined retirement before owned window release");owned.Dispose();owned=null;
            external=CreateWindowExW(0x08000080,"STATIC",null,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            if(external==IntPtr.Zero)throw new InvalidOperationException("Owned test borrower window unavailable");
            using(var runtime=new Sys4CanonicalSoundHost(vfs,settings,worker,workerSha,codec,external,false,true,Sys4NativePcmPrecision.Single24))
            {Check(!runtime.OwnsWindow&&runtime.WindowHandle==external&&runtime.Bank.DiagnosticMute&&runtime.BootResult==1,"runtime borrows supplied process window");}
            Check(IsWindow(external),"runtime never destroys borrowed game window");
        }
        catch(Exception e){result.status="FAIL";result.failure=e.ToString();Debug.LogException(e);}
        finally
        {
            try{owned?.Dispose();if(external!=IntPtr.Zero&&!DestroyWindow(external))throw new InvalidOperationException("External fixture window retirement failed");}
            catch(Exception e){result.status="FAIL";result.failure+=Environment.NewLine+e;Debug.LogException(e);}
            if(output.Length>0)File.WriteAllText(Path.Combine(output,"canonical-sound-unity561.json"),JsonUtility.ToJson(result,true));
            EditorApplication.Exit(result.status=="PASS"?0:1);
        }
    }
}
}
