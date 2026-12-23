#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Scripting
{
// Every separately owned input of the two shared files that a native save rewrites.
internal enum Sys4NativeSharedField952
{
    Origin,CatalogLayout,CatalogFlags,CatalogKey,Integers,Strings,HeaderFormatTag,HeaderIdentity,HeaderLocalTime,HeaderPlaySeconds,
    ContainerDraws,ReadTextFlags,Framing
}
// Names a field and a count, index or offset. Never holds saved text or IDs.
internal sealed class Sys4NativeSharedRefusal952:InvalidOperationException
{
    internal readonly Sys4NativeSharedField952 Field;
    internal Sys4NativeSharedRefusal952(Sys4NativeSharedField952 field,string reason):base("Native shared file refused; "+field+": "+reason){Field=field;}
    internal static void Require(bool ok,Sys4NativeSharedField952 field,string reason){if(!ok)throw new Sys4NativeSharedRefusal952(field,reason);}
}

// The catalog blocks hold flag^e mod p*q. The file carries the modulus and the
// reading exponent (XOR 87912345), so reader40CBB0 needs no other key and every
// valid key gives it the same flags. Constructor44DBE0 makes the key once per
// process: srand(timeGetTime()), two different primes of 8000..FFFF, and an
// exponent pair that must return B0B0 for B0B0.
internal sealed class Sys4NativeCatalogKey952
{
    internal const uint StoredXor=0x87912345;
    internal readonly uint Modulus,ReadExponent;private readonly uint writeExponent;
    internal Sys4NativeCatalogKey952(uint p,uint q,uint readExponent)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.CatalogKey;
        // Corpus keys use two16-bit primes with the top bit set.
        Sys4NativeSharedRefusal952.Require(p!=q&&p>=0x8000&&p<=0xffff&&q>=0x8000&&q<=0xffff&&SmallestFactor(p)==p&&SmallestFactor(q)==q,F,"needs two different 16-bit primes with the top bit set");
        long phi=(long)(p-1)*(q-1),a=readExponent%phi,b=phi,x=1,y=0;
        while(b!=0){long k=a/b,t=a-k*b;a=b;b=t;t=x-k*y;x=y;y=t;}
        Sys4NativeSharedRefusal952.Require(readExponent>1&&a==1,F,"exponent has no inverse");
        Modulus=p*q;ReadExponent=readExponent;writeExponent=(uint)(x<0?x+phi:x);
    }
    // One key per process, from a clock observation. How 478600/478530 map their
    // rand values to primes and exponents has no listing; no reader can see it.
    internal static Sys4NativeCatalogKey952 Generate(uint seed)
    {
        uint Next(uint limit){seed=unchecked(seed*0x343FD+0x269EC3);return (seed>>16&0x7fff)%limit;}
        uint Prime(){uint n=0x8001+Next(0x4000)*2;while(SmallestFactor(n)!=n)n=n>=0xffff?0x8001:n+2;return n;}
        for(int attempt=0;attempt<1000;attempt++)
        {
            uint p=Prime(),q=Prime(),e=Next(0x4000)*2+3;if(p==q)continue;
            uint a=(p-1)%e,b=(q-1)%e;if(Gcd(e,a)!=1||Gcd(e,b)!=1)continue;
            var key=new Sys4NativeCatalogKey952(p,q,e);
            if((key.Read(key.Write(0xb0b0))&0xffff)==0xb0b0)return key;
        }
        throw new InvalidOperationException("No catalog key was found.");
    }
    private static uint Gcd(uint a,uint b){while(b!=0){uint t=a%b;a=b;b=t;}return a;}
    internal static Sys4NativeCatalogKey952 FromStored(uint storedExponent,uint modulus)
    {uint p=modulus<2?0:SmallestFactor(modulus);return new Sys4NativeCatalogKey952(p,p==0?0:modulus/p,storedExponent^StoredXor);}
    internal uint Write(uint flag)
    {Sys4NativeSharedRefusal952.Require(flag<Modulus,Sys4NativeSharedField952.CatalogFlags,"a flag does not fit the key modulus");return Sys4NativeCatalogProgress710.Power(flag,writeExponent,Modulus);}
    internal uint Read(uint stored)=>Sys4NativeCatalogProgress710.Power(stored,ReadExponent,Modulus);
    private static uint SmallestFactor(uint n){for(uint k=2;(ulong)k*k<=n;k++)if(n%k==0)return k;return n;}
}

// Decoded catalog flags. Base index is the resource ID; the extended block
// concatenates the append catalogs, Selectors[n] entries for append n. A zero
// flag is stored as zero and leaves the reader's catalog entry untouched.
internal sealed class Sys4NativeSharedCatalog952
{
    private readonly uint[] flags,extended,selectors;
    internal ReadOnlySpan<uint> Base=>flags;internal ReadOnlySpan<uint> Extended=>extended;internal ReadOnlySpan<uint> Selectors=>selectors;
    internal Sys4NativeSharedCatalog952(ReadOnlySpan<uint> baseFlags,ReadOnlySpan<uint> extendedFlags,ReadOnlySpan<uint> selectors)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.CatalogLayout;
        Sys4NativeSharedRefusal952.Require(selectors.Length==0x100,F,"needs 256 append lengths");
        ulong sum=0;foreach(uint n in selectors)sum+=n;
        Sys4NativeSharedRefusal952.Require(sum==(ulong)extendedFlags.Length,F,"append lengths do not cover the extended flags");
        flags=baseFlags.ToArray();extended=extendedFlags.ToArray();this.selectors=selectors.ToArray();
    }
}

// Complete typed content of shared SAVE.DAT: writer4312B0, reader431880.
// Integer and string order is the slot order of native's hash tables. 431880
// inserts one key at a time and refuses nothing by position, and1A3/1AA look up
// by key, so the order carries no state. A file keeps its order; live content
// is sorted by the same hash, a documented divergence (native's table size and
// insertion history are unknown). Ascending addresses would make the search tree
// of the compressor degenerate: 4.5s instead of0.5s.
internal sealed class Sys4NativeSharedPacket952
{
    private readonly KeyValuePair<uint,int>[] integers;private readonly KeyValuePair<uint,byte[]>[] strings;private readonly bool sort;
    internal readonly Sys4NativeSharedCatalog952 Catalog;internal readonly Sys4NativeCatalogKey952 Key;
    // Two bytes after each9-character key in its12-byte field: native stack
    // residue, never read. The four genuine files hold0057; live content uses0.
    internal readonly ushort KeyResidue;
    internal int IntegerCount=>integers.Length;internal int StringCount=>strings.Length;
    private Sys4NativeSharedPacket952(Sys4NativeSharedCatalog952 catalog,Sys4NativeCatalogKey952 key,KeyValuePair<uint,int>[] integers,KeyValuePair<uint,byte[]>[] strings,ushort residue,bool sort)
    {Catalog=catalog;Key=key;this.integers=integers;this.strings=strings;KeyResidue=residue;this.sort=sort;}
    // Takes ownership of both arrays: the caller hands over fresh copies.
    internal static Sys4NativeSharedPacket952 FromLive(Sys4NativeSharedCatalog952 catalog,Sys4NativeCatalogKey952 key,KeyValuePair<uint,int>[] integers,KeyValuePair<uint,byte[]>[] strings)=>
        new Sys4NativeSharedPacket952(catalog??throw new ArgumentNullException(nameof(catalog)),key??throw new ArgumentNullException(nameof(key)),integers,strings,0,true);

    internal static Sys4NativeSharedPacket952 FromDocument(Sys4NativeSaveContainer710.Document document,ReadOnlySpan<byte> gameId)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.Framing;
        void Require(bool ok,Sys4NativeSharedField952 field,string reason)=>Sys4NativeSharedRefusal952.Require(ok,field,reason);
        Require(document.Trailer.Length==0,F,"bytes follow the container");
        var raw=Sys4NativeShared710.Read(document,gameId);var maps=Sys4NativeSharedVariables710.Read(raw); //Checks every key form.
        var integers=new KeyValuePair<uint,int>[raw.Integers.Length];var strings=new KeyValuePair<uint,byte[]>[raw.Strings.Length];
        int n=0;foreach(var pair in maps.Integers)integers[n++]=pair;
        // Take the order from the file, not from dictionary enumeration.
        for(n=0;n<integers.Length;n++){uint a=Address(raw.Integers[n].Key.Span);integers[n]=new KeyValuePair<uint,int>(a,maps.Integers[a]);}
        for(n=0;n<strings.Length;n++){uint a=Address(raw.Strings[n].Key.Span);strings[n]=new KeyValuePair<uint,byte[]>(a,maps.Strings[a].ToArray());}
        var p=document.Payload.Span;int at=4+raw.Catalog.Length+4;ushort residue=0;
        for(n=0;n<integers.Length;n++)
        {ushort r=(ushort)(p[at+n*16+10]|p[at+n*16+11]<<8);if(n==0)residue=r;Require(r==residue,F,"key residue differs between entries");}
        at+=integers.Length*16;int text=0;foreach(var s in strings)text+=11+s.Value.Length;
        Require(Sys4NativeSaveContainer710.U(p,at+4)==(uint)(text/4+1),F,"string block length differs from the native rule");
        foreach(byte b in p.Slice(at+8+text,(text/4+1)*4-text))Require(b==0,F,"string block slack is not zero");
        Require(raw.Tail.Length==TailBytes,F,"allocation tail length differs");foreach(byte b in raw.Tail.Span)Require(b==0,F,"allocation tail is not zero");
        Sys4NativeCatalogKey952? key=null;
        uint[] Decode(ReadOnlySpan<byte> block)
        {
            Require(block.Length>=8,Sys4NativeSharedField952.CatalogLayout,"catalog block has no key words");
            uint exponent=Sys4NativeSaveContainer710.U(block,0),modulus=Sys4NativeSaveContainer710.U(block,4);
            if(key==null)key=Sys4NativeCatalogKey952.FromStored(exponent,modulus);
            // Both blocks of all genuine files use one key; two keys are unreviewed.
            Require((exponent^Sys4NativeCatalogKey952.StoredXor)==key.ReadExponent&&modulus==key.Modulus,Sys4NativeSharedField952.CatalogKey,"the two catalog blocks use different keys");
            var result=new uint[block.Length/4-2];
            for(int k=0;k<result.Length;k++)
            {
                uint stored=Sys4NativeSaveContainer710.U(block,(k+2)*4);if(stored==0)continue;
                Require(stored<modulus,Sys4NativeSharedField952.CatalogFlags,"a stored value exceeds the modulus");
                result[k]=key.Read(stored);
            }
            return result;
        }
        var baseFlags=Decode(raw.Catalog.Span);var extended=Decode(raw.Extended.Span);var selectors=new uint[0x100];
        for(n=0;n<selectors.Length;n++)selectors[n]=Sys4NativeSaveContainer710.U(raw.Selectors.Span,n*4);
        return new Sys4NativeSharedPacket952(new Sys4NativeSharedCatalog952(baseFlags,extended,selectors),key!,integers,strings,residue,false);
    }
    private const int TailBytes=36; //4312F7..43132E allocates nine DWORDs from the terminator on; eight are never written.
    private static uint Address(ReadOnlySpan<byte> key)
    {uint a=0;for(int n=1;n<9;n++)a=a<<4|(uint)(key[n]<=0x39?key[n]-0x30:key[n]-0x61+10);return a;}
    private static void WriteKey(Span<byte> target,byte tag,uint address)
    {target[0]=tag;for(int n=8;n>0;n--,address>>=4){uint d=address&15;target[n]=(byte)(d<10?0x30+d:0x61+d-10);}}

    //46F570 hash of the key text (h*33+character), reduced to a range above any
    // reviewed count; the address breaks ties.
    private static ulong Order(uint address,byte tag)
    {
        uint h=tag;for(int shift=28;shift>=0;shift-=4){uint d=address>>shift&15;h=unchecked(h*33+(d<10?0x30+d:0x61+d-10));}
        return (ulong)(h&0x3ffff)<<32|address;
    }
    private static KeyValuePair<uint,T>[] Sorted<T>(KeyValuePair<uint,T>[] values,byte tag)
    {
        var result=(KeyValuePair<uint,T>[])values.Clone();var order=new ulong[result.Length];for(int n=0;n<order.Length;n++)order[n]=Order(result[n].Key,tag);
        Array.Sort(order,result);return result;
    }
    // Pure and repeatable; meant for the save worker (about125,000 entries).
    internal byte[] EncodePayload()
    {
        var ints=integers;var texts=strings;
        if(sort)
        {
            ints=Sorted(ints,3);
            texts=Sorted(texts,5);
            for(int n=1;n<ints.Length;n++)Sys4NativeSharedRefusal952.Require(ints[n].Key!=ints[n-1].Key,Sys4NativeSharedField952.Integers,"duplicate address");
            for(int n=1;n<texts.Length;n++)Sys4NativeSharedRefusal952.Require(texts[n].Key!=texts[n-1].Key,Sys4NativeSharedField952.Strings,"duplicate address");
        }
        long text=0;
        foreach(var s in texts)
        {
            Sys4NativeSharedRefusal952.Require(Array.IndexOf(s.Value,(byte)0)<0,Sys4NativeSharedField952.Strings,"a value contains a terminator");text+=11+s.Value.Length;
        }
        long words=1L+2+Catalog.Base.Length+1+4L*ints.Length+2+text/4+1+0x100+1+2+Catalog.Extended.Length+TailBytes/4;
        Sys4NativeSharedRefusal952.Require(words*4<=int.MaxValue-8,Sys4NativeSharedField952.Framing,"payload is too large");
        var p=new byte[(int)words*4];int at=0;
        void W(uint value){Sys4NativeSaveEncoder947.W(p,at,value);at+=4;}
        void Block(ReadOnlySpan<uint> values)
        {
            W((uint)values.Length+2);W(Key.ReadExponent^Sys4NativeCatalogKey952.StoredXor);W(Key.Modulus);
            foreach(uint flag in values)W(flag==0?0:Key.Write(flag));
        }
        Block(Catalog.Base);W((uint)ints.Length);
        foreach(var pair in ints)
        {
            WriteKey(p.AsSpan(at),3,pair.Key);p[at+10]=(byte)KeyResidue;p[at+11]=(byte)(KeyResidue>>8);at+=12;W(unchecked((uint)pair.Value));
        }
        W((uint)texts.Length);W((uint)(text/4+1));int end=at+((int)text/4+1)*4;
        foreach(var pair in texts){WriteKey(p.AsSpan(at),5,pair.Key);at+=10;pair.Value.CopyTo(p,at);at+=pair.Value.Length+1;}
        at=end;foreach(uint n in Catalog.Selectors)W(n);Block(Catalog.Extended);
        return p;
    }
    internal byte[] Encode(Sys4NativeSaveHeader947 header,Sys4NativeSaveEncoder947.Keys keys)=>
        Sys4NativeSaveEncoder947.EncodeContainer(EncodePayload(),header,keys,default);
    // Names what a newer file would drop from an older one. Native never removes
    // a key, a catalog flag or a read mark in the reviewed writers.
    internal static void RequireKeeps(Sys4NativeSharedPacket952 older,Sys4NativeSharedPacket952 newer)
    {
        var have=new HashSet<uint>();foreach(var x in newer.integers)have.Add(x.Key);int lost=0;foreach(var x in older.integers)if(!have.Contains(x.Key))lost++;
        Sys4NativeSharedRefusal952.Require(lost==0,Sys4NativeSharedField952.Integers,"would drop "+lost+" stored entries");
        have.Clear();foreach(var x in newer.strings)have.Add(x.Key);foreach(var x in older.strings)if(!have.Contains(x.Key))lost++;
        Sys4NativeSharedRefusal952.Require(lost==0,Sys4NativeSharedField952.Strings,"would drop "+lost+" stored entries");
        Sys4NativeSharedRefusal952.Require(older.Catalog.Base.Length==newer.Catalog.Base.Length&&(older.Catalog.Extended.Length==0||older.Catalog.Selectors.SequenceEqual(newer.Catalog.Selectors)),Sys4NativeSharedField952.CatalogLayout,"differs from the stored catalog layout");
        for(int n=0;n<older.Catalog.Base.Length;n++)if(older.Catalog.Base[n]!=0&&newer.Catalog.Base[n]==0)lost++;
        for(int n=0;n<older.Catalog.Extended.Length;n++)if(older.Catalog.Extended[n]!=0&&newer.Catalog.Extended[n]==0)lost++;
        Sys4NativeSharedRefusal952.Require(lost==0,Sys4NativeSharedField952.CatalogFlags,"would drop "+lost+" stored flags");
    }
}

// Complete typed content of RT.DAT: writer46E700, reader46F880. No compression,
// checksum, random draw or time. Record order is again a hash-table slot order.
internal sealed class Sys4NativeReadTextPacket952
{
    internal readonly struct Record
    {
        internal readonly uint ScriptId;internal readonly uint[] Flags;
        // Native heap address of the writer's array. 46FA1E overwrites it before use.
        internal readonly uint StalePointer;
        internal Record(uint script,uint[] flags,uint pointer){ScriptId=script;Flags=flags;StalePointer=pointer;}
    }
    private readonly Record[] records;private readonly bool sort;
    internal int Count=>records.Length;
    // Port addition. RT.DAT has no checksum, so native cannot see a changed mark.
    // A live file stores this value in the pointer word, which every reader
    // ignores. The odd multiplier makes any change of one word visible.
    private static uint Check(Record r)
    {uint h=(0x811c9dc5^r.ScriptId)*0x01000193;h=(h^(uint)r.Flags.Length)*0x01000193;foreach(uint flag in r.Flags)h=(h^flag)*0x01000193;return h;}
    // Null: no statement, as for every file written by the original game. A file
    // is ours when two records match (one, below four records); then all must.
    internal bool? Intact
    {
        get{int good=0;foreach(var r in records)if(r.StalePointer==Check(r))good++;return good<(records.Length<4?1:2)?(bool?)null:good==records.Length;}
    }
    private Sys4NativeReadTextPacket952(Record[] records,bool sort){this.records=records;this.sort=sort;}
    internal static Sys4NativeReadTextPacket952 FromLive(Record[] records)=>new Sys4NativeReadTextPacket952(records,true);
    internal static Sys4NativeReadTextPacket952 FromFile(ReadOnlySpan<byte> file,ReadOnlySpan<byte> gameId)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.Framing;
        var raw=Sys4NativeReadTextFile710.Read(file,gameId);
        Sys4NativeSharedRefusal952.Require(raw.Trailer.Length==0,F,"bytes follow the read-text flags");
        int end=8;while(file[end]!=0)end++;for(;end<0x108;end++)Sys4NativeSharedRefusal952.Require(file[end]==0,F,"identity padding is not zero");
        var records=new Record[raw.Records.Length];
        for(int n=0;n<records.Length;n++)
        {
            var flags=new uint[raw.Records[n].Count];for(int k=0;k<flags.Length;k++)flags[k]=raw.Records[n].Flag(k);
            records[n]=new Record(raw.Records[n].ScriptId,flags,Sys4NativeSaveContainer710.U(file,0x114+n*12+8));
        }
        return new Sys4NativeReadTextPacket952(records,false);
    }
    internal byte[] Encode(uint formatTag,ReadOnlySpan<byte> gameIdentity)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.ReadTextFlags;
        int stop=gameIdentity.IndexOf((byte)0);if(stop>=0)gameIdentity=gameIdentity.Slice(0,stop);
        Sys4NativeSharedRefusal952.Require(gameIdentity.Length>0&&gameIdentity.Length<0x100,Sys4NativeSharedField952.HeaderIdentity,"is empty or fills its field");
        var rows=records;
        if(sort)
        {
            rows=(Record[])rows.Clone();Array.Sort(rows,(a,b)=>a.ScriptId.CompareTo(b.ScriptId));
            for(int n=1;n<rows.Length;n++)Sys4NativeSharedRefusal952.Require(rows[n].ScriptId!=rows[n-1].ScriptId,F,"duplicate script");
        }
        long bytes=0x114+12L*rows.Length;foreach(var r in rows)bytes+=4L*r.Flags.Length;
        Sys4NativeSharedRefusal952.Require(bytes<=int.MaxValue,Sys4NativeSharedField952.Framing,"file is too large");
        var file=new byte[(int)bytes];
        Sys4NativeSaveEncoder947.W(file,0,0x54523353);Sys4NativeSaveEncoder947.W(file,4,formatTag);gameIdentity.CopyTo(file.AsSpan(8));
        Sys4NativeSaveEncoder947.W(file,0x108,1);Sys4NativeSaveEncoder947.W(file,0x110,(uint)rows.Length); //40CA70: type1, subtype0.
        int row=0x114,at=row+rows.Length*12;
        foreach(var r in rows)
        {
            Sys4NativeSaveEncoder947.W(file,row,r.ScriptId);Sys4NativeSaveEncoder947.W(file,row+4,(uint)r.Flags.Length);Sys4NativeSaveEncoder947.W(file,row+8,sort?Check(r):r.StalePointer);row+=12;
            // 46F750 zero-fills an array and stores only1.
            foreach(uint flag in r.Flags){Sys4NativeSharedRefusal952.Require(flag<=1,F,"a mark is neither 0 nor 1");Sys4NativeSaveEncoder947.W(file,at,flag);at+=4;}
        }
        return file;
    }
    internal static void RequireKeeps(Sys4NativeReadTextPacket952 older,Sys4NativeReadTextPacket952 newer)
    {
        var have=new Dictionary<uint,uint[]>();foreach(var r in newer.records)have.Add(r.ScriptId,r.Flags);long lost=0;
        foreach(var r in older.records)
        {
            have.TryGetValue(r.ScriptId,out var now);
            for(int n=0;n<r.Flags.Length;n++)if(r.Flags[n]!=0&&(now==null||n>=now.Length||now[n]==0))lost++;
        }
        Sys4NativeSharedRefusal952.Require(lost==0,Sys4NativeSharedField952.ReadTextFlags,"would drop "+lost+" read marks");
    }
}
}
