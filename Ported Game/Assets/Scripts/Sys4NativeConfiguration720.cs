#nullable enable
using System;

namespace Kamidori.Scripting
{
//One effective setting cell, with an optional opaque, independently owned INI
//input. Import does not invent values for other native configuration entries.
//No path, stream, writer, host callback or active-session owner is retained.
internal sealed class Sys4NativeConfiguration720
{
    private Sys4NativeSettings710? input;
    internal int ReadTextSkipValue {get;private set;}
    internal bool RestoreInputBound=>input!=null;
    internal bool RestoreReadTextSkipKnown {get;private set;}
    internal int InputEntryCount=>input?.Entries.Length??0;
    internal Sys4NativeSoundInput724? SoundInput724 {get;private set;}
    internal void PrepareSoundInput724(Sys4NativeSoundPreferenceSnapshot923? preferences923=null)
    {
        if(input==null||SoundInput724!=null)throw new InvalidOperationException("Sound input needs one bound settings input.");
        var prepared=Sys4NativeSoundInput724.Read(input);
        SoundInput724=preferences923==null?prepared:preferences923.Apply(prepared);
    }

    internal void BindInput(ReadOnlySpan<byte> bytes,int maximumBytes)
    {
        if(input!=null)throw new InvalidOperationException("Native settings input is already bound.");
        if(maximumBytes<0||bytes.Length>maximumBytes)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        //Read copies input bytes and validates the admitted710 grammar before
        //publication. Other values stay opaque, not applied as guessed defaults.
        var prepared=Sys4NativeSettings710.Read(bytes);
        input=prepared;
    }
    internal bool TryCopyInputValue(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,out byte[] value)
    {
        if(input!=null&&input.TryGet(section,key,out var bytes)){value=bytes.ToArray();return true;}
        value=Array.Empty<byte>();return false;
    }
    internal void SetReadTextSkip(int value){ReadTextSkipValue=value;}
    internal void MarkRestoreReadTextSkipKnown()
    {
        if(input==null)throw new InvalidOperationException("Restoration settings input is unbound.");
        RestoreReadTextSkipKnown=true;
    }
}
}
