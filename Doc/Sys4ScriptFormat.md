# SYS4 Script Structure and Startup Trace

## Darkshade source/control leads — not investigated yet

The [reconciliation](DarkshadeReconciliation.md) adds an explicitly provisional [intake](<Game Systems/DarkshadeUninvestigated.md>) without replacing established contracts. New source-model claims include 317 scene filename candidates / 1,794 joined roots; 7,678 selected raw03 sites (3,733 literal / 3,945 dynamic); 3,944 immediate same-pointer bindings plus SYSTEM4's direct global1270 call; and a 92-source literal-only helper closure. See N18–N28 for source profiles, predicate/alias limits, provider/index/description joins and physical-version counts.

These claims are **not investigated yet**. Metadata walks retain possible branches and conditional continuation, not executed call targets or a complete CFG. Additional bank/observer claims (N17), AGERC service linkage (N29), direct raw93/raw09 effects (N30) and external writer/append feasibility (N31) likewise remain candidates. The existing operand order, faults, frame ownership, waits and persistence evidence below stays authoritative.

## Scope and evidence

Clean-room Unity parser/trace milestone completed 2026-08-15. Facts were cross-checked against pinned `Eushully-Decompiler` and MIT-licensed `Eushully-Bin-Editor` opcode research, then validated independently against user-owned files. Runtime contains new C# implementation plus curated interface facts only; no proprietary script bytes or third-party implementation code.

Pinned inputs:

- `patch/GAMESTART.BIN`: 33,364 bytes; SHA-256 `CDDF66A807380568AA97549FC329EE978FFE852A0D1D4D079C9B4457619BB0F5`.
- `patch/SC0000.BIN`: 645,312 bytes; SHA-256 `54D6BC4D8CF85E32903808979D16FF851F10E62F06DCB8AB87BC8076A31C1E30`.

## Confirmed SYS4 layout

All integers are unsigned 32-bit little-endian unless stated otherwise.

- `0x00..0x07`: eight-byte ASCII signature. Both samples contain `SYS4433 `; system version 4, engine build 433.
- `0x08..0x1F`: six local/storage count fields. Exact runtime semantics remain inherited names/assumptions and need VM validation.
- `0x20`: sub-header length; confirmed `0x1C` in both samples.
- `0x24..0x3B`: three `(length, word-offset)` footer-table pairs.
- Header length: `0x3C` bytes.
- Footer byte offset: `0x3C + word_offset * 4`.
- Footer byte end: `byte_offset + length * 4`; confirmed contiguous and file-bounded for both samples.
- Instruction encoding: `opcode`, followed by fixed-count arguments. Each argument is `(type, raw_value)`, eight bytes total.
- Instruction offset/branch address unit: 32-bit words relative to byte `0x3C`.
- Type `2` points to XOR-obfuscated string data; pointer also uses header-relative word units. First string/array pointer can move effective instruction-data end before footer tables.
- Opcode `0x64` argument 2 can reference length-prefixed footer array data.

Parser rejects truncated headers/reads, wrong signature, unexpected sub-header size, zero/unknown startup opcodes, unsupported argument types, out-of-file tables/pointers/arrays, unterminated strings, and instruction/footer overlap.

## Sample metadata

`GAMESTART.BIN`:

- local/storage fields: `1057, 1, 1, 9, 1, 2`;
- tables: `(3, 0x2067)`, `(8, 0x206A)`, `(20, 0x2072)`;
- first footer byte: `0x81D8`;
- effective instruction/data boundary after pointer discovery: `0x7AAC`;
- decoded instructions: 1,284;
- unique startup opcodes: 78.

`SC0000.BIN` header:

- local/storage fields: `7, 1, 1, 6, 1, 2`;
- tables: `(2070, 0x26082)`, `(91, 0x26898)`, `(3374, 0x268F3)`;
- table byte ranges end exactly at 645,312-byte file length.

## Recovered opcode `0x1BB`: `SetTB`

First startup instruction is:

```text
byte_offset=0x3C word_offset=0 opcode=0x1BB argc=1 argument=(type=0,value=0)
```

Clean-room native analysis identifies opcode `0x1BB` as `SetTB`. The handler reads one VM integer argument and accepts only `0` or `1`:

- `SetTB(0)` stores `0x80000000` in the engine TB state;
- `SetTB(1)` stores `0x00000000`;
- every other resolved value takes the native invalid-argument path.

Confidence is high for opcode identity, arity, accepted values, and exact state mutation. Broader gameplay meaning of “TB” remains unknown and is not guessed.

Call-site validation:

- `GAMESTART.BIN`: three literal calls — one value `0`, two value `1`; offsets `0x3C`, `0x67CC`, `0x6C48`.
- `SC0000.BIN`: 2,072 literal calls — 1,036 value `0`, 1,036 value `1`.

At completion of the `SetTB` milestone, authentic startup executed `SetTB(0)` and the following integer `mov`, then stopped at the next unimplemented opcode:

- decoded: 1,284;
- executed: 2;
- TB state: `0x80000000`;
- reason: `UnsupportedOpcode`;
- opcode: `0x1A3` (`string-lookup-set`, provisional descriptive label);
- offset: `0x5C`.

Minimal VM implements deterministic `SetTB`, integer `mov`, arithmetic, bitwise, shift-left, and comparison operations for literal/global/local integer operands. Synthetic tests prove both TB transitions, invalid-value rejection, before/after hooks, and the existing `mov 2`, `add 3`, `exit` result `local[1] = 5`.

## Recovered opcode `0x1A3`: restore current-data integer

Native analysis corrected provisional `string-lookup-set` label. Opcode uses string-formatted keys internally, but payload is integer current/save data:

- one destination argument;
- direct global integer plus global/local integer-pointer destinations;
- key category `3` plus canonical eight-digit hexadecimal global index;
- existing key restores stored value;
- missing key restores `0`.

`GAMESTART.BIN` contains 48 calls: 18 direct globals and 30 local pointers. `SC0000.BIN` contains none. Synthetic tests cover key hit, missing-key zero, bound pointer, and invalid destination. At completion of this milestone, authentic startup restored three direct globals before next stop:

- decoded: 1,284;
- executed: 6;
- current-data restores: 3;
- TB state: `0x80000000`;
- next unsupported opcode: `0x8C` (`jmp`) at `0x94`.

## Recovered opcode `0x8C`: unconditional jump

Native handler uses one resolved signed integer target. Target `-1` preserves fallthrough; other values address instructions as `0x3C + target_words * 4`. Runtime keeps native arithmetic while converting invalid targets into safe `MissingInstruction` traces.

Across `GAMESTART.BIN` and `SC0000.BIN`, all 1,000 calls use literal targets and every target lands on a decoded instruction boundary. Synthetic tests prove forward skipping, `-1` fallthrough, missing target handling, and backward-loop step limit.

Authentic startup now:

- executes jump at `0x94` to `0xBC`;
- executes comparison at `0xBC`;
- decoded: 1,284;
- executed: 8;
- jumps taken: 1;
- next unsupported opcode: `0xA0` (`jcc`) at `0xD8`.

## Recovered opcode `0xA0`: conditional jump

Condition nonzero selects argument 2; zero selects argument 3. Selected `-1` preserves fallthrough; other targets reuse verified header-relative word addressing. Pointer-backed integer conditions are supported through explicit bound pointer maps.

Across both samples, all 1,781 calls use two literal targets, exactly one `-1` sentinel per call, and one valid instruction-boundary target. Synthetic tests cover true pointer condition, false branch, sentinel fallthrough, missing target, and conditional backward-loop limit.

## Recovered integer pointer family `0x61`-`0x63`

Native batch analysis corrected provisional `lookup-array` naming. `0x61` does not load an array value: it binds an integer pointer to base plus signed index. `0x62` subtracts index; `0x63` copies a resolved integer address. Managed addresses retain global/local scope and 32-bit slot arithmetic instead of unsafe host pointers. Pointer reads and writes now dereference either storage scope.

Synthetic batch test covers forward global indexing, reverse local indexing, pointer reads/writes, and cross-scope pointer copy. Authentic startup now:

- decoded: 1,284;
- inline arrays: 82 records / 374 signed integer elements;
- executed: 477;
- current-data restores: 7;
- unconditional/selected jumps taken: 71;
- conditional branches evaluated: 69;
- same-script calls/returns: 1/1;
- maximum call depth: 1;
- next unsupported opcode: `0x1F8` (`create-texture`) at `0x96C`.

## Recovered same-script call family `0x8F`/`0x5`

`0x8F` saves next word offset on context-local 256-entry stack and branches using existing header-relative word addressing. Literal `-1` cancels call and falls through. `0x5` pops matching return offset. Managed VM adds deterministic overflow/underflow failures. Synthetic tests cover normal resume, sentinel fallthrough, and empty-stack rejection.

## Recovered inline integer-array copy `0x64`

Parser materializes footer arrays as immutable signed logical values keyed by word offset. Native random rotate/XOR only protects runtime integer storage; managed representation intentionally normalizes it away. Synthetic tests cover local destination, pointer-backed global destination, empty array, missing source, and malformed footer bounds. Authentic startup copies all 82 records/374 elements.

## Recovered renderer/texture family `0x1F4`-`0x1FB`

VM now owns engine-neutral renderer state: nested atomic-update depth, invalidated layers, texture records, and layer placements. It stores logical state rather than native COM/Direct3D pointers. Create/load replace an existing ID, release removes it, and draw records source geometry plus integer offsets. Unity rendering remains a downstream adapter concern.

Authentic startup now decodes 1,284 instructions, executes 478, creates texture `1` as `1024×576` kind `2`, retains one active texture, and stops safely at unsupported opcode `0x20D @ 0x990`.

## Recovered render-target family `0x20C`-`0x20E`

Engine-neutral renderer state tracks target binds/failures, current target, clear history, and presents. Texture IDs `0..999` must exist. Unsigned values `>=1000` select backbuffer. Missing texture preserves previous target while incrementing failure count. Clear records current target; present records completed renderer flush.

Authentic startup now executes 484 instructions: bind texture `1`, clear once, present once, bind backbuffer, reset batch, then stop safely at `0x23D @ 0x9D0`.

## Recovered transient texture sweep `0x23D`

Zero-argument cleanup releases texture IDs `42..999` inclusive and visits exactly 958 slots. Engine-neutral registry removes existing records only inside range while trace records sweep and visit counts. IDs outside range survive.

Authentic startup now executes 553 instructions with one sweep, one texture load, 12 layer draws, 16 layer invalidations, four calls/two returns, and maximum call depth two. Next unsupported opcode is `0x131 @ 0x6D88`.

## Recovered configuration/bitfield family

`0x131` writes runtime `MesWinAlpha` config into integer destination. Default is `8`; native setter range is `0..16`. `0x135`, `0x136`, and `0x13F` implement 32-bit set, clear, and test with bit indices `0..31`. Managed VM rejects invalid indices before writes.

Authentic startup reads alpha once, executes subtract and shift, reaches 556 instructions, then stops safely at `0x203 @ 0x6DCC`.

## Recovered layer-property family

`0x203` writes a scalar and primary ARGB color at native layer offsets `+0x30`/`+0x60`. `0x202` is active-layer gated, sets the secondary-property dirty flag, and writes offsets `+0x34`/`+0x38`/`+0x4C`/`+0x64`. Negative alpha or RGB inherits that component from current color; explicit alpha clamps to 255. New layer colors default to opaque white.

Authentic startup performs 38 primary-property writes, reaches 1,014 instructions, and stops safely at `0x25 @ 0xAC8`.

## Recovered image-transition family

`0x22`, `0x24`, and `0x25` start native modes 1, 3, and 4. Engine-neutral state retains source/destination IDs, raw and normalized duration, pixel step, native control flags, and suppressed-effect fallback. Durations through 64 use step 16; larger values divide timer count by 16 and use step 1; zero timer becomes one.

Authentic startup performs `0x25(1,2,30)`, releases two temporary textures afterward, reaches 1,023 instructions, and stops safely at `0xB4 @ 0xB8C`.

## Recovered sound-effect channel family

`0xB4(soundId, channel)` loads/plays one of 13 native channels and replaces previous identity. `0xB5(channel)` restarts loaded channel from zero. `0xB6(channel)` stops/releases backend and clears identity. Engine-neutral state preserves lifecycle and counters for later Unity audio adapter.

Authentic startup plays sound `0x3443` on channel 2, reaches 1,024 instructions, and stops safely at `0x109 @ 0xBA0`.

## Recovered mouse/cursor family

`0x108(destination)` writes a two-bit mouse-button mask with the native swapped-button rule. `0x109(xDestination, yDestination)` writes logical game-space cursor coordinates or native unavailable sentinel `(-100000,-100000)`. `0x10A(x,y)` requests a logical cursor move. Display/window conversion stays outside the VM; deterministic input state stores only the normalized contract.

Authentic startup performs one cursor-position query, reaches 1,027 instructions, enters a sixth subroutine, and stops safely at `0xFB @ 0x10E0`.

## Recovered input-callback family

`0xFB(action,target)` registers one of 32 action callbacks. `0xFF` captures held input and begins ascending action scan. `0x100` dispatches one registered target through shared 256-entry subroutine stack. `0x101` flushes edge-triggered input and wait/control state. Managed VM keeps deterministic normalized action masks; Unity/OS polling stays outside interpreter.

Authentic startup registers all 11 action callbacks, reaches 1,038 instructions, and stops safely at `0xCC(50,0x304) @ 0x11BC`.

## Recovered wait/timer-callback family

`0xC8(milliseconds)` uses native short/scheduled split at 10 ms. `0xCC(milliseconds,target)` registers a periodic timer callback; zero duration becomes one. `0xCD` dispatches each due callback through the shared subroutine stack and resets its deadline without clearing the target. Managed runtime advances virtual time and reports `Waiting` instead of blocking the thread.

Authentic startup registers the 50 ms callback, reaches 1,053 instructions at frame 2, and dispatches once by frame 60/1,487 instructions.

## Rectangle hit-test and text-style subset

`0x12E(output,bounds,x,y,rectangles,xOffsets,yOffsets,count)` scans inclusive rectangles from `output+1`; match writes its zero-based index, miss writes `-1`. `0x75(size)`, `0x76(primaryRgb)`, and `0x77(secondaryRgb)` update text style; native stores colors in BGR order. These contracts are now sufficient for authentic `Begin Game` hover to select index 0 and copy its source layer into layer 200 before the next frontier `0x1A5`.

## String footer and text-runtime subset

Type `2` points to footer bytes at `headerSize + wordOffset*4`. SYS4 bytes are XOR `0xFF`, terminated by encoded zero `0xFF`, and decoded as Shift-JIS/code page 932. Types `5`/`11` select global/local string storage; `8`/`14` dereference global/local string pointers. Pinned translated startup has one literal: word `0x1E9C` = `Prologue`.

`0x1A4` stores a text-layout pair. `0x1A5` sets font face from resolved string. `0x1A6` writes native byte-length divided by two. `0x1A7` is comment/no-op. Authentic hover now passes `0x1A5` and stops honestly at `0x2BD @ 0x6698`.

Presentation cluster `0x2BD`, `0x197`, `0x08B`, `0x078` consumes one integer each. Managed execution preserves native font weight (`700/0`), secondary font size derivations (`-n`, `-(n/2)`), and exact offset-named fields `+0x564`/`+0x55C`. Authentic hover passes the cluster and its following `0x1A4`, returns from the local subroutine, then stops at external script call `0x03 @ 0x6718` with script ID `0x44F4`.

`0x03(scriptId)` pushes a separate script frame. Callee starts at `0x3C`, receives fresh local integer/string/pointer stores and subroutine stack, while global stores and engine subsystems remain shared. Native capacity is 40 active contexts. Opcode `0x02` restores the saved external caller; `0x05` returns only within the current script. `0x44F4` resolves through `SYS4INI` ordinal order to `GSMES.BIN`.

`0x07F(destination)` saves current message speed, `0x1B5(value)` sets it, `0x06E(slot,text)` draws resolved text into the selected ADV layout, and `0x06F(slot)` ends a line in that layout. Authentic `Begin Game` hover maps selection to `GSMES` tooltip index `0`, emits translated `Begin the game with the current settings.`, exits through `0x02`, restores the `GAMESTART.BIN` context, and reaches `0xC8 @ 0xC34` with external depth zero.

## Resumable frame execution

`Sys4Vm.Start(script)` initializes one execution context. `StepFrame(limit)` continues from the saved byte offset until the next cooperative wait or terminal condition; it does not recreate stores, stacks, renderer, input, audio, or timer state. Trace data separates per-frame execution from cumulative execution and exposes the next resume offset.

Synthetic regression waits inside a called subroutine, resumes, returns to the caller, mutates preserved locals, and reaches a second wait. Authentic `GAMESTART.BIN` completes two deterministic frames: cumulative 1,053 instructions, 7 instructions in frame 2, second `0xC8(1) @ 0xC34` wait, and resume offset `0xC40`.

## Unity frame host

`GameSession.Tick` applies one `Sys4InputSnapshot`, enforces configured frame/instruction ceilings, and advances exactly one cooperative VM frame. Result status distinguishes `Advanced`, `FrameLimitReached`, and terminal VM stops. Unity `Update` captures physical mouse buttons plus cursor coordinates in 1280×720 legacy stage space; logical action masks remain zero until native key/action mapping is proven.

Authentic bounded smoke reaches frame 60 with 1,487 cumulative instructions and one due timer dispatch, then refuses frame 61. Initialization side effects remain fixed at 82 array copies, 2 texture creates, 11 input callback registrations, and 1 timer registration.

## Begin Game to `UNITECH.BIN`

Mouse activation occurs on release, not initial press. Timer callback first records physical left-down, then next 50 ms callback observes left-up and activates selected control `0`. Startup executes transition controls `0x238(700)`, `0x24E(0x10003)`, `0x21C`, renders a white transition frame, and calls numeric script `0x122`.

`0x122` resolves through global ordinal order to `UNITECH.BIN`, length 6,992, SHA-256 `176822428794FA9853B80D3E4A6A8685651D240B505C88EAE9D0C81A34535569`. Curated parser includes operand facts needed by this document, including `0x63`, `0x1A6`–`0x1A8`, and `0x1B0`. Runtime enters external depth 1; initial frontier was `0x12C @ 0x740`, advanced by lookup milestone below.

`0x12C` creates an integer or string pointer using row-major cell offset `row*width+column`. `0x1B0` copies a contiguous integer-cell block from argument 1 to argument 2. Shared `0x61/0x62` single-axis pointer indexing now supports native string pointers as well as integer pointers. Authentic initialization executes 16 two-dimensional indexes and four copies/44 cells before stopping at `0x192 @ 0xEEC`. Following static call is `0xD1`, resolved by VFS ordinal to `CALCCC.BIN` (`DATA1.ALF`, 3,600 bytes).

`0x192(destination,source)` assigns the resolved string value to a direct or pointed string slot. Authentic execution crosses `UNITECH.BIN` into `CALCCC.BIN` at external depth 2. Pinned `CALCCC.BIN` SHA-256 is `CE198812DD6236DBC104FF99CDBEE005A2DCD633F7233EF9C76CAAE694560824`; its generated inventory contains 17 distinct opcodes.

`0x6C(destination,count)` zero-fills consecutive integer cells. Native stores its encoded-zero sentinel; normalized managed storage writes plain zero. Nonpositive count performs no writes. Five authentic fills initialize 1,044 cells, after which `CALCCC.BIN` returns through `UNITECH.BIN`. Root `GAMESTART.BIN` completes at `0x02 @ 0x6BB8`; external calls and returns both total three, depth returns to zero, `global[0]` becomes `1`, and `global[2]` retains previous state `0`. Next boundary is native host/session dispatch after root completion, not another unsupported SYS4 opcode.

## Root completion and first-scene activation

Root `0x02` uses native return sentinel `-10`: the handler restores the base context, clears the exhausted slot, and returns control to the engine host. Native loader `0x0040E6B0` allocates and zero-initializes new per-script integer/string storage while engine-owned global state remains outside that context. Managed `StartRootScript` mirrors this boundary: globals and subsystem models persist; locals, local pointers, return stack, and external stack start fresh.

The pinned translated first scene is loose `patch/SC0000.BIN`, 645,312 bytes, SHA-256 `54D6BC4D8CF85E32903808979D16FF851F10E62F06DCB8AB87BC8076A31C1E30`. Full interface-fact parsing yields 32,882 instructions, 1,513 unique inline strings, and 134 opcode kinds. Host activation executes `0x1F4 @ 0x3C`, then stops at honest unsupported `0x259 @ 0x40`; active phase is `SC0000.BIN`, globals remain `1/0`, and prior external depth remains zero.

## SC0000 mirrored slot flags

`0x259()` sets current native context progress field to `1`, then zeroes fields 0/4 across two mirrored tables of 1,000 entries with 20-byte stride. `0x258(index,mask)` sets progress field to `5`, resolves mask from argument 2 and index from argument 1, then writes normalized bit 0 and bit 1 to corresponding fields in both tables. Managed state stores equivalent two-bit values in both mirrors and rejects indexes outside `0..999` instead of allowing native memory corruption.

Authentic `SC0000.BIN` performs one reset and 30 sets, all with mask `1`; enabled indexes are `4..11`, `43..58`, and `143..148`. Execution crosses atomic-update begin, executes 32 instructions, and stops at unsupported `0x07B @ 0x29C`. Globals remain `1/0`, external depth remains zero, and phase remains `SC0000.BIN`.

## SC0000 entry-control context

Native `0x07B(targetA,targetB)` stores two evaluated word targets on the active script context and changes its progress field to `5`. `0x1AD` changes progress to `1` and publishes that context as current. Native `0x07C` consumes a pending control-transfer flag, checks the saved script identity, restores the saved instruction pointer, then clears progress and transient fields. SC0000 has `5/2/5` calls respectively; all five registrations resolve the same literal targets to byte offsets `0x1630/0x1740`.

Managed entry-control state follows script-context push/pop lifetime and rejects non-boundary targets without mutation. Synthetic registration/activation/completion and invalid-target regressions pass. Authentic execution now crosses `0x07B @ 0x29C`, enters call target `0x2D0`, executes 39 instructions, and stops honestly at `0x090 @ 0x454`; the suspended subroutine call depth is `1`, registration count `1`, and progress remains `5` for continuation.

## SC0000 mouse regions

`0x090(x,y,width,height,targetA,targetB,targetC)` appends a region to a native fixed 100-record table. Stored bounds are `x,y,x+width,y+height` with native unchecked 32-bit addition; three target words remain attached, match value starts at `-1`, and current script identity becomes owner. `0x097` builds the same rectangle from five arguments and updates first exact match with argument five; absence changes nothing.

SC0000 has 11 creates and six updates. Current authentic route executes six of each, producing match values `0,1,2,3,8,7` with zero misses and owner `SC0000.BIN`. Execution advances from 39 to 75 instructions and stops at `0x094 @ 0x964`, still inside first subroutine at call depth `1`. Both hidden data-discovery modes match.

## SC0000 region lifecycle

`0x094` begins region tracking with timeout `10000`. First activation samples cursor and chooses first inclusive rectangle; later calls refresh tracking only. `0x093` clears live region count and selection/tracking transient fields, then consumes active lifecycle latch or records deferred reset. `0x088(value)` controls related input mode: nonzero requests enable, zero clears native control bit `0x08000000`.

Synthetic tests cover inclusive first hit, active reset, timeout/pending state, latch versus deferred reset, and both control values. Authentic route keeps six records, activates tracking once with no hit, returns from first subroutine, executes entry activation `0x1AD`, and stops at `0x0AE @ 0x18B4`: 80 instructions, call depth zero, entry progress one.

## Logical input host

Native defaults map arrow keys to actions 0–3, Enter to action 4, Space to action 5, and Backspace to action 6. Default mouse slot also produces action 4. Unity adapter supplies matching held/edge masks; no unproven convenience mapping is added.

`GAMESTART.BIN` external dispatcher is exact isolated sequence `0xFF`, `0x100`, `ret` at word `0x421`. Host calls this subroutine only when held action mask is nonzero, pushing current `0xC40` resume point on shared return stack. Authentic confirm dispatches callback target word `0x5F0`, executes 16 instructions in frame 61, and returns at cumulative 1,503. Released frame 62 reaches 1,510 without repeat dispatch.

## Implementation and automated proof

- `Ported Game/Assets/Scripts/Sys4ScriptParser.cs`: header, table, instruction, argument, pointer, and curated startup-opcode parsing.
- `Ported Game/Assets/Scripts/Sys4Vm.cs`: deterministic value store, control flow, renderer dispatch, limits, and structured stop trace.
- `Ported Game/Assets/Scripts/Sys4RenderState.cs`: engine-neutral texture ownership and layer placement model.
- `Ported Game/Assets/Scripts/Sys4TransitionState.cs`: engine-neutral full-screen transition requests and timing.
- `Ported Game/Assets/Scripts/Sys4AudioState.cs`: engine-neutral 13-channel sound-effect lifecycle.
- `Ported Game/Assets/Scripts/Sys4InputState.cs`: deterministic mouse-button and logical cursor state.
- `Ported Game/Assets/Scripts/UnitySys4InputAdapter.cs`: Unity mouse/cursor snapshot translated into legacy stage coordinates.
- `Ported Game/Assets/Scripts/Sys4TimerState.cs`: virtual waits and periodic timer callbacks.
- `Ported Game/Assets/Scripts/GameSession.cs`: parses startup and first-scene documents and performs the proven root handoff.
- `Ported Game/TestArtifacts/startup-script.trace.txt`: first 16 decoded instructions plus confirm/release state; SHA-256 `4A058113ABD77288F5764D527B8AD5BD46573E9BB9B8A79CB8B938DACA83FA08`.
- Diagnostic snapshot SHA-256: `9050B12628A85FB7FF6FC4A829705A75D061397F5484E3B55E03C29049EFC49F`.
- Current first-scene phase snapshot SHA-256: `D260D5A6B9F520405ACB6CB81BC68075F30F002972C1C09FE65E24F7B86FA7CF`.
- Built managed runtime SHA-256: `C8B0D73DC40E4F2CDDBF656CFB7257FCB8273DA22E44E12A8694CD8E275C6FB2`.

Full hidden build/test and no-argument default-data run both pass. Logs contain no C# warnings, errors, exceptions, or test failures.

## Manual novice test

1. Open `Ported Game/Build/`.
2. Double-click `KamidoriPort.exe`.
3. Click `New Game`.
4. Press Enter or click either mouse button. Expect `Last input action: CONFIRM (0X10)` while frames continue and cooperative wait remains healthy.
5. Click `Back to title` and expect title screen.

## SC0000 entry transfer/result

`0x199()` and `0x07C()` share engine-global transfer state while registered targets/progress remain script-context local. First `0x199` saves its sequential resume offset and script identity, sets flags `0x06000000`, and jumps target A. A second `0x199` clears route bit `0x04000000`, retains pending bit `0x02000000`, and jumps target B. `0x07C` accepts only the saved script, restores the saved resume offset, completes context progress, and clears live transfer state. `0x0AE()` is an idle no-op unless the native scheduler has a separate context-resume request; that active branch is not yet modeled.

Synthetic tests cover the complete two-route cycle, missing pending state, wrong identity without mutation, and the idle probe. Authentic SC0000 performs one idle probe, enters a normal subroutine at `0x2650`, and reaches `0x1A8 @ 0x2750` after 88 instructions with call depth one. Phase snapshot SHA-256 is `82017AECEE0E1FD7000355A117AD0C46D3BF2CCE6EA7C729C821A7C9EF9E0688`.

## SC0000 progress marker

`0x1A8()` directly sets current script-context progress to `1`. It consumes no operands and performs no activation/publication side effects. All eight known sites follow `0x1A7` comment metadata, but later operations differ, so label is `set-entry-progress` rather than prior unknown/developer placeholder.

Synthetic proof changes registered progress `5→1` while leaving `0x1AD` activation count zero. Authentic SC0000 reaches `0x0B8 @ 0x2790` after 92 instructions, with one marker, four total string assignments, and call depth one.

## SC0000 BGM reset and entity vectors

`0x0B8()` sets context progress `1`, consumes engine-control bit `0x200` with full pending-fade completion when present, and always resets BGM state. `0x218(entity,x,y,z)` and `0x21A(entity,x,y,z)` set progress `9`, then write primary/secondary entity components through typed destinations; float cells preserve fractional single-precision values, while integer destinations receive numeric conversion. Unresolved entity IDs produce `(0,0,0)`.

Managed entity records remain engine-neutral raw IEEE-754 storage, while VM float cells are a separate typed store. Synthetic lifecycle covers both vector records, missing lookup, and fractional `1.5/-2.25/0.125` float-cell round trip. Authentic path performs one reset plus one read of each vector, then stops at `0x215 @ 0x83E24`: 101 instructions and call depth two.

## SC0000 entity scalar state

`0x215(destination,entity)` reads the entity's active scalar field; absent or inactive entities produce `-1`. `0x216(destination,index)` reads field zero of the engine's five-word scalar table. `0x214(first,second)` swaps complete records when both exist, moves/rekeys the sole record when exactly one exists, and always marks entity state dirty. All three set script-context progress to `5`.

Managed `Sys4SceneEntityState` keeps entity scalar activity explicit and models the native scalar table independently. Synthetic coverage proves present `77`, missing `-1`, table value `33`, two-present swap, exact writes, and counters. Authentic SC0000 performs one missing scalar read, takes its fallback pointer lookup, and reaches `0x217 @ 0x83F34`: 111 instructions, call depth two, and 1,028 2D-pointer indexes.

## SC0000 entity vector writes

`0x217(entity,x,y,z)` writes primary entity vector fields; `0x219(entity,x,y,z)` writes secondary fields. Both set progress `9`, ensure a missing entity record exists, preserve its other vector/scalar fields, and dirty entity state. Current SC0000 coordinate operands are integer globals converted numerically to single precision; managed storage retains resulting IEEE-754 bits for exact `0x218/0x21A` reads.

Synthetic coverage proves existing overwrite, missing-record creation, sibling preservation, `1..6` numeric conversion to exact float bits, dirty marks, and progress. Authentic execution performs one primary create/write and reaches image-metrics query `0x208 @ 0x84090`: 118 instructions, call depth two.

## SC0000 loaded-texture metrics

`0x208(textureSlot,widthDestination,heightDestination)` sets progress `7`, reads dimensions cached by `0x1F9`, then always writes width followed by height. Valid unloaded slots and invalid slots deterministically produce zeroes. It does not inspect an image header directly.

The preceding load references `EV999YA.AGF`. Its archive payload is an untagged legacy ACGF container (zero prefix, type `1`, reserved `0`) and decodes to `1024x576`. `LegacyImageMetadata` supports BMP plus tagged/untagged ACGF header probes; `AgfDecoder` now supports both ACGF container variants. Authentic execution queries `1024x576`, renders the first prologue frame, and reaches `0x242 @ 0x841E8` after 128 instructions.

## SC0000 entity auxiliary and guarded transition reset

`0x242(entity,value)` sets progress `5`, ensures entity existence, and stores raw value in native record field `+0x2D0` while preserving vector/scalar state. `0x243()` sets progress `1` and resets native transition fields `+0x55DFC/+0x55E04/+0x55E08` to `1/0/0` only when `+0x55E0C` bit `2` is clear.

Authentic execution performs one existing-entity `0x242`, returns from nested scene-image helper, and reaches `0x21E @ 0x29F8` after 148 instructions at call depth one. `0x243` remains non-authentic-route synthetic coverage.

## SC0000 triple-entity transform channels

`0x21E/0x21F/0x220` set progress `13/15/13`, ensure operand-one entity, require its active flag, then write distinct link and matrix-input blocks. `0x21E` normalizes three numeric values by exact double `100.0`; `0x21F` stores axis/degrees and computes float radians using exact doubles π and `180.0`; `0x220` stores three direct floats. Inactive records make the transform mutation an exact no-op.

Managed state retains raw IEEE-754 command bits, active/dirty behavior, and complete-record swap ownership. Authentic `0x21E` takes inactive path and reaches `0x21B @ 0x82D20`: 155 instructions at call depth two.

Native entity updater `0x00479170` proves shared record field `+0x34` is start time. First update stores current manager clock. Each channel then uses independent delay/duration fields: scale `+0x3C/+0x50`, rotation `+0x40/+0x54`, translation `+0x44/+0x58`. During active interval it linearly interpolates all 16 matrix floats between base and target; at completion it copies target matrix to base, clears channel timing, and removes active bit only when no channel remains. Unity mirrors this lifecycle with a first-update zero-elapsed latch and 16 ms VM presentation ticks.

## Typed scale presentation

`0x1FD(entity,xPercent,yPercent,zPercent)` uses numeric operands, including literal type `1` and global/local float cells `4/10`, divides by `100.0`, and builds the entity scale matrix at native record `+0x6C`. Integer and float stores never alias. Unity's CPU compositor consumes X/Y scale with nearest-neighbor legacy sampling; zero hides, negative mirrors about the entity origin, and fractional values retain single-precision semantics. Synthetic `37.5/62.5/100` produces exact `0.375/0.625/1.0` bits and a `1.5×` two-pixel source becomes the expected three pixels.

`0x223` is not an interpolation opcode. It owns an eight-field entity composition record. Timed transform targets are `0x21E/0x21F/0x220`; their native updater contract is recovered above.

## SC0000 engine boolean gate

`0x21B(value)` sets progress `3`, normalizes signed integer zero/nonzero to exact `0/1`, and stores it in engine-global field `+0x9D73C`. The field starts at zero and native consumers only test its truth value. Managed state deliberately keeps an offset-based name until gameplay meaning is proven.

Authentic execution writes literal one once and reaches `0x1C7 @ 0x82EB8` after 158 instructions at call depth two. Synthetic execution covers zero, negative, and minimum signed values plus true/false counters.

## SC0000 engine status queries

`0x1C7(destination)` writes whether native control field `+0xA5198` contains bit `0x08000000`. `0x1CC(destination)` writes text-skip latch `+0x7207C`. Both use ordinary SYS4 destination semantics, set progress `3`, and leave source fields unchanged.

Authentic values are control flags `0x408` and latch `0`, so both results are zero. Their OR follows the translated zero branch through a third `0x21C`, reaching `0x224 @ 0x82F20` after 163 instructions at call depth two.

## SC0000 scene-manager object-registry reset

`0x224` has no operands and sets progress one. It selects the engine scene-manager container at `+0x4A884 + 0x418`, recursively releases child chains, frees each top-level node, restores the three sentinel links, and clears the count. The managed registry keeps this offset-qualified interpretation, exposes deterministic cleanup diagnostics, and does not infer an unproven gameplay object type.

Synthetic empty and populated trees pass exact cleanup/free/count/sentinel checks. Authentic SC0000 executes its sole static site six times through a loop, then advances from 163 to 722 instructions and stops honestly at play-BGM `0x0BF @ 0x3418`, call depth one. Both hidden modes pass. The boundary has authentically advanced from `Eushully Presents...` to full white at SHA-256 `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65`; phase SHA-256 is `2C060C5365AFC0766C96BB55B83DF9DBFFFCCBABA627E615FC638F61C35C87C2`.

## SC0000 BGM playback

`0x0BF(bgmId)` sets progress three, consumes pending-fade control bit `0x200`, advances that fade by native argument `100`, and requests loop mode one. Matching ID/mode reuses the active backend. Conditional post-play volume equals `MusicFadeOnVoicePlayingVol * 100` and requires exact settings values `KeepMusicVolume=1`, `MusicFadeOnVoicePlaying=1`, plus offset field `+0x72094=0`. Native defaults are `0/1/50`.

Synthetic tests cover backend start/reuse, fade completion, applied volume `5000`, and all three false gates. Authentic route requests ID five once, starts once, applies no conditional volume under default settings, and reaches `0x1BC @ 0x83D7C`: 935 instructions, call depth four. Both hidden modes pass. Boundary now renders the first world map at SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 is `CCE5309F42FEABE6CC8013B16704B195C56E50F1FA0440E9D73F677988555E4F`.

## SC0000 voice/text playback-state reset

`0x1BC` has no operands and sets progress one. Nonzero manager pointer `+0x14908` requests cleanup of generic audio channel 12, while the pointer survives. Transient fields `+0x14934/+0x7209C/+0x720A0/+0x7208C` always become zero. Channel helper checks manager enabled/live state before backend cleanup.

Synthetic empty-owner and occupied-channel tests pass, including request/success distinction and owner preservation. Authentic route executes two reset sites with zero owner and no channel cleanup, then reaches `0x1BF @ 0x34D0`: 1,062 instructions, call depth one. Both hidden modes pass. World map remains unchanged at SHA-256 `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1`; phase SHA-256 is `07D72CED580FDD0D48EAE3593CAE53D7603185C36403AD8B7BA5DD7596A6AC2C`.

### Voice-playback activity gate (`0x1BF`)

`0x1BF` has no operands and sets progress one. If `+0x72098 & 0x10000` is nonzero, the handler clears the entire source field. It then writes `+0x72094=1` only when the resulting source low bit is clear; otherwise the target survives. Synthetic tests cover sources `0`, `1`, `0x10000`, and `0x10001`. Authentic SC0000 executes one call and reaches `0x072 @ 0x3518` after 1,068 instructions. Both hidden modes pass; boundary/phase hashes are `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1` and `69BB150B7D33F9E84AF2B8001EA05C111E780C0C439FE84628F3747E249D0CDF`.

### ADV text layout slots (`0x06E`, `0x06F`, `0x071`, `0x072`)

The first operand selects a layout. Operand value `0` resolves to the current ADV layout, stored at text-manager `+0x4CC` and selected by `0x080`.

| Opcode | Effect on the selected layout |
|---|---|
| `0x06E(slot,text)` — show text | Resolve the string and draw the text run. `0x1B5` controls message speed separately. |
| `0x06F(slot)` — end text line | Return the horizontal cursor to the line origin and advance the vertical cursor. |
| `0x071(slot)` — reset ADV text layout | Clear the layout's text surface and retained glyph objects, reset its cursor and bounds, and process the message history boundary. |
| `0x072(slot)` — wait for input | Use the layout's wait indicator and handle acknowledgement, skip and auto-advance. The separate `0x071` opcode clears displayed text. |

Kamidori's pinned SYS4433 handlers evaluate and pass the slot to their respective workers. OpenMaidEngine's Ghidra-backed SYS4422 registry documents the corresponding operand roles for that revision. The supplied cross-title comparison reports scenario reset slots of `{1, 2}` in LaDEA and Madou, `{1, 2, 8}` in Sankai, and `{1}` in VERITA and Megami Zero. [Kamidori native evidence](NativeOpcodeEvidence.md#opcode-0x071-reset-adv-text-layout) · [OpenMaidEngine opcode registry](https://openmaid.org/docs/reference/opcodes/)

The census compares the same 317 numbered `SC*.BIN` and `SP*.BIN` names, including append prefixes, in the effective workspace selection and the original ALF reference copies. It checks every BIN hash against its source manifest and cross-checks effective per-script opcode totals against the retained call-site census. [Effective source manifest](../Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv) · [Readable BIN conversion manifest](Readable_BIN_Files/_bin_conversion_manifest.json)

| Opcode | Slot | Original ALF copies | Effective workspace |
|---|---:|---:|---:|
| `0x06E` | 0 | 43,918 | 62,317 |
| `0x06E` | 9 | 304 | 304 |
| `0x06F` | 0 | 43,571 | 61,970 |
| `0x071` | 1 | 43,423 | 43,423 |
| `0x071` | 9 | 43,423 | 43,423 |
| `0x072` | 0 | 43,423 | 43,423 |

The supplied census reported 43,920 slot-zero writes and 43,425 resets per slot. The original workspace copies have two fewer calls in each of those categories. The counts above use effective manifest SHA-256 `bb3fe12c802554ecba0f58873814832b2b63cc85d7103972e0aa0e0e4877eb2c` and conversion manifest SHA-256 `554103c73b84332c0e6236c96200eee9ef52724aa52c3f0698fd15f8143f619c`.

Every slot-9 `0x06E` has the same surrounding sequence. A preceding `0x12C` binds local string pointer 0 (type `14`) into the global string bank at `0x322`, `0x06E` dereferences that pointer, and `0x1B5` follows immediately. In effective `SC0000`, this sequence reaches `0x06E(9,text)` at byte offset `0x88080`. The earlier “empty mode-9 run” wording came from a legacy preview observation. The documented empty literal at `0x3F54` actually uses slot zero. For the slot-9 calls, emptiness depends on the resolved string at runtime. [SC0000 native reveal and wait evidence](NativeAdvText.md#progress506-native-0x72-wait-for-input-caret-and-read-text-database)

From the workspace root, reproduce the metadata-only census with `python -I -S -B Tools/Automation/Check-AdvLayoutCensus.py`.

### Message wait/finalization (`0x072`)

`0x072` takes one evaluated layout slot and sets progress three. Native handler `0x0041C780` combines action bit `0x40`, force field `+0x13DC`, `message_ReadTextSkip`, latch `+0x7207C`, engine flag `0x08000000`, pending playback `+0x7209C/+0x720A0`, auto gate `+0x7208C`, and `message_AutoMessageTime1`. The normal path initializes the selected layout's wait indicator and sets engine flags `0x80000000/0x40000000`. The skip path bypasses initialization and completes text immediately.

Visible runtime treats ordinary `0x072` as a cooperative boundary after initialization. Pending frames execute zero instructions until native message action `0x40`; host scene input maps a fresh confirm edge to that bit, flushes it after one acknowledgement, and resumes after the already-executed opcode. Read-skip and auto paths remain nonblocking. Deterministic analysis mode can retain synchronous execution for existing full-script golden traces.

`Sys4MessagePresentationModel` projects pending text into a Unity-independent legacy-space view: current text, VM BGR color converted to RGB, clamped font size, configuration alpha, acknowledgement marker, and normalized bottom-window geometry. Unity presentation scales this from 1024×576 to the active stage. Geometry/backing remain explicitly provisional until original message-window resource/native placement evidence is recovered; text, style, visibility, and acknowledgement lifecycle come from VM state.

Several `0x06E` calls can contribute text before the next layout reset. The legacy preview retains ordered runs because `LastText` alone loses earlier portions of wrapped lines. Its `Mode` field stores the raw slot operand. The preview's speaker-name heuristic used slot-9 calls in the observed SC0000 blocks, while the native handler sends the resolved run to layout 9.

At message 34 (`0x072 @ 0x5F7C`), current source `0x75` resolves to `CS005AAA.AGF`, a type-2 `440x590` character visual. Layer zero begins with primary alpha zero while the prior workshop backbuffer remains visible. `0x202` supplies the animated secondary ARGB endpoint plus delay/duration fields; `0x203` supplies the primary endpoint. Presentation advances elapsed field `+0x34` in deterministic 16 ms quanta, interpolates primary-to-secondary ARGB, commits the secondary endpoint, and clears animation bit `2`. Smaller external overlays retain an uncleared per-render-state backbuffer for their full lifetime. Render-target `Present` captures immutable layer/texture inputs so later source release does not erase composed evidence. Interactive full-screen transitions likewise block until duration completes and then clear native control bit `0x10` for `0x28` or `0x08` for `0x22/0x24/0x25`; analysis mode stays synchronous for golden traces.

SC0000 contains 1,035 static calls. Authentic route executes six with literal zero, reaches `0x228 @ 0x3A40` after 1,530 instructions, and leaves flags `0xC0000408`. Explicit/automatic hidden modes and synthetic branch tests pass. Boundary/phase hashes are `AF1068319388783A00893D8916EFB391D22207501AF9F9C4CFC78EF7147408D1` and `B1B1EFB12E0EFE2C2935AE65E89B3EB5D8E1266F0844BF347B6B8925D0DF4AE6`.

### Scene world-vector query (`0x228`)

`0x228(status,key,x,y,z)` sets progress eleven. Native handler `0x0042B2E0` searches entity map `+0x4A884`. Missing/helper failure writes integer status one only. Success computes three floats, writes raw component cells X/Y/Z, then status zero. SC0000 has 61 static calls, all five-global-cell form. First authentic call uses key zero and returns status/vector `0/(0,0,0)`, advancing to `0x196 @ 0x3F68` after 2,011 instructions. Both hidden modes pass; white transition boundary and phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `59F001B77E17FDEA2C9B68AEEC47A0FBCB779D919CB6FB3A9898D0CDA9965349`.

`0x196(mode,base,reading)` displays furigana. Native `0x0041D3C0` sets progress seven and evaluates reading, base, then mode; reading is bounded through a 1024-byte temporary. Runtime preserves each call as a structured run. Authentic first call is `(0," "," ")`, after which SC0000 reaches `0xC2 @ 0x40B8` at 2,072 instructions.

`0xC2(targetVolume,duration)` starts BGM-volume interpolation and sets progress five. Normal route marks native fade flag `0x200`: duration `<1000` becomes signed `duration/10` with step ten; duration `>=1000` becomes signed `duration/100` with step one. Suppressed-effects route uses raw duration as step and forces completion. Authentic `(0,2000)` becomes 20 ticks/step one and reaches `0x1CF @ 0x413C` at 2,077 instructions.

`0x1CF(source)` sets progress three and stores the evaluated integer verbatim in native owner field `+0x72098`. It does not perform `0x1BF`'s activity-gate update. SC0000 contains 47 calls, all literal form. Authentic source zero at `0x413C` advances execution to four-operand `0x28 @ 0x51B0` after 4,223 instructions.

`0x28(source,duration,stripSize,direction)` sets progress nine. Direction must be `0..4`. Nonpositive strip size or effects-suppressed flag `0x08000000` displays source immediately and leaves duration unevaluated. Normal direction maps to native mode `direction+8`; modes 8/9 stripe effective width, modes 10/11 stripe effective height, and extent must divide exactly by strip size. Successful setup sets control bit `0x10` and starts duration timer, where zero becomes one. Authentic `(2,15,64,0)` creates twenty horizontal segments and reaches `0x1D2 @ 0x86208` after 4,525 instructions.

`0x223(target,source,field14,field1C,field18,field20,field8,fieldC)` sets progress 17 and evaluates operands `8→1`. Native helper refreshes source-object ownership against current scene manager, ensures target composition record, writes zero to offsets `+0/+4`, then writes `field8/+8`, `fieldC/+C`, `source/+10`, and remaining raw values at `+14/+1C/+18/+20`. SC0000 has one static mixed-mode call at `0x85650`; messages 34–40 do not take that helper branch, but synthetic create/replace/error coverage pins contract for future routes.

`0x1D2(slot,value)` sets progress five and queues a display-slot event only while `SetTB` state is enabled (`+0x5939C == 0`). Disabled state returns before either operand is read. Enabled state evaluates value before slot, resolves helper channel zero to current channel, clears that channel's pending latch when present, and selects event code `0x20000001` instead of `0x20000000`. Managed state preserves ordered event records and requested slot values without guessing renderer ownership. Synthetic normal, pending, gated-unreadable, malformed, and invalid-value cases pass. Authentic adjacent calls queue slot/value pairs `2/1` and `3/0`, then reach `0x1A2 @ 0x86308` after 4,535 instructions. Both hidden modes pass. Shop/interior boundary remains SHA-256 `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89`; phase SHA-256 is `8AB81A6744549B2A6FBD5D88C1B2AE618B4424E1C30040B13C61ACDA944BB78B`.

`0x1A2(source)` sets progress three, reads signed integer first, canonicalizes source address to global index, and inserts/overwrites current-data map category `3`. It is exact store counterpart to `0x1A3`, which now also pins native progress three. Authentic pointer resolves index `0xF5CB4` and stores one. SC0000 advances to `0x07A @ 0x8636C` after 4,585 instructions. Both hidden modes pass; boundary/phase hashes are `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89` and `0AECFA70D1CA4468802B0A42E6E97760AAB34539B86AA33509B7263F35971C95`.

`0x07A(channel,fieldA,fieldB)` sets progress seven, evaluates operands `3→2→1`, resolves channel zero to shared manager current channel, and writes raw pair into selected channel record pointer-relative fields `-0x10/-0x0C`. Authentic `(1,40,28)` produces one write, then SC0000 reaches `0x0C4 @ 0x54D0` after 4,596 instructions. Both hidden modes pass; boundary/phase hashes are `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89` and `476A82FE992ECA3B297BFE4C708635F05E6FA013EB570B7565AFEE234213DCD0`.

`0x0C4(voiceId)` sets progress three and implements voice playback. It updates source field `+0x14934`, conditionally activates BGM voice fade, stores pending ID under text-skip or directly starts channel 12, queues SetTB-enabled event `0x40000000/1` on the current channel, and optionally marks automatic-message field `+0x7208C`. SC0000 has 577 literal sites. First authentic ID 59 directly plays once, fades to 5000, queues one ordinary event, passes four dialogue waits, and reaches `0x0BA @ 0x5774` after 4,762 instructions. Both hidden modes pass; boundary/phase hashes are `1DBEB7F2AEFA81E85EEB662129AD9F86040DEE86ACA6F731EAD4A27310471E89` and `19122BA43E521F59D1A201FA6493145AF705F64127B145B63129B83863D7A0F4`.

`0x0BA(channel)` sets progress three and restarts a loaded SFX channel with loop mode one. It shares `0x0B5` helper path; `0x0B5` supplies mode zero. Valid domain is `0..12`; unavailable manager/backend or missing channel produces no playback mutation. Pending backend state is cleared before restart, loaded sound identity survives, and nonzero mode rewinds the stream at end-of-data. All four SC0000 calls are literal channel nine immediately after loading sound 115. First authentic call advances to `0x1FF @ 0x5DCC` after 5,682 instructions. Both hidden modes pass; boundary/phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `AB69E42CA8D553676C0E5CD8DCD44D33793D0E8A53AF4108CCABDDFA5C79F071`.

`0x1FF(entity,x,y,z)` sets progress nine. It evaluates X/Y/Z numerically to single precision before entity ID, ensures a missing entity record, sets record field `+0x68=1`, writes raw float vector at `+0x16C`, and marks entity manager dirty. SC0000 has 108 calls, all `(global,literal,literal,literal)` type shape. First authentic call targets entity zero with a zero vector and advances to `0x20A @ 0x87FE4` after 6,092 instructions. Both hidden modes pass; boundary/phase hashes are `A8376C9D387486BA64A78866BF23DB208F7C4D241CC70C61BAFC2CE469FD3C65` and `56299D92565D55EFEC01B161103686E1EB2CCF15C2A5FA423724688503FCB881`.
