# Ordinary operand position and dependency coverage

This supplements the immutable [ordinary operand contract](FloatOperandContracts-Codex-2026-10-13.md). It changes no opcode verification, implementation, runtime or acceptance count.

[New position projection](float-operand-positions-codex-ca7dcbd0bdbf478dbaea60af07123f7f/result.json) passes 1,728 reader and 1,512 writer cases. The operand-table base stays fixed while argument positions 1, 2, 7 and 23 select different cells. The payload bank index separately varies over 0, 7 and 23. Adjacent operand tags and bank elements are distinct sentinels. The observed reader/writer scratch value must equal the selected cell. This addresses the earlier model's explicit argument-position limitation; it does not expand actual bounds or valid-index production claims.

Ten additional ordinary integer-load cases, two values per integer tag 0/3/6/9/12, confirm the projection returns exact signed integers ±16,777,217 from FILD. A binary32 narrowing step would change those values. The model executes no converter for these reader cases. Float32 fixtures remain ordinary finite values; writer conversion still uses a supplied returning adapter only for small integral values.

The model asserts the unchanged parent source SHA-256 `311a94dc95da4415ed07d45accc1dada8eef3f53c2d092fc0a056dca5dd97ab0`, which asserts both reviewed dependency pins. An independent read-only source review found no fixture defect and checked independent position/index variation and count arithmetic. It did not execute the model. CPU and memory annotation implementations are shared with the parent projection, so this is expanded synthetic coverage, not an independent CPU oracle or native runtime observation. No prior source/result was overwritten or rerun unchanged.

[Retained caller metadata audit](float-operand-callers-codex-d493bf547404405aa1fdbeb130c9db89/result.json) reads only the relevant direct-call metadata of the [bounded handler map](NativeHandlerDependencyMap.md), pinned SHA-256 `fa678d62b544090303ce112244d1ba109b7762a765291a67f03da92866a13284`. It reconciles its selected counts against both independent retained frequency tables. No historical collector was executed and no original instruction text was emitted.

| Dependency | Unique handler graphs | Registration occurrences | Retained direct call sites |
|---|---:|---:|---:|
| Float reader 419C30 | 26 | 26 | 71 |
| Float writer 426CA0 | 13 | 13 | 24 |

Reader-calling opcode IDs in that map: 1CD, 1FD, 1FE, 1FF, 217, 219, 21E, 21F, 220, 229, 22A, 22B, 22C, 22D, 22E, 22F, 233, 234, 235, 2D0, 2D1, 2D2, 2D3, 2D4, 2D5 and 2D7. Writer-calling IDs: 1CD, 218, 21A, 226, 227, 228, 2D0, 2D1, 2D2, 2D3, 2D4, 2D5 and 2D6.

These are conservative graph occurrences and site counts, not dynamic calls or complete whole-program cross references. The selected graphs report no unresolved edges or decode failures under their old bounds, but assumed call returns, missed unregistered boundaries, indirect ownership and dynamic reachability remain limitations. A shared operand contract neither establishes caller purpose nor verifies their arithmetic, ordering, lifetime or integration. For 22E/227 specifically, this narrows the ordinary operand dependency; their remaining matrix, FP, object lifetime and canonical runtime gates are unchanged. Reported restricted investigations remain parked.
