#nullable enable
using System;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Stable recorded-device identity across authored automation and window input.
// Save/Load are unavailable in this development profile, before authored entry, unless the
// read-only listing guard (663) is enabled: then FIELD Save/Load may enter SAVE17529, and inside
// SAVE only page tabs, cancel and right click reach the script (no slot or mode selection).
internal sealed class Sys4CanonicalDevelopmentInput:ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost,ISys4NativeInputSkipAlias
{
    private readonly Sys4NativeDeviceInput device;
    private ISys4NativeDeviceInputHost source;
    private Sys4Vm? vm;private Sys4Script? field;private Sys4Script? save;
    private bool deniedGesture,live,fieldGuard;
    private bool guardedLoad736;
    private bool guardedSave945,saveMenu956;
    private Func<int,bool>? ownLoads956; // Not null: rows of the own save folder decide by their inspected slot.
    private Func<int,bool>? menuLoads970; // Not null: the save menu of 956 also loads; FD40F decides which side is open.
    private Func<int,Func<bool>?>? refusedLoad970; // Told about a pressed, listed slot that is refused; returns whether its notice was answered.
    private Func<int,string,Func<bool>?>? refusedSave974; // The same for a pressed row of the Save side that is not open here.
    private bool titleLoads974; // A started session: the Load side is open from its Title too.
    private Func<bool>? notice970;private bool entering970;
    private int guardedLoadSlot837=Sys4CanonicalLoadCaller736.SafeTownSlot;
    internal bool SaveInputBound736=>fieldGuard&&vm!=null&&save!=null;
    internal int GuardConfirmations{get;private set;}
    internal int DeniedGestures{get;private set;} // gestures newly denied (FIELD Save/Load or SAVE row/mode)
    private int pointerX=Sys4InputState.UnavailableCoordinate,pointerY=Sys4InputState.UnavailableCoordinate;
    internal Sys4CanonicalDevelopmentInput(Sys4NativeDeviceInput device){this.device=device;source=device;}
    // Opt-in restore handover uses the existing denied-gesture release latch:
    // the selecting Title/SAVE confirmation is not a Town confirmation.
    internal void SuppressEnteringConfirm834(){deniedGesture=true;}
    // 970: into a session that replaces a running one, no button or key at all is carried over; everything has to be released once.
    internal void SuppressEntering970(){deniedGesture=true;entering970=true;}
    // 970: until the notice is answered the script gets no input; afterwards the press that answered it does not count.
    internal void HoldForNotice970(Func<bool>? answered){if(answered!=null)notice970=answered;}
    internal void AttachLive(ISys4NativeDeviceInputHost window,Sys4Vm vm,Sys4Script field)
    {if(live)throw new InvalidOperationException("Development input handoff is one-shot.");EnableFieldGuard(vm,field);source=window;live=true;}
    // Activate at the authored FIELD boundary, before diagnostic menu input as
    // well as before user input. No synthetic geometry/state is introduced.
    internal void EnableFieldGuard(Sys4Vm owner,Sys4Script script)
    {
        if(owner==null||script==null)throw new ArgumentNullException("FIELD guard owner required.");
        if(fieldGuard&&(!ReferenceEquals(vm,owner)||!ReferenceEquals(field,script)))throw new InvalidOperationException("FIELD guard owner cannot change.");
        vm=owner;field=script;fieldGuard=true;
    }
    // 663: SAVE.BIN 0x12E at 0xCB8 (operand order as Sys4Vm.TryHitTestRectangles): result L147, insets base L7,
    // cursor L143/L144, rectangles L6F+4i, X origins L0B+i, Y origins L3D+i, count L137 (36). Entries 0..9 rows, 10..30 page tabs, 31..34 modes, 35 cancel.
    internal const int SaveRows=10,SaveFirstPage=10,SaveLastPage=30,SaveCancel=35;
    internal void EnableSaveListing(Sys4Script script)
    {
        if(script==null)throw new ArgumentNullException(nameof(script));
        if(save!=null&&!ReferenceEquals(save,script))throw new InvalidOperationException("SAVE guard script cannot change.");
        save=script;
    }
    internal bool SaveListingEnabled=>save!=null;
    internal void EnableGuardedLoadSelection736(Sys4Vm owner,Sys4Script script,int admittedSlot837=Sys4CanonicalLoadCaller736.SafeTownSlot)
    {
        if(!SaveInputBound736||!ReferenceEquals(vm,owner)||!ReferenceEquals(save,script)||owner.NativeSaveThumbnail735==null)
            throw new InvalidOperationException("Guarded load selection requires prebound same VM/SAVE/thumbnail owners.");
        if(guardedSave945||saveMenu956||ownLoads956!=null||!Sys4CanonicalLoadCaller736.AdmittedSlot837(admittedSlot837)||guardedLoad736&&guardedLoadSlot837!=admittedSlot837)
            throw new InvalidOperationException("Guarded load slot is unadmitted or already bound.");
        guardedLoadSlot837=admittedSlot837;guardedLoad736=true;
    }
    internal static bool SaveEntryAllowed(int hit)=>hit==-1||hit>=SaveFirstPage&&hit<=SaveLastPage||hit==SaveCancel;
    internal void EnableGuardedSaveCapture945(Sys4Vm owner,Sys4Script script)
    {
        if(!SaveInputBound736||guardedLoad736||guardedSave945||saveMenu956||ownLoads956!=null||!ReferenceEquals(vm,owner)||!ReferenceEquals(save,script)||!owner.OwnsWorkshopSaveCapture945(script))
            throw new InvalidOperationException("Save945 requires its exclusive prebound same-owner capture-only policy.");
        guardedSave945=true;
    }
    // 956: every numbered row of the authored Save menu, in this restored session. 970: loads also opens the rows of its Load side.
    internal void EnableSaveMenu956(Sys4Vm owner,Sys4Script script,Func<int,bool>? loads=null,Func<int,Func<bool>?>? refused=null,Func<int,string,Func<bool>?>? refusedSave=null,bool titleLoads=false)
    {
        if(!SaveInputBound736||guardedLoad736||guardedSave945||saveMenu956||ownLoads956!=null||!ReferenceEquals(vm,owner)||!ReferenceEquals(save,script)||!owner.OwnsSaveMenu956(script))
            throw new InvalidOperationException("Save956 requires its exclusive prebound same-owner policy.");
        saveMenu956=true;menuLoads970=loads;refusedLoad970=refused;refusedSave974=refusedSave;titleLoads974=titleLoads;
    }
    // 956: Title Load of the own save folder. admits inspects the pressed slot.
    internal void EnableOwnLoads956(Sys4Vm owner,Sys4Script script,Func<int,bool> admits)
    {
        if(admits==null||!SaveInputBound736||guardedLoad736||guardedSave945||saveMenu956||ownLoads956!=null||!ReferenceEquals(vm,owner)||!ReferenceEquals(save,script)||owner.NativeSaveThumbnail735==null)
            throw new InvalidOperationException("Own-slot loading requires prebound same VM/SAVE/thumbnail owners.");
        ownLoads956=admits;
    }
    private bool InSave()=>save!=null&&fieldGuard&&vm!.IsExecutingScript(save);
    // Authored unwritten-zero cells (native integer reads give 0): insets L7..L10 and each rectangle's left/top
    // (L6F+4i, L6F+4i+2; SAVE setup 0x2F0..0x830 writes only +1/+3). Any other missing cell denies the gesture:
    // fail closed without stopping the player.
    internal const int SaveGeometryUnavailable=-2;
    internal static bool SaveUnwrittenZero(uint i)=>i>=7&&i<=10||i>=0x6F&&i<0x6F+4*36&&(i-0x6F)%2==0;
    internal int SaveHit()
    {
        var missing=false;
        int L(uint i){if(vm!.TryGetLocalInteger(i,out var v))return v;if(!SaveUnwrittenZero(i))missing=true;return 0;}
        var count=L(0x137);
        if(missing||count<=SaveCancel)return SaveGeometryUnavailable;
        for(var i=0;i<count;i++)
        {
            uint r=(uint)(0x6F+4*i);var x=pointerX-L((uint)(0x0B+i));var y=pointerY-L((uint)(0x3D+i));
            var inside=x>=L(r)-L(8)&&x<=L(r+1)-L(7)&&y>=L(r+2)-L(10)&&y<=L(r+3)-L(9);
            if(missing)return SaveGeometryUnavailable;
            if(inside)return i;
        }
        return -1;
    }
    // Pointer hit and the script's current selection L14A must both be a page tab, cancel or nothing.
    private bool AllowedSave(int hit)=>saveMenu956?Sys4CanonicalSaveCaller956.MenuEntryAllowed(vm!,hit,menuLoads970,titleLoads974):ownLoads956!=null?Sys4CanonicalSaveCaller956.LoadEntryAllowed(vm!,hit,ownLoads956):guardedSave945?Sys4CanonicalSaveCaller945.EntryAllowed(vm!,hit):guardedLoad736?Sys4CanonicalLoadCaller736.EntryAllowed(vm!,hit,guardedLoadSlot837):SaveEntryAllowed(hit);
    private bool DeniedSave()=>InSave()&&(!AllowedSave(SaveHit())||vm!.TryGetLocalInteger(0x14A,out var selected)&&!AllowedSave(selected));
    private bool DeniedFocus()=>save==null&&fieldGuard&&vm!.IsExecutingScript(field!)&&vm.TryGetLocalInteger(0x2F57,out var focus)&&(focus==13||focus==14);
    private bool DeniedPointer()
    {
        if(DeniedSave())return true;
        if(save!=null||!fieldGuard||!vm!.IsExecutingScript(field!))return false;
        // FIELD12E bounds base0: only0..3 are authored unwritten-zero insets.
        // Save/Load origins and rectangles are explicitly copied by opcode64.
        int L(uint i)=>vm.TryGetLocalInteger(i,out var v)?v:i<=3?0:throw new InvalidOperationException("Development FIELD Save/Load table unavailable: "+i.ToString("X"));
        if(L(0x2EE4)<=14)throw new InvalidOperationException("Development FIELD menu table incomplete.");
        for(uint i=13;i<=14;i++)
        {uint r=0xFA4+4*i;var x=pointerX-L(4+i);var y=pointerY-L(0x7D4+i);if(x>=L(r)-L(1)&&x<=L(r+1)-L(0)&&y>=L(r+2)-L(3)&&y<=L(r+3)-L(2))return true;}
        return false;
    }
    // Inside SAVE only cancel/right (actions 5,6), neutral (10) and an allowed confirm (4) pass; other
    // keyboard/joystick actions (directional selection) are dropped: no slot can be selected or applied.
    private const uint SaveAllowedActions=(1u<<4)|(1u<<5)|(1u<<6)|(1u<<10);
    private void Deny()
    {
        deniedGesture=true;DeniedGestures++;
        if(refusedLoad970!=null&&InSave()&&Sys4CanonicalSaveCaller956.ListedLoad970(vm!,SaveHit()) is var slot&&slot>=0)HoldForNotice970(refusedLoad970(slot));
        else if(refusedSave974!=null&&InSave()&&Sys4CanonicalSaveCaller956.RefusedSave974(vm!,SaveHit()) is var row&&row>=0)HoldForNotice970(refusedSave974(row,"Saving is not possible here yet."));
    }
    private uint Filter(uint value,bool raw=false)
    {
        if(entering970||notice970!=null)return 0;
        if(!raw&&InSave())value&=SaveAllowedActions;
        var bit=raw?1u:0x10u;
        if((value&bit)!=0&&!deniedGesture&&(DeniedFocus()||DeniedPointer())){Deny();if(notice970!=null)return 0;}
        return deniedGesture?(raw?0:value&~bit):value;
    }
    internal Sys4InputSnapshot Observe(Sys4InputSnapshot value)
    {
        pointerX=value.CursorX;pointerY=value.CursorY;
        var confirmDown=value.SwapMouseButtons?value.PhysicalRightButtonDown:value.PhysicalLeftButtonDown;
        if(fieldGuard&&confirmDown)GuardConfirmations++;
        if(notice970!=null&&notice970())notice970=null;
        if(notice970!=null||entering970)
        {
            deniedGesture=true;bool released=!value.PhysicalLeftButtonDown&&!value.PhysicalRightButtonDown&&source.ReadHeldActionMask()==0;source.ConsumeEdges();
            if(notice970==null&&released)deniedGesture=entering970=false;
            return new Sys4InputSnapshot(value.IsAvailable,false,false,value.SwapMouseButtons,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate);
        }
        if(confirmDown&&!deniedGesture&&(DeniedFocus()||DeniedPointer()))Deny();
        if(!deniedGesture)
            return InSave()&&((value.HeldActionMask|value.TriggeredActionMask)&~SaveAllowedActions)!=0
                ?new Sys4InputSnapshot(value.IsAvailable,value.PhysicalLeftButtonDown,value.PhysicalRightButtonDown,value.SwapMouseButtons,
                    value.CursorX,value.CursorY,value.HeldActionMask&SaveAllowedActions,value.TriggeredActionMask&SaveAllowedActions,value.WheelDelta)
                :value;
        // Release is consumed too. Rearm only on a later wholly released sample.
        var filtered=new Sys4InputSnapshot(value.IsAvailable,false,false,value.SwapMouseButtons,
            Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate,value.HeldActionMask&~0x10u,value.TriggeredActionMask&~0x10u,value.WheelDelta);
        if(!value.PhysicalLeftButtonDown&&!value.PhysicalRightButtonDown&&(source.ReadHeldActionMask()&0x10)==0){source.ConsumeEdges();deniedGesture=false;}
        return filtered;
    }
    public uint ReadHeldActionMask()=>Filter(source.ReadHeldActionMask());
    public uint ReadFlaggedActionMask()=>Filter(source.ReadFlaggedActionMask());
    public uint ReadConsumingActionMask()=>Filter(source.ReadConsumingActionMask());
    public uint ReadRawMouseHeldMask()=>Filter(source.ReadRawMouseHeldMask(),true);
    public void ConsumeEdges()=>source.ConsumeEdges();
    public void SuppressNextMouseEvent()=>source.SuppressNextMouseEvent();
    public bool BindingsAvailable=>device.BindingsAvailable;
    public IDisposable BindSkipLevel(Func<bool> level)=>device.BindSkipLevel(level);
    public bool TryBindScanCode(int action,int scan,out string? error)=>device.TryBindScanCode(action,scan,out error);
    public bool TryBindMouse(int action,int index,out string? error)=>device.TryBindMouse(action,index,out error);
}
}
