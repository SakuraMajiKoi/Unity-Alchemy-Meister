# Native decimal conversion at the catalog override

[Native conversion audit](native-decimal-01/result.json) passes24 projections of the full5581C3→5581AD→5617EA→5615BF route, including actual locale helper5585E6. Its raw instructions and pinned executable/static locale hashes are retained. The independent oracle uses signed decimal input values, while the projector executes native byte/dword operands, flags, calls, stack cleanup and return. No original process runs.

Verified for the prepared C-locale fixture: ASCII0 returns integer0;00,+0,-0,leading space/tab zero,1,-1,25,-100,2147483647 and-2147483648 match signed decimal equations. Each input runs with both0 and0xA5 initial stack bytes. Caller ESI/EDI/EBX/EBP are restored. Executed helper calls are exactly5617EA,5615BF,5585E6; there is no CRT rand/setter, errno helper or invalid-parameter callback in these traces.

Locale provenance: the wrapper's mode global5CC968 is explicitly prepared0. This selects supplied locale wrapper5C727C, whose native file value points to5C71A0. The pinned static object has maximum-byte-length1 and classification pointer5A2D90; native class for ASCII0 is0x84, including digit bit4 and excluding whitespace bit8. The non-null locale-helper branch copies these pointers without per-thread initialization. The accumulator starts0, validates radix10, accumulates0, terminates at the zero byte, observes no overflow and returns0. Sign variants and signed endpoints exercise the neighboring branches.

This closes the earlier [catalog override](InstalledMemFlipOverride.md)'s conversion step under that explicit locale precondition: the matched authored0 produces the value0 written by the selected setter branch, hence the allocator's [verified predicate](PreBankDirectoryAndMemFlip.md) chooses1 bank. It does not prove the actual process retains mode0/static C locale, that all preceding setting pairs import successfully, that no other writer intervenes, or the whole importer/startup RNG order. Locale-mode!=0, dynamic locale/thread initialization, invalid radix/parameters, overflow and arbitrary nonnumeric inputs remain outside this audit.

Reproduce with an unused artifact name: `C:\Python314\python.exe -B "Doc/Game Systems/RNG/audit_native_decimal_conversion.py" native-decimal-NEW`.

Next target: compose the complete importer control flow with target-only opaque string handling, preserving external helper/RNG boundaries, or resolve the remaining post-constructor helpers before the first bank draw.
