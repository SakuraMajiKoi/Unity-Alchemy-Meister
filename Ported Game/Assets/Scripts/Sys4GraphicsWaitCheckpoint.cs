#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
// Owned workspace component, not a native save format or full VM checkpoint.
// External queue/records/raster/timer/journal owners must be paired separately.
internal sealed partial class Sys4NativeGraphicsWaitState
{
    private const uint WorkspaceGraphicsMagic=0x3147574B; // owned KWG1
    private const byte WorkspaceGraphicsVersion=1;
    internal void WriteWorkspaceState(BinaryWriter writer,Sys4TransitionState control)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        // Refuse before writing a header. Never serialize an in-flight pass or
        // a second control owner containing different copies of the aliases.
        if(!IsOwnedBy(control)||ManagerPassActive)
            throw new InvalidOperationException("Graphics capture requires the same quiescent transition owner.");
        writer.Write(WorkspaceGraphicsMagic);writer.Write(WorkspaceGraphicsVersion);
        writer.Write(ClockB56C);writer.Write(PreviousClockB570);writer.Write(DirtyB574);writer.Write(PendingB57C);
        control.WriteGraphicsWorkspaceBody(writer);
    }
    internal static Sys4NativeGraphicsWaitState ReadWorkspaceState(BinaryReader reader,out Sys4TransitionState control)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));
        if(reader.ReadUInt32()!=WorkspaceGraphicsMagic||reader.ReadByte()!=WorkspaceGraphicsVersion)
            throw new InvalidDataException("Unsupported workspace graphics component.");
        var clock=reader.ReadUInt32();var previous=reader.ReadUInt32();var dirty=reader.ReadInt32();var pending=reader.ReadInt32();
        if((uint)dirty>1||(uint)pending>1)throw new InvalidDataException("Invalid workspace manager latch.");
        // Body parsing finishes before creating either owner. Restore publishes
        // a fresh pair; it cannot mutate a running VM or physical device.
        var restored=Sys4TransitionState.ReadGraphicsWorkspaceBody(reader);
        var state=new Sys4NativeGraphicsWaitState(restored){ClockB56C=clock,PreviousClockB570=previous,DirtyB574=dirty,PendingB57C=pending};
        control=restored;return state;
    }
}
public sealed partial class Sys4TransitionState
{
    internal void WriteGraphicsWorkspaceBody(BinaryWriter w)
    {
        w.Write(NativeControlFlags);w.Write(EffectsSuppressed);
        // Aliases B578/B580/B584/B588 occur exactly once in the packet.
        w.Write(NativeField55DFC);w.Write(NativeField55E04);w.Write(NativeField55E08);w.Write(NativeField55E0C);
        w.Write(ElapsedTicks);
        w.Write(TransitionCount);w.Write(AnimatedTransitionCount);w.Write(ImmediateTransitionCount);
        w.Write(Opcode21Count);w.Write(Opcode22Count);w.Write(Opcode24Count);w.Write(Opcode25Count);w.Write(Opcode28Count);
        w.Write(StripedTransitionSetupFailureCount);w.Write(Opcode21CCount);w.Write(Opcode238Count);w.Write(Opcode24ECount);w.Write(Opcode243Count);w.Write(CompletedTransitionCount);
        var request=Current;w.Write(request!=null);if(request==null)return;
        w.Write(request.Opcode);w.Write(request.SourceId);w.Write(request.DestinationId);w.Write(request.NativeMode);
        w.Write(request.RawDuration);w.Write(request.DurationTicks);w.Write(request.PixelStep);w.Write(request.Immediate);
        w.Write(request.ImmediateSourceId);w.Write(request.ImmediateColor);w.Write(request.SegmentCount);w.Write(request.SetupSucceeded);
    }
    internal static Sys4TransitionState ReadGraphicsWorkspaceBody(BinaryReader r)
    {
        bool Flag(){var b=r.ReadByte();if(b>1)throw new InvalidDataException("Noncanonical workspace transition flag.");return b==1;}
        var flags=r.ReadUInt32();var suppressed=Flag();
        var force=r.ReadInt32();var origin=r.ReadInt32();var delay=r.ReadInt32();var mode=r.ReadInt32();var elapsed=r.ReadInt32();
        var counters=new int[14];for(var n=0;n<counters.Length;n++)counters[n]=r.ReadInt32();
        Sys4TransitionRequest? request=null;
        if(Flag())
        {
            var opcode=r.ReadUInt32();var source=r.ReadInt32();var destination=r.ReadInt32();var nativeMode=r.ReadInt32();
            var raw=r.ReadInt32();var duration=r.ReadInt32();var step=r.ReadInt32();var immediate=Flag();
            var immediateSource=r.ReadInt32();var color=r.ReadUInt32();var segments=r.ReadInt32();var succeeded=Flag();
            request=new Sys4TransitionRequest(opcode,source,destination,nativeMode,raw,duration,step,immediate,immediateSource,color,segments,succeeded);
        }
        // Preserve public producer state/counters and arbitrary raw signed words.
        // Structural validation is not a claim of native-valid resource/state.
        return new Sys4TransitionState{NativeControlFlags=flags,EffectsSuppressed=suppressed,
            NativeField55DFC=force,NativeField55E04=origin,NativeField55E08=delay,NativeField55E0C=mode,ElapsedTicks=elapsed,
            TransitionCount=counters[0],AnimatedTransitionCount=counters[1],ImmediateTransitionCount=counters[2],
            Opcode21Count=counters[3],Opcode22Count=counters[4],Opcode24Count=counters[5],Opcode25Count=counters[6],Opcode28Count=counters[7],
            StripedTransitionSetupFailureCount=counters[8],Opcode21CCount=counters[9],Opcode238Count=counters[10],Opcode24ECount=counters[11],Opcode243Count=counters[12],CompletedTransitionCount=counters[13],Current=request};
    }
}
}
