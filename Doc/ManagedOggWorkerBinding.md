# Managed Ogg isolated host/worker binding474

`ManagedOggWorker474OwnedCompared` passes twice on identical freshly built assemblies: **64-bit managed host,32-bit public Vorbis1.0 codec worker;90 lifecycle/safety,34 non-silent stereo and2 transport safety checks per run**. The host links the existing `Sys4NativeOggInitialization`,decode,resource cursor and quantizer unchanged. Only public codec arithmetic/storage lives in the child. No original executable fragments enter this binding.

Owned binary protocol version1 uses request sequence,bounded payloads,explicit precision acknowledgement and planar float transfers. No native pointer crosses the process boundary. Fixture-only pointer tests become actual worker pointer-presence queries,not fabricated addresses. Resource reads,cursor ownership,header/decode/EOF cleanup and S16 conversion remain managed host operations. Diagnostics remain empty/opaque metadata; no audio audition.

Pinned unchanged public codec DLL/source384 is reused. Native473 independently verifies the explicit mixed-context PCM hashes checked here. Both fresh host runs retain all four384 initial/decode stereo hashes; accepted native same-context and53→24 results are unchanged. These are controlled fixture contexts,not observations of native startup or worker scheduling.

Tests cover invalid input reservations,packet/PCM lifetime,EOF,rewind,caller x87 restoration in the worker,logical retirement before DLL unload,unsupported precision and forced owned-worker loss. Worker death fails closed and never establishes logical codec retirement. Child processes launch hidden with bounded responses/lifetime and quiet Windows error mode; only owned PIDs terminate.

Retained failures:

- `ManagedOggWorker474Compared`: generated both codec interfaces while also linking their original declarations;CS0101/CS0111 compile rejection. Corrected generator extracts only the two otherwise unavailable Sound interfaces. Failure `fec7fcebf082127c996c964d`.
- `ManagedOggWorker474ContractsCompared`: runner assigned PowerShell reserved `$Host`;builds completed but no test ran. Corrected runner uses `$hostAssembly`. Failure `8027e14fb2c535632e070ec7`.

This is a Tools-only transport candidate,not a production architecture acceptance. Synchronous per-call RPC has not passed gameplay16.67ms or audio-refill scheduling; eligible preparation/background work still needs real owner timing. .NET8 harness is not Unity integration or portable backend support. Live CPU/math/FPU startup/prefill/refill/rewind provenance,full producer/raw-state persistence,canonical VFS/Sound ownership,actual Unity physical audio and all C3 presentation/timing/save/user gates remain open. No missing timestamp synthesized. Shipping179/checkpoints/originals unchanged;production factory off. **C3 OPEN;C4 gated.**

Reproduction: `pwsh -NoProfile -File Tools/Automation/Test-ManagedOggWorker474.ps1 -Output <fresh workspace artifact path>`.

Next bounded proof: managed host initialization/decode/rewind context matrix against native473,including coefficient reconstruction after context change. Then recover real startup/worker context before any production binding.
