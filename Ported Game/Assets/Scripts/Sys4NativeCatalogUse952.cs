#nullable enable
using System;

namespace Kamidori.Scripting
{
// Live owner of the catalog flags in shared SAVE.DAT, the native file database
// at VM+A0700. A flag says only "this resource was opened at least once".
//  44DEF0 allocates one zeroed word per SYS4INI entry (VM+A0B0C) and one per
//         entry of each append index (VM+A3B3C, 256 lengths at VM+A3B40).
//  44EAB0 opens a numbered resource and calls 44DB20, which stores
//         x=id*53D6F99-4F4F4F50 (append: id is the local part) and the low
//         16 bits of x encrypted. The stored value is thus fixed by the ID.
//  40CBB0 loads nonzero stored values at startup; 40C7C0 writes all of them.
// Nothing in the reviewed code clears a flag. Game thread only.
internal sealed class Sys4NativeCatalogUse952
{
    internal const string RootName="SYSTEM4.BIN"; //48F110@48FD43 opens the root script through40E6B0.
    private readonly bool[] used;private readonly int baseCount;private readonly int[] start,length;
    internal readonly Sys4NativeCatalogKey952 Key;private readonly int rootId;
    internal int BaseCount=>baseCount;internal int ExtendedCount=>used.Length-baseCount;
    internal int UsedCount{get;private set;}
    // Set when an open lay outside the known layout; the save is then refused.
    internal string? Refusal{get;private set;}
    private Sys4NativeCatalogUse952(int baseCount,int[] lengths,int rootId,Sys4NativeCatalogKey952 key,bool[]? copy=null)
    {
        this.baseCount=baseCount;length=(int[])lengths.Clone();start=new int[0x100];int at=baseCount;
        for(int n=0;n<0x100;n++){start[n]=at;at=checked(at+length[n]);}
        used=copy??new bool[at];this.rootId=rootId;Key=key;
    }
    // rootId: the last SYS4INI entry named SYSTEM4.BIN, as the name lookup finds it.
    internal static Sys4NativeCatalogUse952 Create(int baseEntries,ReadOnlySpan<int> appendEntries,int rootId,Sys4NativeCatalogKey952 key)
    {
        const Sys4NativeSharedField952 F=Sys4NativeSharedField952.CatalogLayout;
        Sys4NativeSharedRefusal952.Require(baseEntries>0&&baseEntries<=0x1000000&&appendEntries.Length==0x100&&appendEntries[0]==0,F,"needs the base entry count and 256 append counts, the first zero");
        foreach(int n in appendEntries)Sys4NativeSharedRefusal952.Require(n>=0&&n<=0x1000000,F,"an append count is out of range");
        Sys4NativeSharedRefusal952.Require((uint)rootId<(uint)baseEntries,F,"the root script is not a base entry");
        return new Sys4NativeCatalogUse952(baseEntries,appendEntries.ToArray(),rootId,key??throw new ArgumentNullException(nameof(key)));
    }
    internal static Sys4NativeCatalogUse952 FromInstallation(Kamidori.Vfs.LegacyGameVfs vfs,byte[] index,Sys4NativeCatalogKey952 key)
    {
        if(vfs==null||index==null)throw new ArgumentNullException();
        var entries=Kamidori.Vfs.Sys4IndexReader.Read(index).Entries;int root=-1;
        for(int n=0;n<entries.Count;n++)if(string.Equals(entries[n].Name,RootName,StringComparison.OrdinalIgnoreCase))root=n;
        Sys4NativeSharedRefusal952.Require(entries.Count==vfs.ArchiveEntryCount,Sys4NativeSharedField952.CatalogLayout,"the index and the mounted catalog differ");
        var append=new int[0x100];foreach(int ns in vfs.MountedAppendNamespaces)append[ns]=vfs.AppendEntryCount952(ns);
        return Create(entries.Count,append,root,key);
    }
    internal static uint Flag(int localId)=>unchecked((uint)localId*0x53D6F99u-0x4F4F4F50u)&0xffff;
    private int Position(int id)
    {
        int ns=(int)((uint)id>>24),local=id&0xffffff;
        if(ns==0)return local<baseCount?local:-1;
        return local<length[ns]?start[ns]+local:-1;
    }
    internal void Mark(int id)
    {
        int at=Position(id);
        if(at<0){Refusal??="an opened resource lies outside the catalog";return;}
        if(!used[at]){used[at]=true;UsedCount++;}
    }
    internal void MarkRoot(string logicalName){if(string.Equals(logicalName,RootName,StringComparison.OrdinalIgnoreCase))Mark(rootId);}
    internal bool IsUsed(int id){int at=Position(id);return at>=0&&used[at];}
    // Same process, other candidate VM: same key, independent set.
    internal Sys4NativeCatalogUse952 Copy()=>new Sys4NativeCatalogUse952(baseCount,length,rootId,Key,(bool[])used.Clone()){UsedCount=UsedCount,Refusal=Refusal};
    internal bool Matches(Sys4NativeCatalogUse952 other)
    {
        if(!ReferenceEquals(Key,other.Key)||UsedCount!=other.UsedCount||Refusal!=other.Refusal||used.Length!=other.used.Length||baseCount!=other.baseCount)return false;
        for(int n=0;n<used.Length;n++)if(used[n]!=other.used[n])return false;return true;
    }

    // 40CBB0 into a fresh catalog. Native would accept any stored value and
    // would replace the 256 lengths by the stored ones; a value or a layout that
    // the writer could not have produced for this installation is refused.
    internal void Load(Sys4NativeSharedCatalog952 stored)
    {
        const Sys4NativeSharedField952 L=Sys4NativeSharedField952.CatalogLayout,F=Sys4NativeSharedField952.CatalogFlags;
        if(UsedCount!=0||Refusal!=null)throw new InvalidOperationException("Stored catalog flags need the fresh catalog.");
        Sys4NativeSharedRefusal952.Require(stored.Base.Length==baseCount,L,"the file has "+stored.Base.Length+" base entries, the installation "+baseCount);
        // Without append entries the native loader keeps the installed lengths.
        bool extended=stored.Extended.Length!=0;
        if(extended)for(int n=0;n<0x100;n++)Sys4NativeSharedRefusal952.Require(stored.Selectors[n]==(uint)length[n],L,"append "+n+" has "+stored.Selectors[n]+" entries in the file, the installation "+length[n]);
        for(int n=0;n<baseCount;n++)Take(stored.Base[n],n,n);
        if(extended)for(int ns=0;ns<0x100;ns++)for(int n=0;n<length[ns];n++)Take(stored.Extended[start[ns]-baseCount+n],n,start[ns]+n);
        void Take(uint flag,int local,int at)
        {
            if(flag==0)return;
            Sys4NativeSharedRefusal952.Require(flag==Flag(local),F,"a stored value does not belong to its resource");
            used[at]=true;UsedCount++;
        }
    }
    // A used resource whose 16-bit value is zero is stored as zero, as natively.
    internal Sys4NativeSharedCatalog952 Capture()
    {
        var flags=new uint[baseCount];var extended=new uint[ExtendedCount];var selectors=new uint[0x100];
        for(int n=0;n<baseCount;n++)if(used[n])flags[n]=Flag(n);
        for(int ns=0;ns<0x100;ns++){selectors[ns]=(uint)length[ns];for(int n=0;n<length[ns];n++)if(used[start[ns]+n])extended[start[ns]-baseCount+n]=Flag(n);}
        return new Sys4NativeSharedCatalog952(flags,extended,selectors);
    }
}
}
