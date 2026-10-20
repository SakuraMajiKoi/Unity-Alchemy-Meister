"""Persistent local-input development session. No diagnostic driver or timer."""
from pathlib import Path
import subprocess,hashlib,json,sys,time
if sys.argv[1:] not in ([],['--check-only']):raise ValueError('Only --check-only is supported')
r=Path(__file__).resolve().parents[2]
b=r/'Tools/Artifacts/Frontend576/ClaudeFieldDevelopment661D'
diagnostic=r/'Tools/Artifacts/Frontend576/ClaudeControls661D/execution.json'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
identity=json.loads((b/'execution.json').read_text(encoding='utf-8'))
assert identity['status']=='PASS','Development build not verified'
assert json.loads(diagnostic.read_text(encoding='utf-8'))['status']=='PARTY_READY','Party+Mission+Info+controls diagnostic not verified'
party_intent=json.loads((diagnostic.parent/'intent.json').read_text(encoding='utf-8'))
for key in ('executableSha256','assemblySha256'):
    assert party_intent['buildIdentity'][key]==identity[key],'Party diagnostic belongs to a different build'
comparison_path=diagnostic.parent/'reference-comparison.json'
comparison=json.loads(comparison_path.read_text(encoding='utf-8'))
assert comparison['developmentProfileApproved'] and comparison['targetAssemblySha256']==identity['assemblySha256'],'FIELD comparison not reviewed for this build'
exe=b/'Build/KamidoriPort.exe';assembly=b/'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
assert sha(exe)==identity['executableSha256'] and sha(assembly)==identity['assemblySha256'],'Build identity changed'
# Read-only process-name admission; never terminate an existing player/editor.
for name in ('KamidoriPort.exe','Unity.exe'):
    existing=subprocess.run(['C:/Windows/System32/tasklist.exe','/FI','IMAGENAME eq '+name,'/FO','CSV','/NH'],capture_output=True,timeout=20)
    if existing.returncode:
        raise RuntimeError('Read-only player/editor process check unavailable; no launch. '+existing.stderr.decode(errors='replace'))
    assert name.lower().encode() not in existing.stdout.lower(),'Close the existing Unity/player session before launching'
if sys.argv[1:]==['--check-only']:
    print('PASS persistent launcher admission; no player launched.')
    raise SystemExit(0)
out=r/'Tools/Artifacts/Frontend576'/('CanonicalFieldUser661-'+time.strftime('%Y%m%d-%H%M%S'));out.mkdir()
cmd=[str(exe),'-screen-fullscreen','0','-screen-width','1024','-screen-height','576','-logFile',str(out/'Player.log'),'--canonical-field-development']
with (out/'launch.json').open('x',encoding='utf-8') as f:json.dump(dict(command=cmd,build=identity,userOwnsLifetime=True,diagnosticMode=False,partyDiagnosticSha256=sha(diagnostic),referenceComparisonSha256=sha(comparison_path)),f,indent=2)
p=subprocess.Popen(cmd,cwd=r,creationflags=subprocess.DETACHED_PROCESS)
with (out/'owned-process.json').open('x',encoding='utf-8') as f:json.dump(dict(pid=p.pid,userOwnsLifetime=True),f)
print('Canonical FIELD development player launched. Close its window when finished. Save/Load disabled.')
