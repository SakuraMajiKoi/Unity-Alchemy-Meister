"""Persistent local-input Generated Debug Field Map session (672B). No diagnostic driver or timer.

1. Tools/DebugField/debugfield.py builds a fresh layer from Tools/DebugField/debugfield.yaml (plus any --set/--seed passed
   through); unknown parameters and values are refused and nothing is launched.
2. The verified development player starts on it: TITLE debug branch "Dungeon" -> generated DEBUGMAP -> FIELD stage 990
   (Doc/DebugFieldGenerator.md). Save/Load stay disabled.

Usage: Launch-DebugFieldGenerated669.py [--check-only] [--seed N] [--set key.path=value ...]
"""
from pathlib import Path
import subprocess, hashlib, json, sys, time
r = Path(__file__).resolve().parents[2]
args = sys.argv[1:]
check_only = '--check-only' in args
passthrough = [a for a in args if a != '--check-only']
b = r / 'Tools/Artifacts/Frontend576/ClaudeFieldDevelopment672B'
diagnostic = r / 'Tools/Artifacts/Frontend576/Claudedebugobjects672B/execution.json'


def sha(p):
    return hashlib.sha256(p.read_bytes()).hexdigest()


identity = json.loads((b / 'execution.json').read_text(encoding='utf-8'))
assert identity['status'] == 'PASS', 'Development build not verified'
assert json.loads(diagnostic.read_text(encoding='utf-8'))['status'] == 'PARTY_READY', 'Generated map diagnostic not verified'
intent = json.loads((diagnostic.parent / 'intent.json').read_text(encoding='utf-8'))
for key in ('executableSha256', 'assemblySha256'):
    assert intent['buildIdentity'][key] == identity[key], 'Generated map diagnostic belongs to a different build'
assert '--canonical-debug-field-layer' in intent['command'], 'Diagnostic did not use a generated layer'
events = (diagnostic.parent / 'Reference/debug-field-events.txt').read_text(encoding='utf-8')
assert 'field-idle stage=990' in events and 'debug-field-idle' in events, 'Generated map arrival not verified'
exe = b / 'Build/KamidoriPort.exe'
assembly = b / 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
assert sha(exe) == identity['executableSha256'] and sha(assembly) == identity['assemblySha256'], 'Build identity changed'
for name in ('KamidoriPort.exe', 'Unity.exe'):
    existing = subprocess.run(['C:/Windows/System32/tasklist.exe', '/FI', 'IMAGENAME eq ' + name, '/FO', 'CSV', '/NH'],
                              capture_output=True, timeout=20)
    if existing.returncode:
        raise RuntimeError('Read-only player/editor process check unavailable; no launch. ' + existing.stderr.decode(errors='replace'))
    assert name.lower().encode() not in existing.stdout.lower(), 'Close the existing Unity/player session before launching'
generator = [sys.executable, '-I', '-S', '-B', str(r / 'Tools/DebugField/debugfield.py'), '--config', str(r / 'Tools/DebugField/debugfield.yaml')]
if check_only:
    check = subprocess.run(generator + passthrough + ['--check-only'], capture_output=True, text=True, timeout=120)
    if check.returncode:
        print(check.stderr.strip())
        raise SystemExit(2)
    print('PASS Generated Debug Field Map launcher admission (configuration valid); no layer built, no player launched.')
    raise SystemExit(0)
out = r / 'Tools/Artifacts/Frontend576' / ('DebugFieldGeneratedUser669-' + time.strftime('%Y%m%d-%H%M%S'))
out.mkdir()
layer = out / 'Layer'
built = subprocess.run(generator + passthrough + ['--out', str(layer)], capture_output=True, text=True, timeout=300)
(out / 'generator.log').write_text(built.stdout + built.stderr, encoding='utf-8')
if built.returncode:
    print(built.stderr.strip())
    print('Generator refused the configuration; no player launched.')
    raise SystemExit(2)
print(built.stdout.strip())
cmd = [str(exe), '-screen-fullscreen', '0', '-screen-width', '1024', '-screen-height', '576', '-logFile', str(out / 'Player.log'),
       '--canonical-field-development', '--canonical-field-debug-map', '--canonical-debug-field-layer', str(layer),
       '--canonical-frame-journal', str(out / 'frame-journal.tsv')]  # 669K measurement only; summary in frame-journal.summary.txt
with (out / 'launch.json').open('x', encoding='utf-8') as f:
    json.dump(dict(command=cmd, generator=generator + passthrough, build=identity, userOwnsLifetime=True, diagnosticMode=False,
                   generatedDiagnosticSha256=sha(diagnostic)), f, indent=2)
p = subprocess.Popen(cmd, cwd=r, creationflags=subprocess.DETACHED_PROCESS)
with (out / 'owned-process.json').open('x', encoding='utf-8') as f:
    json.dump(dict(pid=p.pid, userOwnsLifetime=True), f)
print('Generated Debug Field Map player launched. Close its window when finished. Save/Load disabled.')
