# M011 cyclic goals and M012 occupied-cell-aware goals

Verified effective archived bodies: M011 ID44C6,3,752bytes/140instructions, SHA-256 `c090337fedc489ad003c976082999dd4011b01e4b3059f29d0b2baab7fd8e81f`; M012 ID44C7,3,200bytes/116instructions, SHA-256 `5992712f8b3f2e5e16d28e16b13abf07894439879dbb8fcd10f745ef34850912`. Indexed script/frontier and numeric OpenMaid references were consulted. The latter's cyclic-waypoint label agrees with the verified role below; its bank5 “path cost/FS limit” label remains less precise than the actual signed step cutoff.

[M011 audit](audit_m011.py), [method11-01](method11-01/result.json):1,728 fixtures. [M012 audit](audit_m012.py), [method12-01](method12-01/result.json):1,152. Both execute complete method tuples composed with pinned MVSEEK/SETMVWORK/SETROUTE and independent equation models. Every global, helper call, candidate draw and route attempt is compared. Reproduce with fresh `method11-NN` / `method12-NN` arguments. VFS probe is pinned/read-only/two-argument; only indexed numerical body bytes are interpreted. No failed run occurred; no runtime/native process is launched.

## M011: ordinal gate and arrival

Let row/entry be G14D09C/G14D09D, cursor G63774[actor], ordinal G17DDDE[row*50+entry]. Continue only if `wrap(ordinal-1)==cursor`. Rule arguments G16573E/G171A8E supply direct goal X/Y.

Arrival is either actor==goal, or an object among49..1 with flag bit1, type6, primary coordinates==goal and alternate coordinates==actor. On arrival scan all50 entries in the selected rule row, taking largest strictly-positive G17DDDE ordinal whose method code G14D09E is11. Start maximum0. If maximum>0, publish cursor=`signed_remainder(wrap(oldCursor+1),maximum)`. Otherwise preserve cursor. Then increment current entry's actor usage G62004[actor*50+entry] with wrap. **Arrival does not publish result1** and has no method-local draw. MVRTN may consequently continue to later rule entries after its own clock/service checks and policy draws, using the advanced cursor; that dynamic policy composition remains unproved.

A zero ordinal can match cursor−1. If all M011 ordinals are nonpositive, the arrival still increments usage while retaining cursor. Entries of other method codes do not contribute to the maximum even when their ordinals are larger. The ordinal−1 and usage overflow cases are explicitly exercised; cursor increment overflow/native division overflow are not separately exercised.

## M011: approach cutoff

If not arrived, MVSEEK mode1 from primary goal; require actor cell gradient nonzero. SETMVWORK retains goal grid, then MVSEEK mode0 recomputes actor reachability. Rule bank5 G18A12E[row*50+entry] supplies cutoff control:

`cutoff = bank5 != 0 ? wrap(actorStepAtActor-bank5) : 1`.

Scan interior row-major cells with **work>0 and actorStep>=cutoff**. This differs from the ordinary strictly-positive actor-step gate. A sufficiently large positive control can admit actorStep0 into ranking; negative control can reject every reachable cell. No positivity clamp is applied to cutoff. Each admitted cell consumes bound100; key is signed wrapped negated `(work<<16)+roll`, stable on ties. Try SETROUTE in order; first nonzero destination route cell publishes result1. Ordinary route success does not change cursor or usage.

Fixtures cover ordinal/cursor match/mismatch and zero/negative pair, current-row max versus other-code decoys, primary/type6-alternate arrival, step controls0/2/−1, movement variants, cap-independent arrival and signed usage overflow. All helpers are complete numerical compositions with scripted rolls, not native CRT execution.

## M012: mode2 goal search

Direct rule X/Y and primary/type6-alternate arrival are the same verified forms as [M005](MovementMethod005.md). Arrival increments usage first, then publishes result1 only if new usage is strictly below the rule cap G1A27CE[row*50+entry]. No ordinal/cursor gate or cyclic update occurs.

Ordinary approach uses **MVSEEK mode2** at the primary goal. Its proven helper behavior copies the half-grid and zeroes active incompatible participants' endpoint cells before searching. The alternate endpoint is an arrival exception; it does not replace the gradient goal. Require actor gradient nonzero, SETMVWORK, then MVSEEK mode0. Positive work/actor-step intersections consume one bound100 per row-major candidate and stable signed key ranking precedes every route attempt. Ordinary success publishes result1 without usage increment.

M012 fixtures cover primary/alternate arrival, caps0/1/2, usage0/INT_MAX, six movement variants and coefficient0/5. They reuse the complete mode2 occupancy behavior in MVSEEK's independent helper model. Authentic actor/goal loadouts, precise control labels, invalid bounds and route-wide policy/service/shared-CRT joins remain unknown.
