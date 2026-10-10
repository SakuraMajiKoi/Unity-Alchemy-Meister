# Managed physical Sound owner490

`Sys4NativeDirectSound.cs` adds the managed physical Sound owner and `Sys4NativeOggSoundFactory.cs` the0048AF80 factory callbacks. No production path constructs them;factory remains off.

Recovered native contracts (pinned Ghidra exports `NativeSound365Bindings/function-0048a710.txt`,`-0048a7b0.txt`,`NativeSound365Bootstrap/function-0048a570.txt`,`NativeBufferRetirement483Functions/function-0048bb00.txt`,`NativeSound372BankPolicy/function-0048af80.txt`):

- `0048A710`: disabled538→1;load `DSOUND.DLL` into+418,`DirectSoundCreate` into+41C;failures log GetLastError and return0.
- `0048A7B0(window,mode,arg4)`: disabled→1;absent create→0;`DirectSoundCreate(NULL,&+408,NULL)`;+420=arg4;cooperative level mode0→3,1→2,else1;primary buffer flags`0x81` into+40C then looping Play(result ignored);silence secondary flags`0x18188`,`0x15888`(88200) bytes,mono44100/16 into+410;Lock(result ignored),88200 zero bytes through first pointer,Unlock,looping Play;53 auto-reset unnamed events at+424;worker0048A570 created suspended,resumed,priority2;returns1.
- `0048A570`: `WaitForMultipleObjects(53,events,FALSE,INFINITE)`;52 exits;otherwise channel gate/counter/refill (existing `DispatchNotification`).
- `0048AF80`→`0048B400` passes `&events[4·channel]`;`0048BB00`: CreateSoundBuffer`{0x24,0x18188,ring,fmt}`→+40C,QueryInterface IID at0059DF70→+410,positions`{0,ring/4,2ring/4,3ring/4}`(signed division) with the channel's four events,SetNotificationPositions(4).

Managed mapping: raw COM vtable calls through `Marshal.GetDelegateForFunctionPointer`;host-ABI descriptor sizes (scoped367:x64 is not a native32 byte match). Lock regions read back into managed staging and written back on Unlock,so bytes refill does not write keep their physical contents. IID bytes at age.exe0059DF70 independently re-read (`Check-NativeNotifyIid490.py`) equal `IID_IDirectSoundNotify`.

Intentional,documented divergences: System32-only `DSOUND.DLL` search (blocks DLL planting;native uses default search order);uncaptured native memory paths (failed silence Lock,short lock,event creation failure,nested lock) reject instead of overrunning;owned bank retirement order (event52→worker join→silence/primary/device release→events→module) because the native bank destructor is not recovered;worker exceptions fail closed.

`PhysicalSound490Compared` passes (`Tools/Automation/Test-PhysicalSound490.ps1`):4 cases(initial24/53×loop0/1) on the pinned native485 owned silence stream `647EF4B2…`,owned hidden non-activating1×1 window,real System32 DirectSound,codec489 worker. **20 actual DirectSound notifications on the managed worker;every quarter sequence,gate counter before refill/after dispatch (including retained drain-stop `1/−1`),settled ring hash and quarter mask equal actual native485 rows,twice with identical deterministic observations**;Unity6000.5.8f1 editor Mono run of the same4 cases passes87 checks. Bootstrap state(53 events,highest-priority worker,silence playing/looping,primary format414 once),physical unload,codec logical retirement,resource close and event52 worker retirement verified.

Observation only: synchronous codec RPC refill took ~10–17 ms per44100-byte quarter on the Sound worker (500 ms quarter period). Not a gameplay frame measurement;no16.67 ms claim.

Retained failures: test-oracle defects `c42baad6800d31af006f8af7`/`3db3ee0cb79fa7f89a0224e7`(assumed counter0;native records−1) and `5fba1a1821ad2cbba7de3985`(codec diagnostics mixed with Sound diagnostics). Runtime unchanged by those corrections.

Boundaries: explicit diagnostic whole-ring prezero(485 boundary),gain callback fixture(physical volume mapping0048B2F0 unassessed),owned window instead of the canonical game window,no audible content,no Unity AudioSource replacement,no canonical startup(00415A20/00406980),persistence,player deployment,gameplay timing or user acceptance. **C3 OPEN;C4 gated.**

Next: physical gain mapping evidence,then version the Sound producer state(channel/ring/codec/worker epochs) for fresh native-timing persistence and join canonical startup through the game window.
