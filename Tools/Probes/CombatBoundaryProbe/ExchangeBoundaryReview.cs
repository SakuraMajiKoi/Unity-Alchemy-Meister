using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Vfs;

internal static class ExchangeBoundaryReview
{
    internal static void Scan(string root,IReadOnlyVfs vfs,string output)
    {
        foreach(var name in new[]{"BTL.BIN","CALCDMG.BIN","CALCILL.BIN","COMMITBTL.BIN","CALCBTPARAM.BIN","CALCSUPPORT.BIN"})
        {
            var bytes=vfs.ReadAllBytes(name);var instructions=MovieDurationTimelineReview.Scan(root,bytes);
            var rows=instructions.Select(i=>new{offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,raw=$"0x{a.RawValue:X}"})});
            File.WriteAllText(Path.Combine(output,name+".numeric.json"),JsonSerializer.Serialize(new{scope="numeric-only:no-text-content:no-execution",name,sha256=Convert.ToHexString(SHA256.HashData(bytes)),instructions=rows},new JsonSerializerOptions{WriteIndented=true}));
        }
        var randomProducers=new List<object>();
        foreach(var line in File.ReadLines(Path.Combine(root,"Tools","Artifacts","OpcodeCensus","Corpus","effective-sys4-scripts.csv")).Skip(1)) {
            var fields=line.Split(',').Select(f=>f.Trim('"')).ToArray();var bytes=File.ReadAllBytes(Path.Combine(root,fields[1]));var hash=Convert.ToHexString(SHA256.HashData(bytes));
            if(hash!=fields[3])throw new InvalidDataException("Exchange corpus changed: "+fields[0]);
            var rows=MovieDurationTimelineReview.Scan(root,bytes);
            foreach(var selected in rows.Select((i,n)=>(i,n)).Where(x=>x.i.Arguments.Any(a=>a.Type==3&&a.RawValue==0x4F9DC)))
                randomProducers.Add(new{script=fields[0],hash,offset=$"0x{selected.i.ByteOffset:X}",context=rows.Skip(Math.Max(0,selected.n-3)).Take(8).Select(i=>new{offset=$"0x{i.ByteOffset:X}",opcode=$"0x{i.Opcode:X}",args=i.Arguments.Select(a=>new{a.Type,raw=$"0x{a.RawValue:X}"})})});
        }
        File.WriteAllText(Path.Combine(output,"random-table-candidates.json"),JsonSerializer.Serialize(randomProducers,new JsonSerializerOptions{WriteIndented=true}));
        File.WriteAllText(Path.Combine(output,"result.txt"),"PASS: six original exchange script numeric inventories; no text/image/audio decode or state mutation.");
    }
}
