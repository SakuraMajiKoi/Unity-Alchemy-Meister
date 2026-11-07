"""Reuse ledger mechanics for both completed exact835 player cases;core834evidence is reused,not rerun."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Ledger-Save834.py').read_text();s=s[:s.index("root=OUT/'VerifiedA'")].replace('Save834','Save835').replace('CodexLoad834','CodexLoad835')
s=s.replace("RUN=ROOT/'Tools/Artifacts/Frontend576/CodexLoad835PlayerA'","RUN=None")
s+='''import re
for name in ('CodexLoad835InputPlayerA','CodexLoad835FailurePlayerA'):
    run=ROOT/'Tools/Artifacts/Frontend576'/name;result=read(run/'execution.json')
    assert result['status'] in ('PASS_ACTUAL_VERIFIED_REPLACEMENT_AND_UNITY_GAMEPLAY','PASS_REJECT_ROLLBACK_AND_RETAINED_FAILED_AUTHORITY') and result['ownedProcessRetired'] and not result['changedPins']
    log=(run/'Player.log').read_text(encoding='utf-8-sig');first=re.search(r'CANONICAL_RESTORE835_FIRST complete=(\\d+) milliseconds=([0-9.]+)',log);assert first
    samples=[dict(ms=float(m[1]),source=m[2],opcode=m[3],offset=int(m[4])) for m in re.finditer(r'CANONICAL_RESTORE835_COST milliseconds=([0-9.]+) source=(\\S+) opcode=([0-9A-F]+) byte=(\\d+) complete=True guarded=True',log)]
    assert samples
    record(name+' private precommit probe',int(first[1]),samples,max(x['ms'] for x in samples),'Actual guarded native first-frame candidate passes before replacement;GPU readback/Unity upload included. All >16.67ms exported;not wholegame/native/performance acceptance.',[run/'Player.log',run/'execution.json'])
    for relative,phase in [('frame-journal.tsv','oldTitle'),('Reference/restore834-frame-journal.tsv','restoredUpdate')]:
        p=run/relative;count=partial=0;samples=[];maximum=0
        with p.open(encoding='utf-8-sig',newline='') as f:
            for i,row in enumerate(csv.DictReader(f,delimiter='\\t'),1):
                try:
                    values=[float(row[k]) for k in ('intervalMs','updateMs','vmMs','presentMs')]
                    if row.get('frameGate') is None or not all(math.isfinite(x) for x in values):raise ValueError('partial')
                except (KeyError,ValueError,TypeError):partial+=1;continue
                count+=1;ms=max(values[:2]);maximum=max(maximum,ms)
                if ms>16.67:samples.append(dict(frame=i,ms=ms,source=row['name'],offset=row['offset'],label=row['stopLabel'],frameGate=row['frameGate'],values=values))
        record(name+' '+phase,count,samples,maximum,'Every complete measured journal row;oldTitle includes blocked loading/setup. Failurecase newconsumer is deliberately disabled and has zero activeframes. Not2s/native/wholegame performance acceptance.',[p,run/'execution.json'],partial)
(ROOT/'Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\\n');h['save'](ROOT,'Doc/WorkflowFailures.json',reg);runpy.run_path(str(ROOT/'Tools/Automation/Frame-Budget-Ledger.py'))['render']()
'''
ast.parse(s)
with (ROOT/'Tools/Automation/Ledger-Save835.py').open('x') as f:f.write(s)
print('Prepared835positive/negative/precommit/fullUpdateledgers;all available complete costs preserved.')
