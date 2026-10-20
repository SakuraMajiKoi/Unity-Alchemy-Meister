#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private readonly Thread integerCaptureThread=Thread.CurrentThread;
    // >=0 executing StepFrames; -1 synchronous integer graph capture. This
    // excludes StepFrame only; ALL other VM calls still require external
    // single-thread ownership, including direct state setters and pin leases.
    private int integerCaptureExecution;
    private readonly struct IntegerCaptureExecution : IDisposable
    {
        private readonly Sys4Vm vm;
        internal IntegerCaptureExecution(Sys4Vm owner){vm=owner;}
        public void Dispose(){Interlocked.Decrement(ref vm.integerCaptureExecution);}
    }
    private IntegerCaptureExecution EnterIntegerCaptureExecution()
    {
        while(true)
        {
            var depth=Volatile.Read(ref integerCaptureExecution);
            if(depth<0||depth==int.MaxValue)throw new InvalidOperationException("Integer-owner capture excludes VM execution.");
            if(Interlocked.CompareExchange(ref integerCaptureExecution,depth+1,depth)==depth)return new IntegerCaptureExecution(this);
        }
    }
    private readonly struct OwnerCaptureLease : IDisposable
    {
        private readonly Sys4Vm vm;
        internal OwnerCaptureLease(Sys4Vm owner){vm=owner;}
        public void Dispose(){Volatile.Write(ref vm.integerCaptureExecution,0);}
    }
    private OwnerCaptureLease EnterOwnerCapture()
    {
        if(!ReferenceEquals(Thread.CurrentThread,integerCaptureThread))throw new InvalidOperationException("VM owner capture requires the construction thread.");
        if(Interlocked.CompareExchange(ref integerCaptureExecution,-1,0)!=0)throw new InvalidOperationException("VM owner capture cannot cross execution or another capture.");
        if(_nativeIntegerPinDepth!=0){Volatile.Write(ref integerCaptureExecution,0);throw new InvalidOperationException("VM owner capture cannot cross retained native pins.");}
        return new OwnerCaptureLease(this);
    }
    private Sys4IntegerOwnerCheckpoint.Graph CollectIntegerOwnerGraph(int maxTables,int maxRoles)
    {
        if(maxTables<1||maxRoles<0)throw new ArgumentOutOfRangeException(nameof(maxTables));
        if(_externalFrames.Count>maxRoles||_nativeContexts.Count>maxRoles)throw new InvalidDataException("Integer-owner roles exceed capture budget.");
        var cells=new List<Sys4IntegerCells>();var pointers=new List<Sys4IntegerPointers>();var stacks=new List<Sys4IntegerReturnStack>();
        int Cell(Sys4IntegerCells owner){var id=cells.FindIndex(x=>ReferenceEquals(x,owner));if(id<0){id=cells.Count;if(id>=maxTables)throw new InvalidDataException("Integer cell table budget exceeded.");cells.Add(owner);}return id;}
        int Pointer(Sys4IntegerPointers owner){var id=pointers.FindIndex(x=>ReferenceEquals(x,owner));if(id<0){id=pointers.Count;if(id>=maxTables)throw new InvalidDataException("Integer pointer table budget exceeded.");pointers.Add(owner);}return id;}
        int Stack(Sys4IntegerReturnStack owner){var id=stacks.FindIndex(x=>ReferenceEquals(x,owner));if(id<0){id=stacks.Count;if(id>=maxTables)throw new InvalidDataException("Integer stack table budget exceeded.");stacks.Add(owner);}return id;}
        Sys4IntegerOwnerCheckpoint.Role Role(Sys4IntegerCells c,Sys4IntegerPointers p,Sys4IntegerReturnStack s)=>new(Cell(c),Pointer(p),Stack(s));
        var global=Cell(_globalIntegers);var gp=Pointer(_globalIntegerPointers);
        var active=Role(_localIntegers,_localIntegerPointers,_returnStack);
        var callers=_externalFrames.Select(f=>Role(f.LocalIntegers,f.LocalIntegerPointers,f.ReturnStack)).ToArray(); // top first
        var contexts=_nativeContexts.OrderBy(p=>p.Key).Select(p=>new KeyValuePair<int,Sys4IntegerOwnerCheckpoint.Role>(p.Key,Role(p.Value.LocalIntegers,p.Value.LocalIntegerPointers,p.Value.ReturnStack))).ToArray();
        return new(cells.ToArray(),pointers.ToArray(),stacks.ToArray(),global,gp,active,callers,contexts,_activeNativeContextId);
    }
    internal void WriteIntegerOwnerCheckpoint(BinaryWriter writer,Sys4IntegerFrameCheckpoint.Limits limits,int maxTables,int maxRoles)
    {
        using var capture=EnterOwnerCapture();
        if(writer==null||limits==null)throw new ArgumentNullException();
        var graph=CollectIntegerOwnerGraph(maxTables,maxRoles);
        // Stage before caller IO: direct setter reentry cannot tear the packet.
        using var packet=new MemoryStream();
        using(var staged=new BinaryWriter(packet,System.Text.Encoding.UTF8,true))Sys4IntegerOwnerCheckpoint.Write(staged,graph,limits,maxTables,maxRoles);
        writer.Write(packet.ToArray());
    }

}

// Integer identity graph only: no script/PC, other local types, VM restore or
// save activation. Parent binds each top-first caller/context to its full frame.
internal static class Sys4IntegerOwnerCheckpoint
{
    internal readonly struct Role
    {
        internal readonly int Cells,Pointers,Returns;
        internal Role(int cells,int pointers,int returns){Cells=cells;Pointers=pointers;Returns=returns;}
    }
    internal sealed class Graph
    {
        internal readonly Sys4IntegerCells[] Cells;internal readonly Sys4IntegerPointers[] Pointers;internal readonly Sys4IntegerReturnStack[] Returns;
        internal readonly int GlobalCells,GlobalPointers;internal readonly Role Active;internal readonly Role[] Callers;
        internal readonly KeyValuePair<int,Role>[] Contexts;internal readonly int? ActiveNativeContext;
        internal Graph(Sys4IntegerCells[] cells,Sys4IntegerPointers[] pointers,Sys4IntegerReturnStack[] returns,int gc,int gp,Role active,Role[] callers,KeyValuePair<int,Role>[] contexts,int? activeContext)
        {Cells=cells;Pointers=pointers;Returns=returns;GlobalCells=gc;GlobalPointers=gp;Active=active;Callers=callers;Contexts=contexts;ActiveNativeContext=activeContext;}
    }
    private static void Budgets(int tables,int roles)
    {if(tables<1||roles<0)throw new ArgumentOutOfRangeException(nameof(tables));}
    private static void Ref(int id,int count)
    {if((uint)id>=(uint)count)throw new InvalidDataException("Invalid integer-owner table reference.");}
    internal static void Validate(Graph graph,Sys4IntegerFrameCheckpoint.Limits limits,int tables,int roles)
    {
        Budgets(tables,roles);
        if(graph.Cells.Length<1||graph.Cells.Length>tables||graph.Pointers.Length<1||graph.Pointers.Length>tables||graph.Returns.Length<1||graph.Returns.Length>tables||graph.Callers.Length>roles||graph.Contexts.Length>roles)
            throw new InvalidDataException("Integer-owner graph exceeds budget.");
        if(graph.Cells.Distinct().Count()!=graph.Cells.Length||graph.Pointers.Distinct().Count()!=graph.Pointers.Length||graph.Returns.Distinct().Count()!=graph.Returns.Length)
            throw new InvalidDataException("Integer-owner table must contain unique identities.");
        Ref(graph.GlobalCells,graph.Cells.Length);Ref(graph.GlobalPointers,graph.Pointers.Length);
        void RoleRef(Role r){Ref(r.Cells,graph.Cells.Length);Ref(r.Pointers,graph.Pointers.Length);Ref(r.Returns,graph.Returns.Length);}
        RoleRef(graph.Active);foreach(var role in graph.Callers)RoleRef(role);
        for(var n=0;n<graph.Contexts.Length;n++)
        {if(n>0&&graph.Contexts[n-1].Key>=graph.Contexts[n].Key)throw new InvalidDataException("Invalid integer context order.");RoleRef(graph.Contexts[n].Value);}
        foreach(var c in graph.Cells)c.CheckPacket(limits);foreach(var p in graph.Pointers)p.CheckPacket(limits);
        foreach(var s in graph.Returns)if((uint)s.Count>256)throw new InvalidDataException("Invalid integer return depth.");
    }
    internal static void Write(BinaryWriter w,Graph graph,Sys4IntegerFrameCheckpoint.Limits limits,int maxTables,int maxRoles)
    {
        if(w==null||graph==null||limits==null)throw new ArgumentNullException();Validate(graph,limits,maxTables,maxRoles);
        w.Write(new byte[]{75,73,71,49,1});w.Write(graph.Cells.Length);foreach(var c in graph.Cells)c.WritePacket(w);
        w.Write(graph.Pointers.Length);foreach(var p in graph.Pointers)p.WritePacket(w);
        w.Write(graph.Returns.Length);foreach(var s in graph.Returns){w.Write(s.Count);foreach(var word in s.NativeItems)w.Write(word);}
        w.Write(graph.GlobalCells);w.Write(graph.GlobalPointers);WriteRole(w,graph.Active);
        w.Write((byte)(graph.ActiveNativeContext.HasValue?1:0));if(graph.ActiveNativeContext.HasValue)w.Write(graph.ActiveNativeContext.Value);
        w.Write(graph.Callers.Length);foreach(var role in graph.Callers)WriteRole(w,role);
        w.Write(graph.Contexts.Length);foreach(var pair in graph.Contexts){w.Write(pair.Key);WriteRole(w,pair.Value);}
    }
    private static void WriteRole(BinaryWriter w,Role r){w.Write(r.Cells);w.Write(r.Pointers);w.Write(r.Returns);}
    private static Role ReadRole(BinaryReader r)=>new(r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
    internal static Graph Read(BinaryReader r,Sys4IntegerFrameCheckpoint.Limits limits,int maxTables,int maxRoles)
    {
        if(r==null||limits==null)throw new ArgumentNullException();Budgets(maxTables,maxRoles);
        foreach(var b in new byte[]{75,73,71,49,1})if(r.ReadByte()!=b)throw new InvalidDataException("Unsupported integer-owner graph.");
        var cells=new List<Sys4IntegerCells>();var count=Sys4IntegerFrameCheckpoint.Count(r,maxTables);for(var n=0;n<count;n++)cells.Add(Sys4IntegerCells.ReadPacket(r,limits));
        var pointers=new List<Sys4IntegerPointers>();count=Sys4IntegerFrameCheckpoint.Count(r,maxTables);for(var n=0;n<count;n++)pointers.Add(Sys4IntegerPointers.ReadPacket(r,limits));
        var stacks=new List<Sys4IntegerReturnStack>();count=Sys4IntegerFrameCheckpoint.Count(r,maxTables);
        for(var n=0;n<count;n++)
        {
            var depth=r.ReadInt32();if((uint)depth>256)throw new InvalidDataException("Invalid integer return depth.");
            var stack=new Sys4IntegerReturnStack();for(var i=0;i<256;i++)stack.NativeItems[i]=r.ReadInt32();stack.ApplyNativeCount(depth);stacks.Add(stack);
        }
        var gc=r.ReadInt32();var gp=r.ReadInt32();var active=ReadRole(r);var hasContext=r.ReadByte();if(hasContext>1)throw new InvalidDataException("Invalid integer context marker.");
        int? activeContext=hasContext!=0?r.ReadInt32():null;
        var callers=new List<Role>();count=Sys4IntegerFrameCheckpoint.Count(r,maxRoles);for(var n=0;n<count;n++)callers.Add(ReadRole(r));
        var contexts=new List<KeyValuePair<int,Role>>();count=Sys4IntegerFrameCheckpoint.Count(r,maxRoles);for(var n=0;n<count;n++)contexts.Add(new(r.ReadInt32(),ReadRole(r)));
        var graph=new Graph(cells.ToArray(),pointers.ToArray(),stacks.ToArray(),gc,gp,active,callers.ToArray(),contexts.ToArray(),activeContext);
        Validate(graph,limits,maxTables,maxRoles);return graph;
    }
}
}
