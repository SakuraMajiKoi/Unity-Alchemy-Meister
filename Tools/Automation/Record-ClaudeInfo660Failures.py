"""Append the 660A/660C Info diagnostic failures to Doc/WorkflowFailures.json.

Existing entries are never modified. Evidence logs are pinned by SHA-256; causes are
recorded only where the authored bytes and the following run prove them.
"""
from pathlib import Path
import hashlib, json, secrets

r = Path.cwd()
reg = r / 'Doc/WorkflowFailures.json'
data = json.loads(reg.read_text(encoding='utf-8'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def build(name): return json.loads((r / 'Tools/Artifacts/Frontend576' / name / 'execution.json').read_text(encoding='utf-8'))['executableSha256'] + '/' + json.loads((r / 'Tools/Artifacts/Frontend576' / name / 'execution.json').read_text(encoding='utf-8'))['assemblySha256']
rows = [
 ('ClaudeInfo660A', 'ClaudeFieldDevelopment660A', 'diagnostic oracle defect',
  'Info page frames captured on the previous page publication (run status PASS, captures stale)',
  'info-page-1..7 show the previous page with the next tab hovered',
  'Info diagnostic driver', 'resolved',
  'The leaving page publishes once more (0x20C in its callback) on the tab release; the observer accepted any page publication. 660B accepts only the awaited page own 0x20C; frames verified.'),
 ('ClaudeInfo660C', 'ClaudeFieldDevelopment660C', 'missing prepared resource dependency',
  'INFO6 skill-type draw-string through a pointer into a same-script local-string bank was unplanned',
  'Terminal InvalidOperand script=17661 opcode=204 offset=3678 label=Native selected font/source/text producer remains unprepared',
  'canonical direct text planner', 'resolved',
  'INFO6 0x365C binds ptr=local-string[1][G[3A1C80+skill]] then 0x204 at 0x3678; the planner followed only type-5 global banks. 660D follows same-script local-string banks; directInfoUnresolved 0 except INFO2 38 (quest banks, unreached at first map); 660E passes all eight row selections.'),
]
added = []
for run, b, cls, norm, raw, subsystem, resolution, cause in rows:
    log = r / 'Tools/Artifacts/Frontend576' / run / 'Player.log'
    entry_id, occ_id = secrets.token_hex(12), secrets.token_hex(12)
    assert entry_id not in data['entries'] and occ_id not in data['occurrence_owners']
    bid = build(b)
    data['entries'][entry_id] = dict(build=bid, candidate_family=None, cause=cause, classification=cls, normalized_signature=norm,
        occurrences={occ_id: dict(evidence=dict(path=log.relative_to(r).as_posix(), sha256=sha(log)), measurements={}, raw_signature=raw,
                                  recorded_build=bid, supporting_manifests=[])},
        resolution=resolution, subsystem=subsystem, test='660 Party+Mission+Info Unity diagnostic (' + run + ')')
    data['occurrence_owners'][occ_id] = entry_id
    added.append((run, entry_id))
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
for a in added: print(*a)
