"""Retain the newly exposed COM ownership requirement without closing others."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d==read(OUT/'before-SaveLoadChecklist.json') and d['document_version']==85
d.update(document_version=86,session='20261027-771')
for r in d['requirements']:
    if r['id'] in ('R02','R04','R05','R07','R12','R17','A04','U01','U02','U03','U04'):
        r['stages']['component']+=';771fivefixedexports415instructions/20safetychecks/all4ownedprocessesretired;VMretirement269instructionsincludes593B4FreeLibraryandCoUninitializebeforelatermembers. NEW R18COMthread/apartment/successcount/teardown/messages/reentrancyownership. CRTlockinitialization/release/reallocation/retry/errorfrontiersnarrowed;no lifecycle/OS/alias/fullgraphclosure. 67distinctimportidentities276sites,notcontractacceptance.'
        if 'Doc/NativeRetirementDependencies771.md' not in r['evidence']:r['evidence'].append('Doc/NativeRetirementDependencies771.md')
d['requirements'].append(dict(id='R18',group='runtime ownership',state='unfinished',target_level='integration',
    requirement='Establish native COM apartment initialization/uninitialization ownership across startup48F110, VMretirement412CF0 and other observed sites:thread identity,success/failure/S_FALSE counts,interface/resource/teardown ordering,pending-message dispatch/reentrancy and private-candidate/adoption/retirement effects. Do not clone/persist an apartment as game state or uninitialize Unity/host-owned COM state on candidate failure.',
    stages=dict(implementation='Not integrated as a verified canonical/native caller ownership contract. No new COM API invocation or host-apartment change;shipping guards retained.',
        component='771pinnedCoInitialize48F1DD/CoUninitialize48FE01and412DA0/APIidentities;fixedrawcandidate542152/5421C3/542191/542206unvalidatedasfullfunctions. MicrosoftprimaryAPIthread/count/message-dispatchcontractsconsulted,not nativecaller success/refcount/route/alias/lifecycleproof. SelectedDarkshade/OpenMaidexact-termnegativecomparisonretained.',
        integration='Not verified for canonical bootstrap/privatecandidate/memberretirement/activecaller isolation. Known startup/member sites do not prove one-route count imbalance. Other producers/callers/successpaths/host-apartment ownership remainunestablished.',gameplay='Not accepted.'),
    evidence=['Doc/NativeRetirementDependencies771.md'],introduced_session='20261027-771',revealed_by=['R17','R02','R04','R05','A04','U02','U03','U04'],blocking_dependencies=[]))
d['session_status']='GoalACTIVE;771batchedVMretirement/CRTregistrationaudit415instructions20safetychecks;NEW R18nativeCOMthread/apartment/count/teardown/message-reentrancyownership.131known/40scopedDONE/91outstanding/15blocked;90start+1new-0closed=91. Fullgraph434entries224pinned2282edges754frontiers/notcomplete;semanticfixturescontinue. Runtime770Bsource/verifiedplayer768A/user709Cunchanged;allshipping/adoption/writer/gameplay/performancegatesretained.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
raw='Luna focused review stated56053Darithmetic wrap sets counter-1 and ends retries. Primary rejects that portion:LEAEAX,[ESI+3E8]doesnotset/testcarry;wrappedDWORDiscomparedto5CCD2C,JBEretainsit. For maxFFFFFFFE and counterFFFFFC18,+1000wraps0whichpasses;repeated+1000residuesaremultiplesof8,sentinelFFFFFFFFunreachableunderperpetualfailure. Native max/global-domain/writersunproved. This is a source-review semantic correction,notan original/nativeOOMexecutionfailure;boundednumericprefixwillverifyactualbranch.'
q=OUT/'allocator-review-wrap-correction-A.json';create(q,dict(raw=raw,source=dict(path='Doc/Game Systems/ToolingIsolation/Attempts/18f0a3c7807e4959abcc88ec7c236537/exports/function-0056053d.txt',sha256='03d8a240efd0e14f8775c7dba40ef9fe8079b37e340813ecc6bfea4127ae66cb')))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save771 allocator wrapper review wrap correction',build=None,subsystem='native-save-load/review',classification='Retained delegated review arithmetic correction',normalized_signature='56053Dwrapnotguaranteedretrytermination',raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared86:NEW R18;131known40scopedDONE91outstanding15blocked;reviewwrapcorrectionretained;goalACTIVE.')
