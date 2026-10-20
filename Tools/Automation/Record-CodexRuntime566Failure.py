"""Retain the first package fixture path-oracle failure; no failed binary rerun."""
from pathlib import Path
import hashlib,json,subprocess,sys
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/'CodexRuntime566AFailure';out.mkdir();failed=a/'CodexRuntime566ManagedA'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f:json.dump(x,f,indent=2);f.write('\n')
intent=json.loads((failed/'intent.json').read_text(encoding='utf-8'))
path='Tools/Probes/CombatBoundaryProbe/RuntimeFiles566Tests.cs';source=(r/path).read_bytes()
old=source.replace(b'Path.GetFullPath(Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32"))',b'Path.Combine(root,"Ported Game/Assets/StreamingAssets/CanonicalRuntime/Win32")')
expected=next(x['sha256'] for x in intent['sources'] if x['path']==path)
assert hashlib.sha256(old).hexdigest()==expected
with (out/'RuntimeFiles566Tests.failed.cs').open('xb') as f:f.write(old)
raw=(failed/'test.stdout.log').read_bytes()+(failed/'test.stderr.log').read_bytes()
with (out/'full-diagnostics.bin').open('xb') as f:f.write(raw)
event=dict(test='Runtime deployment566 managed fixture',build=sha(failed/'Build/CombatBoundaryProbe.dll'),subsystem='C020 canonical runtime package fixture',classification='test oracle path normalization failure',normalized_signature='deployed normalized absolute path compared to mixed-separator expected path',raw_signature=raw.decode('utf-8',errors='replace'),evidence=dict(path=(out/'full-diagnostics.bin').relative_to(r).as_posix(),sha256=sha(out/'full-diagnostics.bin')),measurements=dict(buildExit=0,testExit=1,failedBinaryExecutedOnlyOnce=True,nativeSoundFixtureReached=False),manifests=[])
save(out/'failure-event.json',event)
p=subprocess.run([sys.executable,str(r/'Tools/Automation/Workflow-Hygiene.py'),'record-failure','--input',str(out/'failure-event.json')],stdout=subprocess.PIPE,stderr=subprocess.PIPE)
(out/'registration.txt').write_bytes(p.stdout+p.stderr)
if p.returncode:raise RuntimeError((p.stdout+p.stderr).decode('utf-8',errors='replace'))
save(out/'analysis.json',dict(status='RETAINED_FIXTURE_FAILURE',sourceRecovery='Exact prior fixture bytes obtained by reversing single path-normalization edit, matched pre-run intentSHA256. No diagnostics reconstructed.',cause='Loader returns Path.GetFullPath absolute paths; expected file paths were assembled from non-normalized mixed-separator root. First directory normalization assertion passed; next raw movie path comparison failed. Corrected fixture normalizes package before deriving all expected paths.',scope='No native Sound run in A, no runtime binary/path pin change. New B build required after assertion and readiness diagnostics changes.'))
print(p.stdout.decode('utf-8'))
