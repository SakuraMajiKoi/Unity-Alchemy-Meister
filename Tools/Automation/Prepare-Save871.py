"""Freeze a focused ordinary Workshop restoration attempt after pure870metadata proof."""
from pathlib import Path
import copy,hashlib,json,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save871';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
audit=read(ROOT/'Tools/Artifacts/Save870/VerifiedA/workshopAudit/restore-workshop870-audit.json')
assert audit['status']=='PASS_METADATA_ONLY' and audit['mode']==6 and audit['days']==0 and audit['Cutoff']==1
assert audit['hash']=='4f148315df3971b707e2607ddb86c9261509498c4d6f753991965458713f815b'
meta=ROOT/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreWorkshop871.cs.meta'
with meta.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
for kind in ('Build','Verify'):
    src=ROOT/f'Tools/Automation/{kind}-Save870.py';dst=ROOT/f'Tools/Automation/{kind}-Save871.py'
    s=src.read_text().replace('Save870','Save871').replace('BUILT870','BUILT871').replace('frozen870','frozen871')
    if kind=='Verify':s=s.replace("('workshopAudit','--restore-workshop870-audit')","('workshop','--restore-workshop871')").replace('PASS_WORKSHOP_METADATA_AUDIT_ONLY','PASS_PRIVATE_WORKSHOP_FOCUSED')
    with dst.open('x',encoding='utf-8') as f:f.write(s)
create('test-intent-A.json',dict(reason='870independent selected rawmode6/day0/context8/15/STUDIO17736/cutoff1/zeroresource proof establishes narrow no-modal Workshop candidate. Existing canonical text/image/ADVclosure already includesWorkshop674;extend only missing mode/source/readiness and completed nonmovie route guard.',
    execution='Focused private871sameVM/GameSession/Sound/Timing firstWorkshopframe,read-only outcome receipt,ordinary authored STUDIOentry5→Town/day0,freshTownpublication,and retirement. No TitleUI/adoption/user/native/wholegraph/performance acceptance yet.',
    reuse='Pinned870metadata proof;ordinary674Home/return rectangle/readiness and same-image native source contracts. Existing869native span/canonical preparation proofs remain scoped. No newnativecollection required.',
    risk='Mode/source admission and source-established empty movie frame gate extended;no statefabrication/genericmode6slot admission. UI still rejects original32 pending page/row guard proof. Broad applicable regressions and actualUnity follow once integration frontier reaches action.',
    sources=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Ported Game/Assets/Scripts/Sys4CanonicalRestoreModes837.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRestoreMovie817.cs','Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalRestoreWorkshop871.cs','Tools/Probes/CombatBoundaryProbe/RestoreWorkshop871Tests.cs')]))
d=read(ROOT/'Doc/SaveLoadChecklist.json');assert d['document_version']==139;d['document_version']+=1
template=d['requirements'][-1]
for ident,group,text,parents in [
    ('X26','gameplay state','Reconstruct the authenticated originalWorkshop32rawmode6/day0 into the existing canonical Workshop preparation,completed saved-source/nonmovie owners,coherent firstWorkshopframe and one ordinary interaction on the same GameSession. Independently verify outcome before replacement.',['L03','E01','X04']),
    ('X27','load execution','Admit only authenticated originalWorkshop32 through production TitleLoad with authored page/row separation;verify original candidate before replacement,normal input/ordinaryaction,oldretirement/windowrebind and restored GameSession/Sound/Timingretirement on one exactUnitybinary.',['X26','L05','I02','E01'])]:
    row=copy.deepcopy(template)
    for k in ('completed_session','reopened','reverified'):row.pop(k,None)
    row.update(id=ident,group=group,state='unfinished',target_level='integration',requirement=text,introduced_session=d['session'],revealed_by=parents,blocking_dependencies=[],selected_route_priority='P0',priority_scope='Source-established missing admission on metadata-ranked originalWorkshop32successful path;not a fullgraph prerequisite.')
    row['stages']=dict(implementation='871source/mode/movie-frame extension under focusedverification.' if ident=='X26' else 'ExistingLoadCaller736page0/slot1,2,5guard andManual836driver rejectWorkshop32/page3;authored10row geometry provides required page/row model. No extension yet.',component='870pure originalWorkshop32rawmetadata/source/context proof7checks;no gameplayexecution.',integration='Pending exact Unity/productionintegration.',gameplay='OriginalWorkshopload physicalentry is a futuremustgate after verified build;not yet user-testable.')
    row['evidence']=['Tools/Artifacts/Save870/VerifiedA/workshopAudit/restore-workshop870-audit.json','Tools/Artifacts/Save871/test-intent-A.json'];d['requirements'].append(row)
d['critical_path']['outstanding_p0']=sum(r['state']!='done' and r.get('selected_route_priority')=='P0' for r in d['requirements'])
d['critical_path']['first_concrete_failure']='Mode6/STUDIO/readiness and completed no-modal profile were absent;871narrow extension now under focusedprivatefirstframe/actionverification. Page0-onlyTitleLoadslotguard remains explicit X27.'
d['session_status']='ACTIVE871:155known63scopedDONE92outstanding14blocked/7P0;session90start+2new-0closed=92. Workshop32puremetadata passes;focusedfirstframe/actionintegration underway. Fullgraph/native/corpus/writers/2s/C3remainopen.'
(ROOT/'Doc/SaveLoadChecklist.json').write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
print('Prepared871focusedWorkshopintegration;X26/X27retained;155known/92outstanding/7P0.')
