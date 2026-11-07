# Batched save/load dependency investigation758

User decision2026-10-27: continue autonomously without routine milestone stops; prioritize investigation and complete requirement discovery, then implement outstanding work in batches. At least one previously outstanding requirement must reach its recorded acceptance target before completion. All investigations/completeness and safety gates remain binding; this decision does not authorize claiming an exhaustive graph prematurely. The persistent goal remains active across these batches.

## Observed graph and limitations

The first central graph consolidates accepted same-image native exports, opcode-handler roots, calls/tails, import boundaries, indirect calls and listing gaps. [GraphC](../Tools/Artifacts/Save758/restoration-graph-C.json) has18scope roots,264observed reachable entries,115pinned entry/interior listings and1050observed edges;149entries still lack exports.421frontier records include imports, indirect dispatch, listing/table gaps and missing targets. These are overlapping graph observations, not421new product requirements or proof that every required root has been found.

Two reviewed batches collected16persistence/writer/callback/path/reset/surface roots,2921new numeric instructions.40safety checks passed and all8owned native-tool processes retired. Pinned input/source/install/research/quarantine/resource gates remained intact. Repeated decompiler hashes agree; only numeric listings/hashes leave the process. No original executable or file API was executed. Runtime757A and its B7/adoption/writer guards are unchanged.

GraphA's entry-only index initially reported55768Dmissing even though it is present inside556878's retained body. GraphB/C retain that target as an explicit listed interior address, not a new function-entry claim. Original artifacts remain. Selecting the larger listing with fewer direct gaps is only an evidence-selection heuristic; neither it nor an edge count certifies semantics, branch feasibility, types, aliases, exceptions, async activity or resource ownership. Calls/imports/virtual slots remain pending contracts until their own proofs are joined.

Existing MCP identity was verified. Its20function catalog can answer bounded observed references but does not cover these new batches. One limit32query was refused; corrected10entry pages succeeded. No catalogue refresh or host-configuration write occurred. A metadata-index JSON assumption failed on older malformed result records; the failure/source are retained, unreadable metadata is excluded explicitly and not repaired. Three distinct guessed source/document/probe filename reads failed and were retained; each was replaced by filename discovery, with no unchanged retry.

## New requirement W10

Fresh native1AB/428C50 and1AC/428D30 invoke fixed imported DeleteFileA/CopyFileA on two path formats whose suffixes are DAT thenSTH. The first operation's failure sets1; the second failure overrides with2; both operations are attempted. NativeCopyFile receives bFailIfExists0. This identifies paired slot deletion/copy, not a shared/global payload reader. Full path literals are not exported.

**[NEW] W10**, revealed byW06/W08/L02/U02/I03: inventory and implement authored paired-slot copy/delete semantics, source/destination/overwrite and partial-failure handling, input/confirmation guards, isolated-root confinement and original/evidence immutability. Native operations are not pair-atomic. The port still must meet its stronger pre-adoption/write safety requirements and must not enable shipping writes. No real copy/delete was run in this investigation.

Microsoft documents nonzero success/zero failure for [DeleteFileA](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-deletefilea) and [CopyFileA](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-copyfilea); the latter permits overwriting when its final argument is false. These primary API observations support interpretation of the fixed import/argument evidence, not actual execution or transactional guarantees. Observed2026-10-27.

## Batch order and acceptance

1. Preserve/expand the central graph and requirement-to-owner/call-site map; distinguish ordinary successful restoration from error/cold-constructor branches without erasing either. Include numbered writers/readers/header/thumbnail/delete/copy, shared/read-text/configuration, callback/AE, native unsaved owners and resource lifetimes.
2. Use the consolidated frontier to resolve missing contracts in related batches. Reuse earlier parser, buffer, heap, local/frame and input/audio evidence by exact pin/scope. Avoid another chain of disconnected leaf tests while the reachable integration frontier remains fixed.
3. Implement independently reachable requirements as a batch. M07's actual Unity-player saved-string codec/lifetime proof is a concrete next target; its integration target is separate from full resumed Visual Novel Mode/gameplay acceptance. Do not mark it done before the actual player and all admitted string owners pass.
4. Continue through complete callback/saved prologues/AE, reconstructed-outcome validation, adoption, original-save gameplay, isolated writing and performance under the original gates. Finish the restoration dependency audit before claiming all requirements are known. U01–06 remain unfinished.

The [persistent checklist v67](SaveLoadChecklist.md) retains all121old IDs/states/targets/discovery parents and addsW10:122known,38scopedDONE,84outstanding,15blocked.83start+1new-0closed=84current. Implementation/component/integration/resumed-gameplay acceptance stay independent. This is an investigation batch, not a stop or full-system acceptance.

Agent test:40native safety checks/two fixed static jobs/16exports2921instructions, completed-job/pin/direct-listing and fixed API/extension checks. No new Unity/gameplay/frame test;757A remains the verified runtime. Current User test optional:existing709C Workshop Mode→System→Save/Loadpages→Return,menusonly. Next actionable step: verify the graph inventory, then execute the actual Unity saved-string owner/codec/lifetime batch while continuing uncovered persistence-root investigations.
