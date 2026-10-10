# Portable owned Sound channel488

`Sys4NativeSoundOwnedChannel` joins fresh native channel preparation,playback/refill and retirement through typed decoder/device capabilities. It adds no production factory or clock policy. The bank retains the same gate for load/start/refill/destruction;device and codec implementations remain explicit owners.

Preparation accepts only the proven Ogg PCM format and fresh channel. Native ring size uses `(AverageBytesPerSecond & 0x3fffffff) << 1`,with native32 overflow. Existing verified playback/refill services retain their constructor fields,counter semantics and data flow. Re-preparation rejects before writes until native retained-field/setup semantics are implemented. RIFF/AOGG,seek-time and missing lifetime/format capabilities reject explicitly.

Retirement follows pinned48BAB0/48BFC0:when control exists,Stop/release buffer,then release notification;destroy decoder afterward even when control is absent. Device implementation owns actual pointer presence and release effects. Channel lifetime rejects repeated destruction or action after retirement. Native exceptional unwind/error-output behavior is not claimed.

`ManagedSoundChannel488Compared` passes twice on one fresh .NET8 host: **32 cases,96 actions,48 notifications,7544 decode calls,7344 positive PCM publications,4845568 S16 bytes,200 rewinds and16033 checks**. Genuine public codec produces every PCM byte;all actual484 full ring/state/callback/publication traces compare. Each case also replaces then unloads a channel,checking literal native retirement order `13,20,21,26` (Stop,buffer release,notification release,decoder destruction) twice. Resources close once;worker state retires. Reports are byte-identical. These are healthy explicit memory-device callbacks,not actual physical audio or native48AF80 execution.

The ten unchanged/new pure C# dependency files also compile as **netstandard2.1** in `ManagedSoundChannel488Portable`. This proves compiler/API portability of channel logic,not portable codec transport or Unity execution. Tier2 crosses channel,resource,codec,bank,ring and lifetime. No canonical activation,gameplay rendering or performance workload runs.

Actual pinned Unity6000.5.8f1 verification attempted in `ManagedSoundChannel488Unity`,but editor exits198 before project compilation/test: **“No valid Unity Editor license found. Please activate your license.”** Licensing log records zero matching entitlement groups and missing `com.unity.editor.headless`. Failure registry `23c8d548e376a9e07dd85425`;log/probe/runner copies retained. `NativeSoundOwnedChannelProbe` is prepared but **not executed or accepted**. Refresh editor license before a fresh scoped Unity run;do not treat netstandard compilation as Unity proof.

Shipping179,protected saves and originals unchanged. Production factory off. Physical managed device/notification/codec transport,13-channel bootstrap/live policy,RIFF/AOGG,persistence,canonical GameSession startup and all rendered/native user gates remain open. **C3 OPEN;C4 gated.**

Next: execute scoped Unity host proof after license refresh;bind verified channel to real physical device/notification and portable codec owners before versioned persistence/canonical activation.
