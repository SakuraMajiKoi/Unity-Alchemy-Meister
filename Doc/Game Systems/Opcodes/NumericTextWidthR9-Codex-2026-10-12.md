# Numeric operands become two-byte text before label lookup

Additive to [R8 routes](StringOperandRoutesR8-Codex-2026-10-12.md), not replacement of its retained unknowns. [Fresh R9 numeric collection](../ToolingIsolation/Attempts/8f24681c5ea24c658cb6856cf8ab41fe/result.json) and [10763 direct instruction-byte checks](numeric-identity-codex-967a6d08f5754c2ba420278d5e4c52f4/result.json) recover4181F0's74rows through4182B1 with no unresolved edge under budget. Native418FF0 integer branches call5585BC and **then4181F0**, while tag2 literal returns its NOT-decoded bytes directly and string-record branches return their own storage. The numeric path cannot be replaced with ordinary ASCII decimal strings without accounting for this second stage.

4181F0 scans its input pointer to NUL, requests a temporary allocation(length+1,flags40hex) through IAT57422C, copies input including NUL through404E40 if length+1 unsigned<=7FFFFFFF, and rewrites original input with two bytes per original character. It finally writes NUL at2*length, calls IAT574234 on the temporary allocation, and returns the original input pointer. Allocation/API names/HRESULT/errors are not proved by these operand addresses. No destination-capacity check or null-allocation recovery appears in this window. Incoming input bytes are copied before rewriting, so the in-place expansion reads temporary storage rather than overwritten characters.

Native byte map (signed8bit comparisons):

| Original byte | Output bytes |
|---|---|
|2D minus|81 7C|
|30..5A inclusive|82, original+1F|
|61..7A inclusive|82, original+20|
|2B plus|81 7B|
|23 hash|81 94|
|Every other nonzero byte, including80..FF|81 48|

Thus ASCII digits0..9 become CP932 full-width digit bytes824F..8258. The30..5A interval is a raw contiguous byte rule, including punctuation between9 andA; do not substitute a general Unicode width converter. Original NUL terminates the scan. Float formatting punctuation also passes this native map, so a dot becomes8148 under this branch structure rather than a presumed decimal full-width dot.

[536 prepared byte-addressed cases](numeric-text-width-codex-63e48ce4343d4ea6ae7f7134c0abf6c5/result.json) execute numeric4181F0 instructions with8bit register aliases/signed flags/16bit stores, all255nonzero one-byte inputs,13 extra sequences and two prefilled buffer patterns. Explicit valid allocator/copy/free adapters, stack/callee-saved checks and independent byte-map oracle are used; no nativeAPI/CPU or real game text is executed/decoded. Output includes terminating00:

| Supplied synthetic ASCII digits | Native projected output hex |
|---|---|
|29|8251825800|
|10|8250824F00|
|14|8250825300|
|53|8254825200|
|-2147483648|817C825182508253825682538257825282558253825700|

These supplied inputs test the second stage; they do not themselves prove that5585BC emitted those ASCII inputs. [1260 prepared integer reader cases](integer-string-routes-codex-cab0aa437b7f441c945e23b108d6d158/result.json) separately prove tags0/3/6/9/12 pass decoded32bit value,buffer5C8420,capacity1024,radix10 into5585BC. Fresh5585BC wrapper compares radix10 and signed value<0 to supply negative flag1, otherwise0, then calls558502 with EAX=value,ECX=destination and stack capacity/radix/negative. The exact digit-generation/error core558502 is the next dependency; its wrapper flag is stronger signed-decimal evidence but does not close that core.

Consequently both A2's immediate integer labels and A3's tag12 pointed integer labels share this numeric transformation. Their consistent byte spelling matters to423F30/42DD80 lookup/insertion. A2 label29 and a decoded tag12 cell29 should join only after converter/core/hash/ownership boundaries are composed, not solely because a host prints the same decimal number. Actual SELBOMB routing and managed canonical integration remain Claude-owned and unverified here.

Fresh R9 also extends A3 through424AAC RET; the prior424AA0 budget edge is now represented. Reader41931F is INT3 after5581E4: this does not prove5581E4 always throws or its complete exception policy.425750 object resolver still has an unresolved indirect table4257BA and budget exits in R9; no all-tag claims from that partial object window.

Unknowns:558502 full converter,425750 complete tagged object/SEH ownership,4181F0 allocator/copy/free failures and large lengths/reentrancy/global scratch capacity,exact float format/locale/nonfinite/error policy,hash byte/sign/copy lifetime and actual canonical first battle. This is partial native research, not V/runtime/production acceptance.
