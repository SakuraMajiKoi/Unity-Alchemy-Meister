"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeFloatUnpack434Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeFloatUnpack434Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_FLOAT_UNPACK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['inputs']==79872 and report['comparisons']==479232 and report['frexpCases']==30 and len(report['rows'])==3
    assert report['auditedInstructions']==288 and all(r['sha256']=='CB602DA71B546E445C8D7088DEBFDBAA78ED313C53F5A90BEE6A1EEC5E7E07EF' for r in report['rows'])
    reports.append(pin(p))
audits=[art/'NativeFloatUnpack433Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_FLOAT_UNPACK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeFloatUnpack433.py','Tools/Automation/Generate-NativeFloatUnpack434Headers.py',
    'Tools/Automation/Build-NativeFloatUnpack434.ps1','Tools/Automation/Test-NativeFloatUnpack434.ps1',
    'Tools/Native/CodecOverlapOracle/codec_float_unpack_oracle.cpp','Doc/NativeCodecPackedFloats.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Encoded scalar unpack/CRT scaling only; full unquantization/book/quantvals/power/shared initialization unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native packed float and CRT scaling oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete433 five-function288instruction audit; finite encoded-double domain',oracle='79872inputs/479232native comparisons/30normalization cases twice; actual public unpack and independent integer IEEE model; nearest24/53/64',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress434:' not in text
note=('Progress434: actual native packed-float/CRT ldexp/control/frexp/setexp PASS79872inputs/479232comparisons/30normalization cases twice; '
      'complete288instruction433audit. Public1.0 plus independent integer-only IEEE model exact, nearest24/53/64 output hashes identical. '
      'Signed zero, binary32 subnormals/underflow/overflow covered; generic CRT exceptional paths trap. No audit/build/native-test failures. '
      'Primary corrected draft callsites/FWAIT/mutable snapshot provenance before execution. Full unquantization/book root/native power/floor '
      'and shared setup/header/live context remain open. Evidence:Tools/Artifacts/CombatC3Animated/NativeFloatUnpack434Acceptance.json; '
      'Doc/NativeCodecPackedFloats.md. Next native unquantization and full book construction; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped packed float434 evidence published; C3 remains open.")
