"""Publish scoped progress and the cleared Workshop user gate;continue implementation."""
from pathlib import Path
import collections,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save884'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==149 and len(d['requirements'])==165
def create(name,value):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
reports=['Tools/Artifacts/Save876/user-confirmation-A.json','Tools/Artifacts/Save876/VerifiedA/storyAudit/restore-story876-audit.json','Tools/Artifacts/Save878/VerifiedA/execution.json','Tools/Artifacts/Save881/VerifiedA/indexedReset/indexed-owner-reset881.json','Tools/Artifacts/Save882/VerifiedA/sourceInitialization/story879-callback-stop.json','Tools/Artifacts/Save883/VerifiedA/sourceInitialization/story879-callback-stop.json']
failures=[f'Tools/Artifacts/Save{s}/VerifiedA/failure.json' for s in (879,880,881,882,883)]
manifest=OUT/'component-result-A.json'
create('component-result-A.json',dict(status='PARTIAL_COMPONENT_PROGRESS_NO_STORY_GAMEPLAY',metrics=dict(known=165,scopedDone=67,outstandingStart=90,outstandingCurrent=98,new=8,closed=0,blocked=14,P0=12),reports=[dict(path=p,sha256=sha(ROOT/p)) for p in reports],retainedFailures=[dict(path=p,sha256=sha(ROOT/p)) for p in failures],
    limits='884test pending,not a pass. No originalVisualNovelMode frame/Titleadmission/adoption/Unity/gameplay acceptance. Old875originalWorkshopphysicalgate nowconfirmed;allfour875launchers remain current. Fullgraph/native/corpus/persistence/writing/2s/C3open.'))
groups=collections.defaultdict(collections.Counter)
for row in d['requirements']:
    groups[row['group']][row['state']]+=1
    if row['introduced_session']==d['session']:groups[row['group']]['new']+=1
table='\n'.join('| '+g+' | '+str(c['done'])+' | '+str(c['unfinished'])+' | '+str(c['blocked'])+' | '+str(c['new'])+' |' for g,c in groups.items())
doc=ROOT/'Doc/CanonicalRestoreStory884.md'
with doc.open('x',encoding='utf-8') as f:f.write('''# Original Visual Novel Mode restoration: bounded progress884

The user confirmed that original Workshop SAVE32 loads and City returns to Town at0Days. This clears the875physical entry gate. The four875original-save launchers remain the verified user build.

The next metadata-ranked original Visual Novel Mode representative is SAVE66:rawmode1/day0,twoframes,26records,one saved secondary image row(slot4/resource68/packedparameter0). The27current nonmenu story saves have eight resource-row families. The876audit checks all27with90checks and three guarded preparations;it resolves no image/voice and executes no source/frame. SourceSC1150/10225is admitted by the unchanged registry guard and hash-pinned;SC5300remains excluded. This is no general story-source or presentation permit.

Saved secondary rows now use the ordinary canonical image loader/descriptor/lease owners,in native order and with the unchanged packed parameter.878passes11pure sequencing/refusal checks and6actual private descriptor/geometry/defined-content checks. Primary receiver reloads remain refused. No pixels or scene content were output. X30integration and broaderX04/X10/R13contracts remain unfinished.

The bounded callback has exposed and crossed concrete dependencies:137reset at35C;131window-alpha query at82C;1B6host-state query atC3C.881normalVMreset passes13checks,including unsigned bounds,replacement retirement,header/sentinel and unknown backing contents.882actualcallback returns observed nondefaultalpha16.883uses independently captured59390and the reached88/1CAwriters for19A/1CB,and reaches final101flush after232callbackinstructions. These are scoped component results from synthetic constructor/caller witnesses,not actualTitle/Unity/gameplay acceptance. The whole879–883source probes remain failed;their earlier stops and raw diagnostics are retained.

884adds the final native input flush/message close with nullable observed caller7207C/73D14,and source-established259/258mirrored slot setup. The existing canonical slot handler now preserves native progress and mask-before-index evaluation. Its pure VM check and the bounded source-initialization run are pending at this publication. Ordinary mode1frames,source readiness,protected presentation/audio,text preparation,actualTitle selection,outcome verification,replacement and resumed input are still gated.

Native research reused47E4F0and the reviewed137constructor/first-insertion/handler evidence;no newnative collection was needed. Historical Readablelabels are not stable native addresses:137is registered at41F980. Darkshade/OpenMaid labels remain hypotheses. Fresh Luna/low read-only reviews used no inherited history;recorded routing and available input/cache counters are retained separately from requested settings. No backend,cost or savings claim follows. Primary independently verified findings;the880review did not recover a native contract and was not used to infer one.

The full persistent checklist retains every known requirement and discovery in all eleven system groups plus completeness-unknown dependencies. Counts are unweighted requirements,not assertions or a completion percentage. Session20261104-876starts90outstanding,discovers8(X30–X37),closes0,and currently has98outstanding/67scopedDONE/14blocked/12P0. Implementation,component,integration and actual resumed-gameplay acceptance remain separate. The full restoration dependency graph is not established exhaustive.

| Group | Scoped DONE | Unfinished | BLOCKED | NEW this session |
|---|---:|---:|---:|---:|
'''+table+'''

[Complete versioned requirements](SaveLoadChecklist.md),[JSON](SaveLoadChecklist.json),[append-only history](SaveLoadChecklist.history.jsonl). Known completeness gaps include full native/parser/caller dependencies,other saved resource/source/context families,story quarantine/readiness,whole-corpus continuation,repeated loads/rollback,all producer/resource/input/audio/clock/font ownership,persistence and writing/restart. Nothing was silently removed,merged,or closed by another component's pass.

All output is isolated under workspace artifacts;original/reference saves remain unchanged. No story frame was captured/viewed or voice played. No ordinary frame has executed in these tests;this supplies no gameplay frame-budget or loading-speed acceptance. Existing875normal active frame results and ledger remain scoped;startup/loading stilltake tens of seconds and the2srequirement remains open. Shipping writers,C3and background playtesting remain gated.

Agent test:876opaque metadata audit;878exact resource construction;881reset13checks;882–883numeric callback progression above,with failed whole runs retained.884is pending. User test optional:existing verified Play Original Saves Workshop Mode Development.cmd→Title/LoadData/fourthpage/thirdrowSAVE32→City→Town0Days. This repeats the already confirmed875regression only. Next actionable step:complete the selected callback/source initialization,then establish guarded originalVisualNovelMode first-frame/readiness before any replacement or new user test. Work continues autonomously.
''')
scope='875originalWorkshopentry/CityTown0Days physicallyconfirmed.87627caseopaqueaudit/878secondaryresourceconstruction/881reset13checks/882nondefaultalpha16/883callback232instructions verified within component scope;884finalcallback/source batch underverification.'
limits='No originalVisualNovelMode ordinaryframe/Titleadoption/Unity/gameplay acceptance.165known67scopedDONE98outstanding14blocked12P0;session8new0closed. Fullgraph/native/corpus/persistence/writers/2s/C3open;four875userprofilesunchanged.'
meta=read(ROOT/'Doc/ProjectProgress.metadata.json');meta['boundaries'].append(dict(id='Save884 original Visual Novel Mode bounded construction',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='Existing source/native image/reset/config/input contracts reused;fullnativeunknown.',oracle='Independent saved66rawmetadata/row and nondefault observedalpha;no gameplay oracle.',managed='Scoped component passes and retained honest callback stops through883;884pending.',unity='No new originalVisualNovelModeUnityrun.',production='877resource/881reset/882–884caller/config/initialization source changes underintegration;no newmode1admission.',acceptance=limits),blockers=limits))
meta['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save884 partial original Visual Novel Mode construction',scope=scope+' '+limits))
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;first,_,rest=p.read_text(encoding='utf-8-sig').partition('\n');p.write_text(first+'\n\nCodex884 (2026-11-04): '+scope+' '+limits+' See Doc/CanonicalRestoreStory884.md and complete SaveLoadChecklist. No current mandatory user test;continue selected callback/source initialization and guarded story readiness.\n'+rest,encoding='utf-8')
print('Published scoped884progress;Workshop physical gate cleared;no component→gameplay promotion. Continue implementation.')
