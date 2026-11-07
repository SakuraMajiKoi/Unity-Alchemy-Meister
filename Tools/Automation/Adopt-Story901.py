"""Offer only the independently verified story profile; preserve all four875s.

The five-profile899 adopter stays refused.  Its Map hard-budget failure is
neither overridden nor resolved here.  This is a selected functional story
entry for the required user check, not whole-build/performance acceptance.
"""
from pathlib import Path
import hashlib,json

ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save901'
BUILD='Tools/Artifacts/Frontend576/CodexLoad899A'
HELPER='Tools/Automation/Launch-OriginalSaveProfiles899.py'
WRAPPER='Play Original Saves Visual Novel Mode Development.cmd'
read=lambda p:json.loads((ROOT/p).read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest()
require=lambda ok,why: None if ok else (_ for _ in ()).throw(RuntimeError('Story-only adoption refused: '+why))

verified='Tools/Artifacts/Save899/VerifiedA/execution.json'
story='Tools/Artifacts/Frontend576/CodexLoad899StoryPlayerA'
budget='Tools/Artifacts/Save899/UnityBudgetB/execution.json'
repeat='Tools/Artifacts/Save900/MapTraceReviewA/execution.json'
require(not OUT.exists() and not (ROOT/WRAPPER).exists(),'fresh artifact/launcher paths required')
v=read(verified)
require(v['status']=='PASS_GUARDED_STORY_GAMESESSION_AND_SHARED_REGRESSIONS' and len(v['stages'])==17 and v['sourcePinsStable'] and all(x['exit']==0 for x in v['stages']),'all17shared managed stages')
identity=read(BUILD+'/execution.json')
require(identity['status']=='PASS' and not identity['violations'],'fresh899Unity build')
require(sha(BUILD+'/Build/KamidoriPort.exe')==identity['executableSha256'] and sha(BUILD+'/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')==identity['assemblySha256'],'exact899binary')
buildIntent=read(BUILD+'/intent.json')
for item in buildIntent['sources']+buildIntent['protected']:require(sha(item['path'])==item['sha256'],'source/protected pin '+item['path'])
run=read(story+'/execution.json');runIntent=read(story+'/intent.json')
require(run['status']=='PASS_ACTUAL_GUARDED_STORY_REPLACEMENT_AND_UNITY_GAMEPLAY' and run['ownedProcessRetired'] and not run['changedPins'],'actual guardedStoryUnity input/outcome/retirement')
require(all(runIntent['buildIdentity'][key]==identity[key] for key in ['assemblySha256','executableSha256']),'sameStorybinary')
b=read(budget)
storyBudget=next(x for x in b['records'] if x['name']=='CodexLoad899StoryPlayerA restored journal')
require(storyBudget['activeGate'] and storyBudget['count']>0 and storyBudget['partial']==0 and storyBudget['above33']==0 and storyBudget['maximumMs']<33,'selected guardedStory active frame gate')
require(not b['activeHardBudgetPassed'] and read(repeat)['normal899ConsolidationGatePassed'] is False,'retain unrelated Map failure and full consolidation refusal')
require(read('Tools/Artifacts/Save899/UnityRegressionsA/execution.json')['status']=='PASS_SAME_BINARY_FOUR_EXISTING_PROFILE_REGRESSIONS','functional shared regressions')

old=read('Tools/Artifacts/Save875/adopted-user-profiles-A.json')
oldPins={x['path']:x['sha256'] for x in old['pins']}
oldFiles=['Play Original Saves Workshop Mode Development.cmd','Play Original Saves Field Mode Development.cmd','Play Original Saves Map Mode Development.cmd','Play Original Saves Development.cmd','Tools/Automation/Launch-OriginalSaveProfiles.py']
before={p:sha(p) for p in oldFiles}
require(all(before[p]==oldPins[p] for p in oldFiles),'existing four875launchers/helper untouched')
inputRoot='Ported Game/Saves/NativeImport710/InputsA/'
require(sha(inputRoot+'SAVE/SAVE66.DAT')=='81faf2ed71457d23e5fcfceaf7350e73d7e93bc31c6103a1f3fd8b999a0ae07f','SAVE66 identity')
require(sha(inputRoot+'SYS4REG.INI')=='80572ef02779de243a612401d857843aabfbe45d4f10687b7d291c409f697f50','INI identity')
command=list(old['commands']['town'])
command[0]=str(ROOT/BUILD/'Build/KamidoriPort.exe')
command[command.index('-logFile')+1]=str(OUT/'User-only-placeholder.log')
command+=['--canonical-original-story897','--user-original-story-presentation899']
require(not any(x.endswith('-test') or x.endswith('-repro') or x in ['-batchmode','-nographics','--canonical-field-report','--canonical-diagnostic-quiet'] for x in command),'manual-only command')

OUT.mkdir(exist_ok=False)
text='@echo off\r\npushd "%~dp0"\r\n"C:\\Python314\\python.exe" -I -S -B -X utf8 "'+HELPER.replace('/','\\')+'" --manifest Tools/Artifacts/Save901/adopted-user-profiles-A.json --profile story %*\r\nset "launch_status=%errorlevel%"\r\npopd\r\nexit /b %launch_status%\r\n'
with (ROOT/WRAPPER).open('x',encoding='utf-8',newline='') as f:f.write(text)
paths=[HELPER,WRAPPER,verified,story+'/execution.json',budget,repeat,'Tools/Artifacts/Save900/functional-integration-A.json','Tools/Artifacts/Save899/UnityRegressionsA/execution.json',inputRoot+'SAVE/SAVE66.DAT',inputRoot+'SYS4REG.INI']
manifest=dict(status='VERIFIED_SELECTED_PROFILES',build=BUILD,commands=dict(story=command),verificationRuns=[story],pins=[dict(path=p,sha256=sha(p)) for p in paths],
    scope='Only selected Visual Novel Mode66 functional entry offered for mandatory physical user check. Agents always use immutable guard;normal user origin/cache separate and never agent-launched. Four existing875launchers unchanged. Story guarded active maximum24.332ms;normal user pixels/audio/timing unverified. Original899Map39.917ms remains unresolved/fullconsolidation false. Native/corpus/repeatedload/persistence/writers/2s/C3 remain open.',
    manualTestRequired=True,fullNormalProfileBudgetPassed=False,existingLaunchers=dict(manifest='Tools/Artifacts/Save875/adopted-user-profiles-A.json',hashes=before),storyActiveBudget=storyBudget)
with (OUT/'adopted-user-profiles-A.json').open('x',encoding='utf-8') as f:json.dump(manifest,f,indent=2);f.write('\n')
require(before=={p:sha(p) for p in oldFiles},'existing875files changed during isolated story adoption')
with (OUT/'adoption-result-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='ADOPTED_ONLY_SELECTED_STORY_FOR_MANDATORY_USER_ENTRY',manifest='Tools/Artifacts/Save901/adopted-user-profiles-A.json',manifestSha256=sha('Tools/Artifacts/Save901/adopted-user-profiles-A.json'),existing875Unchanged=True,userPlayerLaunched=False,fullConsolidationGatePassed=False),f,indent=2)
print('Adopted only new Visual Novel Mode launcher;four875launchers unchanged;no user player launched;Map/full consolidation gate remains open.')
