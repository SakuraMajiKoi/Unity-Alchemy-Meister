# Canonical Sound boot492

Registry constructor `00471270` registers `sound:Sound`,`sound:UseDirectSound`,`sound:UseDirectSoundEmuration` and `sound:DirectSoundCooperativeLevel`,each default **1** (raw disassembly `004712F1..00471414`);`00472530` overwrites only present stored integers. `Sys4NativeSoundPreferences.Resolve` follows the existing window-preference pattern;the caller owns the stored source.

Boot `00415A20` calls `00406980(window)` at `00415CF4` (export `NativeFont288ConfigurationEvidence/function-00415A20.txt`),before the `0048A0B0` bindings and the `0048B2F0` base-volume call at `00415E65`. `00406980` (pinned `NativeSound365Bootstrap/function-00406980.txt`,arguments read from pushes):

- `sound:Sound==0` → engine`+4B70` (=Sound`+4638`+`538`) =1,return1.
- `sound:UseDirectSound!=1` → return1 with no device and no suppression.
- `0048A710` failure → `004062A0(window,005752A0)` and return0.
- `0048A7B0(window,sound:DirectSoundCooperativeLevel,sound:UseDirectSoundEmuration)`;so Sound`+420` holds the emulation setting. Success returns1.
- Failure → `MessageBoxA(window,…,MB_OKCANCEL|MB_ICONINFORMATION)`,engine`+A5198 &= 0xFEFFFFFF`,on IDOK write `sound:Sound=0`,then`+4B70=1`,return1.

`Sys4NativeSoundBoot.Run` implements this through `ISys4NativeSoundBootHost`;the native modal prompt is a host callback (in-game presentation), never a desktop MessageBox in automation. `SoundBoot492Compared` passes twice on real System32 DirectSound:defaults/overrides,all branches,cooperative levels1/0/2→DirectSound2/3/1 with `+420`=1,and the NULL-window bootstrap failure order for both prompt answers (logged `SetCooperativeLevel` failure,no events/worker,device released on retirement). Observation:a destroyed HWND is accepted by DirectSound on this host (retained oracle failure `d7b82d8617726ecb13451430`). Library-load failure is not reproducible here.

Not covered: canonical engine boot/GameSession activation,Unity player execution,live main-thread precision binding,engine flag `+A5198` meaning,persistence and audible content. **C3 OPEN;C4 gated.**
