#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Preparation input for bounded development resume. These are resolved legacy
// port observations, not native surface objects, pixels or historical clocks.
// Capture owns only its event subscription; the gameplay VM remains borrowed.
internal sealed class Sys4CompatibilitySourceCapture : IDisposable
{
    internal sealed class Command
    {
        internal readonly string ScriptName;
        internal readonly int InstructionCount,Offset,DivisionEdge;
        internal readonly uint Opcode;
        internal readonly ulong PortClockObservation;
        internal readonly Sys4Instruction OriginalInstruction;
        internal readonly IReadOnlyList<int> Arguments;
        internal Command(string name,int count,Sys4Instruction instruction,int edge,ulong portClock,int[] arguments)
        {ScriptName=name;InstructionCount=count;Offset=instruction.ByteOffset;Opcode=instruction.Opcode;OriginalInstruction=instruction;DivisionEdge=edge;PortClockObservation=portClock;Arguments=Array.AsReadOnly(arguments);}
    }
    private readonly List<Command> commands=new List<Command>();
    private readonly int maximumCommands;
    private bool disposed;
    internal Sys4Vm Vm{get;}
    internal IReadOnlyList<Command> Commands{get;}
    internal bool Failed{get;private set;}
    internal bool IsDetached=>disposed;
    internal static bool IsSourceCommand(uint op)=>op is 0x1f8 or 0x1f9 or 0x1fa or 0x207 or 0x208 or 0x209 or 0x20b or 0x216 or 0x236 or 0x249;
    internal Sys4CompatibilitySourceCapture(Sys4Vm vm,int maximumCommands)
    {
        Vm=vm??throw new ArgumentNullException(nameof(vm));
        if(maximumCommands<=0)throw new ArgumentOutOfRangeException(nameof(maximumCommands));
        if(!vm.CanBeginCompatibilitySourceCapture)throw new InvalidOperationException("Source capture must begin before script startup.");
        this.maximumCommands=maximumCommands;Commands=commands.AsReadOnly();vm.BeforeInstruction+=Observe;
    }
    private void Observe(Sys4VmInstructionEvent item)
    {
        if(!IsSourceCommand(item.Instruction.Opcode))return;
        try
        {
            if(commands.Count==maximumCommands)throw new InvalidOperationException("Compatibility source capture command bound exceeded; prefix is incomplete.");
            commands.Add(Vm.ResolveCompatibilitySourceCommand(item));
        }
        catch{Failed=true;throw;}
    }
    public void Dispose(){if(disposed)return;disposed=true;Vm.BeforeInstruction-=Observe;}
}

public sealed partial class Sys4Vm
{
    internal bool CanBeginCompatibilitySourceCapture=>_activeScript==null;
    internal Sys4CompatibilitySourceCapture.Command ResolveCompatibilitySourceCommand(Sys4VmInstructionEvent item)
    {
        var instruction=item.Instruction;
        if(!Sys4CompatibilitySourceCapture.IsSourceCommand(instruction.Opcode))throw new InvalidOperationException("Not a compatibility source command.");
        var arguments=new int[instruction.ArgumentCount];
        for(var n=0;n<arguments.Length;n++)
        {
            arguments[n]=Read(instruction.Arguments[n],out var error);
            if(error!=null)throw new InvalidOperationException("Compatibility source operand unresolved: "+error);
        }
        // Anonymous root remains explicitly anonymous. The reconstruction caller
        // must resolve its exact effective script bytes before adopting recipes.
        return new Sys4CompatibilitySourceCapture.Command(_activeScriptName,item.ExecutedInstructionCount,instruction,RenderState.TiledSurfaceEdgeLength,TimerState.VirtualTimeMilliseconds,arguments);
    }
}
}
