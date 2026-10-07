# CONFIG3 Audio parity

Status: functional PP2 gate passed 2026-09-01. Disk-backed system configuration remains PP3; live-session current settings are preserved now.

## Authored control contract

Source: effective-VFS `CONFIG3.BIN`, `INITCONFIG.BIN`, `INITCONFIG2.BIN`, and `CHECKCONFIG.BIN`.

- `0..4`: Basic/Text/Audio/Character/Gamepad tabs.
- `5`: page Default; executes `INITCONFIG -> INITCONFIG2 -> CHECKCONFIG`.
- `6..9`, `10..13`: four bank decrement/increment arrows, rounded to 500-unit boundaries.
- `14`, `18`: Overall On/Off for Music, SFX, and Voice.
- `15..17`, `19..21`: per-category On/Off.
- `22..41`: Mute/Low/Med/High/Max presets, values `0/2500/5000/7500/10000`.
- `42..45`: row Defaults, values `10000/6000/5000/10000` for Overall/Music/SFX/Voice.
- `46`: looping BGM test operand `0x1D`, resolving to `BGM029.OGG`.
- `47`: SFX test ordinal `0x44F0`, channel 3, resolving to `SE015.WAV`.
- `48`: voice test ordinal `0x46BB`, resolving to `EUA0070.OGG`.
- `49..52`: direct sliders; script formula is `(mouseX - 383) * 50`.

## Native contracts

- `0x0C0`: current BGM query, one destination, progress 3.
- `0x0C5`: native volume-bank query, selector `0..4`, destination second, progress 5.
- `0x0C6`: native volume-bank write and immediate backend application.
- `0x0C7`: native enable-bank query, selector `1..4`, destination second, progress 5.
- `0x1BA`: native enable-bank write, selector `1..4`.
- `0x0B7`: looping BGM request; clears/completes pending BGM fade before backend start.
- Native category setters feed category values to audio objects. Master setter reapplies `master * category / 10000`; Unity therefore uses `(master * category) / 100000000` for its `0..1` source gain. Enable Off forces gain zero.

Native exports: `Tools/Artifacts/OpcodeBatch/native-config3-audio/`, `native-sc0000-next-c2/opcode-0C5.txt`, `opcode-0C6.txt`, `native-active-census-gap/opcode-0C7.txt`, and `native-sc0000-next-1bc/opcode-1BA.txt`.

## Managed behavior

- Parser and VM implement/query all four newly crossed opcodes: `0xB7`, `0xC0`, `0xC5`, `0xC7`.
- Configuration entry seeds title BGM `0x24` so CONFIG3 can restore it after its audition track.
- With no PP3 disk state, first entry runs the exact authored initialization chain instead of inventing host defaults.
- CONFIG captures global strings/integers, message settings, all five volume banks, four enable banks, and 32 input bindings when returning to title; reopening in the same game session restores them.
- Audio presenter keeps inherited title BGM alive on CONFIG entry, applies exact mixer products, auditions all three script-owned IDs, and observes CONFIG-owned SFX channels.

## Proof

- Exact Unity `6000.5.8f1` build/full hidden suite: PASS.
- Hidden authentic callback replay covers all indices `0..52`, every preset/arrow/toggle/slider/Default, exact audition IDs/buses, and exit/re-entry Music `2500` retention.
- Hidden Audio snapshot SHA-256: `D86C0AEB72EC681B08260AA34DF655F27C76A18923C550AEB3320C94A8D84D0B`.
- Foreground Win32 replay uses real pointer/button/key events. It mutes/restores BGM, plays BGM/SFX/Voice tests, exits with Music Low, reopens CONFIG3, and captures the persisted quarter-width Music slider.
- Foreground entry hash: `08233AA58E96406D8E1FE477014CEE71D200F8E7162F52F327169AA25E70473A`.
- Foreground re-entry hash: `6E51235A1C2DA01D095421A9C787F11EB86CAB00FFB656DF79BB357D79812062`.
- Evidence: `Ported Game/TestArtifacts/visible-configuration-audio-persistence-pass/`.

## Open boundary

PP3 must serialize this current-settings snapshot to the workspace save root and import native system-config fixtures. No `%LOCALAPPDATA%` access. CONFIG4 Character is next PP2 gate.

### Repeated SFX audition regression — fixed 2026-09-01

The script creates/restarts a fresh channel-three request on every SFX Test click. `RestartCount` restarts at one on each replacement channel, so it is not an event identity. Managed audio now assigns a monotonically increasing `PlaybackRequestSerial` on every Play and Restart; the presenter consumes that serial. Hidden proof clicks control 47 twice and requires the second serial to increase. Foreground proof physically clicks SFX Test twice and observes two distinct `AUDIO_PLAYBACK_STATE bus=CONFIG-SFX[3] id=0x44F0 playing=True` events. Regression evidence is retained in `Ported Game/TestArtifacts/visible-configuration-sfx-repeat-repro/`; passing evidence is part of `Ported Game/TestArtifacts/visible-configuration-character-pass/`.
