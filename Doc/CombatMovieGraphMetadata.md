# C2f2: reconstructed native movie graph metadata — 2026-10-01

## Result and scope

The original byte-source shape is now reproduced in a **stopped, invisible x86 graph**, with an x64 comparison. Both custom byte source and standard file source report identical original-resource duration/stop/current and stopped seek results. Controlled header-only variants isolate the stop-time discrepancy: DirectShow metadata responds to MPEG pack mux rate, whereas the imported decoder reports normalized packet span.

This closes the scoped **source/topology/metadata investigation**, not movie playback parity. No original SYS4433 process ran. Delivered video/audio sample timestamps, running graph clock, exact general duration arithmetic and retained Unity integration remain open. Opcode **0x236 stays unsupported**. No game runtime or installed player changed.

## Independent native match

Pinned SYS4433 SHA-256 remains `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`.

- Existing `00466570/004033D0` and wrapper exports prove CAsyncReader over a locked seek/read/length byte source, subtype MPEG1System, alignment one. Additional `0046DE40` export independently confirms alignment **1**.
- Native source class GUID at `0059E9F4` is **CLSID_AsyncReader / e436ebb5-524f-11ce-9f53-0020af0ba770**. Probe source uses that ID rather than Microsoft's sample AsyncSample ID. No COM registration performed.
- Native base constructor **00545A60**, called by **00468DC0**, is independently identified as **CBaseVideoRenderer**. Probe sink uses that same base class; its own class ID is null and no D3D texture is allocated.
- Native accepted subtype GUIDs at `0059EA44/0059EA54` are **ARGB32 / RGB24**. This refines earlier generic “RGB32” wording: native's four-byte accepted subtype is ARGB32. Probe accepts those two types and current graph negotiates RGB24. Format/major-type requirements remain VideoInfo/Video.
- Graph setup follows recovered loader: add existing renderer, add byte source, render source output pin. Standard platform audio renderer remains connected but graph never runs or pauses. Video sink rejects any delivered sample; observed count stays zero.

Native exports under `Tools/Artifacts/CombatC2f2/NativeRendererBase` and `NativeSourceMatch`. GUID names independently corroborated by local Windows SDK `shared/uuids.h`.

## Reproducible probe and provenance

`Tools/Native/MovieGraphProbe/movie_graph_probe.cpp` is an owned research executable, outside Unity. It reads only the exact privately materialized VFS fixture, using payload identity already established in C2d. Priority VFS provenance remains **0x346B / MVB010.MPG**, **466948 bytes**, SHA-256 `426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11`.

Public [Microsoft Async Reader sample](https://learn.microsoft.com/en-us/windows/win32/directshow/directshow-samples) supplies standard byte transport and [DirectShow base-class headers](https://github.com/microsoft/Windows-classic-samples/tree/434f6002bdf9cf9829406c3ff2b33387982d6168/Samples/Win7Samples/multimedia/directshow/baseclasses). Repository commit **434f6002bdf9cf9829406c3ff2b33387982d6168**, MIT license retained. Downloaded files live under ignored Tools artifacts, verified against pinned Git blob identities and recorded SHA-256. Native game decompilation was not copied into shipping code.

Visual C++ **18.4.3**, SDK **10.0.26100.0**, x86/x64 strmbase library identities retained. `/Zc:wchar_t-` matches SDK library ABI; legacy_stdio_definitions supplies its older CRT imports. Owned compiler bounded to 180 seconds; executable hidden, bounded to 60 seconds. No DLL/system install, game launch, frame export, playback, unknown content inspection or save-location access.

Commands from workspace root:

```powershell
& Tools/Automation/Get-MovieGraphProbeSources.ps1
& Tools/Automation/Build-MovieGraphProbe.ps1
& Tools/Automation/Validate-MovieGraphProbe.ps1 -ArtifactDirectory Tools/Artifacts/CombatC2f2/GraphFinal
```

Build/source/platform identities retained under `CombatC2f2/Native` and `GraphFinal/platform.json`. Windows version **10.0.26200.0**; quartz/dsound x86/x64 hashes and versions recorded. Platform components may differ elsewhere; no cross-machine timing guarantee inferred.

## Original-resource metadata

Three runs for each architecture produce identical numeric metadata/topology. Each run compares file and custom byte sources and two in-memory synthetic variants: **24 graph constructions**, zero video samples, every graph/filter stopped. The custom source performs 16 byte reads/seeks for original payload, proving it is actually used.

| Graph source | Mux rate units | Duration, 100 ns ticks | Stop, 100 ns ticks |
|---|---:|---:|---:|
| Original file | 9367 | 9970055 | 9970056 |
| Original custom bytes | 9367 | 9970055 | 9970056 |
| Synthetic double rate | 18734 | 7575500 | 7575501 |
| Synthetic half rate | 4683 | 19942277 | 19942278 |

Original current position is **0 seconds**; IMediaPosition stop **0.9970056 seconds**. Direct IMediaSeeking tick queries corroborate double-valued metadata. Stopped seeks **0 → 0.25 → 0 seconds** succeed and return requested position, without samples or leaving stopped state. Seeking support alone does not prove decoded frame seek behavior.

Original custom topology:

- AsyncReader source → **MPEG-1 Stream Splitter** `336475d0-942a-11ce-a870-00aa002feab5`.
- Video → MPEG Video Decoder `feb50740-7bef-11ce-9bd9-0000e202599c` → owned CBaseVideoRenderer sink, **RGB24 / 368×368**.
- Audio → MPEG Audio Decoder `4a2286e0-7bef-11ce-9bd9-0000e202599c` → DirectSound Renderer `79376820-07d0-11cf-a24d-0020afd79767`, PCM.

Connected media GUIDs/filter IDs retained in each numeric JSON. [Microsoft's MPEG-1 splitter documentation](https://learn.microsoft.com/en-us/windows/win32/directshow/mpeg-1-stream-splitter-filter) independently identifies the splitter and its seeking role. No ordinary video window renderer is inserted; owned renderer has no window. No Run/Pause calls exist in the probe.

## Discrepancy isolated, arithmetic limits explicit

MPEG pack rate is encoded in **50-byte/second units**, independently confirmed by [FFmpeg's pack-header writer](https://github.com/FFmpeg/FFmpeg/blob/master/libavformat/mpegenc.c). Original raw field is **9367**, hence **468350 bytes/second**. Byte length divided by that rate is **0.9970065122 seconds**, about one microsecond from observed duration.

Controlled variants modify only all pack-header mux-rate fields in owned memory. PTS, encoded frames, audio, byte length and source interfaces are otherwise unchanged; no variant is written or played. Half-rate metadata follows byte-length/rate estimate within two microseconds. Double-rate byte estimate is **0.4985032561 seconds**, but observed duration stops shrinking at **0.75755 seconds**. Thus a simple unconditional `length / mux rate` formula is falsified.

**Inference from controlled results:** this platform splitter duration is constrained by both rate-derived byte extent and encoded media extent. Exact native rounding/selection for arbitrary streams is not yet reconstructed; do not ship that inference as a general duration formula. Duration versus stop also differ by **one 100 ns tick** in these cases.

The imported FFmpeg adapter's **758 ms** is explained by its packet-end normalization (floored origin 413 ms, greatest packet end 1171 ms), already proved in C2f1. Unity's ~700 ms reports its own video preparation length. Neither value may replace native graph stop metadata. **The custom byte source and x86 architecture do not account for the earlier 997 ms discrepancy**: matching source shape and both architectures retain it. No 997 ms literal was added to runtime.

## Regressions and next gate

`CombatC2f2/DecoderRegression`: three deterministic 22-frame decodes, seek-zero, buffer/EOF/audio timeline, fifteen native-layout copy cases and raw PES audit PASS. `CombatC2f2/Regression`: 33 media, 30 delayed-channel, 46 absolute, atomic forecast, preferences/surfaces/cache, repeated Engage/cancel/save and 732 source hashes PASS. Authentic Engage/cancel fixtures unchanged; no new damage/RNG draws. Quicksave/backup hashes unchanged. Installed Unity assembly remains **A649C4A4A6A37CF3FA6EF2E9254E264246F09B38416480DEB1EED5E5D5250855**; no new Unity integration to test this milestone.

**Next actionable step:** C2f3 — collect silent numeric delivered video/audio timestamps and EOF/seek behavior from an owned graph matching this proven topology; derive decoder-to-native time mapping and retained clock contract before connecting 0x236. **Agent test:** exact source/topology, no image export or audible playback, sample/seek/EOF fixtures, deterministic decoder and Engage/cancel/save regressions. **User test — optional:** launch current player → Load Data → known leftward action → complete forecast immediately → right-click returns immediately. Actual battle entry remains unready; first rendered battle/return retains mandatory original comparison.

Subsequent C2f3 research completed: [delivered timing and EOF](CombatMovieDeliveredTiming.md). Sample endpoints, graph stop/current and completion are distinct; retained backend integration remains open. Historical C2f2 evidence above remains stopped-only.
