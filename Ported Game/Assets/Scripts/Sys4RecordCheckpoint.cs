#nullable enable
using System;
using System.IO;
namespace Kamidori.Scripting
{
// Owned record component only. Caller supplies a healthy registry/completed
// session barrier; this object cannot detect its parent registry's draw/fault.
// No source bindings, physical draw hosts or static rotation math are restored.
internal sealed partial class Sys4NativeRecordMatrices
{
    private const uint WorkspaceRecordMagic=0x314D524B; // owned KRM1
    private const byte WorkspaceRecordVersion=1;
    internal void WriteWorkspaceState(BinaryWriter writer,Sys4NativeGraphicsWaitState expectedManager)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        if(!ReferenceEquals(manager,expectedManager)||manager.ManagerPassActive)
            throw new InvalidOperationException("Record capture requires its same inactive manager and caller registry barrier.");
        writer.Write(WorkspaceRecordMagic);writer.Write(WorkspaceRecordVersion);writer.Write(preparedReady);writer.Write(ambientReady);writer.Write(argb);
        foreach(var word in record)writer.Write(word);foreach(var word in prepared)writer.Write(word);
        foreach(var word in ambientMatrices)writer.Write(word);foreach(var word in rectangle)writer.Write(word);
        foreach(var word in rotationScratch)writer.Write(word);
        foreach(var value in rotationPrimitives)writer.Write(unchecked((uint)BitConverter.SingleToInt32Bits(value)));
    }
    internal static Sys4NativeRecordMatrices ReadWorkspaceState(BinaryReader reader,Sys4NativeGraphicsWaitState manager)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));if(manager==null)throw new ArgumentNullException(nameof(manager));
        if(manager.ManagerPassActive)throw new InvalidOperationException("Record restore requires an inactive selected manager.");
        if(reader.ReadUInt32()!=WorkspaceRecordMagic||reader.ReadByte()!=WorkspaceRecordVersion)
            throw new InvalidDataException("Unsupported workspace record component.");
        bool Flag(){var b=reader.ReadByte();if(b>1)throw new InvalidDataException("Noncanonical workspace record readiness.");return b==1;}
        var finite=Flag();var ambient=Flag();if(ambient&&!finite)throw new InvalidDataException("Ambient readiness requires completed finite preparation.");
        var color=reader.ReadUInt32();
        uint[] Words(int count){var words=new uint[count];for(var n=0;n<count;n++)words[n]=reader.ReadUInt32();return words;}
        var raw=Words(185);var finiteWords=Words(48);var ambientWords=Words(48);var bounds=Words(4);var scratch=Words(16);var primitives=Words(5);
        var result=new Sys4NativeRecordMatrices(manager,raw){preparedReady=finite,ambientReady=ambient,argb=color};
        Array.Copy(finiteWords,result.prepared,48);Array.Copy(ambientWords,result.ambientMatrices,48);Array.Copy(bounds,result.rectangle,4);Array.Copy(scratch,result.rotationScratch,16);
        for(var n=0;n<5;n++)result.rotationPrimitives[n]=BitConverter.Int32BitsToSingle(unchecked((int)primitives[n]));
        return result;
    }
}
}
