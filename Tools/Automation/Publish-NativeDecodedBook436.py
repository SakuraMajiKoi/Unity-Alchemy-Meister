"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeDecodedBook436Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeDecodedBook436AllocationCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_DECODED_BOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==560 and report['overfullRejects']==80 and report['comparedBytes']==204680
    assert report['auditedRootInstructions']==724 and report['outputSha256']=='22C62BE49ED2B4B1DEEEBDA1EDE9B75E86862B124455B70A9BC791E2D1F0A0E0'
    reports.append(pin(p))
audits=[art/'NativeDecodedBook435Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeDecodedBook435.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py',
    'Tools/Automation/Build-NativeDecodedBook436.ps1','Tools/Automation/Test-NativeDecodedBook436.ps1',
    'Tools/Native/CodecOverlapOracle/codec_decoded_book_oracle.cpp','Doc/NativeCodecDecodedBooks.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeDecodedBook435AliasRejected/result.json','NativeDecodedBook435MultiplyRejected/result.json')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Full root maptype0 and2 only; typed owned unique sorting; maptype1 math/parsed headers/larger tables/shared DSP unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native decoded book maptype0 and2 construction oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete435 root/unquantize724instruction audit; pinned canonical/float/stack/reverse helpers',oracle='560cases/80overfull/204680bytes twice; full public objects/arrays plus independent sorted relationships/ownership; nearest24/53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress436:' not in text
note=('Progress436: complete native decode-book root/maptype0 and2 unquantization/firsttable/retirement PASS560cases/80overfull/204680bytes twice; '
      'full724instruction435audit and pinned native canonical/float/reverse/stack helpers. Public1.0 complete normalized object/arrays, '
      'independent sorted relationships, exact allocation order/extent, input preservation/retirement/FPU controls. Typed owned unique-code '
      'qsort callback explicitly excludes native CRT internals; maptype1 math/empty books/larger firsttable widths remain open. '
      'Two static failures retained; no build/executed native mismatch. Evidence:Tools/Artifacts/CombatC3Animated/NativeDecodedBook436Acceptance.json; '
      'Doc/NativeCodecDecodedBooks.md. Next native maptype1 power/floor/quantvals closure and larger parsed books; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped decoded book436 evidence published; C3 remains open.")
