"""Persistent verified original-save profiles. Agents may use --check-only only."""
from pathlib import Path
import argparse
import hashlib
import json
import subprocess
import time

ROOT = Path(__file__).resolve().parents[2]
parser = argparse.ArgumentParser()
parser.add_argument('--map', action='store_true')
parser.add_argument('--check-only', action='store_true')
args = parser.parse_args()
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
adopt = read(ROOT / 'Tools/Artifacts/Save849/adopted-user-profiles-A.json')
assert adopt['status'] == 'VERIFIED_SELECTED_PROFILES'
build = ROOT / adopt['build']
identity = read(build / 'execution.json')
assert identity['status'] == 'PASS' and not identity['violations']
assert sha(build / 'Build/KamidoriPort.exe') == identity['executableSha256']
assert sha(build / 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll') == identity['assemblySha256']
for pin in adopt['pins']:
    assert sha(ROOT / pin['path']) == pin['sha256'], pin['path']
for path, status in adopt['verificationRuns']:
    run = ROOT / path
    result = read(run / 'execution.json')
    intent = read(run / 'intent.json')
    assert result['status'] == status and result['ownedProcessRetired'] and not result['changedPins']
    assert all(intent['buildIdentity'][k] == identity[k] for k in ('assemblySha256', 'executableSha256'))
profile = 'map' if args.map else 'town'
cmd = list(adopt['commands'][profile])
assert Path(cmd[0]) == build / 'Build/KamidoriPort.exe'
assert '--canonical-title-restore835-manual' in cmd and '--canonical-title-development' in cmd
assert ('--canonical-original-map837' in cmd) == args.map
assert not any(x.endswith('-test') or x.endswith('-repro') or x in (
    '-batchmode', '-nographics', '--canonical-field-report', '--canonical-diagnostic-quiet') for x in cmd)
fixture = ROOT / 'Ported Game/Saves/NativeImport710/InputsA'
expected = ('e2b3e9074cf0b984938e5470cb0a1d3965248de524ebfb763dc5ddc68f4b7edb'
            if args.map else '55affcea192aeca03e23ad504357c89c39226cbc2192c15d2aaf06c207c97f4e')
assert sha(fixture / 'SAVE' / ('SAVE02.DAT' if args.map else 'SAVE05.DAT')) == expected
assert all((fixture / p).is_file() for p in ('SYS4REG.INI', 'SAVE/SAVE.DAT', 'SAVE/SAVE.BAK'))
if args.check_only:
    print('PASS849 ' + profile + ' persistent command/exact verified binary/same guarded startup proof/fixtures; no player launched')
    raise SystemExit(0)
for name in ('Unity.exe', 'KamidoriPort.exe'):
    p = subprocess.run(['C:/Windows/System32/tasklist.exe', '/FI', 'IMAGENAME eq ' + name,
                        '/FO', 'CSV', '/NH'], capture_output=True, timeout=20)
    assert p.returncode == 0 and name.lower().encode() not in p.stdout.lower(), 'Close the existing Unity/player first.'
out = ROOT / 'Tools/Artifacts/Frontend576' / ('CodexLoad849User-' + profile + '-' + time.strftime('%Y%m%d-%H%M%S'))
out.mkdir()
cmd[cmd.index('-logFile') + 1] = str(out / 'Quarantined-User-Player.log')
with (out / 'launch.json').open('x', encoding='utf-8') as f:
    json.dump(dict(command=cmd, identity=identity, userOwnsLifetime=True,
                   scope='Persistent development-only Title/selected original save. Map: SAVE02 third row; Town: SAVE05 sixth row. Other loads and shipping writers remain refused; 2s loading unaccepted.',
                   agentMustNotInspect=['Quarantined-User-Player.log', 'user gameplay/protected output']), f, indent=2)
p = subprocess.Popen(cmd, cwd=ROOT, creationflags=subprocess.DETACHED_PROCESS)
with (out / 'owned-process.json').open('x', encoding='utf-8') as f:
    json.dump(dict(pid=p.pid, userOwnsLifetime=True), f)
selection = 'SAVE02 (third row), then navigate Map Mode into Town' if args.map else 'SAVE05 (sixth row), then try 1Day in Town'
print('Opening verified original-save development profile. Loading remains above the 2-second target. At Title choose Load Data, first page, ' + selection + '. Close the window when finished; shipping saving remains disabled.')
