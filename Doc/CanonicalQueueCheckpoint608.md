# Numeric transition-queue component608

The new internal packet preserves all nine signed command words in ascending signed-key order, including zero/lazy start timestamps and completed durations. It separately preserves whether key traversal was prepared, including the difference between prepared-empty and unprepared-empty queues. Restore creates a new numeric queue referencing the selected manager; it neither prepares targets nor marks that manager dirty.

Capture requires the same manager, no active manager pass and no in-flight enqueue transaction. The new depth marker covers target-preparation callback reentry before command commit and unwinds in finally, preserving nested callback ordering and exception identity. Both capture and restore enforce a caller-selected command budget. Restore rejects malformed version/flags/count/order/truncation before publishing a queue. Command integers retain raw bit patterns; they do not establish valid physical bindings.

Capture still requires a completed whole-session/host-pass barrier on the owning thread. The local checks do not make the queue thread-safe or prevent every VM/Visit/Clear mutation during an inactive manager interval. Full checksum, extent, capability and resource pairing belong to the enclosing checkpoint. Surface IDs and record ranges require the source/target/raster/record/shader graph; this packet does not reconstruct it.

Frozen .NET8.0.403 build `eb70557a224e2e5d844cb8f429c5b4af658d9c9f036d7424a59e6221ed26bb01` passed122 focused queue checks,280 existing queue ownership/command/VM/worker checks,190graphics component checks,13guard/lifetime checks and selected562 session/window/publication/clock/callback regressions. The independent byte-offset oracle covers all fields, cache presence, lazy start, target-failure and nested callback refusal, limits, signed ordering and every truncation. Joined607+608 fixtures restore a fresh manager/control pair and exercise numeric deadlines and its force alias, without physical target preparation.

Delegation: bounded Luna dependency/layout/callback review, primary edits/integration/testing. Review identified that A used a literal force input; B strengthens the assertion to request force from the restored paired manager and pass its actual alias. A remains preserved as an earlier scoped pass. The source-reviewed global barrier limitation is explicit above. No reviewer launched processes.

No GameSession/save-service consumer or acceptance checkpoint is installed. Canonical-save admission remains closed; C3 open/C4 gated. All failed frame, native visual/audio and mandatory user gates remain unchanged. No user test of this internal component is requested.

Next: preserve configured-view raw and prepared words, including stale prepared output at zero range, without resetting or dirtying its paired manager on restore.
