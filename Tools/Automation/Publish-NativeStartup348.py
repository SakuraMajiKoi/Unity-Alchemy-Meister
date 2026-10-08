"""Pin private native background ownership, separate from live C3 acceptance."""
from pathlib import Path
import csv, hashlib, json, struct
root=Path(__file__).resolve().parents[2]
art=root/'Tools/Artifacts/CombatC3Animated'
def pin(path):
    return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((art/'NativeStartup347Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:
    assert pin(root/item['path'])['sha256']==item['sha256']
reports=[]
for repeat in range(2):
    path=art/f'NativeStartup348Verified/repeat-{repeat}/native-startup-background348.json'
    value=json.loads(path.read_text(encoding='utf-8'))
    assert (value['checks'],value['pixels'],value['executed'],value['stopOpcode'],value['stopOffset'],value['occurrences'])==(1179677,1179648,12153,6,2080,2)
    assert value['stopReason']=='UnsupportedOpcode' and value['rngUnchanged'] and value['activeUploadDelta']==0
    reports.append(pin(path))
assert reports[0]['sha256']==reports[1]['sha256']
regressions=[]
for folder in ['NativeStartup348OwnedFull','NativeStartup348OwnedUnity']:
    path=art/folder/'identity.json';assert json.loads(path.read_text(encoding='utf-8'))['status']=='PASS';regressions.append(pin(path))
for folder in ['NativeStartup348OwnedFull/repeat-0','NativeStartup348OwnedFull/repeat-1','NativeStartup348OwnedUnity']:
    path=art/folder/'native-private-background348-tests.json';value=json.loads(path.read_text(encoding='utf-8'))
    assert (value['status'],value['checks'],value['pixels'],value['cases'])==('PASS',2550,2448,24)
    reports.append(pin(path))
effective=root/'Tools/Artifacts/OpcodeCensus/Corpus/Archive/SYSTEM4.BIN'
readable=root/'Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN'
assert pin(effective)['sha256']==pin(readable)['sha256']=='5849E286AFEA8DEFE5A8D7612330277433B4636B14F888290E437BDE638BA7BF'
#Read immutable PE data only. No original instruction is executed.
p=(root/'Original Translated Game/age.exe').read_bytes();pe=struct.unpack_from('<I',p,0x3c)[0]
count=struct.unpack_from('<H',p,pe+6)[0];size=struct.unpack_from('<H',p,pe+20)[0];sections=pe+24+size;rva=0x57e420-0x400000
for n in range(count):
    vsize,base,rawsize,raw=struct.unpack_from('<IIII',p,sections+40*n+8)
    if base<=rva<base+max(vsize,rawsize):
        table=struct.unpack_from('<9I',p,raw+rva-base);break
else:raise AssertionError('native ordinary surface vtable unavailable')
assert table[0]==0x46cc20 and table[3]==0x46b020 and table[6]==0x46b270
value=dict(status='PASS_SCOPED_NATIVE_PRIVATE_BACKGROUND',reports=reports,regressions=regressions,
    native=[pin(art/folder/f'function-{address}.txt') for folder,address in [
        ('NativeStartup333ArityStatic','00423120'),('NativeStartup348Background','004803d0'),
        ('NativeStartup348CanvasOwner','0047c860'),('NativeStartup348PrivateFill','0046b270'),
        ('NativeStartup348PrivateFill','0046cc20'),('NativeSpriteInit176','00484df0'),
        ('NativeTargetStorage176','0046af00'),('NativeTargetAllocation176','0046b020')]],
    vtable=dict(address='0057E420',entries=[f'{item:08X}' for item in table]),
    scriptIdentities=[pin(effective),pin(readable)],
    sources=[pin(root/name) for name in ['Ported Game/Assets/Scripts/Sys4NativeDisplayBackground.cs',
        'Ported Game/Assets/Scripts/Sys4PreparedNativeDisplayBackground.cs','Ported Game/Assets/Scripts/Sys4Vm.cs',
        'Ported Game/Assets/Editor/NativeDisplayBackgroundTests.cs','Ported Game/Assets/Editor/NativeAdvTextureClearTests.cs',
        'Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Automation/Test-NativeStartupImages337.ps1']],
    protected=prior['protected'],productionFactoryInstalled=False,
    retainedFailure=pin(art/'NativeStartup348Full/repeat-0.stderr.log'),
    scope='Private sourceB618, outside ordinary1000-slot bank, same source/device owner. Native470/474 window geometry, explicit1024x576 unit/window-mode0 fixture. Two independent branches recreate twice, distinct immutable occurrence lifetimes, native32-bit fillalpha255. RGBA oracle initial BGR-order error retained and corrected; runtime color path unchanged. No live background draw/full window/constructor/timing/factory/fresh checkpoint/native video/gameplay acceptance.')
path=art/'NativeStartup348Acceptance.json';assert not path.exists();path.write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
progress='''Progress348: native25A stores raw mode/color then independently recreates private background sourceB618 for each reached display/window condition. Actual cold window-mode0 fixture creates two distinct1024x576 lifetimes outside ordinary1000-slot bank;1179648 opaque-black pixels exact in two fresh1179677-check startup runs, exact006@2080 frontier after12153 instructions. Native4803D0 uses device470/474 window dimensions, correcting OpenMaid logical-canvas wording. Same-raster/source ownership, malformed/read errors, signed colors, six mode combinations, occurrence exhaustion and retirement proven;24 physical cases/2550 checks/2448 pixels in full .NET twice/fresh Unity. Initial test expected BGR from RGBA readback; corrected oracle, runtime color path unchanged, failure retained. No active upload/allocation or RNG changes. Explicit cold window profile remains scoped; live B618 manager draw/full boot/factory/fresh native-timing save/video/gameplay acceptance open. Shipping/protected checkpoints unchanged. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup348Acceptance.json.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
    path=root/name;text=path.read_text(encoding='utf-8-sig');assert 'Progress348:' not in text
    path.write_text(text.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1),encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md','Doc/ReadableBinReference.md']:
    with (root/name).open('a',encoding='utf-8') as stream:stream.write('\n### Native private display background348 - 2026-10-08\n\n'+progress)
path=root/'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with path.open(encoding='utf-8-sig',newline='') as stream:
    reader=csv.DictReader(stream);fields=reader.fieldnames;rows=list(reader)
for row in rows:
    if int(row['Opcode'],16)==0x25a:
        row.update(ManagedContract='native-private-B618-display-background-color-348',SyntheticTest='PASS1179677-startup-two-fresh;24-mode-color-physical-cases-NET-Unity',AuthenticTest='SYSTEM4@2056-black-two-private-occurrences-next006@2080; window-mode0-scoped',Confidence='native-static-private-source-owner; live-window-manager-draw-save-open')
with path.open('w',encoding='utf-8',newline='') as stream:
    writer=csv.DictWriter(stream,fields);writer.writeheader();writer.writerows(rows)
print('PASS348 scoped native private background; live C3 acceptance remains open.')
