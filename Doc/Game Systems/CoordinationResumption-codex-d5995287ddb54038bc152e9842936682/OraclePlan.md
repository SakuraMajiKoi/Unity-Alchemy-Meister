# Next bounded conversion proof: preconditions and falsifiers

This additive plan preserves the resumption findings. It introduces no new native semantics and runs no collector or implementation test.

Prepared inputs must distinguish gate5CE848=0/nonzero, exact x87 stack input representation, x87 precision/rounding/masks/status and SSE MXCSR rounding/masks/status. Begin with signed zero, exact small integers, fractions on both sides of zero, half-integers, representable neighbors of signed32 boundaries, values outside32 but inside64, values outside64, infinities and quiet/signaling NaNs. Use exact bit patterns and record their provenance; host-language casts are not an oracle.

Keep557C30 and alternate entry557C4C separate. Compare return EAX, stack depth/content, flags where observable, memory writes and exception/status outcomes. Distinguish stored64-bit SSE input from the zero-gate path's32-bit snapshot and64-bit FISTP storage. Include rounding-mode counterexamples before claiming truncation equivalence. Undefined/unsupported cases remain unknown rather than assigned a default. Only after helper closure compose the actual4198D0 float tags1/4/10; string tags2/5/11 reuse the prepared C-locale proof within its domain and need separate overflow/nonnumeric/locale evidence.

The Readable BIN file/opcode indexes were inspected as metadata. They report269 observed opcodes across1265 physical script versions and explicitly warn that registry names are secondary claims; these counts cannot prove conversion execution or437-handler closure. No script text/scene payload was read. Relevant authentic sites must later match effective-VFS SHA256 before offsets are used.

OpenMaid's README identifies its initial target as Himegari/SYS4, and its VM value operations were inspected read-only as secondary source. Its managed arithmetic/casts do not settle Kamidori's x87/SSE environment or out-of-range contract. The retained Kamidori numeric proof takes precedence. Consult pinned native window evidence before building an independent bit-level oracle; do not execute arbitrary external code or native instructions under the current native-entry-check allowlist.

Completion criterion for the next milestone: a reviewed reproducible in-memory oracle plan and explicit expected-result matrix for the pinned numeric window, with unsupported instruction/environment/exception cases exposed. Native semantic verification remains open until an authorized independent native projection/measurement can falsify that matrix. No implementation files, shared planning or acceptance metadata are changed.

Consulted read-only snapshot pins (SHA256):

| Workspace-relative source | SHA256 |
|---|---|
| Doc/Readable_BIN_Files/Docs/kamidori-script-opcode-analysis.md | 44982dc63f3cffc0589124c1092df3e7adbca6436a8b527366d818111c1f478a |
| Doc/Readable_BIN_Files/Docs/kamidori-script-file-index.md | 694881f0dfa47cd6fe91fe5924eda4e0a6d884fd712e460452d7fecdd11784f3 |
| OpenMaidEngine/OpenMaidEngine-develop/README.md | 40102f67a7ab806c1279bc806cab54731c633708430c022f4d000b1eb3ded26f |
| OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Vm/VirtualMachine.Values.cs | 458028739c8fe650604dcbdc01b016e37b52acadf3d5dd3630eca1fd3b95c6cf |
