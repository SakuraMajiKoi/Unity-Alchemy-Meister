"""Record the reached DRAWCH copy/metrics/anchor initialization family."""
from pathlib import Path
import copy,hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save861';OUT.mkdir(exist_ok=False)
def create(path,value):
    with path.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
failure=ROOT/'Tools/Artifacts/Save860/VerifiedA/failure.json'
evidence=OUT/'character-record-dependency-A.json'
create(evidence,dict(failure=dict(path=failure.relative_to(ROOT).as_posix(),sha256=sha(failure)),observation='860 passes DRAWOBJ resource family and reaches DRAWCH@B0/21D. Authenticated corpus/Readable DRAWCH0130f35a... has copy21D@B0,identity216@13C,load1F9@188,metrics208@1A4,draw1FB@310,anchor217@434,color203@5CC/5FC.',correction='Reuse same ordinary record copy and integer anchor plus canonical metrics query. Require exact argument count, known source operands, writable output cells and loaded bounded source metrics; preserve native evaluation/progress. Existing source copy missing behavior belongs canonical handler. No placeholder objects/metric defaults.',limits='Historical native implementation evidence and effective-corpus identity reused. Not new native/fullgraph/player acceptance; exact tests required.'))
doc=ROOT/'Doc/SaveLoadChecklist.json';data=json.loads(doc.read_text());data['document_version']+=1
row=copy.deepcopy(data['requirements'][-1]);row.update(id='X22',requirement='Execute reached DRAWCH raw-record copy, surface metrics query and integer anchor initialization through existing canonical record/surface owners with output knownness, exact source metrics and native evaluation/progress preserved.')
row['stages']=dict(implementation='861 joins21D/208/217 existing ordinary handlers under strict knownness/owner/source checks.',component='860 concrete DRAWCH@B0/21D stop retained; corrected Field initialization/action and regressions pending.',integration='Actual Field Unity proof pending.',gameplay='Physical Field entry/native/whole-corpus/persistence acceptance remains separate.')
row['evidence']=[evidence.relative_to(ROOT).as_posix()];row['revealed_by']=['X16','X21','L03'];row['priority_scope']='Actual860 Field initialization stop with source-established adjacent character redraw operations.';data['requirements'].append(row)
data['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in data['requirements']);data['critical_path']['first_concrete_failure']='860 DRAWCH@B0/21D;861 joins source-established copy/metrics/anchor group.'
data['session_status']='ACTIVE861:150known53scopedDONE97outstanding14blocked;90start+7new-0closed. Field continuation pending;853 remains verified user build. Fullgraph/native/writing/2s/C3 open.'
doc.write_text(json.dumps(data,indent=2)+'\n',encoding='utf-8')
for kind in ['Build','Verify']:
    old=ROOT/f'Tools/Automation/{kind}-Save860.py';new=ROOT/f'Tools/Automation/{kind}-Save861.py'
    with new.open('x',encoding='utf-8',newline='\n') as f:f.write(old.read_text().replace('860','861'))
print('Prepared861; seven discoveries retained; source-established character redraw family joined.')
