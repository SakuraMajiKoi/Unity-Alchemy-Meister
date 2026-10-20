# Unity build context and licensing safeguard649

The earlier646A license-restoration diagnosis was too strong. Its Editor exit198 proves failure to obtain the required entitlement in that process, not absence or expiry of the user’s license. The original failure remains immutable.

646A logged denied WMI hardware queries, licensing-client validation trouble, unavailable token and missing headless entitlement. Independent read-only review confirmed compilation had not begun. The exact installed licensing-client executable has a valid Authenticode signature when checked separately; do not infer corruption from code10 alone.

During649, the same harmless operating-system WMI query failed in restricted execution and succeeded in approved normal-user execution. Unity’s supported `license status --format json` returned exit0, success=true, active=true, signedIn=false in normal execution. No activation, license return, credential inspection, account change or validation bypass was performed. The Hub/licensing-client session had also changed since646A; therefore the evidence does not isolate sandboxing as the sole cause. The actual Editor649B subsequently resolved entitlements and reached script compilation. Its final build result is recorded separately.

## Safeguard

`Tools/Automation/Build-CodexFieldDevelopment646.py` now uses `UnityBuildGuard649.py`:

- Check the exact project Editor version, fresh artifact name/output directory and source/protected-file identities.
- Before Editor launch, test read-only WMI access and query the supported Unity license-status API. Restricted execution records BLOCKED_CONTEXT and launches no Editor. Obtain normal-user execution through the platform approval mechanism; no automatic escape or retry is implemented.
- Require an active license, not sign-in alone. Preserve only status booleans and exit information in build manifests; omit license/account/machine/serial fields.
- Let the Editor perform its own licensing and build validation. Exit198 is BLOCKED_LICENSE_CONTEXT, not a claim about the account. Do not auto-retry unchanged failures.
- Admit output only after exit0, an exclusive fresh build-success649 marker from the actual Editor build method, fresh expected binaries and unchanged source/protected hashes. Never fall back to existing shipping or previous binaries.
- Preserve launch/timeout/failure diagnostics and process ownership. Never control a user-owned Hub/client or change licensing configuration.

21 synthetic classifier/preflight checks pass, including active-without-sign-in, malformed/missing license result, denied WMI, stale/missing marker or output, changed pins, timeout and harmless signature warnings on otherwise successful builds. The real restricted-context build admission test exited BLOCKED_CONTEXT before Editor launch with unchanged protected files. These tests prove admission behavior, not rendering/gameplay acceptance.

Official command reference: [Unity Technologies license status](https://github.com/Unity-Technologies/skills/blob/main/skills/unity-cli/references/auth-license-cloud.md). The documented status command queries existing licenses; activation/return commands were not invoked.

The original canonical FIELD objectives remain unchanged: paired semantic reference comparison, complete presentation and local-input handoff, focused Party/Status/items/return tests and a persistent user player. Saving/loading stay disabled; shipping and legacy saves remain immutable.649 licensing progress does not close C3 or any failed frame gate.

## Actual build and continuation

649B completed a real6000.5.8f1development player build in103.5623seconds: exit0, fresh marker/output identities, no source/protected violations.650A, including the normal-context safeguards and bounded own-process hidden-window fallback, built in33.7341seconds with the same admission checks passing. This establishes that licensing no longer blocks the normal-user build path; no account/license repair was needed.

The first two owned batch diagnostics failed before native preparation because batch mode exposed no matching game window. Failures649PilotA and650PilotA remain recorded; no acceptance is claimed. The fallback enumerates only the current process's thread windows, checks PID/client size, deduplicates and requires exactly one candidate. Standard MainWindowHandle selection separately validates PID. Independent read-only review found no blocking safety/lifetime defect. The continuing diagnostic uses ordinary player window creation with explicit hidden Windows startup settings, no focus/global input and the same fresh650Abinary. This is distinct from normal user lifetime and formal C3 acceptance.

Reviewer-identified timeout/source-deletion result-retention defects were repaired after649Bcompleted;650Abuilt with the corrected runner. Timeout diagnostics are retained before owned-process cleanup, cleanup failure/remaining process status is recorded, and missing source files remain FAIL_PIN_CHANGED without losing the result. Forced-timeout tree retirement has source review but has not been exercised against a real Editor in this phase.

The ordinary hidden-window diagnostic650PilotBreached canonicalFIELD17735/C8@5284, resume5290, after an actual FIELD20Cpublication. Preparation took72.7967seconds; initialization/handoff reported165.3262seconds. Shared Sound, canonical owners and1069Party/Status source preparation survived to this boundary; the same clock binding handed off and local window input attached without exception. The owned diagnostic was terminated only after its READYmarker, with the whole owned process retired. This does not verify physical input gestures, Party interaction/return, native timing, normal user close/cleanup or fast/reference state equivalence.

Startup remains too slow for the intended fast development workflow. Preserve these timings as loading measurements, not gameplay frame passes. A single paired reference capture on the same650Abuild and explicit constructor input0is running separately; normal reference timing/input delays remain intact. Do not infer equivalence from this accelerated result or replay opening per subsequent menu test.
