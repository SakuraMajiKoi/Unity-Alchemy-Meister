#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Numeric footer resolution only; caller must resolve/hash the actual VFS script
// and validate instruction targets before any adoption. No string table parsing.
// Native40E6B0 binds footer0/1/2 to57FF8/58000/58008 respectively.
// Native40F0C0 restores block from0x40C, code from0x410, return stack+3 words.
internal sealed class Sys4NativeSaveFrame710
{
    internal readonly uint? BlockWord,CodeWord;
    internal readonly uint[] ReturnWords;
    private Sys4NativeSaveFrame710(uint? block,uint? code,uint[] returns)
    {BlockWord=block;CodeWord=code;ReturnWords=returns;}
    internal static Sys4NativeSaveFrame710 Resolve(Sys4NativeSaveSlot710.Frame frame,ReadOnlySpan<byte> script)
    {
        if(script.Length<0x3c||Sys4NativeSaveContainer710.U(script,0)!=0x34535953||Sys4NativeSaveContainer710.U(script,0x20)!=0x1c)
            throw new InvalidDataException("Native frame source has an unreviewed SYS4 header.");
        var counts=new uint[3];var starts=new int[3];int codeEnd=script.Length;
        for(int n=0;n<3;n++)
        {
            counts[n]=Sys4NativeSaveContainer710.U(script,0x24+n*8);
            long at=0x3cL+(long)Sys4NativeSaveContainer710.U(script,0x28+n*8)*4;
            if(at>script.Length||at+(long)counts[n]*4>script.Length)throw new InvalidDataException("Native frame footer exceeds source.");
            starts[n]=(int)at;codeEnd=Math.Min(codeEnd,(int)at);
        }
        // No ref-like spans captured by closures; ResolveWord is independent.
        uint? block=frame.BlockIndex<0?null:ResolveWord(script,counts,starts,0,frame.BlockIndex,codeEnd,0);
        uint? code=frame.CodeIndex<0?null:ResolveWord(script,counts,starts,1,frame.CodeIndex,codeEnd,0);
        var returns=new uint[frame.ReturnIndices.Length];
        for(int n=0;n<returns.Length;n++)returns[n]=ResolveWord(script,counts,starts,2,frame.ReturnIndices[n],codeEnd,3);
        return new Sys4NativeSaveFrame710(block,code,returns);
    }
    private static uint ResolveWord(ReadOnlySpan<byte> script,uint[] counts,int[] starts,int table,int index,int codeEnd,uint increment)
    {
        if(index<0||(uint)index>=counts[table])throw new InvalidDataException("Native frame footer index exceeds source.");
        uint word=Sys4NativeSaveContainer710.U(script,checked(starts[table]+index*4));
        long address=0x3cL+((long)word+increment)*4;
        if(address>=codeEnd)throw new InvalidDataException("Native frame target exceeds instruction data.");
        return checked(word+increment);
    }
}
}
