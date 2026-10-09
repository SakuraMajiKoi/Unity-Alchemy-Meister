"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeResidueLook448Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeResidueLook448Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_RESIDUE_LOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==2560 and report['comparedBytes']==50790912
    assert report['outputSha256']=='B763E9F291A61EAB5CD31DF799CA9D8FC00A477DF1A057CE7DF07CC2FA870072'
    reports.append(pin(p))
audits=[art/'NativeResidueLook447Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_RESIDUE_LOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeResidueLook447.py','Tools/Automation/Generate-NativeBookPower438Headers.py',
    'Tools/Automation/Build-NativeResidueLook448.ps1','Tools/Automation/Test-NativeResidueLook448.ps1',
    'Tools/Native/CodecOverlapOracle/codec_residue_lookup_oracle.cpp','Doc/NativeCodecResidueLookup.md','Tools/Native/CodecOverlapOracle/public_residue_lookup_fixture.c','Doc/NativeCodecSetupOwners.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeResidueLook447CountRejected/result.json',)]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Bounded positive partitions/dimensions and valid booklist only; parsed residue/shared DSP/live registry unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native common residue lookup and nested retirement oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete447 residue lookup/free207instruction audit; frozen438 power/floor and425 truncation',oracle='2560cases/1505344decode rows/50790912bytes twice; native/public1.0/independent integer power/radix/bookbits/free order;16 profiles',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress446:' not in text
note=('Progress447/448: common native residue lookup/nested retirement207instructions fully audited. '
      'PASS2560cases/1505344decode rows/50790912bytes twice across16 precision/dispatch/runtime fixtures. '
      'Full public44-byte lookup and all stage/radix rows; independent integer power/bookbits/radix/allocation/free order. '
      'Borrowed setup/books remain readonly; exact nested retirement zeroes44 then frees. Static branch census failure retained. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeResidueLook448Acceptance.json; Doc/NativeCodecResidueLookup.md. '
      'Parsed headers/full shared DSP/live audio/Unity/C3 unproved; next floor0 lookup and native setup/header composition; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped residue lookup448 evidence published; C3 remains open.")
