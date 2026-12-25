#nullable enable
using System;

namespace Kamidori.Scripting
{
// Voice manager (engine+14500). 00415A20 binds it at 00415D93 with the same
// context, Sound (+408) and catalog (+40C) as the sound effect manager, directly
// after that one. Its fields +414/+418/+430/+434 are in Sys4VoiceTextPlaybackState,
// which holds the order of 0048FF60; this class owns the resource and channel 12.
internal sealed class Sys4NativeVoiceManager
{
    internal const int Channel=12;
    private ISys4NativePcmSound? sound408;private ISys4NativePcmCatalog? resources40C;private object? context410;
    internal bool Bound=>sound408!=null&&resources40C!=null;
    internal bool IsBoundTo(ISys4NativePcmSound sound)=>resources40C!=null&&ReferenceEquals(sound408,sound);
    // Host only: the voice whose load runs now; its decoded start may have been prepared ahead.
    internal int? Loading{get;private set;}
    // 0048A0B0 stores the three pointers.
    internal void Bind(object? context,ISys4NativePcmSound? sound,ISys4NativePcmCatalog? resources)
    {context410=context;sound408=sound;resources40C=resources;}
    // 0048FF91..0048FFFE: open, then load. A result other than 1 closes the resource and throws 10007. The open can throw itself.
    internal void OpenAndLoad(int id,Action<int>? opened)
    {
        int size=id;var resource=resources40C!.Resolve(context410,unchecked((uint)id),ref size);opened?.Invoke(id); // 0044EAB0
        Loading=id;
        try
        {
            if(sound408!.LoadChannel(Channel,resources40C,resource)==1)return; // 0048AF80
            (resource as ISys4NativeResourceHandle)?.Close(); // 0044ED50
        }
        finally{Loading=null;}
        throw new NotSupportedException("Native voice load of "+id+" throws 10007 after closing its resource.");
    }
    internal int Start(int mode)=>sound408!.StartChannel(Channel,mode); // 0048AAE0
}
}
