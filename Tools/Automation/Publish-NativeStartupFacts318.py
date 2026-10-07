from pathlib import Path
import hashlib,json
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fingerprint(path):return dict(path=path.relative_to(root).as_posix(),sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativeFreshGlyph317Acceptance.json').read_text())
for item in prior['protected']:assert fingerprint(root/item['path'])['sha256']==item['sha256']
assert fingerprint(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for repeat in range(2):
 directory=artifact/f'NativeStartupVerified318Fixed/repeat-{repeat}'
 path=directory/'native-startup-numeric-facts318.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_NUMERIC_REFERENCE_FACTS_ONLY'
 assert r['catalogSha256']=='0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652'
 assert r['compiled']==dict(AntiFontLevel=None,AspectMode=None,AutoFreeTex=3,BlankExtentMode=1,CreateObject=2,EnableAntiFont=1,PixelShader=None,PresentInterval=None,ScreenMode=None,ScreenX=1024,ScreenY=576,TextureBit=None,UseAntiFont=None,UseProportionalFont=1,VirtualFullScreen=None,VirtualFullScreenType=None)
 assert r['copiedIniSha256']=='80572EF02779DE243A612401D857843AABFBE45D4F10687B7D291C409F697F50'
 assert r['fontConstructor']==dict(native548=0,native35584=0,native313BC=0,native313D0=0,native35598=0,native355E8=0,scaleXWord=1065353216,scaleYWord=1065353216)
 reports.append(fingerprint(path))
 path=directory/'native-startup-reset-audit318.json';r=json.loads(path.read_text())
 assert r['status']=='PASS_NUMERIC_REPLAY_AUDIT_ONLY' and r['inputs']==142371 and r['rng']==2888055511 and r['resetBoundaries']==[]
 assert r['queryBoundaries']==[dict(offset=540684,ExecutedInstructionCount=138,slot=5)]
 reports.append(fingerprint(path))
assert reports[0]['sha256']==reports[2]['sha256'] and reports[1]['sha256']==reports[3]['sha256']
constructor=artifact/'NativeFont259Initialization/function-004588D0.txt';s=constructor.read_text()
for at in ['0x548','0x35584','0x313bc','0x313d0','0x35598','0x355e8']:assert f'MOV dword ptr [ESI + {at}],EBX' in s
assert 'XOR EBX,EBX' in s and 'FLD1' in s and 'FST float ptr [ESI + 0x355e0]' in s and 'FSTP float ptr [ESI + 0x355e4]' in s
mapping=artifact/'NativeStartup318ImporterRange/function-00473780.txt';s=mapping.read_text()
for line in ['00474396  PUSH 0x574fc4','0047452b  PUSH 0x575e80','00474224  PUSH 0x5764f0','004746c5']:assert line in s
proofs=[fingerprint(p) for p in [constructor,mapping,artifact/'NativeStartup318Importer/function-0047b6b0.txt',artifact/'NativeSourceIdentity315ReleaseOwners/function-00423b90.txt',artifact/'NativeSourceIdentity315ReleaseOwners/function-0040faa0.txt']]
acceptance=dict(status='PASS_SCOPED_STARTUP_NUMERIC_AND_STATIC_FACTS',reports=reports,native=proofs,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,source=fingerprint(root/'Tools/Probes/CombatBoundaryProbe/NativeStartupNumericFacts.cs'),scope='Compiled settings and native importer mappings recovered. Copied SYS4REG settings are reference only. No witnessed reset in reconstructed prefix; native initial718 and authentic startup still open. No production policy adopted.')
(artifact/'NativeStartupNumeric318Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section='''### Current C3 native startup numeric configuration318 — 2026-10-07

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison.

Unqualified S4IC settings are real per-game overrides: ScreenX1024/ScreenY576, CreateObject2, AutoFreeTex3, EnableAntiFont1, UseProportionalFont1, BlankExtentMode1. Native473780 importer maps CreateObject/AutoFreeTex/EnableAntiFont to typed set keys; earlier qualified catalog misses were not defaults. Native588D0 initializes548/35584/313BC/313D0/35598/355E8 to0 and scales to1. Immutable copied SYS4REG has32-bit texture/AA1/level0/knownMS Mincho, but does not prove current port preferences.

Agent test: PASS two fresh numeric/configuration/reconstructed-prefix audits, identical reports,142371 inputs/RNG2888055511; strict native instruction and protected hash checks. Native47B6B0 writes718=-1 even for absent source unless B638 locked; configured reset/load release paths are enabled. Reconstructed saved prefix witnesses no opcode9 before first216@SC0000:8400C, so initial718 is not yet recovered. Full SYSTEM4 parser remains unsupported at70@70; failure retained. No native reset injected, heap bytes inferred or installed AppData/registry/settings accessed. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartupNumeric318Acceptance.json.

Next: joined reached font/text producer with explicit native startup profile, recover source-query startup ownership, then native-clock/versioned producer save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant forecast/RMB return; existing build only. Urgent postcombat queue unchanged.

'''
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 path=root/name;text=path.read_text(encoding='utf-8-sig');assert '### Current C3 native startup numeric configuration318' not in text
 text=text.replace('### Current C3 native fresh glyph destination317','### Historical C3 native fresh glyph destination317',1);first=text.index('\n')+1;path.write_text(text[:first]+'\n'+section+text[first:],encoding='utf-8')
print('PASS318 numeric/static/configuration facts; initial source ownership remains open.')
