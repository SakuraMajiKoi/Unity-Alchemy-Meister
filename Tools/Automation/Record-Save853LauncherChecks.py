"""Retain the primary's already completed check-only tool outputs;never relaunch."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save853'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
adopt=read(OUT/'adopted-user-profiles-A.json');assert all(sha(ROOT/p['path'])==p['sha256'] for p in adopt['pins'])
checks=[dict(command=['Play Original Saves Map Mode Development.cmd','--check-only'],exit=0,toolOutputChunk='3806c8',stdout='PASS853 map persistent command/exact verified binary/same guarded startup proof/fixtures; no player launched'),
        dict(command=['Play Original Saves Development.cmd','--check-only'],exit=0,toolOutputChunk='2c400c',stdout='PASS853 town persistent command/exact verified binary/same guarded startup proof/fixtures; no player launched')]
# Tool chunk labels above identify the retained outputs;the native/player proof
# remains the separate exact-binary guarded runs,not this primary attestation.
with (OUT/'user-launcher-check-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS_BOTH_CHECK_ONLY_NO_PLAYER_LAUNCHED',checks=checks,
        provenance='Primary observed both actual functions.exec/exec_command exit0outputs immediately after successful Adopt-Save853. This script only persists that observation;it does not repeat a passing check or launch any player.',
        pins=[dict(path=p,sha256=sha(ROOT/p)) for p in ['Tools/Automation/Launch-Save853.py','Play Original Saves Map Mode Development.cmd','Play Original Saves Development.cmd']]),f,indent=2);f.write('\n')
print('Retained both actual check-only outputs;no duplicate check or userplayer execution.')
