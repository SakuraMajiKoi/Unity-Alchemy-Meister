"""Retain an invalid import-presence assumption before corrected discovery."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755';p=OUT/'heap-import-assumption-failure.json'
source=ROOT/'Tools/Automation/Inspect-HeapProducer755.py';shutil.copyfile(source,OUT/'Inspect-HeapProducer755-before-import-fix.py')
raw='Inspect-HeapProducer755.pyfailedatassertion requiringHeapCreate/HeapDestroy/HeapAllocallpresent. Presenceofthefirsttwohadnotbeenestablished. Nativeimportdiscoverymustnotassumethem. Before-sourcepreserved;no nativejob/runtimeexecuted. Correctedto discoverexistingheap-relatedimports andrequireonlypreviouslyprovenHeapAlloc.'
with p.open('x',encoding='utf-8') as f:json.dump(dict(raw=raw),f,indent=2);f.write('\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));r=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save755 heap import preflight',build='755tooling',subsystem='native metadata discovery',classification='Invalid unverified import-presence assumption',normalized_signature='Fixed heap discovery assumed unverified imports existed',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),r);h['save'](ROOT,'Doc/WorkflowFailures.json',r)
print('Recordedimportassumptionfailure;before-sourcepreserved;no unchangedretry.')
