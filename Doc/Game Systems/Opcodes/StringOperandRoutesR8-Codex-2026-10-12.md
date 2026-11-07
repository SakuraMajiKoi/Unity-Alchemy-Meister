# Generic string operand routes: fresh R8 evidence

The urgent [request](../../AgentCoordination/requests/claude-request-d8e310ced50d45069f152188fa3c5b72.json) is partially answered. In the exact SYS4433 executable SHA977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4,418FF0 starts558BEC83EC08568BF1 and4249F0 starts568BF1. These are current reachable reader/handler entries, not incorrect cross-revision addresses. The reason a separate disassembler did not recognize them is unknown; do not infer another helper address from that failure.

[Reviewed R8 fresh numeric export](../ToolingIsolation/Attempts/ee519a5669dc462db8be7fcbc70a58e3/result.json), export SHAc063f302663ce2b3752637de1e1920b5dbcfbd318048a356d508a3111a0273e5, has237 reader rows and caller windows. [10493 direct instruction-byte checks](numeric-identity-codex-63ac46132b184ed7b19a6b7afd927cad/result.json) PASS plus8 narrow operand annotations. This verifies bytes and bounded CFG, not mnemonic independence or complete native semantics.20 mocked lifecycle checks and independent source/control review preceded live collection; no original process ran. The reader has one unresolved fallthrough41931F after error call5581E4, and A3 one424AA0 at the current budget. Neither is silently closed.

For frame F=[VM+57FA0], let frameBase=VM+120*F, valuePointer=[frameBase+57FB8]+8*operandIndex, tag=[valuePointer-4], value=[valuePointer]. The reader unsigned-compares tag against14 and jumps through15DWORD table419320 at419022. Tag12 goes419270:

1. Read index from current operand value.
2. Load pointerArray=[frameBase+57FE0], then cellPointer=[pointerArray+4*index]; also publish cellPointer at process-global5C8410.
3. Read encodedDWORD=[cellPointer], key=[VM+593AC], decode ROR25(ROL11(encodedDWORD) XOR key).
4. Supply decoded32bit value to5585BC with destination5C8420, capacity400hex(1024), radix10. The call is419038; then pass scratch buffer to4181F0 at419047 and return its EAX pointer.

This proves tag12 is an integer-value-to-text route after pointer dereference and native codec, rather than pointer-address text or an existing string-record alias. The exact signed formatting/error/terminator contract of5585BC and transformation/lifetime of4181F0 still requires its own native evidence. No ordinary-language decimal formatter has been accepted from the helper name alone.

| Tag | Native target | Source and next boundary |
|---|---|---|
|0|419029|Immediate rawDWORD to5585BC(radix10,1024,scratch), then4181F0|
|1|419054|Immediate float32 to double materialization;407AB0 with format pointer57670C/capacity1024/scratch, then4181F0|
|2|41905B|Literal pointer=[frameBase+57FB4]+4*value; NOT each DWORD into scratch5C8420, continue until source high byteFF; return scratch directly|
|3|4190EF|Global integer bank[VM+57F20]+4*index, native codec, same5585BC/4181F0 route|
|4|41911D|Global float bank[VM+57F28]+4*index; float formatter route|
|5|41912D|Global string record at[VM+57F30]+28*index; capacity+14 unsigned<16 returns inline record address, otherwise firstDWORD heap pointer|
|6|419156|Global integer-pointer bank[VM+57F38]+4*index; dereference encoded cell, codec,5585BC/4181F0; publish cell pointer5C8410|
|7|41930E|Error boundary5581E4; no accepted value route|
|8|4192B9|Global string-pointer bank[VM+57F48]+4*index; referenced record capacity+14 determines inline versus heap|
|9|41918B|Local integer bank[frameBase+57FD4]+4*index; codec,5585BC/4181F0|
|10|4191DD|Local float bank[frameBase+57FD8]+4*index; float formatter route|
|11|419230|Local string record at[frameBase+57FDC]+28*index; capacity+14 inline/heap rule|
|12|419270|Local integer-pointer bank[frameBase+57FE0]+4*index; route above|
|13|41930E|Error boundary5581E4; no accepted value route|
|14|4192D8|Local string-pointer bank[frameBase+57FE8]+4*index; referenced record capacity+14 inline/heap rule|
|>14 unsigned|41930E|Same error boundary; negative signed tags are included in this unsigned rejection|

The error path supplies numeric tag via stack slot and a static diagnostic pointer; it calls5581E4. Its throw/unwind/nonreturn policy is not recovered by this budget. No guessed empty string, zero or skip behavior. Index/frame/pointer bounds, reentrancy and scratch lifetime are not guarded or proved here. Literal route copies DWORDs, including the terminating DWORD; high-byteFF is the native stopping predicate, not a proved per-byte safe capacity check. Protected payloads were never decoded or viewed.

Current callers: A2@42DF90 evaluates integer operand2 via4198D0 before string operand1 via418FF0, then hash insertion42DD80. A3@4249F0 calls418FF0(1), hash lookup423F30, and only calls integer reader4198D0(2) on lookup miss.1A5@42C530 calls418FF0(1) then42C080. **192@42C950 calls425750(destination temporary string object, operand2), not418FF0 directly**, then42C600(operand1,string object);425750 is a separate resolver still to recover. The fresh192 window preserves its cleanup/SEH boundary rather than attributing it to the pointer-return reader.

The requester supplied SELBOMB SHAac5a4666b6b00389eeb18092ca0cdfd1500601328a5e2c7d86e80c418033a0af and opaque0x2158 binding/0x2174 tag12:0 site. Its immutable script-window metadata is corroborating authored context, not a fresh effective-VFS/ALF resolver run here. Exact signed decimal strings for labels29,10..14,53 remain pending converter proof. Codec and bank layouts agree with [147 pointer/write routes](Polygon147RoutesR6-Codex-2026-10-12.md); that prepared-domain evidence does not execute this entire string reader.

Next native dependencies:5585BC(integer conversion),4181F0(scratch transformation),425750(string-object resolver), and the two retained budget edges. Locale/float format/CRT errors, allocation/ownership/hash copying and actual canonical first-battle runtime integration remain unknown. No V/runtime/production acceptance changes.
