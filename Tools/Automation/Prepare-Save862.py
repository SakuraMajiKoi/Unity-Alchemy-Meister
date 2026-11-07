"""Pin Field UI extension and correct parsed-document observer identity."""
from pathlib import Path
import copy,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save862';OUT.mkdir(exist_ok=False)
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
failure=ROOT/'Tools/Artifacts/Save861/VerifiedA/failure.json'
evidence=OUT/'observer-and-ui-A.json'
create(evidence,dict(failure=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure)),observation='861 completes actual Field source AE sequence and first native Field frame/C8@5284, then minimap diagnostic times out. Observer used ReferenceEquals with ReadPinnedSource788 parsed copy; actual live source cannot equal that new parse. First and action complete costs exported (5first/max61.2121ms,1706action/max5.6382ms).',correction='Witness matches authenticated live FIELD source name plus proven exact draw offset/opcode. Input/bit/publication/mode/day requirements unchanged. Failure diagnostic now retains phase/click/draw counters. Test already uses using var c; no missing-disposal fix was required.',ui='Add exclusive development manual/guarded Field flag and narrowly pinned original SAVE01 row1/hash. Reuse same authored Title/confirmation/receipt/retirement/window/productioninput guards; add matching-slot and cross-profile/page/other-slot refusal tests. Unity driver toggles public minimap twice on normal Update and requires fresh settled Field/mode4/day unchanged. Shipping writers stay refused.'))
doc=ROOT/'Doc/SaveLoadChecklist.json';data=json.loads(doc.read_text());data['document_version']+=1
row=copy.deepcopy(data['requirements'][-1]);row.update(id='X23',group='load execution',requirement='Integrate authenticated original Field01 into the narrowly pinned Title Load development profile, verify candidate mode/day/first Field before replacement, production input minimap toggle/restore, old retirement/window rebinding and all restored owner retirement on an exact Unity build.')
row['stages']=dict(implementation='862 adds exclusive Field profile with pinned slot/hash and same production admission guards; guarded normalUpdate minimap driver.',component='861 private first Field succeeds but action witness parser-identity bug retained; corrected862batch and expanded slot guards pending.',integration='Actual Field Unity proof pending;853Map/Town remain prior scoped evidence.',gameplay='Mandatory physical Field entry remains unaccepted;native/2s/corpus/persistence/writer/C3 separate.')
row['evidence']=[evidence.relative_to(ROOT).as_posix()];row['revealed_by']=['X16','L05','E01'];row['priority_scope']='Source-established Field UI profile was missing; required selected-route integration and safe physical entry.';data['requirements'].append(row)
for row in data['requirements']:
    if row['id']=='X16':row['evidence'].append(evidence.relative_to(ROOT).as_posix());row['stages']['component']+=';861firstField succeeds;action witness compares separately parsed document identity and cannot observe redraw.862matches authenticated live source/offset/opcode;no input/state bypass.'
data['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements']);data['critical_path']['first_concrete_failure']='861 private Field first frame succeeds;action witness has wrong parse-object identity.862corrects witness and joins narrow Field UI profile before headless/Unity tests.'
data['session_status']='ACTIVE862:151known53scopedDONE98outstanding14blocked;90start+8new-0closed. FirstprivateField proven;action/UI correction pending.853remains verified user build;native/graph/writing/2s/C3open.'
doc.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
for kind in ['Build','Verify']:
    old=ROOT/f'Tools/Automation/{kind}-Save861.py';new=ROOT/f'Tools/Automation/{kind}-Save862.py'
    text=old.read_text().replace('861','862')
    if kind=='Build':text=text.replace('837 Map Mode/core and slot guard changes;', '862 Field initialization/minimap/Title slot guard changes;')
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
# Derive guarded exact-player harness, retaining all existing rejection,
# retirement, pin, frame hash, source, window and input assertions.
old=ROOT/'Tools/Automation/Test-TitleRestore853Map.py';text=old.read_text()
replacements=[
('assert mode in ("map","town")','assert mode in ("map","town","field")'),
("if mode=='map':cmd+=['--canonical-original-map837']", "if mode=='map':cmd+=['--canonical-original-map837']\nif mode=='field':cmd+=['--canonical-original-field855']"),
("('2' if mode=='map' else '3')", "('4' if mode=='field' else '2' if mode=='map' else '3')"),
("(0 if mode=='map' else 1)","(0 if mode in ('map','field') else 1)"),
("assert outcome['source']=='TOWN.BIN' and outcome['opcode']=='C8' and int(outcome['byte'])==0xBAC", "assert outcome['source']==('FIELD.BIN' if mode=='field' else 'TOWN.BIN') and outcome['opcode']=='C8' and int(outcome['byte'])==(0x5284 if mode=='field' else 0xBAC)"),
("                if mode=='map':", "                if mode=='field':\n                    assert outcome['before']==outcome['after']=='1'\n                    assert 'CANONICAL_RESTORE855_FIELD_ACTION savedMode=4 minimapToggleRestored=True daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log\n                    first=re.search(r'CANONICAL_RESTORE855_FIRST_FIELD savedMode=4 day=1 sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first\n                    firstPath=OUT/'Reference/restore855-first-field.rgba';assert firstPath.stat().st_size==1024*576*4 and sha(firstPath)==first[1]\n                    outcome['firstFieldSha256']=first[1]\n                if mode=='map':"),
('Actual original-save853 ','Actual original-save Field855 '),
('actualTitle\u2192verified candidate', 'actualTitle\u2192verified Field/Map/Town candidate')]
for a,b in replacements:
    assert a in text,a;text=text.replace(a,b)
text=text.replace('originalMap02 or Town05','originalField01,Map02 or Town05').replace('settled Town restore834.rgba','settled safe Field/Town restore834.rgba').replace('guarded first Map restore837-first-map.rgba','guarded first Map/Field restore837-first-map.rgba or restore855-first-field.rgba')
new=ROOT/'Tools/Automation/Test-TitleRestoreField855.py'
with new.open('x',encoding='utf-8',newline='\n') as f:f.write(text)
print('Prepared862 Field observer/UI profile, eight discoveries retained; no player offered.')
