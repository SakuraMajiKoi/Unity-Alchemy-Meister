"""Record reached atomic-init dependency and freeze the next exclusive stage."""
from pathlib import Path
import copy, hashlib, json, runpy
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Tools/Artifacts/Save859'
OUT.mkdir(exist_ok=False)
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
failure=ROOT/'Tools/Artifacts/Save858/VerifiedA/failure.json'
evidence=OUT/'atomic-init-dependency-A.json'
create(evidence,dict(evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest()),
    observation='858 Field initialization reaches SETOBJ.BIN@3C/1F4. SETOBJ numeric source has matching C382EF corpus pin and a paired1F5@91C. Existing canonical atomic handler/native evidence301 own635D8/635DC and raw GraphicsState clock; OpenMaid marker treatment is insufficient and not adopted.',
    correction='Join ordinary1F4/1F5 handler only with same live graphics/raw-clock owner, zero operands, exact continuation and no active/queued host callback. Preserve native clock sampling/nesting/progress; do not imitate legacy RenderState depth or no-op.' ))
doc=ROOT/'Doc/SaveLoadChecklist.json';data=json.loads(doc.read_text(encoding='utf-8'));data['document_version']+=1
row=copy.deepcopy(data['requirements'][-1]);row.update(id='X19',group='VM execution restoration',requirement='Execute reached paired native atomic begin/end during Field source initialization through the existing graphics-clock/nesting owner, retaining progress/continuation and refusing unproved callback-bearing initialization.',target_level='integration')
row['stages']=dict(implementation='859 joins existing native1F4/1F5 handler with exact graphics/clock/empty-callback guards.',component='858 concrete SETOBJ@3C/1F4 failure retained; new exact-binary Field init/action and regressions pending.',integration='Actual Field Unity proof pending.',gameplay='Physical Field entry/native timing/corpus/persistence acceptance remains separate.')
row['evidence']=[evidence.relative_to(ROOT).as_posix()];row['revealed_by']=['X16','V07','L03'];row['priority_scope']='Concrete858 initialization stop; existing ordinary canonical/native atomic proof reused within its stated profile.'
data['requirements'].append(row);data['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements'])
data['critical_path']['selected_route']='Authenticated original SAVE01, raw mode4/day1, SYSTEM4 literal FIELD17735, zero saved resources,2frames/292records; pure854 audit pins source/readiness/minimap sites.'
data['critical_path']['first_concrete_failure']='858 SETOBJ@3C/1F4;859 joins paired ordinary atomic handlers under the empty-callback/recorded-clock profile.'
data['session_status']='ACTIVE859:147known53scopedDONE94outstanding14blocked;90start+4new-0closed. Field initialization/action pending;853 remains verified user build. Fullgraph/native/writing/2s/C3 open.'
doc.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
for kind in ['Build','Verify']:
    old=ROOT/f'Tools/Automation/{kind}-Save858.py';new=ROOT/f'Tools/Automation/{kind}-Save859.py'
    text=old.read_text(encoding='utf-8').replace('858','859')
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
# Preserve command/discovery mistakes; no retry of a gameplay failure occurred.
lookup=OUT/'lookup-boundary-A.json'
create(lookup,dict(failures=['Nonexistent guessed Sys4Vm.NativeHostCallback.cs and Sys4Vm.NativeRestoreTiming781.cs in rg calls; actual callback handler was in already-returned Sys4Vm.cs.','Attempted optional reads of absent Prepare-Save857/858.py returned no content; use discovered paths.','Overbroad Darkshade analysis grep returned unrelated technical alias rows; no scene dialogue/CG/voice opened. Restrict future queries to relevant opcode-analysis file.'],correction='Discovered paths and bounded numeric source/handler read; no original-process or protected viewing.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='859 source discovery boundaries',build='source-only',subsystem='workflow',classification='Discovery/path and bounded-read failure',normalized_signature='859 path guessing and overbroad analysis query',raw_signature=lookup.read_text(),evidence=dict(path=lookup.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(lookup.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared859; four new dependencies retained; no runtime test acceptance.')
