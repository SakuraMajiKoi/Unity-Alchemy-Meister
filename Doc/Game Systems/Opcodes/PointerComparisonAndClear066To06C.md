# Unsigned pointer comparisons066–06B and cached-word fill06C

[Proof](pointer-comparisons-clear-01/result.json): **PASS3,072 integrated comparison cases plus96 fill cases**. [Reproducer](audit_pointer_comparisons_clear.py). Complete native handler windows are freshly decoded, and the actual address resolver4261A0, integer writer426750, integer reader4198D0 and valid security-cookie return instructions are projected on prepared memory. Referents at comparison addresses are never read, allowing raw address extrema including0/FFFFFFFF without fabricating mapped objects. No original process or runtime test executes.

Let `a=address(operand2)` and `b=address(operand3)`, both raw unsigned32-bit values.066–06B first write marker7, resolve3, resolve2, and write the normalized integer result through operand1's actual integer writer. Source tags6/8/12/14 are dynamically covered; the other resolver branches retain the scopes in [061–063](PointerArithmetic061To063.md).

| Opcode | Integer result | Handler |
|---|---|---|
|066|`a == b`|427930|
|067|`a != b`|427980|
|068|Unsigned `a < b`|4279D0|
|069|Unsigned `a <= b`|427A20|
|06A|Unsigned `a > b`|427A70|
|06B|Unsigned `a >= b`|427AC0|

All true results are1 and false results0, encoded by the native integer destination path. The ordered comparison direction follows each actual CMP/SBB/NEG or SBB/INC sequence. The relational operators are **unsigned**, unlike05C–05F's signed integer comparisons. In particular80000000 exceeds7FFFFFFF here. Eight equality/adjacent/unsigned-extreme pairs, four pointer-source tag pairs, integer destination3/6/9/12, frames0/7 and two codec keys establish this distinction. Full prepared nonstack memory and destination bytes are compared to independent equations; call order, FS restoration, stack balance and nonvolatile registers are checked.

06C at427B10 first writes marker5, then resolves destination operand1 and integer-reads count operand2. If the signed count is≤0, it returns without destination writes. Otherwise it repeatedly loads the raw cached word at **VM+593B0**, writes it at the destination, advances by4 and decrements count. The source word is reloaded for each iteration. It performs no codec operation in the loop and has no destination-type-dependent stride. It does not validate buffer capacity or infer a collection length.

The96 fill cases include negative counts/INT_MIN/zero and positive1/2/4/7, frames0/7, two keys and deliberately varied raw cache words0/DEADBEEF/FFFFFFFF. They confirm that the opcode copies the cached raw word, rather than re-encoding logical zero from the current key. Whether the wider VM always maintains that cache as encoded zero is a separate lifecycle contract; do not erase the raw-field dependency. Full destination guards and all prepared memory outside documented marker/scratch/stack effects are checked. Destination overlap with the cache or count storage is not dynamically covered and may change later iterations; a snapshot/memset substitution is not established by these disjoint cases.

**Verified:** complete opcode-specific normal contracts, unsigned direction/boolean normalization, actual pointer-bank resolver and integer-destination paths, signed count gate, exact raw-cache source and4-byte writes. **Unknown:** additional resolver conversion/allocation paths, unsupported operand exceptions, malformed pointers/capacity faults, cache lifecycle, alias/reentrancy, dispatcher/route execution, runtime implementation and OS error handling. No new failed projection run; earlier interpreter and numeric collector failures remain linked in [pointer research](PointerArithmetic061To063.md).

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_pointer_comparisons_clear.py" <new-run>`. Authentic numeric sites are collected separately with `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_pointer_comparison_sites.py" <new-run>`; sample absences remain explicit.

[Fresh numerical sample](pointer-comparison-sites-01/result.json) finds06C, and retains sample absence for066–06B. Native proof remains independent of corpus occurrence.
