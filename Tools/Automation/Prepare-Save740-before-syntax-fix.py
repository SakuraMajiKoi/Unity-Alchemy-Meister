"""Derive a reviewed fixed native dependency operation; never launch a child."""
from pathlib import Path
import json, hashlib

ROOT = Path(__file__).resolve().parents[2]
HERE = ROOT / 'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
OUT = ROOT / 'Tools/Artifacts/Save740'
OUT.mkdir(exist_ok=False)

def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p, value):
    with p.open('x', encoding='utf-8') as f:
        json.dump(value, f, indent=2); f.write('\n')

p = ROOT / 'Doc/SaveLoadChecklist.json'
d = json.loads(p.read_text()); assert d['document_version'] == 31
create(OUT / 'checklist-before.json', d)
d.update(document_version=32, session='20261026-740', session_status='Native load image-helper effect closure in progress; 78 inherited outstanding requirements; no gate changed.')
p.write_text(json.dumps(d, indent=2) + '\n', encoding='utf-8')

old_targets = '0x457b30L,0x476650L,0x40b030L,0x559e00L,0x557ce0L'
new_targets = '0x403650L,0x4036d0L,0x403950L,0x435e90L'
for name in ('launcher_save738a.py', 'NativeSave738A.java', 'test_save738a.py'):
    text = (HERE / name).read_text()
    assert old_targets in text or name.startswith('launcher')
    text = text.replace('738a', '740a').replace('738A', '740A').replace(old_targets, new_targets)
    text = text.replace('fixed five native read-history/resource/string/arithmetic dependencies', 'fixed four native image-file/transfer dependencies')
    dest = HERE / name.replace('738a', '740a').replace('738A', '740A')
    with dest.open('x', encoding='utf-8') as f: f.write(text)
profile = json.loads((HERE / 'profile_save738a.json').read_text())
profile['operation'] = 'native-save740a'
profile['source_sha256'] = {n: sha(HERE/n) for n in ('launcher_save740a.py', 'owned_job.py', 'NativeSave740A.java')}
create(HERE / 'profile_save740a.json', profile)
source = 'Doc/Game Systems/ToolingIsolation/Attempts/933efaa197bc448a9b8c5833dbdcd55b/exports/function-00437cf0.txt'
create(OUT / 'native-operation-review-A.json', dict(
    status='PRIMARY_REVIEWED_FIXED_DELTA_BEFORE_EXECUTION',
    targets={'00403650':'437D98: fresh allocated image-file helper constructor',
             '004036d0':'437DC4: image-file header read, same private helper receiver',
             '00403950':'437DD2/437E3A: helper error retrieval',
             '00435e90':'4382A2: image transfer after allocation, renderer receiver'},
    source=dict(path=source, sha256=sha(ROOT/source)),
    delta='Only operation/export/class names and fixed target set differ from fully reviewed738A template. Four targets fixed at source; no CLI addresses. Unchanged8192byte bodies/4096instructions, two30second decompiles, numeric-only exports/C hashes, fresh UUID project, unchanged installed/input/owned-job/baseline pins and resource/quarantine gates. No original execution. Safety tests precede live run.',
    sources=[dict(path=(HERE/n).relative_to(ROOT).as_posix(), sha256=sha(HERE/n)) for n in ('launcher_save740a.py','NativeSave740A.java','test_save740a.py','profile_save740a.json','owned_job.py')],
    scope='Narrow A16/X04/R02 helper closure; collection is not native noninterference or B7 acceptance.',
    delegation='Primary owns cross-subsystem receiver/effect audit. No delegated session.')))
print('Prepared740 fixed operation and checklist baseline; no native execution.')
