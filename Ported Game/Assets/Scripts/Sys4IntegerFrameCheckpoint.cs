#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Kamidori.Scripting
{
// Internal owner storage only, not VM execution/context restoration. Caller must
// establish a whole owning-thread barrier OUTSIDE StepFrame/retained native pins
// and preserve active/suspended-context aliases. No live VM adoption or save use.
internal static class Sys4IntegerFrameCheckpoint
{
    internal sealed class Limits
    {
        internal readonly int CellCapacity,CellKeys,PointerCapacity,PointerSparse;
        internal Limits(int cellCapacity,int cellKeys,int pointerCapacity,int pointerSparse)
        {
            if(cellCapacity<0||cellCapacity>1<<24||cellKeys<0||pointerCapacity<0||pointerCapacity>4096||pointerSparse<0)
                throw new ArgumentOutOfRangeException(nameof(cellCapacity));
            CellCapacity=cellCapacity;CellKeys=cellKeys;PointerCapacity=pointerCapacity;PointerSparse=pointerSparse;
        }
    }
    internal sealed class Frame
    {
        internal readonly Sys4IntegerCells Global,Local;
        internal readonly Sys4IntegerPointers GlobalPointers,LocalPointers;
        internal readonly Sys4IntegerReturnStack Returns;
        internal Frame(Sys4IntegerCells global,Sys4IntegerCells local,Sys4IntegerPointers gp,Sys4IntegerPointers lp,Sys4IntegerReturnStack returns)
        {Global=global??throw new ArgumentNullException(nameof(global));Local=local??throw new ArgumentNullException(nameof(local));
            GlobalPointers=gp??throw new ArgumentNullException(nameof(gp));LocalPointers=lp??throw new ArgumentNullException(nameof(lp));Returns=returns??throw new ArgumentNullException(nameof(returns));}
    }
    internal static void Write(BinaryWriter writer,Frame frame,Limits limits)
    {
        if(writer==null||frame==null||limits==null)throw new ArgumentNullException();
        if(ReferenceEquals(frame.Global,frame.Local)||ReferenceEquals(frame.GlobalPointers,frame.LocalPointers))
            throw new InvalidOperationException("Distinct global/local integer owners required; graph aliases belong to the parent format.");
        // Validate every owner and budget before the first byte; no payload
        // callbacks, allocations of native owners, or partial graph publication.
        frame.Global.CheckPacket(limits);frame.Local.CheckPacket(limits);
        frame.GlobalPointers.CheckPacket(limits);frame.LocalPointers.CheckPacket(limits);
        if((uint)frame.Returns.Count>256)throw new InvalidOperationException("Invalid return depth.");
        writer.Write(new byte[]{(byte)'K',(byte)'I',(byte)'F',(byte)'1',1});
        frame.Global.WritePacket(writer);frame.Local.WritePacket(writer);
        frame.GlobalPointers.WritePacket(writer);frame.LocalPointers.WritePacket(writer);
        writer.Write(frame.Returns.Count);foreach(var word in frame.Returns.NativeItems)writer.Write(word);
    }
    internal static Frame Read(BinaryReader reader,Limits limits)
    {
        if(reader==null||limits==null)throw new ArgumentNullException();
        if(reader.ReadByte()!='K'||reader.ReadByte()!='I'||reader.ReadByte()!='F'||reader.ReadByte()!='1'||reader.ReadByte()!=1)
            throw new InvalidDataException("Unsupported integer-frame packet.");
        var global=Sys4IntegerCells.ReadPacket(reader,limits);var local=Sys4IntegerCells.ReadPacket(reader,limits);
        var gp=Sys4IntegerPointers.ReadPacket(reader,limits);var lp=Sys4IntegerPointers.ReadPacket(reader,limits);
        var count=reader.ReadInt32();if((uint)count>256)throw new InvalidDataException("Invalid return depth.");
        var returns=new Sys4IntegerReturnStack();for(var n=0;n<256;n++)returns.NativeItems[n]=reader.ReadInt32();returns.ApplyNativeCount(count);
        return new Frame(global,local,gp,lp,returns); // complete parse before exposure
    }
    internal static int Count(BinaryReader reader,int maximum)
    {var n=reader.ReadInt32();if(n<0||n>maximum)throw new InvalidDataException("Integer-frame allocation budget exceeded.");return n;}
}

internal sealed partial class Sys4IntegerCells
{
    internal void CheckPacket(Sys4IntegerFrameCheckpoint.Limits limits)
    {
        if(_values.Length>limits.CellCapacity||_values.Length!=_present.Length||_keys.Count>limits.CellKeys||_high.Count>limits.CellKeys)
            throw new InvalidOperationException("Integer cells exceed packet budget.");
        var seen=new HashSet<uint>();var present=0;
        foreach(var flag in _present)if(flag!=0)present++;
        if((long)present+_high.Count!=_keys.Count)throw new InvalidOperationException("Integer insertion order is not synchronized.");
        foreach(var key in _high.Keys)if(key<FastRange)throw new InvalidOperationException("Invalid sparse integer key.");
        foreach(var key in _keys)if(!seen.Add(key)||!TryGetValue(key,out _))throw new InvalidOperationException("Invalid integer insertion order.");
    }
    internal void WritePacket(BinaryWriter w)
    {
        w.Write(_values.Length);foreach(var word in _values)w.Write(word);w.Write(_present);
        w.Write(_high.Count);foreach(var pair in _high.OrderBy(p=>p.Key)){w.Write(pair.Key);w.Write(pair.Value);}
        w.Write(_keys.Count);foreach(var key in _keys)w.Write(key);
    }
    internal static Sys4IntegerCells ReadPacket(BinaryReader r,Sys4IntegerFrameCheckpoint.Limits limits)
    {
        var count=Sys4IntegerFrameCheckpoint.Count(r,limits.CellCapacity);var owner=new Sys4IntegerCells();
        owner._values=new int[count];owner._present=new byte[count];
        for(var n=0;n<count;n++)owner._values[n]=r.ReadInt32();
        for(var n=0;n<count;n++)owner._present[n]=r.ReadByte();
        var high=Sys4IntegerFrameCheckpoint.Count(r,limits.CellKeys);uint previous=0;
        for(var n=0;n<high;n++)
        {
            var key=r.ReadUInt32();var value=r.ReadInt32();
            if(key<FastRange||n>0&&key<=previous)throw new InvalidDataException("Invalid sparse integer order.");
            owner._high.Add(key,value);previous=key;
        }
        var keys=Sys4IntegerFrameCheckpoint.Count(r,limits.CellKeys);
        for(var n=0;n<keys;n++)owner._keys.Add(r.ReadUInt32());
        try{owner.CheckPacket(limits);}catch(InvalidOperationException e){throw new InvalidDataException("Invalid integer cell packet.",e);}
        return owner;
    }
}

internal sealed partial class Sys4IntegerPointers
{
    internal void CheckPacket(Sys4IntegerFrameCheckpoint.Limits limits)
    {
        if(entries.Length>limits.PointerCapacity||high.Count>limits.PointerSparse)throw new InvalidOperationException("Integer pointers exceed packet budget.");
        foreach(var key in high.Keys)if(key<FastRange)throw new InvalidOperationException("Invalid sparse pointer key.");
    }
    internal void WritePacket(BinaryWriter w)
    {
        w.Write(entries.Length);foreach(var e in entries){w.Write(e.Present);w.Write(e.Global);w.Write(e.Index);}
        w.Write(high.Count);foreach(var pair in high.OrderBy(p=>p.Key)){w.Write(pair.Key);w.Write((byte)(pair.Value.IsGlobal?1:0));w.Write(pair.Value.Index);}
    }
    internal static Sys4IntegerPointers ReadPacket(BinaryReader r,Sys4IntegerFrameCheckpoint.Limits limits)
    {
        var count=Sys4IntegerFrameCheckpoint.Count(r,limits.PointerCapacity);var owner=new Sys4IntegerPointers{entries=new Entry[count]};
        for(var n=0;n<count;n++)owner.entries[n]=new Entry{Present=r.ReadUInt32(),Global=r.ReadUInt32(),Index=r.ReadUInt32()};
        var sparse=Sys4IntegerFrameCheckpoint.Count(r,limits.PointerSparse);uint previous=0;
        for(var n=0;n<sparse;n++)
        {
            var key=r.ReadUInt32();var global=r.ReadByte();var index=r.ReadUInt32();
            if(key<FastRange||n>0&&key<=previous||global>1)throw new InvalidDataException("Invalid sparse integer pointer.");
            owner.high.Add(key,new Sys4IntegerAddress(global!=0,index));previous=key;
        }
        return owner;
    }
}
}
