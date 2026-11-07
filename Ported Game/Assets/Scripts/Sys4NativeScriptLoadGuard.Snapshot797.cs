#nullable enable
using System;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeScriptLoadGuard
{
    internal sealed class Snapshot797
    {
        private readonly uint keyValue,zeroValue;
        private readonly bool ownDebugger;
        internal Snapshot797(Sys4NativeScriptLoadGuard source)
        {
            if(source.debugger!=null&&source.debugger!=(Func<int>)ReadOwnDebuggerPresence)
                throw new NotSupportedException("Only the canonical self-debugger callback can be reconstructed.");
            keyValue=source.key;zeroValue=source.encodedZero;ownDebugger=source.debugger!=null;
        }
        internal Sys4NativeScriptLoadGuard Create797()=>new Sys4NativeScriptLoadGuard(keyValue,zeroValue,ownDebugger?ReadOwnDebuggerPresence:null);
        internal bool Matches797(Sys4NativeScriptLoadGuard source)=>source!=null&&source.key==keyValue&&source.encodedZero==zeroValue&&
            (ownDebugger?source.debugger==(Func<int>)ReadOwnDebuggerPresence:source.debugger==null);
    }
    internal Snapshot797 Capture797()=>new Snapshot797(this);
}
}
