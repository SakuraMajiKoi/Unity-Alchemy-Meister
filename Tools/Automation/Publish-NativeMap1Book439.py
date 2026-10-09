"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeMap1Book439Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeMap1Book439ExactQuantCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_MAP1_BOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==6720 and report['overfullRejects']==960 and report['comparedBytes']==2637600
    assert report['auditedRootInstructions']==724 and report['outputSha256']=='14628D63EBC396C2A2C97240D0B43EBB52C0C3685CF0E30076821189C2CD5EC9'
    reports.append(pin(p))
audits=[art/'NativeDecodedBook435Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_DECODED_BOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeDecodedBook435.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py',
    'Tools/Automation/Build-NativeMap1Book439.ps1','Tools/Automation/Test-NativeMap1Book439.ps1',
    'Tools/Native/CodecOverlapOracle/codec_map1_book_oracle.cpp','Doc/NativeCodecMaptype1Books.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[] # No439 failed execution;438 retained failures remain in dependency acceptance.
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Full root maptype0/1/2; typed owned unique sorting; live math flags/parsed headers/larger tables/shared DSP unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native decoded book maptype1 composition oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete435 root724instruction audit; frozen436 constructor and438 complete math',oracle='6720cases/960overfull/2637600bytes twice; full public objects/arrays plus independent cardinality/sorted relationships;16profiles',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress439:' not in text
note=('Progress439: full native maptype1 book construction composes frozen436 root and438 native math; PASS6720cases/960overfull/2637600bytes twice. '
      'Maptypes0/1/2 and16 explicit profiles, exact independently sized quantlist, complete public1.0 object/arrays, sparse/radix/sequence and retirement/guards/FPU controls. '
      'Firsttable width5 only; larger widths/header/shared DSP/live context/audio/Unity/C3 remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeMap1Book439Acceptance.json; '
      'Doc/NativeCodecMaptype1Books.md. Next larger guarded book thresholds then parsed headers/native shared decoder setup; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped maptype1 book439 evidence published; C3 remains open.")
