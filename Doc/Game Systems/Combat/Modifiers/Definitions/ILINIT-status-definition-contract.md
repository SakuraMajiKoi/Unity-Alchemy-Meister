# ILINIT numeric status-definition rows

This note binds sparse ILINIT constants to the numeric tables consumed by ADDILLSUB and CALCREVISE. Numeric slot indices and addresses are the evidence; no status names or semantic stat labels are used. The accompanying [audit](ILINIT-status-definition-audit.py) decodes the effective BIN's numeric instruction stream, compares two authored rows, checks their numeric TXT projection, hashes all inputs, and makes a timeout-bounded read-only VFS lookup.

## Effective identity

Readable script index ID `0x450C` is the ENG_Patched `ILINIT.BIN` candidate (544 instructions). Effective VFS lookup resolves `0x450C` to `OriginalLoose .../patch/ILINIT.BIN`, 13,652 bytes, SHA-256 `8EA29BBAFAD49C88CC479546908A825C75AE210D673D7775A7E01F59A890E0FF`, equal to the Readable patch candidate. The base ENG_Patched candidate is different (13,324 bytes, SHA-256 `6A1B308A936FDD2939C023FC947A09B490C16753EA049A3D65633C20A9F20184`) and is not used for this claim. The VFS probe source and executable are hash-pinned; the probe is called with only root plus numeric ID, has a 30-second timeout, and its source only writes when a third output-path argument is supplied.

The script index and runtime-table index are pinned. The opcode manifest identifies numeric assignments used in the rows (`0x55` and `0x51`); matching native dispatch artifacts are pinned as well. ILINIT's BIN decodes to 544 instructions through word `0xBE4`. The audit reads no script string operands and emits only fixed numeric verification summaries.

## Consumer-backed shape

For numeric slot `s`, ADDILLSUB accesses five candidate cells at `0x3B22D0 + 5*s + (D1-1)` after its count update, floor, and cap. The `D1` range ordinarily selected by that code is 1 through 5; the native branch details and the equality sentinel are in the [ADDILL contract](../ADDILL/ADDILL-status-effect-contract.md). ILINIT therefore provides five directly addressable candidate cells per slot. This is a consumer-derived shape and does not establish what the values mean.

CALCREVISE consumes `0x3B2366 + 45*s + 9*k + j`, for `k=0..4` under its positive-count path and `j=0..8`. It also reads `0x3B28AC+s`, multiplies it by `(k+1)`, divides by 5 with signed integer truncation, and adds the result to `0x54670+u` before the `[-99,200]` clamp. Thus the 45-cell region is five successive nine-cell blocks and the one-cell-per-slot region supplies a coefficient to that separate accumulator formula. These shapes and operation order are independently established in the [ADDILL/CALCREVISE contract](../ADDILL/ADDILL-status-effect-contract.md); the labels of all nine destinations and the accumulator remain unknown.

ILINIT directly assigns `0x3B223A+s` for sampled slots. ADDILLSUB consumes that cell as a numeric selector-column in the `0x3B2A98` guard lookup. The ILINIT values below establish authored literals, not the authored meaning of the selector. ILINIT also directly assigns cells in the `0x3B2276+index` region, but this audit does not infer a flag name from those constants.

## Two authored numeric samples

All addresses below are effective global-int indices. A slot number is the `s` coordinate used by the consumers; this evidence does not prove it is itself a persistent status ID.

| Slot `s` | Five direct cells at `0x3B22D0+5*s` | 45 direct cells at `0x3B2366+45*s`, grouped as five blocks of nine | `0x3B28AC+s` | `0x3B223A+s` | observed `0x3B2276+s` write |
|---:|---|---|---:|---:|---|
| 5 | `[-1,-1,-1,-1,-1]` | `[-5,-5,-1,-1,-1,-1,-1,-1,-5]`; `[-10,-10,-2,-2,-2,-2,-2,-2,-5]`; `[-15,-15,-3,-3,-3,-3,-3,-3,-5]`; `[-20,-20,-4,-4,-4,-4,-4,-4,-5]`; `[-25,-25,-5,-5,-5,-5,-5,-5,-5]` | `-25` | `1` | no direct assignment observed for this index |
| 17 | `[10,10,10,10,10]` | explicit nonzero literals only: block 0 at local `j=2..5` is `[2,-2,2,-2]`; block 1 at `j=2..5` is `[4,-4,4,-4]`; block 2 is `[6,-6,6,-6]`; block 3 is `[8,-8,8,-8]`; block 4 is `[10,-10,10,-10]`. Other cells are omitted from the numeric source projection and are not declared authored zero here. | `10` | `7` | `1` |

The row-5 45-cell sample contains direct assignments for all 45 cells. In the row-17 sample, only the listed nonzero direct writes are asserted; unassigned cells are left unknown rather than promoted to zero defaults. Both samples are asserted from the effective BIN bytes and cross-checked against the pinned numeric TXT instructions. Values are numeric source literals, not runtime observations.

## Adjacent table dependency and limits

The Readable runtime index records `0x3B2A8C` as a one-cell-stride region used by BTRTN and other callers, and `0x3B2A98` as a width-10 region used by ADDILLSUB/CALCILL. The parent audit independently notes that BTRTN indexes `0x3B2A8C` from the revised 8-cell vector to build action weights. Effective ILINIT contains no literal numeric reference to either base address and no direct writes to either region. This proves only that no direct address operand for those regions appears in the examined ILINIT projection; it does not exclude computed aliases, other initializers, or pointer-based writes. No 12-weight or threshold defaults are inferred here.

Remaining unknowns: semantic names for the five candidate values, the nine destinations, the coefficient, selector-column values, and `0x3B2276` cells; whether slot `s` equals any authored status ID; omitted-cell VM initialization defaults; and how `0x3B2A8C`/`0x3B2A98` are populated when ILINIT has no direct base reference. No original game process or runtime was executed.

Reproduction from workspace root:

`python "Doc/Game Systems/Combat/Modifiers/Definitions/ILINIT-status-definition-audit.py"`
