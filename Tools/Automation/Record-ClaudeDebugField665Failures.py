"""Append the 665 Debug Field Map failures to Doc/WorkflowFailures.json.

Existing entries are never modified. Evidence is pinned by SHA-256; causes are recorded only where
the evidence proves them. Usage: python -B ... <row-id> (one row per invocation).
"""
from pathlib import Path
import hashlib, json, secrets, sys

r = Path.cwd()
reg = r / 'Doc/WorkflowFailures.json'
data = json.loads(reg.read_text(encoding='utf-8'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
# row: (evidence under Frontend576, build execution dir under Frontend576, classification, normalized, raw, subsystem, resolution, cause)
rows = {
 '665A': ('ClaudeDebugMap665A/Player.log', 'ClaudeFieldDevelopment665A', 'diagnostic driver gap',
  'Debug FIELD entry stalled on an authored stage-start scenario message: the debug initialization controller acknowledged no messages',
  'FAIL_TIMEOUT after 361 s; last heartbeat stage=DebugRunning script=11624 offset=4F70 stop=native-message-wait-pending reveals=1',
  'Debug Field Map development entry (TITLE debug branch -> DEBUGMAP -> FIELD)', 'resolved',
  'The one-shot TITLE redirect and DEBUGMAP ran (stage DebugRunning). FIELD found the stage for labyrinth 24/floor 1 and started scenario 11624 (SC2310, a numbered story '
  'scenario, not in the SPINIT replay registry). The debug path had no message input, unlike the ordinary arrival route (CanonicalMessageInput586). 665B adds the same '
  'message and AIM input choices to the debug path. No frame was captured or inspected.'),
 '665B': ('ClaudeDebugMap665B/Player.log', 'ClaudeFieldDevelopment665B', 'diagnostic driver gap',
  'Debug FIELD entry: the AIM objective press never latched (AIM 0x135 at 0x488/0x538) before the 20000-poll guard',
  'InvalidOperationException: Canonical FIELD initialization: AIM latch guard exceeded (last heartbeat stage=DebugRunning script=17524 offset=3FC, reveals=8)',
  'Debug Field Map development entry (TITLE debug branch -> DEBUGMAP -> FIELD)', 'resolved',
  'Message acknowledgement worked: the stage-start scenario completed and AIM 17524 idled at 0x3FC. Cause not yet proven. Hypothesis under test in 665C: a left edge left down '
  '(a message completed by the timed-show reveal input, not by the message helper) hides the staged AIM press. 665C releases a held left button first and reports AIM locals/input on guard failure.'),
 '665C': ('ClaudeDebugMap665C/Player.log', 'ClaudeFieldDevelopment665C', 'diagnostic driver defect',
  'Debug FIELD entry re-pressed AIM on the next idle pass after staging the release, before AIM 50 ms mouse callback observed the button up, so AIM never exited',
  'InvalidOperationException: Canonical FIELD initialization: AIM latch guard exceeded: L4=1 L5=1 left=True pressed=True events=...aim-instruction-latched,aim-release-staged,aim-press-staged',
  'Debug Field Map development entry (TITLE debug branch -> DEBUGMAP -> FIELD)', 'resolved',
  'Effective AIM (ENG_Patched patch) exits only when its mouse callback (0xF6->0xFB, 0x108) sees bit0 latched and the button up (0x558 -> 0x1F4 L7=1 -> 0x6A4). The release path has no position test. '
  'With the held left released first (665C), AIM latched each press, but the driver re-pressed on the next AIM idle pass (callbacks are 50 ms apart; passes are accelerated). This also explains 665B, together with the held left from message input. '
  '665D waits after a release until AIM is no longer the active script; the ordinary arrival route never re-presses.'),
}
key = sys.argv[1]
evidence, build_dir, cls, norm, raw, subsystem, resolution, cause = rows[key]
e = json.loads((r / 'Tools/Artifacts/Frontend576' / build_dir / 'execution.json').read_text(encoding='utf-8'))
bid = e['executableSha256'] + '/' + e['assemblySha256'] if e.get('executableSha256') else 'source-build:' + e['status'] + '(no binary)'
log = r / 'Tools/Artifacts/Frontend576' / evidence
entry_id, occ_id = secrets.token_hex(12), secrets.token_hex(12)
assert entry_id not in data['entries'] and occ_id not in data['occurrence_owners']
assert not any(x.get('test', '').endswith('(Claude' + key + ')') for x in data['entries'].values()), 'already recorded'
data['entries'][entry_id] = dict(build=bid, candidate_family=None, cause=cause, classification=cls, normalized_signature=norm,
    occurrences={occ_id: dict(evidence=dict(path=log.relative_to(r).as_posix(), sha256=sha(log)), measurements={}, raw_signature=raw,
                              recorded_build=bid, supporting_manifests=[])},
    resolution=resolution, subsystem=subsystem, test='665 Debug Field Map build/diagnostic (Claude' + key + ')')
data['occurrence_owners'][occ_id] = entry_id
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
print(key, entry_id, len(data['entries']))
