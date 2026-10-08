from pathlib import Path
import hashlib,json

root=Path(__file__).resolve().parents[2]
art=root/'Tools/Artifacts/CombatC3Animated'
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((art/'NativeStartup339Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root/item['path'])['sha256']==item['sha256']
assert pin(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']=='17C714390D5A07FF1DAA03052AFE4A4E745E387D15E4487E501DA67D51106624'
reports=[]
for repeat in range(2):
    path=art/f'NativeStartup346CatalogVerified/repeat-{repeat}/native-startup-font342.json';value=json.loads(path.read_text())
    assert (value['checks'],value['executed'],value['stopOpcode'],value['stopOffset'],value['rebuilds'],value['knownBytes'],value['catalogIndex'])==(34,12136,268,1756,4,157,-1)
    assert value['stopReason']=='UnsupportedOpcode' and value['rngUnchanged'] and value['activeUploadDelta']==0
    reports.append(pin(path))
assert reports[0]['sha256']==reports[1]['sha256']
for folder in ['NativeFontConfiguration341Verified','NativeFontConfiguration341Repeat']:
    path=art/folder/'native-font-config341.json';value=json.loads(path.read_text())
    assert value['checks']==7 and value['catalogSha256']=='0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652'
    font=next(f for f in value['facts'] if f['key']=='Font')
    assert font['sha256']=='3FB03324E6BA86EAF89FF4447B1B282C50886A1FD572AC0E35703CD66D24CF0C' and font['bytes']==9
    reports.append(pin(path))
assert reports[-1]['sha256']==reports[-2]['sha256']
regressions=[]
for folder in ['NativeStartup346CorrectedFull','NativeStartup346CorrectedUnity','NativeFontKnownness340']:
    path=art/folder/'identity.json';assert json.loads(path.read_text())['status']=='PASS';regressions.append(pin(path))
for folder in ['NativeFontKnownness340/managed-0','NativeFontKnownness340/managed-1','NativeStartup346CorrectedUnity']:
    path=art/folder/'native-font-bootstrap-tests.json';value=json.loads(path.read_text())
    assert value['status']=='PASS' and value['checks']==52932 and value['cases']==64 and value['allocationBytes']==0 and value['maxMs']<=16.67
    reports.append(pin(path))
native=[pin(art/folder/f'function-{address}.txt') for folder,address in [
    ('NativeStartup340FontBinding','0041cbf0'),('NativeStartup340FontStringCopy','005575c1'),
    ('NativeFont283CacheBootstrapEvidence','004588d0'),('NativeFont273CatalogEvidence','00423A50'),
    ('NativeFont259Initialization','00452080'),('NativeFont288SettingsDefaults','00471270'),
    ('NativeStartup318ImporterRange','00473780'),('NativeFont288ConfigurationEvidence','00415A20'),
    ('NativeStartup343AdvControls','0041d7c0'),('NativeStartup343AdvNumericOwners','0044f680'),
    ('NativeStartup344AdvRangeHandlers','004210e0'),('NativeStartup344AdvRangeHandlers','00421130')]]
names=['Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs',
    'Ported Game/Assets/Scripts/Sys4IndexReader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs',
    'Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalog.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeFontCatalogCommands.cs',
    'Ported Game/Assets/Scripts/Sys4PreparedNativeFontSession.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeDirectText.cs',
    'Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs',
    'Tools/Probes/CombatBoundaryProbe/NativeStartupNumericFacts.cs','Tools/Automation/Test-NativeStartupImages337.ps1']
scope='Native font/ADV ownership and metadata scopes, not full engine boot. Effective Font override; opaque preexisting LOGFONT backing bytes preserved with separate knownness, never native-zero inference. Constructor-empty catalog distinct from allocated prepared-empty catalog; native negative lookup calibration path. Actual12136 root/called script instructions, four font callbacks, first1C1 and212/nine213 writes; exact10C@1756 frontier. Unit scale/window-mode0 cold profile and synthetic1000 clock remain explicit. Factory/fresh checkpoint/native video/gameplay acceptance open.'
value=dict(status='PASS_SCOPED_NATIVE_STARTUP_FONT_ADV',reports=reports,regressions=regressions,native=native,
    sources=[pin(root/name) for name in names],protected=prior['protected'],productionFactoryInstalled=False,scope=scope,
    retainedUnityFailure=pin(art/'NativeStartup346Unity/unity.log'),
    excludedWrongStaticAddresses='NativeStartup344AdvRecordRanges: wrong guessed handlers00422200/00422250; not used')
path=art/'NativeStartup346Acceptance.json';assert not path.exists();path.write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
progress='''Progress340–346: native LOGFONT bootstrap now tracks known bytes separately from opaque allocated storage; native CRT copies preserve tails. Independent64-case native-copy/adversarial-tail proof52932 checks per process and fresh Unity, zero warm allocation. Effective compiled Font is MS Mincho, overriding native Gothic default; no copied/installed preferences adopted. Same VM/source/shared font owner executes first78/2DB plus configuration color/effect callbacks, four rebuilds; constructor-empty catalog lookup-1 and calibration fallback, no invented enumeration.157 raw font bytes known after rebuild; unwritten tails remain guarded. Native1C1 bounds uses slot0=current;212 indicator handle/213 glyph range use direct slots, including0, preserving signed words. Actual startup/called initialization12136 instructions, exact unsupported10C@1756 keyboard-binding frontier. Two fresh34-check fixtures and corrected full .NET twice/fresh Unity rendering/timing/state/save regressions PASS. Unity caught constructor-empty versus prepared-empty catalog conflation; fixed explicit ownership, failure retained. Unit scale/window-mode0 cold profile and synthetic clock remain scoped; full boot/live manager/factory/fresh native-timing save/video/gameplay gates still open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup346Acceptance.json.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert 'Progress340–346:' not in text
    path.write_text(text.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1),encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md']:
    with (root/name).open('a',encoding='utf-8') as stream:stream.write('\n### Native startup font/ADV owners340–346 — 2026-10-08\n\n'+progress)
print('PASS340-346 scoped native startup/font/ADV ownership; live timing/factory/save/video/gameplay remain open.')
