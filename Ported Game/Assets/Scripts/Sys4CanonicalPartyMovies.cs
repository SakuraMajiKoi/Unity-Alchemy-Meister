#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// Ordinary Party feedback, distinct from opening modal and battle families.
// Plans literal child closure only. Dynamic tables retain their own admission.
internal static class Sys4CanonicalPartyMovies
{
    internal sealed class Plan
    {
        internal readonly List<int> Scripts=new();
        internal readonly List<Sys4BattleMovieCatalog.Source> Sources=new();
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Party movie preparation: "+why);}
    internal static Plan Inspect(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        var result=new Plan();var queue=new Queue<int>();var seen=new HashSet<int>();queue.Enqueue(17527);
        while(queue.Count!=0)
        {
            var id=queue.Dequeue();if(!seen.Add(id))continue;
            Require(scripts.TryGetValue(id,out var source)&&source.NumericId==id,"literal child source unavailable: "+id);
            result.Scripts.Add(id);
            foreach(var instruction in source!.Script.Instructions)
            {
                if(instruction.Opcode==3&&instruction.ArgumentCount==1&&instruction.Argument(0).Type==0)
                {var child=unchecked((int)instruction.Argument(0).RawValue);Require(child>0,"positive literal child identity");queue.Enqueue(child);}
                if(instruction.Opcode is not (0x236 or 0x20F))continue;
                Require(id==17527&&instruction.ByteOffset==0xF2C0&&instruction.Opcode==0x236&&instruction.ArgumentCount==4,"unassessed literal Party movie site");
                for(var i=0;i<4;i++)Require(instruction.Argument(i).Type==0,"literal Party movie operands");
                Require(instruction.Argument(1).RawValue==197&&instruction.Argument(2).RawValue==0&&instruction.Argument(3).RawValue==0,"nonloop source197 flags/delay contract");
                Require(source.Script.TryGetInstruction(0xF29C,out var create)&&create.Opcode==0x1F8&&create.ArgumentCount==4,"authored feedback destination creation");
                for(var i=0;i<4;i++)Require(create.Argument(i).Type==0,"literal feedback geometry");
                Require(create.Argument(0).RawValue==197&&create.Argument(1).RawValue==200&&create.Argument(2).RawValue==64&&create.Argument(3).RawValue==0,"authored 200x64 kind-zero destination");
                result.Sources.Add(new Sys4BattleMovieCatalog.Source(checked((int)instruction.Argument(0).RawValue),checked((int)create.Argument(1).RawValue),checked((int)create.Argument(2).RawValue)));
            }
        }
        Require(result.Sources.Count==1,"complete audited literal feedback cohort");result.Scripts.Sort();return result;
    }
}
}
