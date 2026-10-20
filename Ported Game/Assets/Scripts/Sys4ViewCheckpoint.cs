#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
// Owned numeric component only; no physical window/target/B5D0 restoration.
// Capture requires the caller's completed whole-session pass on its owner thread.
internal sealed partial class Sys4NativeConfiguredViewState
{
    private const uint WorkspaceViewMagic=0x3156434B; // owned KCV1
    private const byte WorkspaceViewVersion=1;
    private Sys4NativeConfiguredViewState(Sys4NativeGraphicsWaitState manager,int first,int count,uint[] raw,uint[] preparedWords)
    {
        this.manager=manager;First428=first;Count42C=count;
        // Parsed arrays are exclusively owned locals. Avoid Reset and setters:
        // those dirty/pending latches belong to the separate manager packet.
        record=raw;prepared=preparedWords;
    }
    internal void WriteWorkspaceState(BinaryWriter writer,Sys4NativeGraphicsWaitState expectedManager)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        if(manager==null||!ReferenceEquals(manager,expectedManager)||manager.ManagerPassActive)
            throw new InvalidOperationException("View capture requires its same inactive manager.");
        writer.Write(WorkspaceViewMagic);writer.Write(WorkspaceViewVersion);writer.Write(First428);writer.Write(Count42C);
        foreach(var word in record)writer.Write(word);
        // A zero range skips preparation and retains old output. Never derive
        // these48 words from the current record or manufacture a validity bit.
        foreach(var word in prepared)writer.Write(word);
    }
    internal static Sys4NativeConfiguredViewState ReadWorkspaceState(BinaryReader reader,Sys4NativeGraphicsWaitState manager)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));
        if(manager==null)throw new ArgumentNullException(nameof(manager));
        if(manager.ManagerPassActive)throw new InvalidOperationException("View restore requires an inactive selected manager.");
        if(reader.ReadUInt32()!=WorkspaceViewMagic||reader.ReadByte()!=WorkspaceViewVersion)
            throw new InvalidDataException("Unsupported workspace view component.");
        var first=reader.ReadInt32();var count=reader.ReadInt32();
        var raw=new uint[185];var output=new uint[48];
        for(var n=0;n<raw.Length;n++)raw[n]=reader.ReadUInt32();
        for(var n=0;n<output.Length;n++)output[n]=reader.ReadUInt32();
        return new Sys4NativeConfiguredViewState(manager,first,count,raw,output);
    }
}
}
