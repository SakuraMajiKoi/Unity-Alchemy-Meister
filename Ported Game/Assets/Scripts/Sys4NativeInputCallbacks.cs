#nullable enable
using System;

namespace Kamidori.Scripting
{
internal interface ISys4NativeInputHost
{
    uint ReadHeldActionMask();
    void ConsumeEdges();
}
internal interface ISys4NativeFlaggedInputHost : ISys4NativeInputHost
{
    uint ReadFlaggedActionMask(); // Held levels + native skip + mouse edges only.
    uint ReadConsumingActionMask(); // Keyboard + mouse + controller edges + skip.
}
internal interface ISys4NativeDeviceInputHost : ISys4NativeFlaggedInputHost
{
    uint ReadRawMouseHeldMask();
    void SuppressNextMouseEvent();
}
// Input object VM+408, fieldFD4 is exactly engine+13DC. Canonical capture
// must sample the VM setting, rather than maintain a second skip toggle.
internal interface ISys4NativeInputSkipAlias
{
    IDisposable BindSkipLevel(Func<bool> level);
}
// Native 004053A0/0040E380/0041F260/00417630/00417690 contracts.
// This owner is internal and not attached to the legacy input dispatcher.
internal sealed partial class Sys4NativeInputCallbacks
{
    internal const int ContextCount=40; // 0x14A0 bytes / 0x84 bytes per context.
    internal const int SlotsPerContext=33; // 0041F260 context*33 + index.
    private readonly int[] targets=new int[ContextCount*SlotsPerContext];
    private readonly int[] scanIndices=new int[ContextCount];
    private readonly int[] countSnapshots=new int[ContextCount];
    internal uint PendingMask {get;private set;}
    internal int NativeField71F1C {get;private set;}
    private readonly Sys4NativeSkipClickLatch721 skipClickLatch;
    internal int NativeField71F28 {get=>skipClickLatch.Value;private set=>skipClickLatch.Value=value;}
    internal void RemovePendingMask(uint mask)=>PendingMask&=~mask;
    internal void AccumulatePendingMask(uint mask)=>PendingMask|=mask;

    internal Sys4NativeInputCallbacks():this(new Sys4NativeSkipClickLatch721()){}
    internal Sys4NativeInputCallbacks(Sys4NativeSkipClickLatch721 latch)
    {skipClickLatch=latch??throw new ArgumentNullException(nameof(latch));ResetAllTargets();}
    private static void CheckContext(int context)
    {if((uint)context>=ContextCount)throw new ArgumentOutOfRangeException(nameof(context));}
    private static void CheckCount(int count)
    {if((uint)count>=32)throw new ArgumentOutOfRangeException(nameof(count));}
    internal void ResetAllTargets()=>Array.Fill(targets,-1);
    internal void DisposeContext(int context)
    {
        CheckContext(context);
        Array.Fill(targets,-1,context*SlotsPerContext,SlotsPerContext);
        // 0040E380 clears this bank, not shared A519C or scan fields.
    }
    internal bool Register(int context,int action,int target)
    {
        CheckContext(context);
        if((uint)action>=32)return false;
        targets[context*SlotsPerContext+action]=target;return true;
    }
    internal int Target(int context,int action)
    {
        CheckContext(context);
        if((uint)action>=SlotsPerContext)throw new ArgumentOutOfRangeException(nameof(action));
        return targets[context*SlotsPerContext+action];
    }
    internal void Begin(int context,int count,uint heldMask)
    {
        CheckContext(context);CheckCount(count);
        PendingMask=heldMask;scanIndices[context]=0;countSnapshots[context]=count;
    }
    internal int ScanIndex(int context){CheckContext(context);return scanIndices[context];}
    internal int CountSnapshot(int context){CheckContext(context);return countSnapshots[context];}
    internal void ClearPendingMask()=>PendingMask=0;
    internal void ClearField71F1C()=>NativeField71F1C=0; //004070A0 @004071CE.
    internal bool ProcessFlaggedMask(uint sampledMask,int cancelMesSkipOnClick,out bool clearSkip)
    {
        // 004110F0 accumulates into A519C. Returns authored settings callback
        // request; opcode must not execute when that request replaces it.
        PendingMask|=sampledMask;clearSkip=false;
        if(cancelMesSkipOnClick==0)return false;
        if((PendingMask&0x10)!=0)
        {
            PendingMask&=~0x10u;
            if(NativeField71F28==1)NativeField71F28=2;
        }
        else if(NativeField71F28==2)
        {
            NativeField71F28=0;clearSkip=true;
            return cancelMesSkipOnClick==2;
        }
        else NativeField71F28=1;
        return false;
    }
    internal void FinishFlush()
    {
        PendingMask=0;NativeField71F1C=1;NativeField71F28=0;
    }
    internal bool Select(int context,int currentCount,out int action,out int target,out bool resumesDispatch)
    {
        CheckContext(context);CheckCount(currentCount);
        resumesDispatch=PendingMask!=0;
        if(!resumesDispatch)action=currentCount;
        else
        {
            action=scanIndices[context];
            while(action<currentCount&&(PendingMask&(1u<<action))==0)action++;
            if(action>=currentCount){target=-1;return false;}
            scanIndices[context]=action+1;
        }
        target=targets[context*SlotsPerContext+action];
        // Selection stops at the first set bit even if its target is absent.
        // The VM owns transient return push/pop, branch/progress and exact PC.
        return true;
    }
}
}
