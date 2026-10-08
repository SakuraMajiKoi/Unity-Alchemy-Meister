from pathlib import Path
import hashlib,json,csv
root=Path(__file__).resolve().parents[2];artifact=root/'Tools/Artifacts/CombatC3Animated'
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
prior=json.loads((artifact/'NativePresentationGaps330Acceptance.json').read_text())
for x in prior['protected']:assert fp(root/x['path'])['sha256']==x['sha256']
assert fp(root/'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll')['sha256']==prior['developmentGpuDll']
reports=[]
for n in range(2):
 d=artifact/f'NativeJoinedControl331Independent/repeat-{n}';p=d/'native-joined-control331.json';r=json.loads(p.read_text())
 assert r['status']=='PASS_JOINED_COLD_CONTROL_ONLY' and (r['commands'],r['controlCommands'],r['viewCommands'],r['records'],r['unknownQueries'])==(18637,53,81,295,0)
 assert r['viewSha256']=='46E4DF6F5334CE45E9CED2CFE378555F8CAB3FDDF00F78D13ADB51CBBB5D7F19' and r['rawSha256']=='D45AF5891F3BD8B4A6FAC4B35C4301560A308F43EDD7D48DAD3AC43A6C7E5377'
 assert (r['sourceCommands'],r['draws'],r['occurrences'])==(7547,345,294) and r['activeUploadDelta']==r['activeGridDelta']==0 and r['rngUnchanged'];reports.append(fp(p))
 old=artifact/'NativeJoinedView329/repeat-0'
 for name in ['native-host-load-source328.json','native-joined-explicit-target325.json','native-joined-source-text323.json']:assert json.loads((d/name).read_text())==json.loads((old/name).read_text())
 a=json.loads((d/'native-reached-source-history315.json').read_text());b=json.loads((old/'native-reached-source-history315.json').read_text());assert all(a[k]==b[k] for k in ['masks','commands','unknownResourceQueries'])
assert reports[0]['sha256']==reports[1]['sha256']
static=[]
for directory,address in [('NativeRecordControl331Static','004227f0'),('NativeRecordControl331OwnerStatic','00486020')]:
 p=artifact/directory/f'function-{address}.txt';s=p.read_text();static.append(fp(p))
 assert ('CALL 0x00486020' in s) if address=='004227f0' else ('CALL 0x00484b40' in s and 'MOV dword ptr [EAX + 0x2d0],EDX' in s)
items=json.loads((artifact/'NativePresentationGaps330/repeat-0/native-presentation-gaps330.json').read_text())['events'];controls=[e for e in items if e['opcode']==0x242];assert len(controls)==53
assert all(e['arguments'][1]['integer']==0 for e in controls)
references=[]
rows=list(csv.DictReader((artifact.parent/'OpcodeCensus/Corpus/effective-sys4-scripts.csv').open(encoding='utf-8-sig')))
for script in sorted(set(e['script'] for e in controls)):
 selected=root/next(x['SelectedSource'] for x in rows if x['Script'].upper()==script.upper())
 readable=root/'Doc/Readable_BIN_Files/ENG_Patched/patch'/script.lower().replace('.bin','.bin')
 # Preserve actual mixed-case basename in supplied reference tree.
 readable=next(p for p in readable.parent.iterdir() if p.name.upper()==script.upper())
 assert fp(selected)['sha256']==fp(readable)['sha256'];references.append(dict(script=script,calls=sum(e['script']==script for e in controls),effective=fp(selected),readable=fp(readable)))
compat=artifact/'NativeJoinedRaw326Compatibility'
for n in range(2):assert json.loads((compat/f'repeat-{n}/native-joined-raw326.json').read_text())==json.loads((artifact/'NativeJoinedRaw326Dispatch/repeat-0/native-joined-raw326.json').read_text())
acceptance=dict(status='PASS_SCOPED_JOINED_COLD_RECORD_CONTROL',reports=reports,static=static,references=references,protected=prior['protected'],developmentGpuDll=prior['developmentGpuDll'],productionFactoryInstalled=False,sources=[fp(root/p) for p in ['Tools/Probes/CombatBoundaryProbe/NativeJoinedRawBinding.cs','Tools/Probes/CombatBoundaryProbe/NativeReachedSourceHistory.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Automation/Test-NativeJoinedControl331.ps1']],scope='All53 native242 writes independently match330 numeric chronology/operands; canonical joined185-word registry equals separate full VM dispatch. Historical326 compatibility rerun PASS. No manager clock/aging, startup adoption, producer save, factory, video or gameplay acceptance.')
(artifact/'NativeJoinedControl331Acceptance.json').write_text(json.dumps(acceptance,indent=2)+'\n')
section="""### Current C3 joined native record control331 — 2026-10-08

C3 OPEN; C4 gated; shipping179 unchanged. No production native presentation factory installed. Continue until corrected build requires mandatory comparison; checkpoint timing migration preference remains pending.

Join all53 reached242 control writes with source/font/text/raw/digit/view/target chronology:18,637 commands,295 complete185-word records. Two fresh processes PASS; every control anchor/offset/resolved operand matches independently pinned330 inventory, complete words equal separate full canonical VM dispatch. Native004227F0 reads second/first operands and calls00486020; owner ensures record then writes2D0. Reached values are all0 for IDs0/1/2/5/6/7; final raw/view hashes remain329, while intermediate control ownership is now executed. Native manager's force/detached finite-channel rules still require actual clock/pass execution. SC0000/SC2000/SC2500 effective BINs exactly match Readable ENG_Patched copies; OpenMaid engine-context note corroborates detached-bit hypothesis, with Kamidori static evidence authoritative.

All source/resource/clear/text proofs unchanged; zero active upload/grid/RNG change. Historical326 compatibility rerun also PASS. No Assets/GPU/shipping change or native video/gameplay60FPS acceptance. Evidence:Tools/Artifacts/CombatC3Animated/NativeJoinedControl331Acceptance.json. Protected quick/backup format1 remain unchanged; neither records native clock history. No compatibility timing policy installed without requested preference.

Next: resolve checkpoint timing policy, join actual native manager passes/lazy starts and remaining330 controls, then versioned producer/save/live factory and corrected12-phase video/state/RNG/replay/save/input/audio/60FPS. Current user test optional: shipping179 Load Data, known leftward action, instant complete forecast and instant RMB return; existing build only. Urgent postcombat queue unchanged.

"""
for name in ['.github/workspace.instructions.md','Doc/Plan.md','Doc/GameSystemsChecklist.md','Doc/CombatRequirements.md','Doc/CombatNativeGraphicsWait.md','Doc/CombatC3Timing.md','Doc/CombatBattlePresentation.md','Doc/CombatNativeRangePresentation.md']:
 p=root/name;s=p.read_text(encoding='utf-8-sig');assert '### Current C3 joined native record control331' not in s;s=s.replace('### Current C3 supplemental presentation inventory330','### Historical C3 supplemental presentation inventory330',1);i=s.index('\n')+1;p.write_text(s[:i]+'\n'+section+s[i:],encoding='utf-8')
print('PASS331 joined native record controls; native manager/clock/save migration preference/factory/video/gameplay open.')
