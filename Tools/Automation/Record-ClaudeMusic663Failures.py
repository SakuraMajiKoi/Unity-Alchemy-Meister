"""Append the 663 native Music Off/On failures to Doc/WorkflowFailures.json.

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
 '663A': ('--help/execution.json', '--help', 'tooling invocation defect',
  'build runner invoked with --help ran a full guarded Unity build named "--help" (runner has no help option; argument accepted as artifact name)',
  'python -I Tools/Automation/Build-CodexFieldDevelopment646.py --help -> {"status": "PASS", "exit": 0, "artifacts": ".../Frontend576/--help"}',
  'Guarded canonical build runner usage', 'resolved',
  'Agent misuse: the runner treats argv[1] as the fresh artifact name ([A-Za-z0-9_-]+ admits "--help"). The guarded build itself was normal (preflight READY, '
  '42.9 s, marker/outputs verified, no protected-hash violations). The binary is unplanned and is not used as evidence; 663 uses a separately named build. '
  'Read runner sources for usage instead of probing with --help.'),
 '663B': ('../CombatC3Animated/ClaudeMusicEnable663/user-report-663A.txt', 'ClaudeFieldDevelopment663A', 'canonical owner integration defect',
  'Background Music volume set while music is off is lost on re-enable: 00469DF0 paired write bypassed behind the journal-bound BGM wrapper',
  'User test 663A: Background Music Volume jumps to and plays at the old value rather than new one (after Music Off, volume change, Music On)',
  'Canonical music base selector / clock journal BgmBound', 'resolved',
  'Sys4AudioState bank1 tested `_nativeBgmBackend is Sys4NativeMusicBackends`; canonical sessions attach WorkspaceHostClockJournal.BoundBgm, so only the current (null) backend got the value and PCM kept its old stored base. '
  'The synthetic test attached the selector directly and the Unity driver did not change volume while off. 663B adds ISys4NativePairedMusicVolume, a journaled BgmSetPaired purpose (29, appended), journal-bound synthetic checks and a driver step.'),
 '663D': ('ClaudeFieldDevelopment663D/build.log', 'ClaudeFieldDevelopment663D', 'build compile defect',
  'Unity-only FIELD development source referenced Kamidori.Legacy.TitleAssetResolver without the namespace (probe does not compile that file)',
  "Assets/Scripts/Sys4CanonicalFieldDevelopment.cs(141,62): error CS0103: The name 'TitleAssetResolver' does not exist in the current context",
  'FIELD development Save listing admission', 'resolved',
  'Save listing root resolution used a Legacy helper; 663E resolves the same root directly via WorkspaceContentRoot (Saves). No binary was produced or tested.'),
 '663E': ('ClaudeSave663E/Player.log', 'ClaudeFieldDevelopment663E', 'resource preparation gap',
  'SAVE17529 setup image 17721 (0x1F9 at 0x58B8, slot192) outside the prepared FIELD development image closure',
  'NotSupportedException: Reached image source is not prepared: resource=17721',
  'FIELD Save listing image preparation', 'resolved',
  'First listing-only run reached SAVE setup label 1618. 663F adds Sys4CanonicalSaveImages (classifies all three SAVE 0x1F9 sites: 17721 setup prepared; 17479 and the G[FEC76] dynamic load are in the blocked Save commit).'), '663F': ('ClaudeSave663F/Player.log', 'ClaudeFieldDevelopment663F', 'diagnostic driver and guard geometry defect',
  'SAVE 0x12E operands mapped in the wrong order (rectangles taken as L3D+4i, origins as L6F/L0B) in the driver and the production SAVE input guard',
  'InvalidOperationException: Save663: SAVE hit table cell 69 (driver Point(11) after save-open passed)',
  'FIELD Save listing input guard / diagnostic driver', 'resolved',
  'Sys4Vm.TryHitTestRectangles reads operand4 as rectangles and 5/6 as X/Y origins: SAVE rectangles L6F+4i, X origins L0B+i, Y origins L3D+i. The production guard failed safe (missing geometry denies every SAVE confirm). Save opened and listed all rows status1 before the failure. 663G corrects both.'), '663G': ('ClaudeSave663G/Player.log', 'ClaudeFieldDevelopment663G', 'diagnostic driver and guard geometry defect',
  'SAVE rectangle left/top cells (L6F+4i, +2) are authored unwritten-zero; the driver and guard required them written',
  'InvalidOperationException: Save663: SAVE hit table cell 9B (entry 11 rectangle left)',
  'FIELD Save listing input guard / diagnostic driver', 'resolved',
  'SAVE setup (0x2F0..0x830) writes only the +1/+3 cells of each rectangle; native integer reads return 0 for the unwritten +0/+2 (as for FIELD insets, 653). The guard again failed safe. 663H defaults exactly those cells and the insets L7..L10 to zero; every other cell stays strict.'), '664A': ('ClaudeFont664A/Player.log', 'ClaudeFieldDevelopment664A', 'diagnostic driver defect and extension context defect',
  'Config driver page observer indexed pageDraws with the SELFONT pseudo-page; and the SELFONT list routine return set-font 0x27A (0x2EDC) was extended as a full region',
  'IndexOutOfRangeException: Index was outside the bounds of the array. at CanonicalConfig662 observer (after CANONICAL_FONT_SELECTION_EXTENSION region:kind2:nodes2905:profiles5810:partyStarts132:partyNodes220:ms24355.0)',
  'Development font selection / Config diagnostic driver', 'resolved',
  'Nine list-face extensions (73-144 ms each) and one region extension (24.4 s) ran while SELFONT was open: the list routine ends each redraw with set-font 0x27A under the new history, so every redraw would pay a region. 664B treats every miss inside SELFONT as a single transition (the region happens once at the next CONFIG2 font change) and guards the driver observer.'),
 '664B': ('ClaudeFont664B/Player.log', 'ClaudeFieldDevelopment664B', 'development bound exceeded',
  'Region extension after the SELFONT selection exceeded the 4096-node closure bound (more distinct configured faces than the startup closure)',
  'InvalidOperationException: Canonical fonts: bounded FIELD font closure (CloseOver from Sys4CanonicalFontSelection.OnMissing via SetSizeAndRebuild)',
  'Development font selection region closure', 'resolved',
  'List extensions now stay single transitions inside SELFONT (80-135 ms each). The startup bound 4096 was sized for one configured face; the region after a selection closes over the startup face plus the current 0x279/0x27A/0x2262 faces. 664C keeps 4096 for startup and gives extensions a measured, logged bound (65536) to establish the real region size and cost.'), '664G': ('ClaudeFont664G/Player.log', 'ClaudeFieldDevelopment664G', 'extension coverage defect',
  'Party/ADV text for a font region was prepared only for the message face current at extension time; a later Game font pick among region faces reached unprepared ADV glyphs',
  'Canonical development session stopped: Terminal reason=InvalidOperand script=17639 opcode=196 offset=74E0 label=Native ADV glyph packet unprepared. advUnpreparedNode=5228 unitBytes=1',
  'Development font selection ADV text extension', 'resolved',
  'The row-50 (Game font 0x279) chooser picked a face already in the region set, so no graph miss and no new extension occurred; the region had Party text only for nodes in the old message face. 664H prepares Party text for the region ADV-state nodes in every region face.'),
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
    resolution=resolution, subsystem=subsystem, test='663 native Music Off/On build/diagnostic (Claude' + key + ')')
data['occurrence_owners'][occ_id] = entry_id
tmp = reg.with_suffix('.json.tmp')
with tmp.open('w', encoding='utf-8', newline='\r\n') as f: f.write(json.dumps(data, indent=2, sort_keys=True, ensure_ascii=True) + '\n')
json.loads(tmp.read_text(encoding='utf-8')); tmp.replace(reg)
print(key, entry_id, len(data['entries']))
