# Opcode 088: field writes and cursor-flag boundary

The registered neighbor `0x088` is rooted at `41D250` by primary-verified constructor assignments. A reviewed fixed window yields a locally complete 20-site handler. This window contains no direct write to the cursor constraint flag `VM+462C` and no call to the raw store candidate `48CFA1`. That observation closes this particular neighbor hypothesis; it does not locate the flag's positive writer or establish global absence.

The handler publishes progress 3 at `VM+58014+120*frame` before calling `4198D0` with selector 1. On normal helper return it copies the entire returned DWORD into both `VM+13DC` and `VM+59388`. A nonzero value writes 1 to `VM+71F20`; zero clears only bit `08000000` of `VM+A5198`. The other branch-specific field retains its previous value. There is no Boolean normalization of the mirrored DWORDs in this caller.

[108 prepared caller fixtures](opcode088-caller-codex-db3099ceaf2b4c17b7779f35359bb796/result.json) check six returned DWORDs, three frames, three previous field values and two register profiles. Eighteen zero and ninety nonzero cases take the respective return sites. Guarded neighboring bytes, including `462C`, remain unchanged. [Independent numeric source/oracle review](../ToolingIsolation/Reviews/codex-opcode088-caller-independent-2f488417caa84a3a978dddbc0c71f139/result.json) confirms the fields, 120-byte frame calculation, branch behavior and fixture uniqueness.

The reader return and RET4 cleanup are supplied bridges. Reader side effects could affect other fields; they are not excluded by caller-only guards. The caller model stops before the final RET pops its return address. This is neither complete helper ABI nor native execution evidence.

The Readable opcode index calls this opcode `set-message-skip`. OpenMaid uses that name and revision-unscoped historical label `u0041B290` for a Boolean service adapter; its separate catalog record `u0041D250` describes catalog opcode BB. Neither external label establishes this native address's semantic purpose. The native registration establishes 088→41D250; consumer tracing must establish the field meanings and service timing.

[One authored numeric site](startup-opcode088-authored-codex-ecff780cff204a949f728928cef8d77d/result.json) matches fresh translation-profile `SC0000.BIN` bytes to the immutable conversion source/output hashes. Only opcode, operand tag and scalar payload at byte B9C are recorded; no scene text, imagery or voice was decoded or exposed. Enabled mods, remaster overrides, actual session VFS and reachability remain unknown. Retained corpus counts were not refreshed or promoted.

[24-site collection identity](cursor088-shared-base-exact-export-codex-5760ec2262b7433eacc47b319fe814cc/result.json), [registration proof](cursor-neighbor088-registration-codex-4f56cf03ad58417cb99367ce1dc08b17/result.json), [collection source/control review](../ToolingIsolation/Reviews/codex-cursor088-shared-base-independent-f8ec0b4a7a2340ceaf855c68743460f2/result.json). The collection's other four sites establish the separately documented [shared pending-owner base](PendingOwnerNormalInitialization-Codex-2026-10-14.md).

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_opcode088_caller.py'
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_startup_opcode088_authored.py'
```

C-018 still needs a primary-backed positive flag setter, its callers, value domain, receiver ownership and timing. C-016's cache/growth initialization and resource lifetime remain separate. Restricted operations, parked arithmetic and exhausted reviews were not retried; runtime and accepted ledger files were untouched.
