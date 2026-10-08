from pathlib import Path
import hashlib,json,csv

root=Path(__file__).resolve().parents[2]
art=root/'Tools/Artifacts/CombatC3Animated'
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((art/'NativeAdvReset336Acceptance.json').read_text())
for item in prior['protected']:
    assert pin(root/item['path'])['sha256']==item['sha256']
assert pin(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')==prior['developmentGpu']
reports=[]
for repeat in range(2):
    path=art/f'NativeStartup339Final/repeat-{repeat}/native-startup-images337.json'
    value=json.loads(path.read_text())
    assert (value['checks'],value['images'],value['loaded'],value['executed'],value['stopOpcode'],value['stopOffset'])==(38,3,1,28,120,804)
    assert value['rngUnchanged'] and value['activeUploadDelta']==0 and value['stopReason']=='UnsupportedOpcode'
    reports.append(pin(path))
assert reports[0]['sha256']==reports[1]['sha256']
regressions=[]
for folder in ['NativeStartup339Full','NativeStartup339Unity']:
    path=art/folder/'identity.json'
    assert json.loads(path.read_text())['status']=='PASS'
    regressions.append(pin(path))
native=[pin(art/folder/f'function-{address}.txt') for folder,address in [
    ('NativeStartup334AdvBackends','004231e0'),('NativeStartup338AdvConfiguration','0044f750'),
    ('NativeStartup338AdvConfiguration','0044c930'),('NativeStartup339TextColour','0041d5f0')]]
sources=[pin(root/name) for name in ['Ported Game/Assets/Scripts/Sys4NativeAdvLayouts.cs','Ported Game/Assets/Scripts/Sys4Vm.cs',
    'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeStartupImages337.ps1']]
scope='Cold immutable effective image preparation plus actual root SYSTEM4 first28 instructions. Native2BC descriptor/timer period only and1B1 raw anchor configuration; no operational indicator timer/rendering, font root, actual clock/native timing, factory/save/video/gameplay acceptance. Exact next stop78@804 requires canonical font producer.'
value=dict(status='PASS_SCOPED_NATIVE_STARTUP_IMAGE_INDICATOR',reports=reports,regressions=regressions,native=native,sources=sources,
    protected=prior['protected'],productionFactoryInstalled=False,scope=scope,
    retainedFailures=[pin(art/'NativeStartupImages337First/stderr-0.log'),pin(art/'NativeStartupIndicator338Focused/stderr-0.log')],
    disqualifiedStaleBinary='NativeStartupImages337ResolvedKey: launched after failed CS0165 build; excluded from acceptance')
path=art/'NativeStartup339Acceptance.json';assert not path.exists();path.write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
progress='''Progress337–339: three effective startup image recipes prepared cold using authored canonical subtraction/key0; actual source12 load closes archive lease. Native2BC wait-indicator atlas copies exact3C..60 words, period64, destinationY=-6; zero period coerces1, signed/wrapped values and timer-before-operand-error order preserved. Native1B1 raw anchor setter writes same ADV owner without boolean coercion. Two fresh38-check fixtures execute first28 SYSTEM4 instructions, exact unsupported78@804 font-producer frontier; zero active upload/draw/RNG changes. Full .NET twice and fresh Unity rendering/timing/state/save regressions PASS. Initial key/assertion failures retained; stale binary run after failed build disqualified. Indicator configuration does not establish live animation clocks/rendering. Production factory off, protected shipping/checkpoints unchanged; fresh timing/save/native rendered acceptance open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup339Acceptance.json.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert 'Progress337–339:' not in text
    path.write_text(text.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1),encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md']:
    with (root/name).open('a',encoding='utf-8') as stream:stream.write('\n### Native startup images/wait-indicator337–339 — 2026-10-08\n\n'+progress)
path=root/'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig',newline='') as stream:
    reader=csv.DictReader(stream);fields=reader.fieldnames;rows=list(reader)
for row in rows:
    op=int(row['Opcode'],16)
    if op in [0x2bc,0x1b1]:
        row['ManagedContract']={0x2bc:'native-ADV-wait-indicator-atlas-and-period-338',0x1b1:'native-ADV-raw-follow-last-glyph-anchor-339'}[op]
        row['SyntheticTest']='PASS38-full-VM-two-fresh-processes-NET-Unity-regressions'
        row['AuthenticTest']='SYSTEM4-first28-operations-stop78@804; live-factory-open'
        row['Confidence']='native-static-configuration-scope; operational-animation-clock-rendering-open'
with path.open('w',encoding='utf-8',newline='') as stream:
    writer=csv.DictWriter(stream,fields);writer.writeheader();writer.writerows(rows)
print('PASS337-339 scoped native startup images/indicator; font/clock/factory/save/video/gameplay remain open.')
