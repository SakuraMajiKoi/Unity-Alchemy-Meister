"""Start the successful-load audit, retaining post-773 workflow failures."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save774';OUT.mkdir(exist_ok=False)
for name in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):(OUT/('before-'+name)).write_bytes((ROOT/'Doc'/name).read_bytes())
failures=[('premature-progress-publication','Progress generator was launched before the returned Seal-Save773 exec handle was consumed. Both processes exited0 but the subsequent checker reported out of date. Retain this sequencing error;consume both handles,then regenerate and check sequentially. No native/build/runtime evidence affected.'),
 ('stale-progress-check','Progress report out of date;Update-ProjectProgress.py --check exited1 after the premature concurrent publication. No repeat of unchanged failed checker;regenerate after all metadata writers finish.'),
 ('guessed-audio-path',"Get-Content: Cannot find path 'Ported Game/Assets/Scripts/Sys4Vm.NativeSaveAudio730.cs' because it does not exist. Actual discovered partial:Sys4Vm.NativeLoadObservedAudio750.cs. Exit1;not retried."),
 ('guessed-native-doc-paths',"Get-Content: Cannot find path 'Doc/NativeLoadAllocators754.md' because it does not exist.\nGet-Content: Cannot find path 'Doc/NativeLoadRuntime755.md' because it does not exist. Actual discovered retained documents:Save754/ReviewA/NativeLoadAllocation754.md and Save755/ReviewA/NativeThreadHeap755.md. Exit1;not retried.")]
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in failures:
    p=OUT/(name+'-A.json');p.write_text(json.dumps(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw,unchangedRetries=0),indent=2)+'\n',encoding='utf-8')
    h['record_failure'](ROOT,dict(test='Save774 '+name,build='none',subsystem='workflow',classification='Publication sequencing or guessed-path failure',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('774baseline retained;post773 lookup/report sequencing failures registered;no native/runtime test affected.')
