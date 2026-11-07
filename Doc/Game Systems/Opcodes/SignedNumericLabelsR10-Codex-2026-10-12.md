# Signed numeric labels: R10 dependency closure within prepared domains

The urgent generic string-reader question remains partial overall, but integer tags0/3/6/9/12 now have evidence for their signed-decimal-and-two-byte numeric text route. Additive to [R8 tag routes](StringOperandRoutesR8-Codex-2026-10-12.md) and retained [R9 width result](NumericTextWidthR9-Codex-2026-10-12.md).

**Correction:** the R9 note stated74rows for4181F0. Both R9 and R10 exports actually contain76reachable rows through4182B1. This is a documentation count error; byte map and536prepared fixture outputs remain supported. The earlier immutable response is explicitly corrected in the exchange, original note/source/results preserved. A read-only independent review also found the earlier fixture result omitted its transitive annotator hash. [Fresh hardened536case rerun](numeric-text-width-codex-997da636522a4da49474b3b05a7b20bd/result.json) records all imported dependency hashes; no numerical defect was found and no prior file was repaired in place.

[Reviewed fresh R10 collection](../ToolingIsolation/Attempts/f649f0abd3f54cf38ec8699ff19bf869/result.json), export SHAe9622d8bc26f7096a6c173d72ef604646a14919055fad99843bb63162dc4a174, covers5585BC18rows,55850283rows,4181F076rows,425750376rows, all0unresolved under their fixed budgets. [11050 direct primary instruction-byte checks](numeric-identity-codex-fb828b0e3ffb4463a51d13f591d46e34/result.json) and8 narrow operand annotations PASS. Numeric CFG counts remain separate from semantic/nativeCPU acceptance.20mocked lifecycle checks and read-only source/control review preceded the owned-process Ghidra run; normal importer warnings are retained.

5585BC receives(value,destination,capacity,radix), sets signFlag1 only if radix==10 and signed32(value)<0, then calls558502 with EAX=value,ECX=destination and capacity/radix/signFlag stack arguments.558502:

- Checks null destination, then unsigned capacity==0. These call55E2A1, write22 through returned pointer, call55E24F, and return22 **if those adapters return normally**. Actual thread/CRT/invalid-parameter/throw behavior is unknown.
- For nonzero capacity, clears destination[0], requires unsigned capacity>(signFlag?1:0)+1, and checks unsigned(radix-2)<=34. Too-small capacity uses34, invalid radix uses22 through the same external error boundaries. All actual string-reader integer calls use capacity1024/radix10.
- Writes minus if signFlag, wraps NEG EAX to unsigned magnitude (INT_MIN→80000000), emits remainders from unsigned DIV radix until quotient0 or capacity exhaustion. Digits0..9 add30hex;10..35 add57hex. Zero emits one digit0.
- If emitted sign/digit count>=capacity, clears destination[0] and takes34 boundary; otherwise appendsNUL, reverses digit bytes in place while excluding minus, and returns0. The first endpoint swap executes even for a one-digit result. RET0Chex consumes the three converter arguments; wrapper is cdecl and leaves its four arguments for caller cleanup.

[4620 prepared wrapper/core instruction cases](signed-decimal-codex-d12e4f757f6e4fec86b721b55e39b16a/result.json) cover77signed32values,capacities0..13/1024,null/non-null destinations,two buffer patterns,101numeric instructions and independent Python signed-decimal oracle. Outcomes0/22/34 are788/2464/1368 under returning error adapters. INT_MAX needs11bytes includingNUL;INT_MIN needs12. Independent read-only source/oracle review checked stack/RET12/byte aliases/unsignedDIV/capacity/error order and found no concrete defect; no originalCPU/API ran.

4181F0 then expands the ASCII result in the same scratch buffer: numeric digits30..39→824F..8258,minus→817C,NUL at2*originalLength. This yields **full-width CP932 numeric text**, not ordinaryASCII. [3960 staged prepared chain cases](numeric-label-chain-codex-fc539b21eb4e4c6fadadb5b79a0d80d8/result.json) join actual modeled reader arguments, converter bytes and width-helper bytes across5tags,3frames,4indices,3keys,11values,twofills; independent standard-library synthetic full-width decimal CP932 encoding agrees. This is a staged model with explicit valid memory/allocator/copy/free/error adapters, not a native process or complete VM/hash integration.

| Decoded integer | Result hex includingNUL |
|---|---|
|0|824F00|
|-1|817C825000|
|10|8250824F00|
|11|8250825000|
|12|8250825100|
|13|8250825200|
|14|8250825300|
|29|8251825800|
|53|8254825200|

[Fresh SELBOMB numeric-site audit](selbomb-string-site-codex-9b6cec163dc949cd9cc68784f48cfd01/result.json) matches current original-profile RootLoose bytes and Readable copy to SHAac5a4666b6b00389eeb18092ca0cdfd1500601328a5e2c7d86e80c418033a0af.617framed instructions;A2labels29,10..14,53.61@2158 tags/raw[(12,0),(3,1404AAhex),(3,4FDC5hex)], A3@2174[(12,0),(0,906hex)]. The original-profile loose priority was freshly checked; Mods/Remaster/liveVFS are not resolved here. Initial fixture's wrong immediate-tag assumption for61operand2 is retained under failedf10aa8de3f634740af452965d5c09f1b; only fixture corrected. No literal payload was dereferenced or scene text viewed.

All418FF0tags retain [R8 source map](StringOperandRoutesR8-Codex-2026-10-12.md). Float tags1/4/10 store float32 asdouble then call407AB0; [bounded technical-format byte audit](numeric-text-format-codex-cdf4010811aa42dfb2408b9fd72be381/result.json) proves format57670C bytes256C6600. ActualCRT float rounding/locale/nonfinite/default precision/output remains unproved. Its subsequent4181F0 byte transformation is already recovered, including fallback8148 for decimal dot; do not replace it with a genericUnicode converter.

425750 object resolver has the same0..14sources and integer decimal/width stages but uses scratch5C8C68, creates/copies into caller-supplied string object via40B5C0 (string-pointer tags8/14 use40ACE0). It additionally routes signed comparisons for special8003/8005/8009/800B vector forms; their object/head/string-to-pointer/empty/reentry/error behavior is not closed here.192@42C950 uses this separate object resolver and then42C600;1A5/A2/A3 use pointer-return418FF0. Common source routes do not prove copy/move/allocation/SEH ownership. Tag7/13/>14unsigned at418FF0 call5581E4 followed byINT3; full error/helper/unwind semantics remain unknown.

OpenMaid local opcode-reference consulted:192 is catalog-only, runtime-present with SYS4433 reuse explicitlyunconfirmed; that secondary source cannot establish this current reader's decimal/byte/error contracts. The native proof and readable/source identity above control these findings.

No opcodeV/runtime/production/shared progress changed. Remaining request scope: actual error/locale/float behavior,425750 special forms/objecthelpers,bank/frame/pointerfaults/global scratch/capacity/reentrancy/hash ownership and canonical integration/nativeacceptance. Claude owns implementation and any actual runtime validation.
