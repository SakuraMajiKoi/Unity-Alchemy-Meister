#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Kamidori.Scripting
{
// Process-lifetime store of parsed scripts, keyed by resource ID, name and the
// complete SHA-256 of the source bytes. Callers still admit, resolve and read
// every source on every load; only parsing identical bytes again is saved.
// Parsed scripts are immutable. Failed parses are never kept. Memory only.
internal static class Sys4ScriptSources953
{
    private readonly struct Key : IEquatable<Key>
    {
        private readonly int id,native;private readonly string name,sha;
        internal Key(int id,string name,int native,string sha){this.id=id;this.name=name;this.native=native;this.sha=sha;}
        public bool Equals(Key b)=>id==b.id&&native==b.native&&string.Equals(name,b.name,StringComparison.Ordinal)&&string.Equals(sha,b.sha,StringComparison.Ordinal);
        public override bool Equals(object? b)=>b is Key key&&Equals(key);
        public override int GetHashCode()=>unchecked(sha.GetHashCode()*31+id);
    }
    // Source bytes of the retained scripts; a complete closure is about 10 MB.
    internal const long Capacity=64L*1024*1024;
    private static readonly object gate=new();
    private static readonly Dictionary<Key,Sys4Script> scripts=new();
    private static readonly Dictionary<Key,Sys4NativeAuxiliarySource791> auxiliary=new();
    private static long retained;
    internal static bool DiagnosticOriginal953;
    internal static long Parses {get;private set;}
    internal static long Hits {get;private set;}
    internal static void Forget(){lock(gate){scripts.Clear();auxiliary.Clear();retained=0;}}
    private static string Hash(byte[] bytes)=>Convert.ToBase64String(Sys4Sha256Bytes961.Hash(bytes));
    private static void Room(int bytes){if(retained>Capacity-bytes){scripts.Clear();auxiliary.Clear();retained=0;}retained+=bytes;}
    internal static Sys4Script Parse(int id,string name,byte[] bytes)
    {
        if(DiagnosticOriginal953||bytes.Length>Capacity)return Sys4ScriptParser.Parse(bytes);
        return Parse(new Key(id,name,-1,Hash(bytes)),bytes);
    }
    private static Sys4Script Parse(Key key,byte[] bytes)
    {
        lock(gate)if(scripts.TryGetValue(key,out var found)){Hits++;return found;}
        var parsed=Sys4ScriptParser.Parse(bytes);
        lock(gate)
        {
            Parses++;if(scripts.TryGetValue(key,out var raced))return raced;
            Room(bytes.Length);scripts.Add(key,parsed);return parsed;
        }
    }
    // Boundary and native-size admission depend only on the bytes and the limit.
    internal static Sys4NativeAuxiliarySource791 Auxiliary(int id,string name,byte[] bytes,int maximumNativeWords)=>Auxiliary(id,name,bytes,maximumNativeWords,out _);
    // 972: hash is the SHA-256 of bytes, which a caller would compute once more.
    internal static Sys4NativeAuxiliarySource791 Auxiliary(int id,string name,byte[] bytes,int maximumNativeWords,out byte[] hash)
    {
        hash=Sys4Sha256Bytes961.Hash(bytes);
        if(DiagnosticOriginal953||maximumNativeWords<0||bytes.Length>Capacity)return new Sys4NativeAuxiliarySource791(id,name,bytes,maximumNativeWords);
        var sha=Convert.ToBase64String(hash);var key=new Key(id,name,maximumNativeWords,sha);
        lock(gate)if(auxiliary.TryGetValue(key,out var found)){Hits++;return found;}
        var made=new Sys4NativeAuxiliarySource791(id,name,bytes,maximumNativeWords,()=>Parse(new Key(id,name,-1,sha),bytes));
        lock(gate)
        {
            if(auxiliary.TryGetValue(key,out var raced))return raced;
            Room(bytes.Length);auxiliary.Add(key,made);return made;
        }
    }

    // What the closure planner asks of one script, in instruction order.
    internal sealed class CallFacts
    {
        internal readonly int[] LiteralCalls;               // 0x03 literal
        internal readonly uint[] GlobalTables,LocalTables;  // 0x61/0x12C base feeding a call within three instructions
        internal readonly (uint Cell,uint Value)[] GlobalWrites,LocalWrites; // 0x55 literal resource
        internal CallFacts(Sys4Script script)
        {
            var calls=new List<int>();var globals=new List<uint>();var locals=new List<uint>();
            var globalWrites=new List<(uint,uint)>();var localWrites=new List<(uint,uint)>();
            var ins=script.Instructions;int count=ins.Count;
            for(var k=0;k<count;k++)
            {
                var i=ins[k];
                switch(i.Opcode)
                {
                    case 3:
                        if(i.ArgumentCount==1&&i.Argument(0).Type==0)calls.Add(unchecked((int)i.Argument(0).RawValue));
                        break;
                    case 0x55:
                        if(i.ArgumentCount!=2||i.Argument(1).Type!=0||!Sys4CanonicalScriptClosure.LiteralResource(i.Argument(1).RawValue))break;
                        if(i.Argument(0).Type==3)globalWrites.Add((i.Argument(0).RawValue,i.Argument(1).RawValue));
                        else if(i.Argument(0).Type==9)localWrites.Add((i.Argument(0).RawValue,i.Argument(1).RawValue));
                        break;
                    case 0x61:case 0x12c:
                        if(i.ArgumentCount!=(i.Opcode==0x61?3:5)||i.Argument(0).Type!=12||i.Argument(1).Type is not (3 or 9))break;
                        for(var m=k+1;m<Math.Min(count,k+4);m++)
                        {
                            var c=ins[m];
                            if(c.Opcode==3&&c.ArgumentCount==1&&c.Argument(0).Type==12&&c.Argument(0).RawValue==i.Argument(0).RawValue)
                            {(i.Argument(1).Type==3?globals:locals).Add(i.Argument(1).RawValue);break;}
                        }
                        break;
                }
            }
            LiteralCalls=calls.ToArray();GlobalTables=globals.ToArray();LocalTables=locals.ToArray();
            GlobalWrites=globalWrites.ToArray();LocalWrites=localWrites.ToArray();
        }
    }
    private static readonly ConditionalWeakTable<Sys4Script,CallFacts> facts=new();
    internal static CallFacts Calls(Sys4Script script)=>facts.GetValue(script,s=>{Plan968(s);return new CallFacts(s);}); // the title-time helper asks here for every script

    // 968: instructions of one script that every load selects again from the same immutable script, each list in instruction order.
    // Only the selection by opcode and literal operands is kept; what a caller asks of the running session it still asks every time.
    internal sealed class PlanFacts968
    {
        internal readonly Sys4Instruction[] LiteralWrites;    // 0x55 global <- literal
        internal readonly Sys4Instruction[] LiteralCreations; // 0x1F8 with four literal operands and kind 0..2
        internal readonly Sys4Instruction[] FontQueries;      // 0x192 of a configured face name (0x279, 0x27A) and a data string
        internal readonly Sys4Instruction[] FontCommands;     // 972: 0x75, 0x2BD, 0x2DB and 0x1A5, all of them
        internal PlanFacts968(Sys4Script script)
        {
            var writes=new List<Sys4Instruction>();var creations=new List<Sys4Instruction>();var fonts=new List<Sys4Instruction>();var commands=new List<Sys4Instruction>();
            var ins=script.Instructions;int count=ins.Count;
            for(var k=0;k<count;k++)
            {
                var i=ins[k];
                switch(i.Opcode)
                {
                    case 0x55:if(i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0)writes.Add(i);break;
                    case 0x192:if(i.ArgumentCount==2&&i.Argument(0).Type==5&&i.Argument(0).RawValue is 0x279 or 0x27a&&i.Argument(1).Type==2)fonts.Add(i);break;
                    case 0x75:case 0x2bd:case 0x2db:case 0x1a5:commands.Add(i);break;
                    case 0x1f8:if(i.ArgumentCount==4&&i.Argument(0).Type==0&&i.Argument(1).Type==0&&i.Argument(2).Type==0&&i.Argument(3).Type==0&&i.Argument(3).RawValue<=2)creations.Add(i);break;
                }
            }
            LiteralWrites=writes.ToArray();LiteralCreations=creations.ToArray();FontQueries=fonts.ToArray();FontCommands=commands.ToArray();
        }
    }
    private static readonly ConditionalWeakTable<Sys4Script,PlanFacts968> planFacts968=new();
    internal static PlanFacts968 Plan968(Sys4Script script)=>planFacts968.GetValue(script,s=>new PlanFacts968(s));
}
}
