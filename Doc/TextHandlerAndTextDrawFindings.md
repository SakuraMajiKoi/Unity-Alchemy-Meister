# Text handler and text drawing: existing technical findings

Collected 2026-10-11 for reference when working on new scenes. This document summarizes existing workspace findings; it adds no native investigation, source-code analysis, execution, or new test results. Technical scope is text handling, ADV/message state, direct text drawing, fonts, glyphs, related scene presentation, and their documented dependencies.

The dated evidence in the linked documents governs each claim. Historical frontier stops and scoped passing fixtures are not current full-game acceptance. Where later findings correct earlier notes, the correction is stated below. OpenMaidEngine findings are separately identified because its SYS4422/Himegari contracts and compatibility implementations cannot automatically establish SYS4433/Kamidori behavior.

## 1. Script representation and string resolution

Existing Kamidori samples use `SYS4433 ` and a `0x3C`-byte SYS4 header. Integers are little-endian 32-bit words. Instructions contain an opcode followed by fixed-count `(type, raw_value)` operands, eight bytes per operand. Branches and data pointers use word offsets relative to the end of the header; byte addressing is `0x3C + word_offset * 4`.

Inline string operand type `2` references XOR-`0xFF` encoded bytes. Encoded terminator is `0xFF`; decoded text uses Shift-JIS/code page 932. String storage types are `5` global, `11` local, `8` global pointer, and `14` local pointer. The native resolver can also stringify integer operands. These are byte-oriented contracts: Unicode character count is not a substitute for native byte length or packed CP932 glyph identity.

`0x192` copies a resolved string into direct or pointer-backed global/local string storage. The existing managed representation stores immutable string values. `0x1A6(destination,string)` writes native `strlen(bytes) >> 1`, rather than counting decoded characters. `0x1A7` consumes instruction framing but performs no operand read or state mutation.

Sources: [Sys4ScriptFormat](Sys4ScriptFormat.md), [NativeOpcodeEvidence](NativeOpcodeEvidence.md#opcodes-0x1a40x1a7-text-runtime-helpers), [ReadableBinReference](ReadableBinReference.md).

## 2. Message handling and retained ADV text

Message emission and direct surface drawing have different owners and lifecycle requirements. The existing message path retains ordered runs, line/block state, furigana, input acknowledgement, read-skip state, and voice/auto-message state. Direct `0x204`/`0x205` draws write glyph pixels into a selected source surface.

| Opcode | Existing documented contract |
| --- | --- |
| `0x06E(mode,text)` | Resolve and emit a text run through the text backend. |
| `0x06F(mode)` | End the current line. |
| `0x071(mode)` | Initialize/reset a text block and copy text-engine state. Later canonical startup research separately recovers retained layout/surface/history reset ownership. |
| `0x072(value)` | Message wait/finalization: merge input, skip/read-history, force, pending voice, and automatic-message conditions. |
| `0x07F(destination)` | Read/save current message speed. |
| `0x1B5(value)` | Set message speed and persist its setting. |
| `0x196(mode,base,reading)` | Furigana; resolve reading through a bounded 1024-byte temporary, then base, then mode. Entry progress is seven. |
| `0x1BC` | Reset transient voice/text state, conditionally request channel-12 cleanup, and preserve the owner pointer. |
| `0x1BF` | Clear the entire activity source if bit `0x10000` is set; then write the restore target only if the resulting low bit is clear. |
| `0x1CF(source)` | Store the raw voice-activity source without performing `0x1BF`'s gate update. |

Several `0x06E` calls can precede one block boundary. Consequently, `LastText` alone loses translated wrapped lines; the existing runtime retains ordered `(mode,text)` runs and concatenates them for presentation. In the documented spoken samples, an empty mode-9 run precedes mode-0 content. No explicit speaker-name run was observed in that sample scope; this is not proof that every scene lacks one.

The interactive legacy path treats ordinary `0x072` as a cooperative boundary. While acknowledgement is pending, frames execute no additional instructions until message action `0x40`; a fresh host confirm edge is mapped to that action, consumed once, and execution resumes after the already-executed opcode. The documented analysis mode can execute synchronously for golden traces. These modes must not be confused when interpreting old traces.

`Sys4MessagePresentationModel` projects current text, BGR-to-RGB color, font size, configuration alpha, and acknowledgement into a 1024×576 logical view. Its legacy message-window geometry/backing was explicitly provisional pending native resource and placement proof. Smaller overlays retain the backbuffer; present snapshots retain immutable composition inputs so later source release cannot erase already-published evidence.

Sources: [Sys4ScriptFormat](Sys4ScriptFormat.md), [NativeOpcodeEvidence](NativeOpcodeEvidence.md#opcode-0x072-message-waitfinalization). Relevant implementation: [Sys4TextState.cs](../Ported%20Game/Assets/Scripts/Sys4TextState.cs), [Sys4MessagePresentationModel.cs](../Ported%20Game/Assets/Scripts/Sys4MessagePresentationModel.cs), [Sys4VoiceTextPlaybackState.cs](../Ported%20Game/Assets/Scripts/Sys4VoiceTextPlaybackState.cs).

## 3. Retained ADV initialization and reset

The later canonical startup findings recover `0x070` as a five-operand layout-definition operation, backed by native `0x0041C5C0` and layout worker `0x00453CD0`. The scoped SYSTEM4 prefix defines nine layouts with ordinary sources 21–29, ten layout defaults, current slot 1, numeric history boundaries, and deferred cursor ownership.

The pristine `0x071` reset proof includes a five-word deferred cursor/bounds record, locked-surface zeroing across `pitch * physicalHeight` including row padding, glyph-range erase, history flag/group/cursor reset, glyph-state reset, and metadata snapshots. Constructor/reset initialization separately establishes 1000 five-word D3D descriptors `(-1,0,0,0,0)` and 100 three-word legacy descriptors `(-1,0,0)`, with backups. This proof was limited to disabled read-skip and an empty pending read-text queue; populated history and nonroot contexts remained blocked in that milestone.

Wait-indicator `0x2BC` configuration copies exact atlas words, uses documented period 64 and destination Y `-6`, coerces zero period to one, and preserves timer-before-error ordering. `0x1B1` stores the raw indicator anchor. Later bounds `0x1C1` uses slot zero as current, while `0x212` indicator handles and `0x213` glyph ranges address slots directly, including zero. Configuring these records does not prove live indicator animation clocks.

Source: [NativeOpcodeEvidence](NativeOpcodeEvidence.md#scoped-native-adv-startup334335--2026-10-08), subsequent milestones 336–346. Relevant implementation: [Sys4NativeAdvText.cs](../Ported%20Game/Assets/Scripts/Sys4NativeAdvText.cs), [Sys4NativeAdvLayouts.cs](../Ported%20Game/Assets/Scripts/Sys4NativeAdvLayouts.cs), [Sys4Vm.NativeText.cs](../Ported%20Game/Assets/Scripts/Sys4Vm.NativeText.cs).

## 4. Direct text draw handlers and exact operand order

| Opcode | Native handler | Corrected evaluation order |
| --- | --- | --- |
| `0x204(target,x,y,text)` | `0x00420A60` | Y, X, string, destination ID. |
| `0x205(target,x,y,value,width,flags)` | `0x00420AB0` | X, flags, width, value, formatter/origin adjustment, Y, destination ID. |
| `0x1A4(x,y)` | `0x0041D5B0` | Y, X, then write both offsets; progress five. |

The 257 re-audit corrects earlier target/string/X/Y descriptions. Evaluation order is observable: formatter/extent callbacks can change globals subsequently read as Y or destination ID; invalid reads must occur at their native point. The canonical callback route proves these effects without replacing them with legacy metadata approximations. The legacy dispatcher was explicitly left separate in those findings.

Both direct handlers call wrapper `0x0044F8A0`. It validates the destination and nonempty text, reads selected ascent, and dispatches plain `0x0045E4E0` or decorated `0x00460250` drawing. A successful nonempty source clears shared `35598`; empty or missing sources skip that mutation. Rendering uses one whole-string `B610` lock/unlock, with shared cache and geometry owners.

Baseline begins with the wrapper's selected ascent; direct mode one substitutes reference `313F0` ascent. ASCII calibration does not establish a replacement baseline. Ordinary drawing restores/deletes the preceding temporary before the next nonblank glyph and may calibrate ASCII/set `3147C`; decorated drawing calibrates on cache misses, restores the base font, and does not set that flag. Only mode-two tall calibration writes current `31424`; replaying an old packet must not overwrite newer geometry.

Sources: [NativeOpcodeEvidence](NativeOpcodeEvidence.md#c3-native-textglyph-re-audit257--2026-10-06), milestones 261–266 and 281–287; [CombatNativeFontProducer](CombatNativeFontProducer.md#accepted-shared-direct-surface-owner284).

## 5. CP932 parsing, advances, numeric formatting, and extents

The plain writer classifies `0x20..0x7E` and `0xA0..0xDF` as single-byte characters. Remaining values at least `0x80` consume a pair; other controls and DEL take blank branches. ASCII space and `0x8140` use recovered spacing/configured extents. Mode-zero successful glyph advance uses `gmCellIncX`. Ordinary and decorated successful-glyph/blank advances are distinct; the earlier generalized blank proof was rejected and replaced by milestone 281.

Numeric helper `0x00407260` uses native bounded-buffer decimal formatting, sign/full-width/alignment behavior, and wrapped integer arithmetic. `INT_MIN` must not be repaired by converting it to positive 64-bit magnitude. Full-width mappings include minus `0x817C`, plus `0x817B`, number sign `0x8194`, digits `0x824F..0x8258`, and unknown punctuation `0x8148`.

Default numeric extent uses negative primary LOGFONT height when `313D0` is zero, otherwise requested `313D4`. With `BlankExtentMode == 1`, `0x00404DA0` measures a full-width space or twice an ASCII-space extent according to the recovered flag branch. Aspect mode temporarily selects reference font `31438` and restores the previous selection.

Reference geometry, bitmap metrics, and `GetTextExtentPoint32A` results are separate products. Metrics-only `GetGlyphOutlineA` returned 28 in the documented probe; zero is not the required success result. A zero-length GDI bitmap can retain a 1×1 geometry box and must not trigger bitmap-byte access.

Repeated native tab/control measurements differed for the same terminated buffer/profile. Configured control extents therefore remain gated before mutation. Replacing the native API with `GetTabbedTextExtent` would change the contract rather than establish parity.

Sprite digits are a separate path. Milestone 245 corrects `0x23B` to seven operands and `0x2DA` to sequential profile-word writes. It preserves profile-before-ID ordering, count reread and signed erase before coordinate reads, signed remainder glyph indices, packed visible IDs, and center offset `(count - actualDigits) * advance / 2` after wrapped multiplication. Flag 2 takes precedence over flag 4; zero fill is honored only in the ordinary branch. Partial profile writes survive errors and unknown tail fields reject. The old absolute-remainder/rounded-center/coordinates-before-erase implementation remains historical legacy behavior, not accepted native edge-case proof.

Sources: [NativeOpcodeEvidence](NativeOpcodeEvidence.md), milestones 259–264, 281–282; [CombatNativeFontProducer](CombatNativeFontProducer.md).

## 6. Native glyph coverage and pixel composition

Native compositor `0x0045CFF0` obtains clipping through `0x0045C420` and draws into `B610`. Documented coverage conversions are mono bit × 255, gray4 byte × 255 / 17, and gray8 byte × 255 / 65. Zero coverage skips the pixel. A transparent destination discards hidden RGB; a nontransparent destination blends RGB using denominator 255 and retains `max(oldAlpha, coverage)`. This is not ordinary alpha-over. Native COLORREF's low byte is red.

The accepted legacy `Sys4GlyphRasterizer` used gray8/64 and alpha-over; the notes explicitly reject it as proof of native reconstruction. Pixel format, clipping, pitch, source locking, glyph origin, and native integer shifts remain independent requirements.

Fresh allocated sources may contain undefined bytes. Milestone 317 permits exact glyph writes without first defining every destination byte; untouched content remains unknown. Milestone 320 permits native sampling of partially written allocations while preserving current geometry/token, held-write rejection, and full-read/save guards. Neither finding authorizes clearing, inventing initial pixels, or marking a partial source fully defined.

Source recreation consumes separate cold-prepared physical occurrences instead of recycling previous written pixels as fresh allocation state. Milestone 322 documents 294 one-shot occurrences and FIFO exhaustion/retirement checks.

Sources: [NativeOpcodeEvidence](NativeOpcodeEvidence.md#c3-native-textglyph-re-audit257--2026-10-06), [CombatNativeFontProducer](CombatNativeFontProducer.md#accepted-primitive-native-glyph-writes-into-fresh-allocations317).

## 7. Decoration effects and native arithmetic

| Effect | Existing recovered behavior |
| --- | --- |
| `1` | Draw secondary color at `(x + field568, baseline + field56C)`, then primary at the original origin; advance once. |
| `2` | Draw a same-color second bitmap at the same origin/metrics/bounds after the first, using native signed-byte arithmetic shift right by two; advance once. Logical shift changes pixels. |
| `3` | Draw ordered secondary ellipse samples, then primary. Native radii, floating-point storage/rounding, and sample order are preserved. |

The angular step uses stored `sqrt(float(signed radius sum)) * 8`, then `360 / value`; each angle increment is stored at native single precision. The later 268/269 proof refines older generic sine/cosine descriptions: X uses native sine × radius568, Y native cosine × radius56C, with recovered tables/tiny-argument branches, precision, and half-away/store/truncate conversion. Missing prepared radius profiles fail before source, `35598`, or lock mutation.

CONFIG2's documented color/effect mapping includes per-character color lookup for mode 1, static secondary `0x545454` for mode 0, white secondary/effect 1/zero displacement for mode `-1`, and effect 3 with radii `(1,1)` for other documented modes. These authored UI choices do not define every possible scene profile.

Sources: [NativeOpcodeEvidence](NativeOpcodeEvidence.md#config2-decorated-glyphs-and-selector-completion-2026-09-01), milestones 265–269.

## 8. Font construction, rebuilding, family history, and catalog

The native path uses ANSI GDI `CreateFontIndirectA` and `GetGlyphOutlineA` with packed CP932 characters. Native bootstrap creates a display DC, initializes antialias-related state, radii `(1,1)`, and a primary 60-byte LOGFONTA with height `-24`, width `-12`, weight zero, charset one, quality zero, and a supplied 32-byte face. The recovered primary/reference/rotated/scaled records, handles, metrics, and retirement order are distinct from logical face/size values.

| Command | Existing findings |
| --- | --- |
| `0x075` | Store requested size and execute native size/rebuild sequence. Aspect zero resets both widths; nonzero aspect requires a preceding-reference global prepass and retains rotated width. |
| `0x076` / `0x077` | Convert script RGB to native BGR and rebuild with primary/secondary colors. |
| `0x078` | Write effect field `+0x55C` and rebuild. Older notes left this meaning unnamed. |
| `0x08B` | Write field `+0x564`; its general meaning remains unresolved in the cited early contract. |
| `0x197` | Store secondary size; derive height `-size` and width `-(size/2)` in secondary records, then rebuild. |
| `0x2BD` | Set documented weight 700/0 and rebuild. Later canonical transition work separately preserves primary versus rotated weight ownership. |
| `0x1A5` | Catalog lookup/logging, raw face assignments, rebuild, primary history, logical face publication, rotated history, in that order. |

Repeated values and color/effect changes still rebuild; logical equality does not authorize bypassing epochs. Raw face copies preserve opaque tails. Later startup findings track known bytes separately rather than fabricating initialized LOGFONT storage.

Family vectors retain two initial blank entries, exact lookup beginning at index one, inserted blank/new-family entries, and independent rotated history. Unknown-family logging returns; it is not an intrinsic native abort. A prepared transition gate is an implementation limitation rather than invented native rejection policy.

Catalog enumeration preserves callback ordering, pitch bytes, blocked/proportional filters, the special IPA P-name filter, required-glyph checks, stock restoration, and first-index ANSI lookup ignoring one leading `@`. `0x2DC` returns count/empty `-1`, `0x2DD` returns indexed name/empty string, and `0x2DE` returns matching index/`-1`. Later pre-script catalog milestone 351 includes authored checker pairs and FontLink metadata; constructor-empty catalog fixtures remain historical narrower evidence.

Sources: [NativeOpcodeEvidence](NativeOpcodeEvidence.md), milestones 259, 270–280, 285–287, 340–346, 351; [CombatNativeFontProducer](CombatNativeFontProducer.md).

## 9. Decorated glyph cache and antialias reset ownership

Ordinary direct text has no decorated cache. Decorated drawing preserves native binary-key truncation, signed-byte hashing, collision/eviction holes, a 4096-slot paired ring, and 4097-bucket growth/history. A hit returns the resident packet even if another raw-font state would generate different pixels under that key. Aspect, width, color, or bitmap format must not be added to the key.

Routine font/color rebuilds do not clear this cache. Changed `548` through `0x00413DC0` does; unchanged `548` does not. The later configuration audit corrects the earlier direct-writer census for `35584`: main-font aliases and settings callers also own this state. Raw antialias value 2 changing to 1 is a real toggle despite an identical persisted boolean/bitmap format.

The reset performs font/layout rebuilding, primary and vertical cache resets, scale publication through `0x00458F20`, secondary rebuilding, and restoration/redrawing of retained ADV slots 1–9. Empty slots skip their own draw, not the initial shared operations. A cache-only antialias toggle is incomplete. A level-only `35584` change has no demonstrated reset and does not justify extending cache keys.

Constructor defaults are EnableAntiFont 0, UseAntiFont 1, AntiFontLevel 0, UseProportionalFont 0, BlankExtentMode 0, and MS Gothic. Game-specific settings and saved overrides follow. Later compiled startup evidence selects MS Mincho; neither constructor defaults nor copied original preferences establish the user's current settings.

Sources: [CombatNativeFontProducer](CombatNativeFontProducer.md#native-settings-and-reset-ownership288), [NativeOpcodeEvidence](NativeOpcodeEvidence.md#native-decorated-glyph-cache283--2026-10-07).

## 10. Authored preferences and CONFIG preview ownership

The documented forecast defect came from missing authored configuration initialization and transferring globals without the current-data backing bank. The bounded repair runs `INITCONFIG -> INITCONFIG2 -> CHECKCONFIG` in an isolated preference VM and transfers only addresses actually stored as preferences into both globals and backing storage. CONFIG/ROOM preserve that backing ownership; scratch globals must not overwrite initialized gameplay tables or consume gameplay RNG.

The installed-script inventory records 2015 integer preference addresses and two string addresses. CONFIG2 identifies game font at string `0x279` and system font at `0x27A`; forecast uses `0x27A`. The old probe label `forecast_game_font` is inaccurate. The documented normalization of patched Gothic names is host-dependent, not a hardcoded replacement policy.

Mode-seven CONFIG2 preview uses authored layer `0x11170 + 0x578`. CONFIG4 uses `0x11170 + 0x4B0 = 0x11620`, with source `(2,930,353,108)` and destination `(649,381)`. Reusing CONFIG2's anchor placed Character text over a row button. The repair selects the active authored CONFIG anchor and clips glyphs to its bounds, respecting bottom-up texture row indexing.

Character color storage is `0x3225 + character`; voice suppression storage is `0x2C84 + character`, with On writing zero and Off one. Colors persist through current-data opcode `0x1A2`. The preference repair did not establish complete native configuration bootstrap, portable font availability, disk-backed settings, or full native save parity. Auxiliary forecast clipping/readability remained an explicitly open comparison in that document.

Sources: [CombatForecastFonts](CombatForecastFonts.md), [ConfigurationCharacterParity](ConfigurationCharacterParity.md), [NativeOpcodeEvidence](NativeOpcodeEvidence.md#config2-mode-7-text-and-manager-neutral-input-0x071-0x0cd).

## 11. Scene/resource presentation dependencies

External `0x03` calls create fresh local integer/string/pointer stores and a fresh same-script stack while sharing globals and engine subsystems. Native capacity is 40 active contexts. `0x02` returns from an external script; `0x05` returns within the current script. Numeric resources first resolve through SYS4INI ordinal order, then VFS precedence chooses effective bytes. New-scene references therefore need the effective resource identity, not merely a filename or old decoded offset.

Source atlas rectangles and destination offsets are distinct. Layer commands, resource lifetime, target ownership, atomic update depth, queue/range presentation, and explicit waits jointly determine what becomes visible. Historical logical render-target implementations are narrower than later coupled native target/device ownership. The backbuffer remains until an explicit clear; resource replacement must not expose partial presentation.

The workspace VFS order is Mods, Remaster, translated patch overrides, patch, translated base overrides, base, then legacy archive. Effective BIN hashes must match the selected Readable reference before offsets are reused. Patched, original DATA1, and APPEND variants may differ.

VM `StepLimit` is an instruction budget, not an authored wait or a displayed frame. Draining continuation work must preserve animation/voice/input/timer order and complete immediate publication. Synthetic clocks, recorded-prefix fixtures, and cold-prepared rendering do not prove live scene cadence.

Sources: [Sys4ScriptFormat](Sys4ScriptFormat.md), [VfsAndPrologue](VfsAndPrologue.md), [ReadableBinReference](ReadableBinReference.md), [CombatNativeTargetCommands](CombatNativeTargetCommands.md), [CombatNativeGraphicsWait](CombatNativeGraphicsWait.md), [CombatNativeRangePresentation](CombatNativeRangePresentation.md).

## 12. Existing proof coverage and unresolved boundaries

These are recorded scoped results, not tests rerun for this summary:

| Milestone | Recorded scope |
| --- | --- |
| 257–264 | Native pixel kernel, selected ANSI packets, numeric formatting, exact command sequencing, plain writer, and distinct extent/reference metrics; configured nondeterministic controls remain gated. |
| 265–269 | Offset read order, displaced/repeat/ellipse effects, exact source pixels and composed frames in captured profiles. |
| 270–280 | Command sequencing, raw layout, handle ownership, catalog/bootstrap/aspect/calibration, and family histories, each with its own bounded domain. |
| 281–287 | Corrected advances, direct glyph/cache ownership, sealed raw-font transitions, and joined font/text; 287 records 1088 draws and 4,456,448 exact source pixels plus complete frames. |
| 317–320 | Partial glyph writes and sampling with unknown-content metadata; sampling records 96 frame comparisons and 294,912 pixels per fresh run. |
| 319–321 | Reached font history has 1049 callbacks in two explicit family fixtures; preparation identifies 345 direct draws, 72 glyph packets, and four query profiles. Another 1021 text events are sprite digits, not direct draws. |
| 322–323 | 294 physical creation occurrences; 323 documents joining 7547 source operations, 1049 font callbacks, 79 layout commands, and 345 direct draws. The cited font document presents that join as a plan, not closed acceptance. |
| 334–351 | Scoped retained ADV reset, indicator/configuration/raw-font ownership, and progressively wider startup/catalog joins; fixture profiles and synthetic clocks remain explicit. |

Complete startup defaults/catalog/configuration, populated retained ADV/read history, live antialias reset, complete source/movie/manager joining, versioned producer persistence, actual recorded clocks, fresh native-timing saves, full rendered scene behavior, and representative gameplay performance must be judged at their individual documented boundaries. C3 remains open in the workspace policy; isolated font/text proofs do not close it.

The producer notes require reachable text/font/source workloads to be prepared before active gameplay. Active draws use existing packets with strict owner/epoch identity; unsupported transitions do not silently revive stale profiles or grow preparation graphs. Warm fixture timings and zero-allocation/GDI claims apply only to their recorded workloads. Later text-composition timing failures are retained in NativeOpcodeEvidence; subsequent passes do not establish their cause or full gameplay acceptance.

Sources: [CombatNativeFontProducer](CombatNativeFontProducer.md), [NativeOpcodeEvidence](NativeOpcodeEvidence.md), [Plan](Plan.md). Do not treat an older document's “next” label as the current workspace frontier.

## 13. OpenMaidEngine reference findings and limits

The collection includes OpenMaidEngine's retained ADV text/layout/history, glyph-mask compositor, immediate-surface renderer, Windows GDI rasterizer, script lifecycle, and related tests/docs. Its opcode reference distinguishes evidence-confirmed SYS4422 bindings from compatibility reuse unconfirmed for SYS4433. Workspace guidance explicitly treats its names, layouts, and behavior as hypotheses until independently verified for Kamidori.

Its existing scene notes describe retained surface-slot registries, scene-entry/coroutine initialization, transitions, read-history/skip state, and a host-model implementation of labeled yielding. That host model intentionally approximates some service/timing behavior; it is not native-fidelity proof for this workspace. The relevant takeaway from those existing notes is the documented dependency on scene-entry initialization and retained ownership; copying its scene constants or scheduling approximation would require separate Kamidori evidence.

Its format notes also document an appended layout-3 text-history tail: two logical lengths and a stored length followed by LZSS or verbatim data, decoded layout/index pairs, 11-DWORD history records, and an inverted DWORD-aligned CP932 string blob. This remains an OpenMaid reference format finding, not permission to import native saves or a verified Kamidori persistence implementation here.

Sources: [OpenMaidEngineReview](OpenMaidEngineReview.md), [OpenMaid engine notes](../OpenMaidEngine/OpenMaidEngine-develop/docs/engine-re.md), [OpenMaid opcode reference](../OpenMaidEngine/OpenMaidEngine-develop/docs/opcode-reference.md), [OpenMaid format notes](../OpenMaidEngine/OpenMaidEngine-develop/docs/sys4-format-notes.md). Its license and notices are preserved in the ZIP.

## Reference collection

[Text-Handler-and-Text-Draw-References.zip](../Text-Handler-and-Text-Draw-References.zip) contains the existing reference files with original paths, a collection README, and `FILE-INVENTORY.csv`. This summary is added separately as a newly authored synthesis. Original game data, decoded script payloads, native decompilation dumps, screenshots, voices, saves, and binaries are excluded from the collection.
