# Scenario literal-write traversal613

The production ADV scenario preparation now indexes literal call-table writes once per immutable script reference within one PrepareScenario invocation. Every table query still takes the current closure snapshot, then enqueues resources in snapshot/script/instruction order, including duplicates. It preserves the original uint half-open interval, including wrapped empty intervals. No script admission, protected registration, VFS lookup, classification, parse failure, VM operand evaluation or owner state is cached.

The change targets a source-level hypothesis arising from612: closure used664.7799ms in a cold diagnostic context. This document makes no runtime performance or original599stall attribution claim before a separate focused measurement. It does not change opcode semantics or the existing conservative preparation algorithm.

Verification PASS:146 pure differential checks plus40 same-owner synthetic scenario checks and13 guard/lifetime checks; selected562 integration regressions PASS on the same frozen assembly. The build is7fa8371faff7ff675bde4e96b144936626fb98134aa94f97f673b951fc2004f9 (SDK8.0.403); source pins stable. Checks cover old-predicate differential and fixed expected queues; current closure growth/order/replacements/removals; both table-call forms in an owned synthetic real-owner fixture; exact VFS sequence, registered child refusal before VFS, callback order, partial failure state, unchanged scalar RNG/upload/clock journal. Numeric diagnostic counts are workload counters, not native coverage.

Delegation: Luna read-only concrete contract/fixture review; primary implementation, independent arithmetic/source checks, runner and execution. No delegated processes or competing GPU work. No original executable, Ghidra, restricted branches, images/voices, Unity or full-battle replay. No checkpoint or save activation.

C3 remains open, C4 gated and canonical-save admission closed. All prior frame/native/presentation/audio/manual gates and failed samples remain binding.

Measured automation: build16.1494s, differential0.4941s, synthetic scenario1.2146s, selected regression0.5590s, guards0.0907s. These are fixture execution costs, not gameplay measurements. Reviewer/source arithmetic agreed before execution; site-recognizer +4/multiple-sites seam remains source-reviewed unchanged rather than newly covered. No production performance claim yet.
