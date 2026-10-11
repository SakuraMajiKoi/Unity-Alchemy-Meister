# Native PCM, SE and WavePCM routes494–496

All routes run on the shared physical Sound (490–492) with no production installation (factory off). Automation uses an explicit **diagnostic mute** profile: every secondary buffer is held at `DSBVOLUME_MIN`; native attenuation requests are recorded, and their DirectSound range result follows the491-verified contract. This is a labelled automation boundary,not native behavior.

## PCM494 (`0046DF70`)

`0046DF70` requires PCM bindings `+538` (Sound) and `+53C` (resource manager);flat or packed word selection;`+40C`=mode;`0044EAB0` with **ECX=`+53C` resource manager** and auxiliary `+408` music control;`Sound.0048AF80(11,+53C,resource)` then `0048AAE0(11,mode)`. `0044EAB0` plain IDs (top byte0) index zero-based archive rows and throw natively when out of range;namespaced IDs use an unrecovered output argument (`native-44eab0.txt`). `Sys4NativeVfsPcmCatalog` implements plain IDs only (others reject);`Sys4NativeDirectSoundPcmSound` adapts `ISys4NativePcmSound` to the bank (`0048B2F0/0048ACD0/0048AF80/0048AAE0/AB80/ABF0/ADA0`). An earlier 494 run asserted the auxiliary argument was the resource manager;disassembly disproved it and the check was removed (plain-ID results unaffected;corrected run retained in496).

Decode context per thread: native prefill runs on the main thread, refills on the `0048A570` worker (CW `0x027F`,actual476/370). The factory decoder selects the codec context per call (worker 53;main `MainThreadPrecision`, else the codec's constructed context). Real `BGM036.OGG` (authored word35;stereo,352800-byte ring):the full physical ring after the first worker refill equals an offline decode with main PC24 prefill then worker53,and differs from an all-24 sequence (the check discriminates). This verifies the implemented context model,not an independent native observation of BGM036.

## SE495 (engine `+1401C`)

`00415A20` binds SE and voice through `0048A0B0(context,sound,resources)`:`+408`=Sound(`+4638`),`+40C`=resource manager(`+A0700`),`+410`=boot argument2. Constructor `00489FB0` zeroes bindings and identity `+4BC[13]`,sets enable `+414`=1. `0xB4`→`0041E250`(progress5)→`0048A0E0(channel,soundId)`: unbound returns1;`0044EAB0` on `+40C` with `+410`;`0048AF80` on `+408`;failure closes the resource and throws;success stores identity. `0xB5`/`0xBA`→`0048A1A0(channel,0/1)` start when bound and `+414`≠0. `0xB6`→`0048A1D0` unload(`0048ADA0`) and identity clear. `Sys4NativeSeManager` implements these;`Sys4AudioState.AttachNativeSe` forwards VM `0xB4/B5/BA/B6` while keeping mirror counts;native SE/Sound state rejects save until persistence exists.

## WavePCM496 (`004901F0`,vtable `00583268`)

RIFF payloads use `WavePCM` (0x242C bytes):Initialize `004903D0` acquires the resource,records entry offset `+2420`,opens **winmm MMIO** on the handle,descends `RIFF/WAVE`(0x20),`fmt `(0x10,read into `+40C`),ascends,descends `data`(`+2414=+2418`=size),releases and returns the fmt pointer;failures log,close the resource and return NULL. Decode `00490600` reads ≤0x2000 into `+410`,length `+2410`,returns1 until the remainder reaches zero;the final chunk returns0 **with data** after reset `004901A0` (frees fmt,`mmioClose(MMIO_FHOPEN)`). Rewind `004902D0` resets,seeks to `+2420`,re-initializes. Getters `00490280` (duration ms) and `004902B0` (fmt+8). Destructor `00490360` resets and closes the resource;native `0044ED50` on a closed entry logs and returns0.

`Sys4NativeWavePcm` runs the **real winmm code** through a custom MMIO I/O procedure reading via the acquired native resource cursor. `MMIOINFO` is byte packed (`mmsystem.h` pshpack1;x64 size100). Oracle: real winmm DOS procedure on a read-only handle of the entry's source archive positioned at the entry offset — the exact native I/O mode — plus an independent managed chunk walk. All 11 `SE*.WAV` resources:fmt bytes,data size and every decoded byte equal;0x2000 chunking,final status0,post-EOF0/length0,rewind replay,single close. Sound effects only;no voices/scene content;hashes only. 64-bit winmm ignores a misaligned handle;native-mode oracle works once packing is correct.

The channel,device and bank accept the raw fmt (`Sys4NativeRawWaveFormat`):`48BB00` reads fmt+8/+0xE,DirectSound receives the fmt bytes (zero tail to18 bytes stands in for unspecified heap bytes;PCM ignores cbSize). AOGG (`0046CC50`) remains unimplemented and rejects.

## Evidence and failures

`Test-NativeSe496.ps1` runs WavePCM,PCM and SE probes twice each in Unity6000.5.8f1 with identical observations;Tier2 reruns of489/490/491/492 follow each shared-owner change. Retained:`348e93f61f46e411ce812943` (SE020 is RIFF),`6ddecc860d2a21d4297bea0f` (memory-file oracle),`bfe29589fc8c1f4dfaf3941a` (MMIOINFO packing),`5794f5d070be564be7471cbe` (Tier2 compile list lacked WavePCM). Not covered:AOGG,namespaced resources,voice manager(`+14500`),SE/voice enable writers,canonical TITLE execution past `0xB4@220`,persistence,audible/user acceptance. **C3 OPEN;C4 gated.**
