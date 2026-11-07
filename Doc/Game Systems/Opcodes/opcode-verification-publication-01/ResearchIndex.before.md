# Game-system and opcode research entry point

Start with the [opcode table of contents](OpcodeIndex.md): ascending native IDs, short descriptions, reference documents and separate verification/implementation/OpenMaid statuses. [Machine inventory](OpcodeInventory.json), [explicit reviews](Opcodes/OpcodeReviews.json) and [catalog-only IDs](OpcodeCatalogOnly.md) make the counts reproducible. The existing [research README](README.md) and [continuation record](Continuation-2026-10-11.md) remain intact.

V counts completed opcode-specific native reviews under named preconditions. P preserves previous scoped evidence pending that review; existing results are not discarded. C marks a retained local source candidate and O an OpenMaid implementation claim. Neither establishes native fidelity or completed implementation. Read the linked spec and pinned proof scope before using a result.

| Development question | Starting evidence |
|---|---|
| Shared native opcode dependencies across all437 registrations | [Bounded handler/call map](Opcodes/NativeHandlerDependencyMap.md) |
| Opcode/native dispatch | [Opcode index](OpcodeIndex.md), [native evidence](../NativeOpcodeEvidence.md), [existing census](../OpcodeCensus.md) |
| Scalar field transfers and absolute value | [32 native contracts](Opcodes/ScalarTransferFamilies.md) |
| Float/string reader conversion boundaries | [Native route survey](Opcodes/IntegerReaderConversionRoutes.md), [retained decimal proof](RNG/NativeDecimalConversion.md) |
| Arithmetic, integer operands and codec | [050–05F full handlers](Opcodes/IntegerArithmetic050To05F.md) |
| Pointer arithmetic, comparisons and buffer writes | [061–063](Opcodes/PointerArithmetic061To063.md), [066–06C](Opcodes/PointerComparisonAndClear066To06C.md), [064 literals](Opcodes/LiteralIntegerCopy064.md), [065 slot address](Opcodes/PointerSlotAddress065.md) |
| State-only opcode writes and shared handler alias | [010/0AF/19B/1D5/21C](Opcodes/StateOnly0100AF19B1D521C.md), [numeric sites](Opcodes/NumericArithmeticSites.md) |
| Integer defaults and allocation/RNG | [Logical-zero contract](Opcodes/GlobalIntegerZeroAndAllocationRng.md) |
| Enemy/stage record fields | [Stage schema](Tables/StageSpawnRecordSchema.md), [schema v4](Tables/stage-spawn-record-schema-v4.json) |
| Movement and tie order | [MVSEEK](AI/MvseekComplete.md), [policy stream](AI/PolicyMovementSharedStream.md) |
| Combat action ranking | [Native selectors](AI/BattleActionMethods001-005.md), [battle111](AI/Stage213Battle111Selection.md) |
| Template507 original data/growth | [Field origins](Tables/Template507BaseInitialization.md), [CRT growth](Tables/FieldMeanings/Template507GrowthAndCrtStream.md) |
| Skill/equipment/resource state | [Authored closure](Tables/Template507AuthoredSkillClosure.md), [action481 scope](AI/Template507Action481Scope.md) |
| Terrain and status mechanics | [Support composition](Combat/Terrain/CompleteSupportComposition.md), [status gates](Combat/StatusGateAndApplication.md) |
| Native string/heap boundaries | [Actual copy composition](Opcodes/NativeStringWithActualSmallCopy.md), [allocator callbacks](RNG/NativeStringAllocatorAndCallbacks.md), [free errors](RNG/NativeStringFreeAndErrorRouting.md) |
| Unresolved semantics | [System questions](OpenQuestions-2026-10-12-b.json), [native questions](OpenQuestions-2026-10-12-c.json) |

Each spec names original/effective hashes, offsets, method, confidence, prepared inputs, unknowns and reproduction command. Failures and source snapshots remain beside corrected results. Identity/link manifests do not run gameplay tests or grant runtime acceptance. Before implementation, review the handler/operand/dependency contract and independent oracle, then validate actual local behavior with meaningful tests under the same source/build/profile. Preserve signedness, wrap, error effects, state/order/RNG and callback boundaries; unknown semantics remain unknown.

Research-only ownership is this folder. Original files/saves and protected-content rules remain binding. Do not alter another agent's runtime/tests/evidence, shared planning or accepted progress; updating workspace instructions requires explicit authorization. The current instruction update was requested by the user. Research publication does not imply production integration.

Generate the index with `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/build_opcode_index.py" <new-run>`; check it without rewriting with `--check <new-run>`. Retain every attempt. Do not run historical audit_dispatch.py directly because it overwrites dispatch-result.json; the new generator evaluates only its read-only AST prefix.
