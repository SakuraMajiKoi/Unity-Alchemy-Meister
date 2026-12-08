#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // One capture/staging interval pairs integer and remaining frame-value
    // owners. No execution/frame/producers are restored by this packet.
    internal void WriteValueOwnerCheckpoint(BinaryWriter writer,Sys4ValueOwnerCheckpoint.Limits limits)
    {
        using var capture=EnterOwnerCapture();
        if(writer==null||limits==null)throw new ArgumentNullException();
        var graph=CollectValueOwnerGraph945(limits);
        using var packet=new MemoryStream();
        using(var staged=new BinaryWriter(packet,System.Text.Encoding.UTF8,true))Sys4ValueOwnerCheckpoint.Write(staged,graph,limits);
        writer.Write(packet.ToArray());
    }
    // Caller holds the exclusive owner lease. The commit-boundary observer
    // reuses this collector; it never weakens capture/execution exclusion.
    private Sys4ValueOwnerCheckpoint.Graph CollectValueOwnerGraph945(Sys4ValueOwnerCheckpoint.Limits limits)
    {
        var integer=CollectIntegerOwnerGraph(limits.Tables,limits.Roles);
        var floats=new List<Dictionary<uint,float>>();var strings=new List<Dictionary<uint,string>>();var pointers=new List<Dictionary<uint,Sys4StringAddress>>();
        int Id<T>(List<T> table,T value) where T:class
        {var id=table.FindIndex(x=>ReferenceEquals(x,value));if(id<0){id=table.Count;if(id>=limits.Tables)throw new InvalidDataException("Value-owner table budget exceeded.");table.Add(value);}return id;}
        Sys4ValueOwnerCheckpoint.Role Role(Dictionary<uint,float> f,Dictionary<uint,string> s,Dictionary<uint,Sys4StringAddress> p)=>new(Id(floats,f),Id(strings,s),Id(pointers,p));
        var global=Role(_globalFloats,_globalStrings,_globalStringPointers);var active=Role(_localFloats,_localStrings,_localStringPointers);
        var callers=_externalFrames.Select(f=>Role(f.LocalFloats,f.LocalStrings,f.LocalStringPointers)).ToArray();
        var contexts=_nativeContexts.OrderBy(x=>x.Key).Select(x=>new KeyValuePair<int,Sys4ValueOwnerCheckpoint.Role>(x.Key,Role(x.Value.LocalFloats,x.Value.LocalStrings,x.Value.LocalStringPointers))).ToArray();
        return new Sys4ValueOwnerCheckpoint.Graph(integer,floats.ToArray(),strings.ToArray(),pointers.ToArray(),global,active,callers,contexts);
    }
}

internal static class Sys4ValueOwnerCheckpoint
{
    internal sealed class Limits
    {
        internal readonly Sys4IntegerFrameCheckpoint.Limits Integer;
        internal readonly int Tables,Roles,Entries,StringUnits,TotalStringUnits;
        internal Limits(Sys4IntegerFrameCheckpoint.Limits integer,int tables,int roles,int entries,int stringUnits,int totalStringUnits)
        {
            Integer=integer??throw new ArgumentNullException(nameof(integer));
            if(tables<1||roles<0||entries<0||stringUnits<0||totalStringUnits<0)throw new ArgumentOutOfRangeException(nameof(tables));
            Tables=tables;Roles=roles;Entries=entries;StringUnits=stringUnits;TotalStringUnits=totalStringUnits;
        }
    }
    internal readonly struct Role
    {
        internal readonly int Floats,Strings,Pointers;
        internal Role(int floats,int strings,int pointers){Floats=floats;Strings=strings;Pointers=pointers;}
    }
    internal sealed class Graph
    {
        internal readonly Sys4IntegerOwnerCheckpoint.Graph Integer;
        internal readonly Dictionary<uint,float>[] Floats;internal readonly Dictionary<uint,string>[] Strings;
        internal readonly Dictionary<uint,Sys4StringAddress>[] Pointers;
        internal readonly Role Global,Active;internal readonly Role[] Callers;internal readonly KeyValuePair<int,Role>[] Contexts;
        internal Graph(Sys4IntegerOwnerCheckpoint.Graph integer,Dictionary<uint,float>[] floats,Dictionary<uint,string>[] strings,Dictionary<uint,Sys4StringAddress>[] pointers,Role global,Role active,Role[] callers,KeyValuePair<int,Role>[] contexts)
        {Integer=integer;Floats=floats;Strings=strings;Pointers=pointers;Global=global;Active=active;Callers=callers;Contexts=contexts;}
    }
    private static void Table<T>(T[] table,int max)where T:class
    {
        if(table.Length<1||table.Length>max)throw new InvalidDataException("Invalid value-owner table extent.");
        for(var n=0;n<table.Length;n++)
        {if(table[n]==null)throw new InvalidDataException("Null value owner.");for(var m=0;m<n;m++)if(ReferenceEquals(table[n],table[m]))throw new InvalidDataException("Duplicate value-owner identity.");}
    }
    private static void Validate(Graph graph,Limits limits)
    {
        Sys4IntegerOwnerCheckpoint.Validate(graph.Integer,limits.Integer,limits.Tables,limits.Roles);
        Table(graph.Floats,limits.Tables);Table(graph.Strings,limits.Tables);Table(graph.Pointers,limits.Tables);
        void Ref(int id,int count){if((uint)id>=(uint)count)throw new InvalidDataException("Invalid value-owner reference.");}
        void RoleRef(Role r){Ref(r.Floats,graph.Floats.Length);Ref(r.Strings,graph.Strings.Length);Ref(r.Pointers,graph.Pointers.Length);}
        RoleRef(graph.Global);RoleRef(graph.Active);
        if(graph.Callers.Length!=graph.Integer.Callers.Length||graph.Contexts.Length!=graph.Integer.Contexts.Length)
            throw new InvalidDataException("Integer/value frame roles differ.");
        foreach(var r in graph.Callers)RoleRef(r);
        for(var n=0;n<graph.Contexts.Length;n++)
        {if(graph.Contexts[n].Key!=graph.Integer.Contexts[n].Key)throw new InvalidDataException("Integer/value context identities differ.");RoleRef(graph.Contexts[n].Value);}
        foreach(var d in graph.Floats)if(d.Count>limits.Entries)throw new InvalidDataException("Float entries exceed budget.");
        foreach(var d in graph.Pointers)if(d.Count>limits.Entries)throw new InvalidDataException("String-pointer entries exceed budget.");
        long units=0;
        foreach(var d in graph.Strings)
        {
            if(d.Count>limits.Entries)throw new InvalidDataException("String entries exceed budget.");
            foreach(var value in d.Values)
            {var length=value?.Length??0;if(length>limits.StringUnits||(units+=length)>limits.TotalStringUnits)throw new InvalidDataException("String code-unit budget exceeded.");}
        }
    }
    internal static void Write(BinaryWriter w,Graph graph,Limits limits)
    {
        if(w==null||graph==null||limits==null)throw new ArgumentNullException();Validate(graph,limits);
        w.Write(new byte[]{75,86,71,49,1});Sys4IntegerOwnerCheckpoint.Write(w,graph.Integer,limits.Integer,limits.Tables,limits.Roles);
        w.Write(graph.Floats.Length);
        foreach(var d in graph.Floats){w.Write(d.Count);foreach(var p in d){w.Write(p.Key);w.Write(BitConverter.SingleToInt32Bits(p.Value));}}
        w.Write(graph.Strings.Length);
        foreach(var d in graph.Strings)
        {
            w.Write(d.Count);foreach(var p in d)
            {w.Write(p.Key);w.Write(p.Value==null?-1:p.Value.Length);if(p.Value!=null)foreach(var c in p.Value)w.Write((ushort)c);}
        }
        w.Write(graph.Pointers.Length);
        foreach(var d in graph.Pointers){w.Write(d.Count);foreach(var p in d){w.Write(p.Key);w.Write((byte)(p.Value.IsGlobal?1:0));w.Write(p.Value.Index);}}
        WriteRole(w,graph.Global);WriteRole(w,graph.Active);
        w.Write(graph.Callers.Length);foreach(var r in graph.Callers)WriteRole(w,r);
        w.Write(graph.Contexts.Length);foreach(var p in graph.Contexts){w.Write(p.Key);WriteRole(w,p.Value);}
    }
    private static void WriteRole(BinaryWriter w,Role r){w.Write(r.Floats);w.Write(r.Strings);w.Write(r.Pointers);}
    private static Role ReadRole(BinaryReader r)=>new(r.ReadInt32(),r.ReadInt32(),r.ReadInt32());
    private static int Count(BinaryReader r,int max)=>Sys4IntegerFrameCheckpoint.Count(r,max);
    private static int TableCount(BinaryReader r,int max){var n=Count(r,max);if(n==0)throw new InvalidDataException("Empty value-owner table.");return n;}
    private static void Key<T>(Dictionary<uint,T> d,uint key)
    {if(d.ContainsKey(key))throw new InvalidDataException("Duplicate value-bank key.");}
    internal static Graph Read(BinaryReader r,Limits limits)
    {
        if(r==null||limits==null)throw new ArgumentNullException();
        foreach(var b in new byte[]{75,86,71,49,1})if(r.ReadByte()!=b)throw new InvalidDataException("Unsupported value-owner graph.");
        var integer=Sys4IntegerOwnerCheckpoint.Read(r,limits.Integer,limits.Tables,limits.Roles);
        var floats=new List<Dictionary<uint,float>>();var count=TableCount(r,limits.Tables);
        for(var n=0;n<count;n++)
        {var d=new Dictionary<uint,float>();var entries=Count(r,limits.Entries);for(var i=0;i<entries;i++){var key=r.ReadUInt32();Key(d,key);d.Add(key,BitConverter.Int32BitsToSingle(r.ReadInt32()));}floats.Add(d);}
        var strings=new List<Dictionary<uint,string>>();count=TableCount(r,limits.Tables);var remaining=limits.TotalStringUnits;
        for(var n=0;n<count;n++)
        {
            var d=new Dictionary<uint,string>();var entries=Count(r,limits.Entries);
            for(var i=0;i<entries;i++)
            {
                var key=r.ReadUInt32();Key(d,key);var length=r.ReadInt32();
                if(length < -1||length>limits.StringUnits||length>remaining)throw new InvalidDataException("String code-unit budget exceeded.");
                string? value=null;
                if(length>=0){remaining-=length;var chars=new char[length];for(var c=0;c<length;c++)chars[c]=(char)r.ReadUInt16();value=new string(chars);}
                d.Add(key,value!);
            }
            strings.Add(d);
        }
        var pointers=new List<Dictionary<uint,Sys4StringAddress>>();count=TableCount(r,limits.Tables);
        for(var n=0;n<count;n++)
        {
            var d=new Dictionary<uint,Sys4StringAddress>();var entries=Count(r,limits.Entries);
            for(var i=0;i<entries;i++){var key=r.ReadUInt32();Key(d,key);var global=r.ReadByte();if(global>1)throw new InvalidDataException("Invalid string-pointer global flag.");d.Add(key,new(global!=0,r.ReadUInt32()));}
            pointers.Add(d);
        }
        var g=ReadRole(r);var a=ReadRole(r);var callers=new List<Role>();count=Count(r,limits.Roles);for(var n=0;n<count;n++)callers.Add(ReadRole(r));
        var contexts=new List<KeyValuePair<int,Role>>();count=Count(r,limits.Roles);for(var n=0;n<count;n++)contexts.Add(new(r.ReadInt32(),ReadRole(r)));
        var graph=new Graph(integer,floats.ToArray(),strings.ToArray(),pointers.ToArray(),g,a,callers.ToArray(),contexts.ToArray());
        Validate(graph,limits);return graph;
    }
}
}
