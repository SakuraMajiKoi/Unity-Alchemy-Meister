"""Bounded baseline725 ledger integrity/refusal checks, no game tools."""
from pathlib import Path
import copy
import json
import runpy

r = Path(__file__).resolve().parents[2]
api = runpy.run_path(str(r/'Tools/Automation/Update-SaveLoadChecklist.py'))
data = json.loads((r/'Doc/SaveLoadChecklist.json').read_text())
history = [json.loads(s) for s in (r/'Doc/SaveLoadChecklist.history.jsonl').read_text().splitlines()]
checks = 0
api['validate'](data, history)
checks += 1
cases = []


def rejects(name, change):
    global checks
    x = copy.deepcopy(data)
    x['document_version'] += 1
    change(x)
    try:
        api['validate'](x, history)
    except ValueError as error:
        cases.append(dict(case=name, result='EXPECTED_REFUSAL', diagnostic=str(error)))
        checks += 1
        return
    raise AssertionError(name+' accepted')


rejects('remove existing requirement', lambda x: x['requirements'].__setitem__(slice(None), [q for q in x['requirements'] if q['id'] != 'F06']))
rejects('erase discovery provenance', lambda x: next(q for q in x['requirements'] if q['id'] == 'A12').__setitem__('introduced_session', 'baseline724'))
rejects('erase revealing parent', lambda x: next(q for q in x['requirements'] if q['id'] == 'A12').__setitem__('revealed_by', []))
rejects('unsupported status', lambda x: x['requirements'][0].__setitem__('state', 'complete'))
rejects('DONE without evidence', lambda x: x['requirements'][0].__setitem__('evidence', []))
rejects('BLOCKED without dependency', lambda x: next(q for q in x['requirements'] if q['id'] == 'A10').__setitem__('blocking_dependencies', []))
rejects('invent dependency ID', lambda x: x['requirements'][0].__setitem__('revealed_by', ['absent']))
rejects('discard verification stages', lambda x: x['requirements'][0]['stages'].pop('gameplay'))
rejects('same version changed scope', lambda x: (x.__setitem__('document_version', data['document_version']), x['requirements'][0].__setitem__('requirement', 'different')))
count = api['counts'](data, history)
assert count['total'] == 104 and count['new'] == 3 and count['session_start_outstanding'] == 74
assert count['done'] + count['outstanding'] == 104
assert count['session_start_outstanding'] + count['new'] - count['newly_done'] == count['outstanding']
checks += 1
assert api['render'](data, history) == (r/'Doc/SaveLoadChecklist.md').read_bytes()
checks += 1
out = r/'Tools/Artifacts/Save725/checklist-contract-tests.json'
with out.open('x', encoding='utf-8') as stream:
    json.dump(dict(status='PASS', checks=checks, cases=cases, counts=count,
                   scope='Stable-ID/no-deletion/discovery provenance and independent count arithmetic; no native/gameplay acceptance.'), stream, indent=2)
    stream.write('\n')
print('PASS checklist preservation/count contracts: '+str(checks)+' checks.')
