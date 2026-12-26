#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;
namespace Kamidori.Runtime
{
// Opt-in quiet mode for owned automated diagnostics only (--canonical-diagnostic-quiet).
// Workstation hygiene, not game behaviour: it mutes this process's own Windows audio
// session (OS mixer; every native/Unity sound owner, request and VM state is unchanged)
// and keeps this process's own top-level windows hidden. Never activates, focuses,
// moves or raises a window, never touches another process. Normal user runs never pass it.
internal static class Sys4CanonicalDiagnosticQuiet
{
    internal static bool Active{get;private set;}
    internal static string AudioStatus{get;private set;}="not-requested";
    internal static int HideCalls{get;private set;}
    internal static int HelperSessionsMuted{get;private set;}
    private const int SwHide=0;
    [DllImport("user32.dll")]private static extern bool ShowWindow(IntPtr window,int command);
    [DllImport("user32.dll")]private static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")]private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
    private delegate bool ThreadWindow(IntPtr window,IntPtr argument);
    [DllImport("user32.dll")]private static extern bool EnumThreadWindows(uint thread,ThreadWindow callback,IntPtr argument);

    [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]private class MMDeviceEnumerator{}
    [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator{int NotImpl1();[PreserveSig]int GetDefaultAudioEndpoint(int dataFlow,int role,out IMMDevice device);}
    [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice{[PreserveSig]int Activate(ref Guid iid,int context,IntPtr parameters,[MarshalAs(UnmanagedType.IUnknown)]out object instance);}
    [ComImport,Guid("BFA971F1-4D5E-40BB-935E-967039BFBEE4"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionManager{[PreserveSig]int GetAudioSessionControl(IntPtr session,int flags,out IntPtr control);[PreserveSig]int GetSimpleAudioVolume(IntPtr session,int flags,out ISimpleAudioVolume volume);}
    // Session enumeration (helper processes play movie audio in their own OS sessions). Unused vtable slots are placeholders.
    [ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionManager2{int S0();int S1();[PreserveSig]int GetSessionEnumerator(out IAudioSessionEnumerator sessions);}
    [ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionEnumerator{[PreserveSig]int GetCount(out int count);[PreserveSig]int GetSession(int index,out IAudioSessionControl2 session);}
    [ComImport,Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IAudioSessionControl2{int C0();int C1();int C2();int C3();int C4();int C5();int C6();int C7();int C8();int C9();int C10();[PreserveSig]int GetProcessId(out uint process);}
    [ComImport,Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISimpleAudioVolume{[PreserveSig]int SetMasterVolume(float level,ref Guid context);[PreserveSig]int GetMasterVolume(out float level);[PreserveSig]int SetMute(bool mute,ref Guid context);[PreserveSig]int GetMute(out bool mute);}

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Install()
    {
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"--canonical-diagnostic-quiet")<0)return;
        Active=true;
        Application.runInBackground=true;
        MuteOwnSession();
        HideOwnWindows();
        Application.onBeforeRender+=KeepHidden;
        UnityEngine.Debug.Log("CANONICAL_DIAGNOSTIC_QUIET audio="+AudioStatus+" hideCalls="+HideCalls);
    }
    // Default render endpoint, this process's default (GUID_NULL) session; DirectSound
    // and Unity output of this process share it. Failure is reported, not hidden.
    private static void MuteOwnSession()
    {
        try
        {
            var enumerator=(IMMDeviceEnumerator)new MMDeviceEnumerator();
            var hr=enumerator.GetDefaultAudioEndpoint(0,1,out var device);if(hr!=0){AudioStatus="no-endpoint:"+hr.ToString("X8");return;}
            var iid=typeof(IAudioSessionManager).GUID;
            hr=device.Activate(ref iid,0x17,IntPtr.Zero,out var managerObject);if(hr!=0){AudioStatus="activate:"+hr.ToString("X8");return;}
            sessionManager=managerObject as IAudioSessionManager2;
            hr=((IAudioSessionManager)managerObject).GetSimpleAudioVolume(IntPtr.Zero,0,out var volume);if(hr!=0){AudioStatus="session:"+hr.ToString("X8");return;}ownVolume=volume;
            var context=Guid.Empty;hr=volume.SetMute(true,ref context);if(hr!=0){AudioStatus="mute:"+hr.ToString("X8");return;}
            volume.GetMute(out var muted);AudioStatus=muted?"session-muted":"mute-not-confirmed";
        }
        catch(Exception error){AudioStatus="exception:"+error.GetType().Name;}
    }
    private static IAudioSessionManager2? sessionManager;
    private static ISimpleAudioVolume? ownVolume;
    // AudioStatus records startup setup. Proof routes recheck the same process
    // session immediately before a guarded DirectSound gain release.
    internal static bool ConfirmOwnSessionMuted969()
    {
        if(!Active||AudioStatus!="session-muted"||ownVolume==null)return false;
        try{return ownVolume.GetMute(out var muted)==0&&muted;}
        catch{return false;}
    }
    private static uint ownProcess;
    private static readonly System.Collections.Generic.HashSet<uint> mutedHelpers=new();
    // Mutes sessions of this process and of helpers it started itself (owned-process registry). Other apps untouched.
    private static void MuteHelperSessions()
    {
        if(sessionManager==null)return;
        try
        {
            if(sessionManager.GetSessionEnumerator(out var sessions)!=0)return;
            if(sessions.GetCount(out var count)!=0)return;
            if(ownProcess==0){using var self=Process.GetCurrentProcess();ownProcess=(uint)self.Id;}var own=ownProcess;
            for(var i=0;i<count;i++)
            {
                if(sessions.GetSession(i,out var control)!=0||control.GetProcessId(out var pid)!=0)continue;
                if(pid!=own&&!Kamidori.Scripting.Sys4OwnedProcessStart.WasStarted((int)pid))continue;
                if(control is not ISimpleAudioVolume volume)continue;
                if(volume.GetMute(out var muted)==0&&muted)continue;
                var context=Guid.Empty;if(volume.SetMute(true,ref context)==0&&pid!=own&&mutedHelpers.Add(pid))HelperSessionsMuted++;
            }
        }
        catch(Exception error){AudioStatus="helper-exception:"+error.GetType().Name;}
    }
    // Cached own handles are rechecked each frame (one user32 call each); the
    // thread scan repeats only every 120 frames to pick up late-created windows.
    private static readonly System.Collections.Generic.HashSet<IntPtr> owned=new();
    private static int frames;
    private static void KeepHidden()
    {
        if(++frames%30==0)MuteHelperSessions();
        if(frames%120==0){HideOwnWindows();return;}
        foreach(var window in owned)if(IsWindowVisible(window)){ShowWindow(window,SwHide);HideCalls++;}
    }
    private static void HideOwnWindows()
    {
        using var process=Process.GetCurrentProcess();var id=(uint)process.Id;
        ThreadWindow visit=(window,_)=>{
            if(GetWindowThreadProcessId(window,out var owner)!=0&&owner==id){owned.Add(window);if(IsWindowVisible(window)){ShowWindow(window,SwHide);HideCalls++;}}
            return true;};
        foreach(ProcessThread thread in process.Threads){using(thread)EnumThreadWindows((uint)thread.Id,visit,IntPtr.Zero);}
    }
}
}
#endif
