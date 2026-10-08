from pathlib import Path
import json,hashlib,csv
root=Path.cwd();art=root/'Tools/Artifacts/CombatC3Animated'
def pin(p):return {'path':p.relative_to(root).as_posix(),'sha256':hashlib.sha256(p.read_bytes()).hexdigest().upper()}
prior=json.loads((art/'NativeStartup351Acceptance.json').read_text(encoding='utf-8'))
for item in prior['protected']:assert pin(root/item['path'])['sha256']==item['sha256']
reports=[]
for repeat in range(2):
 p=art/f'NativeStartup352FinalEntry/repeat-{repeat}/native-startup-canvas350.json';r=json.loads(p.read_text(encoding='utf-8'))
 assert (r['checks'],r['executed'],r['stopReason'],r['stopOpcode'],r['stopOffset'],r['rebuilds'])==(589877,89217,'StepLimit',0,2568,10)
 assert r['epochCurrent'] and r['rngUnchanged'] and r['activeUploadDelta']==r['activeGdiCallDelta']==0;reports.append(pin(p))
assert reports[0]['sha256']==reports[1]['sha256']
regressions=[]
for folder in ['NativeStartup352MeasuredFull','NativeStartup352Unity']:
 p=art/folder/'identity.json';assert json.loads(p.read_text(encoding='utf-8'))['status']=='PASS';regressions.append(pin(p))
for folder in ['NativeStartup352MeasuredFull/repeat-0','NativeStartup352MeasuredFull/repeat-1','NativeStartup352Unity']:
 p=art/folder/'native-initial-root-run352-tests.json';r=json.loads(p.read_text(encoding='utf-8'));assert r['status']=='PASS' and r['checks']==18;reports.append(pin(p))
identity=json.loads((art/'NativeStartup352MeasuredFull/identity.json').read_text(encoding='utf-8'));probe=pin(root/'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll');assert probe['sha256']==identity['probeSha256']
value={'status':'PASS_SCOPED_NATIVE_INITIAL_ROOT_RUN','reports':reports,'regressions':regressions,'probe':probe,'native':[pin(art/name) for name in ['NativeStartup352DisplayQuery/function-0042a450.txt','NativeStartup352FirstEntryOwner/function-00413e50.txt','NativeStartup352FirstEntryOwner/function-00423b90.txt','NativeStartup352EntryFlag/numeric-field-references.txt','NativeStartup352LogoArity/function-00420e80.txt','NativeStartup352LogoArity/function-00421030.txt','NativeStartup352LogoArity/function-004210a0.txt']], 'sources':[pin(root/name) for name in ['Ported Game/Assets/Scripts/Sys4Vm.NativeInitialRootRun.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4ScriptParser.cs','Ported Game/Assets/Editor/NativeInitialRootRunTests.cs','Ported Game/Assets/Editor/PreparedNativeMovieCallbackTests.cs','Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs']], 'protected':prior['protected'],'productionFactoryInstalled':False,'retainedFailures':[pin(art/'NativeStartup352Full/repeat-1.stderr.log')], 'scope':'Native130 actual2A450 initial-root-run5927C query, constructor1, progress3/resolved destination; not display mode. Native9 only later writer but whole reset not reconstructed: opted native owner rejects legacy teardown, does not clear flag alone. Unowned130 unsupported, legacy9 behavior unchanged. Movie20F3/2101/2111 parsing only, no unknown execution; exact full LOGO25/OP8 framing/Readable bytes. Eighteen .NET/Unity tests, same binary scoped root query twice. Research StepLimit89217 is not native frame/wait. Initial full second-process callback stall retained without telemetry/cause; failure-only telemetry added, thresholds unchanged; measured .NET twice/fresh Unity pass. No complete boot/window/live manager/factory/persistence/fresh native save/video/gameplay acceptance.'}
p=art/'NativeStartup352Acceptance.json';assert not p.exists();p.write_text(json.dumps(value,indent=2)+'\n',encoding='utf-8')
progress='Progress352: correction to351 wording: native130 is initial-root-run query, not display-mode query; numeric351 proof unchanged. Actual2A450 publishes5927C constructor1 through resolved output at progress3. Same engine owner survives fixture root starts; duplicate/late/unowned/invalid output/malformed guards proven. Native9 is sole later writer but complete reset remains unrecovered; opted native owner rejects legacy teardown, never clears only flag. Eighteen .NET/fresh Unity checks plus two same-binary589877-check actual startup prefixes89217 operations publish local2=1 before LOGO/OP branch; research StepLimit@2568 is not authored frame. Native movie20F/210/211 framing recovered3/1/1; complete LOGO25/OP8 parse matches Readable BINs, no guessed movie execution. Measured full .NET twice/fresh Unity rendering/state/save/timing suites PASS. Initial second-process warmed callback stall retained without telemetry/cause; failure-only metrics added,16.67ms unchanged; accepted callback maxima1.8116/1.6129ms. Shipping/checkpoints/GPU unchanged, factory off; full root opening/native manager/clock/window/persistence/fresh timing/video/gameplay gates remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeStartup352Acceptance.json.\n\n'
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert 'Progress352:' not in s;p.write_text(s.replace('Remaining gates, in dependency order:',progress+'Remaining gates, in dependency order:',1),encoding='utf-8')
for name in ['Doc/OpcodeCensus.md','Doc/NativeOpcodeEvidence.md','Doc/ReadableBinReference.md']:
 with(root/name).open('a',encoding='utf-8') as f:f.write('\n### Native initial-root-run352 — 2026-10-08\n\n'+progress)
p=root/'Tools/Artifacts/OpcodeCensus/opcode-ledger.csv'
with p.open(encoding='utf-8-sig',newline='') as f:reader=csv.DictReader(f);fields=reader.fieldnames;rows=list(reader)
for row in rows:
 op=int(row['Opcode'],16)
 if op==0x130:row.update(ManagedContract='native-initial-root-run5927C-query352; explicit-constructor-owner',SyntheticTest='PASS18-logic-framing-NET-Unity',AuthenticTest='SYSTEM4@2556/89217-prefix; local2=1; scoped-boot-owner',Confidence='native-static/fresh-query; complete-reset/factory/save-open')
 if op in [0x20f,0x210,0x211]:row.update(ManagedContract='structural-framing-only; native-movie-service-required',SyntheticTest='LOGO25/OP8-exact-Readable-BIN-and-parser; arity3/1/1',Confidence='native-static-framing-only; VM-runtime-open')
with p.open('w',encoding='utf-8',newline='') as f:writer=csv.DictWriter(f,fields);writer.writeheader();writer.writerows(rows)
print('PASS352 initial-root-run query scope, full.NET/Unity; C3 remains open.')
