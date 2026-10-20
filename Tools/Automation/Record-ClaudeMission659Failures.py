"""Append the 659A/659B Mission diagnostic driver failures to Doc/WorkflowFailures.json.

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
 ('ClaudeMission659A', 'ClaudeFieldDevelopment659A', 'diagnostic driver defect',
  'Mission driver AIM publication contract used byte 0x424 (ret) instead of 0x420 (0x20C)',
  'InvalidOperationException: Mission659: AIM callback publication contract',
  'Mission diagnostic driver', 'resolved',
  'AIM 1dfb864d word 0xF9 = byte 0x3C+0x3E4 = 0x420 is 0x20C; 0x424 is ret. Contracts moved to ValidateSource, covered by headless --mission659 (21 checks); 659C passes.'),
 ('ClaudeMission659B', 'ClaudeFieldDevelopment659B', 'diagnostic driver defect',
  'Mission round1 click waited for a FIELD 0x12E hit-test that an unmoved cursor never triggers',
  'InvalidOperationException: Mission659 round1 click stage 1 not advanced within 4000 passes',
  'Mission diagnostic driver', 'resolved',
  'FIELD hit-tests at loop entry 0x51F8 and otherwise only in the cursor-move handler 0x5664; round1 restaged the round0 release position. Round1 now moves one pixel (still authored entry11); 659C passes.'),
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
        resolution=resolution, subsystem=subsystem, test='659 Party+Mission Unity diagnostic (' + run + ')')
    data['occurrence_owners'][occ_id] = entry_id
    added.append((run, entry_id))
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
for a in added: print(*a)
