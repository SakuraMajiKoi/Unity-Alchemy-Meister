"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeBookSetup432Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeBookSetup432NamedCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_BOOK_SETUP_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['wordCases']==273 and report['invalidCases']==4 and report['ilogCases']==65584 and report['compareCases']==36 and report['clearCases']==32 and report['staticCases']==64
    assert report['comparedBytes']==131216 and report['auditedInstructions']==297
    reports.append(pin(p))
audits=[art/'NativeBookSetup431Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_BOOK_SETUP_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeBookSetup431.py','Tools/Automation/Generate-NativeBookSetup432Headers.py',
    'Tools/Automation/Build-NativeBookSetup432.ps1','Tools/Automation/Test-NativeBookSetup432.ps1',
    'Tools/Native/CodecOverlapOracle/codec_book_setup_oracle.cpp','Doc/NativeCodecBookConstruction.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeBookSetup431Rejected/result.json','NativeBookSetup431ListingRejected/result.json','NativeBookSetup431MarkerRejected/result.json','NativeBookSetup432Compared/result.json')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Integer canonical/lifetime leaves only; full decode-book/math/parsed setup/shared initialization unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native canonical book and cleanup oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete431 six-function297instruction audit; private cookie dependency410',oracle='273canonical/65584ilog/36comparator/32decoded-clear/64static-clear-destroy cases twice; public canonical/decoded clear plus independent tree and ownership models',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress432:' not in text
note=('Progress432: native canonical words/unsigned ilog/comparator and static/decoded cleanup PASS twice: '
      '273word/4overfull/65584ilog/36comparator/32decoded-clear/64static-clear-destroy cases,131216bytes per run. '
      'Complete297instruction431audit, independent interval tree and allocation/free ordering, actual public canonical and decoded clear. '
      'Decimal staticbook52/codebook44 confirmed; equal comparator=-1 and omitted pigeon-tree free preserved. '
      'Three static audit failures and Windows elevation-required launch retained; freshly renamed probe passes without elevation. '
      'Full decode-book root/unquantization/native ldexp/power/floor, shared initialization/header/live context remain open. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeBookSetup432Acceptance.json; Doc/NativeCodecBookConstruction.md. '
      'Next native math/unquantization closure; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped canonical book432 evidence published; C3 remains open.")
