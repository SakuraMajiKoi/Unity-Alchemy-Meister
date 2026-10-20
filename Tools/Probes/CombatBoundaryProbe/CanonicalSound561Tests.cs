using System.Runtime.InteropServices;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalSound561Tests
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]private static extern IntPtr CreateWindowExW(uint exStyle,string className,string? name,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")]private static extern bool DestroyWindow(IntPtr window);
    [DllImport("user32.dll")]private static extern bool IsWindow(IntPtr window);
    internal static void Run(string root,string output,Sys4CanonicalRuntimeFiles? deployed=null)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool yes,string name){checks++;if(!yes)throw new InvalidOperationException("CanonicalSound561: "+name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var settings=vfs.ReadAllBytes("SYS4INI.BIN");var a=Path.Combine(root,"Tools/Artifacts/CombatC3Animated");
        var worker=deployed?.CodecWorker??Path.Combine(a,"OggCodecWorker489Final/Build/kamidori_ogg_codec_worker489.exe");var codec=deployed?.CodecDll??Path.Combine(a,"ManagedOgg384Final/x86/ogg_codec_candidate382.dll");
        const string workerSha="e09309c56d34c91c454fae988559ce840792ce21934446e330cf24ae98d74f0b";
        var missing=false;try{using var invalid=new Sys4CanonicalSoundHost(vfs,settings,worker,workerSha,codec,IntPtr.Zero,false,true,Sys4NativePcmPrecision.Single24);}catch(InvalidOperationException){missing=true;}
        Check(missing,"runtime profile requires explicit supplied window before native allocation");
        var owned=new Sys4CanonicalSoundHost(vfs,settings,worker,workerSha,codec,IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24);var ownedWindow=owned.WindowHandle;
        try
        {
            Check(owned.OwnsWindow&&IsWindow(ownedWindow)&&owned.Bank.DiagnosticMute&&owned.BootResult==1,"explicit owned hidden profile booted and muted");
            Check(owned.PrepareBattleMusicCandidate(32,1),"authored selected music candidate prepared through shared runtime owner");
            Check(owned.PrepareSelectedBattleMusic(32,1,out var completion,out var reused)&&reused&&completion!=null,"exact owned candidate task reused");
            Check(completion!.Wait(60000)&&completion.IsCompletedSuccessfully,"cold completion joined before immediate Start");
            owned.Pcm.Start(32,1);Check(owned.Protocol.ReadKnownChannel(11)!=null,"prepared music bound actual native channel through existing backend");
            Check(owned.Se.Load(2,13380)==1&&owned.Se.Start(2,0)==1,"ordinary SE020load/start through existing SE owner");
            Check(owned.Bank.WorkerFailure==null&&owned.Bank.DiagnosticMute,"real notification owner healthy and all buffers diagnostically muted");
        }
        finally{owned.Dispose();}
        Check(!IsWindow(ownedWindow)&&owned.Bank.Device408==IntPtr.Zero&&!owned.Protocol.Control408Present,"owned window destroyed only after channels/bank/streams/workers retirement");
        owned.Dispose();Check(owned.Bank.Device408==IntPtr.Zero,"successful teardown idempotent");
        var borrowed=CreateWindowExW(0x08000080,"STATIC",null,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
        if(borrowed==IntPtr.Zero)throw new InvalidOperationException("Owned test borrower window unavailable");
        try
        {
            using(var sound=new Sys4CanonicalSoundHost(vfs,settings,worker,workerSha,codec,borrowed,false,true,Sys4NativePcmPrecision.Single24))
            {Check(!sound.OwnsWindow&&sound.WindowHandle==borrowed&&sound.Bank.DiagnosticMute&&sound.BootResult==1,"runtime consumes supplied process-owned window by reference");}
            Check(IsWindow(borrowed),"Sound retirement never destroys borrowed game window");
        }
        finally{if(!DestroyWindow(borrowed))throw new InvalidOperationException("External fixture window retirement failed");}
        File.WriteAllText(Path.Combine(output,"canonical-sound561.json"),JsonSerializer.Serialize(new{status="PASS",checks,diagnosticMute=true,originalExecuted=false,deployedRuntime=deployed!=null,worker,codec,scope="Shared runtime first-run Sound boot, exact selected BGM32prepared task reuse/completion, real PCM/SE020playback under diagnostic mute, notification health and owned-versus-borrowed hidden process-window retirement. No audio audition, native bank destructor/full error-path equivalence, production bootstrap/player or gameplay performance acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} canonical shared Sound checks");
    }
}
