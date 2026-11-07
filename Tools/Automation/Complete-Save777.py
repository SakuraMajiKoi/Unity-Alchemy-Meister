"""Seal reviewed native bodies; preserve every unresolved acceptance boundary."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save777'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
review=read(OUT/'native-review-A.json');assert review['instructions']==629
for f in review['functions']:assert sha(ROOT/f['path'])==f['sha256']
scope='777: eight normal audio/FilterMapper helper bodies,629 numeric instructions,20 isolation checks,all4 owned processes retired. Call/field/virtual-method review only;no original/API/device/registry execution. 131known/40scopedDONE/91outstanding/15blocked;91start+0new-0closed=91.'
limits='Graph18:67jobs302listings60roots454entries239pinned2365edges788frontiers;structural inventory is not semantic closure/full restoration audit. Constructor knownness/aliases, decoder/device/locks/FPU/errors/callers/apartment ownership and source/private-clock/B7/AE/adoption/persistence/resumed gameplay/2s/33ms remain open. Filter registration helper is not automatically a numbered-load prerequisite. No runtime change/newUnity/frame;775B internal components,768A guarded Unity,user709C retained. Goal ACTIVE.'
doc=ROOT/'Doc/NativeAudioOwners777.md'
doc.write_text('''# Native audio receiver review777

Eight pinned numeric bodies were collected under the approved fixed-operation Ghidra launcher. See [review](../Tools/Artifacts/Save777/native-review-A.json) for hashes, instruction counts and direct calls. All629 instructions are retained;20 safety checks passed and all4 owned processes retired. This is static contract review, not device execution or resumed-save acceptance.

541EE0 initially calls IFilterMapper.UnregisterFilter, then conditionally RegisterFilter, RegisterPin and RegisterPinType through its interface slots; it normalizes HRESULT80070002 to0. Null setup returns1. Microsoft SDK interface declarations corroborate slot purpose; actual caller reachability, apartment/registry lifetime and the surrounding542xxx function entries remain unknown. This helper is not an automatic B7 prerequisite. Primary reference: https://learn.microsoft.com/en-us/windows/win32/directshow/amoviesetupregisterfilter (observed2026-10-28;identity/shape reference only,no native implementation equivalence asserted).

46AC10 initializes its own receiver fields and derived404100/4663A0/46DD50 constructors call it before installing their own vtables and selected fields. This does not establish the parent music facade418/41C producer or assume unmentioned bytes zero. 48B400 calls unclosed48C070, stores device/channel/format and lock/busy pointers, and initializes selected wrapper fields. Child/caller ownership and lifetime remain open.

48BB00 first calls48BAB0, then constructs a36byte buffer descriptor from the format pointer. Device virtual slot+C creates the buffer; its QueryInterface obtains another interface, whose slot+C installs four notification positions derived from the stored byte length and format values. Error paths format/report and return0. Success resets selected playback fields and returns1. Native interface GUID/descriptor-flag meaning, error helpers, callback/thread/buffer lifetime and cleanup remain separate obligations; no sound/device API was executed.

48ACD0 combines the stored master gain with its argument using wrapped multiplication and signed division by10000, then follows zero/nonzero floating conversion paths before48BA50. Existing gain/FPU proofs must be reused within their preconditions; this batch does not prove arbitrary gain domains, helper559C20, FPU control state or backend mutation. No guessed constants were added to runtime.

The PE export directory exposes one ordinal1 target48A460; it does not establish DllRegisterServer/UnregisterServer or the542xxx caller entries. Opaque export-name bytes were not exposed. All native graph frontiers remain explicit. Data publication implementation follows separately; no shipping load/write or session replacement is enabled.
''',encoding='utf-8')
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);before=read(OUT/'before-SaveLoadChecklist.json');assert d==before and d['document_version']==91
d.update(document_version=92,session='20261028-777',session_status=scope+' '+limits)
for r in d['requirements']:
    if r['id'] in ('A04','A08','A16','A17','R02','R04','R05','R09','R18','U02','U03','U04'):
        r['stages']['component']+=';'+scope+' '+limits
        r['evidence'].append('Doc/NativeAudioOwners777.md')
for a,b in zip(before['requirements'],d['requirements']):assert all(a[k]==b[k] for k in ('id','state','target_level','requirement','introduced_session','revealed_by','blocking_dependencies'))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8');runpy.run_path(str(ROOT/'Tools/Automation/Update-SaveLoadChecklist.py'))['main']()
p=ROOT/'Doc/SaveLoadRestorationGraph.json';prior=read(p);assert prior['document_version']==17;previous=sha(p);g=read(OUT/'restoration-graph-Y.json')
g.update(document_version=18,session='20261028-777',requirements_document_version=92,requirements_document_sha256=sha(ROOT/'Doc/SaveLoadChecklist.json'),artifact='Tools/Artifacts/Save777/ReviewA/SaveLoadRestorationGraph.json')
g['requirements']=[dict(id=r['id'],group=r['group'],state=r['state'],target_level=r['target_level'],revealed_by=r['revealed_by'],blocking_dependencies=r['blocking_dependencies']) for r in d['requirements']]
assert {r['address'] for r in prior['roots']}<={r['address'] for r in g['roots']}
for n in g['nodes']:
    if 'source' in n:assert sha(ROOT/n['source']['path'])==n['source']['sha256']
p.write_text(json.dumps(g,indent=2)+'\n',encoding='utf-8');dest=OUT/'ReviewA';dest.mkdir()
for name in ('SaveLoadChecklist.json','SaveLoadChecklist.md','SaveLoadChecklist.history.jsonl','SaveLoadRestorationGraph.json','WorkflowFailures.json','NativeAudioOwners777.md'):shutil.copyfile(ROOT/'Doc'/name,dest/name)
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('a',encoding='utf-8') as f:f.write(json.dumps(dict(document_version=18,path='Tools/Artifacts/Save777/ReviewA/SaveLoadRestorationGraph.json',sha256=sha(dest/'SaveLoadRestorationGraph.json'),checklist_version=92,previousDocumentSha256=previous,scope=scope+' '+limits))+'\n')
paths=[p for p in OUT.rglob('*') if p.is_file()]+[Path(__file__),ROOT/'Tools/Automation/Prepare-Save777.py',ROOT/'Tools/Automation/Review-Save777.py'];manifest=OUT/'component-result-A.json'
create(manifest,dict(status='PASS_SCOPED_NATIVE_RECEIVERS777',scope=scope,limitations=limits,metrics=dict(known=131,done=40,outstandingStart=91,outstandingEnd=91,new=0,closed=0,blocked=15),evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in paths]))
p=ROOT/'Doc/ProjectProgress.metadata.json';m=read(p);m['boundaries'].append(dict(id='Save777 normal audio and FilterMapper receivers',manifest=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),scope=scope,stages=dict(native='629 static instructions/20 safety checks',oracle='No new numeric execution',managed='No runtime change',unity='No new Unity/frame',production='Shipping disabled',acceptance=limits),blockers=limits));m['test_evidence'].append(dict(path=manifest.relative_to(ROOT).as_posix(),sha256=sha(manifest),category='Save777 receiver review',scope=scope+' '+limits));p.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
for rel in ('Doc/Plan.md','Doc/Game Systems/ResearchIndex.md'):
    p=ROOT/rel;s=p.read_text(encoding='utf-8-sig');assert 'Codex777 (' not in s;first,_,rest=s.partition('\n');p.write_text(first+'\n\nCodex777 (2026-10-28): '+scope+' '+limits+' See Doc/NativeAudioOwners777.md. Next:atomic Data/TimerState publication within775 host lease,then batched missing native receiver contracts.\n'+rest,encoding='utf-8')
print(json.dumps(dict(status='SEALED777',checklist=92,graph=18,outstanding=91,new=0,closed=0,goal='ACTIVE')))
