# Version control scope

The root `.gitignore` excludes files by default. Explicit exceptions keep authored
source, instructions, plans, documentation, build/test scripts, native probe
source, Unity scenes/assets/importer metadata, project settings and package
manifests/lockfiles. Final directory exclusions override those exceptions.
New directories and file types need a deliberate allow rule. Review Git's file
list before committing: an extension cannot prove authorship or provenance.

Original game files, copied/disassembled scripts, saves, third-party tools, SDKs,
Unity installations and generated builds are excluded. This includes readable
text in `Doc/Readable_BIN_Files`. Copied third-party decoder `age_movie.c`/`.h`
are excluded; their license and dependency identity remain included. Retain the
local OpenMaidEngine reference as their current recovery source.

## Unity VM Port recommendations

- Keep `.meta` files: regenerating GUIDs can break scene and asset references.
- Keep scenes, prefabs, serialized settings/assets, shaders and assembly
  definitions. These are authored inputs even though they are not ordinary code.
- Keep `ProjectSettings` with the editor version and both package manifest and
  lockfile. Generated Unity IDE projects are excluded; authored probe `.csproj`
  files are included.
- Keep native plugin source/build scripts. Current `sys4_*.dll` plugins and the
  movie helper executable are ignored and need rebuilding on a fresh checkout.
  Their importer metadata and license notices remain included.
- Explicitly allow original art/audio/fonts, embedded packages, synthetic binary
  fixtures or other authored data when introduced. Check provenance first; never
  broadly whitelist runtime/game-data folders.

## Artifacts and separate backup

`Tools/Artifacts`, caches, builds and test-output directories are ignored. They
are generally reproducible from source, pinned dependencies and local game input.
This does not establish that every current artifact can actually be recreated.

- Back up unique user reference videos/audio/screenshots, manual observations,
  original-save evidence and valuable checkpoint saves separately. Current videos
  in `Doc` and root PNG captures are ignored. Such evidence can be irreplaceable.
- Review `Tools/Artifacts` for hand-written source/fixes, unique measurements,
  dependency identities and acceptance/golden baselines. Move lawful authored
  source into included source folders; curate essential result/hash summaries
  into `Doc`. Proprietary dumps, extracted media and scripts remain excluded.
- Keep small, reproducible synthetic fixtures and essential acceptance baselines
  in a dedicated reviewed folder with explicit ignore exceptions if tests need
  them. Do not whitelist all artifacts, `.BIN` files or saves.
- Preserve dependency versions, hashes, retrieval/build commands and licenses.
  Dependencies that may disappear upstream merit a separate backup.

Ignoring files neither deletes them nor backs them up. Already tracked files
remain tracked until explicitly removed from Git's index. This workspace had no
Git repository when the policy was created; none was initialized in the workspace.
