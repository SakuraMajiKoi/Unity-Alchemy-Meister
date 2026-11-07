"""Retain a provenance-only correction without rewriting sealed evidence."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save853'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(name,d):
    with (OUT/name).open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
checks=read(OUT/'user-launcher-check-B.json');assert checks['status']=='PASS_BOTH_CHECK_ONLY_NO_PLAYER_LAUNCHED' and all(x['exit']==0 for x in checks['checks'])
create('launcher-attestation-correction-A.json',dict(
    error='The primary manual attestation user-launcher-check-A.json reversed the Map/Town internal tool-output chunk labels. Its command/stdout/exit pairs were correct;gameplay/build/launcher identities were unaffected.',
    correction='Both check-only wrappers repeated solely to resolve provenance;actual exec_command results captured directly into user-launcher-check-B.json. No user player or game test repeated. A remains retained;component-result-B supersedes its publication evidence.',
    evidence=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in [OUT/'user-launcher-check-A.json',OUT/'user-launcher-check-B.json',OUT/'component-result-A.json']]))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');p=OUT/'launcher-attestation-correction-A.json'
h['record_failure'](ROOT,dict(test='Save853publication provenance',build='CodexLoad853A unchanged',subsystem='workflow',classification='Manual tool-chunk attribution reversed;structured fresh check-only capture corrects',normalized_signature='Launcher attestation reversed Map/Town chunk labels',raw_signature=p.read_text(),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
failures=[]
for ident,entry in reg['entries'].items():
    for occurrence in entry['occurrences'].values():
        e=occurrence['evidence']
        if e['path'].startswith('Tools/Artifacts/Save853/'):
            failures.append(dict(registryId=ident,classification=entry['classification'],signature=entry['normalized_signature'],evidence=e))
create('publication-failure-inventory-B.json',dict(scope='Supplement to retained-failure-inventory-A;includes subsequent853publication provenance correction. Original failure inventory and every occurrence remain retained.',occurrences=failures))
d=read(OUT/'component-result-A.json')
d['supersedes']='Tools/Artifacts/Save853/component-result-A.json'
d['publicationCorrection']='Only launcher tool-output provenance was corrected;all runtime/build/native/Unity/performance/checklist claims and their gates are unchanged. No user player launched.'
d['evidence']=[x for x in d['evidence'] if x['path']!='Tools/Artifacts/Save853/user-launcher-check-A.json']
for p in [OUT/'user-launcher-check-B.json',OUT/'launcher-attestation-correction-A.json',OUT/'publication-failure-inventory-B.json']:
    d['evidence'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
create('component-result-B.json',d)
meta=read(ROOT/'Doc/ProjectProgress.metadata.json')
for row in meta['boundaries']+meta['test_evidence']:
    field='manifest' if 'manifest' in row else 'path'
    if row.get(field)=='Tools/Artifacts/Save853/component-result-A.json':
        row[field]='Tools/Artifacts/Save853/component-result-B.json';row['sha256']=sha(OUT/'component-result-B.json')
(ROOT/'Doc/ProjectProgress.metadata.json').write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n')
print('Retained853attestation metadata error;structured checks/componentB supersede publication evidence only. Runtime/checklist/gates unchanged.')
