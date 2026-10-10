# Parsed setup and allocated transform ownership — 463

Actual native info initialization and setup parser (`5483D0 → 548740`) produce the owned graph. Explicit identification prerequisites set block sizes 256/2048, matching the frozen398 constructor domain; these are labelled fixture values, not recovered live game defaults. Channels 1/2/3, residue types 0/1/2 and object counts 1/2 yield 36 cases across nearest24/53 profiles.

Native MDCT `54FB10` now calls actual guarded allocation callbacks instead of receiving prepared output arrays. Each call allocates its bit-reversal bytes first, then its coefficient bytes. Native window `54F880` allocates and zeroes its own coefficient array. All coefficient/permutation bytes match pinned public1.0; scalar fields, callback counts, allocation kind/count/width/order and exact free order also have independent models. Native `550470` clears the constructed MDCT, then native setup cleanup `548410` releases the parsed graph. Every allocation retires once; full record zeroing, input immutability, guards and FPU/DF controls are checked.

**Agent test: PASS twice — 36 cases, 2,275,920 compared bytes per run.** Output hash `D9B2752D644F870F8E86F3327DA6DAF9327B42657AFC9119E38E87E18E8DE363`. Evidence: `Tools/Artifacts/CombatC3Animated/NativeAllocatedTransforms463Compared/identity.json`. Exact build: `NativeAllocatedTransforms463LinkageBuild/identity.json`.

Three build failures remain retained and registered: missing generated trig metadata (`C1083`), undeclared immutable image hash (`C2065`), and MDCT C/C++ linkage (`LNK2019`). Corrected build includes generated metadata, explicit image identity and C declarations before transitive headers. None of these failures executed the probe; the successful binary passed on its first two runs. Frozen dependencies remain unchanged.

This proves allocated transform/window leaves composed with genuine parsed setup. It does **not** execute shared root `547630` or wrapper `547C10`, construct decoded books/floor-residue looks/PCM/backend, observe original live FPU flags, prove outer identification/header dispatch, or integrate live audio/persistence/Unity. Original files, protected checkpoints and Shipping179 remain unchanged. Factory off; C3 open, C4 gated.

Next: bind these allocating leaves into the actual shared root with genuine decoded-book/floor-residue ownership, preserve unknown `pcmret` entries, and prove populated DSP/setup retirement.
