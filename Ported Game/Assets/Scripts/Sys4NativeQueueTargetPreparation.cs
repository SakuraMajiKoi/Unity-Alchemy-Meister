#nullable enable
namespace Kamidori.Scripting
{
// 004862B0 target step (004862BB..004862FA) before the 0x223 record write. The surface table entry is
// compared by kind (+418) with the reference entry at graphics+A638 = surface table slot36; a matching
// kind performs no work. An empty slot or a kind mismatch calls 0047D980 (release+create from the
// reference/own dimensions with the reference kind) through the source table's 0047D980 owner
// (CreateForCommand) on cold-prepared fresh occurrences. Native dereferences slot36 unconditionally, so its absence also fails closed.
internal static class Sys4NativeQueueTargetPreparation
{
    internal const int ReferenceSlot=36;
    internal static void Prepare(Sys4NativeSurfaceGeometryRegistry sources,int surface)
    {
        if(sources==null)throw new System.ArgumentNullException(nameof(sources));
        if(!sources.TryReadTextSource(surface,out var current))
            throw new System.NotSupportedException("Native 004862B0 unchecked surface index "+surface+" outside the source table is not modelled.");
        if(!sources.TryReadTextSource(ReferenceSlot,out var reference)||reference==null)
            throw new System.NotSupportedException("Native 004862B0 reference surface slot36 (graphics+A638) is absent.");
        var kind=reference.NativeKind418;
        if(current!=null&&current.NativeKind418==kind)return;
        //004862E8:0047D980(surface,w,h,referenceKind) with w/h from the empty slot's reference or the mismatched entry itself.
        var source=current??reference;
        if(!source.MetricsKnown)throw new System.NotSupportedException("Native 004862B0 re-creation from unknown dimensions is not modelled.");
        //004862FA ignores 0047D980's result;its failure logging (sprintf_s/004034E0) is not modelled and fails closed.
        if(!sources.CreateForCommand(surface,source.Width,source.Height,kind))
            throw new System.NotSupportedException("Native 004862B0 0047D980 re-creation failure logging (slot"+surface+" "+source.Width+"x"+source.Height+" kind"+kind+") is not modelled.");
    }
}
}
