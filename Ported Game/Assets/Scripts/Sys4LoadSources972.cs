#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// 972: the script files of a load, read by helpers while the load builds its sound and device owners. About 330 files are resolved, read and
// hashed one after another otherwise, on the thread that shows the picture.
// The list of the last planned closure only says what to read. Every file is resolved and read again in this load, through the same guarded
// catalogue, and enters by its content as before (Sys4ScriptSources953). A file that the load does not ask for is dropped; one that is not
// in the list, or that a helper could not read, is read by the load itself, which then reports its own error. Admission, the byte budget
// and the order of the closure stay with the owner thread.
internal sealed class Sys4LoadSources972:IDisposable
{
    internal sealed class Source
    {
        internal readonly string Name;internal readonly int Length;internal readonly Sys4NativeAuxiliarySource791 Prepared;
        internal readonly Kamidori.Runtime.Sys4NativeLoadPreparation733.SourceIdentity Identity;
        internal Source(string name,int length,Sys4NativeAuxiliarySource791 prepared,Kamidori.Runtime.Sys4NativeLoadPreparation733.SourceIdentity identity)
        {Name=name;Length=length;Prepared=prepared;Identity=identity;}
    }
    private sealed class Slot{internal int Claimed;internal Source? Made;internal readonly ManualResetEventSlim Done=new ManualResetEventSlim();}
    private const int Lanes=3,JoinMilliseconds=10000; // host bounds: helper threads, and how long the load waits for a file that a helper is reading
    private static volatile int[] listed=Array.Empty<int>();
    internal static bool DiagnosticOff972;internal static int LastTaken,LastMissed; // tests and measurements
    internal static Action<int>? DiagnosticBefore972; // tests: called by a helper before it reads a file
    internal static void Remember(ICollection<int> closure){var ids=new int[closure.Count];closure.CopyTo(ids,0);listed=ids;}
    internal static void Forget()=>listed=Array.Empty<int>();

    private readonly Dictionary<int,Slot> slots=new Dictionary<int,Slot>();private readonly int[] order;private readonly IReadOnlyVfs vfs;private readonly int maximumNativeWords;
    private int next=-1;private volatile bool stopped;
    private Sys4LoadSources972(IReadOnlyVfs vfs,int[] ids,int maximumNativeWords)
    {this.vfs=vfs;order=ids;this.maximumNativeWords=maximumNativeWords;foreach(int id in ids)slots[id]=new Slot();}
    // Owner thread. known: sources that this load holds already.
    internal static Sys4LoadSources972? Begin(IReadOnlyVfs vfs,Func<int,bool> known,int maximumNativeWords)
    {
        LastTaken=LastMissed=0;
        if(DiagnosticOff972||vfs is not IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true}||vfs is not IReadOnlyVfsResourceCatalog)return null;
        var ids=Array.FindAll(listed,id=>!known(id));if(ids.Length==0)return null;
        var r=new Sys4LoadSources972(vfs,ids,maximumNativeWords);
        for(int n=0;n<Lanes;n++)new Thread(r.Work){IsBackground=true,Name="Load sources"}.Start();
        return r;
    }
    private void Work()
    {
        for(int at;!stopped&&(at=Interlocked.Increment(ref next))<order.Length;)
        {
            int id=order[at];var slot=slots[id];if(Interlocked.Exchange(ref slot.Claimed,1)!=0)continue;
            try{DiagnosticBefore972?.Invoke(id);slot.Made=Read(id);}
            catch(Exception e)when(e is not OutOfMemoryException){} // the load reads it itself and reports what it meets
            finally{slot.Done.Set();}
        }
    }
    private Source? Read(int id)
    {
        string name=((IReadOnlyVfsResourceCatalog)vfs).GetNumericLogicalId(id);if(string.IsNullOrWhiteSpace(name))return null;
        var entry=vfs.ResolveNumeric(id);if(entry.Length<0||entry.Length>Sys4ScriptSources953.Capacity)return null;
        var prepared=Sys4ScriptSources953.Auxiliary(id,name,entry.ReadAllBytes(),maximumNativeWords,out var sha);
        return new Source(name,entry.Length,prepared,Kamidori.Runtime.Sys4NativeLoadPreparation733.SourceIdentity.Of972(unchecked((uint)id),name,sha));
    }
    // Owner thread. Null: the caller reads the file.
    internal Source? Take(int id)
    {
        if(!slots.TryGetValue(id,out var slot)){LastMissed++;return null;}
        if(Interlocked.Exchange(ref slot.Claimed,1)==0||!slot.Done.Wait(JoinMilliseconds)||slot.Made is not {} made){LastMissed++;return null;}
        LastTaken++;return made;
    }
    // No further file is begun; one that is being read is dropped.
    public void Dispose()=>stopped=true;
}
}
