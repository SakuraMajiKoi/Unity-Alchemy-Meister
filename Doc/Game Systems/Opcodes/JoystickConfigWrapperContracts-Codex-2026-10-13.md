# C-007 joystick mapping bounds and authored configuration

Native 0x107 handler **0x0041F530** sets frame progress five, evaluates **operand 2 before operand 1**, then writes the second operand word to VM+0x89C+4*slot only when the first operand is **unsigned ≤31**. Negative slot words are rejected by the same unsigned check. The mapped source-button word is not clamped by this handler. This is mode-zero configuration at inputOwner+0x494+4*slot, with inputOwner=VM+0x408.

Native 0x106 handler **0x00429A40** sets frame progress three and passes the raw DWORD at VM+0x898 (inputOwner+0x490) to integer writer 0x00426750 for operand one. There is no clamp or live hardware query inside this handler. Its field's producer/defaults and admissible range remain unknown; raw negative prepared words do not establish that authentic initialization can produce them. Readable naming of this query as joystick-button count is a semantic hypothesis consistent with the configuration context, not proof of the field's producer.

[Native wrapper model](joystick-config-wrappers-codex-630051a91ef14c1bb7261bc4c29cfc9c/result.json): **31 retained rows**, pinned native whole-window hashes, primary ModRM/E8 targets and CMP31/JA identities, **64 mapping cases and 12 count-query cases**. Readers/writer are explicit supplied adapters; progress, evaluation order, skipped writes, raw count words and saved-register restoration are checked. Case counts describe executions; -1 and 0xFFFFFFFF represent the same slot word. No operand-tag/reader/writer failure or complete ABI proof is added.

[Authored R2 audit](joystick-authored-config-r2-codex-9922478eb8a842b9bab01a37fecfcea1/result.json) freshly reads the catalog-selected translation-profile bytes and matches the Readable manifest and output hashes:

| File | SHA-256 | Selected sites |
|---|---|---|
| SYSTEM4.BIN | `5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf` | 0x107 at bytes 0x77C..0x7E0, stride20, literal slots0..5, global-int indices0x3211..0x3216 |
| CONFIG.BIN | `07f56d56f8bb917edfa41cc9ce28738dda61dc29efadfaf5133ce14df61f4010` | 0x106 at byte0x84, output global-int0xFD49B |

Those global-int operand words use **tag three**, independently read from fresh bytes. The [first authored audit](joystick-authored-config-codex-71172bd31ace4b02a8ec71b06ef6aed2/failure.txt) assumed tag two and failed; its original source/attempt remain preserved. R2 corrects the expected framing after a separately hashed numeric BIN-copy check, without rewriting game files or Readable material. The six authored mappings reference dynamic global values; **physical button defaults cannot be replaced with the literal slot numbers**.

Effective input selection checks patch `.aroduc`, patch normal, root `.aroduc`, root normal and archive range. These two selected bytes match the base Readable versions. Configured Mods/Remaster and an actual running session VFS are not established; do not mistake this candidate translation profile for current session evidence. Only seven relevant numeric sites and catalog metadata were exposed; no dialogue, string payload, protected assets, original process or host API was used.

Scoped OpenMaid source observations are hashed in the authored result: its mapping setter applies an unsigned32 slot bound and stores the physical-button word, whereas its count query obtains a host count and clamps negative values. That is a secondary source snapshot. It does not establish native producer equivalence or a runtime defect: the native field initialization/domain and host bridge need their own proof. No implementation/test execution or Claude-owned edit occurred.

This strengthens [joystick query/transition contracts](JoystickInputContracts-Codex-2026-10-13.md): mapping slot bounds are known for mode zero, source bit shifts still mask31, and the held/transition loop's separate inputOwner+0x40C bound must retain its own initialization/domain. Remaining C-007 dependencies include that producer, calibration/admission, cached buffer initialization/failure/lifetime/concurrency, dispatcher flag meaning and pending resource owner. Restricted operations and divide-by-zero work remain parked.

Reproduce `project_joystick_config_wrappers.py` and `audit_joystick_authored_config_r2.py` with the isolated known Python command; every execution allocates fresh evidence. Native/runtime/production coverage counts are unchanged.
