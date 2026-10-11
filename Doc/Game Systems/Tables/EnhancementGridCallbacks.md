# Enhancement grid callbacks and RNG boundary

[Base audit](audit_coinit_callback.py), [coinit-02](coinit-02/result.json), [numerical case writes](coinit-02/case-writes.json), [append composition audit](audit_append_coinit.py), [append-coinit-01](append-coinit-01/result.json). Reproduce with fresh suffixes:

```text
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_coinit_callback.py" coinit-03
C:\Python314\python.exe -B "Doc/Game Systems/Tables/audit_append_coinit.py" append-coinit-02
```

Base COINIT4524 effective original loose / Readable ENG_Patched bytes agree at SHA256 `a4a4751a13ea3d6ba3148f0acbffbf4c41897e4c7c1309b1bd1d53039f74d2d8`. Full814 numeric instructions and only explicit opcode64 integer payloads are interpreted.84 item/prestate fixtures agree with a separately extracted guarded decision table for all globals and ordered writes. There are no strings, child calls, opcode60 draws or opcode08 external helpers. Opaque resource IDs are retained numerically; no image or other referenced resource is accessed.

| Global base | Shape | Verified role |
|---|---|---|
|2D2846|scalar|selected item ID passed into callback|
|3D4280|32 callback IDs|CALCARM type2 scan, ascending0..31, nonzero entries called|
|3A0929|scalar|opaque resource ID: reset0 before item decision|
|3A092A|33*33 integers|cleared1089 cells, then item-specific grid rows|
|3A0D6B|17*17 integers|cleared289 cells, then selected sparse metadata writes|

Every base invocation first resets3A0929 and both complete grid regions. Twenty-three mutually exclusive item cases are101,102,111..117,131..137,151..157. Each writes an opaque resource ID and30 integer row payloads of30 cells at first offset34, then stride33. Thus authored rows1..30/columns1..30 are written; remaining border cells retain the preceding clear. Several cases also write selected cells in the second17*17 region. Unknown items leave the resource and both grids0, regardless of supplied previous0/−1/INT_MAX state. Case-write JSON preserves every payload value, destination and word.

The targeted [29-source startup search](coinit-02/startup-origin/result.json) finds exactly one statically resolvable callback-bank write: INIT24542 word7C assigns3D4280=4524. This search excludes computed/indirect/native/append writers; it does not prove slots1..31 are zero.

The pinned append AUTORUN numerical registrations establish slot1=01000231 at word7C, slot2=02000115 at86 and slot3=0300024F at8B. Fresh metadata-only LegacyProbe resolution matches each immutable Readable source and records archive/loose precedence. Effective append1 is root loose `$1$COINIT.BIN`,107 instructions; append2/3 are one-instruction RET bodies. Append1 has three guarded cases118,138,158. It writes grids/resource metadata without the base's initial clear, so it must be composed with the base callback to obtain the tested zero border/default state. Unknown items leave incoming state unchanged in append1; append2/3 always leave it unchanged.

The696-case composition checks eight explicit active/inactive append profiles across all26 selected items plus three unknowns and three prior states. It compares full globals and exact writes. It does not establish actual mount completion, all32 callback values or native scheduling. On supplied profiles with base first and known registered append slots, these callbacks consume no fresh RNG and no stored-roll cursor. Their table writes still precede CALCARM's enhancement evaluation and affect final participant state.

Readable Docs indexes and numeric listings identify caller sites in CALCARM, GAMESTART and ENHANCE. Native arithmetic/index evidence is fresh;64 numeric copying/6C encoded-zero fills reuse pinned native proofs. OpenMaid's generic array-copy/index behavior is a comparison lead, not an authority for grid meanings or Kamidori callback order. “Enhancement grid” is a strong inference supported by CALCARM's225-cell enhancement-flag consumer; displayed labels and resource image contents remain uninspected.

Retained [coinit-01 failure](coinit-01/failure.txt), [source snapshot](coinit-01/audit_snapshot.py): all84 numerical comparisons and startup search completed, then a stale revision-proof source pin failed.02 selects the retained proof matching the unchanged revision source; no expected state or equation changed. No append audit failure occurred. Two exploratory path/glob misses supplied no semantics and did not access target bytes.

Unknown: live callback slots4..31, registration/default ownership, dynamic bank mutations, actual item/loadout reachability and queued/native interleaving. The known four callback bodies now close their own no-draw boundary; they do not close full route-wide RNG.
