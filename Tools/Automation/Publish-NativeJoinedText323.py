from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeOccurrences322Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
assert fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for repeat in range(2):
 directory=artifact/f'NativeJoinedText323NativeLayout/repeat-{repeat}'
 path=directory/'native-joined-source-text323.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_JOINED_FIXTURE_METADATA_GAPS'
 assert (r['draws'],r['fontCallbacks'],r['layouts'],r['comparedBytes'],r['textChecks'],r['coldGdiCalls'],r['occurrences'],r['unknownQueries'])==(345,1049,206,799186448,4922,844,294,10)
 assert r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fingerprint(path))
 previous=json.loads((artifact/'NativeSourceOccurrences322/repeat-0/native-reached-source-history315.json').read_text());current=json.loads((directory/'native-reached-source-history315.json').read_text())
 assert current['masks']==previous['masks'] and current['unknownResourceQueries']==previous['unknownResourceQueries'] and current['commands']==previous['commands']
assert reports[0]['sha256']==reports[1]['sha256']
failures=[fingerprint(artifact/d/'stderr-0.log') for d in ['NativeJoinedText323','NativeJoinedText323Ordered','NativeJoinedText323State','NativeJoinedText323Chronology']]
acceptance=dict(status='PASS_SCOPED_JOINED_SOURCE_FONT_TEXT',reports=reports,retainedFailures=failures,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,sources=[fingerprint(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedTextBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedTextRecipes.cs','Tools/Automation/Test-NativeJoinedText323.ps1']],scope='Joined explicit Mincho/zero-tail font fixture, actual 206 native1A4 writes and independent allocation/glyph/cache comparison. Initial718/full startup/native manager-clock/versioned save/live factory/video/gameplay remain open.')
(artifact/'NativeJoinedText323Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 joined source/font/text replay323 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Same canonical source/font/text owners replay7,547 source commands,1,049 font callbacks,206 native1A4 layout writes and345 direct draws using294 distinct cold allocations. Two fresh processes pass4,922 text checks and799,186,448 complete allocation-byte comparisons against independent CPU glyph/cache replay; prior322 written-channel masks/commands and ten unknown718 queries unchanged.844 GDI calls during cold preparation only; zero active upload/grid or RNG changes. Original strings/imagery remain internal; reports expose numeric counts only.

Before/after instruction counters differ by one and reset across restored execution phases; supplementary layout replay follows captured chronological draw ordinal instead. Correct native layout opcode is1A4, not79. Initial failed pairing/layout runs retained. Explicit MS Mincho/zero face-tail/proportional1/blank-extent1 root remains a fixture; this does not close authentic startup/catalog/default heap bytes or native12-phase/gameplay60FPS gates. No Assets/GPU/shipping changes this step. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedText323Acceptance.json.

Next: native startup/source718 and authentic manager-clock history, then versioned producer/allocation-cursor save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 joined source/font/text replay323' not in text
 text=text.replace('### Current C3 fresh native allocation history322','### Historical C3 fresh native allocation history322',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS323 joined source/font/text replay; startup/clock/save/factory/video/gameplay remain open.')
