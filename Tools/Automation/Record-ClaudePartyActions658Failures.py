"""Append the 657A/658A-D Party action diagnostic failures to Doc/WorkflowFailures.json.

Existing entries are never modified. Evidence logs are pinned by SHA-256; causes are
recorded only where the following run or authored bytes prove them.
"""
from pathlib import Path
import hashlib, json, secrets

r = Path.cwd()
reg = r / 'Doc/WorkflowFailures.json'
data = json.loads(reg.read_text(encoding='utf-8'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def build(name): return json.loads((r / 'Tools/Artifacts/Frontend576' / name / 'execution.json').read_text(encoding='utf-8'))['executableSha256']
rows = [
 ('ClaudePartyActions657A', 'ClaudeFieldDevelopment657A', 'missing prepared resource dependency',
  'ADV glyph packets unprepared for FELLOW item-description table target ITMES15700',
  'Terminal InvalidOperand script=15700 opcode=6E offset=211A0 label=Native ADV glyph packet unprepared.',
  'canonical Party description text', 'resolved',
  'FELLOW 0x10B4C/0x10C8C table calls reach ITMES15700/SKMES17046 whose literals were never prepared; Sys4CanonicalPartyText planner prepares 4689 shows (0 refused) and 658B-D pass the step.'),
 ('ClaudePartyActions658A', 'ClaudeFieldDevelopment658A', 'diagnostic driver contract',
  'clothing refusal authored MES13375 modal waits for click; driver waited for new commands',
  'FAIL_TIMEOUT at menu=Actions/ClothingRefusal script=13375 offset=1548 native-short-sleep-completed',
  'Party action diagnostic driver', 'resolved',
  'MES 0x150C..0x1554 polls input with sleep1; dismissal needs idle then full click. Driver adds one bounded staged click; 658C-D pass the step.'),
 ('ClaudePartyActions658B', 'ClaudeFieldDevelopment658B', 'diagnostic driver defect',
  'dismissal point read FELLOW geometry while MES owns frame',
  'InvalidOperationException: PartySmoke652: authored geometry cell missing: 431',
  'Party action diagnostic driver', 'resolved',
  'Point now fixed at the clothing row click; 658C-D pass the step.'),
 ('ClaudePartyActions658C', 'ClaudeFieldDevelopment658C', 'diagnostic oracle polarity error',
  'skill eligibility local1BDA+roster assertion inverted',
  'InvalidOperationException: PartyActions654: actual skill eligibility table admits selected roster',
  'Party action diagnostic driver', 'resolved',
  'FELLOW 0x3844/0x49D0: zero falls through to refusal SE13382, nonzero jumps to admit (jcc cond,A,B: nonzero->A). Corrected; 658D passes skill removal.'),
 ('ClaudePartyActions658D', 'ClaudeFieldDevelopment658D', 'unrecovered native contract',
  'ADV vertical overflow 407AB0 policy unrecovered in SKMES17046 draw',
  'Terminal InvalidOperand script=17046 opcode=6E offset=1520 label=Native ADV vertical overflow error 407AB0 policy remains unrecovered.',
  'canonical ADV text layout', 'unresolved', None),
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
        resolution=resolution, subsystem=subsystem, test='658 Party actions Unity diagnostic (' + run + ')')
    data['occurrence_owners'][occ_id] = entry_id
    added.append((run, entry_id))
tmp = reg.with_suffix('.json.tmp')
tmp.write_text(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n', encoding='utf-8')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
for a in added: print(*a)
