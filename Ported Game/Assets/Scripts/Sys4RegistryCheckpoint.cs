#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Numeric registry component. The caller must supply its independently restored
// source owner and rebuild every dependent host around the NEW CopiedRecord.
// Local lifetime checks do not replace a completed whole-session capture barrier.
internal sealed partial class Sys4NativeRecordRegistry
{
    private const uint WorkspaceRegistryMagic=0x3147524B; // owned KRG1
    private const byte WorkspaceRegistryVersion=1;
    private Sys4NativeRecordRegistry(Sys4NativeGraphicsWaitState manager,Sys4NativeSurfaceGeometryRegistry surfaces,Sys4NativeRecordMatrices copied)
    {this.manager=manager;Surfaces=surfaces;CopiedRecord=copied;}
    internal void WriteWorkspaceState(BinaryWriter writer,Sys4NativeGraphicsWaitState expectedManager,int maximumRecords)
    {
        if(writer==null)throw new ArgumentNullException(nameof(writer));
        if(maximumRecords<0)throw new ArgumentOutOfRangeException(nameof(maximumRecords));
        RequireUsable();
        if(!ReferenceEquals(manager,expectedManager)||drawing||manager.ManagerPassActive||!Surfaces.IsOwnedBy(manager)||!Surfaces.SourceSetupAllowed)
            throw new InvalidOperationException("Registry capture requires its same inactive manager, source owner and completed copied draw.");
        if(Count>maximumRecords)throw new InvalidOperationException("Registry capture exceeds selected record budget.");
        if(!CopiedRecord.IsOwnedBy(manager))throw new InvalidOperationException("Registry copied record belongs to another manager.");
        foreach(var id in orderedIds)if(!records[id].IsOwnedBy(manager))throw new InvalidOperationException("Registry record belongs to another manager.");
        writer.Write(WorkspaceRegistryMagic);writer.Write(WorkspaceRegistryVersion);writer.Write(StructuralRevision);writer.Write(RotationCommandsPrepared);writer.Write(Count);
        foreach(var word in transfer)writer.Write(word);foreach(var word in beforeDraw)writer.Write(word);
        CopiedRecord.WriteWorkspaceState(writer,manager);
        foreach(var id in orderedIds){writer.Write(id);records[id].WriteWorkspaceState(writer,manager);}
    }
    internal static Sys4NativeRecordRegistry ReadWorkspaceState(BinaryReader reader,Sys4NativeGraphicsWaitState manager,Sys4NativeSurfaceGeometryRegistry surfaces,int maximumRecords)
    {
        if(reader==null)throw new ArgumentNullException(nameof(reader));if(manager==null)throw new ArgumentNullException(nameof(manager));if(surfaces==null)throw new ArgumentNullException(nameof(surfaces));
        if(maximumRecords<0)throw new ArgumentOutOfRangeException(nameof(maximumRecords));
        if(manager.ManagerPassActive||!surfaces.IsOwnedBy(manager)||!surfaces.SourceSetupAllowed)
            throw new InvalidOperationException("Registry restore requires the selected inactive same-manager source owner.");
        if(reader.ReadUInt32()!=WorkspaceRegistryMagic||reader.ReadByte()!=WorkspaceRegistryVersion)
            throw new InvalidDataException("Unsupported workspace registry component.");
        var revision=reader.ReadInt32();var rotation=reader.ReadByte();if(rotation>1)throw new InvalidDataException("Noncanonical workspace registry setup marker.");
        var count=reader.ReadInt32();if(count<0||count>maximumRecords)throw new InvalidDataException("Registry exceeds selected record budget.");
        var scratch=new uint[185];var before=new uint[185];for(var n=0;n<185;n++)scratch[n]=reader.ReadUInt32();for(var n=0;n<185;n++)before[n]=reader.ReadUInt32();
        var copied=Sys4NativeRecordMatrices.ReadWorkspaceState(reader,manager);var rows=new List<(int Id,Sys4NativeRecordMatrices Record)>();var previous=0;
        for(var n=0;n<count;n++)
        {
            var id=reader.ReadInt32();if(n!=0&&id<=previous)throw new InvalidDataException("Registry IDs are not strictly signed ordered.");
            rows.Add((id,Sys4NativeRecordMatrices.ReadWorkspaceState(reader,manager)));previous=id;
        }
        // A marker cannot recreate process-static capability. Reuse the same
        // ABI preparation as canonical construction, only after complete parse.
        if(rotation!=0)Sys4NativeRotationMath.Prepare();
        var result=new Sys4NativeRecordRegistry(manager,surfaces,copied){StructuralRevision=revision,RotationCommandsPrepared=rotation!=0};
        Array.Copy(scratch,result.transfer,185);Array.Copy(before,result.beforeDraw,185);
        foreach(var row in rows){result.records.Add(row.Id,row.Record);result.orderedIds.Add(row.Id);}
        return result;
    }
}
}
