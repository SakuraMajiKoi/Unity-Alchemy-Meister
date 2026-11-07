#nullable enable
using System;

namespace Kamidori.Scripting
{
// Separate captured levels and native queued edges. Platform sampling and
// configuration import remain outside this pure owner; no OS input calls.
internal sealed partial class Sys4NativeDeviceInput : ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost,ISys4NativeInputSkipAlias
{
    private readonly int[] mouseBindings=new int[32];
    private readonly int[] keyboardBindings=new int[256];
    private readonly bool mouseEdgesOnRelease;
    private readonly Func<uint>? joystickLevels,joystickEdges;
    private uint keyboardHeld,keyboardEdges,mouseEdges;
    private bool leftHeld,rightHeld,swap;
    internal bool KeyboardMouseEnabled {get;set;}=true; // 00465F70 input1820=1.
    private bool standaloneSkip;private Func<bool>? skipLevel;
    internal bool SkipActive {get=>skipLevel?.Invoke()??standaloneSkip;set {if(skipLevel!=null)throw new InvalidOperationException("Canonical skip level belongs to VM13DC");standaloneSkip=value;}}
    public IDisposable BindSkipLevel(Func<bool> level)
    {if(skipLevel!=null)throw new InvalidOperationException("Skip level already bound");skipLevel=level??throw new ArgumentNullException(nameof(level));return new SkipAliasLease(this,level);}
    private sealed class SkipAliasLease:IDisposable
    {
        private Sys4NativeDeviceInput? device;private readonly Func<bool> level;
        internal SkipAliasLease(Sys4NativeDeviceInput device,Func<bool> level){this.device=device;this.level=level;}
        public void Dispose()
        {
            if(device==null)return;
            if(!ReferenceEquals(device.skipLevel,level))throw new InvalidOperationException("Skip alias retirement owner mismatch");
            device.skipLevel=null;device=null;
        }
    }
    internal bool SuppressNextMouseEvent {get;set;}
    internal int HeldPollCount {get;private set;}
    internal int EdgePollCount {get;private set;}
    internal uint QueuedKeyboardEdges=>keyboardEdges;
    internal uint QueuedMouseEdges=>mouseEdges;
    internal const int MouseCount=2; // 00465A10 inputF50.

    internal Sys4NativeDeviceInput(bool mouseEdgesOnRelease,bool suppressNextMouseEvent,
        Func<uint>? joystickLevels=null,Func<uint>? joystickEdges=null)
    {
        this.mouseEdgesOnRelease=mouseEdgesOnRelease;
        SuppressNextMouseEvent=suppressNextMouseEvent;
        this.joystickLevels=joystickLevels;this.joystickEdges=joystickEdges;
        for(var index=0;index<mouseBindings.Length;index++)mouseBindings[index]=index;
        mouseBindings[2]=30; // 00465A10; outside the two-button edge traversal.
        for(var index=0;index<keyboardBindings.Length;index++)keyboardBindings[index]=-1;
        // 00465F70 defaults after the fixed scan-code to VK table00465540.
        var keys=new[]{0x26,0x27,0x28,0x25,0x0D,0x20,0x08};
        for(var action=0;action<keys.Length;action++)keyboardBindings[keys[action]]=action;
    }
    internal void BindVirtualKey(int virtualKey,int action)
    {
        if((uint)virtualKey>=256||(uint)action>=32)
            throw new ArgumentOutOfRangeException("Native keyboard binding exceeds its bank.");
        keyboardBindings[virtualKey]=action;
    }
    internal int VirtualKeyBinding(int virtualKey)=>keyboardBindings[virtualKey];
    internal void CaptureVirtualKeyLevels(Func<int,bool> isHeld)
    {
        if(isHeld==null)throw new ArgumentNullException(nameof(isHeld));
        var mask=0u;
        for(var key=0;key<keyboardBindings.Length;key++)
            if(keyboardBindings[key]>=0&&isHeld(key))mask|=1u<<keyboardBindings[key];
        keyboardHeld=mask;
    }
    internal void QueueKeyDown(int virtualKey,bool previouslyDown)
    {
        // 0048DD90 ignores WM_KEYDOWN auto-repeat. Escape posts window close.
        if(previouslyDown||virtualKey==0x1B)return;
        if((uint)virtualKey>=256)throw new ArgumentOutOfRangeException(nameof(virtualKey));
        var action=keyboardBindings[virtualKey];
        if(action>=0)keyboardEdges|=1u<<action;
    }
    internal bool BindMouse(int index,int action)
    {
        if((uint)index>=mouseBindings.Length)
            throw new NotSupportedException("Native out-of-bank mouse binding writes are not implemented.");
        if((uint)action>=32)return false; // 10B unsigned guard silently retains prior value.
        mouseBindings[index]=action;return true;
    }
    internal int MouseBinding(int index)=>mouseBindings[index];
    internal void CaptureKeyboard(uint heldActions,uint pressedActions)
    {keyboardHeld=heldActions;keyboardEdges|=pressedActions;}
    internal void CaptureMouseLevels(bool physicalLeft,bool physicalRight,bool swapped)
    {leftHeld=physicalLeft;rightHeld=physicalRight;swap=swapped;}
    internal void QueueMouseMessage(int logicalButton,bool isDown)
    {
        // WM button identity already includes the platform's swap mapping.
        // 0048DD90 selects down versus up using global005C9BD8.
        if(isDown==mouseEdgesOnRelease)return;
        if(SuppressNextMouseEvent){SuppressNextMouseEvent=false;return;}
        mouseEdges|=1u<<(logicalButton&31); // 0048D860 native x86 shift.
    }
    public uint ReadHeldActionMask()
    {
        HeldPollCount++;
        var mask=0u;
        if(KeyboardMouseEnabled)
        {
            mask=keyboardHeld;
            if(leftHeld)mask|=1u<<((mouseBindings[swap?1:0]+4)&31);
            if(rightHeld)mask|=1u<<((mouseBindings[swap?0:1]+4)&31);
        }
        return mask|(joystickLevels?.Invoke()??0);
    }
    internal uint ReadEdgeActionMask()
    {
        EdgePollCount++;
        var mask=keyboardEdges;keyboardEdges=0; // 00465B10.
        mask|=ReadMouseEdgeActionMask();
        mask|=joystickEdges?.Invoke()??0; // Separate native level/edge poll family.
        if(SkipActive)mask|=0x40; // 004661C0 inputFD4.
        return mask;
    }
    internal uint ReadMouseEdgeActionMask()
    {
        var mask=0u;
        for(var index=0;index<MouseCount;index++)
        {
            var bit=1u<<index;
            if((mouseEdges&bit)==0)continue;
            mouseEdges&=~bit;mask|=1u<<((mouseBindings[index]+4)&31);
        }
        return mask;
    }
    public void ConsumeEdges()=>ReadEdgeActionMask();
    public uint ReadConsumingActionMask()=>ReadEdgeActionMask();
    public uint ReadFlaggedActionMask()
    {
        // 004110F0: held family, then skip level, then mouse edges. Keyboard
        // queued edges and controller edge latch are preserved for004661C0.
        var mask=ReadHeldActionMask();
        if(SkipActive)mask|=0x40;
        return mask|ReadMouseEdgeActionMask();
    }
    public uint ReadRawMouseHeldMask()
    {
        if(!KeyboardMouseEnabled)return 0;
        return (leftHeld?1u<<(swap?1:0):0)|(rightHeld?1u<<(swap?0:1):0);
    }
    void ISys4NativeDeviceInputHost.SuppressNextMouseEvent()=>SuppressNextMouseEvent=true;
}
}
