# Authentic numerical arithmetic call sites

[Proof](numeric-sites-01/result.json): **PASS12 effective script identities**. Every arithmetic opcode050–05F has at least one authentic indexed numeric site in these selected normal system scripts: INIT2, CALCREVISE, CALCARM, COINIT, MVSEEK, SELACT, BTRTN, SETEN, FIELD, LOGO, STINIT2 and BTANINIT2. This extends the earlier INIT2-only5/16 coverage without changing its retained result.

For each logical ID, the pinned read-only VFS probe freshly selects and hashes the effective bytes. A matching immutable Readable source and indexed instruction count are required. Numeric decoding records opcode, word address, operand-tag/value metadata and next word; string payloads are skipped, never read as content or followed. Individual sites, counts, source hashes, probe outputs, parser identity and arity-table identity are in the result. This audit executes no authored route and verifies no runtime behavior.

The same selected scripts include21C, but no010/0AF/19B/1D5 site. All four still have verified registered native handlers; sample absence leaves wider authored-site discovery open. Protected scenes, Room/Gallery/Replay payloads, CGs and voices are not examined. No external guide or OpenMaid claim supplies missing evidence. No failed run.

Reproduce: `C:\Python314\python.exe -B "Doc/Game Systems/Opcodes/audit_numeric_opcode_sites.py" <new-run>`. Combine these syntax references with [complete native arithmetic semantics](IntegerArithmetic050To05F.md) and [state-only semantics](StateOnly0100AF19B1D521C.md); matching script use does not prove integration or gameplay fidelity.
