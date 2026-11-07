#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Scripting
{
// Only the proved type3 frame-index subset of40D1E0, not a complete save packet.
// Native writer uses first matches, +3 for return words, and code=-1 at cutoff.
// Unmatched required targets refuse instead of native's return-prefix truncation;
// a development snapshot may never silently omit current execution state.
internal static class Sys4NativeFrameCapture944
{
    private static int Word(int at,Sys4Script script)
    {
        if(at<Sys4Header.Size||(at-Sys4Header.Size)%4!=0||!script.TryGetInstruction(at,out _))throw new InvalidDataException("Captured native continuation is not an instruction boundary.");
        return (at-Sys4Header.Size)/4;
    }
    private static int First(IReadOnlyList<int> table,int word,int increment,string kind)
    {
        for(int i=0;i<table.Count;i++)if((long)table[i]+increment==word)return i;
        throw new InvalidDataException("Captured native "+kind+" word="+word+" is absent from its source footer.");
    }
    internal static Sys4NativeSaveSlot710.Frame Encode(Sys4Script script,int parent,uint source,int? blockWord,int? callerCodeByte,
        ReadOnlySpan<int> returnsBottomFirst,bool cutoff)
    {
        if(script==null||!script.FooterTablesKnown944)throw new InvalidOperationException("Native frame capture requires all three source-pinned footer tables.");
        if(!blockWord.HasValue)throw new InvalidOperationException("Native block register knownness is required.");
        if(returnsBottomFirst.Length>Sys4IntegerReturnStack.NativeCapacity)throw new InvalidDataException("Native return stack exceeds its owned capacity.");
        int block=-1;
        if(blockWord.Value>=0)
        {
            var at=checked(Sys4Header.Size+blockWord.Value*4);Word(at,script);
            block=First(script.BlockTable,blockWord.Value,0,"block");
        }
        int code=-1;
        if(!cutoff)
        {
            if(!callerCodeByte.HasValue)throw new InvalidOperationException("Non-cutoff native caller needs its authenticated call instruction.");
            code=First(script.CodeTable944,Word(callerCodeByte.Value,script),0,"code");
        }
        var returns=new int[returnsBottomFirst.Length];
        for(int n=0;n<returns.Length;n++)returns[n]=First(script.ReturnTable944,Word(returnsBottomFirst[n],script),3,"return");
        return new Sys4NativeSaveSlot710.Frame(parent,source,returns,block,code);
    }
}
}
