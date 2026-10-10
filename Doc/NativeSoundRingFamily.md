# Native Sound buffer/ring family479

Independent raw PE/Capstone audit agrees with retained Ghidra for **six functions,707instructions,38direct calls,36indirect calls and50branches**: base4034C0,Sound base48C070,buffer constructor48B400,Stop48B500,Start48BD20 andring refill48B5D0. Two constructors use six total FS chain operands;their original exception handlers must never execute in an owned oracle. Literal/call/import/cookie/virtual operands are retained numerically;no original diagnostic strings decoded.

NativeStart performs synchronous refill1/2/3 before Play when Resume2464 is0;Fresh245C controls prior Stop/position-zero/current-vtable rewind. SeekBytes246C can require additional refills before resetting position/seek. Actual native worker later dispatches quarter refill. Refill uses actual decoder slots+8 decode,+10 length,+C data,+14 rewind. EOF can keep leftover bytes before rewind;drain stages2→3→4→0 precede Stop. These ownership boundaries cannot be replaced by whole-stream decoding task478.

Stop/Start share real gate pointer2474 and counter pointer2478. Nonnegative decrement is deliberately retained;it is not balanced lock depth. Stop entered from worker can therefore change retained bank counter. Constructor-zero or isolated-worker counter assumptions from476/478 do not establish every live refill/Stop state. Existing managed contract already retains this unusual behavior;next actual native execution must compare it.

Audit corrections/failures retained:

- SETE/SETNE Capstone aliases must match Ghidra SETZ/SETNZ;initial mnemonic rejection `16188014188b2c3c1f19c7e4`.
- Initial expected global/SEH set rejected `11bd54cf944b9ba461712a72`;diagnostic rerun `b87d305362683321637bdf7e` identifies indexed LEA `[EAX*4+4]` at48BE1F as address arithmetic,not global memory read,and six FS operands. Audit preserves the LEA separately.
- Assumed base-vtable instruction marker4034C0 rejected `6ca9c5b3da29344c856effdf`;actual MOV base vtable is4034C2. Corrected audit identifies vtables by recovered literal and destination operand instead of guessed marker.

`NativeSoundRing479Audit.json` is **static evidence only**. No original/native function executes in479;no new managed/Unity/production acceptance. External copy/set/cookie,diagnostics,buffer/decoder virtual contracts and valid/error/lost-buffer/lifetime behavior require separate owned execution. No unsupported operation may become a no-op.

Originals/checkpoints/shipping unchanged;factory off. **C3 OPEN;C4 gated.** Next bounded milestone: actual native constructor/Stop/Start/refill with owned buffer and scripted decoder,byte/state/call-order comparison against existing C# services. Then join genuine Ogg,actual worker and physical Sound under canonical startup/persistence/timing gates.
