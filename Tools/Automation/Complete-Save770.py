"""Version the raw-clock component result; retain unresolved owner dependencies."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save770';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
run=read(OUT/'HeadlessB/execution.json');assert run['status']=='PASS_SCOPED_RAW_DATA_CLOCK770' and run['sourceAndFixturePinsStable']
checks=[]
for group in ('raw770','clock558','guard'):
    for p in sorted((OUT/'HeadlessB'/group).glob('*.json')):
        d=read(p);assert d['status'].startswith('PASS')
        if 'checks' in d:checks.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),checks=d['checks']))
assert sum(x['checks'] for x in checks)==1396 and read(OUT/'HeadlessB/raw770/raw-data-clock770.json')['checks']==426
for pin in read(OUT/'HeadlessB/intent.json')['sources']+read(OUT/'HeadlessB/intent.json')['fixtures']:assert sha(ROOT/pin['path'])==pin['sha256']
assert sha(OUT/'HeadlessB/Build/CombatBoundaryProbe.dll')==run['assemblySha256']
paths=['Ported Game/Assets/Scripts/'+n for n in ('ISys4RecordedHostClock.cs','WorkspaceHostClockJournal.cs','Sys4NativeTimingHost.cs','Sys4TimerState.cs')]
def method(text,signature):
    start=text.index(signature);body=text.index('{',start);depth=1;at=body+1
    while depth:
        if text[at]=='{':depth+=1
        elif text[at]=='}':depth-=1
        at+=1
    return text[start:at]
for rel,signatures in [(paths[1],['internal static (WorkspaceHostClockJournal Journal,Clock Clock) Record(int input,ulong virtualTime,']),
                       (paths[2],['internal uint Sample()=>timeGetTime();','internal (WorkspaceHostClockJournal Journal,WorkspaceHostClockJournal.Clock Clock) Record(int input,ulong virtualOrigin)'])]:
    before=(OUT/'Before'/rel).read_text();after=(ROOT/rel).read_text()
    for sig in signatures:
        if sig.endswith(';'):assert sig in before and sig in after
        else:assert method(before,sig)==method(after,sig)
binding=OUT/'managed-owner-binding-A.json'
create(binding,dict(status='PASS_SCOPED_RAW_CLOCK_COMPONENT',sourcePins=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],assemblySha256=run['assemblySha256'],checks=checks,totalChecks=1396,
    unchangedDefaultMethods='ExistingJournal.RecordandTimingHost.Sample/Recordexactsourcebytes;policy1independentbyteoracleandresume/regressionpasses.',
    dependencies=[dict(requirement='R15',dependsOn=['R02','R05','R07'],discoveredSession='20261027-770',scope='Rawsamplegatesretirement;in-flightjournalpublicationafterquerycanoverlapretirement,sofullowner/adoptionneedslinearizedobservation/publicationlifecycle. No concurrencyacceptance.')],
    scope='Opt-in rawpolicy2/SyntheticversusownedWinMMprovenance/order/sameclock/replay/refusal;actualownedhost/journalcomponentonly.',
    limitations='NoData408/40C/410installation/canonicalprivatecandidatejoin/rawresume/sourceauthentication/fullproducerpersistence/Unity/resumedgameplay/adoption/writing/performanceacceptance. Rawcapacityexhaustionsource-reviewednotnewfixture-exercised. Aretirementreviewgapretained/freshBcorrectssequentialguard;in-flightpublicationoverlapremains.'))
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d==read(OUT/'Before/Doc/SaveLoadChecklist.json') and d['document_version']==84
shutil.copyfile(p,OUT/'before-checklist85.json');d.update(document_version=85,session='20261027-770')
for r in d['requirements']:
    if r['id'] in ('R02','R03','R04','R05','R07','R08','R15','U02','U03','U04'):
        r['stages']['component']+=';770freshfrozenB1396checks(426rawclock+970affectedjournal/audio/development/manager/wait/callback/sleep/guard). Opt-inrawpolicy2/provenancelabels/threeDataoperations/sameclockvirtualtime/rawDWORD/wrap/serialization/replay/refusal;actualownedWinMMhost/journalroundtripandretirement. DefaultRecord/Samplebyte-identical/policy1byteoracleandresumeverified. Aprimaryretirementreviewgapretained/freshBraw-onlyguards. Not Dataowner/privatecandidate/nativeepochresume/fullpersistence/Unity/gameplayclosure.'
        if 'Doc/NativeRawDataClock770.md' not in r['evidence']:r['evidence'].append('Doc/NativeRawDataClock770.md')
    if r['id']=='R15':
        r['stages']['implementation']='Implemented opt-inrawData-clockcapabilityonexistingjournal/clock/Timerowner;typednativeWinMMversussyntheticprovenance,explicitinitialization/completion/savepurposes,policy2serialization/policy1compatibility,rawreplay andfail-closedabsent/detached/retired/arbitrary-resume paths. Defaultbootstrap/developmentselectionunchanged;noDatafieldinstallation.'
        r['stages']['integration']='Not complete. ActualownedWinMMhost/journalcomponentroundtriponly;no realData408/40C/410 lifecycle/callsite join or private-candidate binding. Rawresume/epochrestorationrefused. NEW dependencyedgesR15->R02/R05/R07:sampleguardserializedwithhostretirement,butin-flightjournalpublicationcanfinishafterretirement;fullowner/adoptioncontractunestablished. Source labels aremetadata,notimportauthentication.'
        for parent in ('R02','R05','R07'):
            if parent not in r['blocking_dependencies']:r['blocking_dependencies'].append(parent)
d['session_status']='GoalACTIVE;770rawData-clockfoundation1396freshBcomponentchecks/nativeownedWinMMroundtrip;Aretirementreviewgapretainedandsequentialguardcorrected,in-flightpublicationlifecycleunestablished.130known/40scopedDONE/90outstanding/15blocked;90start+0newrequirements-0closed=90;3explicitR15dependencyedgesretained. Fullgraph730nativefrontiers/notcomplete. NoDataowner/privatecandidate/rawresume/adoption/writer/Unity/gameplay/performanceacceptance;verifiedplayer768A/user709Cunchanged.'
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
rollout=Path('C:/Users/patri/.codex/sessions/2026/10/27/rollout-2026-10-27T20-19-32-01a17ecd-b402-72f0-8877-832b8790e16d.jsonl');rows=[(i,json.loads(s)) for i,s in enumerate(rollout.open(encoding='utf-8'),1)]
contexts=[dict(line=i,model=r['payload'].get('model'),reasoningEffort=r['payload'].get('effort')) for i,r in rows if r['type']=='turn_context'];assert contexts and all(x['model']=='gpt-6-luna' and x['reasoningEffort']=='medium' for x in contexts)
usage=next(dict(line=i,info=r['payload']['info']) for i,r in reversed(rows) if r['type']=='event_msg' and r['payload'].get('type')=='token_count')
create(OUT/'delegation-review-A.json',dict(agent='/root/luna770_clock_review',requestedModel='gpt-6-luna',requestedReasoningEffort='medium',contextInheritance='none;handshake-onlybeforeactualresolvedidentityverification;focusedsource-reviewandcorrectionfollowuponly',rollout=str(rollout),observed=contexts,usage=usage,scope='Recordedassignmentnotphysicalbackendattestation;reportedcumulativeandlast-turninput/cachecountersonly,nocost/savingsinference. Readonlyclockreview;initialno-defectfindingdoesnotcoverprimary-discoveredretirementgap. Followupconfirmsthecorrectionandindependentlyreportsin-flightpublicationlimit;primaryretainsitR15->R02/R05/R07. No native/Data/Unity/gameplayacceptance.'))
create(OUT/'component-review-B.json',dict(status='PASS_SCOPED_RAW_DATA_CLOCK770',checks=1396,rawChecks=426,assemblySha256=run['assemblySha256'],stageSeconds=sum(x['seconds'] for x in run['stages']),sourceAndFixturePinsStable=True,limits=read(binding)['limitations']))
print(json.dumps(dict(status='PREPARED_CHECKLIST85',checks=1396,rawChecks=426,assemblySha256=run['assemblySha256'],known=130,done=40,outstanding=90,new=0,closed=0)))
