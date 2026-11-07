"""Version narrowed769 findings without closing or dropping any requirement."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==83
shutil.copyfile(p,OUT/'before-checklist84.json');d['document_version']=84
for r in d['requirements']:
    if r['id'] in ('M09','R11','R12','R14','R16','R17','R02','R04','U01','U02','U03','U04'):
        r['stages']['component']+=';769completed13fixedexports760instructions/60safetychecks/all12ownedprocessesretired.1135numericstatus-configchecks/190cases/152instructions;236vectorchecks/20cases/all74instructions;461actualfrozen768Bguardchecks/115cases. APIidentities/constructorlocalkey/ROL21and711logicalprojectionreused;noadditionalencoding/RNGdraws. Existingowned-processguard/preloaderreused,notnewintegration. NativeHeapSize/retry/locking/VMretirement412CF0andotherrawstatusconsumers/aliasesremainunclosed.'
    if r['id']=='R17':
        r['stages']['implementation']='Existing canonical constructor-random/script-load guard already models key/encodedzero and owned IsDebuggerPresent;769reuses it without new RNG/encoding/module execution. Fullnativeowner/caller/lifecycleintegrationnotestablished.'
        r['stages']['component']+=';FixedKERNEL32.DLL/IsDebuggerPresentBOOL(void)identity;41418Blocalkey->415646ECX->415701593AC;4052E0ROL21producer. No uniquewriter/alias/lifetime/fullconstructorclaim.'
d['session_status']='GoalACTIVE;769batchedstartup/shared/error/platformauditretained13exports760instructions/60safetychecks/1832scopednumeric-and-managedchecks.130known/40scopedDONE/90outstanding/15blocked;89start+1NEW R17-0closed=90. PriorX11integrationclosure retained;fullgraph415entries219pinned2215edges730frontiersnotcomplete. Runtime768A/user709Cunchanged;shipping/adoption/writer/gameplay/performancegatesretained. ContinueprovenrawData-clockcapabilityandremainingnativeownershipbatch.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
mod=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'));raw=mod['IMAGE'].read_bytes();assert hashlib.sha256(raw).hexdigest()==mod['PIN'];pe=mod['Pe'](raw)
imports=[x for x in pe.imports() if x['iat'] in ('00574190','00574078','005740b8')];assert len(imports)==3
create(OUT/'fixed-runtime-metadata-D.json',dict(status='PASS_FIXED_IAT_METADATA',imageSha256=mod['PIN'],imports=imports,scope='ThreefixedengineAPIimportidentitiesonly;no nativeCPU/API/registryorprotectedgamecontent.'))
rollout=Path(read(OUT/'delegation-review-A.json')['rollout']);rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)];contexts=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context']
assert contexts and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='medium' for x in contexts)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-B.json',dict(agent='/root/luna769_startup_fields',requestedModel='gpt-6-luna',requestedReasoningEffort='medium',contextInheritance='noneinitialspawn;followupretainsfocusedchildcontextonly',rollout=str(rollout),observed=contexts,usage=usage,scope='Recordedassignmentnotphysicalbackendattestation;reportedcumulativeandlast-turncountersonly,nocost/savingsclaim. Followupreadonly74instructionvectorreview;noedits/processes/testexecution. Primarycheckedallfindingsandaddednull-return/alignmentcases;allocator/API/alias/lifetimelimitsretained.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
failures=[('native-binding-doc','rg: Doc/NativeJoinedRawBinding.md: Das System kann die angegebene Datei nicht finden. (os error 2)'),
('clock-wildcard-paths','rg: Ported Game/Assets/Scripts/Sys4NativeData*: Die Syntax für den Dateinamen, Verzeichnisnamen oder die Datenträgerbezeichnung ist falsch. (os error 123)\nrg: Ported Game/Assets/Scripts/Sys4NativeClock*: Die Syntax für den Dateinamen, Verzeichnisnamen oder die Datenträgerbezeichnung ist falsch. (os error 123)'),
('clock-optional-note','Get-Content -LiteralPath Tools/Automation/Review-NativeDataClock766.py -ErrorAction SilentlyContinue failed: guessed optional path does not exist;no emitted content.')]
for label,raw in failures:
    q=OUT/('failed-discovery-'+label+'.json');create(q,dict(raw=raw,correction='No unchanged retry;rg --files/discoveredparentglobfiltersinstead. These were path/tooling failures,not native/runtime failures.'))
    h['record_failure'](ROOT,dict(test='Save769 discovery '+label,build=None,subsystem='workflow',classification='Retained tooling failure',normalized_signature='Save769 failed discovery '+label,raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print(json.dumps(dict(status='PREPARED_CHECKLIST84',known=130,done=40,outstanding=90,blocked=15,new=1,closed=0,imports=imports)))
