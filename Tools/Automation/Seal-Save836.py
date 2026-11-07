"""Publish the manual-startup correction without promoting physical/native acceptance."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save836'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
proof=read(OUT/'manual-startup-verification-A.json')
assert proof['status']=='PASS_GUARDED_SAME_MANUAL_STARTUP_BRANCH'
assert read(OUT/'user-launcher-check-A.json')['status']=='PASS_CHECK_ONLY_NO_PLAYER_LAUNCHED'
adopt=read(OUT/'adopted-user-profile-A.json')
assert all(sha(ROOT / x['path'])==x['sha256'] for x in adopt['pins'])
core=read(OUT/'core-reuse-A.json');assert sha(ROOT/core['evidence'])==core['sha256']
assert all(sha(ROOT / x['path'])==x['sha256'] for x in core['changed'])
create('title-frame-observation-A.json',dict(status='SAFE_TITLE_INSPECTED_ONCE',frame=proof['titleFrame'],
    observation='Complete safe Title menu is visible, with background/title/menu entries rendered. Captured at authored TITLE idle; independent ready marker confirms DevelopmentInitializing=False and input handed off. No loading overlay remains.',
    priorTownObservation='Final Town1 raw hash f1480d810bf825c05d44fd283d64b2b312d87bb26f719f7db99f5fa3c437222f matches prior830/833/834/835; prior observation reused without reopening pixels.'))
doc=ROOT/'Doc/CanonicalRestoreStartup836.md'
assert not doc.exists()
doc.write_text('''# Original-save manual startup correction 836

The user's 835 manual launcher remained black with the loading label. The manual branch returned before `CanonicalFieldInitialization642.Observe` could service the established LOGO/OP modal startup. The 835 automated input test followed another branch, so its successful load did not verify manual startup. Its transaction proofs remain scoped evidence; the manual-ready claim is superseded by this failure and correction. The original 835 evidence is preserved.

The corrected branch services the existing startup controller until TITLE's authored idle boundary. It then uses the existing ready check, clears initialization, and hands input to the normal persistent window bridge. It does not select New Game. The real manual profile has no diagnostic day driver or timed shutdown. The new explicit guarded diagnostic follows that same manual startup branch, then injects snapshots through the production input capture/filter and verifies the existing real owned-window binding. The diagnostic's opt-in legacy branch omits only the controller call to reproduce the defect on the same frozen binary. Agents never launch the user-only profile or inspect its quarantined output.

Unity 6000.5.8f1 build CodexLoad836A passed before either player ran. The legacy reproduction remained at LOGO.BIN byte0x318, native-modal-manager-pass, A5198=0x2000, initialization true and no handoff or Title. Its observation window was eight seconds after the first startup trace; this is a bounded diagnostic deadline, not a native timing constant. The terminating process left one partial journal row, retained as unknown. The fixed branch reached a rendered TITLE idle with initialization false and input handed off, admitted original SAVE05 through the same production load guards, verified the reconstructed outcome before replacement, retired the old owner, rebound the same window/device, and advanced day0 to day1 through normal Unity Update. The new graph, Sound and Timing retired successfully. The changed-candidate rejection and duplicate-activation guards also passed on this exact build. Final settled Town1 hash matches the prior observed frame. A new safe Title hash was inspected once.

The first Title user row is at journal36959.818ms. This journal includes setup; it is not exact process-launch timing or native acceptance. The old Title load frame reached14770.899ms. The restored ordinary day action took831.3613ms;1826 measured restored Update rows had two above16.67ms, none at or above33ms, and maximum19.017ms. FB128–131 retain every complete slow frame: legacy25861rows/3slow/1>=33/max118.047ms plus one partial; private precommit36passes/1slow/1>=33/max72.9634ms; fixed oldTitle4445rows/20slow/4>=33/max14770.899ms; restoredUpdate1826rows/2slow/0>=33/max19.017ms. Startup/loading and private setup samples remain unaccepted performance observations. The two-second startup/load requirement and broad gameplay/C3 performance gates remain OPEN.

Only Unity-conditional startup/diagnostic code changed. The unchanged834 non-Unity headless core is reused by pinned identity and preprocessor scope; no fresh836 headless run is claimed. No new native collection, format, opcode or core VM behavior was introduced. One primary owner handled this bounded control-flow correction and its guarded regression tests; no subagent was needed. Native equivalence, physical input, persistent user gameplay, other original slots, repeated native Load UI, whole-corpus continuation, persistence, writers and L3–L6 remain separate unfinished acceptance gates. Shipping save/load remains disabled; original inputs were not modified. Every agent test retained the content guard, hidden owned process, in-player snapshots and game-owned capture restrictions.

`Play Original Saves Development.cmd` now calls `Launch-Save836.py`, pinned to the verified836 binary and guarded manual-startup proof. The previous wrapper is retained in Save836. Its exact wrapper `--check-only` passed without launching a player. The manual runtime still uses the persistent835 manual flag, now with the corrected startup implementation. The previous user session had already been quit; no unowned process was controlled.

Checklist112 retains136known requirements:47scoped DONE,89outstanding,14blocked and5selected-route P0. Session20261029-836 starts89outstanding, discovers1(L08) and closes1(L08 at guarded integration scope), ending89. L08's actual physical/manual acceptance remains explicitly unverified; I02/E01/L05 and the other retained acceptance rows are not closed by this integration pass. All twelve groups, earlier discoveries, blocked dependencies, stages and graph22 completeness unknowns are retained. The restoration dependency graph is not exhaustive.

Agent test: exact836 legacy-branch reproduction plus corrected guarded manual startup/visibleTitle/native SAVE05/verified replacement/real window bind/normal Update/day0→1/settled frame/retirement passed. The launcher check passed. Current User test **must**: reopen Play Original Saves Development.cmd; allow about40seconds for Title on this machine, choose Load Data, firstpage SAVE05 (sixth row), and confirm. Allow about15seconds for the selected load; Town should show0Days and1Day should work. This mandatory retest verifies the reported startup mismatch and physical input, not the still-unmet two-second target. Next actionable step: after that entry confirmation, extend the verified loader to the metadata-selected Map Mode original save and verify one ordinary action before broadening admission.
''',encoding='utf-8')
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==111 and d['session']=='20261029-836'
d['document_version']=112
for r in d['requirements']:
    if r['id']=='L08':
        assert r['state']=='unfinished';r['state']='done';r['completed_session']=d['session']
        r['evidence'] += [doc.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save836/manual-startup-verification-A.json']
        r['stages']=dict(
            implementation='836manual startup services the existing initialization controller on non-Title traces; authored Title idle performs ready/handoff. User manual profile remains persistent with no automated selection/day driver or timeout. Explicit guarded diagnostic follows same startup branch and production capture/filter; legacy opt-in omits the controller solely to reproduce835.',
            component='Source-established missing-call correction; unchanged834 headless core reused by verified pins/Unity-only scope. No fresh836 headless test or new native contract claimed. Wrapper command/pinned836binary/fixtures check passed without user-player launch.',
            integration='DONE at selected guarded integration scope on exact836A: legacy LOGO@0x318/modal flag0x2000/no handoff/noTitle reproduced; corrected same manual branch reaches renderedTitle/initializationFalse/inputhandoff, then production-guarded SAVE05/verified replacement/ownedwindowbind/normalUpdate/day0→1/settledframe/retirement. Title capture inspected once; all complete slow frames ledgered FB128–131.',
            gameplay='Actual guarded Unity resumed-day action verified. Physical manual user retest remains MUST after835reported mismatch. Persistent physical/native/other-slot/repeatedLoadUI/persistence/writer/2s/C3 acceptance is NOT closed; retained I02/E01/L05 and other rows remain unfinished.')
    elif r['id'] in ('L05','E01','I02'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix())
        r['stages']['integration']+=';836guarded same-manual-startup legacyrepro and corrected visibleTitle/productioninput/load/day/retirement passed. L08selectedintegrationclosed. Prior835manualreadyclaim superseded;physical/persistent userretest still MUST, no acceptance closure for this row.'
    if r['id'] in ('E02','E03','E05'):
        r['evidence'].append(doc.relative_to(ROOT).as_posix())
        r['stages']['integration']+=';836FB128–131retain all complete >16.67ms,legacy1partialunknown;restored1826rows2slow0>=33/max19.017ms. Startupjournal36.96s/oldload14.77s/private72.96ms remain unaccepted;no2s/broad33ms closure.'
d['critical_path']['outstanding_p0']=5
d['critical_path']['first_concrete_failure']='835manual startup regression is reproduced and corrected in836guarded same-manual-branch proof. Mandatory physical/manual entry retest pending. SelectedTown load/day works;other original profiles/repeated nativeLoadUI/writing/2s readiness remain unsupported/unaccepted. No exhaustive graph claim.'
d['session_status']='USER_RETEST_GATE:836guarded same-manual-startup defect reproduced and corrected;visibleTitle/productioncapture/load/verifiedreplacement/windowbind/normalUnityday0→1/settledframe/retirement pass.136known47scopedDONE89outstanding14blocked/5P0;89start+1new(L08)-1closed(L08integration)=89. Physical/persistentmanual/2s/native/wholecorpus/persistence/writers/C3open;graphincomplete.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
proofs=[doc,OUT/'user-startup-failure-A.json',OUT/'manual-startup-verification-A.json',OUT/'core-reuse-A.json',OUT/'adopted-user-profile-A.json',OUT/'user-launcher-check-A.json',OUT/'title-frame-observation-A.json']
proofs += [ROOT/path/'execution.json' for path,_ in proof['runs']]+sorted(OUT.glob('*-budget-A.json'))
create('component-result-A.json',dict(status='PASS_SELECTED_GUARDED_MANUAL_STARTUP_CORRECTION',
    metrics=dict(total=136,done=47,outstandingStart=89,outstandingEnd=89,new=1,closed=1,blocked=14,P0=5),
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in proofs],
    limits='L08guarded integration only. Mandatory physical/persistent userretest pending. Other slots/repeatednativeLoadUI/native/wholecorpus/persistence/writers/2s/C3 remain open. Full restoration dependency graph not established.'))
manifest=OUT/'component-result-A.json'
scope='836reproduces835manualstartup LOGOmodal stall and fixes the skipped existing initializationcontroller;exact836Aguarded same-manualbranch reaches visibleTitle/inputhandoff/productionLoad05/verifiedreplacement/windowbind/normalUpdateday0→1/settledframe/retirement. L08scopedintegrationclosed;136known47DONE89outstanding/5P0;session1new1closed.'
limits='Mandatory physical/persistent manual retest remains. Startupjournal36.96s/load14.77s still exceed2s. Active1826rows/2slow/0>=33/max19.017ms;allcomplete slow ledgeredFB128–131,onelegacy partialunknown. Otherprofiles/repeatednativeUI/L3–L6/native/wholecorpus/persistence/writers/C3 open;graph22incomplete.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
meta['boundaries'].append(dict(id='Save836 manual startup regression correction',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,
    stages=dict(native='Existing startup/modal contracts reused;no newcollection/nativeparity',oracle='Userfailure plus controlled missing-controller branch/terminalmodal state;safeTitlecapture;priorTown1hashobservation',managed='Unchanged834headlesscore reusedbyverifiedpins/Unity-onlyscope;no836headlessrerun',unity='Exact836Alegacyrepro+corrected same-manual-startup/input/Title/load/day/retirement',production='Correctedpersistentmanualwrapper/binary/proofs checkedwithoutlaunchinguserplayer;shippingwriters/otherloadsrefused',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save836 guarded manual startup correction',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');first,_,rest=s.partition('\n')
    p.write_text(first+'\n\nCodex836 (2026-10-29): '+scope+' '+limits+' See Doc/CanonicalRestoreStartup836.md. CurrentUsertestMUST:corrected same Play Original Saves Development.cmd→Title(~40s)→LoadData/firstpageSAVE05(sixthrow)/confirm(~15s)→Town0Days→1Day. Next:afterentryconfirmation,representative Map Mode originalsave/ordinaryaction.\n'+rest,encoding='utf-8')
print('SEALED836guardedmanualstartup correction;checklist112/136known47scopedDONE89outstanding14blocked5P0;session1new1closed. Mandatoryuserretest remains.')
