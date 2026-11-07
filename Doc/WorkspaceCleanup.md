# Git and artifact cleanup (2026-11-07)

Keep Unity/VM source, authored tools, settings and plain documentation in Git.
Generated runs, native dumps, copied original data, local saves, downloaded
toolchains and progress-history JSONL stay local. `.gitignore` uses a default
deny policy; adding an ignore rule does not untrack an existing file.

The cleanup removed 391 generated files from the tracked trees without deleting
their local copies: 390 research JSON/text outputs and
`Doc/ProjectProgress.history.jsonl`. Markdown specifications remain trackable;
generated isolation attempts and Ghidra job folders remain excluded, including
their generated Markdown. Readable progress and metadata remain tracked.

Only the two unpublished commits after `origin/main` (`c8cec8a`) were rewritten.
Their messages, authors and all other source/documentation changes were retained.
The published base was verified against GitHub before rewriting. A normal
fast-forward push can publish the repaired branch; no force push is needed.
Previously published history was retained. Verification of the unpublished
object set found no blob over 100 MiB; its largest blob was 6,883,863 bytes.

The old local commits are recoverable from the ignored bundle
`Tools/Artifacts/WorkspaceCleanup20261107/before-cleanup.bundle`, which depends
on the retained published base. Inspect with `git bundle list-heads <bundle>`;
recover into a separate branch using `git fetch <bundle> main:recovery-before-cleanup`.
Do not merge that recovery branch into the repaired branch: doing so would
reintroduce the rejected objects. Git reflogs were retained as well.

## Local artifact retention

The initial `Tools/Artifacts` inventory measured 88.40 GiB. The four largest
folders were `Frontend576`, `CombatC3Animated`, `NativeTraceSandbox` and
`OriginalTextboxProbe`. Cleanup is confined to these folders. Runs from
2026-11-01 onward and all builds/evidence referenced by adopted user profiles
are retained in place. Source edits, coordination records, original data and
save roots are outside the cleanup targets.

- Historical Unity `Build` directories with both `KamidoriPort.exe` and an
  associated `Sources` snapshot are reproducible outputs. Their source snapshots,
  build intent, identities and small logs are retained in place.
- Copied game files are removed only after their bytes match the corresponding
  immutable original by SHA-256. Nonmatching files and isolated fixture/save
  data remain. The copy-removal manifest records each original recovery path.
- Selected historical traces, captures, dumps and binaries of at least 1 MiB
  are stored in ZIP64 archives with their complete workspace-relative paths.
  Small reports and source snapshots remain in place. Every archived file is decompressed and
  checked against its source SHA-256 before its loose copy is removed. Failure
  logs and historical evidence remain recoverable, without implying fresh
  runtime or native acceptance.

Evidence directly needed by the current progress metadata and its manifests is
kept available at its original paths, including large records restored from the
verified archives. Git's object database was compacted without pruning objects;
its storage decreased from approximately 2.15 GiB to 167 MiB.

All inventories, deletion/recovery manifests, archive hashes, the Git repair
mapping and detailed validation are under the ignored directory
`Tools/Artifacts/WorkspaceCleanup20261107/`.

Final measured artifact inventory: **88.40 GiB → 27.96 GiB**, including both
recovery archives, retained recent/adopted runs, source snapshots and small
reports. The cleanup removed 282 historical Unity builds and 1,608 identical
original-file copies. The archives retain 5,141 bulky files; 30 archived files
(388,536,530 bytes) required by current progress evidence were restored and
verified in place. Sizes describe logical file bytes, not a physical disk audit.

Agent validation passed: every archived file's decompressed SHA-256, all current
progress references present, all 21 launch commands in `--check-only` mode, zero
tracked ignored files, Git connectivity, and the unpublished blob-size scan.
The normal push dry run passed without publishing anything. No player was
launched and no gameplay test was performed. Existing source work remains
unstaged. The final additional ignore rules and this note are ready for the
next ordinary commit.

Extract historical evidence into separate recovery folders from the workspace
root, then copy the needed files back to their workspace-relative paths. This
avoids overwriting any evidence that is already present:

```powershell
Expand-Archive -LiteralPath Tools/Artifacts/WorkspaceCleanup20261107/CombatC3Animated-before-20261101.zip -DestinationPath Tools/Artifacts/WorkspaceCleanup20261107/RestoreCombat
Expand-Archive -LiteralPath Tools/Artifacts/WorkspaceCleanup20261107/Frontend576-before-20261101.zip -DestinationPath Tools/Artifacts/WorkspaceCleanup20261107/RestoreFrontend
```

Archives do not contain the deleted reproducible Unity builds or byte-identical
original copies. Rebuild from the preserved source snapshot and recorded build
intent, or copy the original listed in `removed-original-copies.json`. Rebuilt
binaries require fresh verification; historical success markers do not verify
a new binary. Restore pinned evidence before using a historical path/hash as
proof. These local archives and the recovery bundle are not off-machine backups.

For future cleanup, inspect `git ls-files -ci --exclude-standard` for already
tracked ignored files and inspect the unpublished object set, not just the tip
tree. Do not use broad `git clean`, whole-workspace staging, reference deletion
or published-history rewriting to remove local test artifacts.
