# Native Huffman entry decoding

## Contracts405–407

Complete audit406 covers reversal00549520..0054957C, packed entry00550FF0..00551112 and original-entry mapping00551120..00551140: 172 instructions/417 bytes. Eight direct calls comprise three packet looks, three advances, one reversal and one packed-entry call. No original global reads, allocation, OS calls or startup executes. Packet dependencies reuse the exact audited404 identities; only reviewed instructions run in private RX allocations with trapped gaps.

The x86 codebook layout is44 bytes: codelist20, dec_index24, dec_codelengths28, dec_firsttable32, dec_firsttablen36, dec_maxlength40. Packed decoding takes codebook and packet state on the C stack; mapped decoding translates a nonnegative packed index through dec_index. Reversal takes ECX and returns EAX. Fast-table direct entries and bounded fallback bisection consume the actual selected code length. Failed decoding can advance the packet cursor; complete state comparison preserves this behavior.

Setup tables are constructed by pinned BSD public Vorbis1.0, copied into guarded owned arrays and checked before native calls. This proves selected decoding with those tables, **not original setup/table construction**. Seven fixtures cover one entry, uneven lengths,16 and64 uniform entries, sparse original-entry indices, and ladders reaching12 and32 bits. Used entries are1..64, first-table width5..8, lengths1..32; all indices, sorted codes, direct entries and fallback intervals are bounded. Fields/tables/input remain immutable. Packet storage is0..64, bit alignment0..7, with explicitly owned192-byte padded input and guarded20-byte cursor state.

Fresh `NativeBook407Compared` passes **20080 entry cases and65584 reversal cases twice**, **3314496 compared bytes per repeat**. Entry cases include17920 pattern/storage/cursor/alignment/mapping combinations and2160 encoded-codeword cases. Every native result and complete guarded state matches the public candidate. Accepted encoded cases additionally match an independent bit-reversal/entry/consumed-length calculation. All low16-bit reversal inputs and48 high-bit boundary samples match independent bit-by-bit reversal.

Each repeat reports **16 rejected encoded-codeword cases**. Native and public both reject them; rejection is preserved and is not synthesized into success. Aggregate reporting does not identify their exact individual inputs, so it does not independently establish their cause. Public packed decoding treats negative signed look results as insufficient input and retries shorter widths; this is a relevant hypothesis for32-bit words, not a proven classification of all16 cases.

Whole original file, spans, packet dependency, public sources, helper binary/source and protected fixtures are pinned and checked. Caller control word/direction flag and guards remain intact. Both hidden owned runs have60-second timeouts and error-dialog suppression. Original game process is never launched. No runtime failure occurred for407.

Tier1 selects the isolated entry/reversal contract and boundaries; Tier2 covers the reused packet ABI and guarded table ownership. No managed owner, Unity Assets or shipping build changed. Complete codebook setup, vectors, floor/residue/synthesis, live initialization, PCM, physical audio, persistence, Unity performance and C3 acceptance remain uncovered. Existing native timing/save/RNG/input/rendered gates remain binding.

Readable inventory and OpenMaid audio routing retain their previously recorded framing/routing scope; they cannot prove native Huffman arithmetic. Relevant dependency evidence is in `NativeCodecPacketInput.md` and `NativeCodecFloorSynthesis.md`.

Reproduce with fresh directories using `Audit-NativeBook406.py`, `Build-NativeBook407.ps1` and `Test-NativeBook407.ps1`. Static reversal export405 and existing402/399 exports are checked against original bytes before execution.

## Next dependency

Recover vector-add00551150/005513E0/00551690 separately, including dimensions, output indexing, x87 rounding, partial output on EOF, dynamic stack allocation and its security/probe dependencies. Entry407 does not authorize those routines. Then prove floor/residue and genuine whole PCM before joining canonical audio owners.
