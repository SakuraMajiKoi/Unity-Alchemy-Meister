# Native device / audio event-worker contexts476

Independent raw PE/Capstone audit agrees with retained Ghidra exports for all **95instructions** in `00476E80` device creation and `0048A570` event worker. No FPU-control instructions in either leaf. Worker imports independently resolve to Windows wait,critical-section and interlocked APIs. Its only direct call,`0048B5D0` refill,is replaced by an explicit ABI/context spy. No codec output or native refill acceptance from that replacement.

`NativeAudioContexts476HostCompared` runs the same freshly built x86 binary twice after sandbox failure. Actual native device wrapper calls owned real D3D9 HAL/software creation with a hidden,nonactivating64×64 tool window and explicit fixture presentation parameters. No ShowWindow,focus/input,desktop capture or Present. Native mode2 computes software vertex processing0x20 and adds native multithreaded0x4;FPU_PRESERVE0x2 is absent. The actual native wrapper changes creator CW027F→007F and retains007F when already24-bit. Other device/vertex/reset/configuration paths and canonical startup remain separate.

Actual native event worker executes on a bare Windows `CreateThread(...CREATE_SUSPENDED)`/`ResumeThread` topology from each creator CW007F/027F. Owned bank fields,53 real auto-reset events,13 real critical sections,13 channels and native interlocked counters are explicit fixture state. All52 channel/quarter events execute in order through native code;spy sees busy counter1 and the real worker thread. Stop event52 returns native0 before resources retire;all counters return0. Every callback observes CW027F/53-bit and MXCSR1F80. Both creator contexts remain unchanged after the worker. **104callbacks per run,208across two identical binary runs.** This advances earlier370 bare-thread observation to actual native event dispatch/context ownership;it does not execute full native Sound bootstrap,priority setting,refill,decoder or physical audio.

Audited private code is read from immutable pinned age.exe into owned RW→RX pages;every external operand relocates to typed Windows APIs or the labelled refill spy. No PE loader,original entrypoint/game process,original globals or save/AppData access. Owned unexpected exceptions exit quietly without WER dialogs. Only owned child processes are terminated.

Retained failures:

- `NativeAudioContexts476Compared`:cmd ArgumentList supplied literal escaped quotes around vcvarsall;build did not start. Failure `82620b8b9c8dc32060ce366f`.
- `NativeAudioContexts476QuotedCompared`:unbraced inline assembly consumed C++ function terminators;C2267/C2601/C1075. Failure `e513988753553547dd6e2d48`.
- `NativeAudioContexts476BracedCompared`:sandbox native CreateDevice capability rejected;HRESULT originally unreported. Failure `bfc9729fb4feeb2c4478947e`.
- `NativeAudioContexts476HresultCompared`:fresh diagnostic reports HRESULT8876086A at first sandbox creation;CW007F unchanged. Failure `af66c775bca09255c249222e`. Same exact binary succeeds twice outside sandbox;scope change is demonstrated,broader graphics failure cause remains unproved.

No canonical live math globals or startup/worker policy synthesized from these observations. Initial synchronous prefill and worker refill/rewind still need joined native decoder ownership,including context-sensitive coefficient reconstruction proven473/475. Complete producer persistence,canonical VFS/resource/physical Sound,live Unity and C3 rendering/timing/save/performance/user gates remain open. Shipping/protected checkpoints/originals unchanged;factory off. **C3 OPEN;C4 gated.**

Reproduction: fresh `Test-NativeAudioContexts476.ps1` build/run;host-scope `Test-NativeAudioContexts476Host.ps1` reuses pinned successful build and twice tests its exact binary. Host script specifically names the retained HRESULT build;do not substitute an unrelated executable.

Next: join actual native worker dispatch to decoder/refill context and recover native math globals from startup before adopting the managed475 binding.
