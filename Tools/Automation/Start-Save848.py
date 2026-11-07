"""Pin the actual saved-call replay failure and native decoded continuation contract."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save848';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x') as f:json.dump(data,f,indent=2);f.write('\n')
native=ROOT/'Tools/Artifacts/CombatC3Animated/NativeInputContextSlots140/function-00418360.txt'
assert sha(native)=='7c228810d75e7c9ad7cf8de11f20aa1ac95dec0c91597ffaedecefb3c21b2faf'
paths=['Tools/Artifacts/Save847/VerifiedA/map837/restore-map838-action.json','Tools/Artifacts/OpcodeBatch/native-call-script/opcode-003.txt',native.relative_to(ROOT).as_posix(),'Tools/Artifacts/Save717/primary-native-review.json']
create('saved-call-return-proof-A.json',dict(status='CONFIRMED_REPLAYED_SAVED_CALL_SITE',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in paths],
    observed='847regionpermission3/type2 permits Town. SELSTAGE writes mode3@338C;ALLMAPreturns through2@60FC;restored SYSTEM4 then executes call3@1B68→ALLMAP17567 again whilemode3. Old815frame ResumeOffset incorrectly copied saved in-flight call site7016 rather than its decoded continuation7028. It was only tested by a direct self-matching private return protocol,not authored child return.',
    native='003handler419FA6 stores parent progress3 before operand resolution/child activation.419FF4..41A014 records code word from PC;normal418360return selects parent and4184D8clears code58010,retaining parent dispatch progress58014. Canonical ordinary3call already stores byteOffset+4+8*argumentCount as caller continuation. Saved raw redirect PC remains the call site;normal caller return consumes its encoded opcode+operand words.',
    correction='For admitted literal call3 saved parents only,validate exact child ID and reached progress1+2*argumentCount;derive and require next decoded instruction. Store that continuation only in the canonical return frame. Do not mutate saved resume metadata,globals/permissions/locals or assume fixed byte offset for arbitrary calls. Other unsupported parent shapes fail closed.',
    limits='Reused static native subset plus genuine source/trace;not complete V08/native/allprofiles/persistence proof. MCPcatalog lacks418360;bounded local pinned export reused,no newnativecollection.'))
p=ROOT/'Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreCallers815.cs';(OUT/'BeforeA').mkdir();(OUT/'BeforeA'/p.name).write_bytes(p.read_bytes())
d=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert d['document_version']==118;d['document_version']=119
assert not any(r['id']=='V09' for r in d['requirements'])
d['requirements'].append(dict(id='V09',group='VM execution restoration',state='unfinished',target_level='integration',
    requirement='Convert a saved parent in-flight call into the authenticated decoded continuation when the restored child actually returns. Preserve raw saved redirect metadata and exact locals/entry/input owners;validate call/child/progress/next instruction and reject unsupported shapes before staging. Prove an authored mode transition does not re-enter the completed child.',
    stages=dict(implementation='848corrects815savedcaller ResumeOffset from decoded call/child/progress contract;underwork.',component='847actual Map action setsmode3 then replays savedALLMAPcall7016;earlier direct return test was self-matching and did not prove authoredreturn. New malformed/foreign-child/progress/decoded-boundary checks and realaction required.',integration='No corrected Unity authored mode-return proof yet;initialMapload/day-onlyTownproofs do not cover it.',gameplay='Not accepted;fresh Map→Town and current manual entry needed;full V08/allprofiles/native/persistence remain separate.'),
    evidence=['Tools/Artifacts/Save848/saved-call-return-proof-A.json'],introduced_session=d['session'],revealed_by=['V08','L03','E01'],blocking_dependencies=[],selected_route_priority='P0',priority_scope='Concrete847saved-parent call replay blocks actual mode transition;existing native/ordinary decoded-call contract reused without newcollection or guessed resume arithmetic.'))
for r in d['requirements']:
    if r['id']=='V08':r['evidence'].append('Tools/Artifacts/Save848/saved-call-return-proof-A.json');r['stages']['integration']+=';847authored child return exposes saved-call re-execution;NEW V09 decoded parent continuation required.815/818direct protocol remains scoped owner/alias evidence only.'
d['critical_path']['outstanding_p0']=11;d['critical_path']['first_concrete_failure']='847proves valid Town selection changesmode3,but815restored parent replaysALLMAPcall.848validates literal child/progress and derives decoded continuation before real mode-return test.'
d['session_status']='ACTIVE837–848:142known47scopedDONE95outstanding14blocked/11P0;89start+6new(X12–X15,W11,V09)-0closed=95. Concrete saved-call continuation defect proved;fresh correction/action/Unity pending. Graphincomplete/allothergatesretained.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n')
for src,dest in [('Build-Save847.py','Build-Save848.py'),('Verify-Save847.py','Verify-Save848.py')]:
    s=(ROOT/'Tools/Automation'/src).read_text().replace('Save847','Save848').replace('BUILT847','BUILT848').replace('frozen847','frozen848')
    with (ROOT/'Tools/Automation'/dest).open('x',encoding='utf-8') as f:f.write(s)
print('Pinned actual847saved-call replay/native progress contract;NEW V09/checklist119/95outstanding;fresh848stages ready.')
