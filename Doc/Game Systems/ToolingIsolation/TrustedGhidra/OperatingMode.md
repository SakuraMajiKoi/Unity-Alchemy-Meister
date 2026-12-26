# Active mode: trusted Ghidra 12.1 research

The user's explicit **2026-10-12 Trusted Ghidra Exception** supersedes the former VM prerequisite for approved Ghidra research. It permits the existing Ghidra 12.1 installation, its required Java/native workers and normal user-level application preferences/AppData/cache/log/temp activity. This is a **trusted application workflow, not an OS sandbox**. The stronger [offline-VM design](../ExecutionBoundaryDesign.md) remains optional for future higher-assurance isolation. Historical investigations/results/failed attempts remain valid records of their authorization and proof scope at the time.

The original [isolation_guard.py](../isolation_guard.py) remains unchanged and non-executing. It supplies cooperative fresh allocation/exclusive writers to the new wrapper; its execution API still refuses everything. Other tools do not inherit this exception. No admin elevation, account/ACL/registry security change, service installation, Windows upgrade, drive mapping, global environment change, original-game execution, destructive project flags, unrelated process control or runtime/progress modification is authorized.

## Approved operation and invocation

Current allowlist: **`native-entry-check`**, implemented by [NativeEntryAcceptance.java](NativeEntryAcceptance.java), and the separately reviewed fixed **`native-history679`** and **`native-save710`** operations documented in [History679](History679.md) and [Save710](Save710.md). The unchanged entry operation imports only the previously pinned `Original Translated Game/age.exe`, without auto-analysis; disassembles a 64-byte entry window, creates/locates its function and invokes the native decompiler twice with 30-second bounds. Exports are numeric metadata and C-output hashes/lengths, not game text/assets or decompiled source. It makes no opcode-semantic, runtime-implementation or execution-parity claim. The separate679/710 operations retain those ownership/isolation gates with six fixed engine helpers each, reviewed source/profile pins and their own launchers; neither accepts arbitrary addresses or scripts.

The separately reviewed fixed **`native-save710b`** payload-helper operation is also allowlisted under [Save710](Save710.md), using its own pinned source/profile/launcher and fresh attempt. It retains the same restrictions and accepts no arbitrary addresses or scripts.

The separately reviewed fixed **`native-save710c`** dependency operation is allowlisted under [Save710](Save710.md), with its own source/profile/launcher and six fixed settings/string/catalog/constructor targets. All preceding ownership, resource, pin, quarantine and fresh-attempt gates remain unchanged; no arbitrary target or script is accepted.

The separately reviewed fixed **`native-save710d`** tokenizer/lookup dependency operation is also allowlisted under [Save710](Save710.md), using its own pinned files and six fixed targets. It preserves the same restrictions, bounds and exclusive fresh attempts, without arbitrary target/script input.

The separately reviewed fixed **`native-save710e`** closes three direct character-boundary/search dependencies under [Save710](Save710.md). Its own pinned source/profile/launcher narrows the workload to three targets; all preceding safety gates remain unchanged.

The separately reviewed fixed **`native-save711a`** integer-load dependency operation is allowlisted under [Save711](Save711.md). Its five fixed targets, reviewed source/profile pins and unchanged ownership/resource/quarantine gates admit only static numeric research, with no arbitrary addresses, scripts or original execution.

The separately reviewed fixed **`native-save715a`** fresh string/pointer dependency operation is allowlisted under [Save715](Save715.md). Exactly409850/409870/4277A0/427840 are admitted through its pinned source/profile/launcher. All existing ownership, resource, numeric-output, quarantine and fresh-attempt gates remain; no arbitrary targets/scripts or original execution are admitted.

The separately reviewed fixed **`native-save715b`** direct pointer-helper operation is also allowlisted under [Save715](Save715.md). Its exact4261A0/416900/416810 targets come from completed715A call instructions. The same reviewed fixed-operation/source/profile, exclusive output, ownership/resource and quarantine gates apply, with no arbitrary target/script or original execution.

The separately reviewed fixed **`native-save715c`** indirect-case collection operation is allowlisted under [Save715](Save715.md): the same three helpers with only their exact fixed12/9/9-entry engine-code tables426720/416A00/4168DC. Table targets must stay inside their fixed function-code windows. Data definition/function-body updates affect only the fresh imported project. All existing output, ownership/resource, input/install/source-pin and quarantine gates remain. Successful collection does not establish branch/semantic completeness without output review.

Safe static/synthetic checks:

Fixed **`native-save970a`** under [Save970](Save970.md): 4553C0/450410/451E10, exact windows, 2048 instructions, 20 safety checks, all limits retained; source reviewed by the primary on 2026-12-26. No arbitrary target/native execution/semantic grant.

Fixed **`native-save782a`** under [Save782](Save782.md):4provenrawINIreceiverCALLtargets;unifiedfull/historical/windowadmission/20safetychecks/alllimits.No original/API/registryexecutionorsemanticgrant.

Fixed **`native-save781a`** under [Save781](Save781.md):48C120plus6pinnedtableblocks;21safetychecks/alllimits;no arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save779a`** under [Save779](Save779.md):7provenaudioCALLtargets;67jobs/141windowsreuse/20safetychecks/alllimits.No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save777a`** under [Save777](Save777.md):8pinned776directCALLtargets,66fulljobs/141windowsreuse,20safetychecks/reviewedfixedarray/alllimits. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save776b`** under [Save776](Save776.md):48AF80/469BE0fullfunctions+4verifiedCOMCALLforwardfragments(256bytes/128instructions),neverguessedentries;retainedArefusal/noanalysisunchanged/21safetychecks/alllimits. Noarbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save776a`** under [Save776](Save776.md):4fixedCOMCALLcandidates→analyzedcontainingfunctions(no guessed entries),48AF80/469BE0;revieweddelta/21safetychecks/alllimitsretained. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save772a`** under [Save772](Save772.md):44C8B0/561C4E/5604AC/55E25F, reviewed771Anames/array/scopeonly;fullaccepted/windowreuse/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save771a`** under [Save771](Save771.md):412CF0/561B7E/561B95/55C488/55C998, reviewed769Cnames/array/scopeonly;fullaccepted/windowadmission/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save769c`** under [Save769](Save769.md):413C40/55C207/561C57/56058B/56053D, reviewed769Bnames/arrayonly;fullaccepted/windowadmission/all20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save769b`** under [Save769](Save769.md):55C1FE/557DCA/557EE7/41A0B0, reviewed769A names/array only;accepted-entry/interior/windowreuse admission andall20safetychecks/limitsretained. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save769a`** under [Save769](Save769.md):4165C0/557EB1/49610F/40BBA0,allacceptedentry/interiorandnumericwindowreusechecksfirst. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save766d`** reporter handle cleanup and format ranking/guard helpers under [Save766](Save766.md):431B70/4907C5/49616E,full59accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save766c`** reporter base/destructor and device format helpers under [Save766](Save766.md):431B60/476600/49079A/49083C,full58accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save766b`** reporter lifecycle/direct-global consumer under [Save766](Save766.md):4765A0/431B90/5731E0/573280,full57accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save766a`** Data map lifecycle/surface allocation under [Save766](Save766.md):490A22/431700/431730/431590/431D30/409AE0/413C70/40E270,full56accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save765e`** Data lifecycle/nested surface argument adjuster under [Save765](Save765.md):431800/4304C0/430500/431690/490DD7;full55accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save765d`** surface retirement/creation/vector callees under [Save765](Save765.md):46B1B0/490DFE/4034D0/40A4C0/433490/46A3D0,full54accepted-entry/interioradmission first. Reviewed765Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save765c`** relatedsurfacecreate/destructbodies under [Save765](Save765.md):433560/46CB70/433670/46B020from765Bcalls/fixedtables. Full53acceptedentry/interioradmissionfirst;reviewed765Anames/array/scope only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save765b`** baseconstructor/secondarysurfacevtable receivers under [Save765](Save765.md):4034C0/433640/46CC20/4321D0/46B470fromfixed765Acalls/PEtables. Fullacceptedentry/interioradmission first;reviewed765Anames/array/scope only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save765a`** secondary-surface constructors/errorreceiver under [Save765](Save765.md):exact4334F0/46AF00/431C00frompinnedcallers;allacceptedentries/interiorscheckedfirst. Reviewed763Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save763b`** resource continuation batch under [Save763](Save763.md):630000jumpfragment,44DB20/44E510/47B700from763Adirectsites. Reviewed763Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save763a`** source-open/secondary-resource restoration callees under [Save763](Save763.md):exact44EAB0/47E4F0frompinned40FAA0. Reviewed761Anames/array/scope only;alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save761b`** shared-string fallback/registration/destination batch under [Save761](Save761.md),threefixed761A/760Bsites;reviewed761Anames/array/scope delta only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save761a`** startup/settings/shared-lookup dependency batch under [Save761](Save761.md),four fixed760graph/provenance targets;reviewed760A names/array/scope delta only,alllimits/20safetychecks retained. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save760b`** map/string/lifetime dependencies under [Save760](Save760.md): sevenpinned760Adirectcallees plus catalog1AAlookup;reviewed760A names/array delta,all limits/20safetychecks unchanged. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save760a`** shared/read-text dependency batch is allowlisted under [Save760](Save760.md). Sevenfixed retainedgraph/constructor/shared-key targets;758A names/array-only reviewed delta,allgates/20safetychecks unchanged. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save758b`** persistence-writer/ownership-root batch under [Save758](Save758.md) admits eightfixedcatalog/directcall/retainedspecification targets;reviewed756A fixeddelta retainsallgates/20safetychecks. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save758a`** batched persistence-root investigation is allowlisted under [Save758](Save758.md). Eightfixedcatalog/return-dispatchroots;reviewed756A name/target/scope delta retainsallgates/20safetychecks. No arbitrarytargets/nativeexecution/semanticgrant.

Fixed **`native-save756b`** string-allocation operation under [Save756](Save756.md) exactly408F40from756Adirectcall;reviewedfixedtargetdelta retainsall gates/20safetychecks. No arbitrarytarget/nativeexecution/semanticgrant.

Fixed **`native-save756a`** string-growth operation is allowlisted under [Save756](Save756.md). Exactly409990 from pinned40AA90 direct call; reviewed755A fixed delta retains all gates and20 safety checks. No arbitrary targets/native execution/semantic grant.

The separately reviewed fixed **`native-save755b`** TLS lookup/startup/thread initialization operation is allowlisted under [Save755](Save755.md). Exactly55D971/55DC58/55D9E2from755Adirectcalls;ownsource/profile/test/launcherretain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytargets or actualTLS/nativeRNG/APIexecution/acceptance grant.

The separately reviewed fixed **`native-save755a`** TLS/heap-producer validation is allowlisted under [Save755](Save755.md).55DA96directcallee plus568B19/55A4B4fixedbytecandidateentry/callanchor;55A4B4isafragment,notnativeentryclaim. Ownsource/profile/test/launcherretain749Acompletegates;20safetychecks beforefreshjob. Numericreviewrequired;no arbitrarytarget/script/nativeexecution/semanticgrant.

The separately reviewed fixed **`native-save754b`** normalTLS/allocation operation is allowlisted under [Save754](Save754.md). Exactly55DB0F/55C713from754Adirectcalls;ownreviewedsource/profile/test/launcherretain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytargets or nativeCPU/RNG/allocator execution/acceptance grant.

The separately reviewed fixed **`native-save754a`** bank-prefix/allocation operation is allowlisted under [Save754](Save754.md). Exactly558368/556878from753Ainitializerdirectcalls;ownreviewedsource/profile/test/launcherretain749Acompletegates;20safetychecks precede freshjob. No arbitrarytarget/table/script/nativeRNG/allocator execution or acceptance grant.

The separately reviewed fixed **`native-save753a`** normal-loader buffer-provenance operation is allowlisted under [Save753](Save753.md). Exactly409D50/40F0C0/478A40from establishedinitializer/directcall evidence;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytarget/table/script/originalexecution or semantic/adoption grant.

The separately reviewed fixed **`native-save752d`** finally-dispatch/local-unwind-guard operation is allowlisted under [Save752](Save752.md). Exactly55B924/56BCF0derive from752Cdirectcall/registeredpointer;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/scripts/nativecallback execution or acceptance grant.

The separately reviewed fixed **`native-save752c`** array termination/local-unwind/transfer-notification operation is allowlisted under [Save752](Save752.md). Threetargets derive from752Bdirectcalls;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No original/termination execution,arbitrarytarget/script or nativepreservation/adoption acceptance.

The separately reviewed fixed **`native-save752b`** failure-callback/handler-dispatch operation is allowlisted under [Save752](Save752.md). Eightfixedtargets derive from752A/directcalls andthreefixedlevel-zero scope records. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.

The separately reviewed fixed **`native-save752a`** array-unwind/handler operation is allowlisted under [Save752](Save752.md). Exactly558230/560620derive fromcompleted751Ddirectcall/registeredcodepointer;ownreviewedsource/profile/test/launcher retain749Acompletegates. Twenty safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.

The separately reviewed fixed **`native-save751d`** compiler-array EH operation is allowlisted under [Save751](Save751.md). Exactly5605C0/560605/5582D9/55833Ederive fromcompleted751A. Ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks precede freshjob. No arbitrarytargets/tables/scripts or nativepreservation/adoption acceptance.

The separately reviewed fixed **`native-save751c`** copy-table/tail operation is allowlisted under [Save751](Save751.md). Exactly five fixedfunctions/two code-only windows/12fixed tables60codepointers derive from751A. Own reviewed source/profile/test/launcher retain751Acomplete gates and715C/741Bfixedtableprecedent;20safetychecks precede freshjob. No arbitrarytarget/table/script or native preservation acceptance.

The separately reviewed fixed **`native-save751a`** loader buffer/allocation/cleanup operation is allowlisted under [Save751](Save751.md). Eight exacttargets derive from retained loader/fullcontextcleanupdirectcalls;own reviewed source/profile/test/launcher retain749Acomplete gates. Twenty safetychecks precede freshjob. Collection is not native preservation/B7/adoption acceptance.

The separately reviewed fixed **`native-save749b`** full-callback/resource operation is allowlisted under [Save749](Save749.md). Exactly40E6B0/44E650/44E170derive from retained loader/callbackdirectcalls;freshfullcallback required afterlegacy500-row truncation. Own reviewed source/profile/test/launcher retain749Acomplete gates;twenty safetychecks precede freshjob. No arbitrarytargets/scripts or nativepreservation/B7/adoption acceptance.

The separately reviewed fixed **`native-save749a`** cleanup/locale/callback operation is allowlisted under [Save749](Save749.md). Exactly42FE20/42F560/5585E6/55BAD2/55E2A1/55E24F/40E380/431090derive from retained numericdirectcalls. Own reviewed source/profile/test/launcher retain748Bcomplete gates;twenty safetychecks precede the freshjob. Collection is not callerpreservation/B7/gameplay acceptance.

The separately reviewed fixed **`native-save748b`** table/buffer/destructor operation is allowlisted under [Save748](Save748.md). Exactly42FC30/42FCC0/42FFC0/42FFF0/42FBF0/55B992/55B9CBderive from completed748A/747Adirectcalls and two fixed constructor-vtable codepointers. Own reviewed source/profile/test/launcher retain748Acomplete gates;twenty safetychecks precede the freshjob. Collection is not native preservation/B7/gameplay acceptance.

The separately reviewed fixed **`native-save748a`** parser transform/checksum operation is allowlisted under [Save748](Save748.md). Exactly42FE00/42FC20/42F540/42FDB0/42FD60/42FEF0/42FAE0/55BA8Bderive from completed747Adirectcalls;own reviewed source/profile/test/launcher retain747Afixed-target,resource,ownership,pin,quarantine,numeric-output and fresh-project gates. Twenty safety tests precede execution;collection is not caller preservation,B7or gameplay acceptance.

The separately reviewed fixed **`native-save747a`** numbered-load stream/receiver operation is allowlisted under [Save747](Save747.md). Exactly4309C0/403EA0/44E1D0/44E710/478590derive from retained direct calls;own reviewed source/profile/test/launcher retain746Afixed-target,resource,ownership,pin,quarantine,numeric-output and fresh-project gates. Twenty safety tests precede execution;collection is not caller preservation,B7or gameplay acceptance.

The separately reviewed fixed **`native-save746b`** sort-leaf operation is allowlisted under [Save746](Save746.md). Exactly423940/418150derive from completed746Aand retained745direct calls. Own reviewed source/profile/launcher/test retain746A's complete restrictions. Twenty safety checks precede the fresh job;no arbitrary targets/scripts or semantic acceptance.

The separately reviewed fixed **`native-save746a`** remaining-sort operation is allowlisted under [Save746](Save746.md). Exactly4244C0/418F30derive from retained745direct calls. New source/profile/launcher retain745A's fixed-target,numeric-output,resource,ownership,input/install/source-pin,quarantine and fresh-project gates. Twenty safety checks precede execution;collection is not algorithm/native preservation/B7or gameplay acceptance.

The separately reviewed fixed **`native-save745a`** timed-sort operation is allowlisted under [Save745](Save745.md). Exactly424C90/423830/423720/425070 derive from retained425450direct calls. New source/profile/launcher retain743A's fixed-target,numeric-output,resource,ownership,input/install/source-pin,quarantine and fresh-project gates. Twenty safety checks precede execution;collection is not sort parity,native preservation,B7or gameplay acceptance.

The separately reviewed fixed **`native-save743a`** loader/presentation operation is allowlisted under [Save743](Save743.md). Exactly407AB0/44ED50/476EF0/476F30 derive from retained40FAA0and489C40direct calls. New source/profile/launcher retain742A's fixed-target,numeric-output,resource,ownership,input/install/source-pin,quarantine and fresh-project gates. Twenty safety checks precede execution;collection is not native preservation,B7or gameplay acceptance.

The separately reviewed fixed **`native-save742a`** control/host-pump operation is allowlisted under [Save742](Save742.md). Exactly411A40/425450/425320/418EC0/4236B0 derive from retained D4/D5calls and the native timed-manager caller. Its new source/profile/test/launcher preserves all fixed-target,numeric-output,resource,ownership,input/install/source-pin,quarantine and fresh-project gates. Safety tests precede live execution;collection is not native preservation or B7 acceptance.

The separately reviewed fixed **`native-save741b`** operation is allowlisted under [Save741](Save741.md). It retains741A's gates with five fixed teardown/memory/error-case targets and only4348F0's two fixed bounded code-pointer tables,following715C. Its new source/profile/test/launcher and fresh project do not admit arbitrary targets,byte-map/content export or existing project reuse. Safety tests precede execution;native preservation/B7acceptance remain separate.

The separately reviewed fixed **`native-save741a`** image teardown/error operation is allowlisted under [Save741](Save741.md). Exactly403680/403A70/4348F0/434760 derive from retained numeric calls and a fixed image-helper vtable read. New source/profile/launcher retain all fixed-target, resource, ownership, numeric-output, input/install/source-pin, quarantine and fresh-attempt gates. Synthetic safety checks precede live execution; collection is not native preservation or B7 acceptance.

The separately reviewed fixed **`native-save740a`** image-load dependency operation is allowlisted under [Save740](Save740.md). Exactly403650/4036D0/403950/435E90 derive from pinned437CF0 call sites. Its own source/profile/launcher retains the preceding fixed-target, resource, ownership, numeric-output, input/install/source-pin, quarantine and fresh-attempt gates. Synthetic safety checks precede live execution; collection success does not establish native preservation or admit B7.

The separately reviewed fixed **`native-save738a`** caller-preservation dependency operation is allowlisted under [Save738](Save738.md). Exactly457B30/476650/40B030/559E00/557CE0 derive from pinned loader/cleanup/arithmetic call sites. Its new source/profile/launcher retains all existing fixed-target, code/body/instruction, resource, ownership, numeric-output, quarantine, input/install/source-pin and fresh-attempt gates; no arbitrary target/script or original execution is admitted. Twenty synthetic checks passed before the first live attempt; native semantics require separate review.

The separately reviewed fixed **`native-save730a`** archive/catalog/node/release dependency operation is allowlisted under [Save730](Save730.md). Exactly44E510/44DB20/409120/437CF0 come from retained loader/resource and completed729B direct-call evidence. Its own pinned source/profile/launcher and fresh attempt retain all preceding ownership, resource, numeric-output, quarantine, instruction/body bounds and input/install/source-pin gates; no arbitrary targets/scripts or original execution are admitted.

The separately reviewed fixed **`native-save729b`** correction is allowlisted under [Save729](Save729.md). It retains729A's five fixed targets and original return interval, narrowing only630000's entry window to the128 bytes already inspected. Normal code windows and aggregate body/instruction caps remain. The failed729A project/evidence stays immutable; this operation uses its own pinned source/profile/launcher and fresh attempt with all preceding gates unchanged.

The separately reviewed fixed **`native-save729a`** resource/tree/patched-opener operation is allowlisted under [Save729](Save729.md). Exactly40A720/40AC70/409B40/409180/630000 are admitted from completed728A/retained native evidence. Only630000 additionally admits fixed original return interval44EC27..44ED26, whose two branch destinations are established by pinned executable metadata. Existing source/input/install, body/instruction, resource, quarantine and exclusive fresh-attempt gates remain; no arbitrary target/script or original execution is admitted.

The separately reviewed fixed **`native-save728a`** load/audio-helper operation is allowlisted under [Save728](Save728.md). Exactly4310C0/40A480/40A790/40AF50/40AB90/46E1C0 are admitted from retained loader/reader direct-call evidence, through its own pinned source/profile/launcher. All preceding ownership, resource, numeric-output, quarantine and fresh-attempt gates remain unchanged; no arbitrary target/script or original execution is admitted.

The separately reviewed fixed **`native-save720b`** existing-key dependency operation is allowlisted under [Save720](Save720.md). Exactly46FCD0/424150/40AA90/401000 are admitted from720A's completed direct-call evidence, with its own pinned source/profile/launcher. All preceding safety and ownership gates remain unchanged.

The separately reviewed fixed **`native-save720a`** configuration dependency operation is allowlisted under [Save720](Save720.md). Exactly472330/42DD80/423F30/46FDC0 are admitted by its pinned source/profile/launcher. All existing ownership, resource, numeric-output, quarantine and fresh-attempt gates remain; no arbitrary targets/scripts or original execution are admitted.

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/test_workflow.py"
```

Prepare and record a fresh preflight without launching Ghidra:

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher.py" --owner research
```

Execute the approved research operation, already authorized by the user's exception:

```text
C:\Python314\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher.py" --owner research --operation native-entry-check --timeout 600 --execute
```

Each command creates a different attempt. A preflight attempt is never reopened for execution. Unknown operations, pass-through arguments, arbitrary scripts/Java executables, changed tool/script/profile pins, existing project/export destinations, reparse paths and ambiguous ownership are refused. There is no original-game, shell, drive-mapping or generic process-launch operation.

## Pins, sources and resource ownership

[profile.json](profile.json) pins the complete Ghidra/JDK file inventories, exact native input and three execution/script sources. [prepare_profile.py](prepare_profile.py) is an explicit static inventory tool, never called automatically by the launcher. Do not regenerate pins to conceal a mismatch. A changed version, module, script, dependency or execution source needs focused review, preserved previous profile/source/evidence, relevant synthetic tests and a fresh acceptance run where behavior changed. New script operations require source review for inputs, exports, resource writes, child behavior, quarantine and bounded workload, then a concrete allowlist/argument implementation and reviewed profile revision. No unreviewed arbitrary extensions are allowed.

[launcher.py](launcher.py) constructs exact argument vectors and starts the absolute pinned JDK entry through [owned_job.py](owned_job.py), bypassing shell/batch/JDK-discovery launchers. JVM options are taken from the pinned Windows/common launch.properties. Environment is a recorded allowlist, excluding inherited Java option injection, plugin paths and secrets. Per-attempt Ghidra settings/cache/temp/home overrides reduce shared-state contention; the user accepts legitimate normal user-level fallback/preferences behavior. No assertion of total host-effect confinement is made.

Projects, database locks, exports, scripts and logs belong to fresh UUID attempts under ToolingIsolation/Attempts. Project name carries that UUID. The script uses CREATE_NEW for its fixed export; the wrapper rejects populated project/export directories. The attempt's `.gitignore` excludes private project/database/cache/settings/temp/home material so original executable data is not copied into tracked/shipping content. No project deletion/reuse/overwrite or automatic retry exists; every retry creates new evidence. Partial/failed outputs remain retained.

Native process creation is suspended until assigned to a fresh anonymous Job Object. Only stdin/stdout/stderr handles are inherited. No breakaway flags are set. Cleanup uses only that job and returned process/thread creation handles; never lookup by PID/name or attach to unrelated processes. Assignment failure terminates only the newly created suspended child; timeout/oversized logs terminate the owned job. Job close kills any remaining owned descendants. This covers normal Ghidra CreateProcess descendants; Job Objects are not filesystem/registry sandboxes and do not cover arbitrary service-mediated launches. Such scripts/helpers are outside this allowlist. [Microsoft Job Object behavior](https://learn.microsoft.com/en-us/windows/win32/procthread/job-objects).

The job has a 25% CPU hard cap and 2 GiB job-memory cap; JVM heap is 1 GiB, available processor count is two, Ghidra analysis CPU count is one. Less than 3 GiB spare RAM or 5 GiB disk rejects admission. Timeout is an integer from 60 to 1200 seconds; default 600. Stdout/stderr above 32 MiB triggers owned-job stop. These caps are safety bounds, not gameplay performance evidence. Do not run during known performance-sensitive Claude/Unity acceptance tests; no other application's priorities/resources may be altered.

## Evidence and failure handling

The manifest records exact argv/environment/cwd/input/profile/script pins, project identity and timeout. Stdout/stderr, Ghidra application/script logs, numeric export and process/job result are retained. Input and installed inventories are checked before/after. Existing game-system research file metadata is compared during the live run; changes are reported rather than overwritten or attributed without proof. This is scoped observation, not proof that every host registry/cache write was traced.

An import failure, compile error, worker failure, timeout, unexpected output route, changed source/pin or ambiguous ownership produces retained failure. Fix only owned wrapper/script sources within the authorized scope, preserve their previous versions/profile and rerun in a new attempt. Never unmap drives, kill by name, rewrite old exports, repair a failed project or modify installed launchers. Quarantine and native-fidelity distinctions remain binding.

The limited live test is expressly authorized by the exception. Routine use of unchanged approved operation/pins does not require repeating the isolation audit or VM setup. Broader opcode research is not part of acceptance and does not resume automatically. Consultation/coordination with Claude remains subject to the existing separate messaging authorization; publication does not grant permission to send unsolicited external messages.

763Bpreexecutioncorrection:630000rawsectionis768bytes,soonlythatfixedfragmentusesentry+767;othersretain8192window. OriginalBdraft/review retained underTools/Artifacts/Save763/NativeB-before-window-correction. Prior8192mappedstatementwithdrawn.21safetychecksrequiredaftercorrection;allotherbounds/ownership/quarantine unchanged. NoBnativejobpreviouslylaunched.
