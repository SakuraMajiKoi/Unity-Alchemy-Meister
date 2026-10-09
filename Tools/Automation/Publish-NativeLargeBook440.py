"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeLargeBook440Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeLargeBook440Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_LARGE_BOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==1440 and report['overfullRejects']==0 and report['comparedBytes']==42968832
    assert report['auditedRootInstructions']==724 and report['outputSha256']=='ACF320733BDA1342FEB22EA020E4046374299B1C2CD77DD49B6FE683CE923ECD'
    reports.append(pin(p))
audits=[art/'NativeDecodedBook435Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeDecodedBook435.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py',
    'Tools/Automation/Build-NativeLargeBook440.ps1','Tools/Automation/Test-NativeLargeBook440.ps1',
    'Tools/Native/CodecOverlapOracle/codec_large_book_oracle.cpp','Doc/NativeCodecLargeBooks.md','Tools/Native/CodecOverlapOracle/owned_book_buffer440.h')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[] # No439 failed execution;438 retained failures remain in dependency acceptance.
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Full root maptype0/1/2; typed owned unique sorting; live math flags/parsed headers/shared DSP unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native large book firsttable and allocation oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete435 root724instruction audit; frozen436 constructor and438 complete math',oracle='1440cases/42968832bytes twice; widths5..8/full public objects/arrays/independent cardinality/sorted relationships;4profiles',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress440:' not in text
note=('Progress440: larger native books PASS1440cases/42968832bytes twice; dense/sparse used511..4096 threshold neighbors, all firsttable widths5..8. '
      'Maptypes0/1/2/dims1,3,8/sequence0,1/nearest24,53/math0,1; exact allocator/stack/source/retirement/full public object and array checks. '
      'Bounded multi-page data-only adapter leaves frozen code Page/native instructions unchanged. Native parsed header/shared DSP/live audio/Unity/C3 still open. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeLargeBook440Acceptance.json; Doc/NativeCodecLargeBooks.md. Next parsed books/header and shared decoder setup; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped large book440 evidence published; C3 remains open.")
