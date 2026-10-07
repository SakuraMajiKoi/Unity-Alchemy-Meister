# C3 checkpoint replay configuration

## Contract before implementation — 2026-10-03

Actual compact BTL route depends on authored CONFIG1 preference global0x321D bit0. Existing workspace savev2 stores inputs/host events but relies on caller configuration. Full post-battle save/reload currently passes only after recreating that configuration outside the save. A fresh default session instead enters unsupported animated path and cannot replay the checkpoint. This is a workspace replay dependency, independent of deferred original native save compatibility.

Add savev3 initial replay-configuration snapshot: capture VM preference/current-data cells and audio volume/enable banks, controller bindings, message speed/auto delays/window alpha after authored initialization/configuration transfer, before GAMESTART executes. Capture initial ownership, not final gameplay globals or a patched single flag. Store only authored current-data preference snapshot (integers/strings, no gameplay-table snapshot). Apply at the same initialization boundary before replay; execute every historical input/host event normally. Never resume by directly writing final battle results. Snapshot belongs to session and is immutable; serial arrays/dictionaries copied. Missing audio/binding cells remain absent rather than invented zero values.

Version3 bounded typed payload remains checksummed and atomically published. Read existing versions1/2 unchanged, including pinned legacy Skip event. Validate counts, duplicates, available payload, fixed bank dimensions and exact trailing-data rejection before applying. This does not replace configuration INI persistence, native save recovery or source-script compatibility checks. User/current installed saves and QUICKSAVE+backup remain untouched; tests use owned GUID workspace slots only.

Acceptance: fresh unconfigured session loads post-battle save, every integer/RNG/context/checkpoint matches; preference used by replay is reproduced without probe-side setter. Existing legacy load/backup and configured forecast/cancel checkpoints pass. Corrupt/truncated/duplicate snapshots fail before replay. No dialogue bodies logged/captured.
