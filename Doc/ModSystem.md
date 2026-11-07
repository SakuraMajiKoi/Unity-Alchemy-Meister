# Layer (mod) system

The port loads game files through one priority VFS. `Ported Game/config.ini` decides which optional layers take part. Edit it with `Ported Game/config.py` or by hand, then restart the port; the file is read once at startup.

There are three kinds of layer, loaded in this order. Later kinds override earlier ones, and inside a kind earlier lines win.

| Kind | Built into the game folder | External folder |
|---|---|---|
| **Append** | `Original:APPENDnn`, one per `APPENDnn.AAI` index in `Original Game/Kamidori` | `Ported Game/Append/<name>/` |
| **Patch** | `Original:Patch`, the loose patch files in `Original Game/Kamidori` (here: the English translation) | `Ported Game/Patch/<name>/` |
| **Mods** | none | `Ported Game/Mods/<name>/` |

## Game folder

Each game gets its own subfolder of `Ported Game/Original Game/`. This port loads `Ported Game/Original Game/Kamidori/` (`PortLayerConfiguration.GameDataDirectory`); `--game-data <dir>` and `KAMIDORI_GAME_DATA` still override it. The folder stays read-only input: switching layers only changes what the VFS resolves, never the files.

## Using it

```text
python "Ported Game/config.py"                   show every detected layer and what loads
python "Ported Game/config.py" sync              list newly found layers (built-in on, external off); drop entries whose layer is gone
python "Ported Game/config.py" enable MyFix      enable a layer (mods/MyFix, patch/MyFix... when a name exists in several kinds)
python "Ported Game/config.py" disable Original:Patch   switch the built-in English patch off
python "Ported Game/config.py" enable --every    enable every listed layer that can load (disable --every for the reverse)
python "Ported Game/config.py" all off           master switch: base game only (all on to restore)
python "Ported Game/config.py" up MyFix          raise a layer one place inside its kind (down lowers it)
```

```ini
[General]
Enabled = true              ; master switch: false loads the base game only
[Append]
Original:APPEND01 = true
Original:APPEND02 = true
Original:APPEND03 = true
[Patch]
Original:Patch = true
BetterTranslation = false
[Mods]
MyFix = true
```

`config.py` also converts the first-stage format (`[Mods]` with `Enabled`/`EnglishPatch` plus `[ModFolders]`, written by the former `mods.py`) on its next command; the port itself rejects that format.

### External folders

Every external folder needs an `info.ini` naming the games it applies to:

```ini
[Info]
Name = My translation fix
Games = Kamidori            ; comma-separated Original Game subfolder names
Version = 1.0               ; optional, informational
```

A folder without `info.ini`, or whose `Games` list doesn't include `Kamidori`, never loads. `config.py` shows it with the reason.

What goes inside:
- **Mods:** files under their logical names, e.g. `Mods/MyFix/SC2000.BIN` replaces `SC2000.BIN`.
- **Patch:** the installed patch layout, `patch/<id>` or `<id>`, so a copied translation patch works unchanged. `*.aroduc` files are never resolved, as in native `age.exe` (670).
- **Append:** one or more `.AAI` indexes with their `.ALF` archives (mounted like the built-in ones), plus optional loose files.

## Rules

**What loads:**
- Only listed layers set to `true` load, and only while `Enabled = true`. Layers that exist but aren't listed never load.
- With no `config.ini`, the defaults apply: every built-in append and the built-in patch, no external layer. That's the installation as shipped.
- A `$n$NAME` file belongs to append namespace *n*. It resolves only while an enabled append mounts namespace *n*. Disabling an append therefore also hides every patch or mod file made for it.

**Double loading is refused.** The port won't start, and `config.py` won't enable the layer, when:
- two enabled appends mount the same namespace (the native engine mounts each namespace once, at `engine+0x3028 + namespace*4`);
- an enabled layer is a byte copy of another enabled layer: same relative paths, same sizes and same SHA-256. For example, the English patch copied into `Patch/` while `Original:Patch` is on.

**Errors:** the port refuses to start, with a message naming the file and line, for:
- malformed lines, unknown sections or keys, values that aren't true/false;
- a name listed twice in one section, or a name that isn't a plain folder name or a valid built-in;
- an enabled layer that is missing, has no valid `info.ini` or is for another game;
- the double loading above.

**Lookup order** for every logical name:
1. Mods, in list order.
2. `Ported Game/Remaster`.
3. Patch layers, in list order.
4. Append layers, in list order: an external folder's loose files, then its mounted indexes.
5. Base-install loose files. Only while `Original:Patch` is off; otherwise step 3 covers them.
6. The `SYS4INI.BIN` archive table.

`ResolveNamespaced(id)` implements the native namespaced ID split (resolver `0044EAB0`: top byte namespace, low 24 bits local index). Name overrides still win, as for base ordinals. Since 668, `ResolveNumeric` applies the same split, and canonical sessions with appends mounted (`--canonical-appends`) run native `0x143`, which queues the append autoruns ([DebugFieldMapAppends668](DebugFieldMapAppends668.md)). Ordinary canonical evidence is still base-only.

An explicit `--mods <dir>` argument keeps the historical flat VFS: one mods root plus all loose files, no append mounts, `config.ini` ignored. Probes and test tools use that flat constructor, so canonical evidence never picks up a user's layers.

## What the built-in layers contain

From read-only inventories of the pinned installation:
- `Tools/Artifacts/ModSystem/AppendInventory/append-inventory.json`, probe mode `--append-inventory`;
- `Tools/Artifacts/ModSystem/VfsLooseInventory/vfs-loose-inventory.json`, probe mode `--vfs-loose-inventory`.

**Appends.** `APPEND01.AAI`, `APPEND02.AAI` and `APPEND03.AAI` are namespaces 1, 2 and 3, with 961, 362 and 1,239 entries; each indexes one `.ALF`.
- Every entry name carries its `$n$` prefix, and none overlaps the base table.
- Until this change the port didn't mount them, so 2,445 append entries were unreadable. The other 117 resolved only through loose translated copies.

**Patch (`Original:Patch`).** 788 loose files:

| Group | Files |
|---|---:|
| `patch/` files | 557 |
| Root files replacing a base archive entry | 114 |
| `$n$` files replacing an append entry (all 117 differ from the archived entry: translations, not duplicates) | 117 |
| `*.aroduc` | 0 present |

The remaining 16 loose files are the installation and always resolve: `age.exe`, `agerc.dll`, `*.ALF`, `*.AAI`, `SYS4INI.BIN`, `SYS4RK.BIN`, `README.txt`. Of the patch files, 5 are byte-identical to the entry they replace (`CALCOCC.BIN`, `SC0460.BIN`, `patch/INFO4/7/8.BIN`). That's harmless: the result is the same bytes.

**Why the patch is a separate layer.** The English patch (Aroduc) changes more than dialogue. A supplied analysis (2026-10-13, Dialog8 technical String variants) shows the Scene template call `0x140`. In 265 Scene scripts the patch changed its mode selector `LABEL` and search pattern `J` into `ABEL`/`LAEL`/`LABL`/`AEL` and an empty String. The native dialog then picks a different lookup family. Making the patch optional lets it be compared with, or replaced by, a corrected patch. The port does not repair or reinterpret patch data itself.

**Limitations:**
- Whether `SYS4INI.BIN` and `SYS4RK.BIN` are unmodified base-install files is not established, because no untouched Japanese installation is available. They are treated as base files.
- All canonical startup and route evidence is recorded with the patch on and no append mounted, so patch-off and append-mounted runs have no route or acceptance evidence yet.

## Verification

- `Tools/Artifacts/ModSystem/LayerTests1/mod-system-tests.json` (probe mode `--mod-system`): 48 PASS.
  - Config parsing and rejections.
  - Synthetic Append/Patch/Mods layering: priority, list order, master switch, patch/append off, append-name gating, namespaced IDs, `info.ini` rules, namespace and byte-copy double loading.
  - Real data: the default configuration resolves all 20,143 logical names exactly as the historical VFS, except the 2,445 newly mounted append entries. Every append range lies inside its archive, and the three `$n$AUTORUN.BIN` parse as SYS4. With the patch off, nothing is missing.
  - The blur fallback bounds.
- `Tools/Artifacts/ModSystem/PortConfigTests2/port-config-tests.json` (`python Tools/Automation/Test-PortConfig.py <dir>`): 24 PASS. On a synthetic Ported Game folder, every `config.py` command and refusal matches the port's own verdict (probe mode `--layer-config`), including hand edits `config.py` would refuse and first-stage migration. `PortConfigTests1` holds the earlier failed run, caused by a wrong test expectation after `sync`.

The Unity runtime reads the configuration through `TitleAssetResolver.CreateVfs`. Its startup log line `VFS_READY` reports `append=[...] patch=[...] mods=[...]`.

## Not yet included

- Per-layer options, conflict reports between different layers, scripting hooks and an editor.
- Remaster switches.
- An in-game options screen.
- Append-mounted canonical sessions as the default, which needs a new FIELD reference (668 wires namespaced IDs and the `0x143` autorun queue, opt-in).

Compatibility or robustness fixes, such as the blur-fallback guard in [BlurFallbackGuard](BlurFallbackGuard.md), are meant to become opt-in layers on top of this system.
