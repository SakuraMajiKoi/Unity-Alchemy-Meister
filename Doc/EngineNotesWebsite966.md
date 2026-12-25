# Where and how much the AGE engine website helped (review 966)

**Source:** [reverse-engineering notes on the AGE engine](https://claude.ai/artifact/8K13Vipgj6dw2h1S2T2Bhg), author unknown to
us, read on 24-25 December 2026. It credits OpenMaidEngine (MIT licence) for opcode meanings and the
first description of the save format. We used the site as a list of claims to check, never as evidence. Our proof is always
our own: `age.exe` build 433, the effective game files, or earlier research here.

**Limits:** the review itself was a reading job. Findings 1 and 2 were then written as patches and tested without a window
(see "What was changed"). No player and no run of the original has shown any effect yet. "Derived" means worked out from code.

## Summary

**It helped a little directly, and more indirectly.** Most of what applies to our build was already known. Its page on
engine settings made us compare the port with the settings that *this game* ships. That comparison found two wrong values in
the port and answered an open question about the disclaimer. The site itself does not list the game's values.

| Class | Claims |
|---|---|
| Already known and equal | 17 |
| New, confirmed by our own evidence | 6 |
| New, not proved | 5 |
| Contradicts our evidence | 5 |
| Not applicable to build 433 or to our port | 5 |
| **Total checked** | **38** |

The count is by claim or closely related group of claims, as numbered in the last table.

**No help for:** voices (nothing we lacked), the time of a load or a start, and the open opcodes 0x227, 0x22E and 0x1BD.

## Useful findings

1. **Mouse wheel during a message.** The game sets wheel up to action 8 and wheel down to 9, and switches "redraw text on key"
   off. The port and the waiting message patch use the engine defaults 3, 1 and on. In the original, wheel up should open the
   message log and wheel down should do nothing (derived). *Changes for us:* a second patch corrects the values.
2. **Small readings above the text (ruby).** The game sets `RubyShiftMode` to 1. The port has a fixed 0, based on a wrong note
   that the field has only one writer. With the default text style the readings are one pixel too high now.
3. **Click during the disclaimer.** The native value of `EffectSkipOnClick` is 0, as the port has it. The click does not shorten
   the disclaimer; it stays queued and skips the logo film (derived). *Changes for us:* patch 5 of the start design must
   deliver the click, not change the setting.
4. **Opcodes 0x82 and 0x83.** They ask which text is shown and draw it again in new colours. Only the five CONFIG scripts use
   them. Our opcode index still says "purpose unresolved". The exact native behaviour remains to be read.
5. **Sharper text after C3.** Build 433 already contains the mode that draws letters at display size
   (`VirtualFullScreenType` 2). An option for sharp text would therefore follow a real engine mode.

Exact changes with proof for 1 to 3: `Tools/Artifacts/Web966/proposals.md`.

## What was changed

Two patches, delivered and not yet part of the workspace source. They follow `save966-message.patch`, wheel first.

| Patch | Change | Proved without a window |
|---|---|---|
| `Tools/Artifacts/Web966/web-wheel.patch` | The settings for wheel up, wheel down and text redraw come from the game file; the engine defaults remain for a game without them | On save 66, wheel up opens the message log and the same message returns; wheel down changes nothing. All 11 message cases and two new ones pass. With the redraw staged to "on" the port still refuses it |
| `Tools/Artifacts/Web966/web-ruby.patch` | The reading shift comes from the game file | A staged line with a two-letter reading: with 1 it sits exactly one pixel lower than with 0, and the line below does not move. The message log after a font change draws the same three pictures as before |

- **Old saves still load:** the settings are not part of a save. A town save that an earlier build wrote loads and gets the new values.
- **How much is visible:** little. The game has 3,072 places with a reading; 2,962 of them are blank. About 110 show one, mostly item
  texts, plus the sample on two CONFIG pages and ten places in eight stories.
- **Stored pictures:** no tested digest changed. Recorded pictures of the CONFIG text page show a visible reading
  (`CanonicalConfig662.md`), so they should differ by that one pixel row when they are made again. No reference was updated.
- **Quick look for a person:** CONFIG, text page: the small reading above the sample, compared with the original.

Two older faults turned up; neither patch causes or repairs them:

1. **The message log refuses a page that contains a line with a reading, even a blank one** ("ruby replay 4568D4"). The fixture
   confirms the refusal in the text owner; the refused command would stop the session. 119 scripts have such lines, and the wheel
   makes the log easier to open. This deserves the next repair.
2. After loading a save made inside a story, the small font has no size until the next scene starts. A visible reading in the
   rest of that scene is refused.

## Contradictions

| Site says | We find | Standing |
|---|---|---|
| This game uses full-screen type 2 | The default is 0, the game file has no key and the player's file says 0. Only the code for type 2 exists | ours, for this copy |
| Fixed-width letters before build 443 | Build 433 has proportional letters, and this game switches them on | ours |
| Every build reads keys, mouse and gamepad for the whole PC, so typing elsewhere advances text | Partly. Clicks and key presses arrive as messages to the game window. Held keys are read without focus only with `ScreenMode` 0, which the site calls full screen; with 1, the player's setting, they stop. The gamepad is always read | ours, from code |
| Saves contain no strings (tested on another game) | Our saves hold a bank of string variables (802 entries) | ours, for this game |
| 2,121,231 script instructions | We count 2,161,326. Scripts, opcodes and voice calls agree exactly, so the counting method probably differs | open |

The port ignores held keys and the gamepad without focus. For held keys with `ScreenMode` 1 this equals the original. The rest is
friendlier than the original; keep it, but list it as a deliberate difference.

## Follow-ups, in order of benefit

| # | Work | Owner file | Effort | Test that can falsify it |
|---|---|---|---|---|
| 1 | Patch delivered: wheel and redraw values from SYS4INI, together with the message patch | `Sys4NativeAdvText.cs`, `Sys4NativeMessageConfig.Snapshot819.cs`, patch 966 | small | `--message966 66:wheelup` opens the log; `66:wheeldown` changes nothing |
| 2 | Patch delivered: `RubyShiftMode` from SYS4INI | `Sys4NativeAdvText.cs`, `Sys4NativeHistoryRender679.cs` | small to medium | ruby position with effect 3, compared with an original picture |
| 3 | Keep a click during the disclaimer and let it skip the logo film | `Sys4CanonicalFieldDevelopment.cs` | medium | headless click at pass 20: still 313 passes, film ends at once |
| 4 | Compare every SYS4INI key with the port's fixed values | read only, then `Sys4NativeMessageConfig` | small | each key has a reader, or a reason why not |
| 5 | Read the native code of `CoexistMesSkip` (this game: 1; no reader in the port) | research note | small | the two readers, 00406BF2 and 00406CE7 |
| 6 | Describe 0x82 and 0x83 fully, then compare the port | `OpcodeIndex.md`, CONFIG owner | medium | text sample in CONFIG1 after a colour change |
| 7 | Look for the window menu commands (0x9Cxx) in `agerc.dll` | `WindowMenuAndPortOptions.md` | small | the ids are in the menu resource or not |
| 8 | After C3: optional text at display size | `Sys4NativeAdvText.cs` line 114 | large | pictures at scale 1 stay byte-equal |

## All claims checked

K known, N new and confirmed, U unproved, X contradiction, A not applicable.

| # | Class | Claim | Our evidence, or the smallest check |
|---|---|---|---|
| 1 | K | Kamidori sheet: 732 scripts, 269 of 437 opcodes, 25,760 voice calls, 18,405 catalogue rows | `OpcodeCensus/summary.json`, effective SYS4INI: all equal |
| 2 | X | 2,121,231 instructions | 2,161,326 in our census |
| 3 | K | Text box 833 x 108 at 96,437; font 22; spacing 10; two lines | `SYSTEM4.BIN` 0x0D, 0xC0, 0x240, 0x260; the port runs these commands |
| 4 | K | Speaker in global 12397, money in 0x7EA39 | `Plan.md` line 4184 (0x306D), `DebugFieldMap665.md` |
| 5 | K | `ClickOnUp`: action on release | game value 1; `CombatNativeInputDispatch.md`, already in the port |
| 6 | K | `CancelMesSkipOnClick` | game value 2; already in `Sys4Vm.cs` |
| 7 | N | `EffectSkipOnClick`, default 0 | 00471270; five readers in 00411A40; not set by the game |
| 8 | N | `WheelKeyUp`/`WheelKeyDown`, defaults 3 and 1 | 00471270; the game sets 8 and 9 (00473780) |
| 9 | N | `ReDrawTextOnKey`, default 1 | 00471270; the game sets 0 |
| 10 | K | `AdvanceMesOnWheel`, default 0 | 00471270, player's file 0 |
| 11 | N | `RubyShiftMode` exists in 433 | 00415C1D writes it to font field 355E8; the game sets 1 |
| 12 | U | `CoexistMesSkip` | exists, game value 1; meaning not read (follow-up 5) |
| 13 | K | 433 has `UseProportionalFont`, `BlankExtentMode`, `AntiFontLevel` | game values 1, 1, none; `Sys4CanonicalFonts.cs` 75 |
| 14 | X | Fixed-width letters before 443 | see above |
| 15 | X | This game is type 2 | see above |
| 16 | N | Display-size text mode exists (type 2) | 00413918-00413936 calls 004596F0 |
| 17 | X | Input is read for the whole PC | see above; 00465A60 and 0048E038 |
| 18 | K | Music fades to 50 while a voice plays | 00471270, player's file 1 and 50 |
| 19 | K | 0xC4 plays a voice, 0x1CF lowers the music, several voice channels only from 445 | one channel (12) in 433; bits used in 00411A40; the port still needs its own voice work |
| 20 | N | 0x82/0x83 ask for shown text and redraw it | 0041CEC0, 00427EB0; CONFIG1 0x1025, 0x102C |
| 21 | K | 0x27 reveals in strips | one call, SC1050; matches our transition modes 4 to 8, adds no detail |
| 22 | K | 0x7B/0x199 set the target for right click and Space | HIDEWIN route, `Save966Message` |
| 23 | U | Names for 0x25A, 0x2BD, 0x246 | read each handler when its script is worked on |
| 24 | K | Save container: header, seed, LZSS, six banks | `SaveFormat.md` lines 54-66 |
| 25 | X | Saves contain no strings | see above |
| 26 | K | Loose files win over archives | `VfsAndPrologue.md` |
| 27 | K | Catalogue, script header and coded text formats | our readers read the complete game |
| 28 | K | AGF picture and LZSS formats | our readers |
| 29 | K | Default keys: Enter/Z, Space, Ctrl, X, Page Up/Down | `SYSTEM4.BIN` 0x1A8-0x1CB |
| 30 | K | Line-break rules and their error text | text present in `age.exe`; `NativeAdvText.md` |
| 31 | U | Window menu commands 0x9Cxx | follow-up 7 |
| 32 | U | Names of the 32 wait bits | nine fit our uses (movie, voice, skip, choice, text and others); bit 10, our graphics wait, is unnamed there |
| 33 | U | Built-in debug menu text | not found in `age.exe` or `agerc.dll`; scripts not searched |
| 34 | A | Cache drawn letters | the port already does; 2-5 ms per menu |
| 35 | A | Original wastes time in an empty message loop | part of the original engine only |
| 36 | A | Renaming `age.exe` avoids a slow AMD profile | graphics driver matter of the original |
| 37 | A | Loader based on Direct3D 9, picture swaps, translation patches | tools for the original; we have our own renderer |
| 38 | A | Flexible window size | from build 472 by the site's own account |

Subjects on which the site offers nothing: 0x227 and 0x22E (used in SC0600, SC2060 and SC6400), 0x1BD (used only by HISTORY.BIN,
to play a voice in a loop) and measured load times of the original.
