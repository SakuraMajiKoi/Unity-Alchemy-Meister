"""Read-only field-use inventory across every accepted numeric function listing."""
from pathlib import Path
import hashlib,json,re,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();graph=json.loads((OUT/'restoration-graph-R.json').read_text());parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
hits=[];files=set()
for job in graph['sourceJobs']:
    p=ROOT/job['path'];assert sha(p)==job['sha256'];d=json.loads(p.read_text());assert d['status']=='PASS' and d['process']['active_processes_after']==0
    for f in d['acceptance']['functions']:
        p=p.parent/'exports'/('function-'+f['address']+'.txt')
        if not p.is_file():
            p=ROOT/job['path'];continue
        assert sha(p)==f['disassembly_sha256'];rows=parse(p.read_text());found=[]
        for index,(at,op,value) in enumerate(rows):
            if re.search(r'0x593(?:ac|b0|b4|b8)\b',value):found.append(dict(at=at,opcode=op,operand=value,nearby=[dict(at=a,opcode=o,operand=v) for a,o,v in rows[max(0,index-2):min(len(rows),index+3)]]))
        if found:hits.append(dict(entry=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=sha(p),uses=found))
        files.add(p.relative_to(ROOT).as_posix());p=ROOT/job['path']
result=dict(status='SCOPED_PINNED_FIELD_REFERENCE_INVENTORY',acceptedJobs=len(graph['sourceJobs']),listings=len(files),functions=hits,scope='All acceptedfunction-array listings only;raw/missing/indirect/alias/unexported references remainunassessed. Numeric operand textualmatches retain sourceinstruction/receiver context;not automatically sameVMowner,writeclassification or fullgraphclosure.')
with (OUT/'indexed-field-references-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps(dict(status=result['status'],acceptedJobs=result['acceptedJobs'],listings=result['listings'],functions=[dict(entry=h['entry'],uses=[dict(at=u['at'],opcode=u['opcode'],operand=u['operand']) for u in h['uses']]) for h in hits])))
