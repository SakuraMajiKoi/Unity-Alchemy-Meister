# Native mapping inverse418

Static audit covers005524C0..00552546,00552550..005525C5 and005525D0..005529AA: **461 instructions**, eight direct calls, three indirect registry callbacks, three registry operands and one cookie operand. Both gaps remain excluded. Native instructions, initializer and original process have not executed at this boundary.

The four direct aligned-stack calls target0055CA90. Other direct calls are memset00556A50, MDCT backward00550620, window application0054F920 and cookie check00556EAE. Pin411 stack/cookie,391 MDCT,389 window,396/398 coefficient construction,415 floor1 and417 residue evidence. Each retains its own owned-memory/profile limitation.

Indexed floor registry5BFDD0 is read twice and residue registry5BFDD8 once, with EDX×4 indexing. Indirect calls use **bundle slots**, not caller stack arguments: floor.inverse1+20 at0055257D, residue.inverse+28 at00552691 and floor.inverse2+24 at00552914. Actual registry initialization/live values remain unproved. A future isolated oracle must provide guarded owned bundles with only audited callback identities and validate every selected type. Floor0 is excluded pending separate recovery.

Root reads block.vd64, DSP.vi4/backend_state104, info.codec_setup28/channels4, setup.blocksizes indexed by block.W28, and publishes block.pcmend36. Backend reads floor array48, residue array52, transform rows12/16 and window pointers4/8. Mapping fields/submap IDs/channel mux/coupling pairs and supported window/transform layouts must be verified against public actual sizeof/offsetof and native operands before execution; copying a public structure alone does not establish native constructors.

The recovered order is floor memo decode and half-block clear for every channel; nonzero propagation across coupling pairs; submap bundle formation and residue inverse; reverse coupling; floor application; in-place MDCT; window application for nonzero channels or full-block clear otherwise. Thus417's explicit backend/flag variants do not establish this orchestration. Mapping preserves residue's partial work/EOF behavior. All scratch arrays, channel pointer bundles, memos, PCM extents, producer lookups and resource lifetimes need guarded ownership.

Native coupling uses x87 sign comparisons/arithmetic and unrolled writes. Exact24/53 controls, MXCSR policy, complete caller restoration and non-NaN fixture values are required. Window/root REP STOSD needs equal nonzero DS/ES and clear DF; supported block and previous/current/next flags must preserve bounded zero/multiply intervals. Guarded spectral/vector/output extents must include whole-vector overshoot. Malformed nonnull floor memo must be rejected before application rather than repaired.

Primary source review corrected generator assumptions before execution: missing X86_OP_REG import, SETNZ/SETNE alias, REP mnemonic normalization, branch target instruction starts, exact registry scale/index and bundle-slot naming. First static run then rejected legitimate SUB005528BE on a local stack cursor. Failed auditor/diagnostic retained; corrected audit allows only that exact SUB shape and passes. No native mapping executed during either audit.

Tier1 establishes instruction/span/branch/call/read inventory only. Tier2 full composition comparison is pending. Public-owned initialization, file snapshots, static closure and isolated leaf passes do not establish native setup, whole PCM, live audio/persistence/Unity/performance/production/C3. Factory stays off and C4 gated.

Next: build guarded backend/window/MDCT/floor/residue/config/registry owners and compare full mapping output/state/cursor/arena on the exact owned384 packets. Keep preflight validity checks and nonauthored variants distinct from native canonical startup.
