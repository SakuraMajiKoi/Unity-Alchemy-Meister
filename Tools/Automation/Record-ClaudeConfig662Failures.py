"""Append the 662 FIELD Config failures to Doc/WorkflowFailures.json.

Existing entries are never modified. Evidence logs are pinned by SHA-256; causes are
recorded only where the logs prove them. Usage: python -B ... <run-id> (one row per invocation).
"""
from pathlib import Path
import hashlib, json, secrets, sys

r = Path.cwd()
reg = r / 'Doc/WorkflowFailures.json'
data = json.loads(reg.read_text(encoding='utf-8'))
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
rows = {
 '662A': ('ClaudeFieldDevelopment662A/build.log', 'source-build:FAIL_EDITOR(no binary)', 'build compile defect',
  'Unity C# profile lacks System.Runtime.CompilerServices.IsExternalInit; positional record in new development fixture',
  "CanonicalConfig662.cs(24,37): error CS0518: Predefined type 'System.Runtime.CompilerServices.IsExternalInit' is not defined or imported",
  'FIELD Config diagnostic driver', 'resolved',
  'The .NET 8 probe compiled the record; Unity does not. 662B replaces the record with a sealed class. No binary was produced or tested.'),
 '662B': ('ClaudeConfig662B/Player.log', None, 'text preparation gap',
  'CONFIG2 Text tab message sample (window7 literal 0x196/0x6E at size22/weight1/face279) outside the prepared ADV text plan',
  'Terminal reason=InvalidOperand script=17639 opcode=196 offset=74E0 label=Native multi-character ruby string extent remains unprepared.',
  'FIELD Config text preparation', 'resolved',
  'Party/Info text plan prepared only description scripts; 662C adds the CONFIG2/CONFIG4 window-0 literal samples with their verified literal state (0x75 22, 0x1A5 gs279, 0x2BD 1).'),
 '662C': ('ClaudeConfig662C/Player.log', None, 'native ADV producer gap',
  'multi-character nonblank ruby (4590D0 whole-reading extent and 45E4E0 font355C8 glyphs) unimplemented; CONFIG2 sample reading is multi-character',
  'Terminal reason=InvalidOperand script=17639 opcode=196 offset=74E0 label=Native multi-character ruby string extent remains unprepared.',
  'Native ADV ruby (4590D0/45E4E0)', 'resolved',
  '662C prepared the sample text but 507 ruby supported only one blank reading character. 662D adds the GetTextExtentPoint32A whole-reading extent on font448 and plain 45E4E0 GGO glyphs on font355C8 (44EFE0 height trunc(355D8+0.5), width height/2) drawn at y(-56C under effect3)+tmAscent in colour +550.'),
 '662D': ('ClaudeConfig662D/Player.log', None, 'diagnostic driver defect',
  'driver asserted DRAWCHP on page exit; the DRAWCHP routine runs only after Default (entry5)',
  'InvalidOperationException: Config662: page exit redrew through DRAWCHP (G[0]==4)',
  'FIELD Config diagnostic driver', 'resolved',
  'The provisional delegated inventory placed DRAWCHP at page exit; CONFIG4 0x2E44 shows the routine label_1E55 is called only from entry5 after INITCONFIG/INITCONFIG2/CHECKCONFIG. All Config steps and the right close completed in 662D; 662E removes the assertion and checks the Default call shape in ValidateSource.'),
 '662E': ('ClaudeConfig662E/Reference/config-events.txt', None, 'canonical owner state defect',
  'Audio page showed Background Music Off while music played: canonical 0xC7 bank1 returned the raw stored value instead of the native sound_Music>=0 mapping',
  'audio:page2-published banks=10000/10000/10000/10000 enables=0/1/1 (frame config-audio*.png Background Music Off highlighted)',
  'Canonical sound settings query', 'resolved',
  '0xC7 FUN_00429300 bank1 returns stored sound_Music>=0; the canonical query returned _nativeEnableBanks[1]=0. 662F maps bank1 through the attached native settings owner and also applies 00415A20 voice +14914=normalized sound:Voice at startup (was never initialized).'),
}
key = sys.argv[1]
evidence, bid, cls, norm, raw, subsystem, resolution, cause = rows[key]
if bid is None:
    e = json.loads((r / 'Tools/Artifacts/Frontend576' / ('ClaudeFieldDevelopment' + key) / 'execution.json').read_text(encoding='utf-8'))
    bid = e['executableSha256'] + '/' + e['assemblySha256']
log = r / 'Tools/Artifacts/Frontend576' / evidence
entry_id, occ_id = secrets.token_hex(12), secrets.token_hex(12)
assert entry_id not in data['entries'] and occ_id not in data['occurrence_owners']
assert not any(e.get('test', '').endswith('(Claude' + key + ')') for e in data['entries'].values()), 'already recorded'
data['entries'][entry_id] = dict(build=bid, candidate_family=None, cause=cause, classification=cls, normalized_signature=norm,
    occurrences={occ_id: dict(evidence=dict(path=log.relative_to(r).as_posix(), sha256=sha(log)), measurements={}, raw_signature=raw,
                              recorded_build=bid, supporting_manifests=[])},
    resolution=resolution, subsystem=subsystem, test='662 FIELD Config build/diagnostic (Claude' + key + ')')
data['occurrence_owners'][occ_id] = entry_id
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
print(key, entry_id, len(data['entries']))
