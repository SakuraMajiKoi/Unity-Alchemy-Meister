# RTN_M006 numeric targeting and destination ranking

This audit recovers the complete 107-instruction numeric body of RTN_M006 from byte word `0x000` through exit word `0x2B3`. It uses the effective archived resource, native operator contracts, an independent raw-tuple interpreter, and a separate equation oracle. Context calls and helper script calls are identity mocks; their input/output banks are supplied by each fixture. No original game, player, save, footer string, or protected content was opened or executed.

## Source identity and reproduction

The Readable script index lists `ALF_ORIGINAL/DATA1/RTN_M006.BIN` as SYS4 ID `0x44C1`, 2,832 bytes, 107 instructions, and unresolved role. Its SHA-256 is `331696EB6E45D18AB443721DD928C3DACA1FEFFD86F4014F84C75454D642ECF9`. The two-argument, 30-second `VfsEntryProbe` resolves ID `0x44C1` to `DATA1.ALF @ 0x4F66B6DB`, same length and hash. The audit pins the BIN, index, opcode manifest, VFS probe, native dispatch/evidence, reusable movement-method and sort audits, and the OpenMaid comparison files. It decodes only the 107 indexed instruction tuples, not footer arrays or strings.

Run from workspace root:

`python "Doc/Game Systems/AI/Method006/audit_method006.py"`

The adjacent `result.json` contains all ten numeric fixtures, raw draws, full sorted candidate vectors, route attempt order, target writes, destination, success flag, and usage cell. It is a static instruction projection, not native execution or live RNG evidence.

## Verified numeric flow

The routine first publishes the actor's coordinate from `G[0x60CE0 + G[0x538C2]]` and `G[0x60D12 + G[0x538C2]]` to `G[0x2A2D95/96]`, then writes `1` to `G[0x2A2D97]`. It computes a signed threshold:

`q0 = s32(G[0x51AFD + 27*y0 + x0] - G[0x16573E + 50*G[0x14D09C] + G[0x14D09D])`

where `x0/y0` are the actor coordinates just read. These are numeric locations and roles only; the authored meaning of the two source tables and selector fields is unknown.

The body calls context `31` and script `0x44BB`, then scans participant indices `i=1..49` in ascending order. A participant passes the visible gates only when `(G[0x53C16+i] & 1) != 0` and the bit at index `G[0x60CAE+i]` in `G[0x5340A]` is **clear**. The bit rule follows the native `0x13F` result (`1` when set), the subsequent equality-to-zero at word `0x85`, and the zero branch at `0x8C`; a set bit skips that participant. This preserves the authored predicate without naming the bit family.

For a passing participant, the body reads `V = G[0x51DD6 + 27*y_i + x_i]`. Signed `V < q` is skipped. Signed `V > q` replaces `q` and clears the packed-coordinate candidate count; `V == q` appends to the current tie set. Consequently the final target list is the ascending-index set of passing participants tied at the greatest `V` that meets `q0`. If the list is empty, the method exits after its first helper boundary without a draw, leaving the actor coordinate in `G[0x2A2D95/96]` and the request cell at one.

Otherwise opcode `0x60` draws once with modulus equal to the final tie count. Its result selects one packed coordinate from the tie list; the routine writes that coordinate to `G[0x2A2D95/96]`, sets `G[0x2A2D97]=1`, then makes another context-31 call and `0x44BB` call followed by a third context-31 call. These three context calls and two script calls are exact raw call sites; the audit does not assign their behavior.

The second scan is row-major: `y=1..G[0x17032]`, then `x=1..G[0x17031]`, inclusive. A cell becomes a route candidate only if both `G[0x51DD6 + 27*y + x] > 0` and `G[0x51AFD + 27*y + x] > 0` (signed tests). Every candidate consumes one opcode-`0x60` draw with modulus 100. Let `V` be the first cell value and `r` that draw. The first stable-sort key is exactly:

`k = s32(0 - s32(s32(V << 16) + r))`

The second key array at local-int `1882` is never written by this body and is zero in a fresh native local frame. Opcode `0x12F` stably sorts logical candidate indices by signed `s32(k + 0)`. The audit reuses the pinned native insertion-sort evidence: lower signed keys precede higher ones, and equal sums retain row-major order. The signed-wrap fixture preserves an important boundary: a value of `32768` with roll zero yields key `INT32_MIN`, while `32769` with roll 99 wraps to a positive key and sorts after it.

For each ranked index, the method unpacks its packed `(x,y)` and publishes to `G[0x2A2DE0/1]`, then calls context `30`. With that helper modeled as identity, it tests `G[0x520AF + 27*y + x]`. Zero advances to the next ranked candidate. Nonzero ends the loop, increments `G[0x62004 + 50*G[0x538C2] + G[0x14D09D]]` with wrapping signed-32 addition, sets `G[0x4289]=1`, and exits. If every candidate is rejected, the last attempted destination remains published and neither success flag nor usage cell changes. An empty route list also leaves success/usage untouched.

The oracle fixtures cover empty target eligibility, set-bit exclusion, threshold equality, a higher value clearing prior ties, random tie choice, a rejected then accepted route, all routes rejected, exact ranking ties retained through three attempts, and signed key overflow. Each raw execution is compared against separate equations for final globals, random bounds/results, all sorted coordinates/keys, and every route attempt. The runner verifies all 107 instruction boundaries and asserts raw tuples at each gate, formula, draw, sort, route, and usage site.

## Native and comparison evidence

Pinned native dispatch maps `0x13F` to `0x0042A7F0`, `0x60` to `0x004276F0`, `0x61` to `0x004277A0`, `0x12C` to `0x00429C80`, and `0x12F` to `0x0042A210`. Native evidence establishes `0x13F` bit extraction, `0x12C` row-major address formation, signed 32-bit arithmetic/comparisons, and `0x60` signed remainder of CRT `rand()` by a nonzero bound (the draw precedes divisor evaluation). The current fixtures use positive nonzero bounds, so no zero-modulus error path is exercised. Existing `audit_sort_rank.py` / `sort-01/result.json` checks the pinned executable's stable signed pair-key sort without launching it.

The M001–M003 projection and result are pinned for reuse of local-frame and sort methodology, but the helper outputs are not composed here. Context 31, context 30, and `0x44BB` remain explicit identity mocks; work/range/acceptance banks are caller inputs. In particular, the three context-31 sites are not collapsed into an assumed helper sequence. A full composition with existing MVSEEK/SETMVWORK/SETROUTE projections could replace these mocks later.

OpenMaidEngine's `name-resolution.md` labels M006 as “nearest-enemy,” describes a movement-bank parameter as an inclusive target-route limit, and says the method filters by a normal-attack bit before randomizing equal-distance ties. Those are cross-reference hypotheses, not evidence adopted here. The raw body verifies a clear-bit predicate at `G[0x5340A]`: if the comparison mask directly represents the proposed normal-attack eligibility bit, OpenMaid's stated set-bit reading conflicts with the Kamidori tuple path. During this investigation, an early exploratory fixture treated a set bit as eligible and produced no target; tracing native `0x13F` through equality-to-zero and the zero-branch showed that interpretation was inverted. The correction is retained here; the audit now tests both set and clear cases from the raw branch. The raw method does not directly reference OpenMaid's proposed movement-bank base `0xF9BB8`; a helper may still supply related policy. This audit therefore does not call the selected rows enemies, factions, attacks, or route-step thresholds.

## Unknowns retained

The semantic identities of `0x51AFD`, `0x51DD6`, `0x16573E`, `0x5340A`, `0x60CAE`, `0x17031/32`, `0x14D09C/D`, `0x62004`, and `0x520AF` remain unresolved here. The exact contracts and mutations of contexts 31/30 and script `0x44BB` are outside the mock boundary; actual MVSEEK/SETMVWORK outputs may change the available cells, and actual SETROUTE may change published destinations or acceptance state. The numeric body alone does not establish why the target list is the intended tactical target, how dimensions are initialized, candidate-array capacity at malformed sizes, or when the success/usage fields reset. OpenMaid source remains a comparison lead and does not settle the polarity contradiction.
