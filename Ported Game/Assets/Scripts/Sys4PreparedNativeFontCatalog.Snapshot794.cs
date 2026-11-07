#nullable enable
using System;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4PreparedNativeFontCatalog
{
    internal int? ObservedSourceCalls794{get;private set;}
    internal sealed class Snapshot794
    {
        private readonly byte[][] faces;
        private readonly byte[] pitches;
        private readonly bool stock,enumerated;
        private readonly int sourceCalls;
        internal bool EnumerationPrepared=>enumerated;
        internal Snapshot794(Sys4PreparedNativeFontCatalog source,int maximumBytes)
        {
            long bytes=sizeof(int)+2*sizeof(byte); // source-call count and two logical flags; excludes CLR headers.
            foreach(var entry in source.entries)bytes+=entry.Face.Length+sizeof(byte);
            if(maximumBytes<0||bytes>maximumBytes)throw new InvalidOperationException("Font catalog snapshot exceeds its logical byte budget.");
            faces=new byte[source.entries.Length][];pitches=new byte[faces.Length];
            for(int i=0;i<faces.Length;i++){faces[i]=(byte[])source.entries[i].Face.Clone();pitches[i]=source.entries[i].Pitch;}
            stock=source.FinalSelectedStock;enumerated=source.EnumerationPrepared;sourceCalls=source.NativeCallCount;
        }
        internal Sys4PreparedNativeFontCatalog Create794()
        {
            var entries=new Entry[faces.Length];
            for(int i=0;i<entries.Length;i++)entries[i]=new Entry((byte[])faces[i].Clone(),pitches[i]);
            // No native enumeration/API calls occur during this value import.
            return new Sys4PreparedNativeFontCatalog(entries,stock,0,enumerated){ObservedSourceCalls794=sourceCalls};
        }
        internal bool Matches794(Sys4PreparedNativeFontCatalog catalog)
        {
            if(catalog.EnumerationPrepared!=enumerated||catalog.FinalSelectedStock!=stock||catalog.entries.Length!=faces.Length)return false;
            for(int i=0;i<faces.Length;i++)if(catalog.entries[i].Pitch!=pitches[i]||!catalog.entries[i].Face.AsSpan().SequenceEqual(faces[i]))return false;
            return true;
        }
    }
    internal Snapshot794 Capture794(int maximumLogicalBytes)=>new Snapshot794(this,maximumLogicalBytes);
}
}
