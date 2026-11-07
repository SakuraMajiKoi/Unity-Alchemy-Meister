#nullable enable
using System;

namespace Kamidori.Scripting
{
// 00471270 registers sound:Sound, sound:UseDirectSound, sound:UseDirectSoundEmuration
// and sound:DirectSoundCooperativeLevel with default1;00472530 overwrites only
// present stored integers. Caller owns the stored source and its replay.
internal readonly struct Sys4NativeSoundPreferences
{
    internal readonly int Sound, UseDirectSound, UseDirectSoundEmuration, CooperativeLevel;
    internal Sys4NativeSoundPreferences(int sound, int useDirectSound, int emulation, int cooperativeLevel)
    { Sound = sound; UseDirectSound = useDirectSound; UseDirectSoundEmuration = emulation; CooperativeLevel = cooperativeLevel; }
    internal static Sys4NativeSoundPreferences Resolve(Func<string, int?> readStored)
    {
        if (readStored == null) throw new ArgumentNullException(nameof(readStored));
        return new Sys4NativeSoundPreferences(readStored("sound:Sound") ?? 1, readStored("sound:UseDirectSound") ?? 1,
            readStored("sound:UseDirectSoundEmuration") ?? 1, readStored("sound:DirectSoundCooperativeLevel") ?? 1);
    }
    //464C70/vtable+24 applies persisted472530 after473780 authored settings
    //and before415A20/406980. Only all-present originalINI profiles admitted;
    //missing keys require effective authored/default state, not Resolve(null).
    internal static Sys4NativeSoundPreferences FromCompleteStoredInput726(Sys4NativeSoundInput724 input)
    {
        if(input==null)throw new ArgumentNullException(nameof(input));
        int Read(string key)=>input.TryRead(key,out int value)?value:throw new InvalidOperationException("Incomplete stored Sound boot preference: "+key);
        return new Sys4NativeSoundPreferences(Read("Sound"),Read("UseDirectSound"),Read("UseDirectSoundEmuration"),Read("DirectSoundCooperativeLevel"));
    }
}

// Host-owned native boot side effects. The failure prompt is a native modal
// MessageBoxA(MB_OKCANCEL|MB_ICONINFORMATION); hosts present it in-game and
// return true for IDOK. Automation supplies a deterministic answer.
internal interface ISys4NativeSoundBootHost
{
    void ReportLibraryFailure(IntPtr window); // 004062A0 with message 005752A0.
    bool ConfirmDisableAfterBootstrapFailure(IntPtr window);
    void ClearEngineFlag24(); // engine+A5198 &= 0xFEFFFFFF; meaning unassessed.
    void WriteStored(string key, int value); // registry +0xC writer.
}

internal static class Sys4NativeSoundBoot
{
    //00406980(window). Returns its native result; disabled paths still return1.
    internal static int Run(Sys4NativeSoundBankProtocol protocol, Sys4NativeDirectSoundBank bank,
        Sys4NativeSoundPreferences preferences, IntPtr window, ISys4NativeSoundBootHost host)
    {
        if (protocol == null) throw new ArgumentNullException(nameof(protocol));
        if (bank == null) throw new ArgumentNullException(nameof(bank));
        if (host == null) throw new ArgumentNullException(nameof(host));
        if (preferences.Sound != 0)
        {
            if (preferences.UseDirectSound != 1) return 1;
            if (bank.LoadLibrary() != 1) { host.ReportLibraryFailure(window); return 0; }
            if (bank.Bootstrap(window, preferences.CooperativeLevel, preferences.UseDirectSoundEmuration) == 1) return 1;
            bool confirmed = host.ConfirmDisableAfterBootstrapFailure(window);
            host.ClearEngineFlag24();
            if (confirmed) host.WriteStored("sound:Sound", 0);
        }
        protocol.Disabled538 = 1; // engine+4B70 is Sound(+4638)+538.
        return 1;
    }
}
}
