"""One batched corrected Workshop/page admission integration candidate."""
from pathlib import Path
import hashlib,json,re
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save873';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
failure=read(ROOT/'Tools/Artifacts/Save872/VerifiedA/failure.json');assert 'effective/Readable source identity DRAWBUILD.BIN' in failure['raw']
create('readable-variant-correction-A.json',dict(status='RETAINED_WRONG_REFERENCE_VARIANT872',
    cause='Pure image-plan fixture selected ALF_ORIGINAL/DATA1/DRAWBUILD.BIN,while effective English VFS uses ENG_Patched/DRAWBUILD.BIN. No872ordinary Workshop run occurred after fail-fast.',
    proof='English DRAWBUILD SHA b1e121913a4d0d73a80e259a86614b8a96ef8f628bf7361cac93c40248702034;ALF7790af59e1f69d84018f3e0e81dc64afbcfe529270851b6d88b4ed076fa24aed. English file contains additional code (289vs285instructions),so full sources are not interchangeable. Relevant85C/8E4/91C/938/1784numeric dataflow sites independently rechecked in English listing and agree. Test now requires exact effective English BIN bytes;production helper source-contract guards unchanged.',
    evidence=[dict(path=p,sha256=sha(ROOT/p)) for p in ('Doc/Readable_BIN_Files/ENG_Patched/DRAWBUILD.BIN','Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/DRAWBUILD.BIN')]))
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save872.py').read_text().replace('Save872','Save873').replace('BUILT872','BUILT873').replace('frozen872','frozen873')
    if kind=='Build':
        s=re.sub("scope='[^']*'","scope='873frozen build only:originalWorkshop32/source-derived saved furniture preparation,page3/row2/absolute-slot32Title admission and ordinaryreturntoTown. Shared mode/frame/source/text/input/caller/retirement owners;no acceptance until exact-binary tests.'",s,count=1)
    else:
        s=s.replace("[('images','--saved-workshop-images872'),('workshop','--restore-workshop871')]","[('images','--saved-workshop-images872'),('caller','--native-caller736'),('boundary','--native-boundary737'),('workshop','--restore-workshop871'),('field','--restore-field855'),('map','--restore-map837'),('town','--restore-owned832'),('normalHost','--canonical-budget562-regression'),('guard','--canonical-guard567')]")
        s=s.replace('PASS_PRIVATE_WORKSHOP_FOCUSED','PASS_WORKSHOP_AND_AFFECTED_REGRESSIONS')
    with (ROOT/f'Tools/Automation/{kind}-Save873.py').open('x',encoding='utf-8') as f:f.write(s)
text=(ROOT/'Tools/Automation/Test-TitleRestore868.py').read_text()
changes=[('assert mode in ("map","town","field")','assert mode in ("map","town","field","workshop")'),
    ("if mode=='field':cmd+=['--canonical-original-field855']","if mode=='field':cmd+=['--canonical-original-field855']\nif mode=='workshop':cmd+=['--canonical-original-workshop873']"),
    ("('4' if mode=='field' else '2' if mode=='map' else '3')","('6' if mode=='workshop' else '4' if mode=='field' else '2' if mode=='map' else '3')"),
    ("0 if mode in ('map','field') else 1","0 if mode in ('map','field','workshop') else 1")]
for old,new in changes:
    assert text.count(old)==1,old;text=text.replace(old,new)
needle="                if mode=='map':"
addition="""                if mode=='workshop':
                    assert outcome['before']==outcome['after']=='0'
                    assert 'CANONICAL_TITLE_LOAD873_PAGE page=3 row=2 slot=32 guarded=True' in log
                    assert 'CANONICAL_RESTORE873_WORKSHOP_ACTION savedMode=6 afterMode=3 daysUnchanged=True ordinaryInput=True guarded=True shippingLoad=False' in log
                    first=re.search(r'CANONICAL_RESTORE873_FIRST_WORKSHOP savedMode=6 day=0 sha256=([0-9a-f]{64}) guarded=True beforeReplacement=True',log);assert first
                    raw=OUT/'Reference/restore873-first-workshop.rgba';assert raw.stat().st_size==1024*576*4 and sha(raw)==first[1]
                    outcome['firstWorkshopSha256']=first[1]
"""
assert text.count(needle)==1;text=text.replace(needle,addition+needle).replace('Actual original-save868 ','Actual original-save873 ')
with (ROOT/'Tools/Automation/Test-TitleRestore873.py').open('x',encoding='utf-8') as f:f.write(text)
create('test-intent-A.json',dict(reason='873batches proved furniture variant-reference correction with source-established missingWorkshopTitle profile and page/row/absolute-slot32guard. Pure source-plan/missing-writer and page-slot refusal checks first;privateWorkshopand Field/Map/Town/caller/boundary/normalHost/guard once on one frozen binary. Fail-fast concrete frontier retained.',
    UI='SAVE20C8/20E4/2100/211Cmaps page*10+row through L15C to absolute L13B;2940maps tab entry-10 to page. Admit only pin32atpage3row2;driver checks live mapping before clicking. Mode6firstSTUDIOframe is verified before replacement;ordinary entry5returnsTown/day0,then freshTownpublication/allretirement.',
    unity='After headless pass,build one Unitycandidate and run same-binary Workshop/Field/Map/Town guarded Title paths sequentially. Existing869intermediate minimap pixel proof reused only with unchanged producer/control/source logic;fresh headlessFieldpixels and normalUnityField input verify affected profile. Every retained measuredslow frame ledgered;native/fullgraph/corpus/persistence/writers/2s/C3remainopen.',
    limits='No newnativecollection/scene admission/state fabrication/extra save writing/focus/global input/desktop capture. Current869persistentplayers remain verified until replacement candidate completes gates.'))
print('Prepared873nine-stage batch and exact-playerWorkshop/page3/row2proof;frozen build next.')
