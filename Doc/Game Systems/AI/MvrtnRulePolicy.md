# MVRTN: ordered movement/action rules, gates and RNG consumption

Verified caller policy: MVRTN `0x4482` scans an ordered50-entry rule row, conditionally draws bound100 for each eligible mapped method, and stops when a method leaves G4289 nonzero. This is a concrete policy owner called by FIELD helper538B at53A5 on its G428D==0 setup arm. Individual RTN_M methods still supply movement/target ranking; they are not replaced with genre rules.

Effective MVRTN: archive DATA1.ALF offset4F4F073A,2,828 bytes, SHA-256 `854EFB6C33BD0366948B8267A1EFA4226772941311FD565E2153E55DED64F2E9`,112 indexed instructions. Readable/effective VFS agree. Header local maximum112 and pinned native fresh-call allocation establish the zeroed local integer frame; unknown globals do not receive zero defaults.

At entry, initialize25 local dispatch IDs, clear G4289, publish rule row `G14D09C=G61ED8[G538C2*3+G320B]`, clear729 cells of G520AF, and clear G5293A. Nonzero status intensity `G60D44[p*30+6]` bypasses CALCSCOPE/ATSEEK and the entire rule scan. On the normal arm, assign G2A9B89=`p`, call CALCSCOPE0x3447, activate retained context29 ATSEEK, sample opcodeD0 clock, then start G14D09D at0. This is another verified CALCSCOPE→ATSEEK producer order; those real callees mutate their own banks and remain mocked in this caller audit.

| Rule table | Row schema and role |
|---|---|
| G14D09E | `[rule*50+entry]`: method code,0 ends the whole list |
| G1AEB1E | `[rule*150+entry*3+j]`: three required flag indices |
| G1D350E | same width150: three forbidden flag indices |
| G1A27CE | `[rule*50+entry]`: positive usage cap; nonpositive disables cap |
| G1593EE | `[rule*50+entry]`: strict bound100 acceptance threshold |
| G62004 | `[participant*50+entry]`: per-participant usage counter consumed by cap |

Entries are visited0..49 ascending. Method code0 stops immediately, even if later entries are populated. Resolve other codes through the **address** of local7 plus the code. Codes1..19 map in order to resources44BC..44CE; codes51/52/53/54 map44CF/44D0/44D1/44D2; code61 maps44D3; code71 maps44D4. These IDs are RTN_M001..019,051..054,061,071 in the index. Gaps in the zeroed fresh frame resolve to0 and are skipped before gates/draw. This does not define malformed/out-of-frame pointer behavior.

For a mapped nonzero target, each nonzero required index`k` requires `G50D[k-1]==1`; each nonzero forbidden index`k` rejects only when that global equals1. Flag2 fails required checks but does not trigger forbidden checks. Index0 is ignored. **Negative indices are not ignored by this script**: nonzero enters the lookup and wrapped index subtraction. Synthetic-1 fixtures exercise supplied G50B; they do not establish authored negative indices or general safe addressing. This differs from the positive-index gate in the thirty-record FIELD selector.

Next, reject when cap>0 **and** cap<=G62004[p*50+entry]. If any flag/cap gate fails, no draw occurs. Otherwise opcode60 at word24E (file byte974) always draws bound100. Invoke the method only when `draw<G1593EE[rule*50+entry]`. Threshold0 still consumes a draw and rejects a normal0..99 output; threshold100 still consumes a draw and accepts. A method leaving G4289==0 permits the next rule and its own possible draw. A nonzero result ends the list. There is no aggregate weighted draw or sorting of rules in MVRTN itself.

After each invoked method, opcodeD0 samples time again. If signed `wrap32(newTick-anchor)>50`, execute opcode20C and replace the anchor; equality50 skips it. Pinned native D0 reads Win32 timeGetTime, while20C presents/flushes the renderer and can update engine timing fields. This is a native wall-clock-dependent presentation boundary, not a Sleep or an authored50ms wait. Its actual renderer/callback effects are excluded from the identity mock; whole-route RNG closure requires those owners too. The G4289 result test occurs after this clock/presentation work.

At final exit, G4289==0 is replaced with1, including status6 bypass, empty lists and all failed candidates. G5293A remains the cleared/supplied method-owned flag; assigning default flag1 does not prove a movement destination exists. MVRTN reads usage counters but does not increment them itself. RTN_M callees must account for those writes.

Reproduce: `python -B "Doc/Game Systems/AI/audit_mvrtn_policy.py" NEW_RUN_NAME`. [mvrtn-02/result.json](mvrtn-02/result.json) retains all112 instructions and5,194 raw/equation fixtures, exact call/draw order, copied method map and native fresh-local evidence. Cases cover status bypass, zero sentinel before later methods, zeroed dispatch gaps, required/forbidden flags0/1/2, positive/nonpositive caps, probability thresholds0/1/99/100, method success/continuation, clock0/50/51, wrapped ticks, all50 entries and negative index sensitivity. Mock rolls alternate0/99; CALCSCOPE, ATSEEK, RTN_M methods, clocks and20C effects are explicit mocks. [mvrtn-01/result.json](mvrtn-01/result.json) preserves the earlier1,728-case run. These are caller-contract checks, not native seed replay or full method behavior.

Native pointer/arithmetic/branch/zero-fill/RNG contracts reuse prior pinned evidence; native D0/20C evidence is in OpcodeBatch/native-enemy-turn-d0 and native-20C-20E. Readable indexes precede probing. OpenMaid's available current lifecycle/present-frame comparison supports fresh calls/presentation boundaries without supplying rule semantics. No original process, protected content, runtime/test/shared-progress edit occurs.

Unknown: authored rule-row initialization and phase/record selection, individual method ranking and mutation, exact usage-counter lifecycle, context/service side effects, branch reachability and native CRT/thread interleaving. Next recover SETMVWORK and RTN_M method families with their destination/target keys and success criteria, then join their direct draws to the route ledger.
