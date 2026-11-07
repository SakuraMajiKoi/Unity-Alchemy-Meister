"""Second fixed batch: writer/data-only/path/error/reset/surface ownership roots."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';OUT=ROOT/'Tools/Artifacts/Save758'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
catalog=ROOT/'Doc/Game Systems/OpcodeInventory.json';ops={x['opcode']:x for x in json.loads(catalog.read_text())['rows']};assert ops[0x19e]['native_handler']=='0x00428610' and ops[0x19f]['native_handler']=='0x004287a0'
targets=['00428610','004287a0','0040d1e0','0040b680','0047b6b0','0048a200','004034e0','00435b80'];array=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for n in ('launcher_save756a.py','NativeSave756A.java','test_save756a.py'):
    s=(HERE/n).read_text().replace('756a','758b').replace('756A','758B').replace('0x409990L',array).replace('fixed string-growth direct callee','fixed persistence writer and ownership roots')
    with (HERE/n.replace('756a','758b').replace('756A','758B')).open('x',encoding='utf-8') as f:f.write(s)
profile=json.loads((HERE/'profile_save756a.json').read_text());profile['operation']='native-save758b';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save758b.py','owned_job.py','NativeSave758B.java')}
with (HERE/'profile_save758b.json').open('x',encoding='utf-8') as f:json.dump(profile,f,indent=2);f.write('\n')
sources=[catalog,ROOT/'Doc/SaveFormat.md',OUT/'restoration-graph-B.json',ROOT/'Tools/Artifacts/Save741/official-abi-observations.json']
with (OUT/'native-operation-review-B.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,delta='Reviewed756A fixednames/targetarray/scope only.19E/19Fcatalog;40D1E0retainednativeSaveFormatwriter;40B680directroot758Acalls;47B6B0/48A200/4034E0root40FAA0directcalls;435B80retained741surface-interfaceproducer. Allfreshproject/resource/process/numeric/quarantine/pinlimitsretained;20safetychecksrequired. No arbitrarytargets/nativeexecution/semanticgrant.',sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources]),f,indent=2);f.write('\n')
with (HERE/'Save758.md').open('a',encoding='utf-8') as f:f.write('\n758B exactly428610/4287A0/40D1E0/40B680/47B6B0/48A200/4034E0/435B80:catalog19E/19F,retainednativewriter/path/directcallee/reset/surfaceinterfaceproducer. Reviewed756A fixednames/targets/scope delta;allgates/20safetychecksunchanged. No semanticgrant/nativeexecution.\n')
p=HERE/'OperatingMode.md';s=p.read_text();s=s.replace('Safe static/synthetic checks:\n','Safe static/synthetic checks:\n\nFixed **`native-save758b`** persistence-writer/ownership-root batch under [Save758](Save758.md) admits eightfixedcatalog/directcall/retainedspecification targets;reviewed756A fixeddelta retainsallgates/20safetychecks. No arbitrarytargets/nativeexecution/semanticgrant.\n',1);p.write_text(s,encoding='utf-8');print('Prepared758B eight fixed writer/ownership roots;no runtimechange.')
