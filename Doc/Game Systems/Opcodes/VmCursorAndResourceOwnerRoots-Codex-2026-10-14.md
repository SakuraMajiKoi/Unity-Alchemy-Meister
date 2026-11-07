# Cursor and resource owner initializer roots

A reviewed fixed 2048-byte constructor window `413E50..41464F` adds 439 primary-matched instruction sites. It preserves unresolved successors `41464C` and `4159F3`; neither is treated as a complete function or successful startup boundary. Normal-return ownership remains conditional.

The local receiver audit identifies these initialization roots:

| Receiver calculation | Call site | Target |
|---|---|---|
|ESI+A0700 at4140DD|4140E3|44DBE0|
|ESI+A4748 at4140EC|4140F2|48D370|

Each address calculation falls directly through to its call. There is no additional indexed operand or dereference. The constructor copies incoming ECX into ESI at `413E78`, but connecting later ESI to the original VM depends on preservation across intervening calls and normal control flow. These roots are consistent with the previously used resource receiver M=VM+A0700 and cursor receiver R=VM+A4748; they do not independently establish target types, effects or completed initialization.

The conservative sorted local matcher reports 21 supported assignments among 52 calls. The other 31 are unknown receiver forms. This is neither CFG/dominance nor alias analysis, and unmatched calls do not establish absence. Numeric target identities are not names for allocation/free/error or host operations.

[Independent receiver review](../ToolingIsolation/Reviews/codex-vm-owner-receiver-independent-6bab86e73e814c8f8899a0b8ff21ffce/result.json) confirms both local calculations and explicitly preserves the ESI/callee/control-flow assumptions.

[439-site primary identity](vm-constructor-owners-exact-export-codex-dd74a493f0d947f7b8dcf7f9fc7352a1/result.json), [receiver metadata](vm-constructor-owner-receiver-metadata-codex-8538d9e0160a4039aca25a964a016ce5/result.json), [collection source gate](../ToolingIsolation/Reviews/codex-vm-constructor-owners-independent-c059b89e4a0b4e5dbe3da1e2670e786d/result.json), [21 mocked controls](../ToolingIsolation/Attempts/417c46605da348fb91658e7330b8bf0d/result.json). The initial independent gate interpretation failure is retained separately; its report-output/private-export distinction was clarified before collection.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/verify_vm_constructor_owners_export.py' b6af7a58f0a147ccb98c4a6a608bba30
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/audit_vm_constructor_owner_receiver_metadata.py' b6af7a58f0a147ccb98c4a6a608bba30
```

These primary caller roots support narrowly reviewed initializer collections at `48D370` and `44DBE0`. Constructor effects, cache/growth/spare-storage admission, canonical object epochs, failure and destruction still need independent contracts. No original, native, host/API, Unity, allocator or protected-content execution occurred. Restricted investigations and exhausted reviews remain untouched. C-016 stays partial while these dependencies are pursued.
