# Actual native Sound ring versus existing C#480

`NativeSoundRing480FiniteCompared` passes twice on identical freshly built native x86/.NET host binaries: **12cases,204actions and1428field comparisons per run**. Actual six-function native base/Sound-base/buffer constructor/Stop/Start/refill479 executes in private audited RW→RX pages. Existing C# `Sys4NativeSoundBankGate`,`Sys4NativeSoundBufferPlayback` and`Sys4NativeSoundStreamRefill` link unchanged as independent comparison services.

Owned16-byte rings and scripted decoder exercise8/16bit silence,loop/nonloop,EOF data/leftover consumption,drain2→3→4→0,Stop,initial and repeated Start,synchronous prefill1/2/3,Resume,known seek32 and deliberately positive shared counters. Every action compares complete ring bytes,known native state words,decoder cursor/rewind count,return and exact virtual callback ordering. Real native Windows critical-section/interlocked APIs exercise retained nonnegative decrements,including nested Stop inside Start. Constructor/nested SEH chain restoration,root guards,contiguous Lock/Unlock identity and release are checked. Physical buffer construction/notification setup is explicit fixture adoption;no native allocation/setup claim.

No original PE loader/entrypoint/process/import globals or installed/AppData saves. Original code read privately from pinned immutable image;external copy/move/set/cookie calls use bounded typed owned primitives. Opaque vtable/context/exception identities relocate before execution. Unsupported virtual/diagnostic/error/lost-buffer paths reject loudly and quietly exit owned helper;no no-op substitute. Diagnostic strings not decoded,original handlers never execute,no audio audition. Complete root initialization knownness/physical ownership/persistence still requires later canonical integration.

Retained failures:

- `NativeSoundRing480Compared`:C2440 ambiguous vtable function address from owned `rewind` versus C stdio overload;renamed owned callback. Failure `c0b2f47a5258fb347101c0ea`.
- `NativeSoundRing480QualifiedCompared`:managed scripted-loop fixture grew call list until OutOfMemoryException before native launch. Failure `a260c2c6b40e30f7a75ccf2d`.
- `NativeSoundRing480BoundedCompared`:added fixture10000-call guard identifies case3/action2:sole status0/data10 chunk,loop1,exact leftover exhaustion leaves count0. EOF/data gets discarded without ReadLength,rewind repeats forever. Failure `ed20ecafb9125ac38d0fe37d`.

Finite loop fixture now publishes sole positive PCM chunk with status1;later empty EOF remains status0,as genuine Ogg472/478 does. Nonloop status0/positive-tail and mixed chunk conditions remain tested. This corrects the owned producer scenario,not native/C# runtime behavior or a golden. `NativeSoundRing480NoProgress` twice runs the exact accepted native binary against retained rejected fixture. Actual native refill reaches the same10000-call callback guard,confirming no-progress condition independently. Child exit does not prove logical resource retirement. Genuine Ogg/corrupt-stream no-progress capabilities and missing diagnostics remain separate;no unsupported real stream silently rewritten.

Both accepted finite runs and both expected negative runs preserve source/binary/protected identities. Tools-only Tier2 native-versus-managed buffer/gate/decoder-callback contract proof. No actual Ogg/worker/physical audio,Unity,persistence,active gameplay16.67ms or production acceptance. Shipping/checkpoints unchanged;factory off. **C3 OPEN;C4 gated.**

Next: join genuine native Ogg and actual event worker to real native ring/initial prefill on one channel,including precision transitions,leftover/EOF/loop/counter ownership;then physical Sound/canonical startup/full producer persistence/live Unity gates.
