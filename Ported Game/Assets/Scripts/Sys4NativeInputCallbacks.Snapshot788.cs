#nullable enable
using System;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeInputCallbacks
{
    // Logical payload only: arrays plus scalar values, excluding object/array
    // headers, alignment and allocator overhead.
    internal const int SnapshotLogicalBytes788 =
        (ContextCount * SlotsPerContext + 2 * ContextCount) * sizeof(int) +
        sizeof(uint) + 2 * sizeof(int);

    internal sealed class Snapshot788
    {
        private readonly int[] targets;
        private readonly int[] scanIndices;
        private readonly int[] countSnapshots;
        private readonly uint pendingMask;
        private readonly int nativeField71F1C;
        private readonly int nativeField71F28;

        internal Snapshot788(int[] targetValues, int[] scanValues, int[] countValues,
            uint pending, int field71F1C, int field71F28)
        {
            targets=(int[])targetValues.Clone();
            scanIndices=(int[])scanValues.Clone();
            countSnapshots=(int[])countValues.Clone();
            pendingMask=pending;
            nativeField71F1C=field71F1C;
            nativeField71F28=field71F28;
        }

        internal Sys4NativeInputCallbacks Create788(Sys4NativeSkipClickLatch721 freshLatch)
        {
            if(freshLatch==null)throw new ArgumentNullException(nameof(freshLatch));
            var callbacks=new Sys4NativeInputCallbacks(freshLatch);
            Array.Copy(targets,callbacks.targets,targets.Length);
            Array.Copy(scanIndices,callbacks.scanIndices,scanIndices.Length);
            Array.Copy(countSnapshots,callbacks.countSnapshots,countSnapshots.Length);
            callbacks.PendingMask=pendingMask;
            callbacks.NativeField71F1C=nativeField71F1C;
            callbacks.NativeField71F28=nativeField71F28;
            return callbacks;
        }

        internal bool Matches788(Sys4NativeInputCallbacks callbacks)
        {
            if(callbacks==null||callbacks.PendingMask!=pendingMask||
                callbacks.NativeField71F1C!=nativeField71F1C||callbacks.NativeField71F28!=nativeField71F28||
                callbacks.targets.Length!=targets.Length||callbacks.scanIndices.Length!=scanIndices.Length||
                callbacks.countSnapshots.Length!=countSnapshots.Length)return false;
            return Equal(targets,callbacks.targets)&&Equal(scanIndices,callbacks.scanIndices)&&
                Equal(countSnapshots,callbacks.countSnapshots);
        }

        private static bool Equal(int[] left,int[] right)
        {
            for(var n=0;n<left.Length;n++)if(left[n]!=right[n])return false;
            return true;
        }
    }

    internal Snapshot788 Capture788(int maximumLogicalBytes)
    {
        if(maximumLogicalBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumLogicalBytes));
        if(maximumLogicalBytes<SnapshotLogicalBytes788)
            throw new InvalidOperationException("Native input snapshot exceeds its logical byte budget.");
        return new Snapshot788(targets,scanIndices,countSnapshots,PendingMask,
            NativeField71F1C,NativeField71F28);
    }
}
}
