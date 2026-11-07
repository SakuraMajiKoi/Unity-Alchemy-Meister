"""Preserved native-dependency operation derivation; no native process runs."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save738';OUT.mkdir(exist_ok=False)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,value):
    with p.open('x',encoding='utf-8') as f:json.dump(value,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==27
create(OUT/'checklist-before.json',d);d.update(document_version=28,session='20261026-738',session_status='Bounded native caller-preservation dependency review; existing requirements and gates retained.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
targets='0x457b30L,0x476650L,0x40b030L,0x559e00L,0x557ce0L'
for name in ('launcher_save730a.py','NativeSave730A.java','test_save730a.py'):
    old=(HERE/name).read_text();new=old.replace('730a','738a').replace('730A','738A')
    new=new.replace('0x44e510L,0x44db20L,0x409120L,0x437cf0L',targets)
    if name=='launcher_save730a.py':new=new.replace('fixed four native archive/catalog/node/release dependencies','fixed five native read-history/resource/string/arithmetic dependencies')
    destination=HERE/name.replace('730a','738a').replace('730A','738A')
    with destination.open('x',encoding='utf-8') as f:f.write(new)
profile=json.loads((HERE/'profile_save730a.json').read_text());profile['operation']='native-save738a'
profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save738a.py','owned_job.py','NativeSave738A.java')}
create(HERE/'profile_save738a.json',profile)
inputs=['Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt','Tools/Artifacts/OpcodeBatch/Transition025Region/function-004034e0.txt','Tools/Artifacts/CombatC3Animated/NativeAdv502Context/function-0040e380.txt','Doc/Game Systems/ToolingIsolation/Attempts/c5f0ca02516f42d2a45fdfe68e5947d2/exports/function-00478590.txt']
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_SOURCE_REVIEWED_BEFORE_EXECUTION',targets=['00457b30','00476650','0040b030','00559e00','00557ce0'],provenance=['40FAA0@40FC5A receiverengine14938','4034E0@4034E7 tailjump','40E380@40E617 string-element release','478590@4785C4/4785DE arithmetic helper','478590@4785D5 arithmetic helper'],deltas='Exact730Atemplate clone, fixed five targets/names/export/profile; unchanged8192byte function-body/4096instruction caps, two30second decompiles, exclusive numeric exports/C hashes only, no pass-through or original execution. Source/profile/installed inventory rechecked by launcher; synthetic tests required before live run.',scope='Collection acceptance only, not native audio preservation/semantic closure. MCP cannot supply these unlisted functions; no catalog refresh requested.',delegation='Primary owns cross-subsystem native receiver/lifetime reasoning and review. No delegated session; no model fallback or full-history inheritance.',inputs=[dict(path=n,sha256=sha(ROOT/n)) for n in inputs],sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in [HERE/'launcher_save738a.py',HERE/'NativeSave738A.java',HERE/'test_save738a.py',HERE/'profile_save738a.json',HERE/'owned_job.py']]))
print('Prepared exclusive738operation/checklist baseline; no native execution.')
