from pathlib import Path
import hashlib, json, csv

root = Path(__file__).resolve().parents[2]
art = root / 'Tools/Artifacts/CombatC3Animated'
def pin(path):
    return dict(path=path.relative_to(root).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior = json.loads((art/'NativeAdvStartup335Acceptance.json').read_text())
for item in prior['protected']:
    assert pin(root/item['path'])['sha256'] == item['sha256']
reports=[]
for repeat in range(2):
    path=art/f'NativeAdvReset336Final/repeat-{repeat}/native-adv-reset336.json'
    value=json.loads(path.read_text())
    assert value['status']=='PASS_NATIVE_ADV_PRISTINE_RESET_SCOPE'
    assert (value['checks'], value['executed'], value['resets'], value['history'], value['zeroPixels'], value['stopOpcode'], value['stopOffset'])==(5481,24,9,18,881884,0x1f9,644)
    assert value['rngUnchanged'] and value['activeUploadDelta']==0
    reports.append(pin(path))
assert reports[0]['sha256']==reports[1]['sha256']
timings=[]
for directory in ['NativeAdvReset336SharedFull/repeat-0','NativeAdvReset336SharedFull/repeat-1','NativeAdvReset336SharedUnity']:
    path=art/directory/'native-adv-texture-clear336.json';value=json.loads(path.read_text())
    assert value['status']=='PASS' and value['pixels']==378185 and value['renderedComparisons']==3 and value['samples']==384
    assert value['allocationBytes']==0 and value['frameMaxMs']<=16.67
    timings.append(dict(report=pin(path),maxMs=value['frameMaxMs']))
regressions=[]
for directory in ['NativeAdvReset336SharedFull','NativeAdvReset336SharedUnity','NativeAdvReset336Backend']:
    path=art/directory/'identity.json';assert json.loads(path.read_text())['status']=='PASS';regressions.append(pin(path))
native=[]
for directory,address in [('NativeStartup336SnapshotOwnership','0040c2b0'),('NativeStartup336SnapshotOwnership','0048cfe0'),
                          ('NativeStartup336EngineReset','00478940'),('NativeStartup336SnapshotOwnership','0041d750'),
                          ('NativeStartup323AdvHandlers','0041c620'),('NativeStartup323AdvOwners','00454a80'),
                          ('NativeStartup336ResetOwners','004544e0'),('NativeStartup336ResetOwners','0046f690'),
                          ('NativeStartup336ResetOwners','0046fb90'),('NativeStartup336PcInitialization','0040e6b0')]:
    native.append(pin(art/directory/f'function-{address}.txt'))
assert 'PUSH 0x4e20' in (art/'NativeStartup336EngineReset/function-00478940.txt').read_text()
assert 'MOV ECX,0x12c' in (art/'NativeStartup323AdvHandlers/function-0041c620.txt').read_text()
source_names=['Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometry.cs',
              'Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceWriter.cs','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs',
              'Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Editor/NativeAdvTextureClearTests.cs',
              'Tools/Native/TargetRaster/sys4_target_raster.cpp','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
              'Tools/Automation/Test-NativeAdvReset336.ps1']
acceptance=dict(status='PASS_SCOPED_PRISTINE_NATIVE_ADV_RESET',reports=reports,timings=timings,regressions=regressions,
    native=native,protected=prior['protected'],sources=[pin(root/name) for name in source_names],
    developmentGpu=pin(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'),productionFactoryInstalled=False,
    retainedFrontierFailure=pin(art/'NativeAdvReset336Focused/stderr-0.log'),
    scope='Native constructor/reset segment40C2B0->478940/48CFE0 explicitly reconstructed for pristine source descriptors, not complete engine startup. Same root VM actual nine71 resets before unprepared1F9@644. Empty glyph/read-text queues, disabled read-skip, D3D unit-scale scope. Full locked pitch*height zeroing includes physical row padding; source/rendered comparisons and strict warm performance pass .NET twice/Unity. General contexts/populated text/history/config/device/clock/factory/save/video/gameplay open.')
path=art/'NativeAdvReset336Acceptance.json';assert not path.exists();path.write_text(json.dumps(acceptance,indent=2)+'\n',encoding='utf-8')
progress='''Progress336: native40C2B0 constructor/reset segment now explicitly initializes1000 D3D five-word descriptors(-1,0,0,0,0) and100 legacy three-word descriptors(-1,0,0), plus separate backups. Canonical root startup executes nine71 resets: native five-word deferred cursor/bounds record, locked pitch*physicalHeight zeroing including row padding, exact glyph-range erase, history flag/group/cursor, glyph-state reset and both metadata snapshots; disabled read-skip/empty pending read-text queue only. Same VM1BB history flag owner; no legacy BeginBlock fallback. Two fresh fixtures5481 checks/881884 zero pixels each; actual24 startup operations stop at unprepared1F9@644. Populated text/read-history and nonroot contexts stay blocked. Three shared clear/render cases378185 pixels,384 warm samples, zero allocation, .NET maxima8.1053/7.8055ms and Unity9.0975ms. Full regressions and6356992-pixel changed GPU backend PASS; shipping/checkpoints unchanged, no native timing inferred. Evidence:Tools/Artifacts/CombatC3Animated/NativeAdvReset336Acceptance.json.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md',
             'Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert 'Progress336:' not in text
    text=text.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1)
    path.write_text(text,encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md']:
    with (root/name).open('a',encoding='utf-8') as stream:stream.write('\n### Scoped native pristine ADV reset336 — 2026-10-08\n\n'+progress)
path=root/'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig',newline='') as stream:
    reader=csv.DictReader(stream);fields=reader.fieldnames;rows=list(reader)
for row in rows:
    op=int(row['Opcode'],16)
    if op in [0x71,0x1bb]:
        row['ManagedContract']={0x71:'native-pristine-root-ADV-reset-clear-snapshots-disabled-read-skip-336',0x1bb:'native-same-VM5939C-history-flag-boolean-progress3-336'}[op]
        row['SyntheticTest']='PASS5481-full-VM-two-fresh-processes-plus-NET-Unity-clear-pixels-336'
        row['AuthenticTest']='SYSTEM4-first24-operations-stop-unprepared1F9@644; live-factory-open'
        row['Confidence']='native-static-pristine-root-scope; populated-glyph-readtext-contexts-open'
with path.open('w',encoding='utf-8',newline='') as stream:
    writer=csv.DictWriter(stream,fields);writer.writeheader();writer.writerows(rows)
print('PASS336 scoped native pristine reset. Actual startup resources/general ADV/clock/factory/save/video/gameplay remain open.')
