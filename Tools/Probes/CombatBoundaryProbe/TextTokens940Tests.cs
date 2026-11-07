using System.Text.Json;
using Kamidori.Scripting;

internal static class TextTokens940Tests
{
    private sealed record Result(uint[] Added,uint[] Known,string? Error);
    // Independent retained byte traversal: checks occur at their original positions.
    private static Result Original(byte[] bytes,HashSet<uint> initial,uint fail)
    {
        var known=new HashSet<uint>(initial);var added=new List<uint>();string? error=null;
        for(int at=0;at<bytes.Length&&bytes[at]!=0;at++)
        {
            uint code=bytes[at];
            if(code>=0x80&&!(code>=0xa0&&code<=0xdf))
            {
                if(at+1>=bytes.Length||bytes[at+1]==0){error="truncated";break;}
                code=(code<<8)|bytes[++at];if(known.Contains(code))continue;
                if(code==0x8140){error="blank";break;}
            }
            else
            {
                if(code==0x20||known.Contains(code))continue;
                if(code<0x20||code==0x7f){error="control";break;}
            }
            if(code==fail){error="query";break;}
            known.Add(code);added.Add(code);
        }
        return new Result(added.ToArray(),known.OrderBy(v=>v).ToArray(),error);
    }
    private static Result Prepared(byte[] bytes,HashSet<uint> initial,uint fail)
    {
        var parsed=new Sys4PreparedTextTokens940(bytes);var known=new HashSet<uint>(initial);var added=new List<uint>();string? error=null;
        var coverage=new Sys4ByteCoverage940();foreach(var code in known)if(code<=byte.MaxValue)coverage.Add((byte)code);
        if(parsed.ValidSingleByteOnly&&coverage.ContainsAll(parsed.Required))return new Result(Array.Empty<uint>(),known.OrderBy(v=>v).ToArray(),null);
        foreach(var token in parsed.Tokens)
        {
            if(token.Truncated){error="truncated";break;}
            if(known.Contains(token.Code))continue;
            if(token.Wide&&token.Code==0x8140){error="blank";break;}
            if(!token.Wide&&(token.Code<0x20||token.Code==0x7f)){error="control";break;}
            if(token.Code==fail){error="query";break;}
            known.Add(token.Code);added.Add(token.Code);
        }
        return new Result(added.ToArray(),known.OrderBy(v=>v).ToArray(),error);
    }
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException(why);}
        var cases=new List<byte[]>{Array.Empty<byte>(),new byte[]{0,65},new byte[]{32,32},new byte[]{65,66,65,66,0,67},new byte[]{65,0x81},new byte[]{65,0x81,0,66},new byte[]{65,0x81,0x40,66},new byte[]{65,1,65,66},new byte[]{0x80,1,0xa0,0xdf,0xff,2},new byte[]{65,0x7f,66}};
        for(int b=0;b<=byte.MaxValue;b++)cases.Add(new byte[]{65,(byte)b,66,65});
        var rng=new Random(940);for(int n=0;n<2000;n++){var bytes=new byte[rng.Next(1,100)];rng.NextBytes(bytes);cases.Add(bytes);}
        foreach(var bytes in cases)foreach(var initial in new[]{new HashSet<uint>(),new HashSet<uint>{65,1,0x8140,0x7f},new HashSet<uint>{65,66,67,0xa0,0xdf}})
        foreach(uint fail in new uint[]{uint.MaxValue,65,66,0x8001})
        {
            var expected=Original(bytes,initial,fail);var actual=Prepared(bytes,initial,fail);
            Check(expected.Error==actual.Error&&expected.Added.SequenceEqual(actual.Added)&&expected.Known.SequenceEqual(actual.Known),"ordered packet prefix/failure/control/wide/NUL equivalence");
        }
        var repeated=new Sys4PreparedTextTokens940(new byte[]{65,66,65,66,32,67,65});
        Check(repeated.ValidSingleByteOnly&&repeated.Tokens.Select(t=>t.Code).SequenceEqual(new uint[]{65,66,67}),"first-occurrence order only; space remains no-op");
        var subset=new Sys4ByteCoverage940();subset.Add(65);subset.Add(66);Check(!subset.ContainsAll(repeated.Required),"incomplete coverage cannot skip preparation");
        subset.Add(67);Check(subset.ContainsAll(repeated.Required),"only fully covered valid single-byte text can skip no-op lookups");
        for(int b=0;b<=byte.MaxValue;b++)
        {
            var needed=new Sys4ByteCoverage940();needed.Add((byte)b);var have=new Sys4ByteCoverage940();Check(!have.ContainsAll(needed),"unprepared byte never falsely covered");have.Add((byte)b);Check(have.ContainsAll(needed),"complete byte alphabet coverage");
        }
        Check(!new Sys4PreparedTextTokens940(new byte[]{65,0x81}).ValidSingleByteOnly&&!new Sys4PreparedTextTokens940(new byte[]{65,1}).ValidSingleByteOnly,"truncated/control sequences cannot bypass error checks");
        File.WriteAllText(Path.Combine(output,"text-tokens940.json"),JsonSerializer.Serialize(new{status="PASS940_ORDERED_PREPARATION_PREFIX_AND_COVERAGE",checks,cases=cases.Count,scope="Synthetic byte streams only, deterministic host Random940;independent old-byte traversal versus deduplicated tokens/coverage with preknown IDs and query failures. Not native/frame/loading/persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS940 original-byte versus ordered-token prefix/refusal/coverage: {checks} checks");
    }
}
