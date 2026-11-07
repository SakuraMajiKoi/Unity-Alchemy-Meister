"""Pin all three actual VFS/Readable variants before the corrected batch."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save874';OUT.mkdir(exist_ok=False)
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
assert 'effective/Readable source identity ITINIT.BIN' in read(ROOT/'Tools/Artifacts/Save873/VerifiedA/failure.json')['raw']
sources=[]
for live,reference in [('Ported Game/Original Game/patch/ITINIT.bin','Doc/Readable_BIN_Files/ENG_Patched/patch/ITINIT.bin'),('Ported Game/Original Game/DRAWBUILD.BIN','Doc/Readable_BIN_Files/ENG_Patched/DRAWBUILD.BIN')]:
    assert (ROOT/live).read_bytes()==(ROOT/reference).read_bytes()
    sources.append(dict(runtime=live,reference=reference,sha256=sha(ROOT/live)))
with (OUT/'source-identity-correction-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(cause='873fixture picked root EnglishITINIT instead of effective patch/ITINIT.bin. Case-sensitive discovery glob omitted lowercase .bin;broader filename discovery and actual VFS precedence reveal the correct file. Source identity gate stopped before ordinary Workshop execution;not a game opcode failure.',
        correction='874test requires exact patch ITINIT745d2561... and English DRAWBUILDb1e121... bytes;both compared directly with immutable runtime files before this build. DRAWSTUDIOALFidentity already passes872/873. Test now emits safe actual/reference hashes on future identity failure.',sources=sources,
        limits='Failure872/873and oldvariants retained. No reference/input overwritten,execution bypassed or golden blindly updated. Source-driven helper contracts remain unchanged.'),f,indent=2)
for kind in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{kind}-Save873.py').read_text().replace('Save873','Save874').replace('BUILT873','BUILT874').replace('frozen873','frozen874')
    with (ROOT/f'Tools/Automation/{kind}-Save874.py').open('x',encoding='utf-8') as f:f.write(s)
with (OUT/'test-intent-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(reason='One corrected nine-stage batch after exactVFS/Readableidentity checks. Frozen productionWorkshop/source-derived furniture/page3row2UI changes from873unchanged;onlywrongreferencefixture corrected. Failed873ran no ordinary Workshopstage.',
        parent=dict(path='Tools/Artifacts/Save873/test-intent-A.json',sha256=sha(ROOT/'Tools/Artifacts/Save873/test-intent-A.json')),
        gates='Pureimages/caller/boundary then privateWorkshop/Field/Map/Town/normalHost/guard. ExactUnityandlivepixel/input/performance/manual gates remain. No newnativecollection/protectedcontent/globalinput/originalwrites.'),f,indent=2)
print('All actual looseVFS/Readable variants pinned;874corrected frozen batch prepared.')
