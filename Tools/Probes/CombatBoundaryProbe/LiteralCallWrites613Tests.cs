using System.Text.Json;
using Kamidori.Scripting;

internal static class LiteralCallWrites613Tests
{
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("LiteralWrites613: "+name);}
        var bytes=new byte[60];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);bytes[0x20]=0x1c;var header=Sys4Header.Parse(bytes);
        Sys4Instruction Write(uint global,uint resource,uint targetType=3,uint sourceType=0,uint opcode=0x55,int count=2)
        {var args=new[]{new Sys4Argument(targetType,global),new Sys4Argument(sourceType,resource)};return new Sys4Instruction(60,opcode,"owned literal metadata",args.Take(count).ToArray());}
        Sys4Script Script(params Sys4Instruction[] instructions)=>new(header,instructions,64);
        Sys4ResolvedScript Resolved(int id,Sys4Script script)=>new(id,"OWNED-"+id+".BIN",script);
        // Keep the original whole-instruction traversal as an independent
        // reference; no production helper/extraction is reused here.
        int[] Reference(Sys4ResolvedScript[] snapshot,uint b)=>snapshot.SelectMany(x=>x.Script.Instructions)
            .Where(x=>x.Opcode==0x55&&x.ArgumentCount==2&&x.Argument(0).Type==3&&x.Argument(0).RawValue>=b&&x.Argument(0).RawValue<unchecked(b+4096u)&&x.Argument(1).Type==0&&x.Argument(1).RawValue is >0 and <0x10000)
            .Select(x=>unchecked((int)x.Argument(1).RawValue)).ToArray();
        var index=new Sys4CanonicalLiteralCallWrites();
        void Compare(Sys4ResolvedScript[] snapshot,uint b,string name)
        {var pending=new Queue<int>();pending.Enqueue(-99);index.Append(snapshot,b,pending);Check(pending.SequenceEqual(new[]{-99}.Concat(Reference(snapshot,b))),name);}
        var edge=Script(Write(0x100,1),Write(0x10ff,65535),Write(0x1100,12),Write(0xff,13),Write(0x100,1),Write(0x100,0),Write(0x100,65536),Write(0x100,uint.MaxValue),Write(0x100,20,5),Write(0x100,21,3,3),Write(0x100,22,3,0,0x192),Write(0x100,23,3,0,0x55,1));
        var snapshot=new[]{Resolved(1,edge)};Compare(snapshot,0x100,"literal tags/ranges/exclusive endpoint and duplicates");
        var explicitQueue=new Queue<int>();index.Append(snapshot,0x100,explicitQueue);Check(explicitQueue.SequenceEqual(new[]{1,65535,1}),"fixed independent boundary result");
        var scanned=index.InstructionsIndexed;Compare(snapshot,0x100,"repeat query exact queue");Check(index.InstructionsIndexed==scanned&&index.ScriptsIndexed==1,"immutable script indexed once per owner");
        Compare(new[]{Resolved(2,edge),Resolved(3,edge)},0x100,"same script reference in two closure entries preserves duplicate script traversal");
        var added=Script(Write(0x101,9));Compare(new[]{snapshot[0],Resolved(4,added)},0x100,"newly discovered script visible to later current snapshot");
        var replaced=Script(Write(0x101,10));Compare(new[]{Resolved(1,replaced),Resolved(4,added)},0x100,"same ID different script reference cannot use stale facts");
        Compare(new[]{Resolved(4,added)},0x100,"removed script excluded despite cached facts");
        Compare(new[]{Resolved(4,added),Resolved(1,edge)},0x100,"current snapshot order respected");
        var extremes=Script(Write(uint.MaxValue,1),Write(uint.MaxValue-1,2),Write(0xffffefff,3),Write(0,4));
        foreach(var b in new[]{0u,1u,0xffffefffu,0xfffff000u,0xfffffff0u,uint.MaxValue})Compare(new[]{Resolved(5,extremes)},b,"unsigned endpoint/wrap literal query");
        var wrapQueue=new Queue<int>();index.Append(new[]{Resolved(5,extremes)},0xfffff000,wrapQueue);Check(wrapQueue.Count==0,"wrapped interval remains empty, no unsigned widening");
        // Deterministic owned metadata, unrelated to game/native RNG.
        uint seed=0x613;uint Next(){seed=unchecked(seed*1664525u+1013904223u);return seed;}
        var generated=new List<Sys4ResolvedScript>();
        for(var s=0;s<17;s++)
        {var ins=new List<Sys4Instruction>();for(var n=0;n<211;n++)ins.Add(Write(Next()%16384,Next()%70000,Next()%6,Next()%5,Next()%3==0?0x55u:0x192u));generated.Add(Resolved(100+s,Script(ins.ToArray())));}
        Compare(generated.ToArray(),0,"all generated script references admitted before subset queries");
        for(var n=0;n<128;n++)Compare(generated.Skip(n%5).Reverse().Take(3+n%12).ToArray(),Next()%16384,"differential generated current snapshots");
        Check(index.ScriptsIndexed==21&&index.Queries==144,"defined diagnostic script/query counts, not native coverage");
        File.WriteAllText(Path.Combine(output,"literal-call-writes613.json"),JsonSerializer.Serialize(new{status="PASS",checks,index.Queries,index.ScriptsIndexed,index.InstructionsIndexed,index.LiteralWritesIndexed,
            scope="Pure immutable-script literal index versus original whole-instruction predicate and fixed edge outputs; current snapshot additions/removals/references/order/duplicates/uint wrap. No source/VFS guard caching, VM execution/native opcode or live performance acceptance."}));
        Console.WriteLine($"PASS {checks} literal-write differential checks");
    }
}
