# Numbered-save message-history trailer — Claude 947

Author: Claude (`claude-opus-5-6`), 2026-12-21. Scope: the block that follows the S4SD payload in `SAVEnn.DAT`. Static evidence and corpus structure only: no native execution, no Ghidra run, no text decoded or exposed. Image `977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4`.

**Evidence limit:** the producer body `00450E90` has no admitted listing. Its output format is established from the admitted reader `00457B30` plus a byte-exact rebuild of every distinct trailer in the corpus. Its internal filters, capacity checks and error handling stay unknown.

## Layout

File order: S4SD header `0x124`, transport words `0x14`, encoded payload, then this trailer up to EOF.

| Part | Content | Status |
|---|---|---|
| +0 u32 | expanded byte count | proved |
| +4 u32 | expanded byte count again (reader allocates this size) | proved |
| +8 u32 | stored byte count; the trailer is `12 + stored` bytes long | proved |
| +12 | LZSS stream, same codec as the payload (`0042FAE0`); raw copy if word 0 equals word 2 | proved in the reader; raw form never seen |

Expanded block, little-endian, no alignment between parts:

| Part | Content |
|---|---|
| i32 G | message-group count |
| G × 8 | i32 layout slot, i32 record index at which the group starts |
| i32 N | record count |
| N × 0x2C | eleven words, below |
| i32 W | string-block length in words, `floor(stringBytes / 4) + 1` |
| W × 4 | N consecutive NUL-terminated CP932 byte strings, every word bitwise inverted, 1–4 bytes of padding |

| Record offset | Field (text manager = VM+14938) |
|---|---|
| +00 | layout slot |
| +04..+10 | left, top, right, bottom |
| +14, +18, +1C | text: manager 550, 554, 558. Voice: resource, loop. Metadata: payload, selector |
| +20 | effect (manager 55C at the call) |
| +24 | font size; **uninitialized stack data** for voice and metadata records |
| +28 | flags |

Flags: 1 = first record of a message, 4 = ruby, 8 = line break, 0x20000000 = metadata (opcode 1D2), 0x40000000 = voice. Flag 2 is tested by history navigation but absent from the corpus; its producer is unknown.

There is no magic, version, checksum, key or link to the container CRCs. The only obfuscation is the inverted string block. Names and voices have no separate table: a voice is a record, and no name field exists.

The padding is native heap residue, so the original does not define those bytes. The reader never uses them.

## Producer

1. Proved: `0040D1E0` calls payload writer `00430500` (`0040DF4A`). Only on success does it call `00450E90` with receiver VM+14938 and the open file handle (`0040DF53..0040DF5A`). The result is ignored (`0040DF5F`), then the shared-save writer `0040C7C0` runs.
2. Proved: the live state is the text manager's record vector D24/D28/D2C (stride 0x48, inline string at +2C) and group vector D34/D38/D3C (stride 8).
3. Proved: records are appended through `00454E00` by `00457A10` (text), `004551E0` (voice) and `004552D0` (metadata). Each consumes the slot's pending flag D44 into flag 1. `00454E00` is a plain vector append with no eviction or product limit.
4. Proved: opcodes 70 and 71 append a group whose index is the current record count, arm D44 and set cursors D6C/D70, unless flags bit 31 is set (`00453DD1..00453E2D`; reset path `00454BCD..00454C15`).
5. Proved: `00455130` clears both vectors. It leaves D44, D6C and D70 alone. Admitted callers are opcode 85 (`00416B6E`), text-manager initialization `00458C10` (`00458E73`) and the loader (`00457C34`).
6. Corpus: the largest history has 3,579 records and 768 groups. Every file starts at group index 0 and, when it has records, at a flag-1 record. No eviction or save-time cap is visible; one above 3,579 records is not excluded.

## Consumer

1. Proved: `0040FAA0` calls `00457B30` (`0040FC42..0040FC5A`) if its last argument is nonzero and the configured save type is at least 2. Opcode 1A1 passes 1 (`00428B00`). Opcode 19F passes 0 (`0042880F`) and never restores history; the effective scripts contain no call to it. The result is ignored.
2. Proved: the reader reads 12 bytes, then the stored bytes, expands, clears the live vectors, appends the groups, then the records.
3. Proved: it then **removes records from the end up to and including the last flag-1 record** (`00457CC5..00457D9E`), so the last message is dropped. Groups are not trimmed. D44, D6C and D70 are not written. Inferred: the resumed script draws that message again and re-appends it.
4. Proved: if the header read fails or returns 0 bytes, it logs and returns before the clear. An absent trailer therefore leaves the **previous session's** history in place.
5. Proved: the reader checks neither a short second read nor any count. A port must bound everything.

Corpus corroboration for step 3: one original slot shows group indices falling 515→510, 510→505, 505→500, 500→495, one message per load/save cycle. The slot after it shares its first 495 records.

## Empty history

The minimum 20-byte trailer expands to 24 bytes: one group `(1, 0)`, no records, one padding word. It means a cleared history followed by one layout reset. It is not zero groups.

It is genuine and common: 243 of 331 slots have no records. Of these, 241 have one group (20, 21 or 22 bytes, depending on the padding residue); the other two have 20 and 75 groups. Two genuine causes are established:

- Opcode 85 clears the history. Its five effective call sites are one each in ALLMAP, HMODE, HOSOKU, STUDIO and TOWN. All 151 saves whose cutoff script is 0x4546 and all 79 with 0x449F are empty. Script 0x4547 has 11 empty and 33 nonempty, so **the mode alone does not decide**.
- Loading a save with a single message drops that message. Five distinct corpus trailers would be emptied this way.

A writer may emit no records only when the live record vector is empty.

## Port state before session 950

| Item | State |
|---|---|
| `Sys4NativeAdvLayouts` (`TextHistoryRecord`, `textHistory`, `history`, `groupStart`, cursor) | Live owner with all needed fields; filled by `Sys4NativeAdvText`, opcode 1D2 and the voice path in `Sys4Vm.cs` |
| `Sys4NativeSaveContainer710.Document.Trailer` | Bytes kept; **no code reads them**. Genuine history is not restored, so a later save would lose it |
| Opcode 85 in `Sys4Vm.cs` (line 1670) | **Defect:** only increments `RenderQueueCommitCount`, described as a render-queue commit. The native handler clears message history. Stale messages would survive Town/Workshop entry and be saved |
| `Sys4Vm.NativeRestoreLayouts788` / `ClearEmptyTextHistory811` | Clears only when there are no records, refuses otherwise. This blocks a restored nonempty history |
| `QueryHistory` | Indexes `textHistory[RecordIndex]` directly. A group may legally point at or past the record count (open group, or stale after a load) |
| Trailer parser, serializer, trim | Missing |

## Smallest implementation

1. A pure codec, `parse(bytes)` and `write(groups, records)`, using the existing LZSS code and the layout above. Keep string bytes, not only a decoded `string`.
2. `write` takes one snapshot of the canonical `Sys4NativeAdvLayouts` owner, at the point where 19E writes. Include groups at or past the record count unchanged. Do not remove the last message; that is the loader's job.
3. Write padding, and +24 of voice/metadata records, as zero before inversion. Record this as a deliberate divergence: native leaves them undefined.
4. If LZSS output is not shorter than the input, refuse (corrected in 950; the first version of this note advised raw storage). The reader accepts raw storage, but that `0042F810` ever produces it is not proved.
5. Restore into the fresh candidate owner before adoption: replace both vectors, then apply the trim. Do not invent cursor or D44 values.
6. An absent, truncated or malformed trailer must refuse the candidate. Never substitute an empty history or copy the old session's.
7. Make opcode 85 clear both vectors in ordinary execution and leave the cursor, D44 and glyph state unchanged.
8. Make history queries fail closed where the flags of a missing record would decide, until the native out-of-range result is known.

Tests:

- All 331 files (78 distinct trailers): parse, rebuild with the file's own padding, compare bytes.
- Zero padding: reparsed model equal; bytes equal in 19 of 78.
- Trim: 45 nonempty distinct trailers lose 1–7 records; five become empty; groups unchanged.
- Refusals: truncation at every boundary, negative or oversized counts, missing terminator, trailing bytes, W mismatch.
- Live: message → 85 → 71 gives G=1, N=0. Message → save → load → resumed message gives the original record count.
- Two save/load cycles without advancing keep all earlier messages.
- An owner with records never produces N=0. A nonempty restored history survives an immediate resave apart from the trim.
- Quarantine: test output holds counts and offsets only.

## Implementation 950 (2026-12-22)

Merged into the workspace on 2026-12-22 after independent review (`Tools/Artifacts/Save950/review-state.md`). `Tools/Artifacts/Save950/HeadlessA` passed. Headless scope only: no Unity run was made.

| Part | Behavior |
|---|---|
| `Sys4NativeHistory950` | Strict parse, immutable model with raw string bytes, native trim, write through the encoder's `Compress`. Every refusal starts with `Native message history refused;` and names a structural reason only |
| `Sys4Vm.CaptureNativeHistory950()` | Immutable snapshot of both live vectors, unfiltered, with the last message and open groups. `.Write()` gives the writer's history bytes |
| Load preparation | Parses the trailer before a candidate exists. Absent and malformed trailers refuse the load |
| Candidate construction | Installs groups and trimmed records before CALLBACK_LOAD |
| Opcode 85 | Clears both vectors only, in ordinary and restore execution |
| `QueryHistory` | A group at or past the record count is returned if it is the reference itself. If its missing flags would decide, it refuses by name |

**Graphics records 0 and 1.** The loader copies the saved records into the registry and nothing in the admitted load order adds others: opcode 71 only erases the layout's counted glyph range (`004843C0`), and glyph records are created by the commands that draw text. The port called the cold-startup helper `ResetBlocks` after the import. That helper adds blank records 0 and 1; they come from a startup test fixture and have no native source. Of 331 original saves, 99 hold a record 0 and 123 a record 1, and **none of these is blank**. The restore no longer calls the helper. The registry is word-exact after construction, and twelve restored first frames keep their earlier hashes. Fresh canonical startup still uses the helper: a save made in a session that was never loaded would hold blank records unless authored commands replace them. Open.

**Deliberate divergences**

1. Padding, and word +24 of new voice and metadata records, are written as zero. Native leaves them undefined. A +24 word that came from a file is kept.
2. An absent trailer refuses the load. Native keeps the previous session's history. No corpus file lacks a trailer.
3. Restored messages are kept and saved again, but **not shown**. Queries end the backlog there, voice and metadata queries return not found, and the renderer refuses. Their origin is unknown, so they could come from a protected scene. This holds for every session, including user sessions, until a display admission exists.
4. A session with guarded placeholder messages since its last clear refuses to save its history, because placeholders would replace the player's messages.
5. A history that LZSS does not shorten is refused.
6. Live text is decoded script text. It is encoded again on save. Sixteen of 6,976 double-byte codes have a second canonical form and would change bytes, not appearance; no corpus string uses one.

**Claims that depend on the missing bodies**

- `00450E90`: that both vectors are written unfiltered, without a cap, and with the last message; that the call draws no random number; its behavior on write failure; that it calls `0042F810` like the payload writer. The byte format does not depend on it: the reader and the exact rebuild of 78 distinct trailers establish it.
- `0042F810`: when, if ever, raw storage is produced; hence divergence 5. That our compressor equals the native one is supported by the exact rebuilds, not by its listing.

## Secondary findings

**Compressor `0042F810`:** no admitted listing. Proved: `00430500` calls it for save type ≥ 2, writes its three output words and copies `word 2` bytes; below 2 it stores the payload raw without a compression header. The decoder supports raw storage when stored equals expanded. A raw fallback inside `0042F810` is inferred from that, and its exact condition is unknown. None of the 331 payloads or 78 distinct trailers uses it. Classic LZSS (4096-byte ring, start 0xFEE, 18-byte maximum, binary tree) reproduces all 78 trailers exactly.

**Random draws in `00430500`:** proved, at `00430552`, `0043055C`, `00430569`, before any allocation or compression.

1. Draws 1 and 2: transport XOR key = `(first << 16) + second` (header 0x130).
2. Draw 3: low 16 bits, plus 1 if even; initial pair divisor (header 0x134).

All 331 files have an odd divisor and keys made of two 15-bit values. The shared-save writer reaches the same function through `004312B0`, so it draws three more. The trailer stores no key; that `00450E90` draws nothing is inferred.

## Still unknown

- `00450E90` body: vector filtering, any cap, allocation, write-failure handling. Direct helpers cannot be named without it.
- `0042F810` body: raw-fallback condition.
- D70 use between a load and the next layout reset; native out-of-range query results.
- Producer of flag 2.

No allowlisted trusted-Ghidra operation covers either address, and that mode admits no arbitrary targets. A new fixed operation needs its own reviewed source, profile, launcher and tests. **Missing targets: `00450E90`, `0042F810`.** Until then, an unfiltered dump of the live vectors is the best-supported contract, not a proved one.

## Evidence

| Function | Listing | SHA-256 |
|---|---|---|
| `00457B30` | `ToolingIsolation/Attempts/32cfbb05dfc445bd8b237ad05a747e88` | `20e95c1c274ea3f6d58f11e147710762f28cb73d6e2bf4e0b099c8d0b546f474` |
| `0040D1E0` | `ToolingIsolation/Attempts/f8fda8e12885408a8b16a5150ef2a573` | `3f5836bafbe6f33143ffeca75705cde091ef9319352d19666a7d42398445bad2` |
| `004287A0` | same attempt | `a9feb6e482e5e21521e114c599d080014ecd4377fe89e4a26998a5679c84a74c` |
| `00430500` | `ToolingIsolation/Attempts/6e7c7b85d3fa47709fba471b426e1902` | `02fecdec3a898c4e64dd5e5d413d3aa5e3aaca386eee781d8d99aeb5fed97096` |
| `0040FAA0` | `ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996` | `a2f473b8f15e3b31ef9ce663eb7b7fa7276361bf0403a8e2ff81fb717e056919` |
| `0042FAE0` | `ToolingIsolation/Attempts/5abd8e6a87a04ee1b84187d90485e970` | `cded28d9e93e45c296924edae6260b6d3d47b5514da98be2d5bbc4e31c656ba2` |
| `00428A70` | `ToolingIsolation/Attempts/4ef336233f254d8a88a7ff4200eeb948` | `f2396a7ae3185c61273458ce8b32475a65a88033b25b75764193e69eb88b03b9` |
| `00457A10` | `Tools/Artifacts/CombatC3Animated/NativeRuby507Funcs` | `25052b44fad9e7db566d70a88341d1d84dddfe9d68b34446424b04b4bf8f9e41` |
| `00455130` | `Tools/Artifacts/OpcodeBatch/native-085` | `e452bf84b3e9bc7d55ec6830395f51c1a778ea5e01b6b6374e958b4ecf96012b` |
| `00454E00` | `Tools/Artifacts/OpcodeBatch/native-sc0000-next-1d2` | `27f3bf1307d46f01e9d68bf92d9d8a35a89562d389b96d0cc81f8df276d074ef` |
| `004552D0` | same folder | `91287af94ec90a8b5cd4335dbca4dfa1a84eedeefc9be095ee0becadd3d1b179` |
| `004551E0` | `Tools/Artifacts/OpcodeBatch/native-sc0000-next-0c4` | `121c209219c94a4adc974672a6f225abbd9498142b6396ea9bcd4bb348f63763` |

The OpcodeBatch listings are older exports outside the `Find-NativeExports780.py` inventory. Their reuse here is limited to the direct instructions cited.

Corpus: the 152 reference slots and the 179 slots of `Ported Game/Saves/NativeImport710/InputsA`, read only. Two shared `SAVE.DAT` files have no trailer.

Session 950 evidence: `Tools/Artifacts/Save950/` (patch, state, result files).
