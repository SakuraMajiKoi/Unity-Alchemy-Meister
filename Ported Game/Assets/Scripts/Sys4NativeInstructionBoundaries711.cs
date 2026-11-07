#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Kamidori.Scripting
{
//Metadata-only SYS4 framing. Arity comes from the caller's pinned opcode
//catalog, never a guessed/no-op fallback. Literal strings are bounded by raw
//FF terminators but never XOR-decoded, allocated as text or returned.
//Framing contract matches Sys4ScriptParser; execution/operand semantics and
//source identity remain separate admission requirements.
internal sealed class Sys4NativeInstructionBoundaries711
{
    private readonly HashSet<uint> starts;
    private readonly byte[] sourceHash;
    internal int Count=>starts.Count;
    private Sys4NativeInstructionBoundaries711(HashSet<uint> words,byte[] hash){starts=words;sourceHash=hash;}
    private static byte[] Hash(ReadOnlySpan<byte> source)
    {using var sha=SHA256.Create();return sha.ComputeHash(source.ToArray());}
    internal void RequireSource(ReadOnlySpan<byte> source)
    {
        if(!Hash(source).AsSpan().SequenceEqual(sourceHash))
            throw new InvalidDataException("Instruction boundaries belong to different source bytes.");
    }
    internal bool Contains(uint word)=>starts.Contains(word);
    internal static Sys4NativeInstructionBoundaries711 Read(ReadOnlySpan<byte> source,Func<uint,int?> arity)
    {
        if(arity==null)throw new ArgumentNullException(nameof(arity));
        if(source.Length<0x3c||Sys4NativeSaveContainer710.U(source,0)!=0x34535953||Sys4NativeSaveContainer710.U(source,0x20)!=0x1c)
            throw new InvalidDataException("Instruction admission requires a complete SYS4 header.");
        int footer=source.Length;
        for(int n=0;n<3;n++)
        {
            uint count=Sys4NativeSaveContainer710.U(source,0x24+n*8),word=Sys4NativeSaveContainer710.U(source,0x28+n*8);
            long offset=0x3c+(long)word*4,end=offset+(long)count*4;
            if(offset>source.Length||end>source.Length)throw new InvalidDataException("SYS4 footer exceeds source.");
            footer=Math.Min(footer,(int)offset);
        }
        int cursor=0x3c,limit=footer;var words=new HashSet<uint>();
        while(cursor<limit)
        {
            int start=cursor;
            if(limit-cursor<4)throw new InvalidDataException("Truncated SYS4 opcode.");
            uint opcode=Sys4NativeSaveContainer710.U(source,cursor);cursor+=4;
            int? operands=arity(opcode);
            if(opcode==0||!operands.HasValue||operands.Value<0)
                throw new InvalidDataException("Unknown SYS4 instruction arity at word "+((start-0x3c)/4)+" opcode "+opcode);
            if((long)operands.Value*8>limit-cursor)throw new InvalidDataException("Truncated SYS4 operands.");
            for(int n=0;n<operands.Value;n++)
            {
                uint tag=Sys4NativeSaveContainer710.U(source,cursor),value=Sys4NativeSaveContainer710.U(source,cursor+4);cursor+=8;
                if(tag>14&&tag!=0x8003&&tag!=0x8005&&tag!=0x8009&&tag!=0x800b)
                    throw new InvalidDataException("Unknown SYS4 operand framing tag.");
                if(tag==2||opcode==0x64&&n==1)
                {
                    long data=0x3c+(long)value*4;
                    if(data>=source.Length)throw new InvalidDataException("SYS4 inline data starts outside source.");
                    int at=(int)data;
                    if(tag==2)
                    {
                        if(source.Slice(at).IndexOf((byte)0xff)<0)throw new InvalidDataException("Unterminated opaque SYS4 string.");
                    }
                    else
                    {
                        if(source.Length-at<4)throw new InvalidDataException("Truncated SYS4 array size.");
                        uint count=Sys4NativeSaveContainer710.U(source,at);
                        if(count>int.MaxValue||data+4+(long)count*4>footer)throw new InvalidDataException("SYS4 array exceeds data extent.");
                    }
                    limit=Math.Min(limit,at);
                }
            }
            if(cursor>limit)throw new InvalidDataException("SYS4 instruction overlaps inline data.");
            words.Add((uint)((start-0x3c)/4));
        }
        if(cursor!=limit)throw new InvalidDataException("SYS4 code does not end at its data boundary.");
        return new Sys4NativeInstructionBoundaries711(words,Hash(source));
    }
    internal void RequireTargets(Sys4NativeSaveFrame710 targets)
    {
        void Require(uint value){if(!Contains(value))throw new InvalidDataException("Restored SYS4 address is not an instruction boundary.");}
        if(targets.BlockWord.HasValue)Require(targets.BlockWord.Value);
        if(targets.CodeWord.HasValue)Require(targets.CodeWord.Value);
        foreach(uint value in targets.ReturnWords)Require(value);
    }
}
}
