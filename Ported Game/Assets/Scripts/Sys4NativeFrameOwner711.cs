#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Fresh saved-frame owner subset, not a VM installer. Native40F0C0 loads each
// script through40E6B0 before restoring footer targets and returns.40E6B0
// initializes all local integer cells to593B0 (encoded logical zero), rather
// than persisting the old locals. SYS4 header+8 is its inclusive local bound.
internal sealed class Sys4NativeFrameOwner711
{
    internal readonly int Parent;
    internal readonly uint ScriptId;
    internal readonly int? BlockByte,CodeByte;
    internal readonly Sys4IntegerCells LocalIntegers;
    internal readonly Sys4IntegerReturnStack Returns;
    internal readonly int LocalIntegerCount;
    private Sys4NativeFrameOwner711(int parent,uint id,int? block,int? code,
        Sys4IntegerCells integers,Sys4IntegerReturnStack returns,int count)
    {Parent=parent;ScriptId=id;BlockByte=block;CodeByte=code;LocalIntegers=integers;Returns=returns;LocalIntegerCount=count;}
    private static int ByteOffset(uint word)=>checked((int)(0x3cL+(long)word*4));
    internal static Sys4NativeFrameOwner711 Create(Sys4NativeSaveSlot710.Frame frame,
        ReadOnlySpan<byte> source,Sys4NativeInstructionBoundaries711 boundaries,int maximumLocalCells)
    {
        boundaries.RequireSource(source);
        var targets=Sys4NativeSaveFrame710.Resolve(frame,source);
        boundaries.RequireTargets(targets);
        uint bound=Sys4NativeSaveContainer710.U(source,8);
        // Native -1 +1 allocates an empty bank. Other negative/oversized
        // extents are outside this reviewed successful-allocation subset.
        long count=bound==uint.MaxValue?0:(long)bound+1;
        if(maximumLocalCells<0||count>maximumLocalCells||count>int.MaxValue)
            throw new InvalidDataException("Native frame local integer extent exceeds caller budget.");
        var integers=new Sys4IntegerCells();integers.FillRange(0,(int)count,0);
        var returns=new Sys4IntegerReturnStack();
        foreach(uint word in targets.ReturnWords)returns.Push(ByteOffset(word));
        return new Sys4NativeFrameOwner711(frame.Parent,frame.ScriptId,
            targets.BlockWord.HasValue?ByteOffset(targets.BlockWord.Value):null,
            targets.CodeWord.HasValue?ByteOffset(targets.CodeWord.Value):null,
            integers,returns,(int)count);
    }
}
}
