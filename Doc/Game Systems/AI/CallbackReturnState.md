# A753 callback dispatch and sticky return state

[Audit](audit_callback_return.py), [callbacks-01](callbacks-01/result.json):540 full-body numeric/model cases. FIELD4547 effective SHA `0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4`; A753 has25 instructions, with three additional BBEF instructions checked separately. Dynamic callback bodies are **opaque**, controlled synthetic mutations; no real callbacks, scene content or game processes execute.

## Exact order

If entry G2A2DDF is nonzero, return immediately with all caller state unchanged, including L2F54. Otherwise self-assign G3070, set G2C81=1, call SETADVFLAG443F, then set global callback cursor FD42D=0. Effective SETADVFLAG is64 bytes, SHA `42ec7dfa014b307a4cda595238587e8e60acc7ab4c3a8fc0139d3ba9d3f2c593`, archive offset4EF2AE00, and its sole instruction is RET. This default-body finding does not authorize treating arbitrary replacements as no-ops.

While cursor<32 and G2C81==1, read callback ID G3D4180[cursor]. Call it if nonzero; then increment the **current global cursor**, rereading after the callback. Callback mutation of the cursor or continuation flag therefore changes traversal. Zero slots still increment. At loop end always set G2C81=0.

If G[0]==1, set G428D=1 and L2F54=1. Other values leave both unchanged. Afterward, nonzero G2A2DDF sets L2F54=1 but does not itself set G428D. There is **no assignment clearing L2F54 or G428D** here. Incoming status1/7 can survive an otherwise ordinary callback scan; caller initialization must be independently established.

Fixtures compare global state, status, callback IDs/indices and write order for empty/early/last lists; entry/late exit flags; status0/1/2; prior L2F54=0/1/7; and callbacks that stop traversal, move the cursor to31, set the exit flag or set G[0]=1. Arbitrary backward cursor mutation can create loops; that behavior is unresolved, not silently bounded in a compatibility specification.

## Corrections and dependent roles

The earlier [result2/resume projections](Result2ExecutionBoundary.md) modeled A753 through synthetic “wait” responses. Their caller branch/order results remain valid within that mock scope. The new full body shows that **A753 itself is a callback dispatcher, not an authored wait routine**. Actual callbacks can provide pacing or mutate return state; they remain unknown. No direct RNG opcode occurs in A753, but callbacks can draw or invoke other scripts, creating additional route-wide RNG owners.

BBEF atBBEF..BBF7 assigns G2A9B89=L2F86 and calls DRAWCHSTATE4496, then returns. Its alias/callee mapping is verified; DRAWCHSTATE's actual presentation/state effects remain outside this proof. Calling BBEF twice after BTL ultimately selects the second participant in G2A9B89 when its child preserves that alias, but child mutation is not excluded.

Native CALL/return, address and conditional-jump semantics reuse pinned earlier opcode evidence; OpenMaid lifecycle comparison remains a hypothesis. Callback registration/writers, G[0] owner, incoming L2F54 clearing, and native shared-CRT/service interactions are open. Reproduce with a new directory: `C:\Python314\python.exe -B "Doc/Game Systems/AI/audit_callback_return.py" callbacks-02`.
