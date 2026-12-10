# Native Opcode Evidence

## Darkshade native leads — not investigated yet

The [documentation reconciliation](DarkshadeReconciliation.md) retains new external claims in the [uninvestigated intake](<Game Systems/DarkshadeUninvestigated.md>): native append opener `0x401410` may differ from the base patch trampoline (N15); feature flags may restrict constructor-registered handlers and external exports claim broader coverage (N16); six-bank swaps, allocation padding/sentinel extent and observation helpers need scoped layout checks (N17); AGERC callback/provider linkage and full direct raw93/raw09 effects extend the current native frontier (N29/N30).

All are **not investigated yet** here. Matching executable/script hashes establish identity, not these additional semantics. External user approvals and reported IDA/live passes are attributed claims. Existing byte-pinned handler contracts, proof scopes and acceptance gates remain preferred; no conflicting claim was imported.

## Reproducible analysis boundary

Analysis is read-only and clean-room. Generated Ghidra projects/reports live under ignored `Tools/Artifacts/`; only independently described interfaces and behavior enter Unity source.

Pinned native input:

- `Ported Game/Original Game/age.exe`
- size: 2,183,936 bytes
- SHA-256: `977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4`
- Ghidra: 12.1, `x86:LE:32:default:windows`, image base `0x00400000`

Reproducible helpers are in `Tools/Automation/GhidraScripts/`. Reports are evidence artifacts, not shipping source.

## Opcode `0x1BB`

The native dispatch constructor initializes 1,024 handler slots. Slot `0x1BB` points to a handler whose Shift-JIS error text names the command `SetTB`.

Observed contract:

| Input | TB state after call |
|---:|---:|
| `0` | `0x80000000` |
| `1` | `0x00000000` |
| other | invalid-argument path |

The handler uses the ordinary VM argument resolver, so dynamic integer operands are permitted by the native interface. Current startup and first-scene samples use literals exclusively.

Call-site cross-check:

| Script | Calls | Literal `0` | Literal `1` |
|---|---:|---:|---:|
| `GAMESTART.BIN` | 3 | 1 | 2 |
| `SC0000.BIN` | 2,072 | 1,036 | 1,036 |

Confidence: high for dispatch identity, name, arity, validation, and bit-level mutation. Confidence: unknown for the expanded meaning of “TB”; runtime and documentation intentionally retain the native abbreviation.

## Next native target

## Opcode `0x1A3`: restore current-data integer

Dispatch slot `0x1A3` points to native handler `0x00428BD0`. Handler:

1. Canonicalizes one integer destination (`global-int`, `global-int-ptr`, or `local-int-ptr`).
2. Builds current-data key using format `%c%8.8x`, category byte `3`, and canonical global integer index.
3. Looks key up in engine current/save-data map.
4. Writes found integer to destination; missing key writes `0`.

Neighbor opcode `0x1A2` independently confirms inverse operation: read destination value, build same category/index key, store value in current-data map. “String lookup” in older tool labels describes string-keyed map implementation, not string payload. Runtime label is therefore `restore-current-data-int`.

Call-site cross-check:

| Script | Calls | Direct global (`3`) | Local pointer (`12`) |
|---|---:|---:|---:|
| `GAMESTART.BIN` | 48 | 18 | 30 |
| `SC0000.BIN` | 0 | 0 | 0 |

First calls at `0x5C`, `0x68`, and `0x74` target direct global slots `0x320C`, `0x320D`, and `0x320E`. Clean new-game map is empty, so all restore to zero.

Confidence: high for dispatch identity, key construction, accepted destination families, hit/miss behavior, and paired store/load relationship.

## Next native target

## Opcode `0x8C`: unconditional jump

Dispatch slot `0x8C` points to native handler `0x0041DB20`. Handler resolves one signed integer argument:

- `-1`: sentinel; leave cursor unchanged and continue fallthrough;
- otherwise: set cursor to `script_instruction_base + target * 4`;
- native handler performs no target bounds check.

Managed VM preserves header-relative word arithmetic. Invalid targets become deterministic `MissingInstruction` stops instead of unsafe memory access. Step limit remains active across backward jumps.

Cross-check:

| Script | Calls | Literal targets | Valid instruction boundaries | `-1` sentinels |
|---|---:|---:|---:|---:|
| `GAMESTART.BIN` | 99 | 99 | 99 | 0 |
| `SC0000.BIN` | 901 | 901 | 901 | 0 |

First startup jump at byte `0x94` uses word target `0x20`, producing byte target `0xBC`. VM executes comparison there and advances to next unsupported command.

Confidence: high for dispatch identity, signed sentinel, target unit/base, and cursor mutation.

## Next native target

## Opcode `0xA0`: conditional jump

Dispatch slot `0xA0` points to native handler `0x0041E100`. Handler resolves three integer arguments:

1. condition;
2. target selected when condition is nonzero;
3. target selected when condition is zero.

Selected `-1` preserves fallthrough. Other selected values use same `script_instruction_base + target * 4` addressing as `0x8C`. Managed invalid targets remain safe `MissingInstruction` stops.

Cross-check:

| Script | Calls | Static target values | `-1` sentinels | Valid non-sentinel targets |
|---|---:|---:|---:|---:|
| `GAMESTART.BIN` | 147 | 294 | 147 | 147 |
| `SC0000.BIN` | 1,634 | 3,268 | 1,634 | 1,634 |

All target arguments are literals. Every call has one sentinel and one target landing on a decoded instruction boundary. Conditions use literals, direct globals/locals, and integer pointers.

First startup branch at `0xD8` reads `local-int 0x408 = 1`, selects true target `-1`, and falls through. Following add executes.

Confidence: high for truth rule, argument order, sentinel, target addressing, and condition operand families.

## Opcodes `0x61`-`0x63`: integer pointer addressing

Batch dispatch export maps `0x61`, `0x62`, and `0x63` to neighboring native handlers. Shared address resolver accepts direct global/local integer slots and bound global/local integer pointers.

- `0x61`: bind destination pointer to `base + index * 4` bytes, normalized by managed VM as integer-slot `base + index`.
- `0x62`: same operation with negated index.
- `0x63`: bind destination pointer directly to resolved source address.
- Pointer destinations use type `6` (global pointer variable) or `12` (local pointer variable).
- Native code performs unchecked pointer arithmetic and no bounds check. Managed VM preserves 32-bit wraparound while retaining explicit global/local storage scope; no host pointer is exposed.

First authentic `0x61` at `0x110` binds local pointer `0` to global integer slot `0xFD342 + local[0x409]`. Clean startup has index zero. Following current-data restore therefore targets global slot `0xFD342`.

Call-site inventory proves `0x61` is heavily reused: 64 calls in `GAMESTART.BIN`, 1,951 in `SC0000.BIN`. Old `lookup-array` label was misleading because handler calculates an address; runtime label is `index-int-pointer`.

Confidence: high for integer destination/base/index types, element width, forward/reverse arithmetic, pointer copy, and absence of native bounds checks. String-pointer sibling `0x65` and inline-array copy `0x64` remain unimplemented pending separate normalized storage contracts.

## Opcodes `0x8F` and `0x5`: same-script call/return

Batch dispatch export covered `0x8B`-`0xA0`. `0x8F` at native handler `0x0041DCB0` is same-script subroutine call, paired with return opcode `0x5` at `0x004184F0`.

- `0x8F` saves word offset immediately after its one-argument instruction, then increments current context's 256-entry return-stack depth.
- Non-sentinel target becomes `script_instruction_base + target * 4`.
- Target `-1` immediately cancels stack push and preserves fallthrough.
- `0x5` decrements stack depth, loads saved word offset, and resumes at matching byte boundary.
- Managed runtime rejects empty return stack and depth beyond 256 instead of accessing unsafe native memory.

Call-site inventory: 20 startup calls and 3,374 first-scene calls. All 20 startup targets are literals. First call at `0x2E4` targets `0x20AC`, executes three integer moves, then returns to `0x2F0`.

Neighbor handlers `0x8B`, `0x8D`-`0x8E`, and `0x90`-`0x97` control script contexts, waits, or external engine/window state. They are not compatible same-script control flow and remain unimplemented rather than guessed.

Confidence: high for stack capacity, saved return offset, target arithmetic, sentinel rollback, and return behavior.

## Opcode `0x64`: inline integer-array copy

Dispatch slot `0x64` points to native handler `0x00427880`. Handler resolves destination integer address and array word offset, reads length word, then copies each following 32-bit integer into consecutive destination slots.

Native runtime stores integers obfuscated with per-process random key at engine field `0x593AC`. Handler applies native decode rotation/XOR while copying. Constructor evidence proves key is randomized each run; loader evidence proves disk/footer values are logical signed integers before runtime storage normalization. Managed VM therefore stores disk values directly and does not reproduce irrelevant in-memory obfuscation.

Reproducible inventory results for `GAMESTART.BIN`:

| Length | Arrays | Elements |
|---:|---:|---:|
| 4 | 74 | 296 |
| 5 | 2 | 10 |
| 8 | 1 | 8 |
| 12 | 5 | 60 |
| **Total** | **82** | **374** |

All destinations are direct local integer slots. Arrays are unique, length-prefixed, contiguous footer records. First record at `0x7AB8` contains signed values `[-1, -1, 23, 1]` and initializes local slots `605..608`.

Managed parser retains immutable signed values keyed by source word offset. VM supports direct global/local destinations and bound integer pointers, rejects missing arrays, and preserves empty arrays. Parser rejects lengths crossing footer/table boundary.

Confidence: high for source offset unit/base, signed logical values, sequential destination arithmetic, length semantics, and native obfuscation boundary.

## Opcodes `0x1F4`-`0x1FB`: renderer and texture state

Headless batch dispatch export maps the complete adjacent family:

| Opcode | Native handler | Verified contract |
|---:|---:|---|
| `0x1F4` | `0x00417C30` | begin/nest atomic update |
| `0x1F5` | `0x00417C80` | end/unnest atomic update |
| `0x1F6` | `0x00417CD0` | reset renderer batch state |
| `0x1F7` | `0x004202A0` | invalidate first layer plus count; count `<=1` touches one |
| `0x1F8` | `0x00420300` | replace texture ID; create `(id,width,height,kind)` |
| `0x1F9` | `0x00420390` | replace texture ID; load `(source,id,color-key)` |
| `0x1FA` | `0x004204E0` | release texture ID |
| `0x1FB` | `0x00420550` | place `(layer,texture,x,y,width,height,offset-x,offset-y)` |

Create/load/release first release an existing VM-owned resource for the same ID. Native create callee `0x0047D980` also replaces its renderer slot. Draw computes right/bottom as `x+width` and `y+height`, converts offsets to floats, then writes the layer command through `0x004855E0`. Managed state preserves logical IDs and geometry without exposing Direct3D objects.

Inventory totals across `GAMESTART.BIN` / `SC0000.BIN`: create `5/19`, load `2/2`, release `4/512`, draw `40/60`, begin/end `1/1` and `1065/1065`. Synthetic regression covers every opcode, nested depth, count-zero invalidation, duplicate replacement, load replacement, release, draw geometry, and mutation-free invalid operands.

Confidence: high for dispatch identities, arities, argument order, ownership replacement, rectangle arithmetic, and minimum invalidation count.

### Texture source resolution and first composition

`0x1F9` handler `0x00420390` resolves argument 1 through `0x0044EAB0`, seeks the returned archive entry with `0x0044E650`, then loads BMP or compressed ACGF through renderer path `0x0047B700`. Plain IDs use zero-based global `SYS4INI.BIN` row order; encoded IDs with a nonzero top byte select an external archive/module table and remain future work.

Pinned startup calls resolve `0x44F3 → SO023.AGF` and `0x45AF → SO026.AGF`. VFS resolution intentionally maps ordinal to logical name before applying override precedence. Thus translated loose `patch/SO023.AGF` wins over Japanese archive bytes without changing VM IDs.

Layer-call semantics are now visually cross-checked: `x,y,width,height` select source-atlas rectangle and final `offset-x,offset-y` place that rectangle on 1024×576 canvas. Authentic state contains 49 records; 48 reference active texture 43 / `SO023.AGF`, while layer 54000 references released texture 17 and is skipped. Ordered composition produces complete translated Game Setting screen. PNG golden SHA-256: `86984112F67A87D48E647EEA3AD246D371DCEB6A020C94C7029B21ED6F1FBEFC`; 577,675 non-black pixels.

Confidence: high for plain-ID mapping, VFS override behavior, source/destination geometry, active source, and deterministic composition. Encoded high-byte source IDs and exact native clear/blend behavior outside current opaque translated sample remain open.

## Opcodes `0x20C`-`0x20E`: present, target, clear

Dispatch and direct-callee evidence:

- `0x20C` → handler `0x00417D40` → renderer `0x00489C40`: process queued layers and present/flush frame.
- `0x20D` → handler `0x00420E40` → renderer `0x00480020`: select render target.
- `0x20E` → handler `0x00417D90` → device clear through `0x00477AC0`: clear color and depth using black, depth `1.0`, stencil `0`.

Target selection uses unsigned boundary: IDs `0..999` require an existing texture slot; values `>=1000`, including negative signed values, select default backbuffer and normalize native current-target state to `-1`. Missing texture logs failure and leaves current target unchanged. Opcode handler does not turn renderer failure into script failure; managed model records deterministic failure count.

Across both pinned scripts: `0x20C` 30 calls, `0x20D` 46 calls, `0x20E` 25 calls. Dominant sequence is bind texture `1` or `2`, clear, present, then bind variable-held default target. First authentic sequence does exactly this with texture `1` and returns to backbuffer.

Confidence: high for dispatch, unsigned boundary, resource requirement, failure preservation, fixed clear inputs, and present ordering.

## Opcode `0x23D`: transient texture sweep

Dispatch slot maps to handler `0x00417E90`. Handler iterates texture IDs `42` through `999` inclusive. For each ID it releases VM-owned auxiliary resource when present, zeroes that slot, then invokes renderer texture release. Exact visit count: 958.

Managed state mirrors ownership effect without native COM pointers. IDs `41` and `1000` remain untouched. Synthetic regression creates boundary textures `41`, `42`, `999`, `1000`; sweep removes only `42`/`999`, records one sweep and 958 visits.

Neighbor classification:

- `0x238` (`0x00421F50`) resets one scalar field and assigns another from its argument.
- `0x24E` (`0x00422EA0`) assigns a separate scalar field from its argument.

Neither touches texture/renderer storage. Meaning requires consumer analysis; both remain unimplemented rather than guessed.

Confidence: high for sweep start/end, visit count, ownership release, and neighbor exclusion.

## Opcodes `0x131`, `0x135`, `0x136`, `0x13F`: configuration and bits

`0x131` handler `0x0042A480` retrieves integer config key `message/MesWinAlpha` and writes it to argument 1. Native config registration at `0x00471270` pins default `8`; setter evidence accepts unsigned values `0..16`. Load/save consumers use same key. Managed VM exposes configurable `MessageWindowAlpha`, defaulting to `8`, and records reads.

Bitfield handlers share direct integer operand storage:

- `0x135` (`0x0042A560`): `arg1 = arg1 | (1 << arg2)`.
- `0x136` (`0x0042A5D0`): `arg1 = arg1 & ~(1 << arg2)`.
- `0x13F` (`0x0042A7F0`): `arg1 = ((arg2 & (1 << arg3)) != 0 ? 1 : 0)`.

Bit indices use unsigned comparison and must be below 32. Managed invalid indices fail before mutation. Synthetic regression covers configured/default alpha, bit 0, bit 3, bit 31, clear/test results, and index 32 rejection.

`0x12C` performs array/string-backed lookup; `0x140` invokes external/plugin API with strings. Neither shares config/bit storage; both remain unimplemented.

Confidence: high for alpha key/default/range, destination behavior, bit operand order, mask width, and invalid-index boundary.

## Opcodes `0x202`/`0x203`: layer properties

Handlers `0x004208C0`/`0x00420990` call renderer functions `0x00485740`/`0x004856F0`. Both ensure a layer record, resolve negative color operands from the record's current color, clamp explicit alpha above 255, and pack `ARGB = alpha<<24 | rgb&0xFFFFFF`.

- `0x203(layer, blendMode, alpha, rgb)` writes native offsets `+0x30` and `+0x60`. Paired original-engine CONFIG tab captures plus the authored CONFIG callback prove `blendMode=1` is additive composition. CONFIG copies the hovered tab layer, then applies `(1, 0xC0, 0xFFFFFF)`; additive composition brightens the complete face and gear while normal source-over leaves the identical opaque face unchanged.
- `0x202(layer, field38, field4C, alpha, rgb)` only mutates records whose flag bit 0 is set; it ORs flag bit 1, zeroes `+0x34`, and writes `+0x38`, `+0x4C`, and color `+0x64`.
- Native record constructor `0x00478A40` initializes both colors to `0xFFFFFFFF`; newly ensured records are inactive until drawn.

Pinned scripts contain 203 `0x202` calls and 202 `0x203` calls. Synthetic tests cover replacement, inherited alpha/RGB, >255 clamp, native offsets/flags, inactive-layer gating, and exact mode-one additive arithmetic. Authentic startup performs 38 `0x203` writes, executes 1,014 instructions, and stops at `0x25 @ 0xAC8`. Five real-window CONFIG hover captures match the original bright-face family under `Ported Game/TestArtifacts/visible-configuration-tab-highlights/`.

Confidence: high for numeric storage/update rules and `0x203` blend mode one. Other non-color scalar values remain intentionally unnamed until independently proven.

## Opcodes `0x22`/`0x24`/`0x25`: image transitions

Handlers `0x0041AB80`, `0x0041AD80`, and `0x0041AE80` share transition renderer `0x0043A780` and timer setup `0x0044C8C0`:

- `0x22(image, duration)` selects native transition mode 1; suppressed effects immediately fill black.
- `0x24(image, duration)` selects mode 3; suppressed effects immediately fill white.
- `0x25(source, destination, duration)` selects mode 4; suppressed effects immediately draw destination.
- Duration `<=64` uses unchanged timer count and pixel step 16. Duration `>64` uses signed truncating division by 16 and pixel step 1. Timer zero becomes one.
- Normal path ORs native control flag `0x8`; native flag `0x08000000` selects immediate fallback.

Each opcode occurs once in pinned `GAMESTART.BIN`. Synthetic tests cover all modes, threshold branches, zero normalization, stored operands, and suppressed fallback. Authentic `0x25(1,2,30)` executes once, reaches 1,023 instructions, and stops at `0xB4 @ 0xB8C`.

Confidence: high for transition identity, operands, modes, timing, flags, and fallback targets/colors.

## Opcodes `0xB4`/`0xB5`/`0xB6`: sound-effect channels

Handlers `0x0041E250`, `0x0041E290`, and `0x0041E2D0` target native audio manager at VM offset `+0x1401C`:

- `0xB4(soundId, channel)` resolves sound data, replaces channel backend, supports RIFF/OggS/AOGG payloads, and stores sound ID in 13-entry identity table.
- `0xB5(channel)` invokes loaded backend with position/control value zero, restarting playback without changing identity.
- `0xB6(channel)` releases backend and clears identity table entry.

Native channel domain is 0..12. Some backend paths only log unsafe IDs; managed VM rejects unsafe play and ignores unsafe/missing restart/stop deterministically. Synthetic tests cover replacement, restart, stop, absent control, channel 13, and no mutation after invalid play.

Pinned scripts contain 41/34/32 calls. Authentic startup executes `0xB4(0x3443,2)`, records one active channel, reaches 1,024 instructions, and stops at `0x109 @ 0xBA0`.

Confidence: high for channel width, operand order, identity lifecycle, restart-zero, backend replacement, and supported stream signatures.

## Opcodes `0x108`/`0x109`/`0x10A`: mouse and cursor state

Handlers `0x00429A70`, `0x00429AC0`, and `0x0041F570` share the native window/input state:

- `0x108(destination)` queries physical left/right buttons with `GetAsyncKeyState`. It maps them to logical bits 0/1 using `SM_SWAPBUTTON`, writes zero when the native window is unavailable, and writes the mask to its destination.
- `0x109(xDestination, yDestination)` uses `GetCursorPos` plus `ScreenToClient`, applies window-decoration and virtual-fullscreen transforms, then writes logical game coordinates. Missing window state writes `-100000` to both destinations.
- `0x10A(x, y)` applies the inverse display transform, calls `ClientToScreen`/`SetCursorPos`, and has no destination write.

Managed `Sys4InputState` stores deterministic logical coordinates and physical-button/swap state. The Unity presentation adapter can later source live OS input without contaminating VM tests. Synthetic coverage proves mixed local/global destinations, cursor set/query, unavailable sentinel, unavailable button zero, and swapped-button mapping.

Pinned scripts contain 1/14/15 calls. Authentic startup executes one `0x109` query, reaches 1,027 instructions, enters one additional subroutine, and stops at `0xFB @ 0x10E0`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-108-10A/`, including all handlers and helpers `0x00465C00`, `0x00465BB0`, and `0x00477310`.

Confidence: high for operands, writes, unavailable behavior, button mapping, logical coordinate boundary, and display-transform ownership.

## Opcodes `0xFB`/`0xFF`/`0x100`/`0x101`: input callbacks

Handlers `0x0041F260`, `0x00417630`, `0x00417690`, and `0x00417860` expose native input callback control flow:

- `0xFB(actionIndex, targetWordOffset)` stores callback target in per-context 33-entry table. Script-visible indices must be `0..31`; invalid index throws natively.
- `0xFF` clears and captures held keyboard, logical mouse, and joystick actions, then resets callback scan index.
- `0x100` scans captured mask upward, pushes resume position on native 256-entry subroutine stack, and branches to registered callback. Missing/`-1` target cancels push/branch.
- `0x101` collects edge-triggered queued keyboard, mouse, and joystick actions to clear their pending state, clears input/control flags, and resets wait state.

Managed implementation keeps normalized held/triggered action masks and callback word offsets in `Sys4InputState`; OS polling remains presentation-adapter work. Synthetic regression proves registration, native index bound, ascending mask dispatch, callback return/resume, flush, counters, and 256-entry shared stack behavior.

Pinned scripts contain 11/1/1/2 calls. Authentic startup executes all 11 registrations, reaches 1,038 instructions, and stops at `0xCC(50,0x304) @ 0x11BC`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-0FB-101/`, including four handlers, shared argument reader, held-input aggregator `0x00466200`, edge-input aggregator `0x004661C0`, and six direct keyboard/mouse/joystick collectors.

Confidence: high for callback table width, operands, bounds, scan order, branch/return behavior, collector distinction, and authentic registrations.

## Native logical input defaults and external dispatcher

Input constructor `0x00465F70` initializes the 256-entry virtual-key table to `-1`, calls default-key initializer `0x00465540`, then assigns seven action indices:

| Action | Native virtual key | Unity mapping |
|---:|---|---|
| 0 | `VK_UP` (`0x26`) | Up Arrow |
| 1 | `VK_RIGHT` (`0x27`) | Right Arrow |
| 2 | `VK_DOWN` (`0x28`) | Down Arrow |
| 3 | `VK_LEFT` (`0x25`) | Left Arrow |
| 4 | `VK_RETURN` (`0x0D`) | Enter, keypad Enter, left/right mouse |
| 5 | `VK_SPACE` (`0x20`) | Space |
| 6 | `VK_BACK` (`0x08`) | Backspace |

Held collector `0x00465A80` ORs mapped keyboard actions directly. Mouse collector `0x00465B30` uses swapped-button slot selection then adds four to configured mouse action; zero-initialized default slot therefore maps physical mouse buttons to action 4. No Escape mapping is claimed.

Authentic `GAMESTART.BIN` contains isolated `0xFF @ 0x10C0`, `0x100 @ 0x10C4`, `ret @ 0x10C8` subroutine at word offset `0x421`, with no static script caller. Managed host identifies this exact sequence and invokes it only for nonzero input masks. External-host-entry status is inferred from isolated callback shape plus absence of static callers; action collection and mapping are directly proven natively.

Hidden confirm proof runs 60 idle frames, delivers action 4 once, and releases it. Confirm frame executes 16 instructions, dispatches registered callback target `0x5F0`, returns through both stack frames, and reaches healthy `0xC8(1) @ 0xC34` wait at cumulative 1,503. Release reaches 1,510 and does not redispatch input.

Evidence: `Tools/Artifacts/OpcodeBatch/native-input-map/` plus prior `native-0FB-101/` collectors.

Confidence: high for key/mouse action indices and authentic action-4 callback behavior; medium-high for host invocation of isolated dispatcher entry because native outer event-loop caller is indirect.

## Opcodes `0xC8`/`0xCC`/`0xCD`: waits and timer callbacks

Handlers `0x0041EFB0`, `0x0041F060`, and `0x00418810` share native timer setup helper `0x0044C8C0`:

- `0xC8(milliseconds)` calls Win32 `Sleep` directly for signed values below 10. Values 10 or greater set wait control bit and arm timer. Suppressed-wait flag skips both paths.
- `0xCC(milliseconds, targetWordOffset)` stores callback target plus originating script identity and arms timer.
- `0xCD` checks elapsed interval/suppression, resets the timer origin while retaining the registration, pushes resume offset on the shared 256-entry stack, validates script identity, and branches to the registered target. `-1` target cancels dispatch.
- Shared timer normalizes duration zero to one and records active/start/duration.

Managed `Sys4TimerState` uses virtual milliseconds and never blocks the test process. Both sleep paths return a structured `Waiting` boundary. Timer registration sets the next deadline without advancing time; each due `0xCD` dispatch advances the deadline and preserves the target, matching the native reset-and-retain behavior.

Authentic startup registers `0xCC(50,0x304)`. Initial frame 2 reaches 1,053 instructions before the callback is due; frame 60 has dispatched it once and reaches 1,487 instructions. Moving the cursor then reaches a second dispatch at virtual 100 ms.

Evidence: `Tools/Artifacts/OpcodeBatch/native-0C8-0CD/`.

Confidence: high for operands, threshold, zero normalization, periodic callback retention, stack behavior, and wait boundary.

## Opcode `0x192`: string assignment

Handler `0x0042C950` marks the operation as string-valued, resolves argument 2 with shared reader `0x00425750`, then passes the copied value and destination argument 1 to writer `0x0042C600`. The writer accepts direct global/local string slots (`5`/`B`) and global/local string pointers (`8`/`E`); invalid destination types enter the native exception path. Managed implementation resolves the same four destination forms and stores an immutable string value, so no mutable alias is introduced.

Synthetic proof copies global slot 7 through local pointer 3 into local slot 9, then copies local slot 9 into global slot 8. Authentic `UNITECH.BIN` executes one assignment at `0xEEC`, then calls numeric script `0xD1`; VFS resolves it to `CALCCC.BIN`. Execution enters depth 2 and reaches `0x6C @ 0x78`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-string-assignment/`, including handler, reader, and writer exports. Confidence: high for operand order, accepted direct/pointer destinations, value-copy semantics, and authentic control-flow result.

## Opcode `0x6C`: integer block zero-fill

Handler `0x00427B10` resolves argument 1 through shared integer-address helper `0x004261A0`, reads argument 2 through integer reader `0x004198D0`, and writes runtime field `+0x593B0` into each consecutive 32-bit cell while count remains positive. Initialization helper `0x004052E0` proves `+0x593B0` is encoded zero: it rotates the integer-obfuscation key's XOR-with-zero representation. Managed storage is decoded, so corresponding value is plain `0`.

Native signed `JLE` makes zero and negative counts successful no-ops. Managed runtime matches this and adds existing deterministic upper safety limit of 1,000,000 cells. Synthetic proof zeroes two cells through a local integer pointer and preserves value for count `-1`.

Authentic `CALCCC.BIN` executes five calls with counts `14,14,8,8,1000`, totaling 1,044 cells. This unlocks full calculation completion: `CALCCC.BIN` and `UNITECH.BIN` return, then root `GAMESTART.BIN` exits at `0x6BB8` with balanced external calls/returns and depth zero.

Evidence: `Tools/Artifacts/OpcodeBatch/native-copy-to-global/`; older upstream label `copy-to-global` is superseded by native semantics. Confidence: high for address/count order, zero value, signed no-op behavior, authentic counts, and completion path.

## Opcode `0x12E`: rectangle-array hit test

Handler `0x00429EE0` resolves a four-value bounds array, rectangle array, per-entry X/Y offsets, point, starting output index, and count. It scans from `output+1`, applies inclusive bounds, writes the first matching index, or writes `-1`. Authentic `GAMESTART.BIN @ 0xD6C` supplies locals `1`, `5`, `0x195`, `0x1F9`, and `0`; live values make rectangle 0 span offset `(646,374)` with size `177×54`. Cursor `(734,401)` therefore selects `Begin Game`.

Managed proof changes local `0x3F7` from `-1` to `0`, then authentic refresh copies layer `100→200` once with no missing source. Evidence: `Tools/Artifacts/OpcodeBatch/native-12D-12F/`.

## Opcodes `0x75`/`0x76`/`0x77`: text style

Handlers `0x0041CAF0`, `0x0041CB30`, and `0x0041CB90` set font size, primary color, and secondary color. Colors convert script RGB to native BGR before the font/text backend refresh. The managed text state records these script-visible values while leaving GDI allocation to Unity presentation. Evidence: `Tools/Artifacts/OpcodeBatch/native-075-077/` and helpers `0x004163D0`/`0x00452320`.

## Opcodes `0x1A4`–`0x1A7`: text runtime helpers

- `0x1A4(first,second)` stores both integer values directly in adjacent runtime fields `+0x14EA0/+0x14EA4`.
- `0x1A5(string)` resolves native string operand through helper `0x00418FF0`, then copies font-face value into text engine state through `0x0042C080`.
- `0x1A6(destination,string)` measures native byte string with `strlen`, shifts length right one, and writes result.
- `0x1A7(comment)` marks operand-consumption mode but performs no read or mutation.

String resolver proves types 2/5/8/11/14 are inline/global/global-pointer/local/local-pointer strings; integer operands can also stringify. SYS4 inline bytes are XOR `0xFF` and code page 932. Pinned translated `GAMESTART.BIN` contains one literal, `Prologue`, at word `0x1E9C`. Authentic hover executes font setter once and advances to `0x2BD`. Evidence: `Tools/Artifacts/OpcodeBatch/native-1A4-1A7/` plus helpers `0x00418FF0` and `0x0042C080`.

Confidence: high for direct field writes, string resolution, font copy, byte-length division, comment no-op, and operand types.

## Opcodes `0x078`, `0x08B`, `0x197`, and `0x2BD`: text presentation

- `0x2BD(enabled)` writes `700` when nonzero and `0` otherwise to `LOGFONT.lfWeight` in both active/scaled font records, then rebuilds font resources.
- `0x197(size)` stores the input, writes secondary `LOGFONT` height `-size` and width `-(size/2)` in both font records, then rebuilds secondary fonts.
- `0x078(value)` directly writes text-engine field `+0x55C` and refreshes font resources.
- `0x08B(value)` directly writes text-engine field `+0x564`. Its purpose and the purpose of `+0x55C` remain unnamed pending renderer-use evidence.

Authentic Game Setting hover applies `0x2BD(1)`, `0x197(8)`, `0x08B(10)`, and `0x078(3)`, then returns from subroutine word `0x1E0A`. The next honest frontier is external `call-script(0x44F4)`, opcode `0x03 @ 0x6718`. Evidence: `Tools/Artifacts/OpcodeBatch/native-presentation-batch/`, including rebuild helpers `0x00452320` and `0x0044EFE0`.

Confidence: high for operand count, exact writes/derived values, and font-weight/secondary-LOGFONT semantics; deliberately unresolved for the two standalone field meanings.

## Opcode `0x03`: external script call

Handler `0x00419F90` consumes one integer, rejects nesting beyond 40 active contexts, saves caller resume word, advances script depth, and calls loader `0x0040E6B0`. Loader resolves source through same global numeric-resource path, allocates fresh per-script locals/stacks, parses SYS4 header/tables, and begins callee at byte `0x3C`. Globals and engine subsystems remain shared. Native `0x05` returns within the current script; opcode `0x02` terminates the callee and restores its saved external caller context.

Pinned global ordinal `0x44F4` resolves to `GSMES.BIN`, `DATA1.ALF @ 0x4F89356A`, length 4,156. Managed VFS resolves ordinal to logical ID before applying precedence and caches parsed document. Synthetic proof validates fresh callee local 0, preserved caller local 0, shared global write, callee return, and depth accounting. Authentic hover enters `GSMES.BIN` and reaches first unsupported `0x07F @ 0x3C` at external depth 1.

Evidence: `Tools/Artifacts/OpcodeBatch/native-call-script/` and extracted read-only probe copy `Tools/Artifacts/CallScript/GSMES.BIN`.

Confidence: high for operand, 40-context cap, numeric resolution, fresh locals, shared globals, entry offset, caller resume, and return behavior.

## Opcodes `0x07F`, `0x1B5`, `0x06E`, `0x06F`: message tooltip lifecycle

- `0x07F(destination)` passes current runtime field `+0x14E98` through generic integer destination helper `0x00426750`; it saves message speed.
- `0x1B5(value)` writes field `+0x14E98` and persists `message.MessageSpeed`; it sets message speed.
- The tooltip draws with [`0x06E`](#opcode-0x06e-show-text-in-an-adv-layout) and ends its line with [`0x06F`](#opcode-0x06f-end-a-line-in-an-adv-layout).

Authentic `Begin Game` hover enters translated loose `patch/GSMES.bin`. The caller's selection mapping supplies tooltip index `0`, not raw selection-path constant `2`. The script saves speed, sets zero delay, emits `Begin the game with the current settings.`, closes the line, restores speed, exits with `0x02`, and resumes `GAMESTART.BIN` at cooperative wait `0xC8 @ 0xC34`. Counters prove one external call/return, one emission, one line end, and depth zero.

Evidence: `Tools/Artifacts/OpcodeBatch/native-gsmes-tooltip/`, including handlers `0x06E`, `0x06F`, `0x07F`, `0x1B5`, opcode `0x02`, and helper `0x00426750`.

Confidence: high for operands, message-speed field, string resolution, line lifecycle, external-context return, translated result, and authentic resume point.

Progress503 (2026-10-11): the immediate path now runs on the canonical owner `Sys4NativeAdvText` (glyph vector, retained rect, reveal records, same-node rebuilds, edge-radius ellipse). `0x8B` (`0x0041D390`) writes VM `+0x14E9C`, which is text-engine `+0x564` (text engine at VM `+0x14938`), confirming the earlier presentation-batch reading. Progress504 also adds native `0x197` → 44EFE0 secondary-font ownership (identical-record self rebuild only). Progress505 adds the timed branch (`0x0041C4DA`): with 14E98 ≠ 0 and no skip bit, 45B710 draws, then A5198 `|= 0x20000000`, 71F2C and `0x0044C8C0(14E98)` arm the 6390C timer; the main loop (`0x00411A40` @`0x004127BE`) runs `0x004070A0` per pass, which reveals one 450AC0 record per due `0x0044C9C0` period, or completes on the click edge 0x10 (59394 latch) or held skip 0x40 (71F1C = 0 → skip bit). ReadTextSkip, wrap, DBCS, the wheel branch and the 9D738 ≠ 1 `Sleep` path fail closed. Contracts and evidence: [NativeAdvText](NativeAdvText.md).

## Opcodes `0x238`, `0x24E`, and `0x21C`: Begin Game transition control

- `0x238(value)` resets native field `+0x55E04` to zero and writes `value` to `+0x55E08`.
- `0x24E(value)` writes `value` to separate native field `+0x55E0C`.
- `0x21C` ORs engine control field `+0xA5198` with `0x400`.

Authentic `Begin Game` uses `0x238(700)`, `0x24E(0x10003)`, then `0x21C`. Native mouse callback requires periodic observation of down then up; managed hidden input holds left through timer dispatch 3 and releases through dispatch 4. Renderer becomes a deterministic white transition frame before `call-script(0x122)` enters `UNITECH.BIN`. Execution stops safely at unimplemented `0x12C @ 0x740`, active external depth 1.

Evidence: `Tools/Artifacts/OpcodeBatch/native-begin-game-boundary/`, `Tools/Artifacts/BeginGame/unitech-opcodes.csv`, and read-only probe copy `Tools/Artifacts/BeginGame/UNITECH.BIN`.

Confidence: high for exact field writes, flag bit, click lifecycle, numeric script identity, external entry, and reached frontier; semantic names remain offset-based until consumers prove stronger names.

## Root `0x02` host return and `SC0000.BIN` entry

Handler `0x00418360` reads the active context return target at `+0x57FEC`. External callers restore their saved context; root sentinel `-10` restores the base context at `+0x57FA8`, clears the exhausted slot and control field, and returns execution to the host. Loader `0x0040E6B0` allocates new context-local integer/string arrays and zero-initializes them. This proves the lifetime boundary used by managed `StartRootScript`: global engine state survives, script-local state does not.

Pinned VFS evidence resolves translated loose `SC0000.BIN` as the first scene. Complete call-site inventory contains 32,882 instructions across 134 opcode kinds. Managed host consumes the exact startup state `global[0]=1`, `global[2]=0`, activates this root once, executes `0x1F4 @ 0x3C`, and reaches `0x259 @ 0x40`. Explicit-path and automatic-discovery hidden runs are identical.

## SC entry-control registration

Native dispatch export proves `0x07B` calls the ordinary operand evaluator twice, stores both results in current-context fields, and sets context progress to `5`. `0x1AD` changes that context progress to `1` and publishes the current context index. `0x07C` is the paired completion path: it requires pending runtime flag `0x02000000`, verifies script identity, restores a saved instruction pointer, clears context progress, and resets transient control fields. Native handler exports are in `Tools/Artifacts/OpcodeBatch/native-sc0000-entry-control/`; compact call-site evidence is in `Tools/Artifacts/PostStartup/sc0000-entry-control.txt`.

`SC0000.BIN` contains five `0x07B`, two `0x07C`, and five `0x1AD` calls. Every registration uses the same literal word targets, resolving to instruction boundaries `0x1630` and `0x1740`. Managed state is isolated per script context, validates stored targets before mutation, and preserves its current state across a bounded stop. The current authentic path executes the first `0x07B`, enters its first subroutine, and stops before activation at `0x090 @ 0x454`: progress `5`, registration count `1`, call depth `1`.

## Mouse-region registration and exact update

Native `0x090` sets context progress `15`, evaluates `(x,y,width,height,targetA,targetB,targetC)`, converts size to unchecked `(right=x+width,bottom=y+height)`, and calls helper `0x00403AF0`. Helper appends parallel rectangle/target fields, initializes match value `-1`, records current script identity, and rejects entry 101 after fixed capacity 100. Native `0x097` sets progress `11`, builds the same rectangle, then helper `0x00403CC0` scans insertion order and writes argument five only to first exact rectangle; missing rectangle is a no-op.

SC0000 inventory contains 11 registrations and six updates. Managed model validates callback instruction boundaries before mutation, preserves unchecked coordinate addition, exact first-match order, missing-update no-op, owner script, and native capacity. Synthetic tests cover create/update, miss, invalid callback, and overflow. Authentic first subroutine creates six regions and applies six matches `0,1,2,3,8,7`, then stops honestly at `0x094 @ 0x964` after 75 instructions. Full native/helper exports live in `Tools/Artifacts/OpcodeBatch/native-sc0000-selector/`; compact evidence is `Tools/Artifacts/PostStartup/sc0000-mouse-regions.txt`.

## Mouse-region lifecycle

Native `0x094` sets lifecycle latch, then helper `0x00403FD0` starts tracking with timeout `10000`. First activation samples cursor, transforms coordinates through renderer state, and helper `0x00403C00` selects first insertion-order rectangle using inclusive bounds; later activation only refreshes timeout/pending state. Native `0x093` calls helper `0x00403EA0`, clearing live count, active index, sentinels, and tracking transients, then consumes existing latch or sets deferred-reset flag. Native `0x088(value)` stores control value in two fields; nonzero requests enable, zero clears control flag `0x08000000`.

Managed lifecycle covers first-hit, timeout, latch consumption, deferred reset, live-table clear, and both `0x088` branches. Authentic `0x094 @ 0x964` starts tracking once, samples once, finds no active region at current cursor, returns through `ret @ 0x96C`, executes `0x1AD`, and jumps to honest `0x0AE @ 0x18B4`. Execution count is 80, call depth zero, entry progress one. Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-region-lifecycle/` and `Tools/Artifacts/PostStartup/sc0000-region-lifecycle.txt`.

Evidence: `Tools/Artifacts/PostStartup/engine-owner-constructor.txt`, `global-store-references.txt`, `sc0000-opcodes.csv`, `sc0000-entry.txt`, and `Ported Game/TestArtifacts/begin-game-phase.png`.

Confidence: high for root teardown, fresh-local allocation, preserved managed globals, pinned scene identity, entry/frontier, and deterministic execution; medium for the native host's exact high-level state-dispatch implementation because its direct filename consumer remains unresolved.

## Opcodes `0x259` and `0x258`: mirrored native slot flags

Handler `0x00417F30` (`0x259`) writes context progress `1`, then loops exactly 1,000 times with 20-byte stride. Each iteration zeroes fields 0/4 in tables based at engine offsets `+0x4AFA4` and `+0x4FDC4`.

Handler `0x00423090` (`0x258`) writes context progress `5`, resolves argument 2 as mask and argument 1 as index, then addresses both tables at `index*20`. Mask bit 0 becomes field 0; bit 1 becomes field 4; each normalized value is mirrored into both tables. Native code performs no bounds check; managed runtime rejects indexes outside table capacity.

Authentic scene entry calls `0x259` once and `0x258` 30 times with mask `1`, advancing from `0x40` to `0x07B @ 0x29C`. Synthetic proof covers bits `0/1`, mirror equality, reset-after-write, zero mask, and invalid index.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-entry/`, `Tools/Artifacts/Ghidra/opcode-sc0000-entry.log`, `Tools/Artifacts/PostStartup/sc0000-entry.txt`, and `Ported Game/TestArtifacts/title-screen.result.txt`.

Confidence: high for table count/stride, field offsets, operand order, mask normalization, mirror behavior, authentic counts, and reached frontier; semantic purpose of slots remains unknown.

## Opcodes `0x12C` and `0x1B0`: multidimensional pointers and integer block copy

`0x12C(destination,base,width,row,column)` resolves operand 2 as integer or string storage, computes unchecked native cell offset `row * width + column`, then writes resulting pointer through shared pointer helper `0x00416900`. Destination types `0x6/0xC` select global/local integer pointers; `0x8/0xE` select global/local string pointers.

`0x1B0(source,destination,count)` resolves source operand 1 and destination operand 2, multiplies count by four, then invokes native `memcpy`. Managed runtime copies integer cells through a temporary array and rejects unsafe counts outside `0..1,000,000`; authentic counts are small and non-overlapping. Shared `0x61/0x62` handlers use same resolver/writer and therefore support both integer and string pointer indexing, correcting earlier integer-only scope.

Authentic `UNITECH.BIN` reaches 16 successful `0x12C` indexes and four `0x1B0` copies totaling 44 cells. String-pointer `0x61` then advances execution to next unsupported `0x192 @ 0xEEC` at external depth 1.

Evidence: `Tools/Artifacts/OpcodeBatch/native-unitech-lookup/`, existing helpers `Tools/Artifacts/OpcodeBatch/array-resolver.txt` and `array-lookup-core.txt`, plus `Tools/Artifacts/BeginGame/unitech-opcodes.csv`.

Confidence: high for operand order, linearization formula, supported pointer kinds, copy direction/size, and authentic counts/frontier.

## Resumable managed execution proof

`Sys4Vm.Start` and `StepFrame` retain instruction pointer, return stack, stores, and subsystem state. Under corrected periodic timing, frame 2 executes 7 instructions, cumulative execution is 1,053, and next resume byte is `0xC40`. Synthetic regression separately proves wait/resume inside a subroutine followed by correct return.

Next runtime target: drive this API from bounded Unity updates and supply input through the host adapter; no additional opcode claim is needed for that host integration.

## Opcodes `0x0AE`, `0x199`, and `0x07C`: entry transfer/result

Native `0x199` uses global transfer flags with pending bit `0x02000000` and second-route bit `0x04000000`. Its first route saves sequential resume pointer and active script identity, clears saved flags, sets `0x06000000`, clears context progress, and jumps target A. Its second route clears `0x04000000`, retains `0x02000000`, clears progress, and jumps target B. Missing target is a no-op.

Native `0x07C` requires the pending bit and matching saved/active script identity. It restores the saved pointer, clears context progress, preserves non-pending flags in saved state, clears live transfer flags, and resets transients. Managed tests prove first→second→completion, missing-pending rejection, and wrong-script rejection without mutation. `0x0AE` is a scheduler/context-resume probe: the observed authentic idle state is an exact no-op; its scheduler-active restoration branch remains explicitly unsupported.

Authentic SC0000 crosses idle `0x0AE`, follows the false result branch, enters subroutine `0x2650`, and stops honestly at developer marker `0x1A8 @ 0x2750`: 88 instructions, call depth one, external depth zero. Transfer routes/completions remain zero; probe count is one; flags, saved pointer, and script identity remain empty.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-transfer-result/`, `Tools/Artifacts/Ghidra/opcode-sc0000-transfer-result.log`, and `Tools/Artifacts/PostStartup/sc0000-transfer-result.txt`.

Confidence: high for both `0x199` routes, flag changes, saved resume/script identity, `0x07C` validation/cleanup, and authentic idle `0x0AE`; unresolved for scheduler-active `0x0AE` context restoration.

## Opcode `0x1A8`: context progress marker

Handler `0x00416DD0` has no operands or calls. It computes active context stride `0x78`, writes `1` to progress field `+0x58014`, and returns. Unlike `0x1AD`, it does not validate prior progress or publish current context. Managed runtime therefore uses a direct progress write with separate diagnostic count.

SC0000 has seven sites (`0x1928`, `0x2180`, `0x21C4`, `0x2750`, `0x13134`, `0x5B330`, `0x6446C`); UNITECH has one at `0x240`. Every site immediately follows `0x1A7` comment metadata, while following work varies across generic state, rendering, BGM, and return paths. This rules out narrower rendering/audio semantics.

Authentic SC0000 crosses `0x1A8 @ 0x2750`, writes two more translated strings, and reaches unique `0x0B8 @ 0x2790`: 92 instructions, marker count one, progress one, call depth one. Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-dev-marker/` and `Tools/Artifacts/PostStartup/sc0000-dev-marker.txt`.

Confidence: high for operand count, exact write, context scope, distinction from `0x1AD`, site pattern, and authentic frontier.

## Opcodes `0x0B8`, `0x218`, and `0x21A`: BGM reset and entity vectors

`0x0B8` writes context progress `1`. When engine control bit `0x200` is set it clears the bit and advances pending BGM fade by `100`; it then always invokes BGM backend reset. SC0000 has one call at `0x2790`.

`0x218(entity,dstX,dstY,dstZ)` and `0x21A(...)` both write progress `9`, resolve entity argument one, read a three-float record, and write raw IEEE-754 cell bits through numeric destinations two through four. Missing entity returns three zeroes. `0x218` reads record offsets `0x18/0x1C/0x20` (managed primary); `0x21A` reads `0x24/0x28/0x2C` (managed secondary). SC0000 contains 180/119 calls; 177/116 use four direct globals, while three each use pointer source plus direct global outputs.

Synthetic proof covers bit-`0x200` fade/reset, exact raw float preservation, both vectors, and missing lookup. Authentic route resets BGM without fade, enters nested call depth two, performs one missing primary and secondary read, then reaches `0x215 @ 0x83E24` after 101 instructions. Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-scene-bootstrap/` and `Tools/Artifacts/PostStartup/sc0000-scene-bootstrap.txt`.

## Opcodes `0x214`-`0x216`: entity scalar state

The adjacent two-operand handlers all set current-context progress to `5`:

- `0x214(firstId,secondId)` calls native helper `0x00485000`. If both entity records exist, it swaps their complete 185-dword payloads. If only one exists, it moves/rekeys that record to the missing ID. Neither present changes no record. Every branch marks the entity manager dirty.
- `0x215(destination,entityId)` calls lookup helper `0x00486120`. It returns record field `+4` only when the record exists and its flag byte has bit 0 set; missing or inactive records return `-1`.
- `0x216(destination,surfaceSlot)` reads the resource identity from the renderer's five-word reload record (`ctx+0x4AF9C+slot*0x14`) and writes through the ordinary integer destination resolver. **2026-10-01 C1f correction:** this is the shared surface owner's record, not an independent entity scalar table. Mode-0 image loads report the source resource; mode-1 tiled loads, created surfaces and released slots report `-1`. See `Doc/CombatForecastPortrait.md` for native writers, bounded lifecycle tests and the authentic DRAWCHP caller.

SC0000 contains `1/9/1` calls respectively. Synthetic regression covers present and missing/inactive scalar reads, table reads, full two-present swap, destination mutation, progress, and counters. The authentic nested helper executes one missing `0x215`, takes its fallback lookup path, and reaches honest frontier `0x217 @ 0x83F34`: 111 instructions, call depth two, 1 scalar read, 1 missing read, and 1,028 total 2D-pointer indexes.

Confidence: high for identities, arities, progress, scalar sentinel/gating, table stride/field, complete-record swap, one-present move, and dirty marking. Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-entity-scalars/` and `Tools/Artifacts/PostStartup/sc0000-entity-scalars.txt`.

The former `0x216` synthetic test seeded an independent table; it did not prove native ownership. C1f replaces that seed with a real mode-0 loaded surface and adds mode-1, blank, release, aliasing, metrics and context-restoration tests. Historical scalar-table read counters now report the canonical renderer's resource queries. `0x214/0x215` retained-object ownership still needs its own full audit; the C1f change does not close those neighbors or locked release.

## Opcodes `0x217`/`0x219`: entity vector writes

Handlers `0x004211D0` and `0x00421250` each take entity ID plus three coordinates and set context progress to `9`. Both resolve coordinates through native float reader `0x00419C30`, ensure the entity exists through `0x00484B40`, mutate its record, then mark manager dirty:

- `0x217` writes primary vector offsets `+0x18/+0x1C/+0x20` through helper `0x004856B0`.
- `0x219` writes secondary vector offsets `+0x24/+0x28/+0x2C` through helper `0x00485670`.

SC0000 contains 150/108 calls. All coordinates are direct global integers, so native semantics convert their numeric values to single precision before storing IEEE-754 bits. One `0x217` entity operand is a local integer pointer; all others are direct globals. Managed state preserves sibling vector/scalar fields, creates a default record on missing ID, and tracks dirty mutation.

Synthetic regression covers existing primary overwrite, missing secondary create, numeric integer-to-single conversion, raw-bit round trip, progress, and counters. Authentic route creates/writes one primary entity, executes the adjacent scalar-table/texture path, and reaches `0x208 @ 0x84090`: 118 instructions and call depth two.

Confidence: high for identities, arities, coordinate order/conversion, record offsets, ensure-on-write, progress, and dirty marking. Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-entity-vector-writes/` and `Tools/Artifacts/PostStartup/sc0000-entity-vector-writes.txt`.

Confidence: high for BGM branch/reset, vector offsets, destination order, missing behavior, raw bit preservation, and authentic counts; primary/secondary names intentionally offset-based pending stronger gameplay meaning.

## Opcode `0x208`: loaded-texture metrics

Handler `0x0042AF70` takes `(textureSlot,widthDestination,heightDestination)` and sets active context progress to `7`. Helper `0x0047BA80` accepts unsigned slot IDs `0..999`; an existing loaded texture returns cached fields `+0x410/+0x414`, while unloaded valid slots and invalid IDs return `(0,0)`. The handler ignores helper success/failure and always writes width then height through ordinary integer destinations.

SC0000 contains eight calls. The authentic site at `0x84090` queries slot `5` after loading `EV999YA.AGF`, returns `1024x576`, draws it, and advances to `0x242 @ 0x841E8` after 128 instructions at call depth two. Synthetic proof covers loaded, missing, and invalid slots plus progress and counters.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-208/`, `Tools/Artifacts/OpcodeBatch/native-sc0000-image-metrics/`, and `Tools/Artifacts/PostStartup/sc0000-texture-metrics.txt`.

Confidence: high for arity, destination order, slot bounds, cached-field source, missing/invalid behavior, progress, authentic dimensions, and frontier.

## Opcodes `0x242`/`0x243`: entity auxiliary field and guarded transition reset

`0x242(entity,value)` sets progress `5`, ensures entity existence, resolves its record, and writes raw value at `+0x2D0`. Native helper `0x00486020` makes no separate dirty-manager call. `0x243()` sets progress `1`; when field `+0x55E0C` bit `2` is clear it writes `+0x55DFC=1`, `+0x55E04=0`, and `+0x55E08=0`, otherwise preserving them.

Synthetic proof covers existing-state preservation, missing creation, signed raw values, both `0x243` branches, progress, and counters. Authentic SC0000 executes its sole `0x242`, returns one nested call level, and advances to `0x21E @ 0x29F8`: 148 instructions, call depth one, progress nine. Its sole `0x243 @ 0x82F08` is covered synthetically but not reached on current route.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-242/` and `Tools/Artifacts/PostStartup/sc0000-entity-auxiliary.txt`.

Confidence: high for both arities, exact fields, ensure behavior, guard bit, progress, and authentic frontier.

## Opcodes `0x21E`-`0x220`: triple-entity transform channels

Handlers take target ID, two link/configuration IDs, then three (`0x21E/0x220`) or four (`0x21F`) numeric transform operands. Progress values are `13/15/13`. Exact native doubles are `100.0`, π, and `180.0`: `0x21E` divides its three values by 100 before float storage; `0x21F` stores a float axis plus float degrees and passes float radians (`degrees*π/180`) to its matrix helper; `0x220` stores three direct floats.

All helpers ensure target existence, then mutate only if record flag bit zero is set. Successful mutation ORs flag bit one, clears `+0x34`, sets `+0x68=1`, writes opcode-specific link and raw-float fields, invokes its external matrix routine, and sets both manager dirty fields. Managed offset-named records preserve exact command bits and move with complete entity swaps.

Synthetic proof covers all three active handlers plus existing-inactive and missing-inactive guards. Authentic `0x21E @ 0x29F8` targets an existing inactive entity, correctly applies no transform, and advances to `0x21B @ 0x82D20`: 155 instructions, call depth two, progress thirteen.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-21e/` and `Tools/Artifacts/PostStartup/sc0000-entity-transforms.txt`.

Updater `FUN_00479170 @ 0x00479170` resolves timing. Record `+0x34` receives manager clock `+0xB56C` on first update. Scale uses delay/duration `+0x3C/+0x50`, base/target matrices `+0x6C/+0xAC`; rotation uses `+0x40/+0x54`, `+0xEC/+0x12C`; translation uses `+0x44/+0x58`, `+0x16C/+0x1AC`. For `start+delay < now < start+delay+duration`, every matrix element is `(target*elapsed + base*(duration-elapsed))/duration`. Completion copies target to base and clears that channel. Bit two remains set while any channel is pending or active.

Direct dispatch handler `0x21C @ 0x00417DF0` does not wait for or advance transforms. It sets current 0x78-byte presentation-context field `+0x74` to one and ORs engine control `+0xA5198` with `0x400`. Therefore animation advances through renderer/manager update, not script blocking.

Unity synthetic proof covers first-update, delay boundary, exact midpoint, completion commit, and shared scale/rotation/translation timing. Exact Unity `6000.5.8f1` suite passes. Foreground physical-input regression loads unchanged message-142 quicksave and reaches message 143 with transition frames retained, Leguna `(548,-14)`, affine identity, and no white/world-map flash.

Evidence: `Tools/Artifacts/OpcodeBatch/native-entity-transform-updater/`, `Tools/Artifacts/OpcodeBatch/native-begin-game-boundary/opcode-21C.txt`, and `Ported Game/TestArtifacts/entity-transform-timing/`.

Confidence: high for arities, conversions/constants, target guard, timing fields, linear matrix interpolation, completion, `0x21C` non-wait behavior, and current rendered Z-axis/scale/translation path. Full arbitrary-axis 3D projection remains unproven in current 2D corpus.

## Opcode `0x21B`: engine boolean gate

Handler `0x004212D0` takes one evaluated integer, sets current-context progress to `3`, normalizes it with `NEG/SBB/NEG`, and writes exact `0/1` to engine field `+0x9D73C`. The field initializes to zero at `0x0040C39B`. Consumers at `0x00411E9E` and `0x0042B4FA` compare it with zero; the latter also uses `SETNZ`, confirming boolean—not raw-integer—semantics.

Managed offset-named state counts total/true/false writes. Synthetic proof covers zero, negative nonzero, and `Int32.MinValue`. Authentic `0x21B @ 0x82D20` writes literal one and advances to `0x1C7 @ 0x82EB8`: 158 instructions, call depth two, progress three.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-21b/` and `Tools/Artifacts/PostStartup/sc0000-engine-boolean-gate.txt`.

Confidence: high for arity, normalization, destination, initialization, consumer truth testing, progress, and authentic count/frontier. Gameplay meaning remains offset-named.

## Opcodes `0x1C7`/`0x1CC`: engine status queries

`0x1C7(destination)` tests engine control field `+0xA5198` bit `0x08000000` and publishes normalized `0/1`. `0x1CC(destination)` publishes raw text-skip latch `+0x7207C`; constructor and text-handler evidence shows its runtime range is `0/1`. Both set progress `3` and call generic destination writer `0x00426750` with operand index one. This corrects earlier preliminary wording that called `0x1C7` operandless.

Synthetic clear/set runs prove destination writes and source-state immutability. Authentic SC0000 executes its sole `0x1C7 @ 0x82EB8` and `0x1CC @ 0x82EC4`; control flags `0x408` and latch `0` yield `0/0`, route through a third `0x21C`, and reach `0x224 @ 0x82F20`: 163 instructions, call depth two, progress three.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-flag-queries/` and `Tools/Artifacts/PostStartup/sc0000-engine-flag-queries.txt`.

Confidence: high for both arities, sources, destination writer, clear/set results, progress, mutation-free behavior, authentic branch, and frontier.

## Opcode `0x224`: scene-manager object-registry reset

Handler `0x00417E20` has zero operands, sets progress one, selects engine manager `+0x4A884`, and reaches cleanup through `0x004846B0`. That helper selects subcontainer `+0x418`; `0x004840A0` walks its top-level list until sentinel marker byte `node+0x71` is nonzero. Each ordinary node owns a descendant chain at `node+0x08`, recursively released by `0x00483C90` before the node itself is freed. Completion self-links sentinel fields `+0/+4/+8` and clears the container count at `+8`.

Managed state deliberately uses the offset-qualified name “scene-manager object registry”; exact gameplay object class remains unproven. Synthetic empty and two-root/three-descendant tests prove progress, five recursive cleanups/frees, zero final count, and sentinel restoration. Authentic SC0000 loops through its sole static `0x224 @ 0x82F20` site six times with an empty modeled registry, advances to `0x0BF @ 0x3418`, and executes 722 instructions at call depth one.

The later route releases the prior `1024x576` prologue presentation and reaches a full-white transition boundary. Both hidden data modes pass. Boundary SHA-256 is `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 is `2C060C5365AFC0766C96BB55B83DF9DBFFFCCBABA627E615FC638F61C35C87C2`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-224/` and `Tools/Artifacts/PostStartup/sc0000-scene-object-reset.txt`.

Confidence: high for arity, manager/subcontainer offsets, sentinel convention, recursive ownership cleanup, link/count restoration, progress, and authentic execution counts; exact registry object semantics remain intentionally unresolved.

## Opcode `0x0BF`: BGM playback and conditional volume policy

Handler `0x0041E410` takes one evaluated BGM ID and sets progress three. It first consumes engine-control bit `0x200`, if set, by clearing it and advancing native fade helper `0x0046A0C0(100)`. It then calls `0x00469E90(id,1)`. That helper avoids a backend restart when current ID and loop mode already match; a new request stores ID/mode, initializes source and target volume fields to `10000`, and starts the active backend.

Post-play volume is applied through `0x00469E70(setting*100)` only when `set_KeepMusicVolume == 1`, `sound_MusicFadeOnVoicePlaying == 1`, and offset field `+0x72094 == 0`. Registered defaults are `0/1/50`, so authentic startup does not take the volume-apply branch. Managed synthetic proof covers fade completion, ID/mode, backend reuse, multiplication, and each independent policy gate.

Authentic `0x0BF @ 0x3418` plays literal BGM ID five in loop mode one, performs one backend start and zero conditional volume applications. Execution reaches `0x1BC @ 0x83D7C`: 935 instructions, call depth four. Both hidden modes pass. Boundary now visibly contains the first world map, SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 is `CCE5309F42FEABE6CC8013B16704B195C56E50F1FA0440E9D73F677988555E4F`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-0bf/` and `Tools/Artifacts/PostStartup/sc0000-bgm-playback.txt`.

Confidence: high for arity, progress, control-bit branch, helper arguments, matching-request reuse, settings defaults/gates, volume units, authentic ID/mode/counts, and frontier. Field `+0x72094` remains offset-named pending direct owner proof.

## Opcode `0x1BC`: voice/text playback-state reset

Handler `0x004173A0` takes no operands and sets progress one. When owner/manager pointer `+0x14908` is nonzero it invokes generic channel helper `0x0048AB80(12)`; the pointer itself survives. It then unconditionally clears transient fields `+0x14934/+0x7209C/+0x720A0/+0x7208C`.

The helper accepts channels `0..12`, rejects higher IDs, skips disabled or missing manager/channel state, and calls `0x0048B500` only for a live channel object. Managed state remains offset-qualified and records request versus successful channel-12 cleanup. Synthetic zero-owner and occupied-channel cases prove owner preservation, four clears, progress, and cleanup gating.

Authentic route executes two of SC0000's three static sites. Owner is zero, so cleanup requests remain zero; all transient fields finish zero. Execution reaches high-frequency `0x1BF @ 0x34D0`: 1,062 instructions, call depth one. Both hidden modes pass; world-map boundary remains SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`, phase SHA-256 `07D72CED580FDD0D48EAE3593CAE53D7603185C36403AD8B7BA5DD7596A6AC2C`.

## Opcode `0x1BF`: voice-playback activity gate

Handler `0x004173F0` takes no operands and writes progress one. It first clears the whole `+0x72098` field when bit `0x10000` is set, then tests the resulting low bit. A clear low bit writes `+0x72094=1`; a set low bit preserves the prior target. Producer `0x0041EAA0` writes raw script data to `+0x72098`; consumers use its low bit to inhibit BGM voice-ducking work, while `+0x72094` participates in the restore gate.

Four synthetic combinations prove ordinary write, low-bit preserve, high-bit whole clear, and combined-bit clear-before-test ordering. Authentic SC0000 executes one call with source zero, producing target one, then reaches `0x072 @ 0x3518`: 1,068 instructions, call depth one. Explicit and automatic hidden modes pass. World-map SHA-256 remains `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 is `69BB150B7D33F9E84AF2B8001EA05C111E780C0C439FE84628F3747E249D0CDF`.

## Opcode `0x06E`: show text in an ADV layout

Handler `0x0041C410` resolves operand two with `0x00418FF0` and passes evaluated operand one to `0x0045C1F0` for immediate drawing or `0x0045B710` for timed drawing. Both paths reach `0x0045B710`, which resolves slot zero from text-manager `+0x4CC` and selects the layout from the table at `+0x414`. Message speed and skip state select the drawing path. [Native handler export](<Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-06E.txt>) · [Native ADV text evidence](NativeAdvText.md)

## Opcode `0x06F`: end a line in an ADV layout

Handler `0x0041C580` evaluates the slot and calls `0x0045B0A0`. The worker resolves zero from the current layout at text-manager `+0x4CC`, returns the horizontal cursor to the layout's line origin, and advances the vertical cursor using the font height and line spacing. [Native handler export](<Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-06F.txt>) · [Native ADV text evidence](NativeAdvText.md)

## Opcode `0x071`: reset ADV text layout

Handler `0x0041C620` evaluates the slot and calls `0x00454A80`. The worker resolves zero from text-manager `+0x4CC`, resets the selected layout's cursor and bounds, clears its text surface, and erases its retained glyph objects. The handler also snapshots message state and drains pending read-text records. [Native handler export](<Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-071.txt>) · [Scoped reset evidence](TextHandlerAndTextDrawFindings.md#3-retained-adv-initialization-and-reset)

## Opcode `0x072`: message wait/finalization

Handler `0x0041C780` takes an evaluated layout slot and writes progress three. On the ordinary wait path `0x00452730` uses the selected layout's wait indicator, resolving zero from text-manager `+0x4CC`. [Native handler export](<Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-072.txt>)

The handler merges input action bit `0x40` with native force field `+0x13DC`, applies `message_ReadTextSkip` matching through latch `+0x7207C` and engine flag `0x08000000`, conditionally completes pending playback `+0x7209C`, initializes message-input/window state under flags `0x80000000/0x40000000`, and optionally schedules `message_AutoMessageTime1` when `+0x7208C` permits. Active text-skip performs final text completion.

Synthetic tests prove normal, matching skip, forced-input, pending-completion, and automatic-delay branches. Authentic SC0000 executes six of 1,035 static sites, all with operand zero: six input resets/window initializations, no skip or automatic scheduling, final flags `0xC0000408`. Execution advances 462 instructions to `0x228 @ 0x3A40`: 1,530 instructions, call depth one. Both hidden modes pass. Boundary SHA-256 remains `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 is `B1B1EFB12E0EFE2C2935AE65E89B3EB5D8E1266F0844BF347B6B8925D0DF4AE6`.

Progress506 (2026-10-11): native `0x72` now runs on the canonical owners. It arms 0x80000000 and the 0x40000000 caret timer 63928 (`44C8F0`), and `452730(slot, −1, &63A04)` publishes the frame count. `00411A40` advances the caret per due `44C950` and services `00411390` then `Sleep(2)`. A click edge clears the wait, erases the indicator record and marks the block read in the VM+49F24 read-text database (46E410/46E530; drained by the next `0x71` via 46FB90/46F750). SC0000 services eight waits to `0x196` @0x3F68. See [NativeAdvText](NativeAdvText.md) Progress506; evidence `Tools/Artifacts/CombatC3Animated/NativeWait506Acceptance.json`.

## Opcode `0x228`: scene world-vector query

Dispatch maps `0x228` to handler `0x0042B2E0`, not stale catalog label address `0x00421940`. Handler takes five operands and sets progress eleven. Operand two is signed entity-map key; operands three through five are float destinations; operand one receives integer status. Helper `0x00484590` searches map `+0x4A884`, copies node state, and computes a three-float world vector. Failure writes status one without touching component destinations; success writes X/Y/Z first and status zero last.

Synthetic success/missing tests prove all operand roles, raw IEEE-754 preservation, destination non-mutation on miss, and status ordering. Authentic key zero succeeds with `(0,0,0)`, then SC0000 advances 481 instructions to `0x196 @ 0x3F68`: 2,011 instructions, call depth one. Later script legitimately reaches a white transition frame; boundary/phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `59F001B77E17FDEA2C9B68AEEC47A0FBCB779D919CB6FB3A9898D0CDA9965349`. Both hidden modes pass. DirectX transformed-node math remains offset-qualified until a transformed authentic sample is available; encountered inactive/untransformed route is pinned exactly.

### `0x196` — display furigana

Dispatch slot resolves to native handler `0x0041D3C0`. Handler sets entry progress seven, resolves operand three into a bounded 1024-byte temporary first, then resolves operand two and integer operand one before calling text renderer with `(mode, base text, reading)`. Managed runtime stores structured runs and preview renders nonblank readings smaller above base text. Synthetic Unicode, empty, and missing-string cases pass. Authentic `0x3F68` uses mode zero and two single-space strings, records one run, and advances 61 instructions to `0xC2 @ 0x40B8` after 2,072 instructions. Both hidden modes pass; boundary/phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `3E793EC8832BAEDFDF1A01F43399DDE9ED648D98656DAD768FD9124EA0DA4225`.

Progress507 (2026-10-11): canonical native `0x196` (`0041D3C0`) now runs on the ADV owners. Operand 1 is the 4198D0 layout slot, not a mode. It uses the `0x6E` immediate/timed structure without the ReadTextSkip head and passes the bounded reading to `45B710`, whose tail calls the `4590D0` ruby renderer on secondary font 448. Blank ruby glyphs produce flag-1 records (revealed in one pass by `450AC0`) plus flags|4 history/retained entries. SC0000 reaches 0x3F68 and 0x4B44 to the double-byte `0x6E` @0x4CF8. The legacy structured-run/preview description above is superseded for native owners. See [NativeAdvText](NativeAdvText.md) Progress507; evidence `Tools/Artifacts/CombatC3Animated/NativeRuby507Acceptance.json`.

### `0xC2` — fade BGM volume

Native handler `0x0041E550` sets entry progress five. Normal route sets native control flag `0x200`; durations below 1000 normalize by signed `/10` with step ten, while durations 1000 or above normalize by signed `/100` with step one. Effects-suppressed route (`0x08000000`) passes raw duration as fade step and forces controller advance 100. Helpers `0x00469F80` and `0x0046A0C0` confirm target/step/progress storage. Synthetic short, threshold, negative, suppressed, and malformed cases pass. Authentic `(0,2000)` records target zero, 20 ticks, step one, then advances five instructions to `0x1CF @ 0x413C` after 2,077 instructions. Both hidden modes pass; boundary/phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `B756724E2DCC8FE32F7061F2FF5A50BCE9EF220FC86E60DF941F57A3AB27E417`.

### `0x1CF` — set voice-activity source

Native handler `0x0041EAA0` evaluates one integer operand, sets entry progress three, and writes the value verbatim to owner field `+0x72098`. No other side effect occurs; activity-gate semantics remain exclusively in `0x1BF`. SC0000 has 47 static calls, all literal form. Synthetic `0`, `1`, `INT32_MIN`, and malformed-arity cases prove raw preservation, call count, progress, gate isolation, and rejection without mutation.

Authentic execution encounters one setter at `0x413C` with value zero, then advances 2,146 instructions to `0x28 @ 0x51B0`: 4,223 instructions, call depth one. Both hidden modes pass. The boundary now visibly renders a detailed shop/interior, SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `602335359FE05BD295111BCE9FCC6FE7EA178EE52F227FA26D6308162AF5C31C`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1cf/` and `Tools/Artifacts/PostStartup/sc0000-voice-activity-source.txt`.

### `0x28` — striped image transition

Direct dispatch resolves to handler `0x0041B150`, superseding stale catalog address `0x00418D90`. Handler sets progress nine, validates direction operand four in `0..4`, and reads strip size from operand three. Nonpositive strip size or control bit `0x08000000` displays operand-one source immediately without evaluating duration. Normal route calls helper `0x0043CE80(source,stripSize,direction+8)`: modes 8/9 require exact width division; 10/11 require exact height division; validated direction four maps to unsupported helper mode 12 and fails setup. Success sets control bit `0x10`, then starts timer `0x0044C8C0` from operand two, normalizing zero to one.

Synthetic animated, suppressed, helper-failure, and out-of-range tests pass. Authentic `(2,15,64,0)` creates mode eight with twenty 64-pixel segments across 1280 pixels, timer 15, and one successful request. Execution advances 302 instructions to `0x1D2 @ 0x86208`: 4,525 instructions, call depth two. Both hidden modes pass. Detailed shop/interior boundary remains SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `8932A3ED1CC0971C930D6F7A7E4C5087406128FB00E9EE179F842BE9F64436D6`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-028/` and `Tools/Artifacts/PostStartup/sc0000-striped-image-transition.txt`.


Progress509 (2026-10-11): canonical native `0x28` now runs on the shared transition object (VM+1C38). Evidence manifest: `Tools/Artifacts/CombatC3Animated/NativeStripe509Acceptance.json`. Research: `Reviewer509-*` (independent Haiku static review; the primary re-checked 0041B150's call list, 0043D6B0 modes 8/9 and the 00411A40 bit 0x10 branch).

**Correction:** operand 3 is the stripe *count* N, and the stripe width is region width / N. The legacy wording above ("twenty 64-pixel segments") is superseded. Authentic `(2,15,64,0)` at 1024×576 gives 64 stripes of 16 px.

- **`0041B150`:**
  1. Progress 9.
  2. Operand 4 (direction) is read and must be ≥ 0, then re-read and must be ≤ 4. Failures log via 407AB0/4034F0 (fail-closed).
  3. Operand 3 is read. If count < 1 or skip bit 0x08000000: `0043A3D0(op1, 0)` immediate draw.
  4. Otherwise operand 4, operand 3 and operand 1 are read and `0043CE80(op1, op3, op4+8)` runs. On success, A5198 `|= 0x10` and `0044C8C0(op2)` starts the timer at VM+63650 (not 63634). There is no input flush.
- **`0043CE80` (9D738 = 1):**
  - Stores 1FC0 = source, 1FBC = mode, 2020 = N, 2010/2014 = 0, and 2018/201C = min(region, source size).
  - Modes 8/9 require region width % N = 0 (else logging fails closed). They set 2024 = width / N and allocate int[N] at 202C filled with −i, then present (478160) and set 1FB8 = 0.
  - Modes 10/11 (rows) and 12 (default failure) fail closed.
- **`0043D6B0` modes 8/9:**
  - Each call adds r+1 to every counter.
  - Every counter ≥ 0 draws source rect (x0, T)–(x0 + min(counter, 2024), B) at window position (x0, T): x0 = 2024·i + L for mode 8, or right-aligned from R for mode 9. The draws are framed by 481CC0 / 47B370 … 47B510 / 484070 / 478160.
  - It returns pending while the last counter < 2024 (signed).
- **`00411A40` @004124CA** (the else of the 0x08 branch):
  1. r = 44C950(VM+63650).
  2. EffectSkipOnClick (key 576160, the same as the 0x08 branch) plus a click edge 0x10 forces 0x10000000.
  3. If r ≥ 0, run 0043D6B0(r); a zero return clears 0x10.
  4. Sleep(0); no instruction runs.
- **Authentic route:**
  - SC0000:51B0 completes after 75 service passes: summed steps 80 ≥ 63 + 16, with 78 before the final pass. The final presented backbuffer is byte-identical to source target 2.
  - SC0000's 18 literal 0x1F8 kind-2 re-creations and the background helper's kind-1 targets (slots 51..58 from the SYSTEM4/SC0000 table at global 12424, column 2) use cold fresh occurrences.
  - **Frontier:** `0x223` @0x85650, where the surface-transition target preparation (004862B0 target kind/dimensions) fails closed.

### `0x1A2` — store current-data integer

Direct dispatch resolves `0x1A2` to native handler `0x0042DFE0`, correcting stale catalog label `0x00428010`. Handler sets progress three, reads operand value first through `0x004198D0`, canonicalizes same operand to global integer index through `0x004166B0`, formats key `%c%8.8x` with category `3`, then inserts or overwrites integer through map helper `0x0042DD80`. Neighbor `0x1A3 @ 0x00428BD0` builds identical key and returns stored value or zero when absent.

Synthetic tests prove pointer canonicalization, signed overwrite, inverse restore, read-first invalid-pointer rejection, malformed-arity rejection, and progress three. Authentic local pointer resolves global index `0xF5CB4`, stores value one, then execution advances 50 instructions to `0x07A @ 0x8636C`: 4,585 instructions, call depth two. Both hidden modes pass. Two intervening pointer indexes and texture draws increase totals to 1,036 and 74. Shop/interior boundary remains SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `0AECFA70D1CA4468802B0A42E6E97760AAB34539B86AA33509B7263F35971C95`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1a2/`.

### `0x07A` — channel record field pair

Direct dispatch resolves stale catalog label `0x0041AD70` to handler `0x0041CC80`. Handler sets progress seven and evaluates operands in reverse order `3,2,1`. Sole helper `0x00452700`, operating on manager `+0x14938`, substitutes current channel only when operand one is zero; otherwise it uses supplied channel. It writes operands two and three verbatim into selected channel record fields at pointer-relative `-0x10/-0x0C`. No rendering, validation branch, or other mutation occurs.

Managed state deliberately retains offset-qualified field names until consumers prove meaning. Synthetic tests cover current-channel substitution, direct channel, signed/minimum values, reverse-order failure, and malformed arity. Authentic `(1,40,28)` writes channel one, returns from nested helper, performs one later scene-control true write, and reaches `0x0C4 @ 0x54D0`: 4,596 instructions, call depth one. Both hidden modes pass. Shop/interior boundary remains SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `476A82FE992ECA3B297BFE4C708635F05E6FA013EB570B7565AFEE234213DCD0`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-07a/`.

### `0x0C4` — voice playback lifecycle

Direct dispatch resolves `0x0C4` to handler `0x0041E6A0`. It sets progress three, consumes/toggles source field `+0x14934`, applies the settings-gated voice/BGM fade policy through `0x00406ED0`, then either stores a pending voice ID under text-skip flag `0x08000000` or starts voice channel 12 through `0x0048FF60(id,0)`. While SetTB is enabled (`+0x5939C == 0`), helper `0x004551E0(0,id,0)` queues current-channel event `0x40000000`; a pending channel latch selects `0x40000001` and clears the latch. Nonzero `+0x14914` marks `+0x7208C=1` for automatic-message coupling.

Synthetic tests cover direct play, pending storage, TB gate, both source-bit transitions, automatic-message mark, unavailable backend, disabled setting, control-bit suppression, and invalid/malformed operands. Authentic `0x0C4 @ 0x54D0` plays voice ID 59 once, starts one fade to volume 5000, queues event `0x40000000`, and advances through four message waits to `0x0BA @ 0x5774`: 4,762 instructions, call depth one. Both hidden modes pass. Scene boundary remains SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `19122BA43E521F59D1A201FA6493145AF705F64127B145B63129B83863D7A0F4`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-0c4/` and `Tools/Artifacts/Ghidra/opcode-sc0000-next-0c4.log`.

Confidence: high for handler address, progress, bit ordering, settings/control gates, fade units, pending/direct split, channel/event codes, auto-message mark, authentic ID, counters, and frontier.

### `0x0BA` — looping sound-channel restart

Direct dispatch corrects stale catalog address to handler `0x0041E310`. Handler sets progress three, evaluates one channel operand, then calls existing sound-control helper `0x0048A1A0(channel,1)`. This is same path as `0x0B5`, whose final argument is zero. Helper gates on audio manager/backend pointers, validates channel `0..12`, clears pending backend handle when present, preserves loaded sound identity, and calls stream start helper `0x0048BD20` with loop mode one. Stream consumer `0x0048B5D0` proves nonzero mode rewinds/refills after end-of-stream; zero mode completes.

All four SC0000 sites repeat `0x0B4(115,9)` then `0x0BA(9)`. Synthetic proof covers loaded channel, identity preservation, pending-state clear, loop mode, unavailable control, missing channel, and malformed arity. First authentic call leaves sound 115 active on channel nine with loop mode one, then execution advances 920 instructions to `0x1FF @ 0x5DCC`: 5,682 instructions, call depth one. Route totals: five SFX loads, five restarts, one looping restart, four stops, four active channels, zero ignored controls. Both hidden modes pass. White transition boundary SHA-256 is `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 is `AB69E42CA8D553676C0E5CD8DCD44D33793D0E8A53AF4108CCABDDFA5C79F071`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-0ba/`, `Tools/Artifacts/OpcodeBatch/native-0B4-0B6/callee-48a1a0.txt`, and `Tools/Artifacts/OpcodeBatch/native-0B4-0B6/callee-48bd20.txt`.

Confidence: high for handler, arity, progress, helper arguments, channel bounds/gates, pending clear, loop semantics, identity preservation, all static operands, authentic counters, and frontier.

### `0x1FF` — entity presentation vector at `+0x16C`

Direct dispatch corrects stale catalog address `0x00420770` to handler `0x004207C0`. Handler sets progress nine, evaluates operands two through four as single-precision numeric values before reading integer entity ID operand one, then calls manager helper `0x00485570`. Helper ensures a missing 185-dword entity record through `0x00484B40/0x00484C70`, sets record field `+0x68=1`, writes the three floats through matrix/vector backend at record `+0x16C`, and sets manager dirty field `+0xB574=1`. No active/inactive guard exists.

SC0000 contains 108 sites, all operand-type shape `(global integer, literal, literal, literal)`. Synthetic proof covers existing and missing records, signed/zero/`Int32.MaxValue` float conversion, raw IEEE-754 storage, field `+0x68`, dirty count, complete-record move, invalid operand, and malformed arity. First authentic call targets existing entity zero with `(0,0,0)`, creates no record, and writes one presentation vector. Execution advances 410 instructions to `0x20A @ 0x87FE4`: 6,092 instructions, call depth three. Both hidden modes pass. White boundary SHA-256 remains `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 is `56299D92565D55EFEC01B161103686E1EB2CCF15C2A5FA423724688503FCB881`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1ff/` and `Tools/Artifacts/Ghidra/opcode-sc0000-next-1ff.log`.

Confidence: high for direct handler, arity, progress, operand evaluation/conversion, creation semantics, record offsets, dirty side effect, authentic values/counts, and frontier. Higher-level renderer meaning remains offset-qualified.

### `0x20A` — sprite/control batch submission

Direct dispatch identifies handler `0x00420CF0`. It sets progress three, evaluates the sole integer operand, and always calls manager helper `0x00450480`. Zero selects manager field `+0x4CC`; otherwise the operand selects a control group. The helper submits the group's bounded 20-byte records when native scene gate `+0x9D738` equals one. Handler then selects active-script flags (`VM+0x57FAC`) when script override `VM+0x73D60` is active, otherwise engine flags (`VM+0xA5198`). Bit `0x40000000` causes a second operand evaluation and `0x00452730(group,currentCell,0)` submission.

Managed state preserves group-zero resolution, active-script/engine flag selection, current-cell index, signed IDs, progress, and both submission counts. Synthetic normal, zero/current, flag-gated, invalid, and malformed cases pass. Authentic one-click route executes seven group and seven cell submissions, last group nine, then reaches honest `0x1FD @ 0x8138`: 8,891 instructions, call depth one. Explicit-data and automatic-discovery hidden runs pass. Boundary SHA-256 is `1C48ACA513227F57E69BA3FB62AC6A498305480D3D5D6EF37573C6710BC84C48`; phase SHA-256 is `6CB84353A0C2C576E55B64D8CD5D70AE668E344726533D5995443160BEA62E32`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-20a/` and `Tools/Artifacts/Ghidra/opcode-sc0000-next-20a.log`.

Confidence: high for handler, progress, evaluation count, manager/current-group behavior, flag source/gate, current-cell arguments, authentic counts, and frontier. Exact control-record construction remains assigned to its producer opcodes.

### `0x1FD` — entity scale matrix at `+0x6C`

Direct dispatch corrects the stale catalog address to handler `0x004206A0`. It sets progress nine, evaluates numeric operands two through four in order, divides each by the native double constant `100.0`, converts each result to single precision, and only then reads integer entity ID operand one. Manager helper `0x00485410` ensures the entity record, sets record field `+0x68=1`, writes the normalized three-float vector at `+0x6C`, and sets manager dirty field `+0xB574=1`.

Synthetic proof covers existing and missing records, positive/signed/boundary normalization, raw IEEE-754 storage, complete-record moves, evaluation failure, malformed arity, progress, and dirty counts. Authentic `0x8138` reads entity zero and post-add locals `400/400` plus literal `100`, producing raw `(4.0,4.0,1.0)` without record creation. Execution advances 185 instructions to honest `0x1FE @ 0x855C`: 9,076 instructions, call depth one. Explicit-data and automatic-discovery hidden runs pass. The boundary is a valid full-white transition frame, SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 is `3F7F0DE1B2DCF475C6674505896EEDD5D31D87218ED9923092A144C4493D9DF8`.

Later corpus evidence resolves higher-level meaning. The `+0x6C` helper calls the three-float external matrix routine at `0x00492B38`; call sites overwhelmingly use X/Y percentages and literal Z `100`. SC2000 explicitly sets `(150,150,100)` before two `0x21E` target transforms, while BTL uses `(200,200,100)` and SELACT uses `(70,100,100)`. This is a scale matrix, not position. Managed renderer now applies signed X/Y scale to source pixels, including typed fractional literal `37.5→0.375`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1ff/opcode-1FD.txt`, `helper-485410.txt`, and `constant-576cd0.txt`.

Confidence: high for handler, arity, progress, operand order, divisor, float conversion, entity creation, record offsets, dirty side effect, scale meaning, and authentic target/value.

### `0x1FE` — entity axis-angle presentation transform

Direct handler `0x00420730` sets progress eleven and evaluates numeric axis X/Y/Z plus degrees before integer entity ID. Helper `0x00485480` ensures a missing record, sets `+0x68=1`, stores raw single-precision axis at `+0x1EC/+0x1F0/+0x1F4`, stores degrees at `+0x204`, converts degrees to radians using native constants π and 180, applies the axis-angle matrix backend at record `+0xEC`, and sets manager dirty field `+0xB574=1`.

Synthetic proof covers existing/missing records, signed and boundary values, exact 90/-180 degree conversion, XYZ-degree-before-ID evaluation, record moves, malformed arity, progress, and dirty counts. Authentic route executes four calls without creating records; final entity zero state is axis `(0,0,1)`, degrees `-87.0` (`0xC2AE0000`), radians `-1.5184364` (`0xBFC25C20`). This single implementation unlocks the remainder of current SC0000 route: natural `0x02 @ 0x18FC` completion after 21,721 instructions, call depth zero. Explicit-data and automatic-discovery hidden runs pass. Boundary remains valid full-white transition SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; corrected completion overlay SHA-256 is `8FEA7935C17A02354BCF2D9947DAF51C1CACDAC2BD7BA40F5B56A3C1C7093555`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1ff/opcode-1FE.txt`, `helper-485480.txt`, and `Tools/Artifacts/OpcodeBatch/native-sc0000-next-21e/constants.txt`/`math-492e3d.txt`.

Confidence: high for handler, arity, progress, evaluation order, record creation, exact fields, π/180 conversion, matrix call, dirty mark, authentic values/counts, and natural scene completion.

## FIELD initialization families (`0x1AD`, `0x132..0x134`, `0x10D`, `0x230/0x231/0x249`)

Direct `0x1AD` handler `0x004172F0` writes one to the active 0x78-byte script-context progress field and publishes the active context index at engine `+0x9D734`. No operands or prior-progress gate exist. Managed ADV/FIELD behavior now follows this single contract.

Handlers `0x0041F820`, `0x0041F910`, and `0x0042A4C0` implement eleven engine-owned `Queue<int>` slots. `0x132(index)` replaces the queue with a 0x1C-byte object initially backed for 256 integers; `0x133(index,value)` appends; `0x134(index,status,value)` consumes FIFO, writes status one/value on success, or status zero on empty. Progress values are 3/5/7. Constructor `0x004078C0` and append helper `0x00408D50` prove capacity and compaction/growth behavior. Synthetic order, empty, reset, range, and progress cases pass.

`0x10D` handler `0x00429C00` copies engine field `+0x1C34` to operand one, clears the field, and sets progress three. Win32 procedure `0x0048DD90` accumulates signed `WM_MOUSEWHEEL` high-word deltas into that field. Unity input now supplies native 120-unit steps; consume/reset synthetic proof passes.

FIELD renderer handlers `0x230` (`0x00421A60`) and `0x231` (`0x00421AA0`) set progress 3/9 and forward one or four evaluated integers to manager `+0x4A884`; `0x231` evaluates operands four through one. `0x249` (`0x00422940`) sets progress seven, detaches operand-two's auxiliary/movie slot at `+0x56E60`, resolves operand-one's VFS source, converts nonnegative RGB to opaque ARGB (negative becomes zero), rereads slot, and loads through the shared renderer in mode 1. **2026-10-01 C1f correction:** `+0x56E60` is not an alternative image surface bank. Both `0x1F9` and `0x249` call `0x0047E4F0`; both storage classes are installed at renderer `+0xA5A8+slot*4`. `0x208` reads dimensions there; `0x216` reads the reload record whose resource is `-1` in mode 1. Managed canonical texture records now own both modes. FIELD associations remain presentation metadata and retire on ordinary replacement/release. General tiled allocation, locking, masks and movie detach still need complete parity proof; this closes the current image/metrics/query caller, not the whole family.

Authentic execution crosses `CALCREVISE`, `SETROOM`, `SETMAPTEX`, `SETHALLTEX`, `DRAWMAP`, `DRAWOBJ`, `DRAWCHALL`, and the initial minimap gate. Current exact stop is FIELD call `0x3432 @ 0x2B528`; `DRAWCHP.BIN` parsing reaches unknown `0x2C5 @ 0x700` after 61,146 executed instructions. Exact Unity regression passes.

Evidence: `Tools/Artifacts/OpcodeBatch/native-field-1ad/`, `native-field-132-134/`, `native-field-10d/`, `native-field-230/`, `native-field-231-249/`, and `Tools/Artifacts/SrpgBoundary/`.

Confidence: high for direct handler behavior, arity, progress, evaluation order, queue FIFO semantics, wheel origin/reset, FIELD texture color conversion, authentic call chain, and current frontier. Higher-level meanings of FIELD commands `0x230/0x231` remain intentionally offset-qualified.

## DRAWCHP HUD family (`0x204/0x205`, `0x23B`, `0x2C5`, `0x2DA`)

Native `0x2C5` handler `0x0042B5D0` sets progress five, resolves operand two as a CP932 string, scans bytes to NUL, and writes byte length to operand one. `0x204` (`0x00420A60`, progress nine) sends layer, X, Y, and resolved string to renderer `0x0044F8A0`. `0x205` (`0x00420AB0`, progress thirteen) formats operand four as decimal using width/flags operands five/six, adjusts the text origin through helper `0x00407260`, then uses the same renderer. Managed state preserves both draw forms and proves Japanese `ユエラ` is six bytes rather than three C# characters.

`0x2DA` (`0x004234E0`, progress seventeen) validates slot `0..10` and stores seven integers in a 0x1C-byte FIELD HUD record. `0x23B` (`0x00422000`, progress fifteen) validates that record, invalidates the requested digit-layer span, selects each decimal digit from the configured texture strip, and emits aligned render layers. Managed execution implements native default/right-to-left, centered flag `2`, left flag `4`, and leading-zero flag `1` positioning from the recovered record fields.

Authentic DRAWCHP crosses all four families and advances from parser failure `0x2C5 @ 0x700` to divide-by-zero boundary `0x53 @ 0x2848`: 61,235 instructions, external calls/returns `63/62`, and 303 draws. Evidence: `Tools/Artifacts/OpcodeBatch/native-field-2c5-2c8/`, `native-field-204-205/`, `native-field-2da/`, `native-field-23b/`, and `Tools/Artifacts/SrpgBoundary/`.

Confidence: high for arity, progress, direct string drawing, CP932 byte measurement, HUD slot storage, digit source rectangles, and alignment branches. Exact font-dependent X adjustment inside numeric text helper remains preserved as source metadata until the FIELD presenter consumes native font metrics.

## FIELD layer atlas-animation setup (`0x239`)

Direct dispatch export corrects stale catalog label `u004223C0` to handler `0x00421F90`. Handler sets progress thirteen, evaluates operands `6→1`, then calls renderer helper `0x00485B20`. Helper ensures layer record, requires active bit `1`, raises shared animation bit `2`, resets elapsed field `+0x34`, and writes operands two through six to `+0x48/+0x5C/+0x238/+0x23C/+0x234`; renderer dirty fields `+0xB574/+0xB57C` become one. Managed state keeps these values offset-qualified and separates atlas animation ownership from existing color interpolation so shared bit `2` cannot incorrectly fade atlas-configured layers.

Synthetic exact-value proof passes. Foreground unchanged-checkpoint replay takes tutorial choice one without Skip, proves message waits `169..181`, returns to FIELD, crosses former `0x239 @ 0x1C314`, completes first movement presentation, and stops honestly at unsupported `0x22F @ 0x29538`. Evidence: `Tools/Artifacts/OpcodeBatch/native-field-238-239/` and `Ported Game/TestArtifacts/srpg-post-tutorial-239-visible/`.

Confidence: high for handler mapping, arity, reverse evaluation order, active-layer gate, exact record writes, and authentic boundary crossing. Atlas frame-selection/update semantics remain unclaimed until native consumers of `+0x48/+0x5C/+0x234..+0x23C` are recovered.

## CONFIG2 layout-slot-7 text and manager neutral input (`0x071`, `0x0CD`)

Handler `0x071 @ 0x0041C620` resets the selected ADV text layout and updates message state. CONFIG2's call window supplies game font, size `0x16`, secondary size `8`, native field `0x08B=10`, colors, and message speed zero, then resets layout slot 7 and emits furigana and two line endings. The authored preview frame is layer `0x11170+0x578` at logical `(0x289,0x17D)`. The original parity capture supplies its measured text inset. Evidence archived under `Tools/Artifacts/OpcodeBatch/native-071-21D/opcode-071.txt`, `native-config-mode7/`, and `CONFIG2.BIN.txt @ 0x6F18..0x7558`.

Handler `0x0CD @ 0x00418810` consumes the single target selected by AGE's manager. SELFONT retains a periodic redraw timer while registering actions `0..10`; action seven targets cancel `0x745`, while action ten targets the debounce-release routine that writes local `0x3FC=0`. Physical logs proved that dispatching action seven while `0x3FC=1` repeatedly returns without exit. Delivering the neutral action once on neutral registration unlocks the script; fresh input then replaces the retained timer target and Escape reaches cancel, sets local `0x3F5=1`, and returns to CONFIG2. This is manager/input evidence, not a host Escape shortcut.

Confidence: high for the CONFIG2 call sequence, text contents, authored anchor, callback targets, debounce role, physical cancel/return, and input-over-periodic-timer selection. Preview outline/highlight implementation and font-choice selection remain open.

## FIELD timed view transforms (`0x22D`, `0x22F`)

Direct dispatch maps `0x22D` to `0x004218A0` and `0x22F` to `0x004219E0`. Both set progress eleven, evaluate numeric target operands `3→4→5`, then integer duration operand two and delay operand one. `0x22D` divides the target triple by native `100.0` and calls scale-channel helper `0x00478FB0`; `0x22F` keeps direct values and calls translation-channel helper `0x00479100`. Both helpers operate on FIELD renderer manager `engine+0x4A884`, raise transform flag two, install delay/duration plus a three-float target matrix, and dirty presentation. Renderer updater `0x00479170`, reached for the manager's special record through `0x004864E0`, proves delayed linear base-to-target matrix interpolation and target commit.

Managed FIELD state now models independent percentage-scale and direct-translation channels. Synthetic proof pins native evaluation/progress, normalization, delay hold, midpoint interpolation, and final commit. Exact Unity `6000.5.8f1` suite passes. Foreground physical-input replay from unchanged message-142 checkpoint crosses former `0x22F @ 0x29538`, returns from SC2500 to FIELD, completes Wilfred's first movement, and reaches the post-tutorial combat frame with two occupied cells and the `Done` command. Evidence: `Tools/Artifacts/OpcodeBatch/native-field-22d-22f/` and `Ported Game/TestArtifacts/srpg-post-tutorial-22f-visible/`.

Confidence: high for handler mapping, arity, progress, operand order, percentage/direct distinction, renderer ownership, delayed linear interpolation, target commit, and authentic frontier crossing. Full arbitrary matrix composition remains intentionally unclaimed; Unity currently consumes the corpus-proven XY scale and translation projection.

## Automatic enemy-turn unblock (`0xD0`, `0x12F`, `0xA1..0xA3`)

`0xD0` dispatches to `0x004295C0`, progress three. It calls Win32 `timeGetTime()` and writes the result through the ordinary operand-one writer. Managed execution uses the VM's deterministic virtual millisecond clock. `0x12F` dispatches to `0x0042A210`, progress nine: operands one through three are output/first-key/second-key integer-array pointers and operand four is count. Native performs stable insertion sorting of logical indices by signed unchecked pair-key sum.

`0xA1` (`0x0042CD30`, progress one) initializes the hash manager at engine `+0x6399C` with `0xFFF` buckets and clears its chained 0x1C-byte records. `0xA2` (`0x0042DF90`, progress five) evaluates integer operand two before string operand one and inserts/updates `label -> word offset` through hash helper `0x0042DD80`. `0xA3` (`0x004249F0`) looks up string operand one, uses integer operand two only as the missing-label fallback, converts the selected word offset to the active script address, and resets progress to zero.

Synthetic tests cover clock write, stable ordering, reset/store/mapped jump, boundary validation, and progress. Foreground unchanged-save evidence crossed sequential prior stops `0xD0 @ RTN_M005:0x33C`, `0x12F @ RTN_M005:0xAB8`, and FIELD `0xA1/0xA2/0xA3`. With no input after Wilfred became `Done`, FIELD completed the bat phase and returned at turn `2/30`. Evidence: `Tools/Artifacts/OpcodeBatch/native-enemy-turn-d0/`, `native-enemy-turn-12f/`, `native-enemy-turn-a1/`, `native-enemy-turn-a2-a3/`, and `Ported Game/TestArtifacts/srpg-enemy-turn-a3-visible/`.

Confidence: high for direct handlers, operand counts/order, progress, stable sort, hash-map control flow, mapped/fallback targets, and automatic enemy-turn completion. Enemy animation parity and manual `Turn / Limit` input remain unclaimed.

## Resource-table existence (`0x19D`)

Handler `0x19D @ 0x00428570` resolves operand two through the ordinary integer reader and calls `0x00416170` on `engine+0xA0700`. The helper checks the resource manager's untyped ordinal table or typed-bank table using AGE's entry marker formula. The same owner object is independently proven by resource resolve/open/name helpers `0x0044EAB0`, `0x0044E650`, and `0x0044E170`. Thus `0x19D` is resource-entry existence, not script-cell or current-data initialization. Typed IDs are rejected when native SaveVersion is below 3.10.

Managed execution forwards the resolved integer ID to the effective read-only VFS. Literal, local, pointer, present, and absent synthetic cases pass; production ROOM, CONFIG, and gameplay VMs all receive the predicate. Evidence: `Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-19D.txt` and `Tools/Artifacts/EushullyRoom/native-416170.txt`, `native-44eab0.txt`, `native-44e650.txt`, `native-44e170.txt`. Typed resource-bank loading and legacy-save gating remain unclaimed.

## INIT bootstrap and initialized FIELD renderer batch (`0x143`, `0x60`, `0x2D8`, `0x20B`, `0x207`, `0x222`, `0x232`)

SYS4INI order proves native startup runs `INIT.BIN` then `INIT2.BIN`; INIT2 calls core modules `0x4501..0x451C` and installs static script/global tables. Opcode `0x143` handler `0x00417BA0` is zero-argument module-handle flush, progress one. Managed startup executes both scripts in an isolated VM and copies only global integers/strings into the gameplay VM. This changes authentic SC0000 completion from the stale uninitialized 21,721 path to 29,810 instructions and eliminates the false DRAWCHP divide without substituting data.

`0x60` handler `0x004276F0` uses MSVCRT LCG helper `0x00558368`, increments/wraps phase `0..12`, and writes `rand % modulus`; zero divisor fails. `0x2D8` handler `0x0042B9C0` fills a resolved contiguous integer block with one value for positive count. Deterministic seed-one and fill/no-op synthetic tests pass.

FIELD renderer contracts: `0x20B` (`0x00420D60`, progress fifteen) fills a rectangle and clamps alpha only above 255; `0x207` (`0x00420B50`, progress seventeen) evaluates rectangle operands in exact native order and blits source surface to destination; `0x222` (`0x00421570`, progress five) presents an object-ID range; `0x232` (`0x00421AF0`, progress nine) packs alpha/RGB with negative-value inheritance and records a range color. Synthetic geometry/color/range tests pass. Authentic initialized execution completes DRAWMINIMAP and DRAWCHP, balances 250 external calls/returns, and reaches root `FIELD.BIN 0x229 @ 0x3154C` after 70,448 instructions.

2026-10-01 C1d bounded created-surface extension: SYSTEM4 0x85C/0x880 creates/fills shared white canvas 3; SELACT dim layer 70000 modulates it with 0xC0000000. Gameplay lacked this source. Existing 0x20B additionally records full opaque fills of created textures; source/edit/RGB/upper-clamp/replacement/context tests and authentic forecast dim capture pass. Partial/translucent/general surface lifecycle is not closed by this extension. Native 0x0047DAC0 rejects null slots, so no missing-surface fallback is introduced. See `Doc/CombatForecastTimingAndDim.md` and `Tools/Artifacts/CombatC1d/`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-init2-143/`, `Tools/Artifacts/OpcodeBatch/native-field-207/`, `Tools/Artifacts/OpcodeBatch/native-sc0000-next-21b/opcode-222.txt`, `Tools/Artifacts/OpcodeBatch/native-field-232-236/`, and `Tools/Artifacts/SrpgBoundary/`.

Confidence: high for startup order, isolated global snapshot, direct handlers, progress, operand evaluation, LCG algorithm, packed geometry/color, authentic route, and frontier. Actual Unity rasterization of FIELD rectangle/blit records remains future presentation work.

## Opcode `0x009`: engine reset before root exit

Direct handler `0x00423B90` takes no operands. It invokes engine teardown, clears forty retained service/context slots, resets renderer/input/service containers, conditionally frees the 1,000-object table under native options, and reloads the zero script target before returning. ROOM's Title route executes transition setup, then `0x009`, then root `0x002`; no script instruction observes the torn-down state between reset and exit.

Managed VM records one reset request and continues to following root exit. `GameSession.ReturnToTitle` then discards the room-owned VM, matching surviving observable ownership without fabricating native heap representations. Authentic ROOM mouse down/release over its array-derived Title rectangle proves one reset request, `Completed`, zero content-module calls beyond five prior safe `EUSHMES.BIN` hovers, and a live Title session. Evidence: `Tools/Artifacts/OpcodeBatch/native-context-006-00B/opcode-009.txt` and `Ported Game/TestArtifacts/eushully-room-hover-return-final2/`.

Confidence: high for arity, broad reset purpose, ROOM ordering, and ownership-boundary result; individual native heap/container internals remain intentionally non-modeled because the VM is destroyed immediately.

FIELD continuation evidence: `0x229` resets view substate, evaluates pair `2→1`, then numeric triple `3→4→5`; `0x22A` writes a triple divided by native 100.0 and `0x22C` writes a direct triple. First FIELD completes at `0x33784` with state `1/4`. Its initialized `SCJUMP.BIN` callback sets `global[0xFEC10]=0x7D0`; translated `SC2000.BIN` ordinal `0x2D17` owns that selector and completes its noninteractive tutorial pass after 4,447 instructions. The former SC0000 re-entry was a managed-host dispatch defect. External `AIM.BIN` (`0x4474`) requires parser signature `0x251/12`; native handler `0x00422FF0` sets progress 25, evaluates operands `12→1`, and helper `0x00486B90` writes one renderer command plus dirty state. Authentic route executes it and cooperatively waits at `AIM.BIN 0xC8 @ 0x3FC`. Evidence: `Tools/Artifacts/OpcodeBatch/native-field-229/`, `Tools/Artifacts/OpcodeBatch/native-aim-251/`, and `Tools/Artifacts/SrpgBoundary/AIM.txt`.

## Opcodes `0x06..0x08`: retained script contexts

Native `0x06(scriptId,contextId)` temporarily selects a validated context and loads a script through `0x0040E6B0`; `0x07(contextId)` frees it. Native `0x08(contextId)` saves the caller identity, validates the target has a loaded base, links target parent to caller, resets target instruction pointer to entry/progress zero, and makes it active. Ordinary `0x02` then returns through the parent link; non-adjacent engine service slots remain allocated, so their local stores persist.

Full-corpus decompilation finds no script-side `0x06/0x07` use and only FIELD `0x08` targets `29/30/31`. Read-only memory evidence from the original engine during FIELD proves ordinals `29→0x453D ATSEEK.BIN`, `30→0x453E SETROUTE.BIN`, `31→0x453F MVSEEK.BIN`. Managed opcode `0x08` now lazily materializes these engine preloads, reuses context-local stores/stacks, restarts at entry, and returns to FIELD. Synthetic double activation proves retention; authentic AIM release crosses contexts 31 and 29 and reaches `FIELD 0xC8 @ 0x5284`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-context-006-00B/`, `Tools/Artifacts/SrpgBoundary/AllScripts/`, and `Tools/Artifacts/SrpgBoundary/NativeContexts/`. Confidence: high for handler behavior, identities, lifetime, and authentic route; context 30 has not yet been activated on the current route.

## Opcode `0x25`: transition destination backbuffer commit

Native handler evaluates `(source,destination,duration)` and configures mode four with destination as immediate presented image. FIELD proves lifecycle: create targets 1/2, bind/clear/present each, execute `0x25(1,2,8)`, then immediately release 2 and 1. Destination pixels must therefore outlive target objects in backbuffer. Unity stores immutable target-2 snapshot before release and uses it as persistent backbuffer seed. Synthetic create→present→transition→release proof passes. FIELD→scenario scheduler return additionally retires live FIELD texture/layer ownership while preserving the committed destination. Correct SC2000 sequencing produces raw hidden SRPG capture SHA-256 `337444512348266A4B641E1BD781E1CF306DB4D640192730FC1057F8366C09FB`; foreground message 143 is retained under `fast-sc2000-entry-clean/`.

This fixes transition lifetime only. Black FIELD center remains because separate engine surfaces 64..68 are not rasterized. Evidence: FIELD `0x4C54..0x4E08`, `Ported Game/TestArtifacts/srpg-entry.png`, and `Ported Game/TestArtifacts/visible-srpg-transition-commit/`.

Evidence: `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1bc/` and `Tools/Artifacts/PostStartup/sc0000-voice-text-reset.txt`.

Confidence: high for arity, progress, pointer gate/preservation, channel index, helper bounds/live-channel gates, exact cleared fields, authentic counts, and frontier. Higher-level field meanings remain offset-qualified.

## HMODE first Replay wrapper (`0x1B6`, `0x1B7`, `0x19A`, `0x1CB`, `0x0D9`)

Direct handler `0x1B6 @ 0x00427F50` sets progress three and writes normalized host field `engine+0x59390`; paired `0x1B7` reads its operand and stores normalized nonzero state to that field. `0x19A @ 0x00427F20` sets progress three and writes raw mouse-region control field `engine+0x59388`. `0x1CB @ 0x00428060` sets progress three, queries configuration key `message_ReadTextSkip`, and writes the result. `0x0D9 @ 0x00417520` sets progress one, clears bit `0x1000` from engine flags `+0xA5198`, and—when an active script context exists—also clears it from active flags `+0x57FAC`.

Managed synthetic tests cover zero/nonzero normalization, local/global destinations, mouse-region set/read/clear/read, enabled read-text-skip query, and dual flag clearing. Authentic guarded first-entry execution crosses all four new contracts, completes `SP0807.BIN`, and returns to HMODE. Evidence: `Tools/Artifacts/OpcodeBatch/native-opcode-1b6.txt`, `native-active-census-gap/opcode-1B7.txt`, `native-opcode-19a.txt`, `native-opcode-1cb.txt`, and `native-opcode-0d9.txt`.

Confidence: high for direct handlers, progress, field ownership, normalization, configuration key, flag masks, and authentic route completion. Semantic names beyond the native keys/offsets remain intentionally unclaimed.
## CONFIG entry fields `0x106` / `0x142` (2026-08-31)

`0x106 @ 0x00429A40` sets progress three and calls the generic destination writer `0x00426750` with operand index one and raw host field `this+0x898`; managed behavior therefore writes that field into the sole authored destination. `0x142 @ 0x00420010` sets progress three, evaluates operand index one through `0x004198D0`, and stores the result at raw host field `this+0xA51C4`. CONFIG uses `0x142 0` on entry, `0x106 global[0xFD49B]`, then `0x142 1` on exit.

Later startup proof corrects the earlier consumer-only inference. Engine input is embedded at `engine+0x408`; helper `0x004658E0` writes `JOYCAPSA.wNumButtons` to `input+0x490`, exactly `engine+0x898`. Thus the field is raw button count, not highest index and not an OS-connected boolean. The same helper probes only WinMM ID zero and requires successful capabilities plus initial-position calls. Poll helpers `0x00465CC0/0x00465DC0` use strict `>20 ms`, direction thresholds, `dwButtons`, and seven configurable mappings. Evidence is `Tools/Artifacts/OpcodeBatch/native-gamepad-detection/`; complete contract is `Doc/ConfigurationGamepadParity.md`.

## CONFIG2 direct glyph renderer and font catalog (2026-09-01)

`0x204 @ 0x00420A60` evaluates Y/X/string/target (corrected by257 re-audit) and calls `0x0044F8A0`; `0x205 @ 0x00420AB0` formats its decimal operand into a 31-byte native buffer, adjusts origin, then calls the same renderer. `0x0044F8A0` validates the destination object and nonempty text, reads `TEXTMETRICA.tmAscent`, then selects plain helper `0x0045E4E0` or `+0x55C` helper `0x00460250`. Both helpers use Windows GDI `GetGlyphOutlineA`. Evidence: `Tools/Artifacts/OpcodeBatch/native-config2-glyph/` and prior handler exports under `native-config2/`.

`0x2DC @ 0x0042BA80` computes 32-byte font-vector count and writes `-1` when empty. `0x2DD @ 0x0042D880` writes the bounded indexed font name or empty string. `0x2DE @ 0x0042BAC0` searches the collection and writes its index/`-1`. `SYS4INI.BIN` ordinal proof resolves `0x44EF` to `SELFONT.BIN`; CONFIG2 row 49 reaches it at external depth two. Managed rendering uses the same installed Windows-face dependency via GDI, not Unity GUI font substitution. Confidence: high for direct glyph source, command state, catalog contracts, numeric script identity, and entry route; decorated outline details, layout-slot-7 preview text, and SELFONT physical return remain open.

## CONFIG2 decorated glyphs and selector completion (2026-09-01)

`0x00460250` reads secondary/internal color at text state `+0x554`, primary at `+0x550`, effect selector `+0x55C`, and displacement/radii at `+0x568/+0x56C`. Effect `1` calls compositor `0x0045CFF0` once at `(x+field568,y+field56C)`, then at the normal origin with primary color. Effect `3` calls `0x0045DEC0` across degrees `[0,360)` and composites every ellipse sample before primary. Memory constants are exactly `360.0f`, `360.0`, and `8.0`; its step is `360/(sqrt(field568+field56C)*8)`. `0x0045DEC0` uses `sin/cos`, the two signed radii, and native half-away integer conversion. Evidence: `helper-00460250.txt`, `window-00460a44.txt`, `helper-0045dec0.txt`, `helper-0045cff0.txt`, and `constants.txt` under `Tools/Artifacts/OpcodeBatch/native-config2-glyph/`.

CONFIG2 helper `0x7CC8` maps `global[0x3224]`: `1` performs character-color table lookup; `0` retains static secondary `0x545454`; `-1` changes secondary to white, effect to `1`, and displacement pair to zero. Other modes use effect `3` and pair `(1,1)`. Foreground proof produces distinct screenshots/hashes for all modes. SELFONT selection is also closed: row 49 and row 50 create the same authored list at different vertical anchors, write the selected installed face into their respective global strings, and return through the script call stack. Both row Default callbacks restore patched-script faces. Confidence: high for CONFIG2 effect modes, native sampling, physical cancel/selection, separate anchors, and Default restoration. Effect `2`, unused by this CONFIG2 route, remains unclaimed beyond its observed extra primary pass.
## Configured cursor application (`0x087`)

Native handler `0x00416B80` has zero operands. It writes one to active-context progress field `engine + 0x58014 + context*0x78`, calls `0x0048D110`, and conditionally calls `0x0048C7D0` when `engine+0x462C != 0`. Helper `0x0048D110` invokes Win32 `SetCursor` with configured handle `engine+0x408`, then mirrors that handle to `engine+0x40C`. **Correction (2026-10-13, `codex-response-3031e227`):** the handler prepares cursor owner R = VM+0xA4748 for the helper. The fields are R+0x408/R+0x40C, i.e. VM+0xA4B50/VM+0xA4B54, not VM-root offsets. The helper reloads R+0x408 after SetCursor and mirrors the reloaded word; it does not store SetCursor's returned handle. The conditional `0x0048C7D0` runs on VM+0x1C38 when `[VM+0x462C] != 0`; the managed handler does not model that condition yet (see 0x086 below). Conditional helper resets native cursor/window constraints and dispatches host operations `0x22/0x23`.

Managed VM sets progress one and records `ConfiguredCursorApplyCount`; Unity presentation may consume that request, but automated tests must never call global desktop cursor APIs. Synthetic proof executes one request. Authentic CGMODE full-display cancel crosses `0x087 @ 0x488C`, removes layer `0x15F90`, and restores Gallery shell. Exact suite passes under `Ported Game/TestArtifacts/gallery-full-display-087/`. Native evidence: `Tools/Artifacts/OpcodeBatch/native-active-census-gap/opcode-087.txt` and `Tools/Artifacts/OpcodeBatch/native-gallery-087/`.
## C3 canonical digit245 correction — 2026-10-06

Native23B422000 is seven arguments; actual2DA4234E0 writes profile words sequentially. New recorded raw owner preserves profile-before-ID, count reread/raw signed erase before coordinate reads, signed remainder glyph indices, packed visible IDs, center offset `(count - actualDigits) * advance / 2` after wrapped multiplication, flag2 precedence over4, and zero fill honored only in ordinary branch. Historical legacy implementation used absolute remainder, rounded slot center and read coordinates before erase; it remains historical shipping179 behavior until complete native factory acceptance. This does not declare legacy edge cases correct. Partial known profile writes survive errors; unknown tail fields reject rather than invented defaults. Native finite rotation244 and raw185 ownership retained. Evidence/actual VM packet proof in245 artifacts; C3 open.


## C3 native text/glyph re-audit257 — 2026-10-06

Fresh420A60 confirms zero-based operand order204: Y2, X1, string3, ID0; earlier target/string/X/Y summary is incorrect.420AB0 confirms205: X1, flags5, width4, value3,407260 formatter/origin adjustment, Y2, ID0. Argument failures and formatter callbacks therefore precede ID/Y according to those sequences; legacy direct text dispatcher currently differs and remains untouched outside canonical ownership. Canonical204/205 remain gated until native font/source writer producers are joined.

45CFF0 obtains clip through45C420 and sourceB610, then native32-bit mono/gray4/gray8 coverage is bit*255, byte*255/17, byte*255/65. Zero skips; transparent destination discards hiddenRGB, nonzero alpha blends RGB by255 and retains max(oldAlpha,coverage), not alpha-over. NativeCOLORREF low byte is red. Accepted legacy Sys4GlyphRasterizer uses gray8/64 and alpha-over and is not accepted as native reconstruction. Numeric kernel257 remains separate from actual GDI font/55C/lock/B610/16-bit acceptance. Original code exports NativeSurfaceText257Evidence/Bounds; no story strings/images/audio exposed.


## C3 selected ANSI GDI259 native re-audit — 2026-10-06

588D0 creates CreateICA(DISPLAY), initializes548=0/35584=0/568=56C=1;58C10 initializes primary60-byteLOGFONTA at4D0: height-24,width-12,weight0,charset1,quality0 and supplied32-byteface;55C=1 and313D0=0 before52320.163D0 stores requested313D4,negative height and,mode0,negative signed truncatedhalf width in primary/rotatedrecords.52320 performs exactCreateFontIndirectA and selection;51B70 calls51340/51910 for per-character aspectfont mutations.45E4E0 selectsformats1/5/6 from548/35584 andGetGlyphOutlineA packedCP932word, notlegacyUnicode400/width0defaults. Native empty GDI bitmap can preserve1x1box; no byte access whenlength0. Explicit selected packet preparation259 compares allGDIbytes plus native-blendedGPUframes; no script/aspect/55C/text-opcode/factory/video adoption claim. Evidence NativeFont259Evidence/Initialization/Physical/Unity.


## C3 native numeric text260 — 2026-10-06

407260 read-order205 X/flags/width/value→formatter→Y/ID retained. Extent chooses negative primaryheight4D0 when313D0zero, requested313D4otherwise; configset_BlankExtentMode==1 calls404DA0 for8140 or twice20 extent according10000.404DA0temporarilyselects31438 whenaspectnonzero/GetTextExtentPoint32A/restoresprevious. Numeric sign/full-width/alignment/wrap behavior independently closed in safe buffer domain; actual extent callback remains separate.4181F0 minus817C/plus817B/#8194/digits824F..8258, unknownpunctuation8148; INT_MIN not converted to positive64-bit. Raw205 unchanged/gated until native producers join. NativeNumeric260Evidence/Verified/Unity.


## C3 actual text command261 — 2026-10-06

Canonical420A60/420AB0 read/format/draw sequencing now routes explicit same-VM/source-table callback producer with reusable32-byte result. ActualVM tests prove formatter mutations to lateY/ID globals, invalid-read ordering/progress and no legacy metadata approximation. Font/aspect/extent/55C/B610/GPU production joining remains separate; no raw fullprefix/video/opcode coverage census claim. Evidence NativeTextCommands261Proof2/Physical/Unity.


## C3 native plain writer262 — 2026-10-06

Explicit mode0/plain/config-extent0 font/source producer joins204/205 through whole-stringB610, immutable selected ANSI GDI cache and native glyph/formatter.45E4E0 classifies20..7E/A0..DFsinglebyte; remaining>=80consumespair, othercontrols/DELtakeblank;20/8140space use captured signed313E8/2 or full. Actual35598clear follows normal source/nonempty outer validation; baselineY+=tmAscent, mode0advance gmCellIncX. Existing savedFontSize/Face/Weight logical values cannot alone identify rebuilt selected nativeLOGFONT; style epoch guard gates stale glyphs until actual producer reconstructed.48 actualVM/196,608 sourcepixels/48 complete frames close captured domain only. NativePlainText262Oracle/PhysicalFinal/Unity.


## C3 native GDI reference metrics263 — 2026-10-06

Explicit selected raw60-byteLOGFONTA now prepares separate GetGlyphOutlineA0 geometry and GetTextExtentPoint32A packed-characterSIZE. Original4FE00/4FF60/51340/51910reference geometry and404DA0extent query do not consume glyphbitmapformat metrics/advance as substitutes. Probe successreturned28 forGGO_METRICS; do not require zero or allocate/read a bitmap. Microsoft specifies metrics-only and GDI_ERROR failure: https://learn.microsoft.com/en-us/windows/win32/api/wingdi/nf-wingdi-getglyphoutlinea. Owned216packets/6,720bytes/.NET/current Unity close explicit selected packet facts, not native defaultface/catalog/style/aspect selection. NativeFontMetrics263Final/Unity/Acceptance.

## Native blank extents264

404DA0 disassembly initializes two trailing bytes to zero, packs one/two ANSI bytes, computes strlen, calls GetTextExtentPoint32A with selected DC; aspect!=0 temporarily binds reference31438. config==1 numeric20*2/8140 extents and plain space extents joined prepared mode0 writer. NativeFont264ControlStudy initial equal09 repeats do not establish deterministic behavior: NativeBlankExtent264Bitness/x860 vs1 and NativeFont264ControlTerminated/eight repeats differ between width0/11 for same raw profile/control09 despite exact terminated buffer. Production configured controls explicitly gated before mutation; no GetTabbedTextExtent substitution. Microsoft recommends GetTabbedTextExtent for tabs: https://learn.microsoft.com/en-us/windows/win32/gdi/string-widths-and-heights . This is API guidance, not authority to change native engine call. NativeFontMetrics264Terminated regular12/216 oracle and current Unity agreement remain exact.

## Native displaced text265 — 2026-10-07

Native55C1 original460A44secondary554(x+568,baseline+56C) then460B3Aprimary550 at original origin; no duplicate advance. Native1A4 original41D5B0 readsY2/X1,progress5, writesboth afterreads; legacyorder found different and scheduled266. OriginalPEmanifest24/1/1033/346bytes no DPI opt-in. Fresh owned x86/Unity current TMdevice digitization120 differs stale96 only at36/40; full glyph/pixel bytes unchanged. Temporary thread DPI context restored; per-run fresh native captures assert all semantic bytes remain accepted. NativeTextShadow265DpiContract/SourceAudit/SessionUnity evidence.

## Native1A4 order266

Registry-attached route now follows41D5B0 progress5/readY2/readX1/writeboth568/56C.7 actualVM checks preserve offsets on invalidreads, no font/source/record/RNG side effects. Literal/global/extreme-signed/order/progress/arity checks and actual204/205/privateGPU/native shadow/frame/current Unity/save regressions pass. Legacy route unchanged. Evidence NativeTextOffset266Records2/Physical/Unity.

## Native55C2 glyph267

Original460820–460840 SAR DL,2 fills secondDC8 cache;460B5E–460B88 draws same-primary-color second bitmap after original, same metrics/origin/bounds, one advance. Signed mono bytes must retain high sign bits; logical SHR/opacity changes pixels. Prepared immutable transformed bytes joinedactual204/205/B610/privateGPU/range.96 independent Python/x86 GDI full-frame comparisons plus current Unity/state/save/performance regressions pass. Evidence NativeTextRepeat267Checked/Unity.

## Native55C3 arithmetic268

45DEC0 actual FMUL180/FDIVpi;59650→56680E sine tinyargument identity,59520→56665E cosine tiny1-abs(argument). X=sine*568,Y=cosine*56C, single24 integer multiply then half-away/store/truncate.460A8C step uses stored sqrt(float signed-integer sum),*8,360divide, angle+=step stored single, samples repeated in exact order. NativeTextEllipse268Evidence/Trig/TrigCore/Tables and Final/Unity proof preserves actual numeric tables/SSE2 operations; no original code execution/conventional trig replacement.512pairs/20213offsets/657060bytes exact. Numeric foundation only; glyph integration269 follows.


### Native angular text effect269 — 2026-10-07

460A8C/45DEC0 ordered secondary554 samples then primary550 joined to actual204/205/B610/privateGPU. Immutable268 offsets retained; missing radius profile fails before source/35598/B610 mutation. Independent native-packet Python composition verifies all source pixels/full frames. NativeTextEllipse269Checked (two .NET) and NativeTextEllipse269Unity PASS; see acceptance269. 076/077→52320 rebuild remains required; captured font epoch gate retained.


### Native font sequencing270 — 2026-10-07

Native075/076/077/078/2BD/2DB: progress3/read1/direct state write then163D0/52320. Canonical same-owner callback route270 and111 checks prove command sequencing, not actual font producer. Color/effect changes rebuild; no epoch bypass.


### Native font layout271 — 2026-10-07

Native163D0/52320 mode0 raw font layout271: exact four60-byte records, widths/heights/reference weight, optional sourceB61C scaling, PC24(+0.5)/truncate/display aspect correction and signed storage formulas. NativeGDI selections/retirement remain separate. NativeFontLayout271Verified/Unity PASS512/133124bytes/126472checks.


### Native font ownership272 — 2026-10-07

Native44FE00/52320 selected-font GDI ownership272: original reference/current restoration and rotated metric query before selecting new font. Old rotated absent retains current primary/stock; old rotated present restores stock444 before deletion and failed old-handle selection. Current/rotated/reference/scaled retirement and final current selection copied exactly. Owned x86/.NET/current Unity PASS96/42628bytes/43585checks. Active command integration remains gated.


### Native font catalog273 — 2026-10-07

Native458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontCatalog273Checked/Unity PASS32/928families/33668bytes/35410checks; actual startup/VM/state/aspect remains required.


### Native font catalog commands274 — 2026-10-07

Native458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontCatalogCommands274Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native raw font bootstrap275 — 2026-10-07

Raw58C10 pre-rebuild bootstrap275 additionally proved64/17412bytes/18116checks against owned CRT/Python. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontBootstrap275Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native aspect helpers276 — 2026-10-07

51340/51910/4FF60 aspect preparation276 additionally proved128/43012bytes/43619checks against owned x86 PC24; captured catalog flags, no live glyph cache claim. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native family selection277 — 2026-10-07

1A5 canonical selection dispatch277 proved55 actualVM checks; raw12421;2C080 actual raw/rebuild/vector worker remains required. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native global calibration278 — 2026-10-07

52080 global calibration278 proved128/43012bytes/50978checks against owned x86 PC24. Whole52320/real startup/catalog/font/glyph producer remains required. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native complete font layout279 — 2026-10-07

52320 complete bounded layout279 proved128/45572bytes/46851checks against owned x86 PC24; second local size comes from requested*scaleY+0.5. Live catalog/font/glyph producer remains required. Existing458040/455010/423A50 catalog preparation273: exact callback filters/order/pitch byte, blocked/proportional/native IPA P special-name filtering, GGO required-glyph threshold, stock444 restore and exact first-index ANSI lookup ignoring one leading@. NativeFontAspect276Checked/Unity PASS32/928families/33668bytes/37394checks plus74 actualVM catalog checks; actual startup/state/aspect remains required.


### Native face history280 — 2026-10-07

58C10/2C080 exact histories proved32 sequences/288 snapshots/132548 bytes/129316 checks. Native42BF30 resizes,42BFF0 pushes. Unknown family logging returns through431C00; no intrinsic abort. Native evidence280Vector/ErrorPolicy/ErrorSink/ErrorTerminal retained. Existing numeric SYSTEM4/CHECKCONFIG/SELFONT effective Readable BIN census274 and OpenMaid font references retained; revision-local native authority. Live selector/font/glyph/save/factory remains required.


### Native direct text advance281 — 2026-10-07

45E4E0/460250 full-head+tail assembly proves distinct successful glyph/blank paths. New kernel4096 cases/16388 bytes/4105 checks matches owned PC24 and rational arithmetic. Earlier281 partial blank proof rejected before acceptance. Native282CacheIdentity/GlyphKeys/RebuildCache evidence retained: ordinary has no decorated cache;52320 color preparation463080 does not clear cache. Effective Readable BIN numeric font census274 and OpenMaid SYS4433 ADV section retained; ADV spacing cannot transfer wholesale to direct surface.


### Native direct glyph282 — 2026-10-07

51B70/base GGO descriptors128/82724bytes/87626checks proved against owned x86. ASCII-only calibration, raw/current31424/GGO/SAR bytes exact. Native282DirectWrapper/GlyphKeys/CacheIdentity/RebuildCache evidence proves temporary restore/initial baseline and preserved cache across52320; actual cache/shared font owner remains required. Effective Readable BIN census274 and OpenMaid ADV distinction retained.


### Native decorated glyph cache283 — 2026-10-07

460250/423F30/42DD80/2D990/413C70/413D40/413DC0 logical direct positive-packet cache8192 operations/401428bytes/157188checks matches owned x86 and independent Python. Native binary key truncation/byte-sign hashing/collision holes/ring/history/growth/reset preserved. Actual shared font/GDI-packet/pixel/save/factory integration remains required. Native283CacheBootstrap/CacheReset/HashInitialize and282GlyphKeys/CacheIdentity evidence retained; effective Readable font census274/OpenMaid references retained.


### Shared native direct text284 — 2026-10-07

Actual204/205 captured direct modes0/1/2 effects0–3 and shared cache/31424/35598/3147C:2048 exact source/full-frame cases,8388608 pixels. Explicit native bootstrap index2; controls/zero-bitmap/stale owner rejection preserved. Native282/283 evidence and effective Readable font census274/OpenMaid references retained. Native163D0 nonzero aspect pre-calibrates52080 before52320 and retains rotated width; actual transition/startup/save/factory remains required.


### Prepared native font callbacks285–286 — 2026-10-07

163D0 nonzero aspect requires preceding-reference52080 prepass before52320, retaining rotated width.128 exact cases63492bytes. Actual075/076/077/078/2BD/2DB/1A5 sealed graph512 commands544 exact states193668bytes. Same native VM/source/cache/geometry with full GDI272 snapshots and ordered face history. Native259/282 evidence; Readable census274 and OpenMaid SYS4422-only size description are retained as revision-specific context, not Kamidori authority. Text delegation/startup/config/error/format reset/new save/factory remain open.


### Joined native font/text owner287 — 2026-10-07

512 native font callbacks/544 states followed by1088 actual204/205 draws,4456448 exact source pixels and full frames versus owned x86/Python; current native epoch/node/effect authorizes prepared profiles without VM rebinding. Exact catalog/reference-box/history/base-metric profile identity and retained native cache packets. Explicit Mincho/Gothic/gray4/source1/scale1/display0; not startup/config/reset/new save/factory/video acceptance. Native35584 census has ctor588D0 zero as sole direct writer; actual configuration caller remains required. Readable274 font census/native259–283/OpenMaid revision evidence retained.


## C3 command301 native contract update — 2026-10-07

Actual1F4/1F5/20C/20D/20E now route in explicit coupled native presentation policy. Native hold/nesting/raw-clock/callback-PC, unsigned target and color/depth/window ordering verified in37 assertions across two fresh .NET processes; legacy/RNG preserved. Native source/target alias and depth still unprepared; unsupported clear stops before mutation. Native initialization research identifies kind2 targets1/2 and kind1 targets14/70; D16 default depth and format capability cannot be approximated. Effective/Readable identities and numeric call sites use300 hash-pinned inventory; OpenMaid marker/no-op interpretation does not establish Kamidori behavior. Full contracts and artifacts:Doc/CombatNativeTargetCommands.md and NativePresentationCommands301Acceptance.json. Initial sandbox Unity/license and physical CreateDevice failures retained; authorized host-session Unity/full physical regressions PASS. Native target/depth binding and representative gameplay60FPS remain gates. C3 open, C4 gated, shipping179 unchanged.

## Native transient cleanup332 — 2026-10-08

Progress332: canonical native23D cleanup now owns ascending slots42..999, movie retirement before source release, including locked-source retention. Two fresh full-VM fixtures1,967 checks each and full .NET/fresh Unity rendering/state/save regressions PASS. Production factory remains off; fresh native-timing checkpoint and native rendered acceptance remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeTransientCleanup332Acceptance.json.

Native00417E90 selects42, retires movie via00469330/destructor, then calls0047B6B0 per slot until1000. Native canonical dispatch handles23D before legacy texture cleanup; zero operands/progress1. Fixtures prove ascending order, boundary exclusion, B638 source locks do not retain movies, repeated calls do not repeat destructors, exact resource knownness, malformed and unknown-owner rejection, unchanged RNG. Prefix330 inventories three actual call sites; their joined live execution and factory remain unproved. No blanket opcode/gameplay coverage upgrade.

## Full startup structural parse333

Progress333: full effective SYSTEM4505 and patched TITLE496 instructions now parse,3,405 exact framing/operand checks per fresh process, matching independent324 effective/Readable identities. Added missing native70 framing and14 other structural opcode interfaces as one batch. Runtime still stops at native70@112 until canonical ADV initialization owner exists; parsing adds no guessed opcode execution. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartupParser333Acceptance.json.

Native417E90 cleanup332 is executed only under attached canonical source ownership. Native41C5C0 arity5/progress11 and453CD0 layout worker are authoritative for70; full ADV surface/history ownership remains to implement. Existing unsupported stops retained, no no-op fallback.

### Scoped native ADV startup334/335 — 2026-10-08

Progress334/335: actual first14 SYSTEM4 operations now execute through native1CA boolean read-skip and nine70 layout definitions. Same-VM canonical ordinary source21..29 allocations retain undefined pixels; ten native layout defaults/current slot1, numeric history boundaries and79 deferred cursor pair recovered. Two fresh fixtures140 checks each, exact333 parser/frontier reruns, isolated full .NET twice and fresh Unity rendering/state/save regressions PASS. Native71@508 remains unsupported pending layout reset, legacy/source descriptor snapshots and read-text ownership. Synthetic clock fixture is not native acceptance. Original333 runtime-frontier claim corrected: actual first stop was1CA@100; original structural framing proof remains valid. One23.2218ms movie-update failure retained; isolated reruns pass unchanged thresholds, without proving cause. Production factory remains off. Evidence:Tools/Artifacts/CombatC3Animated/NativeAdvStartup335Acceptance.json.


### Scoped native pristine ADV reset336 — 2026-10-08

Progress336: native40C2B0 constructor/reset segment now explicitly initializes1000 D3D five-word descriptors(-1,0,0,0,0) and100 legacy three-word descriptors(-1,0,0), plus separate backups. Canonical root startup executes nine71 resets: native five-word deferred cursor/bounds record, locked pitch*physicalHeight zeroing including row padding, exact glyph-range erase, history flag/group/cursor, glyph-state reset and both metadata snapshots; disabled read-skip/empty pending read-text queue only. Same VM1BB history flag owner; no legacy BeginBlock fallback. Two fresh fixtures5481 checks/881884 zero pixels each; actual24 startup operations stop at unprepared1F9@644. Populated text/read-history and nonroot contexts stay blocked. Three shared clear/render cases378185 pixels,384 warm samples, zero allocation, .NET maxima8.1053/7.8055ms and Unity9.0975ms. Full regressions and6356992-pixel changed GPU backend PASS; shipping/checkpoints unchanged, no native timing inferred. Evidence:Tools/Artifacts/CombatC3Animated/NativeAdvReset336Acceptance.json.


### Native startup images/wait-indicator337–339 — 2026-10-08

Progress337–339: three effective startup image recipes prepared cold using authored canonical subtraction/key0; actual source12 load closes archive lease. Native2BC wait-indicator atlas copies exact3C..60 words, period64, destinationY=-6; zero period coerces1, signed/wrapped values and timer-before-operand-error order preserved. Native1B1 raw anchor setter writes same ADV owner without boolean coercion. Two fresh38-check fixtures execute first28 SYSTEM4 instructions, exact unsupported78@804 font-producer frontier; zero active upload/draw/RNG changes. Full .NET twice and fresh Unity rendering/timing/state/save regressions PASS. Initial key/assertion failures retained; stale binary run after failed build disqualified. Indicator configuration does not establish live animation clocks/rendering. Production factory off, protected shipping/checkpoints unchanged; fresh timing/save/native rendered acceptance open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup339Acceptance.json.


### Native startup font/ADV owners340–346 — 2026-10-08

Progress340–346: native LOGFONT bootstrap now tracks known bytes separately from opaque allocated storage; native CRT copies preserve tails. Independent64-case native-copy/adversarial-tail proof52932 checks per process and fresh Unity, zero warm allocation. Effective compiled Font is MS Mincho, overriding native Gothic default; no copied/installed preferences adopted. Same VM/source/shared font owner executes first78/2DB plus configuration color/effect callbacks, four rebuilds; constructor-empty catalog lookup-1 and calibration fallback, no invented enumeration.157 raw font bytes known after rebuild; unwritten tails remain guarded. Native1C1 bounds uses slot0=current;212 indicator handle/213 glyph range use direct slots, including0, preserving signed words. Actual startup/called initialization12136 instructions, exact unsupported10C@1756 keyboard-binding frontier. Two fresh34-check fixtures and corrected full .NET twice/fresh Unity rendering/timing/state/save regressions PASS. Unity caught constructor-empty versus prepared-empty catalog conflation; fixed explicit ownership, failure retained. Unit scale/window-mode0 cold profile and synthetic clock remain scoped; full boot/live manager/factory/fresh native-timing save/video/gameplay gates still open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup346Acceptance.json.


### Native startup device bindings347 - 2026-10-08

Progress347: actual eight10C keyboard and one10B mouse bindings now execute through recorded input proxy into same native device owner.93 scan/VK entries match native465540;163 unwritten entries stay unavailable. Native reverse operand order, keyboard unsigned error guard, mouse invalid-action ignore and unrecovered bank overflow verified. Explicit replay owner receives deterministic setters without synthesized clock observations; foreign recording owner rejected. Two fresh305-check fixtures reach exact25A@2056 after12151 instructions, four font rebuilds, unchanged RNG and zero active upload. Full .NET twice and measured fresh Unity regressions PASS. Initial Unity warm movie-frame gate failure retained without sufficient telemetry; failure-only telemetry added, threshold unchanged, measured rerun max0.6164ms, cause unproved. Cold profile remains scoped; factory off, shipping/protected checkpoints unchanged, fresh native-timing save and native rendered/gameplay acceptance open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup347Acceptance.json.


### Native private display background348 - 2026-10-08

Progress348: native25A stores raw mode/color then independently recreates private background sourceB618 for each reached display/window condition. Actual cold window-mode0 fixture creates two distinct1024x576 lifetimes outside ordinary1000-slot bank;1179648 opaque-black pixels exact in two fresh1179677-check startup runs, exact006@2080 frontier after12153 instructions. Native4803D0 uses device470/474 window dimensions, correcting OpenMaid logical-canvas wording. Same-raster/source ownership, malformed/read errors, signed colors, six mode combinations, occurrence exhaustion and retirement proven;24 physical cases/2550 checks/2448 pixels in full .NET twice/fresh Unity. Initial test expected BGR from RGBA readback; corrected oracle, runtime color path unchanged, failure retained. No active upload/allocation or RNG changes. Explicit cold window profile remains scoped; live B618 manager draw/full boot/factory/fresh native-timing save/video/gameplay acceptance open. Shipping/protected checkpoints unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup348Acceptance.json.


### Native constructor codec/preloaded contexts349 - 2026-10-08

Progress349: native constructor CRT recipe now exposes actual nonzero codec key/ROL21 encoded-zero/eight-pair reseed; existing game reseed remains exact.521 independent owned System32 CRT cases/4169 checks in .NET twice and Unity. Native006 preloads authored29/30/31 without executing bodies, uses constructor-derived codec guard and owned debugger query before operand reads, prepared separate local banks, parent/progress/restore/history metadata and callback disposal. Native008 with loaded owner restarts PC and retains locals; replacement consumes fresh bank, missing loaded slot rejects without lazy resolver; existing legacy resolver behavior preserved.19 shared VM tests cover load/activation/return/replacement/errors. Two fresh31-check actual startup prefixes execute12156 operations, deliberately stop StepLimit before unprepared1F8@2140; research budget is not native wait/frame boundary. Full .NET twice/fresh Unity rendering/state/save/timing regressions PASS. Initial unprepared-canvas exception, missing fixture termination and failed build retained. Negative/active replacement and failed-load partial-state ownership remain open. Synthetic constructor tick1000 is fixture only; no native save timestamps inferred. Factory off, shipping/protected checkpoints unchanged, complete boot/live manager/full producer persistence/fresh timing save/native video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup349Acceptance.json.


### Native shared canvas/INIT2 startup350 — 2026-10-08

Progress350: same canonical startup now executes authored1F8 ordinary shared canvas3(1024x576/kind0),20B full opaque-white fill and remaining1F9 image loads15/17. Two fresh589860-check prefixes prove589824 pixels/all three resource identities/zero keys/closed archive leases, no active upload/draw/RNG. Cold-prepared effective INIT2 matches Readable patched bytes;77040 body/nested operations complete, every integer/float/string global equals independent execution. Two fresh589867-check joined routes89209 operations reach exact unprepared1A5@2456 after seven native size/color/weight rebuilds, current epoch intact. Size transition requires explicit subsequent rebuilds rather than assumed stable self edge. Tools-only producer join, runtime/shipping/checkpoints/GPU unchanged; targeted owned hidden D3D9 readback/state tests suffice, no repeated full suite. Failed build/cold-call closure/unprepared external/rebuild assertions retained. Constructor-empty catalog remains fixture; complete native boot/catalog/factory/manager/full persistence/fresh recorded timing/video/gameplay gates open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup350Acceptance.json.


### Native pre-script font catalog351 — 2026-10-08

Progress351: native pre-script415A20 catalog stage recovered through settings471270/vtable57EF00(+30 font links,+34 checker vector),40B060 packing and458040 enumeration/pruning. Three repeated authored VALIDFONTCHECKER pairs retained; read-only32-bit HKLM Windows FontLink metadata yields83 names/74 exclusions.67 ordered ANSI families/pitch/stock exactly match independent owned x86 GDI in two fresh processes; unchanged legacy32 native oracle also exact. Authored INITCONFIG/CHECKCONFIG queries prepared cold; actual1A5 family selection and2BD bold700/size22 complete through ten rebuilds/current epoch. Two fresh589876-check startup routes89216 instructions stop exact unsupported130@2556. Every INIT2 global still matches independent execution, all589824 canvas pixels exact, no active GDI/upload/draw/RNG change. Constructor-empty catalog remains historical narrower fixture; never fresh boot acceptance. Tools-only join, existing runtime/shipping/checkpoints/GPU unchanged, no redundant full suite. Initial input cursor/query/rebuild failures retained. Synthetic constructor/unit-window profile remains; complete boot/window/config/live manager/factory/full producer persistence/fresh native timing/video/gameplay gates open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup351Acceptance.json.


### Native initial-root-run352 — 2026-10-08

Progress352: correction to351 wording: native130 is initial-root-run query, not display-mode query; numeric351 proof unchanged. Actual2A450 publishes5927C constructor1 through resolved output at progress3. Same engine owner survives fixture root starts; duplicate/late/unowned/invalid output/malformed guards proven. Native9 is sole later writer but complete reset remains unrecovered; opted native owner rejects legacy teardown, never clears only flag. Eighteen .NET/fresh Unity checks plus two same-binary589877-check actual startup prefixes89217 operations publish local2=1 before LOGO/OP branch; research StepLimit@2568 is not authored frame. Native movie20F/210/211 framing recovered3/1/1; complete LOGO25/OP8 parse matches Readable BINs, no guessed movie execution. Measured full .NET twice/fresh Unity rendering/state/save/timing suites PASS. Initial second-process warmed callback stall retained without telemetry/cause; failure-only metrics added,16.67ms unchanged; accepted callback maxima1.8116/1.6129ms. Shipping/checkpoints/GPU unchanged, factory off; full root opening/native manager/clock/window/persistence/fresh timing/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup352Acceptance.json.


### Native opening pre-wait353 — 2026-10-08

Progress353: same canonical startup VM now executes actual SYSTEM4 call3@2596 into LOGO17731 and reaches genuine authored21C@652/resume656 after89236 operations, twice. All immediate pre-wait image/layer/color/fade commands complete atomically; no StepLimit boundary used. Three ordinary records90000..90002 match all185 words against independent native setter recipe. Both lazy fade origins remain0 before first manager pass:500ms fade-out and4500ms delay+500ms fade-in. Image17710/source42 exact prepared1024x576 pixels/key0; all four image leases close. Pending/host wait ownership established; zero active GDI/upload/draw and unchanged RNG. Tools-only scope; accepted352 runtime regressions remain applicable. Physical manager/live clock/media/audio/window/full producer persistence/fresh native checkpoint/video/gameplay acceptance still open. Shipping/checkpoints/GPU unchanged; factory off. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup353Acceptance.json.


### Canonical authored opening manager354 — 2026-10-08

Progress354: same actual SYSTEM4/LOGO-produced records/source/image/font owners joined to canonical range/queue manager and real hidden native device/backbuffer/scratch bootstrap, Begin/End/Present. Ten authored boundary/intermediate clocks compare5898240 pixels exactly against independent direct-raster fade arithmetic, twice. Lazy origins initialize at first captured manager clock1000; pending remains through complete4500+500ms sequence and clears exactly at5000ms. No extra source preparation/RNG. Default hidden-device geometry mismatch corrected via existing native device parameters. Independent oracle A8 alpha mismatch corrected to proven native X8 format; all channels remain exact. Failures, failed compile and excluded stale run retained. Tools-only, explicit synthetic clock/unit-window/outer1/shader0 profile; no physical/live C3 timing acceptance. Shipping/checkpoints/GPU unchanged, factory off. Complete window/private background/live VM dispatch/audio/movie/persistence/fresh native checkpoint/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup354Acceptance.json.


### Native modal/direct movie ownership357 — 2026-10-08

Progress357: batched native modal20F/210/211 and movie ready/pending/interlock/cancellation exports corroborate existing manager ownership. Native20F directly calls689C0 Run, unlike236 delayed68AF0 scheduling. New internal direct Run primitive preserves424/428/42C/430, publishes440/playing only after asynchronous acknowledgment, and retains native ignored HRESULT behavior. Forty-eight checks across six flags PASS twice/.NET and Unity, with captured source/epoch/retirement and overlapping transport guards. Repeated full .NET and fresh pinned Unity suites PASS. Initial Unity had one21.8454ms text-composition sample of16384 (p950.4271ms), exact2048 rendered cases/state; failure retained. Unchanged-source repeat PASS, cause unproved,16.67ms gate unchanged; no full gameplay performance acceptance inferred. Modal20F VM/backend/audio/routing remains unsupported,210/211 framing only. Shipping/checkpoints/GPU unchanged; factory off, no compatibility timestamp synthesis. Complete boot/window/live manager/modal/media/audio/producer persistence/fresh native save/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect357Acceptance.json.


### Native direct movie backend358 — 2026-10-08

Progress358: prepared canonical backend now exposes direct689C0 Run with explicit asynchronous acknowledgment barrier; native presence publishes only after completion, scheduling origin/delay remain0, and manager/frame queries reject partial acknowledgment. Real muted MVB010 callbacks, no fabricated preroll, flags4/6 EOF transparent clear/retained pixels, source epochs and no active upload/grid work PASS in two fresh focused processes, two measured full .NET processes and pinned Unity. Direct movie frame maxima1.6386/2.0209ms .NET and1.9325ms Unity. Initial full second process failed one23.447ms text sample among16384 with2048 exact rendered cases; retained. Added allocation-free text/numeric/composition phase telemetry before rerun; measured text maxima4.8288/8.0536ms .NET and2.6078ms Unity, strict16.67ms unchanged, cause unproved. Modal20F/210/211 VM routing, authentic LOGO/OP/media/audio/cadence and canonical replay remain open. Shipping/checkpoints/GPU unchanged; factory off; no compatibility timestamp synthesis or native save/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeDirect358Acceptance.json.


### Native modal bank/input/cancellation359 — 2026-10-08

Progress359: constructor-empty legacy56E5C modal branch now has an internal owned service preserving captured pre-EOF local768, consuming-input poll, removal only of bit10, ascending0..999 cancellation and one native Sleep0. Partial cancellation acknowledgments retain flags/input/cursor until completion; final bank presence clears/reasserts2000 independently of9F6EC or playing state. Unknown legacy owner rejects before mutation. Backend cancellation tests scheduled/retained flags&5==4, queries fresh StopTime then seeks exact double stop, with no effect mute, stop-minus0.001, extra Run or invented EOF; retirement joins submitted work. Forty-one state/input checks and two real muted MVB010 cancellation/EOF cases PASS in fresh full .NET twice and pinned Unity, zero active uploads/grids. Modal host/render maxima1.9406/2.4391ms .NET,2.0567ms Unity; async acknowledgment gaps separately scoped. Static control batch confirms210 uses69330 graph teardown then surface clear, distinct from69350 forced effects;211 saves current, Stop, resumes through seek plus Run43C. Controls/VM20F/replay remain unsupported. Readable LOGO/OP and OpenMaid consulted; Kamidori numeric evidence authoritative, no Accept/Cancel approximation. Shipping/checkpoints/GPU unchanged; factory off, no native timing synthesis/save/video/gameplay acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeModal359Acceptance.json.


## Point-in-polygon `0x147` (2026-10-13)

Native contract: Codex responses `0efa1bda`, `c5d05f0e` and `d0ecf44d` to request `claude-request-5c96917a`.
- Six operands, progress marker 13.
- Reads N2 (x) and N3 (y) as integers, then N4/N5 as tag-12 local pointers to the encoded X/Y cell arrays, then N6 (count).
- Allocates `8*N6` bytes unsigned; an overflowing request asks for `FFFFFFFF`.
- Decodes the points, then calls `CreatePolygonRgn(points, N6, 2 = WINDING)`.
- On success, `PtInRegion` normalised to 0/1 is written to N1 (encoded tag 9), then `DeleteObject`, then the buffer is freed.
- A NULL region goes to diagnostic `004034E0` and then writes N1 = 0.

Managed: `Sys4Vm.PolygonHit.cs` calls the same GDI functions, so boundary rules come from the OS API, not a reimplementation. It refuses to run (InvalidOperand) on:
- a NULL region, because the diagnostic is unrecovered;
- an allocation request that overflows (every negative count);
- operand tags other than the proven ones (pointer tag 12 for N4/N5, tag 9 for N1).

Synthetic full-VM checks: `Tools/Artifacts/CombatC3Animated/NativePolygonHit524/native-polygon-hit-tests.json` (10 PASS, interior and exterior points, convex and concave). Edge results are recorded but not asserted: left/top inside, right/bottom outside.

Authentic sites: STUDIO.BIN and ARRANGE.BIN only, not on the canonical first-battle route, so there is no authentic-site runtime proof yet.

## String concatenation (`0x193`) — 2026-10-13

**Source.** Codex's exhaustive numeric export of handler `0x0042CA00` (`Doc/Game Systems/Opcodes/ExhaustivePass/Audit1/fresh-export/opcode-193.txt`; dispatch slot `0x9FD4C`).

**Handler steps:**
1. Write progress **7** to `VM+0x58014+0x78*[VM+0x57FA0]`.
2. Resolve operand **3**, then operand **2**, through the shared string-operand resolver `0x00425750`.
3. Call `0x00425D90(&tmp, operand2, operand3)`.
4. Pass `tmp` to the operand-1 string writer `0x0042C600`, the same writer `0x192` uses.
5. Release the three `std::string` temporaries (SSO capacity test at `+0x14` against 16, free via `0x00556960`).

**Later scoped primary evidence (reviewed 2026-10-15).** The original missing-export/inference statement is superseded by the selected normal helper/caller joins in [StringHandlerInlineCleanupJoins](<Game Systems/Opcodes/StringHandlerInlineCleanupJoins-Codex-2026-10-13.md>) and [StringNormalPrefixDispatchJoins](<Game Systems/Opcodes/StringNormalPrefixDispatchJoins-Codex-2026-10-14.md>). The936 profile-expanded prepared caller states establish ordinary192/193 progress, operand order, short concat/writer and inline temporary cleanup under their supplied banks/callees/ABI. Selected short193 cases produce left bytes followed by the right first-NUL extent with no separator. This is conditional byte-state evidence, not complete string/allocator/lifetime/error/native-player fidelity; do not generalize it to unlimited length or allocation failure.

**Managed handler.** `Sys4Vm.TryConcatStrings` reads both sources with the 0x192 operand-text route (integer operands become signed decimal CP932 full-width text) and writes through the 0x192 destination resolver. Operand kinds outside the proven routes fail closed.
- **Synthetic tests:** `Tools/Artifacts/CombatC3Animated/NativeConcat193Tests/native-concat193-tests.json`, probe mode `--native-concat193`, 10 checks. They cover:
  - progress 7;
  - operand 3 resolved before operand 2, shown by the order of unbound-pointer errors;
  - integer and signed text;
  - a destination aliasing both sources;
  - empty unset strings;
  - fail-closed destination and arity.

**Implementation reconciliation (C-019).** Current `TryAssignString` writes progress5 before reading operand2; `TryConcatStrings` writes7, resolves3 then2 and writes destination1. The earlier statement that managed192 omits progress is stale. This source review is not a new runtime test or native verification promotion.

**Still open (C-013/C-019):** legal stream/bank/scratch producers and epochs, full caller/callee/return contracts, remaining operand forms, longer storage/allocation/free/failure behavior and canonical byte-string/lifetime publication. Existing parked investigations remain excluded. Reuse the936 proof rather than repeat smaller fixture projections. The runtime193 comment still describes the original inference; reconcile that comment at the next source-edit boundary, preserving the tested frozen build until its run completes.

## ADV current window `0x80` and window origin `0x198` (Claude658, 2026-10-19)

Static evidence (read-only capstone over `age.exe` `977923a7…`; dispatch registration 004149E4, table base VM `+0x9F700`, cross-check `0x8B`→41D390): `Tools/Artifacts/CombatC3Animated/ClaudeAdvOverflow658Static/`.

- `0x80(v)` → 0041CE30: progress 3; operand 1 (4198D0); VM `+0x14E04` = text `+0x4CC` current ADV layout. Port: `NativeInterfaceMode` delegates to `Sys4NativeAdvLayouts.CurrentSlot` once the canonical ADV owner is attached. Progress write not modelled.
- `0x198(slot,x,y)` → 0041D560: progress 7; operands 3,2,1; text 44F6B0 writes layout `+0xC/+0x10` (window origin) of slot or current, null-checked. Port: applies `SetPosition` when attached; prior "pointer surface" reading superseded (legacy `InputState` record kept as metadata). Progress write not modelled.
- Authentic sites: FELLOW `0x80 7`@0x144, `0x198(7,323,480)`@0x150, `0x80 1`@0x10E4C (exit); CONFIG2 `0x80 7`, `0x198(7,0x29A,0x18F)`.
- Integration: Unity 658F Party action diagnostic places descriptions in the Party bar. Research `OpcodeIndex` row for `0x198` (“purpose unresolved”) belongs to the research workstream and is not edited here.
