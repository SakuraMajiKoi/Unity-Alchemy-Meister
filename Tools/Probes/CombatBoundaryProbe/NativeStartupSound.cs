using System.Runtime.InteropServices;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Native 00415A20 Sound slice for the canonical startup VM: physical Sound boot,
// music base selector from first-run stored sound:Music, PCM backend 0046DE80 and
// SE manager 0048A0B0. Explicit diagnostic mute and an owned hidden tool window
// stand in for the native main window; neither is native behavior.
internal sealed class NativeStartupSound : IDisposable
{
    [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    private static extern IntPtr CreateWindowExW(uint exStyle,string className,string? name,uint style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
    [DllImport("user32.dll")] private static extern bool DestroyWindow(IntPtr window);
    private sealed class BootHost : ISys4NativeSoundBootHost
    {
        public void ReportLibraryFailure(IntPtr window)=>throw new InvalidOperationException("Native Sound library failure");
        public bool ConfirmDisableAfterBootstrapFailure(IntPtr window)=>throw new InvalidOperationException("Native Sound bootstrap failure");
        public void ClearEngineFlag24()=>throw new InvalidOperationException("Native Sound flag24");
        public void WriteStored(string key,int value)=>throw new InvalidOperationException("Native Sound stored write");
    }
    private readonly IntPtr window;
    internal readonly List<string> Diagnostics=new(),CodecDiagnostics=new();
    internal readonly List<(int Channel,int Attenuation)> Attenuations=new();
    internal Sys4NativeStartupSoundConfig Config {get;}
    internal Sys4NativeSoundBankProtocol Protocol {get;}
    internal Sys4NativeDirectSoundBank Bank {get;}
    internal Sys4NativePcmBgmBackend Pcm {get;}
    internal ISys4NativeBgmFadeBackend Music {get;}
    internal Sys4NativeSeManager Se {get;}
    internal int BootResult {get;}

    internal NativeStartupSound(LegacyGameVfs vfs,byte[] settings,string worker,string workerSha,string codecDll)
    {
        Config=Sys4NativeStartupSoundConfig.ResolveFirstRun(settings);
        window=CreateWindowExW(0x08000080,"STATIC",null,0x80000000,0,0,1,1,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
        if(window==IntPtr.Zero)throw new InvalidOperationException("Owned hidden Sound window");
        Sys4NativeDirectSoundBank? bank=null;
        Protocol=new Sys4NativeSoundBankProtocol((c,s)=>Diagnostics.Add("invalid:"+c),(c,m)=>throw new InvalidOperationException("Native Sound readiness"),(c,v)=>bank!.ApplyVolume(c,v));
        Bank=bank=new Sys4NativeDirectSoundBank(Protocol,Diagnostics.Add){DiagnosticMute=true,MainThreadPrecision=Sys4NativePcmPrecision.Single24};
        bank.ObserveAttenuation=(c,a)=>{lock(Attenuations)Attenuations.Add((c,a));};
        BootResult=Sys4NativeSoundBoot.Run(Protocol,bank,Sys4NativeSoundPreferences.Resolve(_=>null),window,new BootHost());
        var catalog=new Sys4NativeVfsPcmCatalog(vfs);
        var factory=new Sys4NativeOggSoundFactory(bank,()=>Sys4NativeOggCodecWorker.Start(worker,workerSha,codecDll,24,CodecDiagnostics.Add),Diagnostics.Add);
        var pcmSound=new Sys4NativeDirectSoundPcmSound(Protocol,bank,factory,Diagnostics.Add);
        // 00415A20 order: 00469DB0 selector, 0046DE80 PCM bind, 0048A0B0 SE bind and +414.
        Pcm=new Sys4NativePcmBgmBackend(new Sys4NativePcmInitialMusicTables(Sys4IndexReader.ReadNativeMusic(settings).PcmBackendWords)){MusicControl408=catalog.ResourceManager};
        Music=Config.SelectMusicBackend(Pcm);
        Pcm.Bind(pcmSound,catalog);
        Se=new Sys4NativeSeManager();Se.Bind(new object(),pcmSound,catalog);Se.Enabled414=Config.SeEnabled414;
        if(Config.AppliesMasterVolume)throw new NotSupportedException("Stored master volume reapply is not modelled.");
    }
    // Owned teardown: unload every known channel, then retire the bank and window.
    public void Dispose()
    {
        try{for(var c=0;c<13;c++)if(Protocol.ReadKnownChannel(c)!=null)Protocol.Unload(c);Bank.Dispose();}
        finally{DestroyWindow(window);}
    }
}
