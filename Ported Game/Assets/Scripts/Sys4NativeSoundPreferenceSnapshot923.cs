#nullable enable
using System;
using System.IO;
using System.Text;

namespace Kamidori.Scripting
{
// Immutable observation of the existing native stored-configuration writes,
// not another settings owner or a disk writer. C6/1BA source contracts:662.
internal sealed class Sys4NativeSoundPreferenceSnapshot923
{
    private readonly ISys4NativeSoundSettings? owner;
    private readonly Sys4NativeSoundInput724? storedInput;
    private readonly (string Key,int Value)[] writes;
    private Sys4NativeSoundPreferenceSnapshot923(ISys4NativeSoundSettings? owner,(string Key,int Value)[] writes)
    {this.owner=owner;this.writes=writes;storedInput=(owner as Sys4NativeSoundSettings)?.StoredInput923;}
    internal static Sys4NativeSoundPreferenceSnapshot923 Capture(ISys4NativeSoundSettings? owner,int maximumBytes)
    {
        if(maximumBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        if(owner!=null&&owner is not Sys4NativeSoundSettings)
            throw new NotSupportedException("Current sound preferences require the canonical stored-configuration owner.");
        var source=(owner as Sys4NativeSoundSettings)?.StoredWrites;
        int count=source?.Count??0;
        // At least one Int32 per entry; bound allocation before copying.
        if(count>maximumBytes/sizeof(int))throw new InvalidDataException("Sound preference observation exceeds host budget.");
        var copy=new (string Key,int Value)[count];long bytes=0;
        for(int i=0;i<count;i++)
        {
            var entry=source![i];
            if(!KnownKey(entry.Key))throw new NotSupportedException("Unadmitted current sound preference key.");
            bytes+=sizeof(int)+Encoding.UTF8.GetByteCount(entry.Key);
            if(bytes>maximumBytes)throw new InvalidDataException("Sound preference observation exceeds host budget.");
            copy[i]=entry;
        }
        var snapshot=new Sys4NativeSoundPreferenceSnapshot923(owner,copy);
        snapshot.RequireUnchanged(owner);return snapshot;
    }
    private static bool KnownKey(string key)=>key is "sound_Music" or "sound_SE" or "sound_Voice" or
        "sound_Volume0" or "sound_Volume1" or "sound_Volume2" or "sound_Volume3" or "sound_Volume4";
    internal Sys4NativeSoundInput724 Apply(Sys4NativeSoundInput724 input)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        // The independently owned effective input survives subsequent loads
        // even when the reconstructed owner has made no new C6 writes yet.
        var result=storedInput??input;
        foreach(var entry in writes)result=result.WithStoredWrite923(entry.Key.Substring("sound_".Length),entry.Value);
        return result;
    }
    internal void RequireUnchanged(ISys4NativeSoundSettings? current)
    {
        if(!ReferenceEquals(current,owner))throw new InvalidOperationException("Current sound preference owner changed during reconstruction.");
        var source=(current as Sys4NativeSoundSettings)?.StoredWrites;
        if(!ReferenceEquals(storedInput,(current as Sys4NativeSoundSettings)?.StoredInput923))
            throw new InvalidOperationException("Current stored sound input changed during reconstruction.");
        if((source?.Count??0)!=writes.Length)throw new InvalidOperationException("Current sound preferences changed during reconstruction.");
        for(int i=0;i<writes.Length;i++)
            if(source![i]!=writes[i])throw new InvalidOperationException("Current sound preference write changed during reconstruction.");
    }
}
}
