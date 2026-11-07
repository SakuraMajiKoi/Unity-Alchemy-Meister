#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
[UnmanagedFunctionPointer(CallingConvention.Winapi)]
internal delegate IntPtr Sys4OwnedWindowProcedure(IntPtr window,uint message,IntPtr word,IntPtr longWord);
internal interface ISys4OwnedWindowApi
{
    bool IsCurrentProcessWindow(IntPtr window);
    bool IsFocused(IntPtr window);
    bool SwapMouseButtons {get;}
    short KeyState(int key);
    IntPtr Procedure(IntPtr window);
    IntPtr SetProcedure(IntPtr window,IntPtr procedure);
    IntPtr CallProcedure(IntPtr procedure,IntPtr window,uint message,IntPtr word,IntPtr longWord);
    void PostClose(IntPtr window);
}
// Capture only messages delivered to an explicitly supplied window owned by
// this process. No global hooks, input injection, window search or desktop capture.
// This internal owner remains unactivated until the recorded session policy joins.
internal sealed class Sys4NativeWindowInput : ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost,ISys4NativeInputSkipAlias,IDisposable
{
    private static readonly Dictionary<IntPtr,Sys4NativeWindowInput> owners=new();
    private readonly IntPtr window,previous,procedurePointer;
    private readonly ISys4OwnedWindowApi api;
    private readonly Sys4NativeDeviceInput device;
    private readonly Sys4OwnedWindowProcedure procedure;
    private readonly Func<int,bool> keyHeld;
    private Exception? callbackFailure;
    private bool disposed;
    internal Sys4NativeWindowInput(IntPtr window,ISys4OwnedWindowApi api,Sys4NativeDeviceInput device)
    {
        this.api=api??throw new ArgumentNullException(nameof(api));
        this.device=device??throw new ArgumentNullException(nameof(device));this.window=window;
        keyHeld=ReadKeyHeld;
        if(window==IntPtr.Zero||!api.IsCurrentProcessWindow(window))
            throw new InvalidOperationException("Input capture requires this process's game window.");
        if(owners.ContainsKey(window))throw new InvalidOperationException("Game window input capture already installed.");
        procedure=WindowProcedure;procedurePointer=Marshal.GetFunctionPointerForDelegate(procedure);
        previous=api.Procedure(window);
        if(previous==IntPtr.Zero)throw new InvalidOperationException("Game window procedure is unavailable.");
        // Root the delegate before publication to Win32; failed installation
        // removes ownership without replacing a foreign procedure.
        owners.Add(window,this);
        try
        {
            var replaced=api.SetProcedure(window,procedurePointer);
            if(replaced!=previous)
            {
                if(replaced!=IntPtr.Zero){previous=replaced;api.SetProcedure(window,replaced);}
                throw new InvalidOperationException("Game window procedure changed during installation.");
            }
        }
        catch(Exception failure)
        {
            callbackFailure=failure;
            // Keep the callback rooted if installation/rollback left it
            // reachable. A constructor failure must not leave a dangling thunk.
            try{if(api.Procedure(window)!=procedurePointer)owners.Remove(window);}catch{}
            throw;
        }
    }
    internal static Sys4NativeWindowInput CreateNative(IntPtr ownedWindow,Sys4NativeDeviceInput device)
        =>new(ownedWindow,new Win32Api(),device);
    private void RequireAvailable()
    {
        if(disposed)throw new ObjectDisposedException(nameof(Sys4NativeWindowInput));
        if(callbackFailure!=null)throw new InvalidOperationException("Game window input capture failed.",callbackFailure);
    }
    internal void CaptureMessage(uint message,IntPtr word,IntPtr longWord)
    {
        RequireAvailable();
        switch(message)
        {
            case 0x100: // Native0048DD90 WM_KEYDOWN; previous-down bit30.
                var key=unchecked((int)word.ToInt64());var repeated=(longWord.ToInt64()&(1L<<30))!=0;
                if(key==0x1B&&!repeated)api.PostClose(window);
                else device.QueueKeyDown(key,repeated);
                break;
            case 0x201:device.QueueMouseMessage(0,true);break;
            case 0x202:device.QueueMouseMessage(0,false);break;
            case 0x204:device.QueueMouseMessage(1,true);break;
            case 0x205:device.QueueMouseMessage(1,false);break;
        }
    }
    private IntPtr WindowProcedure(IntPtr deliveredWindow,uint message,IntPtr word,IntPtr longWord)
    {
        // Never let a managed exception unwind through Unity's native procedure.
        try{if(deliveredWindow==window&&!disposed)CaptureMessage(message,word,longWord);}
        catch(Exception failure){callbackFailure=failure;}
        var result=api.CallProcedure(previous,deliveredWindow,message,word,longWord);
        if(message==0x82&&deliveredWindow==window) // WM_NCDESTROY: no future callbacks.
        {disposed=true;owners.Remove(window);}
        return result;
    }
    private void CaptureMouse(bool focused)
    {
        if(!device.KeyboardMouseEnabled||!focused){device.CaptureMouseLevels(false,false,false);return;}
        // Native tests FF00, not only8000. WM identities are already swapped;
        // held sampling reads physical VK1/2 and applies current OS swap once.
        var left=(unchecked((ushort)api.KeyState(1))&0xFF00)!=0;
        var right=(unchecked((ushort)api.KeyState(2))&0xFF00)!=0;
        device.CaptureMouseLevels(left,right,api.SwapMouseButtons);
    }
    private void CaptureLevels()
    {
        RequireAvailable();var focused=api.IsFocused(window);
        if(device.KeyboardMouseEnabled&&focused)
            device.CaptureVirtualKeyLevels(keyHeld);
        else device.CaptureKeyboard(0,0);
        CaptureMouse(focused);
    }
    private bool ReadKeyHeld(int key)=>(unchecked((ushort)api.KeyState(key))&0xFF00)!=0;
    // The journal must bind configuration writes to the same device sampled by
    // this window owner; a separate pure-device seam would bypass live polling.
    public bool BindingsAvailable { get { RequireAvailable();return device.BindingsAvailable; } }
    public IDisposable BindSkipLevel(Func<bool> level){RequireAvailable();return device.BindSkipLevel(level);}
    public bool TryBindScanCode(int action,int scan,out string? error)
    {RequireAvailable();return device.TryBindScanCode(action,scan,out error);}
    public bool TryBindMouse(int action,int index,out string? error)
    {RequireAvailable();return device.TryBindMouse(action,index,out error);}
    public uint ReadHeldActionMask(){CaptureLevels();return device.ReadHeldActionMask();}
    public uint ReadFlaggedActionMask(){CaptureLevels();return device.ReadFlaggedActionMask();}
    public uint ReadConsumingActionMask(){RequireAvailable();return device.ReadConsumingActionMask();}
    public void ConsumeEdges(){RequireAvailable();device.ConsumeEdges();}
    public uint ReadRawMouseHeldMask()
    {RequireAvailable();CaptureMouse(api.IsFocused(window));return device.ReadRawMouseHeldMask();}
    public void SuppressNextMouseEvent()
    {RequireAvailable();device.SuppressNextMouseEvent=true;}
    public void Dispose()
    {
        if(disposed)return;
        // Do not clobber a later third-party hook or release a callback still
        // reachable through its chain. Retain ownership until window destruction.
        if(api.Procedure(window)!=procedurePointer)
            throw new InvalidOperationException("Game window input capture has a later procedure owner.");
        if(api.SetProcedure(window,previous)!=procedurePointer)
            throw new InvalidOperationException("Game window input procedure restoration failed.");
        disposed=true;owners.Remove(window);
    }
    private sealed class Win32Api : ISys4OwnedWindowApi
    {
        private readonly uint process;
        internal Win32Api(){using var current=Process.GetCurrentProcess();process=unchecked((uint)current.Id);}
        public bool IsCurrentProcessWindow(IntPtr window)=>GetWindowThreadProcessId(window,out var owner)!=0&&owner==process;
        public bool IsFocused(IntPtr window)=>GetForegroundWindow()==window;
        public bool SwapMouseButtons=>GetSystemMetrics(23)!=0;
        public short KeyState(int key)=>GetAsyncKeyState(key);
        public IntPtr Procedure(IntPtr window)=>IntPtr.Size==8?GetWindowLongPtrW(window,-4):new IntPtr(GetWindowLongW(window,-4));
        public IntPtr SetProcedure(IntPtr window,IntPtr procedure)
        {
            var previous=IntPtr.Size==8?SetWindowLongPtrW(window,-4,procedure):new IntPtr(SetWindowLongW(window,-4,procedure.ToInt32()));
            if(previous==IntPtr.Zero)throw new InvalidOperationException("Unable to set game window input procedure.");
            return previous;
        }
        public IntPtr CallProcedure(IntPtr procedure,IntPtr window,uint message,IntPtr word,IntPtr longWord)
            =>CallWindowProcW(procedure,window,message,word,longWord);
        public void PostClose(IntPtr window){if(!PostMessageW(window,0x10,IntPtr.Zero,IntPtr.Zero))throw new InvalidOperationException("Unable to close game window.");}
        [DllImport("user32.dll",ExactSpelling=true)]private static extern uint GetWindowThreadProcessId(IntPtr window,out uint process);
        [DllImport("user32.dll",ExactSpelling=true)]private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll",ExactSpelling=true)]private static extern int GetSystemMetrics(int index);
        [DllImport("user32.dll",ExactSpelling=true)]private static extern short GetAsyncKeyState(int key);
        [DllImport("user32.dll",ExactSpelling=true)]private static extern IntPtr GetWindowLongPtrW(IntPtr window,int index);
        [DllImport("user32.dll",ExactSpelling=true)]private static extern int GetWindowLongW(IntPtr window,int index);
        [DllImport("user32.dll",ExactSpelling=true,SetLastError=true)]private static extern IntPtr SetWindowLongPtrW(IntPtr window,int index,IntPtr value);
        [DllImport("user32.dll",ExactSpelling=true,SetLastError=true)]private static extern int SetWindowLongW(IntPtr window,int index,int value);
        [DllImport("user32.dll",ExactSpelling=true)]private static extern IntPtr CallWindowProcW(IntPtr previous,IntPtr window,uint message,IntPtr word,IntPtr longWord);
        [DllImport("user32.dll",ExactSpelling=true,SetLastError=true)][return:MarshalAs(UnmanagedType.Bool)]
        private static extern bool PostMessageW(IntPtr window,uint message,IntPtr word,IntPtr longWord);
    }
}
}
