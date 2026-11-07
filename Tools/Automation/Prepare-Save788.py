"""Prepare the788 frozen build tools, metadata and retained lookup failures."""
from pathlib import Path
import hashlib,json,runpy,uuid
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save788'
for name in ('Build','Verify'):
    old=ROOT/f'Tools/Automation/{name}-Save787.py'
    new=ROOT/f'Tools/Automation/{name}-Save788.py'
    text=old.read_text().replace('787','788')
    if name=='Verify':
        text=text.replace("('source788','--restore-source788'),('preparation733','--native-load-preparation733')","('session788','--restore-session788'),('source787','--restore-source787'),('boundary737','--native-load-boundary737')")
        text=text.replace('PASS_SCOPED_RESTORATION_CONTROL','PASS_PARTIAL_CANONICAL_RESTORE')
    else:
        text=text.replace('authored callback return only at reached2/empty stack; immutable pinned source closure; saved SYSTEM4 entry and owned raw WinMM Data completion; preparation regressions.','Partial canonical restore graph/input snapshot/layout initialization with genuine selected Map Mode save; canonical constructor and music caller witnesses are synthetic. Same VM/registry/device/input/ADV/recorded Sound/rawclock; no full L1/L2 or adoption. Affected callback, boundary capture and guard regressions.')
    with new.open('x',encoding='utf-8') as f:f.write(text)
for p in (ROOT/'Ported Game/Assets/Scripts').glob('*788.cs'):
    meta=p.with_suffix('.cs.meta')
    if not meta.exists():meta.write_text('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
raw='During788 recovery: attempted nonexistent NativeCallbackReturn787Tests.cs, Sys4Vm.SceneControl.cs, Sys4Vm.NativeSaveInitialization720.cs and Sys4Vm.NativeSaveCallback717.cs; PowerShell rg literal wildcard path Sys4Vm.NativeAdv*.cs/Doc/NativeAdvText* caused OS123. Subsequent rg file discovery found RestoreMusic784Tests.cs, Sys4Vm.cs, Sys4Vm.NativeSaveConfiguration720.cs and native ADV layout source. No reference writes or tests occurred; use discovered paths and rg -g, not guessed names. Silent optional Get-Content guesses also removed from workflow.'
p=OUT/'lookup-failures-A.json'
with p.open('x') as f:json.dump(dict(status='RETAINED_WORKFLOW_FAILURE',raw=raw),f,indent=2)
h['record_failure'](ROOT,dict(test='Save788 recovery path discovery',build='none',subsystem='native-save-load',classification='Workflow lookup failure',normalized_signature='788-guessed-paths-and-shell-globs',raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared788 build/verification, runtime metadata and retained lookup failures.')

