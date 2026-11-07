"""Strengthen the actual handoff answers; retain partial whole-project status."""
from pathlib import Path
from datetime import datetime,timezone
import hashlib,json,subprocess,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save901'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
paths=['Doc/CanonicalRestoreStory901.md','Tools/Artifacts/Save901/selected-story-entry-A.json','Tools/Artifacts/Save901/CheckOnlyA/execution.json','Tools/Artifacts/Save901/story-launcher-A.cmd','Tools/Artifacts/Save900/functional-integration-A.json','Tools/Artifacts/Save900/MapTraceReviewA/execution.json','Tools/Artifacts/Frontend576/CodexLoad899StoryPlayerA/execution.json','Tools/Artifacts/Save899/VerifiedA/execution.json']
pins=[dict(path=p,sha256=sha(ROOT/p),scope='901selected originalVisualNovel66 guarded actualTitle/GameSession/input/outcome/adoption/retirement and separately checked manualuser entry. Map899hardfailure/unknowncause retained;four875launchers unchanged;normalstory physicalentry pending. Historical immutable901boundary,not futureacceptance.') for p in paths]
published=[]
for request in ['claude-request-a14fc76794724d6683426940be255cfb','claude-request-ed6087c4f8ce42498cbccc543e48b9a6']:
    ident='codex-response-'+uuid.uuid4().hex
    record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.now(timezone.utc).isoformat(),request_id=request,evidence=pins,disposition='partial',
        answer='Selected original SAVE66 now reconstructs through actual guardedTitleLoadData/page6row6,independently verifies mode1/day0/firstpresentation before replacement,commits the canonicalGameSession,then normalUnity input acknowledges dialogue exactlyonce and reaches authored BUNKI choice. Forged/duplicate adoption refused;old/new Session/Sound/Timing owners retire. Shared live/private capture now guards before realpixelreadback. Full17managedstages and fourexisting profile functionalUnityregressions pass on exact oncebuilt899. Six individual selectedintegration requirements close:X31/X35/X36/X39/X42/X44;X34actualnondefaultUI remains open. Separate normaluserstory launcher901 on899passes actualCMDcheck-only;fourexisting875launchers untouched. Wholehandoff remains partial.',
        verification_scope='GuardedStory228updates107publications109generated-black captures,maxactive24.332ms,one native dialogueack0to1/choicewait. Only safeTitleimage emitted;no protectedtext/CG/voice inspection. User-only origin/cache fresh,separate,neveragentlaunched. ActualCMDcheck-only all5pass. Map899AfunctionalPASSbut one normalENTERMAP39.917ms hardfailure;sole diagnosticrepeat target17.415ms/max23.799ms doesnot explain/resolveA. Full899consolidation remains refused;allslow retained throughFB246. Shipping writers and unsupportedactions refused.',
        unknowns='172known80scopedDONE92outstanding14blocked6P0;session90start+15new-13closed=92. Fullrestorationgraph/U01-U06/native/corpus/repeatedloads/rollback/producerpersistence/savewriting/restart/2s/C3 remainopen. Mandatory currentphysicaltest:newVisualNovel launcher→TitleLoadData→seventhpage/seventhrowSAVE66→normalstory→finishline/click→choice. Next:attributable VM/kernel/manager investigation for retained Mapcost before fullconsolidation. No whole-system/native gameplay acceptance inferred from selected integration.')
    draft=ROOT/'Doc/AgentCoordination'/('codex-draft-'+ident+'.json')
    with draft.open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
    p=subprocess.run(['C:/Python314/python.exe','-I','-S','-B','-X','utf8',str(ROOT/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],cwd=ROOT,capture_output=True,timeout=60)
    (OUT/(ident+'.stdout.log')).write_bytes(p.stdout);(OUT/(ident+'.stderr.log')).write_bytes(p.stderr)
    assert p.returncode==0,p.stdout.decode(errors='replace')+p.stderr.decode(errors='replace')
    published.append(ident);print('Published '+ident,flush=True)
with (OUT/'exchange-publication-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PUBLISHED_STRONGER_SCOPED_PARTIAL',responses=published,claudeRecordsModified=False),f,indent=2)
