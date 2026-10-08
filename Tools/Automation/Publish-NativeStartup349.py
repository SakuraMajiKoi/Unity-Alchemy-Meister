"""Publish constructor codec/preload ownership; bounded prefix is not a frame."""
from pathlib import Path
import csv,hashlib,json
root=Path(__file__).resolve().parents[2];art=root/'Tools/Artifacts/CombatC3Animated'
def pin(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((art/'NativeStartup348Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:assert pin(root/item['path'])['sha256']==item['sha256']
reports=[]
for repeat in range(2):
    path=art/f'NativeStartup349GuardedVerified/repeat-{repeat}/native-startup-preload349.json';r=json.loads(path.read_text(encoding='utf-8'))
    assert (r['checks'],r['executed'],r['stopReason'],r['stopOpcode'],r['stopOffset'],r['loads'],r['activations'])==(31,12156,'StepLimit',0,2140,3,0)
    assert r['rngUnchanged'] and r['activeUploadDelta']==0;reports.append(pin(path))
assert reports[0]['sha256']==reports[1]['sha256']
regressions=[]
for folder in ['NativeStartup349GuardedFull','NativeStartup349Unity']:
    path=art/folder/'identity.json';assert json.loads(path.read_text(encoding='utf-8'))['status']=='PASS';regressions.append(pin(path))
for folder in ['NativeStartup349GuardedFull/repeat-0','NativeStartup349GuardedFull/repeat-1','NativeStartup349Unity']:
    for name,checks in [('native-constructor-codec349-tests.json',4169),('native-script-preload349-tests.json',19)]:
        path=art/folder/name;r=json.loads(path.read_text(encoding='utf-8'));assert r['status']=='PASS' and r['checks']==checks;reports.append(pin(path))
oracle=art/'NativeConstructorCodec349OracleFinal/constructor-codec349-oracle.json';r=json.loads(oracle.read_text(encoding='utf-8'))
packet=art/'NativeConstructorCodec349OracleFinal/constructor-codec349.bin';assert len(r['cases'])==521 and pin(packet)['sha256']==r['packetSha256']
identity=json.loads((art/'NativeStartup349GuardedFull/identity.json').read_text(encoding='utf-8'))
binary=pin(root/'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll');assert binary['sha256']==identity['probeSha256']
value=dict(status='PASS_SCOPED_NATIVE_CONSTRUCTOR_CODEC_PRELOAD',reports=reports,regressions=regressions,probe=binary,oracle=[pin(oracle),pin(packet)],
    native=[pin(art/folder/f'function-{address}.txt') for folder,address in [
        ('NativeStartup333ArityStatic','0041a0b0'),('NativeStartup336PcInitialization','0040e6b0'),
        ('NativeStartup349CodecRecipe','004052e0'),('NativeStartup349CodecRecipe','00558356'),('NativeStartup349CodecRecipe','00558368'),
        ('NativeStartup349GuardConstructor','00413e50'),('NativeStartup349GuardKeyPublication','00413e50')]],
    nativeActivation=pin(root/'Tools/Artifacts/OpcodeBatch/native-context-006-00B/opcode-008.txt'),
    sources=[pin(root/name) for name in ['Ported Game/Assets/Scripts/Sys4NativeConstructorRandom.cs','Ported Game/Assets/Scripts/Sys4NativeScriptPreload.cs',
        'Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/GameSession.cs','Ported Game/Assets/Editor/NativeConstructorCodecTests.cs',
        'Ported Game/Assets/Editor/NativeScriptPreloadTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeStartupImages337.ps1']],
    protected=prior['protected'],productionFactoryInstalled=False,
    retainedFailures=[pin(art/'NativeStartup349Frontier/stderr.log'),pin(art/'NativeStartup349Full/repeat-0.stderr.log'),pin(art/'native-startup349-build.log')],
    scope='Constructor time/100 CRT recipe returns nonzero key, ROL21 encoded zero and eight-pair reseed; no guessed passing key, existing game reseed unchanged.521 owned System32 CRT oracles. Native guard/debugger-before-operand reads, three preloaded contexts29/30/31 with separate prepared local banks and callback disposal. Native8 loaded activation restarts PC/retains locals; no lazy load when native preload owner attached. Negative/active replacements and failed-load/partial selected-context errors remain scoped. Research prefix12156 ends StepLimit before unprepared1F8@2140, never an authored frame boundary. Constructor tick1000 is explicit synthetic fixture, never native save fidelity. Complete boot/window/cache/manager/factory/full producer persistence/fresh recorded timing/native video/gameplay gates remain open.')
path=art/'NativeStartup349Acceptance.json';assert not path.exists();path.write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
progress='''Progress349: native constructor CRT recipe now exposes actual nonzero codec key/ROL21 encoded-zero/eight-pair reseed; existing game reseed remains exact.521 independent owned System32 CRT cases/4169 checks in .NET twice and Unity. Native006 preloads authored29/30/31 without executing bodies, uses constructor-derived codec guard and owned debugger query before operand reads, prepared separate local banks, parent/progress/restore/history metadata and callback disposal. Native008 with loaded owner restarts PC and retains locals; replacement consumes fresh bank, missing loaded slot rejects without lazy resolver; existing legacy resolver behavior preserved.19 shared VM tests cover load/activation/return/replacement/errors. Two fresh31-check actual startup prefixes execute12156 operations, deliberately stop StepLimit before unprepared1F8@2140; research budget is not native wait/frame boundary. Full .NET twice/fresh Unity rendering/state/save/timing regressions PASS. Initial unprepared-canvas exception, missing fixture termination and failed build retained. Negative/active replacement and failed-load partial-state ownership remain open. Synthetic constructor tick1000 is fixture only; no native save timestamps inferred. Factory off, shipping/protected checkpoints unchanged, complete boot/live manager/full producer persistence/fresh timing save/native video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup349Acceptance.json.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert 'Progress349:' not in text
    path.write_text(text.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1),encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md','Doc/ReadableBinReference.md']:
    with(root/name).open('a',encoding='utf-8') as stream:stream.write('\n### Native constructor codec/preloaded contexts349 - 2026-10-08\n\n'+progress)
path=root/'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig',newline='') as stream:reader=csv.DictReader(stream);fields=reader.fieldnames;rows=list(reader)
for row in rows:
    op=int(row['Opcode'],16)
    if op in [6,8]:
        row.update(ManagedContract={6:'native-prepared-context-preload-constructor-guard-349',8:'native-preloaded-context-restart-local-retention-349; legacy-resolver-retained'}[op],
            SyntheticTest='PASS521-native-CRT-oracles;19-shared-VM-lifecycle-tests-NET-Unity',
            AuthenticTest='SYSTEM4-three006-sites29/30/31; prefix12156-bounded-before1F8@2140',
            Confidence='native-static-scoped-prepared-success; failed-active-negative-context-policy/full-owner-save-open')
with path.open('w',encoding='utf-8',newline='') as stream:writer=csv.DictWriter(stream,fields);writer.writeheader();writer.writerows(rows)
print('PASS349 scoped native constructor/preloads; C3 live acceptance remains open.')
