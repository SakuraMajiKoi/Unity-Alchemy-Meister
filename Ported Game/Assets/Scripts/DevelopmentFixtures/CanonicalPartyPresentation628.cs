#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime.Fixtures
{
// Explicit20C and automatic-gate rendering are distinct native paths. Observe
// the exact authored callback and a successful backbuffer publication after it.
internal sealed class CanonicalPartyPresentation628
{
    private readonly Sys4Script fellow;
    private int commandBaseline;
    internal bool CommandObserved {get;private set;}
    internal int CommandsObserved {get;private set;}
    internal CanonicalPartyPresentation628(Sys4ResolvedScript source)
    {
        fellow=source?.Script??throw new ArgumentNullException(nameof(source));
        if(source.NumericId!=17527||!fellow.TryGetInstruction(0xEE4,out var frame)||frame.Opcode!=0x20C||frame.ArgumentCount!=0||
           !fellow.TryGetInstruction(0x1484,out var callback)||callback.Opcode!=0xCC||callback.Argument(0).RawValue!=50||callback.Argument(1).RawValue!=0x3A7)
            throw new InvalidOperationException("PartyPresentation628: exact FELLOW explicit-frame callback contract required");
    }
    internal void Observe(Sys4Script source,Sys4Instruction instruction,int publishedFrames)
    {
        if(!ReferenceEquals(source,fellow)||!fellow.TryGetInstruction(0xEE4,out var expected)||!ReferenceEquals(instruction,expected))return;
        commandBaseline=publishedFrames;CommandObserved=true;CommandsObserved++;
    }
    internal bool IsPublished(Sys4VmTrace pass,int publishedFrames)
        =>CommandObserved&&publishedFrames>commandBaseline&&pass.ActiveScriptName=="FELLOW.BIN"&&
          pass.StopOpcode==0xC8&&pass.StopByteOffset==0xEC0&&
          (pass.StopReason==Sys4VmStopReason.Waiting&&pass.StopLabel=="native-short-sleep-pending"||
           pass.StopReason==Sys4VmStopReason.StepLimit&&pass.StopLabel=="native-short-sleep-completed");
}
}
