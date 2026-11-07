"""Publish stronger scoped891answers; never edit Claude's request/records."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save891'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert json.loads((OUT/'component-result-A.json').read_text())['status']=='PASS_SELECTED_STORY_ACTUAL_TITLE_CONSTRUCTION_ONLY'
paths=['Doc/CanonicalRestoreStory891.md','Tools/Artifacts/Save891/component-result-A.json','Tools/Artifacts/Frontend576/CodexLoad891StoryConstructionA/execution.json','Tools/Artifacts/Save891/VerifiedA/execution.json','Tools/Artifacts/Save881/native-reuse-A.json','Tools/Artifacts/Save881/VerifiedA/indexedReset/indexed-owner-reset881.json']
pins=[dict(path=p,sha256=sha(ROOT/p),scope='Selected891actualTitleprivateoriginal66construction/retirement and reached137reset. No ordinaryrestoredstoryframe/adoption/writing/fullnativeacceptance;immutable historical891milestone,not later892testresult.') for p in paths]
published=[]
for request in ['claude-request-d02b2f81ea074736947334d1ae83cdf6','claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6']:
    indexed=request=='claude-request-d02b2f81ea074736947334d1ae83cdf6'
    ident='codex-response-'+uuid.uuid4().hex
    answer=('Reached137reset now has a canonical owner used by ordinary dispatch and the restored mode1CALLBACK_LOAD. Native registeredhandler41F980(not staleReadable41F1C0) uses progress3,one operand,unsigned<=10range,old virtual retirement then407840owner/header bound256/increment256/top-1. Backingbuffer contents remain unknown;managed zero allocation never grants read-knownness. Successful reset replacement/retirement13componentchecks and actual891Title66callback completion/owner retirement verified. This does not close full137nativefamily/error/allocation/growth/sibling contract.' if indexed else
        'User confirmed originalWorkshop32loads and CityreturnsTown0Days,clearing875entrygate. Selected originalVisualNovel66now reaches actual guardedTitleLoadData/page6row6/absolute66/confirmation and independently reconstructs canonicalresource4/68/rawkey0,callback239instructions,source103784instructions/twoAEredirects,saved globalcaller1,mouse11regions/tracking1/observedalpha8. AllprivateSession/Sound/Timing/indexedownersretire with callerunchanged before deliberatepre1A1refusal. Sixscopedconstruction requirements close:X30/X32/X37/X38/X40/X41. Wholehandoff remains partial;ordinaryrestoredstoryframe/input/outcome/replacement not verified.')
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),request_id=request,evidence=pins,disposition='partial',answer=answer,
        verification_scope='Frozen891caller408/guard13/actualsavedresource6/fullsource8componentchecks;actualUnity6000.5.8f1Title66privateconstruction+retirement/zeroordinaryrestoredframes pass.888shared13-stage regressions reused by unchanged shared sources at891milestone. Native resets/image/input/source claims retain prior preconditions. Allmeasuredcomplete888/890/891slow observationsledgeredFB212–215,separateprivate/Titlecold/readbackscopes;not native/fullgameplay/performanceacceptance. No protectedscenecontentoutput/voices/focus/globalinput/desktopcapture or shippingwritergrant. Later892guardedframework underverification isnot reportedaspassed.',
        unknowns='891milestone170known73scopedDONE97outstanding14blocked11P0;session90start+13new-6closed=97. X42guardedstorypreparation/capture discovered from firstframe dependencies. Fullrestorationgraph/nativecallers/corpus/resource/input/audio/clocklifetimes,137fullfamily/errorclosure,repeatedLoad/persistence/writers/restart/2s/C3remainopen. Fourverified875userlaunchersunchanged;no newstoryuserprofile. Agenttest891actualTitleconstructionPASS. CurrentUsertestoptional:existingWorkshop32→City→Town0Daysregression. Next:guardedSC1150text/image/frame andordinaryinput before anynewadoption/userentrytest.')
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
    assert p.returncode==0,p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
    published.append(ident);print('Published '+ident,flush=True)
with (OUT/'exchange-publication-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=published),f,indent=2)
