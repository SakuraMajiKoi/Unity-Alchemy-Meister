"""Retain corrected dependency findings; do not reopen logical integer projection."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save769'
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=OUT/'reused-integer-constructor-contract-A.json'
sources=['Doc/NativeSaveAdmission711.md','Tools/Artifacts/Save711/native-integer-contract.json',
         'Ported Game/Assets/Scripts/Sys4NativeConstructorRandom.cs',
         'Tools/Artifacts/Save769/constructor-validation-producer-A.json',
         'Tools/Artifacts/Save769/native-runtime-owner-metadata-B.json',
         'Tools/Artifacts/Save769/indexed-field-references-A.json',
         'Tools/Artifacts/Save769/BranchesB/result.json']
create(p,dict(status='REUSED_SCOPED_CONTRACT_NOT_NEW_IMPLEMENTATION',sources=[dict(path=s,sha256=sha(ROOT/s)) for s in sources],
    verifiedFacts=['711logicalintegerprojectionalreadyproved:D(E(v))=vforallDWORDvaluesandkeys;do not encodecanonicalcells oradd RNGdraws.',
        'ExistingconstructorhelperPreparealreadycreatesnonzeropairedCRTrandomkey/ROL21encodedzero/eightpairedreseedvalues;not anew missingownerimplementation.',
        'PinnedconstructorlocalEBP-14links41418Bkeyto415646ECXand415701593AC;4052E0provesROL21producer;alias/calleewriters/unwindstillunestablished.',
        'FixedPEidentifiers576434KERNEL32.DLL/576420IsDebuggerPresent,notunknownscenecontent;APIisBOOL(void),notanextraVMargument.',
        '1135checks190cases/152visitedinstructionsaresynthetichookedbranchproof,notnativeWindows/CRT/DLLexecution.'],
    primaryApiSource='https://learn.microsoft.com/en-us/windows/win32/api/debugapi/nf-debugapi-isdebuggerpresent',
    limitations='R17module/lifetime/laterconsumers/nativecallercontractremainunfinished;no debuggerAPIinvocation/bypass,originalexecution,persistedkeyowner,extra RNGdraw,runtimechange,adoptionorgraphclosure.'))
# Record failed optional path reads; no guessed paths are retried.
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for label,rel in [('renderer','Tools/Automation/Render-SaveLoadChecklist.py'),('fallback-note','Doc/NativeSaveFallback761.md')]:
    assert not (ROOT/rel).exists()
    raw='Get-Content -LiteralPath '+rel+' -ErrorAction SilentlyContinue failed: guessed optional path does not exist;no content emitted. No unchanged retry. Discovered Update-SaveLoadChecklist.py is the actual renderer;find actual note filenames before reading.'
    q=OUT/('failed-optional-path-'+label+'.json');create(q,dict(raw=raw))
    h['record_failure'](ROOT,dict(test='Save769 optional '+label+' path read',build=None,subsystem='workflow',classification='Retained tooling failure',normalized_signature='Guessed optional documentation/tool path '+label,raw_signature=raw,evidence=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Retained711/constructorcontractreuse and1135scopedchecks;2optionalpathfailuresrecorded;no acceptancepromotion.')
