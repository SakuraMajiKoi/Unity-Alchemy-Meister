# Pending owner: normal initialization and shared base

The initializer at `48FE90`, rooted by the verified VM constructor call `413F0F` with local receiver expression `ESI+14500`, has a locally complete 35-site graph. Its only direct call is `48FEB9` to `4034C0`. A separately reviewed fixed window recovers all four sites of that shared base. Every instruction range was compared against the immutable native executable; both graphs have no unresolved local edges.

Under successful normal construction, the base returns its incoming receiver and writes `574848` at receiver+0 and `5C7BC0` at receiver+4. The pending-owner body replaces the first field with `583260`, keeps +4, and makes these further writes:

| Relative DWORD | Final value |
|---|---|
|408,40C,410,418,430,434|0|
|414|1|

The numeric pointer identities are preserved without reading their destinations. These writes do not establish field types, allocation extent, ownership, destructor behavior, later mutation, or successful canonical startup. In particular, they do not initialize every byte in the gaps. The same relative VM owner is separately used by `0x0FA`'s pending call to `48FF60`; that worker's effect and failure contract remain unresolved.

[Twelve guarded joins](pending-owner-initializer-base-join-codex-9c7606b85f9c4fe9ba03697f3f977d10/result.json) execute the actual ordinary body from `48FEB4` through `48FEFF` and the complete base. Two receiver addresses, two patterned records and three register profiles form twelve distinct fixtures. Every byte of the supplied 450-hex-byte extent is checked against the field-write oracle. The separate base checks use the same twelve fixtures. [Independent source/oracle review](../ToolingIsolation/Reviews/codex-pending-owner-initializer-independent-80ed113d2a0c4f3d89dcb980eab71861/result.json) found no counterexample to those bounded writes.

The caller frame and pre-body register state are supplied. The child CALL/RET bridge abstracts the return-address push/pop as a net-zero stack transition; it is not complete ABI evidence. Compiler prologue/epilogue, FS/cookie scaffolding, exceptional paths and host/native execution are excluded. The final body EAX is the receiver; frame local -10 retains the receiver and local -4 ends at FFFFFFFF. The stop is before the epilogue at `48FF00`.

The companion input initializer `465F70..46606F` contributes 54 primary sites but stops at a budget edge `466066`. Its calls to `4034C0`, `556A50` and `465540` remain distinct dependencies. The shared base alone does not close input initialization, calibration or lifetime. [Combined initializer identity](input-owner-initializers-exact-export-codex-8071e3b1678341b89b8cc1c813cb9141/result.json) preserves all 89 sites and that boundary; [shared-base identity](cursor088-shared-base-exact-export-codex-5760ec2262b7433eacc47b319fe814cc/result.json) preserves its separate reviewed collection.

```powershell
& C:\Python314\python.exe -I -S -B 'Doc/Game Systems/Opcodes/project_pending_owner_initializer_join.py'
```

This strengthens C-007's owner initialization evidence. Completion still requires the pending worker, input helper contracts, canonical construction/instance epochs, retirement and actual Unity input integration. No runtime or accepted opcode ledger was changed; no protected content or restricted operation was revisited.
