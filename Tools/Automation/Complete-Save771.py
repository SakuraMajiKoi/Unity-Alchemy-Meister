"""Retain semantic fixtures, callback roots, unknown COM sites and model evidence."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save771';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
tests=[]
for name,checks in [('RetirementA',950),('AllocatorA',232),('LockA',106)]:
    p=OUT/name/'result.json';d=read(p);assert d['status'].startswith('PASS') and d['checks']==checks
    for pin in d['sources']:assert sha(ROOT/pin['path'])==pin['sha256']
    tests.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=checks,scope=d['scope']))
assert sum(t['checks'] for t in tests)==1288
targets=['0044c8b0','00542152','005421c3','00542191','00542206'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](targets,OUT/'restoration-graph-U.json')
windows=read(ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json');matches={a:[] for a in targets};count=0
for job in windows['jobs']:
    p=ROOT/job['export']['path'];assert sha(p)==job['export']['sha256']
    for w in read(p)['windows']:
        count+=1;addresses={f"{i['address']:08x}" for i in w['instructions']}
        for a in targets:
            if a in addresses or int(a,16)==w['start']:matches[a].append(dict(path=job['export']['path'],sha256=sha(p),start=w['start']))
assert count==137
create(OUT/'remaining-callsite-admission-A.json',dict(full=lookup,numericWindows=count,windowMatches=matches,scope='Entries/interiorinstructions/olderwindowschecked;rawCOMcallsitesarenotfunctionentries. Acceptedmatchesmustbereused,boundedmissesremainunproved.'))
create(OUT/'mcp-identity-A.json',dict(server='kamidori-research',version='0.1.0',catalog_sha256='1d3687d9da1ac897a0528d419c7bbee10865d6bf084ffaf386e226f2dbff49cc',image_identity_from_pinned_evidence='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4',functions=20,instructions=2739,verification='research_identitythenlist_functions(limit20,offset0),2026-10-28;hosttooloutputsprimary-reviewed. Noneofthe5remainingtargetaddressesoccursinreturnedcatalog. No refreshedcatalog/currentnativecoverageclaim.',scope='Read-onlypinnedexports;notliveimage/process/completecallgraph/nativeorrestorationacceptance. Hostconfiguration/catalogrefreshremainsusercontrolled.'))
g=read(OUT/'restoration-graph-U.json')
for root in g['roots']:
    if root['address'] in ('0048f110','00413c40') and 'R18' not in root['requirements']:root['requirements'].append('R18')
assert not any(r['address']=='0044c8b0' for r in g['roots'])
g['roots'].append(dict(address='0044c8b0',role='VM635E0array retirement callback passed as data to55828E',requirements=['R02','R04','R05','R09','R18','U03','U04'],provenance='Pinned412CF0PUSH44C8B0at412F6B/call55828Eat412F7B;callbackbodyunproved.'))
g['callbackRegistrations'].append(dict(function='00412cf0',pointerAt='00412f6b',target='0044c8b0',registrationCallAt='00412f7b',registrationFunction='0055828e',state='fixed-pointer-observed-not-complete-dispatch-proof'))
g.setdefault('unresolvedExternalCallCandidates',[]).extend(dict(requirement='R18',candidate=x,source=dict(path='Tools/Artifacts/Save771/native-com-lifecycle-A.json',sha256=sha(OUT/'native-com-lifecycle-A.json')),state='fixed-FF15-raw-candidate-not-pinned-function-or-instruction-proof') for x in read(OUT/'native-com-lifecycle-A.json')['fixedRawReferenceCandidates'] if x['candidateCall'].startswith('0054'))
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g);create(OUT/'restoration-graph-V.json',g)
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==86;shutil.copyfile(p,OUT/'before-checklist87.json');d['document_version']=87
for r in d['requirements']:
    if r['id'] in ('R02','R04','R05','R07','R09','R12','R17','R18','A04','U01','U02','U03','U04'):
        r['stages']['component']+=';7711288passingnumericchecks:950VMretirement/4syntheticcases/all283caller-wrapperinstructions;232allocator/22cases+1wrapprefix/99instructions;106lock/8cases+2boundedprefixes/109instructionsincludingactualEHhelpers. NonmutatingopaqueVMmembers/COM/module/free/API/allocator/error/finallycontracts remainconditional;not nativeOS/thread/alias/exception/lifecycle/integrationclosure. Native55828Ecallback44C8B0PUSHsourceaddedasexplicitroot,bodyunproved;4rawCOMcallcandidatesretained. MCP20functionidentitycatalogverifiedunchanged/outsidecurrentmissinghelpers.'
        if 'Doc/NativeRetirementDependencies771.md' not in r['evidence']:r['evidence'].append('Doc/NativeRetirementDependencies771.md')
    if r['id']=='R12':
        r['stages']['component']+=';Heapbootstrapabsenceandcoldlock10stopatunknown/recursiveboundaries;normalwarm/cold/race/init-failfixturedoesnotproveCRTbootstraporlock10preinitialization. 56053Dcounterwrapterminationreviewclaimfalsifiednumerically;actualmax/globalwriters/new-handlerdomainremainunestablished.'
d['session_status']='GoalACTIVE;771131known40scopedDONE91outstanding15blocked;90start+1NEW R18-0closed=91. Fivefixedexports415instructions/20safetychecks/all4ownedprocessesretired;1288scopednumericcheckswithnativeOS/callee/alias/lifetimeclosuresunestablished. ExplicitVMarraycallbackroot44C8B0and4rawCOMcandidatesretained;fullgraphnotaudited. Runtime770Bsource/verifiedplayer768A/user709Cunchanged;alladoption/writer/gameplay/performancegatesretained.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
modelReviews=[]
for agent,requested,effort,path,context in [
    ('/root/luna769_startup_fields','gpt-6-luna','medium','C:/Users/patri/.codex/sessions/2026/10/27/rollout-2026-10-27T19-33-51-01a17ea3-e208-7601-84e9-7738d7cdacff.jsonl','noneinitialspawn;focusednativeCRTfollowupinverifiedchildcontext,no primaryhistory'),
    ('/root/luna771_lock_review','gpt-6-luna','low','C:/Users/patri/.codex/sessions/2026/10/28/rollout-2026-10-28T07-42-07-01a1813e-9ea8-71f1-9c17-58321bdd1a96.jsonl','none;handshakeonlyuntilresolvedidentityverified,line8;focused60instructionreadonlytask')]:
    rollout=Path(path);rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)];observed=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context'];assert observed and all(x['model']==requested and x['reasoningEffort']==effort for x in observed)
    usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
    modelReviews.append(dict(agent=agent,requestedModel=requested,requestedReasoningEffort=effort,contextInheritance=context,rollout=path,observed=observed,usage=usage))
create(OUT/'delegation-review-A.json',dict(agents=modelReviews,scope='Recordedassignmentnotphysicalbackendattestation;reportedcumulativeandlast-turninput/cachecountersonly,nocost/savingsinference. Readonlyallocator/lockreview;primaryrejectedwrap-terminationclaimandverifiedcounterexample. Lock10coldrecursion/bootstrap/finally/raceassumptionsretained;syntheticfixturesdo notproveactualthreading/nativecallers. Priorchildfinishedbeforecurrenthostresume;neverresumedunknownoldagents.'))
create(OUT/'component-review-A.json',dict(status='PASS_SCOPED_RETIREMENT_ALLOCATOR_LOCK',checks=1288,nativeInstructions=415,safetyChecks=20,ownedProcessesRetired=4,tests=tests,stats=g['indexStats'],scope='Callerbranches/pins/ABI/writesconditionalonsyntheticcallee/APIcontracts;no nativeCPU/OS/COM/heap/thread/alias/exception/callback/persistence/candidate/adoption/gameplayacceptance.'))
print(json.dumps(dict(status='PREPARED_CHECKLIST87',checks=1288,known=131,done=40,outstanding=91,new=1,closed=0,stats=g['indexStats'],windowMatches={k:len(v) for k,v in matches.items()})))
