#nullable enable
using System;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeRecordRegistry
{
    internal bool NativeSavedRecordSetBound723 {get;}
    //Raw saved manager words at graphics+428/+42C. Their consumers and full
    //allocation lifecycle remain separate; no semantic defaults are inferred.
    private readonly uint savedManager4ACAC723,savedManager4ACB0723;
    internal bool TryReadNativeSavedManagerWords723(out uint first,out uint second)
    {first=savedManager4ACAC723;second=savedManager4ACB0723;return NativeSavedRecordSetBound723;}
    internal static Sys4NativeRecordRegistry CreateNativeSaved723(Sys4NativeGraphicsWaitState manager,Sys4NativeSavedRecords723 input)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        return new Sys4NativeRecordRegistry(manager,input);
    }
    private Sys4NativeRecordRegistry(Sys4NativeGraphicsWaitState manager,Sys4NativeSavedRecords723? input)
    {
        this.manager=manager??throw new ArgumentNullException(nameof(manager));
        Surfaces=new Sys4NativeSurfaceGeometryRegistry(manager);
        Sys4NativeRecordInitializer.ResetWords(transfer);CopiedRecord=new Sys4NativeRecordMatrices(manager,transfer);
        if(input==null)return;
        //Construct privately: failure never publishes a partial table into an
        //existing VM/registry. AddRetained clones every row; no dirty write.
        for(int n=0;n<input.Count;n++){input.CopyRow(n,transfer);AddRetainedForSetup(input.IdAt(n),transfer);}
        input.CopyCopiedRecord(transfer);CopiedRecord.RestoreRetainedWords(transfer);
        savedManager4ACAC723=input.Manager4ACAC;savedManager4ACB0723=input.Manager4ACB0;
        NativeSavedRecordSetBound723=true;
    }
}
}
