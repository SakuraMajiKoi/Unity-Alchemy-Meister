from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeJoinedText323Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for n in range(2):
 directory=artifact/f'NativeJoinedTargets325Readback/repeat-{n}';p=directory/'native-joined-explicit-target325.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_JOINED_EXPLICIT_TARGETS_ONLY' and (r['selectedCount'],r['clearCount'],r['clearedPixels'],r['sourceCommands'],r['draws'],r['occurrences'])==(144,72,10354688,7547,345,294)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=json.loads((artifact/'NativeJoinedText323NativeLayout/repeat-0/native-reached-source-history315.json').read_text());new=json.loads((directory/'native-reached-source-history315.json').read_text())
 assert all(old[k]==new[k] for k in ['masks','commands','unknownResourceQueries'])
 text=json.loads((directory/'native-joined-source-text323.json').read_text());assert text==json.loads((artifact/'NativeJoinedText323NativeLayout/repeat-0/native-joined-source-text323.json').read_text())
 p=artifact/f'NativeStartup324Dependencies/repeat-{n}/native-startup-instructions324.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_STATIC_STARTUP_NUMERIC_AUDIT' and r['checks']==5398 and [(s['instructionCount'],s['resetCount']) for s in r['scripts']]==[(505,0),(496,0)];reports.append(fp(p))
 assert r['scripts'][1]['readable']['path']=='Doc/Readable_BIN_Files/ENG_Patched/patch/TITLE.bin'
assert reports[0]['sha256']==reports[2]['sha256'] and reports[1]['sha256']==reports[3]['sha256']
acceptance=dict(status='PASS_SCOPED_STARTUP_AUDIT_AND_JOINED_TARGETS',reports=reports,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,retainedFailures=[fp(artifact/d/'stderr-0.log') for d in ['NativeJoinedTargets325','NativeJoinedTargets325Depth']],sources=[fp(root/p) for p in ['Tools/Automation/Audit-NativeStartup324.py','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Automation/Test-NativeJoinedTargets325.ps1']],scope='Full startup numeric structure and explicit target select/clear ownership only; complete20C manager/clock/native startup/718/save/factory/video/gameplay remain open.')
(artifact/'NativeJoinedTargets325Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 joined explicit targets325 and startup audit324 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

All144 witnessed20D selections and72 native20E color/depth clears now execute on same canonical source/target/device owners alongside323 source/font/text replay. Shared1024x576 D16 depth and actual owned backbuffer prepared cold. Two fresh processes verify10,354,688 full-clear RGBA pixels, exact alias content-version/full-knownness publication and target format. All294 distinct allocations,345 text draws, prior written-channel masks/commands/unknown718 list remain unchanged; zero active upload/grid or RNG change. Every clear immediately follows an explicit target selection without an omitted20C. Actual20C queue/view/record/window/clock draws remain unexecuted here; no rendered gameplay acceptance claimed. Failed missing-depth/ordinary-only diagnostic-read attempts retained; final uses correct defined render-target readback. No Assets/GPU/shipping changes.

324 independent structural decoder checks all505 SYSTEM4 and496 patched TITLE instructions against effective byte identities and matching Readable listings (5,398 checks each fresh process). Correct TITLE reference is ENG_Patched/patch/TITLE.bin; other TITLE variants differ. Native70 five-operand reader independently checked from current Kamidori handler; structural catalog decoding does not enable runtime opcode semantics. Neither script contains opcode9. Static23D/1FA presence remains branch-dependent and cannot initialize source718 unconditionally. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedTargets325Acceptance.json.

Next: join witnessed cold raw-record commands with source/font/target producers in chronological replay, then recover authentic manager-clock/startup718, versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 joined explicit targets325' not in s;s=s.replace('### Current C3 joined source/font/text replay323','### Historical C3 joined source/font/text replay323',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS324 complete numeric startup audit/325 joined native targets; full manager/clock/startup/save/factory/video/gameplay remain open.')
