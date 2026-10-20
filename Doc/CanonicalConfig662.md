# Canonical FIELD Config (goal 5) — 662

Scope: FIELD menu goal 5 from [CanonicalFieldMenus623](CanonicalFieldMenus623.md): review the existing five-tab Config against the canonical owners, and make the FIELD Config usable in the development player. Development fast-start profile only; not native pixel/timing, C3, PP3 persistence or save/load acceptance.

## What the existing Config is

The accepted legacy Config (PP2, [ConfigurationAudioParity](ConfigurationAudioParity.md), [ConfigurationCharacterParity](ConfigurationCharacterParity.md), [ConfigurationGamepadParity](ConfigurationGamepadParity.md), [TitleScreen](TitleScreen.md)) is not a host imitation: it runs the authored CONFIG/CONFIG1..5 scripts on the shared `Sys4Vm`, entered from TITLE. The FIELD development player runs the same scripts on the canonical VM, entered from FIELD. The review therefore asks what differs between the TITLE and FIELD contexts, and which canonical owners the authored opcodes reach.

## Source contract (effective bytes)

Identities (`--config662`, effective = Readable): CONFIG `07f56d56…`, CONFIG1 `654e913d…`, CONFIG2 `83d696f2…` (patch), CONFIG3 `08e3dfc6…`, CONFIG4 `bd14091a…` (patch), CONFIG5 `5a4012fa…`, INITCONFIG2 `53fe68db…`, DRAWCHP `bfffa178…`, DRAWOBJ `6418f73d…`.

- **Entry.** FIELD focus 15 (`eq L[2F57],15` at 0xA458) → SE13381, 0xB5(1), `call-script CONFIG 17530` at 0xA4B0, then the FIELD redraw (label 0x1752) — the same shape as Mission and Info.
- **CONFIG host.** `G[FD431]=0`, `G[FD432]=-1`, `0x106` → `G[FD49B]` (joystick button count; zero greys the Gamepad tab), literal sheet 17643 → slot 192, five tab sprites, dispatch CONFIG1..5 on `G[FD431]` until negative, then font restore. The exit branch `G[0]==1` (ADV message-window redraw) is not taken in FIELD.
- **Pages.** One loop sleep each (0x67C/0xCE4/0xA98/0xFA0/0xCDC), one `0x12E` and one `0x20C`. Rectangles `L[5+4i]`, insets `L[1..4]`, origins `L[195]/L[1F9]` (CONFIG5: `L[325]/L[3ED]`). Entries 0–4 are tabs; tab 4 with `G[FD49B]==0` only plays SE13382. A right release writes `G[FD431]=-1`.
- **FIELD context (`G[0]=4`, `G[428C]=1`, `G[4F9]=0` in the 652 reference).**
  - Every page exit calls DRAWCHP (`G[0]==4` gate) to redraw the map units.
  - CONFIG1 items 12/13 clear or set `G[321D]` bit 1 and, because `G[428C]!=0`, rerun DRAWOBJ/DRAWCHALL (item 12 first releases range 2500).
  - DRAWBUILD (CONFIG1 `G[0]==6` branches) is not reachable from FIELD.
  - None of these run from TITLE.
- **Audio.** Only CONFIG3 and INITCONFIG2 (every page's Default) issue `0xC6`/`0x1BA`: volume banks 0–3, enable banks 1–3. CONFIG3 presets are `entry = 22 + 4·level + bank` with levels 0/2500/5000/7500/10000. Entries 15–17 turn banks 1–3 On, 19–21 turn them Off, 14/18 are Overall On/Off. SYSTEM4 startup issues none.

## Gaps found and closed

1. **Config image.** The FIELD profile never prepared 17643: the 544 title path prepared it only under `FollowConfig`. Enabling that option would insert a title-time load the fast-start route never performs. `Sys4CanonicalConfigImages` now prepares 17643 after the Info stage. It classifies every image-load site in CONFIG/CONFIG1..5 structurally (one literal load, pages none) and fails closed on anything new.
2. **Sound settings did not reach the canonical Sound.** `0xC6`/`0x1BA` only stored bank values, so only music volume was audible. The native dispatch was recovered ([research note](<Game Systems/SoundSettingDispatch-Claude-2026-10-19.md>), including a new trusted-Ghidra export of the master writer `0048B2B0`). `Sys4NativeSoundSettings` (canonical session only) now applies:
   - master: Sound+530, reapplying channels 0–12
   - SE: channels 0–9
   - voice: channel 12
   - SE enable: stops channels 0–9, Sound `+414`
   - voice enable: `+14914`

   Stored-config writes are kept in memory only (PP3).
3. **Music enable query.** `0xC7` bank 1 returned the raw stored value, so the Audio page showed Music Off while music played (662E). Native `00429300` returns `sound_Music>=0`; the canonical query now does the same.
4. **Voice enable startup.** Native `00415A20` stores the normalized `sound:Voice` into voice `+414` (engine `+14914`). The canonical session never did, so the field started 0; it is now set at Sound attach. The FIELD reference state is unchanged (662F comparison).
5. **Text and Character message sample.** The window-7 sample (literal `0x196`/`0x6E`, size 22, weight 1, face `G-string[279]`) was outside the prepared ADV text plan. It now joins the plan with its literal state verified at offsets.
6. **Multi-character ruby.** The sample's ruby reading ("The God Captor") is multi-character and non-blank; the 507 ADV owner supported only a one-character blank reading. Implemented from the 507 exports:
   - `4590D0` whole-reading `GetTextExtentPoint32A` on font 448, prepared cold;
   - plain `45E4E0` GGO glyphs on font `355C8` (`44EFE0`: `lfHeight=trunc(355D8·355E4+0.5)`, `lfWidth=lfHeight/2`), drawn once at `y` (−`56C` under effect 3) + `tmAscent` in colour `+550`.

   The draw requires the reached `355D4/355D0` to equal the prepared record. The 32-check `--ruby662` test matches an independent GDI oracle for the extent.

## Remaining gaps (fail closed or recorded)

- **Text tab font chooser** (CONFIG2 entries 49/50 → SELFONT): implemented in 664 with selection-time preparation; see [CanonicalFontSelection664](CanonicalFontSelection664.md).
- **Default** (entry 5 on each page): it runs INITCONFIG/INITCONFIG2/CHECKCONFIG, then redraws the map units through DRAWCHP (`G[0]==4`). Its sound calls are supported, but the path is not exercised by the diagnostic, which avoids changing settings irreversibly.
- **Voice.** The canonical voice manager is unbound, so voice tests (CONFIG3 Test, CONFIG4 Test) play nothing.
- **Volume query.** Native `0xC5` reads stored `sound_VolumeN` (first-run −1 per `00471270`). The canonical query keeps its existing 10000 Sound defaults; reconciling the first-run display is open.
- Movie-bank propagation is not attached; setting changes refuse while a movie is current (none in FIELD).
- Gamepad page content with a detected joystick; keyboard/joystick Config navigation; persistence (PP3); native pixels/timing.

## Verification

- Headless:
  - `--config662` (21 checks): identities; image plan; driver `ValidateSource` (focus 15, CONFIG calls and `0x106`, page loops and hit layouts, CONFIG1 items 12/13, CONFIG3 presets and enables, the Default call shape); INITCONFIG2 banks; the text plan; fail-closed cases.
  - `--sound-settings662` (21 checks): native dispatch order on synthetic owners.
  - `--ruby662` (32 checks).
  - Unchanged: `--info660` (35, sizes updated for the Config samples), `--party-text658`, `--mission659`, `--controls661`, `--bootstrap-sound565`.
- Unity build `ClaudeFieldDevelopment662F` (assembly `216382f5a1da9aea03d9ce2b4933624d40c41b954e57d47a6ee92d2ba8077467`), run `ClaudeConfig662F`: **PARTY_READY**. One run covers Party, Mission and Info (unchanged), then Config, then the map controls and turn advance (unchanged):
  - Config opened from FIELD focus 15 (`FD49B=0`, no joystick).
  - Basic: Dungeon animations Off then On (`G[321D]` bit 1 set then cleared, DRAWOBJ/DRAWCHALL redraw).
  - Text and Character: published with the message sample and its ruby.
  - Audio: banks 10000×4, enables 1/1/1. SFX Low → bank 2 = 2500 and SE channels 0–9 base volume 2500; Max restores 10000. SE Off → `+414=0`; SE On → `+414=1`.
  - Gamepad: stays on Character (blocked).
  - Right close returned FIELD (`FD431=-1`). Value changes are only `306C` (font mode), `FD432` (last tab) and `2A9B89` (character-row selection); `FD49B` was newly written as 0. RNG unchanged.
- `Compare-ClaudeField662.py`: FIELD readiness matches the 652 reference exactly (104,472 globals, RNG, script, BGM).
- Frames inspected: Basic, Dungeon Off, Text with the ruby sample, Audio with SE Low and SE Off and Music On, Character.

## 663: Music Off / Overall Off

Recovered from the music base constructor `00469BE0`: selectors −3..−1 (the `sel−3` disabled form) address one shared null backend (vtable `0057E35C`), which keeps its own volume in `+538` and plays nothing ([research note](<Game Systems/SoundSettingDispatch-Claude-2026-10-19.md>)).

- **Implementation:** `Sys4NativeMusicBackends` dispatches every music-base call on the current selector. `Sys4NativeSoundSettings` runs `004083C0`: store `sound_Music`, stop through `00469DC0`, keep the desired track, set the selector, then `0046A1F0(0, loop)`.
- **Music volume:** `00469DF0` now sets the paired backend and then the current one, so a volume change made while music is off reaches PCM.
- **Movie consumer:** the canonical movie audio configuration now reads the stored selector, not the 0/1 enable flag.
- **Headless:** `--sound-settings662` now runs 32 checks, 11 of them new for music on/off. `--config662` (21 checks) also validates the Overall On/Off entries (14 at `0x1E90`, 18 at `0x205C`). Unchanged and passing: `--bootstrap-sound565`, `--canonical-sound561`, `--canonical-loop-music571`, `--selected-music602`, `--battle-music603`, `--native-bgm-forced364`. Artifacts are in `Tools/Artifacts/CombatC3Animated/ClaudeMusicEnable663/`.
- **Unity build `ClaudeFieldDevelopment663A`, run `ClaudeConfig663A`: PARTY_READY.** The Config driver adds four steps: Music Off (19), Music On (15), Overall Off (18) and Overall On (14). Each passed real hit-testing with stored music −1/2, 0xC7 enables 0/1/1, 1/1/1, 0/0/0 and 1/1/1, and the FIELD track 14 retained. `Compare-ClaudeField663.py`: FIELD readiness equals the 652 reference exactly.
- **Failure:** 663A `59636fe3c21ecebc7bbde831` was an accidental build caused by passing `--help` to the build runner. It is not used as evidence.
- **Still open:** movie-bank propagation and backends 0 and 1.
- **User test 663A (2026-10-20):** the user confirmed Music Off/On and Overall Off/On. **Mismatch (663B `99440054d1830739cd282616`):** a Background Music volume set while music was off was lost when music came back on.
- **Cause:** canonical sessions attach the music base through the clock journal's `BoundBgm`. The paired `00469DF0` write was routed only when the attached backend was the dispatcher itself, so PCM never received it.
- **Fix (663B/663C):**
  - `ISys4NativePairedMusicVolume` with a journaled `BgmSetPaired` purpose, appended as 29 so earlier journals stay valid.
  - Native 0xC5 (`004291D0`) reads the stored `sound_Volume1`, not the backend, so Background Music queries answer from a stored value: the last written volume or, before the first Music Off, the PCM stored base.
  - 663B frames show the Background Music bar empty while off (it read 0 from the null backend). In 663C it shows the stored volume.
- **Verification:**
  - `--sound-settings662` now runs 38 checks, including journal-bound checks.
  - Journal and replay suites `--replay-binding598`, `--device-checkpoint601`, `--compatibility-timer637` and `--canonical-route570` pass.
  - Unity `ClaudeConfig663C` on build `ClaudeFieldDevelopment663C`: PARTY_READY. Music Off shows 10000; Low while off gives 2500 on both the bar and PCM channel 11; after Music On, 2500 holds and track 14 restarts; Max restores 10000.
  - `Compare-ClaudeField663.py ClaudeConfig663C`: FIELD matches the reference exactly.
- **Unknown:** the first-run stored `sound_VolumeN` value (−1 registered) and how the getter handles it.

## User confirmation

2026-10-20: the user confirmed Config on build 662F (tabs, SFX volume and enable, right close to the map) and reported that Default works nominally. Goal 5 is closed. The user requires the Text-tab font dropdowns (SELFONT) to work eventually; that stays an open requirement, not a deferral of choice.

## Failures preserved

- 662A `4b78bc23350f1f7b68878a02`: positional record not compilable in Unity (no binary).
- 662B `0600fc23d82afdd59d8d67aa`: Text sample outside the ADV text plan.
- 662C `1953db3761a18a1c697b7b0f`: multi-character ruby unimplemented.
- 662D `874b1fa5caed0ce55fa9ff20`: the driver expected DRAWCHP on page exit, following the provisional delegated inventory; it runs only after Default.
- 662E `b1d5c51e295b40791cfd2d17`: Music shown Off (raw `0xC7` bank 1).

## Delegation

One bounded read-only `native-reviewer` task (model `claude-haiku-5-5`, as reported) inventoried CONFIG1..5. The primary verified the loop, hit and tab contracts, the CONFIG1 items, the CONFIG3 presets and the samples against the listings. Two of the review's claims were wrong and are corrected here:
- **"DRAWCHP unreachable in FIELD":** the 652 reference has `G[0]=4`.
- **"DRAWCHP at page exit":** it runs after Default.

The primary owned all native research (Ghidra export), runtime changes, builds and runs.
