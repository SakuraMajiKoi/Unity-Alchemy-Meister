"""Bound numeric frame diagnostics, inspect the actual gate, and exercise both representative routes independently."""
from pathlib import Path
import json,hashlib,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save826';OUT.mkdir(exist_ok=False)
for name in ('Build','Verify'):
    s=(ROOT/f'Tools/Automation/{name}-Save825.py').read_text().replace('Save825','Save826').replace('BUILT825','BUILT826').replace('frozen825','frozen826')
    if name=='Verify':
        s=s.replace('    stages=[]','    stages=[];failures=[]')
        old="        if p.returncode:raise RuntimeError(p.stdout.decode(errors='replace')+'\\n'+p.stderr.decode(errors='replace'))"
        assert old in s;s=s.replace(old,"        if p.returncode:failures.append(name+': '+p.stdout.decode(errors='replace')+'\\n'+p.stderr.decode(errors='replace'))")
        s=s.replace("    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)","    if failures:raise RuntimeError('\\n'.join(failures))\n    assert all(sha(ROOT/p['path'])==p['sha256'] for p in pins)")
    with (ROOT/f'Tools/Automation/{name}-Save826.py').open('x',encoding='utf-8') as f:f.write(s)
(OUT/'intent-A.json').write_text(json.dumps(dict(changes=['Probe numeric diagnostics bounded to first16/last64pass observations, reason counts, bounded fast-frame prefix and every >16.67ms frame; final gate/source21B metadata',
    'Run Map and Town independently even when one fails; preserve all errors and fail aggregate'],
    retained='825ran out of memory serializing an unbounded repeated poll trace; no claimed complete draw or runtime gate cause from that failed report',
    investigation='Reusing existing1256-instruction40FAA0/108-instruction428A70 exports and existing0AE handler; no new native collection. Observed gate, not guessed force-enable.',
    limits='No runtime changes, Title replacement or writers; real first-frame/ordinary gameplay/native/performance acceptance still pending'),indent=2)+'\n')
failure=OUT/'query-usage-failure-A.json'
failure.write_text(json.dumps(dict(status='FAIL_READ_ONLY_QUERY_USAGE',command='Find-NativeExports780.py --help',exit=1,
    raw='ValueError: One to eight exact numeric addresses required',cause='Utility does not implement --help; it accepts exact numeric addresses',
    correction='Read failure/source contract and ran once with0040faa0/00428a70; existing entries returned, no collection'),indent=2)+'\n')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
h['record_failure'](ROOT,dict(test='Save826 existing export lookup usage',build='working-source826',subsystem='workflow',classification='Read-only query argument failure',
    normalized_signature='Find-NativeExports780 accepts numeric addresses,not--help',raw_signature='ValueError: One to eight exact numeric addresses required',
    evidence=dict(path=failure.relative_to(ROOT).as_posix(),sha256=hashlib.sha256(failure.read_bytes()).hexdigest())),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('Prepared826 bounded numeric gate diagnostics; independent selected-case outcomes.')
