# File structure: documented findings

Compiled from existing workspace documentation. The excerpts below are copied from the linked sources; no new reverse engineering or inferred database/file mappings are included. Historical runtime-status statements retain their original scope.

Inquiry: “Frage, hast du eventuell irgendwas Dokumentiert über die Datei Struktur? Vorallem wo sind Datenbanken, Werte, Quests, Maps, Events zu finden usw?”


## Workspace directories

Source: [.github/workspace.instructions.md](.github/workspace.instructions.md)

- `Original Translated Game/`: immutable reference installation.
- `Ported Game/`: Unity project, port source, tests, documentation for runtime.
- `Ported Game/Original Game/`: user-supplied required original files. No tracked content.
- `Original Save Games/`: read-only native `S4SD`/`S3RT`/thumbnail/config fixtures.
- `Ported Game/Saves/`: only writable runtime save root during port development. Never read or write `%LOCALAPPDATA%`, the original Eushully save location, or reference-save folders.
- `Tools/`: decompilers, SDKs, external repos, format probes, and reproducible scripts. Pin repo commits and retain licenses/notices.
- `KamiModTools/`: supplied legacy utilities; reference only unless task says otherwise.
- `Doc/`: architecture decisions, evidence logs, binary-format specs, opcode docs, trace fixtures, compatibility matrix, and plans.


## Original files: archive index, overrides, and resource IDs

Source: [Doc/VfsAndPrologue.md](Doc/VfsAndPrologue.md)

For logical ID such as `GAMESTART.BIN` or `SO005.AGF`:

1. `Ported Game/Mods/<logical-id>`
2. `Ported Game/Remaster/<logical-id>`
3. translated/original loose candidates under `Ported Game/Original Game/`, with `patch/*.aroduc`, `patch/*`, root `*.aroduc`, then root file
4. indexed range inside original ALF archive from `SYS4INI.BIN`

Every result reports source kind, path, archive offset, and length. Inputs are opened read-only with shared-read access. Logical IDs reject path traversal. Archive ranges are checked against source file length before reading.

Implementation:

- `Ported Game/Assets/Scripts/ReadOnlyVfs.cs`: VFS contracts, precedence, provenance, safe loose/archive reads.
- `Ported Game/Assets/Scripts/Sys4IndexReader.cs`: clean-room S4IC/S4AC index and LZSS reader.
- `Ported Game/Assets/Scripts/GameSession.cs`: `Title` and `PrologueReady` states plus authentic SYS4 resource validation.
- `Ported Game/Assets/Scripts/TitleScreen.cs`: VFS-backed title assets, `New Game`, diagnostic screen, Back navigation, and headless regression.

- `SYS4INI.BIN`: 5 archives, 18,405 index rows, 17,565 case-insensitive unique logical IDs.

- Archive-only probe `CSC002AAA.AGF`: `DATA1.ALF:0x19324B54`, 1,238,926 bytes; read length matched index.

- Loose translated `GAMESTART.BIN` and `SC0000.BIN` correctly override archived base entries.

Opcode `0x1F9` does not receive a filename. Native resolver `0x0044EAB0` treats plain values whose top byte is zero as global `SYS4INI.BIN` entry-table ordinals. Managed `ResolveNumeric` now maps ordinal to logical ID, then re-enters normal VFS resolution so translated loose files and mods still override archived bytes.

`Tools/LegacyProbe` accepts `#0x44F3` or decimal `#17651` and prints ordinal, logical name, archive, offset, and size.


## Append archives and the effective script inventory

Source: [Doc/OpcodeCensus.md](Doc/OpcodeCensus.md)

`Build-EffectiveSys4Corpus.ps1` reconstructs current read-only VFS view without writing game data. It exports `.BIN` entries from `SYS4INI.BIN` and every mounted `*.AAI` index only into generated `Tools/Artifacts/`, then applies actual priority: archive → root loose → root `.aroduc` → patch loose → patch `.aroduc` → Remaster → Mods. Every selected `SYS4` file is decompiled; non-script `.BIN` files stay explicitly listed. The current installation has no Mods or Remaster directory.

**Coverage repair:** prior builder read `SYS4INI.BIN` only. Native `INIT2.BIN` opcode `0x143` queues namespace IDs from `APPEND01.AAI`, `APPEND02.AAI`, and `APPEND03.AAI`. The expanded builder exports 62, 54, and 74 namespaced `.BIN` entries from those indexes. Ninety-two namespaced entries have root-loose overrides; 98 newly selected archive scripts raise the effective script count from 634 to 732. All three local-zero autoruns are now selected with correct provenance. `Test-FullOpcodeCensus.ps1` enumerates current base and mounted indexes read-only and rejects any indexed `.BIN` absent from the selected script or non-script manifest. The census builder derives its analyzed decompiled file set from its manifest, so stale generated files cannot inflate coverage.

- 734 effective `.BIN` logical IDs.

- 732 effective SYS4 scripts: 260 archive, 123 root loose, 349 translated patch loose.

- 2 non-SYS4 `.BIN` files: `SYS4INI.BIN` (`S4IC`) and `SYS4RK.BIN` (`S4RK`).

- `Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv`: selected VFS source and hash per script.

- `Tools/Artifacts/OpcodeCensus/effective-scripts.csv`: decompiled corpus manifest.

- `Tools/Artifacts/OpcodeCensus/effective-call-sites.csv`: per-script opcode counts.

- `Tools/Artifacts/OpcodeCensus/opcode-ledger.csv`: dispatch/catalog/corpus/evidence join.


## BIN scripts: confirmed binary layout

Source: [Doc/Sys4ScriptFormat.md](Doc/Sys4ScriptFormat.md)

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


## Databases, values, quests: what is documented and what is still open

Source: [Doc/GameSystemsChecklist.md](Doc/GameSystemsChecklist.md)

Status labels below: **proven slice** = bounded authentic Unity route with tests; **foundation** = reusable engine support without complete game rules; **open** = no evidenced complete domain implementation; **research** = read-only structural evidence. `Open` does not mean the original feature or data is absent.

| Area | Current evidence | Limit |
| --- | --- | --- |
| VM and state primitives | `Sys4Vm.cs` has script contexts, globals/locals, pointers, calls/returns, timers, deterministic RNG, and state holders for rendering, audio, input, and text. Authentic routes reach VN, ROOM, CONFIG, and FIELD. | No typed complete item/skill/unit/economy/quest owner is evidenced in `Ported Game/Assets/Scripts/`; generic VM globals are not a normalized game model. |
| System | Data and catalog work | Effects, UI, and state work still required | Wiki coverage prompt |
| --- | --- | --- | --- |
| World map, chapter, route, events | Map/stage IDs, chapter flags, character-event predicates, route branches; current VM supports script flags generally. **Open.** | Travel availability, chapter transitions, event order, route lock, endings, and persistence; compare at authored choice boundaries. | [EN routes](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Routes), [JP chapter/route index](https://w.atwiki.jp/kamidori/) |
| Party and character data | Unit identities, recruitment, class, level, HP/SP/FS, stats, affinities, growth, equipment slots. **Open typed model.** | Recruitment/guest/leave behavior, knockout, deployment eligibility, level-up rolls, stat caps, active party and shop assignment. | [EN overview](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister), [JP ally index](https://w.atwiki.jp/kamidori/) |
| Terrain, movement, search | Rendering, one movement route, and pathing scaffolding exist. Terrain metadata and skill grants **open**. | Per-tile FS cost, passability, movement skills, hazards, hidden rooms, harvest/mining, door/chest/key access, control zones, path tie breaks. | [EN gameplay: terrain/gathering](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Gameplay), [JP skill list](https://w.atwiki.jp/kamidori/pages/46.html) |
| Skills: records and acquisition | Skill IDs, categories, ranks, SP/FS cost, targeting, cooldown, acquisition sources and equip limits need a typed catalog. **Open.** | Learn/equip/unequip, passive aggregation, active targeting/AoE, trigger timing, stacking/exclusion and priority, RNG/proc, movement grants, support and combo effects; persist learned/equipped/cooldown state. **Open.** | [JP skill list and effect notes](https://w.atwiki.jp/kamidori/pages/46.html), [EN gameplay: area/weapon skills](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Gameplay) |
| Items: records and inventory | Parse effective consumable, weapon, accessory, clothing, material, furniture, and key-item IDs/records; quantities, prices, restrictions, availability. **Open.** | Gain/spend/stack/equip/use/sell, stat/resistance and skill grants, durability/growth if proven, target selection, battle and field effects, unlock predicates, persistent inventory/equipment. **Open.** | [JP item index](https://w.atwiki.jp/kamidori/pages/38.html), [EN overview](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister) |
| Crafting and recipes | Recipe IDs, ingredients, rank/knowledge gates, unlock sources, outputs, batch quantity, mutation candidates. **Open.** | Material/currency consumption, first-prototype effects, result variation/RNG, inventory output, rank progression, UI and failure paths. | [JP recipe index](https://w.atwiki.jp/kamidori/pages/5.html), [EN gameplay: workshop](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Gameplay) |
| Quests, objectives, arena | Quest IDs/dependencies/rewards/time limits; stage stars/objective predicates; arena entries and rules. Objective overlay has a **proven slice**; domain state **open**. | Accept/advance/expire/turn-in, objective completion/rewards, arena stakes/party rules/rounds, chapter and day dependencies, UI log and persistence. | [EN quests](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Quests), [JP quests](https://w.atwiki.jp/kamidori/pages/37.html), [JP arena](https://w.atwiki.jp/kamidori/pages/132.html) |
| Information/encyclopedia tables | Item, monster, skill, church, card, material-location, recipe and stage indexes named by Japanese wiki. **Open as normalized catalogs.** | Seen/discovered flags, reveal order, lookup/filter UI, source links and persistence; no assumption that a wiki page equals an in-game table. | [JP data index](https://w.atwiki.jp/kamidori/), [EN gameplay: information menu](https://eushully.fandom.com/wiki/God_Catching_Alchemy_Meister:Gameplay) |


## Maps and stages: scripts, selectors, drawing, and terrain assets

Source: [Doc/SrpgRuntime.md](Doc/SrpgRuntime.md)

- Stage selectors: `global[0x378B]=1`, `global[0x428E]=0`, `global[0x428F]=0`.

- Native scheduler target: archived `FIELD.BIN`, ordinal `0x4547`.

- Required bootstrap: execute `INIT.BIN`, then `INIT2.BIN`, snapshot global integer/string stores, and apply them to a fresh gameplay VM before `GAMESTART.BIN`.

- Tutorial dispatch: FIELD's `SCJUMP.BIN` callback sets `global[0xFEC10]=0x7D0`; native ownership is translated loose `SC2000.BIN`, ordinal `0x2D17`.

`FIELD.BIN` is 212,636 bytes and parses through its final `exit @ 0x32ED0`. It immediately consumes the stage/lab/floor selectors and contains calls for contract flags, map entry/rendering, stage clear, sound, input, and battle state. `STAGEREADY.BIN` and `STAGEROUND.BIN` also index stage `global[0x378B]`; they are downstream modules, not substitutes for FIELD root dispatch.

- `SETMAPTEX`, `SETHALLTEX`, `DRAWMAP`, `DRAWOBJ`, and `DRAWCHALL` fully parse and return. `0x249` forwards source/slot/color-key as a mode-1 tiled load in the shared renderer surface bank; `0x230/0x231` forward exact argument payloads to the FIELD renderer state. C1f native verification supersedes the earlier separate-image-bank interpretation; FIELD texture associations now describe presentation metadata. See `Doc/CombatForecastPortrait.md`.

- `DRAWMINIMAP.BIN` (`0x4473`) executes its initialized drawing branch. `0x20B` fills a rectangle and `0x207` blits source/destination rectangles with native operand order; the managed FIELD state records 49 blits on the authentic route.

3. Headless: expose stage title and objective strings initialized by `STINIT2`/`STINIT` (`Guild Test Area`, Victory and three Defeat conditions) through a presentation model.

Texture `83` is archive ordinal `0x4389`, `MP001A.AGF` (500x500 terrain atlas); it is not a render target. Texture `62` is ordinal `0x341B`, `SO011A.AGF`, containing terrain borders and route overlays.


## Known values: objectives, speakers, choices, and initialization

Source: [.github/workspace.instructions.md](.github/workspace.instructions.md)

Presentation reads stage title from runtime global string `0x278`, Victory slots `0x27B..0x27D`, and Defeat slots `0x27E..0x280`; current proven values are one Victory and three Defeat conditions.

`AIM.BIN` is the source of truth for objective crop coordinates, destinations, and `0xC0` dim alpha.

Speaker ownership comes from SC0000 global `0x306D`, with `-1` narration. Names must be extracted from user-supplied `CNINIT.BIN` canonical ID loop, never hard-coded from dialogue, portrait, or voice sample; current pinned IDs are `1=Wil`, `2=Yuela`, `5=Leguna`.

`SC2500.BIN` calls ordinal `0x35`; BUNKI reads options from global strings `0x2263+`, results from integers `0x136F87+`, and writes selection `0x136F86`.


## Event execution: retained workers and scenario dispatch

Source: [Doc/SrpgRuntime.md](Doc/SrpgRuntime.md)

- Root FIELD executes range-color `0x232`, view/vector setup `0x229/0x22A/0x22C`, and completes naturally. Scheduler reads `global[0xFEC10]`; exact selector `0x7D0` enters SC2000 from root without a hardcoded internal jump.

A read-only live original-engine snapshot during FIELD identifies slots `29=ATSEEK.BIN (0x453D)`, `30=SETROUTE.BIN (0x453E)`, and `31=MVSEEK.BIN (0x453F)`.


## Save files and configuration

Source: [Doc/SaveFormat.md](Doc/SaveFormat.md)

- `Original Save Games/神採りアルケミーマイスター/` is read-only evidence copied from the native `%LOCALAPPDATA%/Eushully/神採りアルケミーマイスター` location.
- Unity never writes there and never probes `%LOCALAPPDATA%`.
- Current writable root is exclusively `Ported Game/Saves/`.
- `Ported Game/Original Game/` and `Original Translated Game/` remain read-only.

Inventory captured 2026-08-27: 310 files, 215,144,349 bytes. `SAVE/` contains 154 `.DAT`, 152 `.STH`, and two `.BAK` files.

The user confirms this fixture set includes native configuration and collection progress. That establishes coverage, not a file/layout mapping: `SYS4REG.INI` is the proven configuration file, while ownership of collection initialization markers among `SAVE.DAT`, `RT.DAT`, and slot payloads remains unresolved.

| Fixture | Size | SHA-256 | Proven contract |
| --- | ---: | --- | --- |
| `SAVE/SAVE00.DAT` | 1,104,594 | `AA2655C09D8EC3B4AC2BE2FE44741CD30653821FD61A4CD4879461BB59586234` | Valid `S4SD433F` prefix; 47,666 opaque trailing bytes outside its declared encoded payload. |
| `SAVE/SAVE.DAT` | 1,002,680 | `AEB52FF81B63A0912C6CE0042E665B6FD8ADAA9A8B06E1A10B22B6B57821E7FC` | Shared/system data also starts `S4SD433F`; role still needs native handler proof. |
| `SAVE/RT.DAT` | 341,480 | `A1D299615AA2A2E9549DEB250AFF83959E57D1F5D1D7BA085A4AD37264E22A6E` | Runtime data starts `S3RT433F`; role/layout unresolved. |
| `SAVE/SAVE00.STH` | 248,886 | `78C253C92BCDDFD608F11C79BED5CEFA2B90E199F958AC1DAA44D309C8B41685` | Windows BMP thumbnail, 384×216, 24-bit. |
| `SYS4REG.INI` | 832 | `80572EF02779DE243A612401D857843AABFBE45D4F10687B7D291C409F697F50` | Display, sound bus volumes, message speed/alpha, auto timing, and skip settings. |

`Eushully-Decompiler`, `EushlatorV2`, and `Eushully-Bin-Editor` contain no `S4SD`, `S3RT`, `.STH`, or `SYS4REG` reader/writer. Do not guess layouts from header names. Native import needs handler exports plus cross-slot byte-diff evidence.

- File: `Ported Game/Saves/QUICKSAVE.KPS`


## Additional engine documentation: secondary reference

Source: [Doc/OpenMaidEngineReview.md](Doc/OpenMaidEngineReview.md)

Local reference: `OpenMaidEngine/OpenMaidEngine-develop/`. Read-only. Its author warns that this is a fast-track engine port rather than a byte-matching decompilation, and that opcodes may be wrong. Its `vm-map/opcodes.toml` distinguishes Himegari SYS4422 evidence from Kamidori SYS4433 evidence; do not transfer a Himegari contract without checking our original engine and authored Kamidori scripts.

Pinned local file hashes (SHA-256): `docs/engine-re.md` = `7CD56D04A32872CE3BEF5667C99613C14C4A7C31D9752F7068DBBD8DD97D9A08`; `vm-map/opcodes.toml` = `F8A16011EF6AA79BF04AE3093E1B920DEEE5517D8C4705FCA926596FE75654D7`.


Related local references: [engine-re.md](OpenMaidEngine/OpenMaidEngine-develop/docs/engine-re.md), [opcodes.toml](OpenMaidEngine/OpenMaidEngine-develop/vm-map/opcodes.toml). These are the secondary reference files identified by the source above.


## Three concrete examples already achieved by the port

These examples explain the existing evidence above and the forecast/Engage notes. Modification routes are identified as **plausible** where they follow from the proven VFS and VM architecture but have not been demonstrated as a finished mod. The hexadecimal global indices below address **VM cells**, not byte offsets in a BIN file or native save file.

### 1. First map — Guild Test Area

**What works:** the port reaches the tutorial stage, presents its objectives and map/HUD, supports the documented movement, enemy-turn and map-interaction slice, and opens combat selection. This is the connected first-map example; it is not proof of every terrain rule, stage-clear reward or playable battle/return. The documented selectors are `global[0x378B]=1`, `global[0x428E]=0`, and `global[0x428F]=0`. [Sources: SrpgRuntime](Doc/SrpgRuntime.md), [current coverage](Doc/GameSystemsChecklist.md).

**Where it comes from and how it is ported:** Unity reads the original logical resources through the VFS, executes `INIT.BIN` and `INIT2.BIN`, transfers their initialized integer/string globals into gameplay, and then executes `GAMESTART.BIN`. At the documented scenario boundary, the host selects `FIELD.BIN` (ordinal `0x4547`); FIELD uses the stage selectors and calls the original map/drawing helpers. Its scenario callback `SCJUMP.BIN` sets `global[0xFEC10]=0x7D0`, selecting `SC2000.BIN` (`0x2D17`). `STINIT`/`STINIT2` initialize the documented stage title and objectives; `AIM.BIN` presents them. Unity implements the VM, renderer and input contracts needed to run this authored route. [Source: SrpgRuntime](Doc/SrpgRuntime.md).

| Part of this map | Documented source/location |
| --- | --- |
| Stage selection | Integer globals `0x378B`, `0x428E`, `0x428F` |
| Tutorial scenario/event | `SC2000.BIN`, selected through `SCJUMP.BIN` and global `0xFEC10` |
| Map assembly/drawing | `FIELD.BIN`, `SETMAPTEX`, `SETHALLTEX`, `DRAWMAP`, `DRAWOBJ`, `DRAWCHALL`, `DRAWMINIMAP.BIN` |
| Terrain atlas | `MP001A.AGF`, ordinal `0x4389`, 500×500; FIELD texture slot 83 |
| Terrain borders/route overlays | `SO011A.AGF`, ordinal `0x341B`; FIELD texture slot 62 |
| Title/objective text at runtime | Global string `0x278`; Victory `0x27B..0x27D`; Defeat `0x27E..0x280` |
| Objective presentation | `AIM.BIN`; UI resource `SO009.AGF`, ordinal `0x3430` |

Sources: [SrpgRuntime](Doc/SrpgRuntime.md), [workspace objective evidence](.github/workspace.instructions.md). This identifies the proven script/asset route; it does **not** identify a complete standalone editable grid file or a schema for every tile, spawn and stage record. The gameplay checklist still leaves terrain metadata and full stage catalogs open.

**Where modifications are plausible now:** the established override mechanism can resolve an alternative `Ported Game/Mods/MP001A.AGF` in place of the terrain artwork, or an alternative `Ported Game/Mods/SC2000.BIN` in place of this scenario script. These are candidate override paths derived from the VFS, not tested mods. A terrain-image replacement changes artwork; layout, passability, spawn or objective changes require identifying and editing their actual authored data/writers. The existing research tools document BIN disassembly/reassembly and inline-array inventory, but this map's complete editing schema is not yet documented. Keep original inputs read-only; prepare separate overrides. [Sources: VFS](Doc/VfsAndPrologue.md), [tools](Doc/Toolchain.md), [coverage gaps](Doc/GameSystemsChecklist.md).

**Does this extend to all maps?** the resource lookup, SYS4 parser, VM and FIELD renderer are reusable rather than a separately rebuilt Unity scene for each map. The installed corpus includes 732 effective scripts and mounted append archives. That establishes a route for reading more authored maps/events; it does not prove that all their opcodes, terrain rules, event branches, mounted initialization or outcomes work. Later-map functionality remains an explicit coverage gate. [Sources: OpcodeCensus](Doc/OpcodeCensus.md), [GameSystemsChecklist](Doc/GameSystemsChecklist.md).

### 2. First character with stats — Wilfred

**What works:** Wilfred is the documented player participant, runtime unit index **1**. He appears on the first map, moves through the tested route, and has a readable combat forecast including his name and Iron Hammer action text. The selected actor is `global[0x538C2]=1`; the forecast displays him on the **right**, through `global[0xF29C9]=1`. Actor selection and forecast-side order are different contracts. [Sources: Engage participant evidence](Doc/CombatEngageBoundary.md), [readable forecast](Doc/CombatForecastFonts.md).

| Value in the documented checkpoint/forecast | Wilfred | Proven runtime source |
| --- | ---: | --- |
| Level | 1 | `0x53CDE + 1` |
| Current HP | 18 | `0x545DA + 1*3` = `0x545DD` |
| Current SP | 10 | Recorded participant resource state in the Engage trace |
| Current FS | 17 → 16 | FIELD pending-movement writer at byte `0x1BC80`, global cell `0x545DF` |
| Forecast Hit | 100 | `0xF29D3` |
| Forecast Atk | 9 | `0xF29CD`, absolute-value presentation |
| Forecast Def | 7 | `0xF29CF` |
| Forecast Spd | 7 | `0xF29D1` |

Sources: [Forecast field provenance](Doc/CombatForecastCancellation.md), [Engage resource/movement trace](Doc/CombatEngageBoundary.md). These are values for this observed state. Atk/Def/Spd/Hit are prepared combat-forecast fields; they must not be treated as a complete set of permanent character base stats. The FS reduction is movement cost before battle entry.

**Where it comes from and how it is ported:** the character is represented by the original scripts' initialized and subsequently updated VM banks. `GameSession.StartNewGame` runs INIT/INIT2 and transfers their data globals; the original gameplay scripts then operate on these banks through managed VM contracts. `SELACT.BIN` reads level/current HP by participant index and presents prepared combat values. Character speaker names are separately documented as coming from the canonical ID loop in `CNINIT.BIN`; that speaker-name evidence is not a complete combat-unit database mapping. There is no evidenced complete typed character catalog in Unity yet. [Sources: initialization](Doc/CombatForecastCancellation.md), [speaker catalog](.github/workspace.instructions.md), [domain-model limits](Doc/GameSystemsChecklist.md).

**Where modifications are plausible now:** for a persistent level, resource, equipment or stat change, the candidate target is the original script/table that initializes or recalculates that unit data, supplied as a compatible BIN override under `Ported Game/Mods/`. The documents do not yet pin a complete set of Wilfred's base-stat producer files and columns, so a particular “edit this character database row” instruction would be premature. The known cells above are useful observation points for tracing those writers. Editing a prepared forecast cell would change that temporary field, and a later script may recalculate it; it does not establish a durable character edit or a change to damage rules. The documented BIN tooling supports research toward source edits; no finished character-stat editor or persistent live-stat mod is established here. [Sources: VFS](Doc/VfsAndPrologue.md), [tools](Doc/Toolchain.md), [participant-record limits](Doc/CombatEngageBoundary.md).

**Does this extend to all characters?** the participant-indexed bank reads and script-execution method are reusable. That is the architectural basis for handling other characters without hardcoding each forecast. It does not prove all recruitment, classes, growth rolls, equipment, passive skills, stat caps or persistence; the complete typed unit model remains open. [Source: GameSystemsChecklist](Doc/GameSystemsChecklist.md).

### 3. First enemy with documented stats — Green Putetto

Here “first enemy” means the **first explicitly identified opponent in the documented combat-forecast example**. Earlier notes also record a bat enemy-turn phase, so Green Putetto is not claimed to be the first enemy spawned chronologically. [Sources: forecast participant identity](Doc/CombatEngageBoundary.md), [earlier enemy-turn evidence](Doc/NativeOpcodeEvidence.md).

**What works:** Green Putetto is runtime unit index **10**, selected target `global[0x538C3]=10`. The forecast places it on the **left**, through `global[0xF29C8]=10`, with readable Green Putetto/Tackle text and numeric fields. Its forecast, ordinary-action selection and right-click cancellation are documented; complete playable attack, death, drops, rewards and FIELD return are not established by this example. [Sources: Engage participant evidence](Doc/CombatEngageBoundary.md), [forecast text](Doc/CombatForecastFonts.md), [cancellation scope](Doc/CombatForecastCancellation.md), [numeric exchange scope](Doc/CombatExchangeDryRun.md).

| Value in the documented checkpoint/forecast | Green Putetto | Proven runtime source |
| --- | ---: | --- |
| Level | 3 | `0x53CDE + 10` |
| Current HP | 12 | `0x545DA + 10*3` = `0x545F8` |
| Current SP / FS | 0 / 15 | Recorded target resource state in the Engage trace |
| Forecast Hit | 95 | `0xF29D2` |
| Forecast Atk | 8 | `0xF29CC`, absolute-value presentation |
| Forecast Def | 3 | `0xF29CE` |
| Forecast Spd | 2 | `0xF29D0` |

Sources: [Forecast field provenance](Doc/CombatForecastCancellation.md), [Engage resource state](Doc/CombatEngageBoundary.md). Unit index 10 is this runtime participant; it is not established here as a universal monster-species ID. The displayed attack/defense/speed/hit values have the same prepared-forecast limitation as Wilfred's.

**Where it comes from and how it is ported:** Green Putetto uses the same original-script VM banks and participant-indexed presentation path as Wilfred. The Engage evidence captures identity/class/equipment/stat records with raw addresses and strides, while explicitly leaving some column meanings and the general unit model unresolved. Unity executes the original script requests and presents their resulting state; the evidence does not identify a separately authored Unity Green Putetto asset or a complete exported enemy database. [Sources: Engage record scope](Doc/CombatEngageBoundary.md), [VM/domain scope](Doc/GameSystemsChecklist.md).

**Where modifications are plausible now:** changing this enemy's spawn, species assignment, level or permanent stats requires locating the stage/spawn or unit-definition writer behind these runtime records, then overriding the responsible original BIN/script data through `Ported Game/Mods/`. The evidence does not yet name a proven complete enemy-definition or spawn-table editing schema. A change to this runtime participant's HP or left-side forecast field is an instance/temporary-state change, not proof that all Green Putettos would change. Artwork replacements use the same VFS mechanism, but the exact enemy sprite logical ID is not documented in these cited examples and is therefore not guessed here. [Sources: VFS](Doc/VfsAndPrologue.md), [record limitations](Doc/CombatEngageBoundary.md), [monster/terrain coverage gaps](Doc/GameSystemsChecklist.md).

**Does this extend to all enemies?** the shared participant banks and VM/resource path provide a reusable mechanism. All enemy types, AI branches, status/counter/support rules, damage, death, loot and mounted-content effects still need source-specific coverage and tests. Indexed scripts and one working forecast do not establish full enemy-system parity. [Source: GameSystemsChecklist](Doc/GameSystemsChecklist.md).
