"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeBookPower438Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeBookPower438ScalarAlignedCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_BOOK_POWER_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['inputs']==38810 and report['profiles']==16 and report['comparisons']==1241920 and report['auditedInstructions']==1118
    assert len(report['rows'])==16 and all(x['sha256']=='71D945AD02D4686E2846C3782B34E3FBB6626B37A1841388BF88EBD40B3AB14B' for x in report['rows'])
    reports.append(pin(p))
audits=[art/'NativeBookPower437CorrectedAudit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_BOOK_POWER_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeBookPower437.py','Tools/Automation/Generate-NativeBookPower438Headers.py',
    'Tools/Automation/Build-NativeBookPower438.ps1','Tools/Automation/Test-NativeBookPower438.ps1',
    'Tools/Native/CodecOverlapOracle/codec_book_power_oracle.cpp','Doc/NativeCodecBookPower.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeBookPower437Audit/audit.json','NativeBookPower438Compared/repeat-0.stderr.log')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Quantvals tested positive domain only; generic math errors trap; live flags/policy/context unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native maptype1 quantvals power and floor oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete437 math1118instruction audit; seven exact numeric table extents; pinned425/434 helpers',oracle='38810inputs/16profiles/1241920comparisons twice; native/public1.0/independent integer roots; nearest24/53 explicit fixture flags',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress438:' not in text
note=('Progress438: complete native quantvals/power/floor1118instruction audit and owned math oracle PASS38810inputs/16profiles/1241920comparisons twice. '
      'Seven exact table extents, actual425 conversion/initializer and434 control helper, native/public1.0/independent integer-root final values identical. '
      'Explicit nearest24/53 and feature/runtime fixtures; original live policies/context remain unknown. Invalidated six table endpoints and scalar-alignment guard failure retained. '
      'No generic pow-bitexact/full header/shared DSP/audio/Unity/production/C3 claim. Evidence:Tools/Artifacts/CombatC3Animated/NativeBookPower438Acceptance.json; '
      'Doc/NativeCodecBookPower.md. Next full maptype1 construction with larger tables and parsed books; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped book power438 evidence published; C3 remains open.")
