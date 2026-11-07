using System.Text.Json;
using Kamidori.Scripting;
// 669: export the port's authoritative SYS4 opcode arity/label table (Sys4StartupOpcodeCatalog) for the Python map generator's emitter.
// Opcodes 1..0x2FF are probed; absent ones are omitted. The generator's round-trip test proves the table against every corpus script.
internal static class OpcodeCatalog669
{
    internal static void Run(string output)
    {
        var rows=new SortedDictionary<string,object>();
        for(uint op=1;op<0x300;op++)if(Sys4StartupOpcodeCatalog.TryGet(op,out var d))rows[op.ToString("X3")]=new{arity=d.ArgumentCount,label=d.Label};
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"sys4-opcode-catalog.json"),JsonSerializer.Serialize(new{source="Ported Game/Assets/Scripts/Sys4ScriptParser.cs Sys4StartupOpcodeCatalog",count=rows.Count,opcodes=rows},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("opcodes "+rows.Count);
    }
}
