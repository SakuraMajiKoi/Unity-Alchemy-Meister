"""Retain buffer effect evidence and explicit caller/exception dependencies."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save751';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
m=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'));exports=[];final={}
for ident in ('d9a3f02054554c62b046ea790ea40103','521352bb937a4c08b12441e42a850d23'):
    folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
    for row in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+row['address']+'.txt');assert sha(p)==row['disassembly_sha256'];text=p.read_text(encoding='utf-8');rows=m['parse'](text);cov=m['coverage'](text)
        assert len(rows)==row['instructions'] and not cov['fallOff'] and not cov['outsideConditionalBranches']
        packet=dict(address=row['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=len(rows),coverage=cov,fixedCases=row.get('fixed_cases',[]),calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL'])
        exports.append(packet);final[row['address']]=packet
assert len(exports)==13 and len(final)==11 and sum(x['instructions'] for x in exports)==922 and sum(x['instructions'] for x in final.values())==790
for ident in ('69ca786bc39843eda9be063ce47c3eb6','7fad5c7c5e7d426e9fd21d9825ee6e2c','6cc34cfe1abd49b684f08cf768d515ec'):
    d=read(ATT/ident/'result.json');assert d['status']=='PASS' and d['tests']==20
buffer=read(OUT/'BufferA/result.json');profile=read(OUT/'ProfileA/result.json');assert buffer['status']==profile['status']=='PASS_SCOPED'
assert buffer['checks']==268806 and buffer['cases']==53760 and buffer['visitedInstructions']==700 and buffer['tableCellsVisited']==60 and buffer['sourceOverreadCases']==0
assert profile['checks']==1201 and profile['cases']==240 and profile['count']==23340
inventory=read(ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json')
calls=[x for x in inventory['mode3']['calls'] if x['operand'] in ('0x00556a50','0x00556ef0','0x00557260')];assert len(calls)==13
create(OUT/'loader-buffer-callsites-A.json',dict(status='SCOPED_ARGUMENT_FRONTIER',calls=calls,pinnedInlineCopy=profile['inlineLogicalCopy'],pendingCallSites=[x['at'] for x in calls if x['at']!='004107ef'],scope='Thirteen direct buffer callsites in747mode3overapproximation;exact numeric argument setups retained. PinnedSAVE05cutoff1inline8E110copy extent23340disjoint from six namedmusicfields/hostFlags. Other twelve caller extents/heap-bank/string/graphics/stack aliases remain unproved;callee byte effects do not discharge caller preconditions or timer/source/exception/othercallee effects.'))
create(OUT/'official-api-observations.json',dict(observed='2026-10-26',url='https://learn.microsoft.com/en-us/windows/win32/api/heapapi/nf-heapapi-heapfree',claims=['HeapFree frees a block from the specified heap;pointer comes from matching allocation/reallocation.','Nonzero result means success;zero means failure and GetLastError can provide details.','Freed memory must not be reused;double free can corrupt heap.'],scope='PrimaryAPIparameter/result/precondition documentation only. Does not prove the game passes valid nonalias pointers or close allocator/TLS/error effects;no source text reproduced.'))
create(OUT/'native-review-A.json',dict(status='SCOPED_NATIVE_BUFFER_EFFECT_REVIEW',exports=exports,functions=list(final.values()),listedInstructions=922,finalDistinctInstructions=790,nativeJobs=2,ownedProcessesRetired=8,executedOperationSafetyChecks=40,additionalRejectedOperationSafetyChecks=20,
    findings={
    '556A50/55CBB8':'Scalar low-byte fill and conditional zero SIMD path recovered. Sequentialwrites confined to supplieddestination under valid/nonwrapping bounds;noAPI/CALL/nativeclock/audio access in these listings. CPUfeatureword5CE848andreadonly codetables are inputs,not restored audio state.700instruction synthetic family checks establish testedfinite cases,not fullCPU/OS/error proof.',
    '556EF0/557260/55DFC2':'Two244row copybodies are identical under370hex relocation;forward/backward overlap paths,60reachable fixedtablecells and aligned SIMDtail recovered. All700bufferfamilyinstructions and60cells exercised on syntheticmemory against independentbytearrays;lengths through4097plus actual23340profile. No source overread in testedcases;arbitrary lengths,pointer validity/alias/caller extent preconditions not proved by testcount.',
    '557251/556960/55B5EB':'Wrappers tail to55B5EB. Null pointer returns;nonnull callsKERNEL32.HeapFree574180 with globalheap5CD5E0/flags0. Success returns;failure calls55E2A1TLS,GetLastError574094,55E25Ftranslation andstoreserrno. HeapFreeAPIidentity/preconditionsverified;game pointer provenance/heap ownership/errorTLSclosure remain open.',
    '55828E/5582F1':'Array destruction walks backward by suppliedstride andcalls supplieddestructor;construction walks forward withconstructor. Pinned40E380passesstride1C/destructor409870;40E6B0passesstride1C/constructor409850/destructor409870. Both call5605C0/560605EHsetup/teardown;5582D9/55833Ecleanupbranches remain explicit dependencies,not harmless noops.',
    '5568F2':'Constructs stack exception object through557F8C,setsvtable59E7FC,passes5B2F90metadata to5581E4thenINT3. Bounds failure is real exception/termination behavior;not successful cleanup or safe no-op.',
    'collectionScope':'751Arecapturedthreepartial741Bexports before751Cexpandedcopytables/tails. They are deduplicated,not newindependent proof.751Alauncher prose retained749template label;fixedtargets/profile/exportaddresses define reviewed scope,not that inheritedlabel.751Bneverlaunched:metadata preflightrefused unreachablealignmentzero padding;fresh751Creads only60validtargets.'},
    remaining={'A16/X10/R02':['Twelveother directbuffer callsiteargument extents andbank/string/graphics/stack pointeraliases','Fullnumberedloadothercallees/settings/graphics/resource/error/callbackclosure','5582D9/55833E/5605C0/560605EHhelpers;557F8C/5581E4exceptionpath','Nativeheap/pointerownership and55E25F/55DA96TLS/error paths','Clock/backend/physicalplayback transfer andR08saved-sourceentry remain unproved']},
    verification=dict(implementation='Bounded numeric synthetic bufferinterpreter/profile/range checker;no runtime C#change',component='270007assertions/54000cases;700nativeinstructions/60tablecells exercised;40job safetychecks plus20rejected-operationchecks',integration='No newplayer execution;750source/binarypins unchanged and prior actualTitle/privateprefixproof retained within originalscope',gameplay='Not accepted;B7/adoption/normalframes/writes/2s/hard33ms gatesunchanged'),
    limits='No nativeCPU/originalprocessexecution/fullx86/exception/allocator/heapalias/alllength/callerpreservation/nativeadoption/gameplay acceptance. Complete graph remains unestablished.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
p=OUT/'tooling-failure-2.json';raw='Get-Content guessed Review-Save741.py failed;discovered actual Review-Native741.py and Inspect-NativeLoad741.py.'
create(p,dict(diagnostic=raw,correction='Read discovered actual tools;no repeatedfailedlookup/native/runtime impact.'))
h['record_failure'](ROOT,dict(test='Save751 PE review path lookup',build='751tooling',subsystem='workflow',classification='Avoidable tooling path error',normalized_signature=raw,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry);h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Reviewed13exports/922rows,11distinctfinal/790rows;270007assertions/54000cases;12callerargument frontiers remain.')
