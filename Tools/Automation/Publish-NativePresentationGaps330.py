from pathlib import Path
import hashlib,json,struct
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeJoinedView329Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
versions=[]
for name in ['QUICKSAVE.KPS','QUICKSAVE.KPS.bak']:
 p=root/'Ported Game/Saves'/name;b=p.read_bytes();magic=b'KAMIPORTSAVE';assert b[:len(magic)]==magic;n=struct.unpack_from('<i',b,len(magic))[0];payload=b[len(magic)+4:len(magic)+4+n];assert hashlib.sha256(payload).digest()==b[-32:];v=struct.unpack_from('<i',payload)[0];assert v==1;versions.append(dict(**fp(p),formatVersion=v,nativeClockJournal=False))
reports=[];expected={200:137255,208:37,211:4,212:8,213:172,522:54,539:433,540:112,552:7,572:82,573:3,578:53,579:16,584:1,590:6,593:1,600:90,601:3}
for n in range(2):
 p=artifact/f'NativePresentationGaps330/repeat-{n}/native-presentation-gaps330.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_SUPPLEMENTAL_NUMERIC_INVENTORY_ONLY' and (r['checks'],r['anchors'],r['inputs'],r['rng'],r['eventCount'])==(15897,15897,142371,2888055511,138337)
 assert {int(k):v for k,v in r['counts'].items()}==expected and '547' not in r['counts'];reports.append(fp(p))
 for entry in r['files']:assert fp(root/next(x['SelectedSource'] for x in __import__('csv').DictReader((root/'Tools/Artifacts/OpcodeCensus/Corpus/effective-sys4-scripts.csv').open(encoding='utf-8-sig')) if x['Script'].upper()==entry['script'].upper()))['sha256']==entry['sha256']
assert reports[0]['sha256']==reports[1]['sha256']
acceptance=dict(status='PASS_SCOPED_SUPPLEMENTAL_PRESENTATION_INVENTORY',reports=reports,checkpointFormats=versions,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativePresentationGapInventory.cs','Tools/Automation/Test-NativePresentationGaps330.ps1']],scope='Missing presentation/wait/control numeric observations and actual protected save formats; no clock adoption, manager execution or gameplay acceptance.')
(artifact/'NativePresentationGaps330Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 supplemental presentation inventory330 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison, except dependent work awaits requested migration preference.

Two fresh supplemental captures align all15,897 pinned300 boundaries and retain142371 inputs/RNG2888055511.138,337 numeric events include137255 C8 waits,37 D0 reads,4 D3 resets/8 D4 timed-branch builds/172 D5 waits,54 sprite-batch20A controls,43321B writes,11221C waits,7 world-vector228,82 graphics-control23C,3 cleanup23D,53 record-control242,16 graphics-control243,1248 division,624E flags,1251 command,90258 and3259. No reached223 queue enqueue; existing224 clears operate without a witnessed queued command. This inventories controls omitted from300; native semantics/render/clock execution are not implied. Legacy clock/input positions remain observations, never imported as native timestamps. Effective source identities independently pinned.

Protected quick and backup headers are actually format1, not format4; both lack native graphics clock journals (format5 feature). Correct earlier descriptions of this specific checkpoint as v4. Hashes unchanged00E2E487.../D5A05ED7.... Exact original before-save animation timing cannot be recovered from input snapshots alone. Migration preference requested: explicitly labelled compatibility timing based on existing port replay, or require a fresh native-timing save. No compatibility timing/default/settling or save replacement installed while that answer is pending. Evidence:Tools/Artifacts/CombatC3Animated/NativePresentationGaps330Acceptance.json; migration constraints:Doc/NativePresentationSaveMigration.md.

Next: resolve checkpoint timing migration preference, then join actual native manager passes/lazy starts and supplement controls, versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 supplemental presentation inventory330' not in s;s=s.replace('### Current C3 joined native configured view329','### Historical C3 joined native configured view329',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS330 supplemental numeric inventory; actual checkpoints format1/no native clock journal; migration preference pending.')
