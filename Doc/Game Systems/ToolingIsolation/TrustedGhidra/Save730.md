# Fixed archive/catalog/resource dependencies730

`native-save730a` uses its own `launcher_save730a.py`, `profile_save730a.json`, `NativeSave730A.java` and `test_save730a.py`. Fixed targets44E510/44DB20 come from retained44EAB0@44EBD4/44EBBB and729B patched return44ED0C;409120 from729B409B40@409CBF;437CF0 from retained40FAA0@4100BD and728A40A790. The earlier437CF0 export had incomplete/disjoint coverage. No arbitrary addresses or scripts are accepted.

Primary reviewed the729B-derived operation: four fixed targets, ordinary8192byte code windows, aggregate8192byte function-body and4096instruction caps, twice30second decompiles, numeric disassembly and C hashes/lengths only (C discarded), exclusive exports and fresh UUID projects. No patched/disjoint interval is added. Original input, Ghidra/JDK inventories and owned-job source remain pinned unchanged and are rechecked before/after. Same resource/timeout/ownership/quarantine gates; no original process, assets/text/voices, global input/capture, unrelated process control or native runtime changes. See Tools/Artifacts/Save730/native-operation-review-A.json. Source scope review does not establish native semantic completeness.

Run the fixed synthetic tests before live execution:

`C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/test_save730a.py"`

Then the approved fixed operation:

`C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save730a.py" --owner codex-save730a --operation native-save730a --timeout 600 --execute`

Collection and semantic review remain separate. Full native load preservation, caller-state transfer, callback/outcome/adoption and resumed gameplay require independent verification. Shipping save writing and normal candidate execution remain disabled.

20synthetic tests passed in attempt2927fc1684de40239036a50d04eebf4d; live collection passed in fresh attempt933efaa197bc448a9b8c5833dbdcd55b: four functions/577instructions, repeat-equal decompiler hashes, stable input/install/source/research metadata and all four owned processes retired. Actual review identifies409120 as tree rotation and437CF0 as image/resource construction/dispatch; the earlier allocation/release role labels were navigation hypotheses and are superseded. Full indirect/helper/exception and native audio-preservation closure remains open. See Doc/NativeSaveCaller730.md and Tools/Artifacts/Save730/native-review-A.json.
