"""Keep failed test compilation; correct only null-array fixture typing in fresh stage."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save768';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
source=ROOT/'Tools/Automation/Run-Save768.py';s=source.read_text().replace('Save768/HeadlessA','Save768/HeadlessB').replace('frozen768HeadlessA','frozen768HeadlessB')
s=s.replace("MSBUILDDISABLENODEREUSE='1'","MSBUILDDISABLENODEREUSE='1',DOTNET_ADD_GLOBAL_TOOLS_TO_PATH='false'")
with (ROOT/'Tools/Automation/Run-Save768B.py').open('x',encoding='utf-8') as f:f.write(s)
log=(OUT/'HeadlessA/build.stdout.log').read_text(encoding='utf-8-sig');errors=[r for r in log.splitlines() if ': error ' in r];assert errors
with (OUT/'compile-correction-B.json').open('x',encoding='utf-8') as f:json.dump(dict(scope='HeadlessA failed compilation before any test. Actual complete raw stdout/stderr/failure/source frozen there. Null-only implicitly typed fixture array cannot infer element type; corrected to explicit string[]. No runtime/expectation change. FreshB also disables SDK global-tools PATH first-run attempt in child environment;no host PATH mutation performed by this correction.',diagnostics=errors,failedBuildLogSha256=sha(OUT/'HeadlessA/build.stdout.log')),f,indent=2)
for error in errors:print(error)
