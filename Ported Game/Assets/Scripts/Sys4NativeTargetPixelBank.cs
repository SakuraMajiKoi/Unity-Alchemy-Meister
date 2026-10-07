#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
// Retained host output for reviewed kind1 A8R8G8B8 targets. Allocation and
// native draw/clear execution remain the render host's responsibility.
// No zero-filled content is inferred from an allocation or a222 submission.
internal sealed class Sys4NativeTargetPixelBank
{
    internal sealed class Pixels
    {
        private readonly byte[] bytes;
        internal ReadOnlySpan<byte> Bytes=>bytes;
        internal int Width {get;}
        internal int Height {get;}
        internal Pixels(int width,int height,ReadOnlySpan<byte> source)
        {Width=width;Height=height;bytes=source.ToArray();}
        private Pixels(int width,int height)
        {Width=width;Height=height;bytes=new byte[checked(width*height*4)];}
        internal static Pixels PrepareTransparent(int width,int height)=>new Pixels(width,height);
    }
    internal sealed class Lease
    {
        internal readonly Sys4NativeTargetPixelBank Owner;
        internal readonly Sys4TextureRecord Target;
        internal readonly long ContentVersion;
        internal Lease(Sys4NativeTargetPixelBank owner,Sys4TextureRecord target,long version)
        {Owner=owner;Target=target;ContentVersion=version;}
    }
    private sealed class Entry
    {
        internal Sys4TextureRecord Target;
        internal long Version;
        internal Pixels? Contents;
        internal Pixels? PreparedClear;
        internal Entry(Sys4TextureRecord target)=>Target=target;
    }
    private readonly Sys4RenderState records;
    private readonly Dictionary<int,Entry> entries=new Dictionary<int,Entry>();
    internal int PublicationCount {get;private set;}
    internal int ExplicitClearCount {get;private set;}
    internal Sys4NativeTargetPixelBank(Sys4RenderState records)=>this.records=records;

    private bool TargetCurrent(Sys4TextureRecord target)=>
        records.TryGetTexture(target.Id,out var current)&&ReferenceEquals(target,current)&&
        ReferenceEquals(target.Lifetime,current.Lifetime)&&target.Generation==current.Generation;
    internal Lease Acquire(int id)
    {
        if(!records.TryGetTexture(id,out var target)||target.Kind!=1||target.SourceId!=null||
            target.Width<=0||target.Height<=0)
            throw new InvalidOperationException("Prepared native target requires reviewed positive kind1 retained allocation.");
        _=checked(target.Width*target.Height*4);
        if(!entries.TryGetValue(id,out var entry)||!TargetCurrent(entry.Target))
            entries[id]=entry=new Entry(target);
        return new Lease(this,target,entry.Version);
    }
    internal bool IsCurrent(Lease lease)=>ReferenceEquals(lease.Owner,this)&&TargetCurrent(lease.Target)&&
        entries.TryGetValue(lease.Target.Id,out var entry)&&ReferenceEquals(entry.Target,lease.Target)&&
        entry.Version==lease.ContentVersion;
    internal bool TryReadCurrent(int id,out Pixels? pixels)
    {
        pixels=null;
        if(!entries.TryGetValue(id,out var entry))return false;
        if(!TargetCurrent(entry.Target)){entries.Remove(id);return false;}
        pixels=entry.Contents;
        return pixels!=null;
    }
    // Publish a complete owned result after native backend execution. New
    // content is immutable; previously captured Pixels stay valid snapshots.
    internal bool Publish(Lease lease,ReadOnlySpan<byte> rgba)
    {
        if(!IsCurrent(lease))return false;
        var target=lease.Target;
        if(rgba.Length!=checked(target.Width*target.Height*4))
            throw new ArgumentException("Native target output dimensions differ from retained allocation.");
        var entry=entries[target.Id];
        var version=checked(entry.Version+1);
        var pixels=new Pixels(target.Width,target.Height,rgba);
        entry.Contents=pixels;entry.Version=version;PublicationCount++;
        return true;
    }
    internal bool Publish(Lease lease,byte[] rgba)=>Publish(lease,rgba.AsSpan());
    // Explicit host handoff only. Legacy VM/222 paths do not invoke this.
    // Retained snapshots consume immutable record payloads, never the live bank.
    internal bool PublishToRenderer(Lease lease)
    {
        if(!IsCurrent(lease))return false;
        var entry=entries[lease.Target.Id];
        if(entry.Contents==null)return false;
        if(!records.TryPublishNativeTargetPixels(entry.Target,entry.Contents,out var published))return false;
        entry.Target=published;return true;
    }
    // Call only after the host actually executes native20E/00477AC0 clear.
    // This invalidates previously captured writes even without reallocation.
    // Preparation is separate: repeated clears allocate/copy no pixel buffers.
    internal bool PrepareTransparentClear(Lease lease)
    {
        if(!IsCurrent(lease))return false;
        var entry=entries[lease.Target.Id];
        if(entry.PreparedClear==null)
            entry.PreparedClear=Pixels.PrepareTransparent(lease.Target.Width,lease.Target.Height);
        return true;
    }
    internal bool PublishExplicitTransparentClear(Lease lease)
    {
        if(!IsCurrent(lease))return false;
        var target=lease.Target;
        var entry=entries[target.Id];
        var version=checked(entry.Version+1);
        var pixels=entry.PreparedClear??throw new InvalidOperationException("Native transparent clear pixels must be prepared before publication.");
        entry.Contents=pixels;entry.Version=version;ExplicitClearCount++;
        return true;
    }
    internal void RetireInvalidEntries()
    {
        var retired=new List<int>();
        foreach(var pair in entries)if(!TargetCurrent(pair.Value.Target))retired.Add(pair.Key);
        foreach(var id in retired)entries.Remove(id);
    }
}
}
