# Genuine managed sound load487

`ManagedSoundLoad487ScopedCompared` passes twice on one fresh .NET8 host. Each run: **32 cases,96 actions,48 notifications,7544 decode calls,7344 positive publications,4845568 S16 bytes,200 rewinds and16033 checks**. Complete reports are byte-identical.

The frozen486 live decoder/ring workload now enters through unchanged `Sys4NativeSoundBankProtocol.Load`,rather than `AdoptKnownChannel`. Native375 load sequencing supplies the contract: channel construction under bank gate,resource header cursor read/rewind,decoder adoption before genuine Ogg initialization,first primary-format flag before callback,secondary preparation,and retained base-volume application after releasing the load gate. Full actual484 publication/ring/state/callback observations still compare exactly before replacement.

After the notification thread joins,Load replaces each live channel with a new resource/decoder/channel. Old owner stops and closes once;new owner is initialized/fresh;primary-format callback remains once for that bank while gain runs twice. Unload stops/retires the replacement and closes its resource once. Public codec flags and final transport retirement have no live allocations. The tools adapter reuses one public codec worker sequentially after clearing its previous sync/library state;this is not native allocation or physical channel ownership acceptance.

Primary-format and gain callbacks,memory buffer creation and notification actions remain explicit fixtures. No managed physical device/cadence,13-channel production factory,RIFF/AOGG decoding,portable Unity transport,canonical bootstrap,persistence or gameplay performance is claimed. No actual native48AF80 execution occurs in487;its contract derives from pinned native375 assembly and unchanged managed source,while484 provides actual native refill observations. Scope is Tier2 load/resource/decoder/ring/lifetime integration.

First preflight retained failure `90c1d8f1d50eac99cdcac3da`:old full375 manifest includes a changed unrelated Editor movie test. No build/test launched. Corrected runner selects the five unchanged load/resource/gate/ring/playback sources,all immutable375 static evidence and load reports. This does not refresh375's old full Unity/editor claim;no old pins or sources were altered.486 dependencies and current protected identities remain checked in full.

Evidence: `Tools/Artifacts/CombatC3Animated/ManagedSoundLoad487Acceptance.json`. Production factory off;Shipping179,protected checkpoints and originals unchanged. **C3 OPEN;C4 gated.**

Next: promote verified channel ownership into a portable C# service with explicit physical/codec capabilities,then bind real device/notification owners and versioned state before Unity activation.
