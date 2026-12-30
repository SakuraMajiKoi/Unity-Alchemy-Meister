#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// 974: work of the Save/Load list that is done before its picture asks for it. One object per save folder and process.
// 1. The Title's helper (Sys4CanonicalLoadAhead965, part "saves") decodes the pictures of the page that the list opens with.
// 2. The same helper, last, opens every save file once. The system examines a file at its first opening after it was written or the
//    computer was started; that took 6 to 13 ms per file, ten rows with two files each stood in one frame (Save974Frames/logs/open1).
// 3. While the pointer rests on a row of the Load side, a helper inspects that save. A pressed row took 38 to 56 ms (973A Player.log).
// Nothing here is needed or trusted: a picture counts only for the hash of the file that the list itself has read, an inspection only
// for the hash of the file that the press has read. So a changed, replaced or damaged file, a failed or a late helper costs time only.
internal sealed class Sys4SaveListAhead974
{
    // Native opens a listed file for itself alone (share 0, 4310C0 and 428FD4). While a helper has one open, the row would look empty.
    // Whoever opens a save file for the list or for these helpers holds this lock meanwhile.
    internal static readonly object Files=new object();
    private const int KeptPictures=2*Sys4CanonicalDevelopmentInput.SaveRows; // host bound: two pages
    private const int JoinDeadlineMilliseconds=10000; // host bound, as in Sys4CanonicalLoadAhead965
    internal static bool DiagnosticOff974;
    private readonly string root;private readonly IReadOnlyVfs vfs;private readonly byte[] ini;private readonly Func<int,byte[]?> read;private readonly bool pictures;
    // pictures false: the player's scene filter is on, then no pixel of a file is read before the list may show it.
    internal Sys4SaveListAhead974(string root,IReadOnlyVfs vfs,byte[] ini,Func<int,byte[]?> read,bool pictures)
    {
        this.root=root??throw new ArgumentNullException(nameof(root));this.vfs=vfs??throw new ArgumentNullException(nameof(vfs));this.ini=ini??throw new ArgumentNullException(nameof(ini));
        this.read=read??throw new ArgumentNullException(nameof(read));this.pictures=pictures;
    }

    // The names of the registered scenes, for every inspection of this process: reading them made 41 MB of garbage each time.
    private readonly object sourcesGate=new object();private Sys4CanonicalRegisteredSources? sources;
    internal Sys4CanonicalRegisteredSources Sources(){lock(sourcesGate)return sources??=Sys4CanonicalRegisteredSources.Read(vfs);}

    // Decoded pictures by the hash of their file, the newest last.
    private readonly Dictionary<string,byte[]> rgba=new Dictionary<string,byte[]>(StringComparer.Ordinal);private readonly Queue<string> order=new Queue<string>();
    private volatile int made; // pictures ever kept
    internal int PictureHits{get;private set;}
    internal byte[] Picture(string sha,byte[] file)
    {
        lock(rgba)if(rgba.TryGetValue(sha,out var known)){PictureHits++;return known;}
        var pixels=Sys4NativeSaveThumbnail955.Decode(file);Keep(sha,pixels);return pixels;
    }
    private void Keep(string sha,byte[] pixels)
    {
        lock(rgba){if(!rgba.TryAdd(sha,pixels))return;order.Enqueue(sha);if(order.Count>KeptPictures)rgba.Remove(order.Dequeue());made++;}
    }

    // Owner thread: the next picture that this list has no source of, or null. seen: how many the list has asked about.
    internal (string Sha,byte[] Rgba)? Next(ref int seen)
    {
        if(seen==made)return null; // read without the lock: a late answer comes with the next pass
        lock(rgba){while(seen<made){int back=made-seen++;if(back<=order.Count){string sha=order.ToArray()[order.Count-back];return(sha,rgba[sha]);}}}
        return null;
    }

    private string Name(int slot,bool picture)
    {
        string name=Path.Combine(root,Sys4NativeSaveListing.SlotFileName(slot));return picture?Path.ChangeExtension(name,"STH"):name;
    }
    // Helper: the page that the list opens with. stop: a save was chosen, the load has the disk.
    internal void PreparePage(int page,Func<bool> stop)
    {
        if(DiagnosticOff974)return;
        if(page<0||page>=Sys4NativeSaveStore949.SlotCount/Sys4CanonicalDevelopmentInput.SaveRows)page=0; // the page of the automatic saves has none of these files
        var buffer=new byte[Sys4NativeSaveThumbnail955.FileBytes];
        for(int slot=page*Sys4CanonicalDevelopmentInput.SaveRows,end=slot+Sys4CanonicalDevelopmentInput.SaveRows;slot<end&&!stop();slot++)
        {
            Touch(Name(slot,false),null);
            if(!Touch(Name(slot,true),pictures?buffer:null)||!pictures)continue;
            string sha=Sys4NativeSaveThumbnail735.Sha(buffer);bool have;lock(rgba)have=rgba.ContainsKey(sha);if(have)continue;
            try{Keep(sha,Sys4NativeSaveThumbnail955.Decode(buffer));}catch(NotSupportedException){} // the list shows its own answer
        }
        if(!stop())Sources();
        Worker();
    }
    // Helper, last: the files of the other pages.
    internal void OpenAll(Func<bool> stop)
    {
        if(DiagnosticOff974)return;
        for(int slot=0;slot<Sys4NativeSaveStore949.SlotCount&&!stop();slot++){Touch(Name(slot,false),null);Touch(Name(slot,true),null);}
    }
    // Opens a file once. buffer: reads it if it has exactly that size. Shares everything, so a save beside it still replaces its files.
    private static bool Touch(string path,byte[]? buffer)
    {
        try
        {
            if(!File.Exists(path))return false;
            lock(Files)
            {
                using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete,1,FileOptions.None);
                if(buffer==null){file.ReadByte();return true;}
                if(file.Length!=buffer.Length)return false;
                int got=0;while(got<buffer.Length){int n=file.Read(buffer,got,buffer.Length-got);if(n==0)return false;got+=n;}
                return true;
            }
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){return false;} // the list opens the file itself and answers for it
    }

    // The inspections. One helper for the process; it takes the row that was wished last. The Title's helper starts it: in the player's
    // runtime the start of a thread waits until the thread runs, and at low priority that can take longer than a frame.
    private readonly object gate=new object();private int wanted=-1,working=-1;private bool dropped;private Thread? worker;
    private readonly Dictionary<int,Sys4CanonicalLoadAdmission946> inspected=new Dictionary<int,Sys4CanonicalLoadAdmission946>();private readonly HashSet<int> refused=new HashSet<int>();
    private int latest=-1;private Sys4NativeSaveContainer710.Document? document; // of the last inspected save only: 5 MB
    internal int Inspected{get;private set;}internal int Used{get;private set;}internal double WaitedMilliseconds{get;private set;}
    // Owner thread, at the authored short sleeps (C8), which end a pass. In SAVE (C8@B0C): the row that the script itself has selected
    // (L14A), if its save can be loaded. In every other script: one decoded picture becomes a source of this session.
    internal void Watch(Sys4Vm vm,Sys4Script save)
        =>vm.ManagedInstruction+=(script,i)=>
        {
            if(i.Opcode!=0xC8||DiagnosticOff974)return;
            if(!ReferenceEquals(script,save)){if(!vm.NativeHostCallbackActive)vm.NativeSaveThumbnail735?.Adopt974();}
            else if(i.ByteOffset==0xB0C&&vm.TryGetLocalInteger(0x14A,out int row)&&Sys4CanonicalSaveCaller956.ListedLoad970(vm,row) is >=0 and var slot)Want(slot);
        };
    internal void Want(int slot)
    {
        if(DiagnosticOff974||vfs is not IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true})return;
        lock(gate)
        {
            if(slot==working||inspected.ContainsKey(slot)||refused.Contains(slot)){wanted=-1;return;}
            wanted=slot;Monitor.PulseAll(gate);
        }
        Worker();
    }
    private void Worker()
    {
        Thread made;lock(gate){if(worker!=null)return;made=worker=new Thread(Work){IsBackground=true,Priority=System.Threading.ThreadPriority.BelowNormal,Name="Save list ahead"};}
        made.Start();
    }
    private void Work()
    {
        while(true)
        {
            int slot;lock(gate){while(wanted<0)Monitor.Wait(gate);slot=wanted;wanted=-1;working=slot;dropped=false;}
            Sys4CanonicalLoadAdmission946? result=null;Sys4NativeSaveContainer710.Document? made=null;
            try
            {
                byte[]? file;lock(Files)file=read(slot);
                if(file!=null){made=Sys4CanonicalLoadAdmission946.Open974(file);result=Sys4CanonicalLoadAdmission946.Inspect(vfs,slot,file,ini,Sources(),made);}
            }
            catch(Exception e)when(e is not OutOfMemoryException){result=null;} // the press inspects the file itself and reports its own error
            lock(gate)
            {
                if(!dropped){if(result!=null){inspected[slot]=result;latest=slot;document=made;Inspected++;}else refused.Add(slot);}
                working=-1;Monitor.PulseAll(gate);
            }
        }
    }
    // Owner thread: a pressed row and the bytes of its file. Null: nothing is known about exactly these bytes.
    internal Sys4CanonicalLoadAdmission946? Take(int slot,byte[] file)
    {
        Sys4CanonicalLoadAdmission946? result;Sys4NativeSaveContainer710.Document? made;
        lock(gate)
        {
            if(wanted==slot)wanted=-1; // not begun: the press does it
            if(working==slot)
            {
                var clock=System.Diagnostics.Stopwatch.StartNew(); // begun earlier, so done earlier than the same work here
                worker!.Priority=System.Threading.ThreadPriority.Normal; // now a frame waits for it
                while(working==slot&&clock.ElapsedMilliseconds<JoinDeadlineMilliseconds)Monitor.Wait(gate,JoinDeadlineMilliseconds);
                worker.Priority=System.Threading.ThreadPriority.BelowNormal;
                WaitedMilliseconds+=clock.Elapsed.TotalMilliseconds;
            }
            if(!inspected.TryGetValue(slot,out result))return null;
            made=latest==slot?document:null;
        }
        if(!result.Same974(file)){Drop(slot);return null;}
        if(made!=null)Sys4CanonicalLoadAdmission946.Keep974(file,made); // the load reads the same file next
        Used++;return result;
    }
    // This process has written the slot, or a press found another file there.
    internal void Drop(int slot)
    {
        lock(gate){inspected.Remove(slot);refused.Remove(slot);if(working==slot)dropped=true;if(wanted==slot)wanted=-1;if(latest==slot){latest=-1;document=null;}}
    }
}
}
