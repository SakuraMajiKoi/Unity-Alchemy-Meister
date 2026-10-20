"""Append the 661A-C FIELD controls diagnostic failures to Doc/WorkflowFailures.json.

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
 ('ClaudeControls661A', 'ClaudeFieldDevelopment661A', 'diagnostic driver defect',
  'controls driver required a nonempty quit entry21 rectangle that FIELD authored-disables on the first map',
  'InvalidOperationException: PartyEntry623: FIELD rectangle must be nonempty: 21',
  'FIELD controls diagnostic driver', 'resolved',
  'FIELD 0x10318/0x103F0 write L[FF8] (entry21 left)=2000 when G[4A6D][378B]==0&&G[14C4E4][378B]==0&&G[537F8]==0 or G[428E]==-1&&59<=G[428F]<=61; 661B asserts the authored disable.'),
 ('ClaudeControls661B', 'ClaudeFieldDevelopment661B', 'diagnostic driver contract',
  'turn advance enters authored turn event SC2500 message waits; driver awaited FIELD without advancing dialogue',
  'InvalidOperationException: Controls661: bounded diagnostic pass budget (script=11684 offset=2A0C native-message-wait-pending)',
  'FIELD controls diagnostic driver', 'resolved',
  'SC2500 (11684) turn-2 event shows dialogue; 661C applies the established development reveal/message clicks during the turn step.'),
 ('ClaudeControls661C', 'ClaudeFieldDevelopment661C', 'diagnostic driver contract',
  'turn event tutorial offer BUNKI53 choice waited for input',
  'FAIL_TIMEOUT at menu=Controls/turn/AwaitField script=53 offset=CC8 native-short-sleep-completed',
  'FIELD controls diagnostic driver', 'resolved',
  'SC2500 0x30D8 calls BUNKI with rows Please teach me./No, that is okay.; 661D declines through the CanonicalFieldBattleRoute BUNKI hit contract and returns controllable FIELD at turn 2.'),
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
        resolution=resolution, subsystem=subsystem, test='661 Party+Mission+Info+controls Unity diagnostic (' + run + ')')
    data['occurrence_owners'][occ_id] = entry_id
    added.append((run, entry_id))
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
for a in added: print(*a)
