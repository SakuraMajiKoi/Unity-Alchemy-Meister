#nullable enable

namespace Kamidori.Scripting
{

public sealed class Sys4EntryControlState
{
    public int RegistrationCount { get; private set; }
    public int ActivationCount { get; private set; }
    public int ProgressOneMarkerCount { get; private set; }
    public int CompletionCount { get; private set; }
    public int Progress { get; private set; }
    public int FirstTargetByteOffset { get; private set; } = -1;
    public int SecondTargetByteOffset { get; private set; } = -1;
    public bool IsActive => Progress != 0;

    public void Register(int firstTargetByteOffset, int secondTargetByteOffset)
    {
        FirstTargetByteOffset = firstTargetByteOffset;
        SecondTargetByteOffset = secondTargetByteOffset;
        Progress = 5;
        RegistrationCount++;
    }

    public bool TryActivate(out string? error)
    {
        error = null;
        // Native 0x1AD directly publishes the current context and writes progress 1.
        // It does not validate prior progress; FIELD legitimately invokes it at 1.
        Progress = 1;
        ActivationCount++;
        return true;
    }

    public void MarkProgressOne()
    {
        SetProgress(1);
        ProgressOneMarkerCount++;
    }

    internal void SetProgress(int value) => Progress = value;

    internal bool TryGetRouteTarget(bool useSecondTarget, out int targetByteOffset)
    {
        targetByteOffset = useSecondTarget ? SecondTargetByteOffset : FirstTargetByteOffset;
        return targetByteOffset >= 0;
    }

    internal void MarkRouted() => Progress = 0;

    internal void MarkCompleted()
    {
        Progress = 0;
        CompletionCount++;
    }
}

public sealed class Sys4ControlTransferState
{
    private const uint PendingBit = 0x02000000;
    private const uint SecondRouteBit = 0x04000000;

    public uint TransferFlags { get; private set; }
    public uint SavedControlFlags { get; private set; }
    public int ResumeByteOffset { get; private set; } = -1;
    public string PendingScriptName { get; private set; } = "";
    public int FirstRouteCount { get; private set; }
    public int SecondRouteCount { get; private set; }
    public int RouteMissCount { get; private set; }
    public int CompletionCount { get; private set; }
    public int ResumeProbeCount { get; private set; }
    public bool ContextResumePending { get; private set; }

    internal bool TryNativeRoute(Sys4EntryControlState context,int resumeByteOffset,string scriptName,ref uint liveFlags,
        out int? targetByteOffset,out string? error)
    {
        //00416BC0 always publishes progress1 before testing the target. First
        //route saves LIVE A5198 to72070; subsequent route retains that record.
        context.SetProgress(1);
        var first=(TransferFlags&SecondRouteBit)==0;
        if(first&&context.FirstTargetByteOffset>=0)SavedControlFlags=liveFlags;
        var ok=TryRoute(context,resumeByteOffset,scriptName,out targetByteOffset,out error);
        if(ok&&first&&targetByteOffset.HasValue)liveFlags=0;
        return ok;
    }

    // 966: 004114ED..00411575, bit 0x20 (right button, Space) inside a message wait. Unlike 0x199 this always
    // takes the first target and replaces the record 72070/72074/63998; progress 58014 is not written.
    internal int RouteNativeMessageCancel966(Sys4EntryControlState context,int resumeByteOffset,string scriptName,ref uint liveFlags)
    {
        TransferFlags=liveFlags|PendingBit|SecondRouteBit;SavedControlFlags=0;liveFlags=0;
        ResumeByteOffset=resumeByteOffset;PendingScriptName=scriptName;FirstRouteCount++;
        return context.FirstTargetByteOffset;
    }

    public bool TryRoute(Sys4EntryControlState context, int resumeByteOffset, string scriptName,
        out int? targetByteOffset, out string? error)
    {
        targetByteOffset = null;
        error = null;
        var useSecondTarget = (TransferFlags & SecondRouteBit) != 0;
        if (!context.TryGetRouteTarget(useSecondTarget, out var target))
        {
            RouteMissCount++;
            return true;
        }

        context.MarkRouted();
        if (useSecondTarget)
        {
            TransferFlags = (TransferFlags & ~SecondRouteBit) | PendingBit;
            SecondRouteCount++;
        }
        else
        {
            TransferFlags = SavedControlFlags | PendingBit | SecondRouteBit;
            SavedControlFlags = 0;
            ResumeByteOffset = resumeByteOffset;
            PendingScriptName = scriptName;
            FirstRouteCount++;
        }
        targetByteOffset = target;
        return true;
    }

    public bool TryComplete(Sys4EntryControlState context, string scriptName,
        out int? targetByteOffset, out string? error)
    {
        targetByteOffset = null;
        error = null;
        if ((TransferFlags & PendingBit) == 0)
        {
            error = "entry-control completion requires pending transfer bit 0x02000000";
            return false;
        }
        if (PendingScriptName != scriptName)
        {
            error = $"entry-control script mismatch: pending {PendingScriptName}, active {scriptName}";
            return false;
        }
        if (ResumeByteOffset < 0)
        {
            error = "entry-control completion has no saved resume offset";
            return false;
        }

        targetByteOffset = ResumeByteOffset;
        context.MarkCompleted();
        SavedControlFlags = TransferFlags & ~PendingBit;
        TransferFlags = 0;
        PendingScriptName = "";
        CompletionCount++;
        return true;
    }

    public bool TryProbeContextResume(out string? error)
    {
        ResumeProbeCount++;
        error = null;
        if (!ContextResumePending)
            return true;
        error = "scheduler-active 0x0AE context resume is not yet modeled";
        return false;
    }
}

}
