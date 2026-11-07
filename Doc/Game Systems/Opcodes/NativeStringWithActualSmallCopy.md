# Native string composition with actual small-copy instructions

[Audit02](native-string-actual-copy-02/result.json):PASS168 original constructor/assignment/growth cases,32 entering growth, with native556EF0 executed as a real callee. It supersedes the byte-copy hook only for this sampled small-count profile, retaining the unchanged [earlier boundary proof](NativeStringGrowthComposition.md). Source/AST transforms and both parent and [independent small-copy proof](NativeSmallCopyHelper.md) identities are pinned.

The projector executes40ACE0→40A940 and optional409990, including actual556EF0 calls for old-byte preservation and final source assignment. It dynamically decodes jumped instruction sites, reads native jump tables, supports partial registers/rep-movsd and native stack return/cleanup. All prepared non-stack bytes, guards, object fields, ordered allocation/copy/free call arguments and preserved registers match the separate final-state/call equations. Source/destination ranges in these string fixtures are disjoint; the separate384-case helper proof covers overlap behavior.

The capacities, lengths, source representations and fills match the retained168-case normal helper composition. Counts never exceed127; the native copy helper's>=128 SSE/hardware path is outside scope. Allocation408F40 and free556960 are still supplied boundaries. The prepared FS exception chain is restored on normal returns; live TLS, heap failures, decoded new-handlers and unwind are excluded. Actual game string payloads and template507 name length are never accessed.

This removes a supplied-copy boundary from these numerical paths and verifies that556EF0 invokes no further native helper there. It does not close192's outer reader/writer, temporary destruction, security/error paths, original OS heap/thread effects or route-wide RNG. Positive allocator outcomes remain explicit, so failed-allocation callback draws cannot be silently excluded.

The expanded evaluator also corrects logical-operation carry handling: AND/OR/XOR clear CF. Earlier parent growth fixtures reset flags by CMP before using conditional branches and therefore did not expose that limitation. Their independently passing scopes remain retained rather than overwritten. No instruction/data/expectation from the original game was changed.

[Run01 failure](native-string-actual-copy-01/failure.txt) caught an ambiguous source-transform marker that matched two nested register-read functions before projection. Run02 uses the full memory-read/register-read context, preserving the first source snapshot. No failed numerical case occurred after that correction. Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_native_string_with_small_copy.py" <new-run>`.

Next milestone: execute192's actual typeE reader/writer/temporary cleanup around these native helpers, and recover free556960→55B5EB's HeapFree/error paths with the same opaque fixtures and explicit OS/TLS outcomes.
