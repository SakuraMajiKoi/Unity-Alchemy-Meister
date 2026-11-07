"""One controlled Map repeat on frozen899, using its existing numeric slow hook.

Only the command gains an opt-in measurement flag.  Reuse the pinned complete
873 production-input/outcome/retirement verifier; never alter its artifact data.
The earlier normal hard-budget failure remains open regardless of this result.
"""
from pathlib import Path
import hashlib
import json
import runpy
import sys

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Tools/Artifacts/Save900/MapTraceA'
BASE = ROOT / 'Tools/Automation/Test-TitleRestore873.py'
PIN = '82cec13eaa714629900554f5f4930f295ba5334e3c112922afa0ee32f7e868e9'
assert hashlib.sha256(BASE.read_bytes()).hexdigest() == PIN
assert not (ROOT / 'Tools/Artifacts/Frontend576/CodexLoad899MapPlayerB').exists()
OUT.mkdir(parents=True, exist_ok=False)
intent = dict(
    status='PLANNED_SINGLE_CONTROLLED_DIAGNOSTIC_REPEAT',
    binary='Tools/Artifacts/Frontend576/CodexLoad899A',
    previousFailure='Tools/Artifacts/Save899/UnityBudgetB/occurrence-010-CodexLoad899MapPlayerA_restored_journal-hard_gate.json',
    changedComponents=['Test command only: existing --canonical-slow-instructions 2 measurement hook'],
    frozenComponents='All C# sources, binary, original snapshots, production admission and 873 assertions unchanged.',
    reachability='Same genuine SAVE02 Title selection and Map to Town input as 899MapPlayerA; reaches ENTERMAP 0x6E0.',
    reason='Previous journal has VM33.297ms/present6.475ms at ENTERMAP0x6E0, zeroGC, but no opcode cost attribution. Prior875 same25252instruction stop VM7.82ms. One prior unchanged failure; no third unchanged run permitted.',
    reuse='Five functional899 runs, plainFieldB and full17stage headless proof retained; no unrelated expensive tests rerun.',
    criteria='Retain all numeric slow-opcode records and every slow complete frame. Verify same pins, functional input/outcome and all owner retirement. A passing repeat neither erases nor establishes the cause/resolution of MapPlayerA hard failure.',
    limitations='Hook times non-kernel instruction bodies only, excludes20C; no kernel/manager/per-service attribution and observer overhead possible. No user presentation, protected content, native process, global input or desktop capture.',
    verifier=dict(path=BASE.relative_to(ROOT).as_posix(), sha256=PIN))
with (OUT / 'intent.json').open('x', encoding='utf-8') as stream:
    json.dump(intent, stream, indent=2)
    stream.write('\n')

# Register the retained query-only mistakes together; no runtime/test mutation
# or original-data access occurred during those failed inspections.
hygiene = runpy.run_path(str(ROOT / 'Tools/Automation/Workflow-Hygiene.py'))
registry = hygiene['load'](ROOT, 'Doc/WorkflowFailures.json')
mistakes = [
    ('python-query-quoting', "SyntaxError: '[' was never closed", 'Complex inline Python metadata inspection was misquoted by PowerShell; corrected with simple selected-field inspection.'),
    ('font-path-guess', 'Missing Sys4CanonicalFontSelection838.cs', 'A guessed suffix failed; rg discovered actual Sys4CanonicalFontSelection.cs. No source change.'),
    ('occurrence-path-guess', 'Missing occurrence-004-CodexLoad899MapPlayerA_restored_journal-hard-frame-budget.json', 'A guessed numeric occurrence name was absent. rg discovered occurrence-010-CodexLoad899MapPlayerA_restored_journal-hard_gate.json; actual full evidence then read.')]
for key, raw, correction in mistakes:
    path = OUT / (key + '.json')
    with path.open('x', encoding='utf-8') as stream:
        json.dump(dict(status='RETAINED_QUERY_FAILURE', rawDiagnostic=raw, correction=correction,
                       scope='Read-only inspection; no player run, source or native data mutation.'), stream, indent=2)
    hygiene['record_failure'](ROOT, dict(test='899 continuation query ' + key, build='tool-only',
        subsystem='workflow', classification='Read-only query correction', normalized_signature=raw,
        raw_signature=raw + '\n' + correction,
        evidence=dict(path=path.relative_to(ROOT).as_posix(), sha256=hashlib.sha256(path.read_bytes()).hexdigest())), registry)
hygiene['save'](ROOT, 'Doc/WorkflowFailures.json', registry)

source = BASE.read_text(encoding='utf-8-sig')
needle = "assert '--canonical-user-room-presentation700' not in cmd"
assert source.count(needle) == 1
source = source.replace(needle, "cmd+=['--canonical-slow-instructions','2']\n" + needle)
with (OUT / 'derived-verifier.py').open('x', encoding='utf-8') as stream:
    stream.write(source)
sys.argv = [str(BASE), 'CodexLoad899A', 'CodexLoad899MapPlayerB', 'map']
exec(compile(source, str(OUT / 'derived-verifier.py'), 'exec'),
     {'__name__': '__main__', '__file__': str(BASE)})
