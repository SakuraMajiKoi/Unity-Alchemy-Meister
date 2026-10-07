# Movie decoder research adapter

`age_movie.c` and `age_movie.h` copied without edits from the user-supplied OpenMaidEngine reference. Retained MIT notice: `OpenMaidEngine-LICENSE.txt`. Exact source hashes and decoder ABI in `dependency-win64.json`. This is licensed third-party decoder glue, not proprietary Eushully code and not proof of native VM semantics.

FFmpeg shared SDK is a local, hash-pinned LGPL build. Verified archive and build configuration remain under ignored `Tools/Artifacts/CombatC2e/Dependencies`; compiler output and library/license identities under `Tools/Artifacts/CombatC2e/Native`. DLLs have not been installed as Unity plugins or into system directories. Retain licenses and corresponding-source/build provenance before any distribution. User game assets are never part of this package.

Build: `Tools/Automation/Build-MovieDecoder.ps1`. Probe: build `Tools/Probes/MovieDecoderProbe`, then `Tools/Automation/Validate-MovieDecoder.ps1`. Exact MPEG bytes come from numeric Engage provenance through the priority VFS. The current wrapper is unpaced: host clock, movie lifecycle and audio output remain separate.

Timeline metadata is deliberately named `DecoderReportedStopTimeMilliseconds`. FFmpeg-normalized timing differs from Unity and standalone DirectShow on the current sample; it must not become native `0x23F` stop time without independent proof. No duration-based combat timer is supplied.
