# Engine boot 00415A20 Sound slice and owner map493

Evidence inventory only; no runtime change. Pinned export `Tools/Artifacts/CombatC3Animated/NativeFont288ConfigurationEvidence/function-00415A20.txt` (26 direct calls,38 indirect sites). Other existing exports of the same function: `NativeStartup351CatalogCaller/function-00415a20.txt`,`NativeVoiceBinding153/function-00415a20.txt`. The canonical startup VM is `Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.TestAdvStartup` (through title362);it currently owns no Sound.

Direct call order (first occurrence) with existing owners. Inventory produced by a bounded read-only `claude-haiku-5-5` review and spot-checked by the primary (call count,`0046DE80` managed backend,`00406910` gamepad helper,`0048A0B0` docs);the review omitted caller-side startup exports, corrected above. Roles are as recorded in existing docs,not re-verified here.

| Call site | Callee | Existing evidence / owner |
| --- | --- | --- |
| 00415A7F… | 0055818F (×3),004034E0 (×3) | CRT/allocation and engine log helper;no dedicated contract |
| 00415BF4 | 00413DC0 | font cache rebuild;`Sys4NativeDecoratedGlyphCache`/`Sys4PreparedNativeDirectText` |
| 00415C79 | 00458C10 | NativeFont259/275 exports;evidence only |
| 00415CB1 | 00433B30 | no evidence |
| 00415CC2 | 004063E0 | window/device initializer;`Sys4NativeWindowInitialization`;device creation via 00477C20→00476E80 inside its flag-bit1 branch |
| 00415CE8 | 00406910 | gamepad detection helper (ConfigurationGamepadParity) |
| 00415CF4 | 00406980 | **Sound boot492** `Sys4NativeSoundBoot` |
| 00415D1A | 00469DB0 | NativeSound365Bindings;evidence only |
| 00415D4B | 0046DE80 | PCM backend bindings;`Sys4NativePcmBgmBackend` |
| 00415D62,00415D93 | 0048A0B0 | voice/PCM manager binding to shared Sound;evidence only |
| 00415DD5 | 0048B2B0 | no evidence |
| 00415DFD | 004087B0 | movie category1 update (CombatMovieAudioWorkerUpdates) |
| 00415E25 | 00407C40 | movie category2 update |
| 00415E52,00415E91 | 00406F80 | category volume propagation;`Sys4MovieAudioPropagation` |
| 00415E65 | 0048B2F0 | **base gain491** `Sys4NativeSoundBankProtocol.SetBaseAndPhysicalVolume` |
| 00415F77 | 00405260 | no evidence |
| 00415F90 | 00477310 | configured pivot/window offset owner;evidence only |
| 00415FE7 | 00404CE0 | no evidence |

Precision binding for gain491: window/device initialization (00415CC2) precedes Sound boot (00415CF4). Actual476 native device creation changes the creating thread's CW 53→24 (no FPU preservation). Therefore main-thread `0048ACD0` calls after a successful flag-bit1 device path are evidence-backed **PC24**;boot-time `0048B2F0` at 00415E65 finds no loaded channel (`+5A4` null) and returns before attenuation. Open:proof that no later owner (movie/DirectShow,device reset) changes main-thread CW before gameplay gain calls.

Next: attach `Sys4NativeSoundBoot`/`Sys4NativeDirectSoundBank` (MainThreadPrecision=Single24 when the device bootstrap ran) to `TestAdvStartup` at the native position, with an explicit diagnostic mute profile for automation;then recover 0048A0B0/00469DB0 bindings and route authored PCM/SE/voice opcodes into the native bank. Unknown callees 00433B30/0048B2B0/00405260/00404CE0 and 38 indirect sites remain gate-1 inventory work. **C3 OPEN;C4 gated.**
