from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save739'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
incident=OUT/'publisher-command-quoting-failure.json'
create(incident,dict(error='PowerShell ParserError: You must provide a value expression following the plus operator.',cause='Nested quoting in inline Python publisher generation broke PowerShell parsing. Entire command was rejected before generator/progress/publication execution.',correction='Publisher written as a structured apply_patch file;no runtime/source/build/player changes or test rerun.',scope='Postsealing documentation/publication tooling only;component A remains byte-for-byte unchanged.'))
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save739 publisher command quoting',build=None,subsystem='workflow',classification='Tool invocation failure',normalized_signature='Inline Python publisher nested quoting rejected by PowerShell',raw_signature=incident.read_text(),evidence=dict(path=incident.relative_to(ROOT).as_posix(),sha256=sha(incident))),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
review=OUT/'ReviewB';review.mkdir();shutil.copyfile(ROOT/'Doc/NativeCallerSound739.md',review/'NativeCallerSound739.md')
create(review/'failures739.json',{k:v for k,v in r['entries'].items() if v['test'].startswith('Save739')})
a=OUT/'component-result-A.json';data=json.loads(a.read_text());assert all(sha(ROOT/e['path'])==e['sha256'] for e in data['evidence'])
data['scope']+=' Supplemental B retains a postseal publisher-command quoting failure;no new runtime test or native acceptance.'
data['evidence']=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (a,incident,review/'NativeCallerSound739.md',review/'failures739.json')]
b=OUT/'component-result-B.json';create(b,data)
p=ROOT/'Doc/ProjectProgress.metadata.json';meta=json.loads(p.read_text());meta['test_evidence'].append(dict(path=b.relative_to(ROOT).as_posix(),sha256=sha(b),category='Save739 publication-tooling supplement',scope=data['scope']+' '+data['limitations']));p.write_text(json.dumps(meta,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
print(json.dumps(dict(status='SEALED_SUPPLEMENT',path=b.relative_to(ROOT).as_posix(),sha256=sha(b))))
