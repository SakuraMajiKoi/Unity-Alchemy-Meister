#nullable enable
using System;

namespace Kamidori.Scripting
{
// Music base (engine +A4C2C, vtable 0057E3A8) backend dispatch. Every music operation calls through
// [+434+4*sel] with sel = +408 (engine +A5034). Constructor 00469BE0 (CombatC3Animated/AudioInitialization/
// function-00469c00.txt) points +428/+42C/+430 at ONE shared 0x53C null backend (0046AC10, vtable 0057E35C,
// +538=0) and +434/+438/+43C at backends 0 (00404100), 1 (004663A0) and PCM (0046DD50). So sel-3 (the
// disabled form written by 004083C0) reaches the shared null backend. Null vtable 0057E35C, read from age.exe
// 977923a7 (Doc/Game Systems/SoundSettingDispatch-Claude-2026-10-19.md): +4 stop 0046DE40 (return 1), +8 start
// 00469B30 (return 1), +14 00469B40 (+538=v), +18 00469B60 (return +538), +1C 00404170 (return 1), +24 00469B70
// (+538=v), +28 00403200 (return 0). Slot meanings follow the fade exports 00469F80/0046A0C0/00469E70.
// 00469DF0 first writes the paired backend slot (+14), then the current one. Kept separate from the
// current-backend operations so recorded wrappers can journal it in order.
internal interface ISys4NativePairedMusicVolume
{
    bool HasPairedVolume { get; }
    void SetPairedVolume(int volume);
}

internal sealed class Sys4NativeNullMusicBackend : ISys4NativeBgmFadeBackend
{
    internal int Field538 { get; private set; }
    public int ReadStoredBaseVolume() => Field538;
    public void SetBaseAndPhysicalVolume(int volume) => Field538 = volume;
    public void StoreBaseVolume(int volume) => Field538 = volume;
    public void ApplyPhysicalVolume(int volume) { }
    public void Start(int soundId, int loopMode) { }
    public bool IsPlaying() => false;
    public void Stop() { }
}

internal sealed class Sys4NativeMusicBackends : ISys4NativeBgmFadeBackend, ISys4NativePairedMusicVolume
{
    private readonly ISys4NativeBgmFadeBackend pcm;
    internal Sys4NativeNullMusicBackend Null { get; } = new();
    internal int Selector408 { get; set; }
    internal ISys4NativeBgmFadeBackend Pcm952 => pcm;

    internal Sys4NativeMusicBackends(ISys4NativeBgmFadeBackend pcm, int selector)
    {
        this.pcm = pcm ?? throw new ArgumentNullException(nameof(pcm));
        Selector408 = selector;
    }

    // [+434+4*sel]: sel2 PCM, sel-3..-1 the shared null backend. Backends 0 and 1 are not implemented.
    private ISys4NativeBgmFadeBackend Slot(int sel) => sel switch
    {
        Sys4NativeStartupSoundConfig.PcmMusicSelector => pcm,
        -3 or -2 or -1 => Null,
        _ => throw new NotSupportedException("Native music backend slot " + sel + " is not implemented."),
    };
    private ISys4NativeBgmFadeBackend Current => Slot(Selector408);

    // 00469DF0 (CombatC3Animated/BgmConfiguredVolume/function-00469df0.txt): the paired slot
    // ([+440+4*sel] when sel<0, else [+428+4*sel]) slot+14; the caller then sets the current backend slot+14.
    public bool HasPairedVolume => true;
    public void SetPairedVolume(int volume) =>
        Slot(Selector408 < 0 ? Selector408 + 3 : Selector408 - 3).SetBaseAndPhysicalVolume(volume);

    public int ReadStoredBaseVolume() => Current.ReadStoredBaseVolume();
    public void SetBaseAndPhysicalVolume(int volume) => Current.SetBaseAndPhysicalVolume(volume);
    public void StoreBaseVolume(int volume) => Current.StoreBaseVolume(volume);
    public void ApplyPhysicalVolume(int volume) => Current.ApplyPhysicalVolume(volume);
    public void Start(int soundId, int loopMode) => Current.Start(soundId, loopMode);
    public bool IsPlaying() => Current.IsPlaying();
    public void Stop() => Current.Stop();
}
}
