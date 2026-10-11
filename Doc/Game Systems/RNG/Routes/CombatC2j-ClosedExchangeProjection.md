# CombatC2j closed-exchange projection

## Finding and evidence level

The strongest complete exchange-shaped record is a projection, not a recorded full battle route. The C2j artifacts capture one actual managed-VM `BTL → CALCDMG` call and its input snapshot. A separate C3 proof reconstructs three ordered calculation legs from that snapshot in an isolated VM. It projects stored-roll consumption `30, 49, 79, 79, 13, 38`, cursor `0 → 6`, and deltas `6, 1, 6`; the third projected leg reaches target HP zero. Only the first pair is directly observed in the C2j CALCDMG trace: `30, 49`, delta `6`, cursor `0 → 2`.

The C2j snapshot contains seed `2888055511`, phase `10`, draw count `5158`, table row `global-int[0x538C3] = 10`, and order locals `[1, 0, 1, 0, 1]` at `0xFCC..0xFD0` with `0xFD2 = 5`. The six listed rolls are numeric cells at `0x4F9DC + 10*20 + column`. The snapshot does not contain global cursor `0x534D4`; C3 defaults the isolated projection cursor to zero. The C2j call independently observes the first access at zero. Thus the three-leg cursor sequence is reproducible from the fixture but is not a captured full-route cursor trace.

The C2j trace producer `ExchangeCalculationTrace.cs` (SHA-256 `8ba792526dbcaf85d82f9d17f93331e62507a857096f67ac776149b3b054856a`) captures the BTL call at byte `0x5680`, snapshots inputs at CALCDMG byte `0x3C`, records CALCDMG through exit, and checks a clone. Input SHA-256 is `056907de2acfdac780e24006f4d1f9e6bd334b35c2ba9c396689ed6dcc9fbe03`; trace SHA-256 is `439158fce1e226f71a674c0f453e6599e6ab62e62b3c9e35b116cea461618b5f`. Both C3 repeat fixtures have SHA-256 `2cdfcd2f3ca7b14c7237e672dbf9978b79af7e2944066309890cdadade9e08c0`; their producer `ExchangeFixtureProof.cs` is `c31aaad65179e5e82bc5e7d4c284f6edd85fbeb0293c1f651bc26ff18cccda54`. Its scope runs authored CALCDMG, an isolated original-BTL resource region, and authored order logic; it explicitly does not represent a playable battle.

The effective resources were pinned by the sibling `audit_c2j_calcdmg_route.py` using read-only `VfsEntryProbe` calls with no output-file argument and an eight-second timeout, in both game roots. BTL is 86,728 bytes, SHA-256 `8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404` (OriginalLoose); CALCDMG is 22,720 bytes, `d47f30b8afa9ddf5382b73d0dc790a29e7379c8b632336c20c7880460a0f78a9` (OriginalLoose); COMMITBTL is 9,484 bytes, `487a225012c8ce579b956025e579a2cfd43d15073fed29c01a9ec719c1abd8b3` (OriginalArchive, DATA1.ALF offset `0x2DCEE168`). Numeric listing hashes are BTL `c0969d75f545024ae82fc51670905e38c06e7398ee600bf1d6d5ff00c78b71d6`, CALCDMG `81800583c7edeabbe66c99dd9929cea5330948ca31e4591a038bc9b7e848256d`, and COMMITBTL `359b789b9a679bee0e0adecf51f88384cfa97d0119567416ce306ff887f10babd`.

## Ordered observations and native boundaries

| Evidence | Numeric event | What it establishes |
|---|---|---|
| C2j managed trace | BTL byte `0x5680` calls resource `0x3435`; CALCDMG byte `0x4698` reads row 10, cursor 0 (30); `0x46D8/0x46F4` increment and modulo-20 store; byte `0x4898` reads cursor 1 (49); `0x48D8/0x48F4` increment and store | One complete CALCDMG call consumes two prefilled cells. Opcode `0x60` count is zero and RNG state, phase, and draw count remain unchanged throughout this trace. It does not establish who filled those cells. |
| C3 isolated projection | Leg 0 side 1, delta 6, cursor 0→2, actor/target HP 18/6; leg 1 side 0, delta 1, cursor 2→4, HP 17/6; leg 2 side 1, delta 6, cursor 4→6, HP 17/0 | Reproduces the supplied three-leg calculation with six stored values and order `[1,0,1,0,1]`. It is projected from the captured snapshot and defaults missing cursor state to zero. |
| Static BTL / COMMITBTL | BTL byte `0x14C34` calls resource `0x3439` (COMMITBTL), on fallthrough after `eq local-int[0xFEB], global-int[0x1372DA], 0` at `0x14BFC` and `jcc` at `0x14C18` to `0x532E` | The call site is guarded by `G[0x1372DA] == 0`. This is a static branch condition, not proof the call occurred in the captured exchange. |
| Static COMMITBTL | Byte `0x24B0` indexes `G[0x4F9DC]` at row `G[0x538C3]`, stride 20, column `local-int[0]`; byte `0x24DC` uses opcode `0x60` with bound 100 | COMMITBTL contains a 20-cell row producer. No recorded C2j/C3 exchange trace includes its call or refill events, so its ordering relative to the projected CALCDMG legs is unresolved. |

Static byte offsets place the CALCDMG call site at BTL `0x5680` and COMMITBTL at `0x14C34`; this linear listing order does not prove runtime order across BTL branches or loops. No route-wide CRT draw count or exact refill timing follows from these artifacts.

## Numeric table-bank mapping

The numeric BTL operands independently map the relevant cells. BTL byte `0x5908` loads a value from `G[0x3B2BB0]` indexed by `local-int[0]`; byte `0x5924` subtracts the pointer loaded at `local-ptr[3]` from the row state at `local-ptr[1]`. The downstream write at `0x5C74` copies the computed pointer into the destination pointer. Its preceding lookup at `0x5C48` addresses `G[0x545DA]` using row `local-int[0x12]`, stride 3, column 0. So this lastdelta-derived write targets column 0 of the three-column `G[0x545DA]` row; that is the numeric bank binding, without assigning a semantic name to the column.

The revised-value index is computed at BTL byte `0x5B54` as `10 + local-int[0]` into `local-int[0xFEB]`. At `0x5B9C`, `G[0x54062]` is indexed by row `local-int[0x12]`, stride 14, and that computed column. This independently establishes that the revised lookup begins at column 10. COMMITBTL separately indexes `G[0x545DA]` at bytes `0x64` and `0xE8` by rows `G[0x538C3]` and `G[0x538C2]`, stride 3, column 0; bytes `0x23F0/0x241C` address column 2 and write zero. These are raw operand relationships only; they do not label the columns.

## Reproduction

From the workspace root:

```powershell
python "Doc/Game Systems/RNG/Routes/audit_c2j_calcdmg_route.py"
python "Doc/Game Systems/RNG/Routes/audit_closed_exchange_projection.py"
```

The first script verifies effective VFS identities and the recorded CALCDMG trace. The second verifies pinned JSON/source/listing hashes, selected numeric input and typed-operand fields, projected numeric legs, and the BTL/COMMITBTL raw instruction operands. It does not decode descriptive fixture strings or scan protected text. Both are read-only. Expected result: all summary checks pass.
