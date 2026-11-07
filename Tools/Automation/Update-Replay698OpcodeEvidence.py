from pathlib import Path
import json,hashlib,runpy
r=Path.cwd();a=r/'Tools/Artifacts/Room698';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=r/'Doc/Game Systems/Opcodes/OpcodePartialEvidence.json';d=json.loads(p.read_text(encoding='utf-8'));assert not any(e['opcode']==33 for e in d['entries'])
before=a/'opcode-partial-catalog.before.json';assert not before.exists();before.write_bytes(p.read_bytes())
paths=['Doc/Game Systems/Opcodes/NativeReveal698.md','Tools/Artifacts/Room698/native21-correction.json','Tools/Artifacts/Room698/RevealD/native-reveal.json','Tools/Artifacts/Frontend576/CodexReplay698PlayerEntryD/execution.json']
d['entries'].append(dict(opcode=33,status='partial',description='Context progress5; renderer mode0 black-to-source reveal. Scoped canonical D3D success path; full handler/native parity pending.',reference='Opcodes/NativeReveal698.md',native_handler='0x0041aa70',evidence=[dict(path=p,sha256=sha(r/p),scope='698 scoped native mode0/partial source and test evidence; not V/I/full native acceptance.') for p in paths]));p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
h=runpy.run_path(str(r/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](r,'Doc/WorkflowFailures.json');p=r/'Doc/Game Systems/Opcodes/replay698-index/failure.txt';raw=p.read_text(encoding='utf-8')
h['record_failure'](r,dict(test='Room698-opcode-index-isolated-dependency',subsystem='Room698',build=None,classification='observed-failure',normalized_signature='Historical full opcode index generator imports capstone, unavailable under Python -I -S; no index outputs changed.',raw_signature=raw,evidence=dict(path=p.relative_to(r).as_posix(),sha256=sha(p))),registry);h['save'](r,'Doc/WorkflowFailures.json',registry)
print('PASS added partial-only0x21 catalog entry; retained failed legacy generator and restored its source exactly')
