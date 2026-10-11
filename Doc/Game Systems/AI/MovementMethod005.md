# M005: direct-coordinate approach and alternate arrival

Verified complete116-instruction RTN_M00544C0,3200 bytes, SHA-256 `cd57edb4e8ad9f57687f7eb21f591d9c27ecd4cc4f3e7318679b89d983f523c5`; immutable readable archived body matches fresh effective VFS. Script/runtime indexes provide cross-references; OpenMaid exact method/field searches found no matching evidence.

[Audit](audit_m005.py), [1,152-case result](method5-01/result.json). Reproduce from root with `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_m005.py" method5-02`, choosing a new directory. Full raw caller is composed with verified full MVSEEK/SETMVWORK/SETROUTE projections and compared to independently composed helper models. Native operator, stable-sort and fresh-local contracts are reused by pinned identities; no native RNG/runtime execution.

Read target X from G16573E[ruleRow*50+entry], target Y from G171A8E[same]. These are **direct coordinates** in M005, unlike [M004](MovementMethod004.md)'s first argument indexing a point record. If actor already equals the pair, increment wrapped usage and publish result1 only if new usage<cap G1A27CE[same]; then return.

Otherwise scan object IDs49..1 descending. For an object with flag bit1 set, numeric type6, and primary X/Y equal the supplied pair, compare actor coordinates with its alternate G14050E/G140540 pair. A match performs the same arrival count/cap handling and returns. The alternate coordinates are an **arrival exception** here: ordinary gradient preparation still uses the supplied primary coordinate. Displayed object/type labels are unresolved.

For ordinary approach set origin to supplied target and mode1, invoke MVSEEK9999 gradient. If actor cell is zero, return. SETMVWORK copies/filters that goal grid, then a second MVSEEK (mode now0) recomputes the actor-limited grid without replacing the retained goal work grid. Gather interior cells with **positive** values in both grids, row-major y then x. Each candidate consumes bound100 once; key=`wrap32(-wrap32((goalWork<<16)+roll))`. Stable ascending signed key sort determines route-attempt order; ties retain row-major order. Attempt SETROUTE until the destination route cell is nonzero, then result1. Ordinary route success does **not** increment rule usage.

1,152 cases cover primary/alternate arrival, flag/type gating, terrain/capability variants, two usage values including overflow, caps0/1/2 and occupied-cell coefficient rejection. Every global, helper sequence, candidate draw and attempted destination agrees. Multiple matching object records, invalid coordinate arguments, broader capacities and native error paths remain outside fixture coverage. No new failure occurred.

Direct draw order matches M004 after ordinary preparation: all candidate rolls precede sorting/routing, while arrival/unreachable/empty branches draw nothing. MVRTN's preceding probability roll and FIELD's downstream movement publication remain separate boundaries.
