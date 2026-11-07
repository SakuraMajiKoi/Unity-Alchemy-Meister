"""Retain851fail-closed source-version mismatch;pin effective sources before retry."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save852';OUT.mkdir(exist_ok=False)
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,data):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(data,f,indent=2);f.write('\n')
checks=[('TOWN.BIN','a1e9acb0fdb07b5bc9bd1b1b3fdfed967eb6cf2e1b42f3253cc528fde6412c0e'),('patch/SIINIT.bin','179f7524b5a0a1338c050383333f1453733f529cc13db738b224d27a354d1ef2'),('patch/ALLMAP.BIN','9d37fa9d901faf528e26d23af640e0db64b2cb334625e5accefc40682f76a636')]
pins=[]
for root in ['Ported Game/Original Game','Original Translated Game']:
    for rel,expected in checks:
        p=ROOT/root/rel;assert sha(p)==expected;pins.append(dict(path=p.relative_to(ROOT).as_posix(),sha256=expected))
create('effective-source-correction-A.json',dict(status='CONFIRMED_REJECTED_ALF_ORIGINAL_OFFSET',pins=pins,
    failure='851PlanTransitionMusic validatesBF@708from ALF_ORIGINAL/DATA1/TOWN. EffectiveENG_PatchedTOWN hash a1e9... has sameBF/G13EACE at71C. Guardcorrectlyrefused beforefirstframe;no Unitybuild/useradoption ran.',
    correction='Use verified effectiveTOWNBF@71C;SIINITdynamicmusic literal0/40and ALLMAP37 retained by exactmatchingruntime/translatedhashes. Do not use nonmatchingReadableoffsets. Fixone sourcevalidation site;retain851failure and rejectedclaim.',
    secondary='OpenMaid audio adapter supports BF reuse/forcedB7 distinction;Darkshade savecollection/opcode docs inspected but do not establish cold audio integration. Existing canonical Sound/preparation proofs remain authoritative within scope.',
    workflow='A guessed obsolete runtime Kamidori subdirectory was absent;RestoreSession788Tests establishes actual VFS root Ported Game/Original Game. Actualfiles discovered beforehashing.'))
p=ROOT/'Ported Game/Assets/Scripts/Sys4CanonicalTownTransition673.cs';q=OUT/'Before'/p.relative_to(ROOT);q.parent.mkdir(parents=True,exist_ok=True);q.write_bytes(p.read_bytes())
for old,new in [('Build-Save851.py','Build-Save852.py'),('Verify-Save851.py','Verify-Save852.py'),('Test-TitleRestore851Map.py','Test-TitleRestore852Map.py'),('Preview-Save851.py','Preview-Save852.py'),('Adopt-Save851.py','Adopt-Save852.py'),('Launch-Save851.py','Launch-Save852.py')]:
    s=(ROOT/'Tools/Automation'/old).read_text().replace('Save851','Save852').replace('CodexLoad851','CodexLoad852').replace('BUILT851','BUILT852').replace('PASS851','PASS852').replace('frozen851','frozen852').replace('original-save851','original-save852').replace('ADOPTED_SELECTED851','ADOPTED_SELECTED852')
    with (ROOT/'Tools/Automation'/new).open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save851.py').read_text().replace('Save851/BudgetA','Save852/BudgetA').replace("milestone='851'","milestone='852'").replace("['850','851']","['850','851','852']").replace('CodexLoad851','CodexLoad852')
with (ROOT/'Tools/Automation/Ledger-Save852.py').open('x',encoding='utf-8') as f:f.write(s)
data=json.loads((ROOT/'Doc/SaveLoadChecklist.json').read_text());assert data['document_version']==122;data['document_version']=123
for r in data['requirements']:
    if r['id']=='A23':
        r['evidence'].append('Tools/Artifacts/Save852/effective-source-correction-A.json');r['stages']['component']+=';851refused mismatched ALF_ORIGINALTOWN BF@708;effectiveENG_PatchedTOWN BF@71C now authenticated against bothruntime/originalhashes.852corrects validation;no fallback/guard weakening.'
data['critical_path']['first_concrete_failure']='851audio planner refused nonmatching ALF_ORIGINALTOWN offset;852uses exacthash-matched effectiveBF@71C. No Unitybuild/useradoption from851.'
data['session_status']='ACTIVE852:143known47DONE96outstanding14blocked;89start+7new-0closed=96.851failedsourceversionguard retained;effectiveTOWNBF@71Ccorrectedbeforefresh852build. No userprofile adopted;fullgraphunknown.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(data,indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'effective-source-correction-A.json'
h['record_failure'](ROOT,dict(test='851audio planner source-version admission',build='frozen851headless',subsystem='native-save-load',classification='Proven source-version mismatch;fail-closed before firstframe;852correction',normalized_signature='TOWNBF@708ALForiginal used instead of effectiveBF@71C',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Pinned effectiveTOWNBF@71C;retained851sourcefailure;prepared852exactbatch/checklist123.')
