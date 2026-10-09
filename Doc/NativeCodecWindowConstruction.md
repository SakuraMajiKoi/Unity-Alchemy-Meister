# Native window coefficient construction

## Scope395–396

Static audit395 covers native0054F880..0054F913: 60 instructions, 148 bytes, four calls and three absolute constant reads. Independent Capstone decoding agrees with numeric Ghidra evidence. The original allocation/free and CRT sine dependencies remain unexecuted.

Oracle396 copies only that audited arithmetic/sequence into private RX memory. Call operands are checked against their native targets before redirecting them to bounded owned calloc/free callbacks and the previously audited finite-domain SSE2 sine kernel393. Constant reads use exact file snapshots in private read-only memory; original writable globals and their live values are not observed.

The x87 ST0 sine ABI is bridged explicitly. Owned calloc accepts only count128/1024, width4 and one allocation. Unsupported types−1/1 allocate, retire the same owned pointer and return null without sine calls. Type0 makes exactly twice the coefficient count in sine calls. Full coefficient arrays, return identity, allocation/retirement counts, canaries and caller control restoration are checked.

`NativeWindowCoefficients396Compared` passes **12 cases twice**, **9216 compared bytes per repeat**: x87 precision24/53, MXCSR1F80, two block half-sizes128/1024 and types0/−1/1. Every supported coefficient matches public Vorbis1.0. FXSAVE/FXRSTOR preserves caller state; hidden helpers are bounded and terminate on callback contract failures. Original/checkpoint/shipping identities remain unchanged.

This proves controlled constructor arithmetic and sequencing with the specified dependency replacements. It does not prove original heap/CRT execution, original live initialization, full synthesis/PCM, physical audio, managed/Unity integration, gameplay performance, persistence or C3 acceptance. Earlier application389, backward MDCT391, trig393 and CRT394 boundaries remain independently scoped.

## Reproduction

Build a fresh artifact directory using `Tools/Automation/Build-NativeWindowCoefficients396.ps1`; compare that exact prepared binary using `Tools/Automation/Test-NativeWindowCoefficients396.ps1`. Published identities pin the audits, build, generated owned headers, source and both reports. No original executable is loaded or started.

Next recover complete MDCT coefficient initialization and remaining synthesis before genuine decoder/resource/audio integration.
