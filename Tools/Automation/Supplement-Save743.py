"""Retain post-seal publication failure without overwriting sealed evidence."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save743'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=OUT/'publisher-encoding-failure.txt'
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save743 publisher encoding',build=None,subsystem='workflow',classification='Retained post-seal publication failure',normalized_signature='cp932 default decoding UTF8 ResearchIndex',raw_signature=p.read_text(encoding='utf-8'),evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
a=OUT/'component-result-A.json';d=json.loads(a.read_text(encoding='utf-8'))
assert all(sha(ROOT/r['path'])==r['sha256'] for r in d['evidence'])
refs=[a,p,OUT/'Publish-Save743.pre-fix.py',ROOT/'Tools/Automation/Publish-Save743.py',ROOT/'Tools/Automation/Supplement-Save743.py',ROOT/'Doc/WorkflowFailures.json']
supp=dict(status='SCOPED_PUBLICATION_SUPPLEMENT',scope='743Acomponent/native evidence retained unchanged. Fourth failure:publisher default cp932decode rejected UTF8index after Plan update. Corrected explicit encoding/idempotent Plan resume;no runtime effect or unchanged failed retry. See exchange receipts for publication outcome.',limitations=d['limitations']+' Three pre-seal failures plus one post-seal publication failure;A historical snapshot remains unchanged.',metrics=d['metrics'],evidence=[dict(path=r.relative_to(ROOT).as_posix(),sha256=sha(r)) for r in refs])
b=OUT/'component-result-B.json'
with b.open('x',encoding='utf-8') as f:json.dump(supp,f,indent=2);f.write('\n')
meta=ROOT/'Doc/ProjectProgress.metadata.json';m=json.loads(meta.read_text(encoding='utf-8'))
m['test_evidence'].append(dict(path=b.relative_to(ROOT).as_posix(),sha256=sha(b),category='Save743 post-seal publication failure',scope=supp['scope']));meta.write_text(json.dumps(m,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
print('Retained fourth743failure in supplementalB;sealedA unchanged.')
