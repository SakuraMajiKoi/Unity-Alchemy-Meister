#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Vfs;
// 966: kept archive handles give the same bytes as one handle per read. C# 9 only:
// the same file runs under the player's Mono runtime. Real archives are only read.
internal static class ArchiveHandles966Tests
{
    private static byte[] Single(VfsEntry e)
    {
        var bytes=new byte[e.Length];using var s=new FileStream(e.SourcePath,FileMode.Open,FileAccess.Read,FileShare.Read);s.Position=e.Offset;
        for(int got=0;got<bytes.Length;){int n=s.Read(bytes,got,bytes.Length-got);if(n==0)throw new EndOfStreamException();got+=n;}return bytes;
    }
    private static byte[] Pattern(int length,int seed){var b=new byte[length];new Random(seed).NextBytes(b);return b;}
    internal static void Run(string root,string output)
    {
        int checks=0;void Require(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Archives966: "+why);}
        VfsArchiveHandles966.ReleaseAll();
        // Real archives, every one of them: eight readers, each entry read twice, against single reads.
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"none-mods966"),Path.Combine(output,"none-remaster966"));
        var entries=new List<VfsEntry>();
        void Add(Func<VfsEntry> ask){try{var e=ask();if(e.SourceKind is VfsSourceKind.OriginalArchive or VfsSourceKind.AppendArchive&&e.Length>0&&e.Length<4<<20)entries.Add(e);}catch(InvalidDataException){}catch(FileNotFoundException){}} // the catalogue has placeholder rows
        for(int id=0;id<vfs.ArchiveEntryCount;id+=37){int n=id;Add(()=>vfs.ResolveNumeric(n));}
        foreach(int ns in vfs.MountedAppendNamespaces)for(int id=0;id<vfs.AppendEntryCount952(ns);id+=11){uint n=(uint)(ns<<24|id);Add(()=>vfs.ResolveNamespaced(n));}
        int archives=entries.Select(e=>e.SourcePath).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var expected=entries.Select(Single).ToArray();long opened=VfsArchiveHandles966.Opened;int next=-1,wrong=0;
        Task.WaitAll(Enumerable.Range(0,8).Select(_=>Task.Run(()=>{for(int at;(at=Interlocked.Increment(ref next))<2*entries.Count;)if(!entries[at%entries.Count].ReadAllBytes().AsSpan().SequenceEqual(expected[at%entries.Count]))Interlocked.Increment(ref wrong);})).ToArray());
        opened=VfsArchiveHandles966.Opened-opened;
        Require(entries.Count>300&&archives>=5,"enough real entries: "+entries.Count+" in "+archives);Require(wrong==0,"parallel reads differ: "+wrong);
        Require(opened<=8*archives,"handles opened: "+opened+" for "+2*entries.Count+" reads");
        Require(VfsArchiveHandles966.IdleHandles<=VfsArchiveHandles966.IdlePerArchive*archives,"idle handles are bounded: "+VfsArchiveHandles966.IdleHandles);
        VfsArchiveHandles966.ReleaseAll();Require(VfsArchiveHandles966.IdleHandles==0,"all handles released");
        foreach(var path in entries.Select(e=>e.SourcePath).Distinct(StringComparer.OrdinalIgnoreCase)){using var probe=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None);checks++;} // fails while any handle is open

        // A synthetic archive: short, changed, replaced and deleted files.
        string folder=Path.Combine(output,"archives966-"+Guid.NewGuid().ToString("N").Substring(0,8)),file=Path.Combine(folder,"A.ALF");Directory.CreateDirectory(folder);
        VfsEntry Entry(int offset,int length,bool keep=true){var i=new FileInfo(file);return new VfsEntry("A",VfsSourceKind.OriginalArchive,file,offset,length,(i.Length,i.LastWriteTimeUtc.Ticks),keep);}
        var first=Pattern(50000,1);File.WriteAllBytes(file,first);File.SetLastWriteTimeUtc(file,new DateTime(2026,1,1,0,0,1,DateTimeKind.Utc));
        var old=Entry(1000,20000);Require(old.ReadAllBytes().AsSpan().SequenceEqual(first.AsSpan(1000,20000)),"synthetic read");Require(VfsArchiveHandles966.IdleHandles==1,"the handle is kept");
        opened=VfsArchiveHandles966.Opened;for(int n=0;n<20;n++)Require(Entry(n*7,n).ReadAllBytes().AsSpan().SequenceEqual(first.AsSpan(n*7,n)),"length "+n);Require(VfsArchiveHandles966.Opened==opened,"and used again");
        string error="";try{Entry(40000,20000).ReadAllBytes();}catch(EndOfStreamException e){error=e.Message;}
        Require(error=="Short VFS read for A: 10000/20000 bytes.","short file refused: "+error);Require(VfsArchiveHandles966.IdleHandles==0,"a handle that failed is closed");
        Entry(0,10).ReadAllBytes();bool blocked=false;try{using var w=new FileStream(file,FileMode.Open,FileAccess.Write,FileShare.Read);}catch(IOException){blocked=true;}Require(blocked,"no writer while a handle is kept");
        // Replaced by another file of the same size: a fresh resolution sees the new stamp and reads the new bytes.
        var second=Pattern(50000,2);string other=Path.Combine(folder,"B.ALF");File.WriteAllBytes(other,second);File.SetLastWriteTimeUtc(other,new DateTime(2026,1,1,0,0,2,DateTimeKind.Utc));
        File.Delete(file);File.Move(other,file);
        Require(Entry(1000,20000).ReadAllBytes().AsSpan().SequenceEqual(second.AsSpan(1000,20000)),"a replaced archive is read again");Require(VfsArchiveHandles966.IdleHandles==1,"the old version's handles are closed");
        Require(old.ReadAllBytes().AsSpan().SequenceEqual(second.AsSpan(1000,20000)),"an entry of the old version reads the present file, as before 966");
        Require(Entry(1000,20000).ReadAllBytes().AsSpan().SequenceEqual(second.AsSpan(1000,20000))&&VfsArchiveHandles966.IdleHandles==1,"and keeps nothing");
        // Entries that must not be kept: a file that a user may edit.
        VfsArchiveHandles966.ReleaseAll();Require(Entry(5,100,false).ReadAllBytes().AsSpan().SequenceEqual(second.AsSpan(5,100))&&VfsArchiveHandles966.IdleHandles==0,"no handle without permission");
        File.WriteAllBytes(file,first);Require(Entry(5,100).ReadAllBytes().AsSpan().SequenceEqual(first.AsSpan(5,100)),"and the file could be written");
        // Release while a reader is at work: its handle is not kept afterwards.
        var lease=VfsArchiveHandles966.Rent(file,(new FileInfo(file).Length,new FileInfo(file).LastWriteTimeUtc.Ticks));VfsArchiveHandles966.ReleaseAll();VfsArchiveHandles966.Return(lease,true);Require(VfsArchiveHandles966.IdleHandles==0,"a handle in use closes after its read");
        // Deleting works while a handle is kept; the next read says so.
        var last=Entry(0,10);last.ReadAllBytes();File.Delete(file);VfsArchiveHandles966.ReleaseAll();bool missing=false;try{last.ReadAllBytes();}catch(FileNotFoundException){missing=true;}Require(missing,"a deleted archive is reported");
        Directory.Delete(folder);
        // Mod files never keep a handle.
        string mods=Path.Combine(output,"mods966-"+Guid.NewGuid().ToString("N").Substring(0,8));Directory.CreateDirectory(mods);string loose=Path.Combine(mods,"LOOSE966.BIN");File.WriteAllBytes(loose,first);
        var modded=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),mods,Path.Combine(output,"none-remaster966"));
        Require(modded.ReadAllBytes("LOOSE966.BIN").AsSpan().SequenceEqual(first)&&VfsArchiveHandles966.IdleHandles==0,"mod file read without a kept handle");
        using(new FileStream(loose,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}
        Console.WriteLine("ARCHIVES966 PASS checks="+checks+" entries="+entries.Count+" archives="+archives+" opened="+opened);
    }
}
