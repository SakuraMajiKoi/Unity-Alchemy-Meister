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
        =>EncodeCore(script,parent,source,blockWord,callerCodeByte,returnsBottomFirst,cutoff,false);
    // Native40DB30..40DB68 stores only the matching bottom-first return prefix.
    // Used solely by the authenticated authored19E cutoff capture. General944
    // capture still refuses an unmatched required continuation.
    internal static Sys4NativeSaveSlot710.Frame EncodeAuthoredCutoff945(Sys4Script script,int parent,uint source,int? blockWord,ReadOnlySpan<int> returnsBottomFirst)
        =>EncodeCore(script,parent,source,blockWord,null,returnsBottomFirst,true,true);
    private static Sys4NativeSaveSlot710.Frame EncodeCore(Sys4Script script,int parent,uint source,int? blockWord,int? callerCodeByte,
        ReadOnlySpan<int> returnsBottomFirst,bool cutoff,bool nativePrefix)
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
        for(int n=0;n<returns.Length;n++)
        {
            int word=Word(returnsBottomFirst[n],script),index=-1;
            for(int j=0;j<script.ReturnTable944.Count;j++)if((long)script.ReturnTable944[j]+3==word){index=j;break;}
            if(index<0&&nativePrefix){Array.Resize(ref returns,n);break;}
            returns[n]=index<0?First(script.ReturnTable944,word,3,"return"):index;
        }
        return new Sys4NativeSaveSlot710.Frame(parent,source,returns,block,code);
    }
}
}
