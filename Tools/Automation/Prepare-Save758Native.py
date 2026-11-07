"""Batch persistence-family entry roots before further leaf implementation."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save758'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
catalog=ROOT/'Doc/Game Systems/OpcodeInventory.json';ops={x['opcode']:x for x in json.loads(catalog.read_text())['rows']}
targets=['00428900','00428a70','00428c50','00428d30','00428e80','00428fb0','00418360','00416f10']
assert [ops[x]['native_handler'][2:].lower() for x in (0x1a0,0x1a1,0x1ab,0x1ac,0x1ae,0x1af,0xae)]==targets[:6]+[targets[7]]
source=ROOT/'Tools/Artifacts/Save758/restoration-graph-B.json';d=json.loads(source.read_text());assert any(x['address']=='00418360' for x in d['roots'])
array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for n in ('launcher_save756a.py','NativeSave756A.java','test_save756a.py'):
    s=(HERE/n).read_text().replace('756a','758a').replace('756A','758A').replace('0x409990L',array).replace('fixed string-growth direct callee','fixed persistence-family and callback-return roots')
    with (HERE/n.replace('756a','758a').replace('756A','758A')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save756a.json').read_text());profile['operation']='native-save758a';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save758a.py','owned_job.py','NativeSave758A.java')}
with (HERE/'profile_save758a.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
with (OUT/'native-operation-review-A.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,delta='Reviewed756A names/targetarray/scope only;batch8rootfunctions knownfromopcodecatalog and retainedreturn-dispatchspecification. Samefreshproject/source/input/install/research/quarantine/resource/process/numeric limits.20safetychecksrequired;no arbitrarytarget/input/nativeexecution.',sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (catalog,source)],pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save758a.py','NativeSave758A.java','test_save758a.py','profile_save758a.json','owned_job.py')]),f,indent=2);f.write('\n')
with (HERE/'Save758.md').open('x',encoding='utf-8') as f:f.write('# Persistence graph investigation758\n\nEightfixedrootfunctions428900/428A70/428C50/428D30/428E80/428FB0/418360/416F10 derivefromopcodecatalog/retainedreturn-dispatchgraph. Reviewed756A fixednames/targetarray/scope delta retainsallfreshproject/pin/resource/process/numeric/quarantine gates;20safetychecks beforefreshjob. No arbitrarytargets/nativeexecution/semanticacceptance. Source/provenancepins:Tools/Artifacts/Save758/native-operation-review-A.json. No GameSystemsmetadata edits whilelive.\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;s=s.replace(mark,mark+'\nFixed **`native-save758a`** batched persistence-root investigation is allowlisted under [Save758](Save758.md). Eightfixedcatalog/return-dispatchroots;reviewed756A name/target/scope delta retainsallgates/20safetychecks. No arbitrarytargets/nativeexecution/semanticgrant.\n',1);p.write_text(s,encoding='utf-8')
print('Prepared758A eight persistence roots;existing757A runtimeunchanged.')
