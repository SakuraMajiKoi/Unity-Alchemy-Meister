#nullable enable
using System;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// The end of a session that cannot go on: an error inside a pass, or a stop that
// the port does not support. Port behaviour, without an original counterpart.
// Latch closes the VM first: no instruction, frame, shared file or numbered save
// of this session follows, only its retirement. The notice names a place by
// script name and numbers. It never holds a message of the exception, because
// that could quote the game; the log has the whole exception.
internal sealed class Sys4SessionStop964
{
    internal const string Caption="Port notice (not part of the original game)";
    internal const string Body="The port cannot continue the game from here. Your saved games on the disk are not affected.\n\n"+
        "Close the game, start it again and load your last save. What happened since that save is lost.";
    internal readonly string Code,Marker;
    private Sys4SessionStop964(string code,string marker){Code=code;Marker=marker;}

    // vm: null when the session is already gone, as after a failed handover.
    internal static Sys4SessionStop964 Latch(Sys4Vm? vm,Exception cause)
    {
        if(cause==null)throw new ArgumentNullException(nameof(cause));
        vm?.Stop964();
        while(cause is AggregateException{InnerException:{} inner})cause=inner;
        string error=Name(cause.GetType().Name),place="no active script";
        if(vm!=null)
        {
            var (script,offset,opcode)=vm.Position964;
            place=Name(script)+" @"+offset.ToString("X")+", opcode "+(opcode.HasValue?opcode.Value.ToString("X3"):"none");
        }
        return new Sys4SessionStop964("Code: "+place+", "+error,"CANONICAL_STOP964 place=\""+place+"\" error="+error+" sessionClosed="+(vm!=null)+" savingClosed=True");
    }
    // Script files and .NET types only have these characters; anything else is not shown.
    private static string Name(string value)
    {
        if(value.Length==0||value.Length>80)return "unnamed";
        foreach(char c in value)if(!(c is >='A' and <='Z' or >='a' and <='z' or >='0' and <='9' or '_' or '.' or '`'))return "unnamed";
        return value;
    }
}
}

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // One way, from the host, after an error left the state of this VM unknown.
    internal bool Stopped964{get;private set;}
    internal void Stop964()=>Stopped964=true;
    internal void RequireRunning964()
    {if(Stopped964)throw new InvalidOperationException("This session has stopped after an error; it neither continues nor saves.");}
    // Where the last pass ended. Null opcode: no instruction starts there.
    internal (string Script,int Offset,uint? Opcode) Position964=>(_activeScriptName,_instructionPointer,
        _activeScript!=null&&_activeScript.TryGetInstruction(_instructionPointer,out var at)?at.Opcode:(uint?)null);
}
}
