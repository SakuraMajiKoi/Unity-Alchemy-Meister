# Genuine shared decoder ownership — 464

Native initialization/setup `5483D0 → 548740`, shared synthesis wrapper `547C10 → 547630`, populated DSP teardown `5479D0`, and setup teardown `548410` now execute consecutively on one genuinely constructed owned graph. No parsed book, decoded book, lookup, transform, window or PCM owner is transplanted from public output.

Private callbacks execute recovered MDCT/window constructors, decode-book root/canonical/unquantization helpers, floor1 constructor/comparator and residue constructor. Inert reads of original registry descriptor slots +8/+16 establish the actual look/free-look identities: floor1 `5546B0/554290`; residue0/1/2 `552CB0/5529E0`. Encoding and floor0 callbacks trap outside the supported domain.

The shared root creates184-byte backend, transform tables/20-byte MDCT records, windows, three decoded44-byte books, channel PCM buffers, return-pointer allocation and floor/residue lookups. It destroys static books and clears their setup slots. Complete112-byte DSP,184-byte backend,3704-byte normalized setup,32-byte info, all MDCT/window/PCM/book arrays and floor/residue lookup records match pinned public1.0. Independent checks verify DSP scalar state, book relations, lookup bindings, every allocation kind/count/width/order, construction free order and populated DSP/setup retirement order. Setup changes only its proven book ownership fields.

`pcmret` entries are never initialized by the shared root. Native retains explicitly labelled allocator poison in this fixture; public undefined contents are neither read nor compared. This proves absence of a write, not original heap contents or initialized native output. PCM buffers themselves are calloc'd and verified zero.

**Agent test: PASS twice — 36 cases, 2,994,552 compared bytes per run.** Output hash `121460E045C6D1374C488F4DF2449FD9CD0D156721A4CDCACFC39CCC73275D10`. Evidence: `Tools/Artifacts/CombatC3Animated/NativeSharedDecoder464TypedCompared/identity.json`; exact build `NativeSharedDecoder464TypedBuild/identity.json`. First464 build/test also passed; final build tightens typed inline book zeroing and verifies full setup preservation. No464 build or executed probe failures.

Domain: genuine synthetic floor1 setup, one-entry maptype0/1/2 books, channels1/2/3, mode/map/floor/residue counts1/2, residue0/1/2, explicitly supplied identification sizes256/2048, nearest24/53 and math feature0/policy0/conversion1. Initial `fullbooks=NULL` decode path only. Encoding, floor0, already-decoded-book reuse, malformed/allocator-failure domains, outer identification/comment/header dispatch, real streams and original live FPU/runtime flags remain unproved here.

Original files, protected quick/backup and Shipping179 remain unchanged. No original process, AppData, protected-content viewing, live audio, persistence, Unity or production integration. Factory off; C3 remains open and C4 gated.

Next: recover outer identification/comment/header dispatch, then compose genuine stream headers/shared construction with proven packet synthesis/overlap/PCM. Live audio producer ownership and canonical Unity startup remain separate acceptance gates.
