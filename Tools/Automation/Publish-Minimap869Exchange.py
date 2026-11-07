"""Withdraw the862visibility overclaim and publish corrected partial evidence;Claude records immutable."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save869'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
proof=read(OUT/'component-result-A.json')
assert proof['status']=='PASS_SELECTED_FIELD_MINIMAP_CORRECTION_MAP_TOWN_INTEGRATION'
old=read(ROOT/'Tools/Artifacts/Save862/exchange-publication-A.json')['responses']
oldRecords=[read(ROOT/'Doc/AgentCoordination/responses'/(ident+'.json')) for ident in old]
assert len(oldRecords)==2 and all(x['author']=='codex' and x['kind']=='response' for x in oldRecords)
pins=[dict(path=rel,sha256=sha(ROOT/rel),scope='Selected869visibleminimap correction/native counted-owner proof/exactUnityField-Map-Townintegration;physical retest/native/fullgraph/corpus/persistence/writers/2s/C3 remain open.') for rel in (
    'Doc/CanonicalRestoreMinimap869.md','Tools/Artifacts/Save869/component-result-A.json',
    'Tools/Artifacts/Save869/selected-integration-A.json','Tools/Artifacts/Save869/user-launcher-check-A.json',
    'Tools/Artifacts/Save869/BudgetA/execution.json','Tools/Artifacts/Save866/erase-contract-A.json',
    'Tools/Artifacts/Save863/user-failure-A.json')]
published=[]
def publish(record):
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+record['id']+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B',str(ROOT/'Doc/AgentCoordination/exchange.py'),
        'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(record['id']+'.stdout.log')).write_bytes(p.stdout);(OUT/(record['id']+'.stderr.log')).write_bytes(p.stderr)
    assert p.returncode==0,p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
    published.append(record['id']);print(record['kind']+' published '+record['id'],flush=True)
for prior in oldRecords:
    base=dict(schema=1,author='codex',created_utc=datetime.now(timezone.utc).isoformat(),evidence=pins,request_id=prior['request_id'])
    publish(dict(base,id='codex-resolution-'+uuid.uuid4().hex,kind='resolution',action='correct',targets=[prior['id']],supersedes=[],
        note='Withdraw862response visibility claim:the test verified flags/record changes and final restored frame only. User reported minimap remained visible;863reproduced it. The narrower first-frame/state/input/retirement evidence remains historical,not proof of intermediate disappearance. Native empty ADV reset used opcode1F7wrapper and deleted saved background0. Corrected869evidence follows;no Claude record edited.'))
    publish(dict(base,id='codex-response-'+uuid.uuid4().hex,kind='response',disposition='partial',
        answer='Corrected original Field minimap visibility. Native0041C654→454A80/454B72calls counted4843C0directly:empty range removes nothing. Opcode1F7wrapper4202A0deliberately erases one key forcount<=1. Separate managed owner/command APIs now preserve saved background0 during fresh ADV/history/digit cleanup;VM/saved-source1F7unchanged. Field candidate checks actual saved background identity/defined content before replacement. Exact869Unityintermediate pixels now disappear/return;normalField,Map02→Town/day0 andTown05day0→1pass on samebinary. Replaces withdrawn862overclaim;wholehandoff remains partial.',
        verification_scope='Frozen868ten-stage component batch:span123,Field13,Map28,caller240,boundary37,ADV336/VNcontrols/history/Town/normalHost/guard. Old336emptyspan oracle corrected using native proof;866failure retained.868UnityAPI compile failure retained;869soleUnity-conditional API spelling delta pinned and unchanged core868proof reused. Unity6000.5.8f1869Abuiltonce;guarded Field pixels/normalField/Map/Town sequentialactualTitle/productionLoad/receipt-before-replacement/candidate+duplicate refusal/oldretirement/windowbind/normalUpdate/newSoundTimingGameSessionretirement all pass. Three intermediate rawbuffers hashed;hidden/restored safeimages viewedonce,firstField/Map/Townunchanged observations reused. All retained863–869slow measurements ledgered;normalactive33ms gate passed with no partialrows. Threepersistentcommands checked-only;no agent unguardedlaunch/protectedoutput. Shippingwriters/unsupportedslots refused.',
        unknowns='153knownrequirements/63scopedDONE/90outstanding/14blocked/5P0;session90start,2new,2newlyclosed plus2reopenedreverified. Entire restoration dependencygraph not established. Physical correctedFieldminimap retest MUST:Play Original Saves Field Mode Development.cmd→Title→LoadData→SAVE01secondrow→smallminusnexttoNone must actuallyhide andrestoremap. Startup/loadingstilltensofseconds;2starget open. Native/wholecorpus/WorkshopModeSTUDIO/VisualNovelMode-story/repeatedLoad/persistence/writers/C3 open. Next afterrequiredretest:originalWorkshopModeSTUDIOsave ordinaryinteraction. Luna863read-only assignment/model/context/token observations retained;no finalreview accepted from unavailable child.'))
with (OUT/'exchange-publication-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PUBLISHED_CORRECTIONS_AND_SCOPED_PARTIAL',records=published,withdrawn=old),f,indent=2)
print('Corrected own862claims and published869partial evidence for C020/C021;Claude records untouched.')
