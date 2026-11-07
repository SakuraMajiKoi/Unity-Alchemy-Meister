using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class Title688Audit
{
    internal static void Run(string root,string output,bool current=false)
    {
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var entry=vfs.Resolve("TITLE.BIN");var bytes=entry.ReadAllBytes();
        var readable=Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/TITLE.bin");
        File.WriteAllText(Path.Combine(output,"identity.json"),JsonSerializer.Serialize(new{source=entry.SourcePath,kind=entry.SourceKind.ToString(),offset=entry.Offset,sha256=Convert.ToHexString(SHA256.HashData(bytes)),readableSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(readable)))}));
        if(!current&&!SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))))throw new Exception("TITLE effective/Readable identity mismatch");
        if(current&&Convert.ToHexString(SHA256.HashData(bytes))!="D50D2A6B0DE63F53AE350A41494009E1E0AD0DAFB2CD39121A7F7F459546C899")throw new Exception("Reviewed current TITLE identity changed");
        var script=Sys4ScriptParser.Parse(bytes);
        string Shape(Sys4Instruction i)=>i.ByteOffset+":"+i.Opcode+":"+string.Join(",",i.Arguments.Select(a=>a.Type+":"+(a.Type==2?0:a.RawValue)));
        var refScript=Sys4ScriptParser.Parse(File.ReadAllBytes(readable));
        var numericMatch=script.Instructions.Select(Shape).SequenceEqual(refScript.Instructions.Select(Shape));
        File.WriteAllText(Path.Combine(output,"title-numeric.json"),JsonSerializer.Serialize(new{
            sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),
            source=entry.SourcePath,
            readableBytesMatch=SHA256.HashData(bytes).SequenceEqual(SHA256.HashData(File.ReadAllBytes(readable))),
            numericShapeMatchesReadable=numericMatch,
            currentInstructionCount=script.Instructions.Count,readableInstructionCount=refScript.Instructions.Count,
            literalCallCatalog=script.Instructions.Where(i=>i.Opcode==3&&i.Argument(0).Type==0).Select(i=>{
                var id=unchecked((int)i.Argument(0).RawValue);var name=((IReadOnlyVfsResourceCatalog)vfs).GetNumericLogicalId(id);
                return new{id,logicalId=name.StartsWith("SC",StringComparison.OrdinalIgnoreCase)?"scenario-id-only":name,notRead=true};
            }),
            calls=script.Instructions.Where(i=>i.Opcode==3).Select(i=>new{at=i.ByteOffset,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),
            instructions=script.Instructions.Select(i=>new{at=i.ByteOffset,op=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.Type==2?0:a.RawValue})}),
            scope="Direct parsed effective TITLE numeric control flow only; hash-pinned current bytes, not a full Readable identity match. All string operands redacted; no child/media resolution, playback/save IO or native/runtime parity claim"
        }));
        Console.WriteLine("Title688 direct numeric analysis complete; numeric shape matches Readable="+numericMatch);
    }
}
