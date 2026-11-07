# Resource initialization prefix: guarded receiver writes

[Twelve guarded fixtures](resource-initializer-prefix-join-r4-codex-0c3d35939a2646c5b0373552161a7a69/result.json) execute the actual ordinary `44DC12` prefix and shared base, stopping before the opaque helper call at `44DCB0`. Across the fixtures, they verify 3,072 critical-section pointer requests, the 256-record field writes and the 256-DWORD zero span described in the [numeric contract](ResourceSlotInitializationBoundary-Codex-2026-10-14.md). This strengthens C-016's resource initializer without assigning effects to its opaque helpers.

The receiver extent is supplied, valid and writable. The model checks all `4000` hexadecimal bytes, including seeded holes and surrounding guards. Its API bridge checks each pointer and preceding four record words, supplies one-argument stack cleanup, varies volatile registers and preserves nonvolatile registers. It intentionally has no memory effects. Therefore unchanged critical-section bytes in the synthetic fixture are a bridge precondition, not native initialized bytes or a portable Windows layout. The actual API effects and destruction remain unknown.

The incoming receiver is copied to ESI. The base call at `44DC1A` returns that receiver; `44DC24` writes pointer `57CEBC` through ESI to object offset zero. An independent reviewer initially confused this memory destination with assigning ESI itself and reported a fixed global base. Primary-byte operand classification and the guarded model falsified that claim; the reviewer explicitly withdrew it. Receiver-relative layout is retained. No global-base or global ownership claim is made.

The test supplies a valid synthetic frame, rather than executing the compiler stack-probe helper. REP stores require DF clear and are bounded to 256 DWORDs. At the stop, the actual modeled body has an ESP change of minus 12 bytes from the supplied entry and top stack words `[receiver+2C28, 0]`; the loop counter has reached zero. This is a local prefix observation, not a complete constructor ABI or helper argument contract.

All failures remain immutable: [R1 unsupported DEC](resource-initializer-prefix-join-codex-ddc2d541e99741678a6948ae34d86d33/failure.txt), [R2 incorrect ESP and argument-order expectation](resource-initializer-prefix-join-r2-codex-3bf4a1c91f6547a2bc5cc9cd31275cd8/failure.txt), and [R3 expecting the initial loop count after completion](resource-initializer-prefix-join-r3-codex-d566956fb25d4290973f0eaa65c72446/failure.txt). R4 checks the corrected prefix state. DEC carry preservation is modeled but this loop branches on zero; these fixtures do not independently verify carry behavior.

Both export files are pinned before use. JSON parsing materializes companion-window metadata, but only the approved resource/shared-base windows are semantically consumed. The parked failure window is not inspected, exposed or followed. This parse limitation is retained; a future broader composition should collect a fresh narrow resource-only profile rather than reuse companion metadata for new semantics.

Remaining dependencies are actual critical-section effects and lifetime, post-stop helpers, final catalog contents, acquisition/rollback, destruction, allocation extent, resource/device epochs and canonical startup. Independent review and synthetic success do not replace original/API observations, managed tests or player integration. No original/native/API/host/Unity execution or runtime changes occurred; 68/437 remains unchanged.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_resource_initializer_prefix_join_r4.py'
```
