#nullable enable
using System.Collections.Generic;

namespace Kamidori.Scripting
{
internal sealed class Sys4PreparedTextInput940
{
    internal readonly byte[] Bytes;
    private Sys4PreparedTextTokens940? parsed;
    internal Sys4PreparedTextInput940(byte[] bytes){Bytes=bytes;}
    internal Sys4PreparedTextTokens940 Parsed=>parsed??=new Sys4PreparedTextTokens940(Bytes);
}
// Preparation index only. It never supplies a packet or a native default.
internal struct Sys4ByteCoverage940
{
    private ulong a,b,c,d;
    internal void Add(byte value)
    {
        const int Bits=sizeof(ulong)*8;var bit=1UL<<(value&(Bits-1));
        switch(value/Bits){case 0:a|=bit;break;case 1:b|=bit;break;case 2:c|=bit;break;default:d|=bit;break;}
    }
    internal bool ContainsAll(Sys4ByteCoverage940 needed)=>(a&needed.a)==needed.a&&(b&needed.b)==needed.b&&(c&needed.c)==needed.c&&(d&needed.d)==needed.d;
}
internal sealed class Sys4PreparedTextTokens940
{
    internal readonly struct Token
    {
        internal readonly uint Code;
        internal readonly bool Wide,Truncated;
        internal Token(uint code,bool wide,bool truncated=false){Code=code;Wide=wide;Truncated=truncated;}
    }
    internal readonly Token[] Tokens;
    internal readonly bool ValidSingleByteOnly;
    internal readonly Sys4ByteCoverage940 Required;
    // Exact existing ADV lead predicate, including its admitted/nonadmitted bytes.
    internal static bool Lead(byte b)=>b>=0x80&&!(b>=0xa0&&b<=0xdf);
    internal Sys4PreparedTextTokens940(byte[] bytes)
    {
        var tokens=new List<Token>();var seen=new HashSet<uint>();var mask=new Sys4ByteCoverage940();bool simple=true;
        for(int at=0;at<bytes.Length&&bytes[at]!=0;at++)
        {
            var ch=bytes[at];
            if(Lead(ch))
            {
                simple=false;
                if(at+1>=bytes.Length||bytes[at+1]==0){tokens.Add(new Token(0,true,true));break;}
                uint code=(uint)(ch<<8|bytes[++at]);if(seen.Add(code))tokens.Add(new Token(code,true));
            }
            else if(ch!=0x20)
            {
                if(ch<0x20||ch==0x7f)simple=false;
                if(seen.Add(ch)){tokens.Add(new Token(ch,false));mask.Add(ch);}
            }
        }
        Tokens=tokens.ToArray();Required=mask;ValidSingleByteOnly=simple;
    }
}
}
