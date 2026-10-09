"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeStaticBook442Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeStaticBook442Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_STATIC_BOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==8568 and report['successes']==288 and report['truncatedFailures']==8280
    assert report['outputSha256']=='BF8010EF3FFDAACEF4724F98A2F47AB483B592AD3ACB60CCB7CD7621D2AAFD95'
    reports.append(pin(p))
audits=[art/'NativeStaticBook441Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_STATICBOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeStaticBook441.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py',
    'Tools/Automation/Build-NativeStaticBook442.ps1','Tools/Automation/Test-NativeStaticBook442.ps1',
    'Tools/Native/CodecOverlapOracle/codec_static_book_oracle.cpp','Doc/NativeCodecStaticBookParsing.md','Tools/Native/CodecOverlapOracle/owned_book_buffer440.h')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[] # No439 failed execution;438 retained failures remain in dependency acceptance.
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Staticbook parser only; parsed-to-decoded root/full header/shared DSP/live math flags unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native static-book parser and EOF ownership oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete441 staticbook218instruction audit; frozen404 reader/432 cleanup/438 math',oracle='8568cases/288success/8280byte-prefixEOF twice; full public static graph/reader state/independent packed data;4profiles',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress442:' not in text
note=('Progress441/442: native550D60 staticbook parser218instructions/23calls fully audited; actual reader/ilog/math/cleanup composed. '
      'PASS8568cases/288successfulbooks/8280byte-prefixEOF twice, independent packed ordered/dense/sparse maps0,1,2/dims1,3,8/sequence/4profiles, full public static graph and cursor states. '
      'Ordered zero-count runs and early EOF versus cleanup retained; all guards/retirement/FPU controls pass. No full header/shared DSP/live audio/Unity/C3 claim. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeStaticBook442Acceptance.json; Doc/NativeCodecStaticBookParsing.md. Next parsed-to-decoded construction, then full header/shared setup; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped staticbook442 evidence published; C3 remains open.")
