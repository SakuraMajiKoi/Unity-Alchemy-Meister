# Authored numeric operand bindings for 227 and 22E

[New prepared binding result](rotation-authored-operands-codex-c71922c440fb49e8b61bc6dbc27a3ccd/result.json) selects only numeric 227/22E sites from the immutable earlier scenario audit, SHA-256 `b0d6728b44964d73f61feb5782aa6bf0a74d3219ddd998634637c08c7888bc05`. Original scripts were not reread, executed or viewed; source/script identities and numeric framing are retained metadata. This is not a fresh corpus census or runtime observation.

All six operands at the 12 retained 227 sites have tag 3. In particular, output arguments 3 through 6 target the global encoded integer bank. The native float writer therefore takes its conversion-and-encoding route at those bindings; interpreting its output as a binary32 bit copy would not match that route. Converter results, original current-axis/angle values and their rounding remain unknown here.

The one retained 22E site has tag 0 for all six operands. Its four axis/degree input positions 3 through 6 therefore take the native signed-integer FILD reader route. This is distinct from a premature binary32 load/narrowing. Subsequent caller arithmetic and native FP state remain outside this test.

576 prepared writer cases use the actual 227 output positions and recorded bank indices: 12 sites × 4 positions × 2 frames × 2 keys × 3 small integral supplied values. A returning converter adapter supplies those small integral results; neither native getter state nor converter semantics is inferred. Eight reader cases use the actual recorded 22E integer literals at four positions and two frames, comparing exact signed integer loads.

The models assert their parent source/export pins and separately check scratch-cell identity. Each binding runs in its own prepared memory. They do not reconstruct a full opcode call, share four simultaneous destination bindings, prove cross-output aliases, original pointer/index bounds, original script reachability, object/clock/matrix ownership or canonical execution. These cases add authored binding coverage to the earlier synthetic position tests, not opcode/native/runtime/implementation acceptance.

The getter [clone/order proof](RotationGetter227-Codex-2026-10-13.md), ordinary [reader/writer fields](FloatOperandContracts-Codex-2026-10-13.md) and corrected [22E pre-matrix model](RotationSetter22ER5Correction-Codex-2026-10-13.md) remain separate scoped dependencies. The explicit R4 symbolic-trace withdrawal still applies. All restricted investigations remain parked.
