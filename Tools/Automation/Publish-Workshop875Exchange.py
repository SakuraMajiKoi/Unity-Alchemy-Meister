"""Publish scoped Workshop continuation evidence without altering Claude records."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save875';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
proof=read(OUT/'component-result-A.json');assert proof['status']=='PASS_SELECTED_ORIGINAL_WORKSHOP_AND_FOUR_MODE_INTEGRATION'
budget=read(OUT/'BudgetA/execution.json');active=[x for x in budget['records'] if x['name'].endswith(' restoredUpdate')]
pins=[dict(path=p,sha256=sha(ROOT/p),scope='Selected875originalWorkshop32/Titlepage3row2/verifiedreplacement/furnitureAppend3/Townreturnand4modeintegration;physicalWorkshop/native/fullgraph/story/corpus/persistence/writing/2s/C3remainopen.') for p in (
    'Doc/CanonicalRestoreWorkshop875.md','Tools/Artifacts/Save875/component-result-A.json','Tools/Artifacts/Save875/selected-integration-A.json','Tools/Artifacts/Save875/user-launcher-check-A.json','Tools/Artifacts/Save875/BudgetA/execution.json','Tools/Artifacts/Save870/user-confirmation-A.json','Tools/Artifacts/Save875/append-fixture-correction-A.json')]
published=[]
for request in ('claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6'):
    ident='codex-response-'+uuid.uuid4().hex
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),request_id=request,evidence=pins,disposition='partial',
        answer='OriginalWorkshopSAVE32now reconstructs into one canonical mode6/day0/STUDIO17736graph and completeWorkshopframe verified before Title replacement. Authored City control returnsTown/day0withfreshframe. Originalsavedfurnituregrid maps through actual base/appendinitializerwriters;13variants prepared,includingitem759→Append3resource0x03000374. Exact VFS/Readablevariants validated;missing/ambiguous writers refuse. TitleLoadadmitsonlypinned32/page3row2withliverow/absolute-slotmapping;Field/Map/Townprofiles remain isolated. Sameexact875binary retainsFieldminimap/MapTown/Town0→1. User confirmed869correctedphysicalFieldminimap;neworiginalWorkshopentryremainsmust. Wholehandoff remains partial.',
        verification_scope='Frozen875nine stages pass:images11/source/refusal,caller339,boundary37,Workshop9,Field13,Map28,Town/normalHost/guard. Unity6000.5.8f1875Abuilt once;four sequentialguarded actualTitle/productionLoad/receipt-before-replacement/candidate+duplicate refusal/oldretirement/windowbind/normalUpdate/freshoutcome/newGameSessionSoundTimingretirement runs pass. Workshop/Townbuffershashpinnedthenviewedonce;unchangedFieldfirst/Map/Townpriorframeobservations reused. Normalactivebudget records:'+json.dumps(active)+'. Allretained870–875slow complete measurements ledgered,includingfailed/setup/private/diagnostic scopes. FouractualpersistentCMDcheck-onlypass;agentsneverlauncheduser-onlyunguardedplayer/readitsprotectedoutput. Shippingwriters/unsupportedslotactions remainrefused.',
        unknowns='157known67scopedDONE90outstanding14blocked5P0;session90start+4new(X26–X29)-4closed=90. Fullrestorationdependencygraphnotestablishedexhaustive. VisualNovelMode/story/othercontexts/resources/corpus/repeatedLoad/persistence/writers/2s/C3 remainopen.871missingfurnitureimage/runtime and872–874sourcevariant/appendfixturefailuresretained;no unchanged route rerun. FreshLunaLow/no-historyreviewassignment/input/cachecountersrecorded,no backend/costclaim. CurrentUsertestMUST:Play Original Saves Workshop Mode Development.cmd→TitleLoadData→fourthpage/thirdrowSAVE32→furnishedWorkshop→City→Town/day0. Loadingstilltensofseconds;not2sacceptance. Nextafterconfirmation:safeoriginalVisualNovelMode/storyrepresentative metadata/source/context audit.')
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
    assert p.returncode==0,p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace');published.append(ident);print('Published '+ident,flush=True)
with (OUT/'exchange-publication-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PUBLISHED_SCOPED_PARTIAL',responses=published),f,indent=2)
print('Published875partial responses for C020/C021;Claude records unchanged.')
