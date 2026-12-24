#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;
// 963: the faster parts of saving give the bytes and the refusals of the plain
// ones. Synthetic bytes, and the five numbered and the shared payload of the
// read-only import snapshot. Counts and offsets only.
internal static class SaveCosts963Tests
{
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok)failures.Add(why);}
    private static (uint Msb,uint Lsb) Plain(ReadOnlySpan<byte> bytes) //Bit by bit, without any table.
    {
        uint a=uint.MaxValue,b=uint.MaxValue;
        foreach(byte v in bytes){a^=(uint)v<<24;b^=v;for(int n=0;n<8;n++){a=(a&0x80000000)!=0?(a<<1)^0x04c11db7:a<<1;b=(b&1)!=0?(b>>1)^0xedb88320:b>>1;}}
        return (~a,~b);
    }
    private static void Matcher(string root)
    {
        var random=new Random(963);
        void Same(byte[] source,string name)
        {
            var packed=Sys4NativeSaveEncoder947.Compress(source);Check(packed.AsSpan().SequenceEqual(NativeSavePlainLzss947.Compress(source)),"compressed bytes: "+name);
            if(source.Length>0)Check(Sys4NativeSaveContainer710.Expand(packed,source.Length).AsSpan().SequenceEqual(source),"expanded bytes: "+name);
        }
        for(int length=0;length<=40;length++)foreach(int kinds in new[]{1,2,256}){var b=new byte[length];for(int n=0;n<length;n++)b[n]=(byte)random.Next(kinds);Same(b,"length "+length+" kinds "+kinds);}
        // Few symbols, periods around every word boundary of the key, high bytes, long runs with breaks, ring wrap.
        foreach(int kinds in new[]{2,3,5,17,256})for(int n=0;n<4;n++){var b=new byte[random.Next(3000,30000)];for(int k=0;k<b.Length;k++)b[k]=(byte)(random.Next(kinds)*(n%2==0?1:255/Math.Max(1,kinds-1)));Same(b,"kinds "+kinds+" n "+n);}
        foreach(int period in new[]{1,2,7,8,9,15,16,17,18,19,4095,4096,4097}){var b=new byte[14000];for(int k=0;k<b.Length;k++)b[k]=k<period?(byte)random.Next(256):b[k-period];for(int k=0;k<20;k++)b[random.Next(b.Length)]^=0x80;Same(b,"period "+period);}
        for(int n=0;n<12;n++)
        {
            // Rows that share their first 7, 8, 15, 16 or 17 bytes; runs of one byte of many lengths.
            int same=new[]{7,8,15,16,17,3}[n%6];var row=new byte[24];random.NextBytes(row);var b=new List<byte>();
            while(b.Count<20000){b.AddRange(row.Take(same));for(int k=random.Next(1,4);k>0;k--)b.Add((byte)random.Next(256));if(random.Next(9)==0)b.AddRange(Enumerable.Repeat((byte)random.Next(2),random.Next(1,60)));}
            Same(b.ToArray(),"rows "+same+" n "+n);
        }
        // Ascending keys: the shape that makes this tree deep.
        var rising=new byte[16*3000];for(int n=0;n<3000;n++)System.Text.Encoding.ASCII.GetBytes((0x3000000+n).ToString("x8")).CopyTo(rising,n*16);Same(rising,"ascending keys");
        // 964: the choice among equally long matches. Few keys that come back after
        // they left the ring, so nodes with neighbours on both sides are removed; and
        // runs around the ring length, broken at every distance from a step of 18.
        for(int n=0;n<30;n++)
        {
            var words=Enumerable.Range(0,3+n).Select(_=>{var x=new byte[random.Next(1,24)];for(int k=0;k<x.Length;k++)x[k]=(byte)random.Next(2+n%5);return x;}).ToArray();
            var b=new List<byte>();while(b.Count<16000)b.AddRange(words[random.Next(words.Length)]);Same(b.ToArray(),"words "+n);
        }
        for(int n=0;n<40;n++)
        {
            var b=new List<byte>();foreach(int length in new[]{n,4070+n,random.Next(1,60),4096+18*2+n,random.Next(1,9000)}){b.AddRange(Enumerable.Repeat((byte)random.Next(3),length));b.Add((byte)random.Next(256));}
            Same(b.ToArray(),"run lengths "+n);b.AddRange(new byte[n]);Same(b.ToArray(),"run at the end "+n);
        }
        string folder=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE");
        foreach(string name in new[]{"SAVE05.DAT","SAVE106.DAT","SAVE.DAT"})
        {
            var file=File.ReadAllBytes(Path.Combine(folder,name));var payload=Sys4NativeSaveContainer710.Read(file,64*1024*1024).Payload.ToArray();
            var expanded=new byte[payload.Length+8];payload.CopyTo(expanded,8);Same(expanded,name);
            // The packed form made ahead gives the same container as the one step.
            var header=new Sys4NativeSaveHeader947(0x46333334,file.AsSpan(8,0x100),new ushort[]{2026,12,3,23,1,2,3,4},9);var keys=new Sys4NativeSaveEncoder947.Keys(0x12345678,0x4321);
            Check(Sys4NativeSaveEncoder947.EncodeContainer(payload,header,keys,new byte[]{1,2,3}).AsSpan().SequenceEqual(Sys4NativeSaveEncoder947.EncodeContainer(payload,header,keys,new byte[]{1,2,3},Sys4NativeSaveEncoder947.Pack963(payload))),"container with a payload packed ahead: "+name);
        }
    }
    private static void Checksums()
    {
        var random=new Random(5);var bytes=new byte[5000];random.NextBytes(bytes);
        for(int length=0;length<70;length++)for(int at=0;at<5;at++){Sys4NativeSaveContainer710.Checksums963(bytes.AsSpan(at,length),out uint a,out uint b);Check((a,b)==Plain(bytes.AsSpan(at,length)),"checksums at "+at+" length "+length);}
        {Sys4NativeSaveContainer710.Checksums963(bytes,out uint a,out uint b);Check((a,b)==Plain(bytes),"checksums of 5000 bytes");}
    }
    // The shared reader still refuses exactly the repeated keys.
    private static void Keys()
    {
        var identity=new byte[0x100];identity[0]=(byte)'K';
        string Read(string[] integers,string[] strings)
        {
            var p=new List<byte>();void W(uint v)=>p.AddRange(BitConverter.GetBytes(v));W(0);W((uint)integers.Length);
            foreach(string k in integers){var key=new byte[12];System.Text.Encoding.Latin1.GetBytes(k).CopyTo(key,0);p.AddRange(key);W(7);}
            var text=new List<byte>();foreach(string k in strings){text.AddRange(System.Text.Encoding.Latin1.GetBytes(k));text.Add(0);text.Add((byte)'v');text.Add(0);}
            while(text.Count%4!=0||text.Count==0)text.Add(0);W((uint)strings.Length);W((uint)text.Count/4);p.AddRange(text);p.AddRange(new byte[0x400]);W(0);p.AddRange(new byte[36]);
            var header=new byte[0x124];identity.CopyTo(header,8);var expanded=new byte[p.Count+8];p.CopyTo(expanded,8);
            try{var r=Sys4NativeShared710.Read(new Sys4NativeSaveContainer710.Document(header,expanded,Array.Empty<byte>(),3,20),identity);return r.Integers.Length+"/"+r.Strings.Length;}catch(InvalidDataException e){return e.Message;}
        }
        const string I="Duplicate shared integer key refused.",S="Duplicate shared string key refused.";
        Check(Read(new[]{"","a","b","ab","ba","aaaaaaaa","aaaaaaaab","aaaaaaaaab","\u0080","\u00ff","aaaaaaaaaa\u00ff"},Array.Empty<string>())=="11/0","different integer keys");
        foreach(string k in new[]{"","a","aaaaaaaa","aaaaaaaabbb"})Check(Read(new[]{"x",k,"y",k},Array.Empty<string>())==I,"repeated integer key of length "+k.Length);
        Check(Read(new[]{"a","b"},new[]{"a","b","aaaaaaaaaaaa","aaaaaaaaaaaaa","aaaaaaaaaaaab"})=="2/5","integer and string keys are separate");
        foreach(string k in new[]{"a","aaaaaaaaaaaa","aaaaaaaaaaaaa",new string('z',40)})Check(Read(Array.Empty<string>(),new[]{k,"q",k})==S,"repeated string key of length "+k.Length);
    }
    internal static void Run(string root)
    {
        Checksums();Keys();Matcher(root);
        foreach(var f in failures)Console.WriteLine("FAILED963 "+f);Console.WriteLine("SAVECOSTS963 checks="+checks+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Save costs963: "+failures.Count+" failures");Console.WriteLine("PASS save-costs963");
    }
}
