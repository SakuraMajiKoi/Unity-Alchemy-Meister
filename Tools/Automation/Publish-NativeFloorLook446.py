"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeFloorLook446Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeFloorLook446PublicCCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_FLOOR_LOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==3072 and report['comparedBytes']==8060928
    assert report['outputSha256']=='3B8A5BBC37CE6B7481243B92D9B9A5B8CEDC4281CAD3C5F997A8BE288F5B8149'
    reports.append(pin(p))
audits=[art/'NativeFloorLook445Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_FLOOR_LOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeFloorLook445.py','Tools/Automation/Generate-NativeBookPower438Headers.py',
    'Tools/Automation/Build-NativeFloorLook446.ps1','Tools/Automation/Test-NativeFloorLook446.ps1',
    'Tools/Native/CodecOverlapOracle/codec_floor_lookup_oracle.cpp','Doc/NativeCodecFloorLookup.md','Tools/Native/CodecOverlapOracle/public_floor_lookup_fixture.c','Doc/NativeCodecSetupOwners.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeFloorLook445CursorRejected/result.json','NativeFloorLook446Build/x86/build.stdout.log')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Valid unique floor posts only; native CRT sort/parsed floor/shared DSP/live registry unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native floor1 lookup comparator and retirement oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete445 floor lookup/comparator/free200instruction audit; guarded multiplier dispatch',oracle='3072cases/8060928bytes twice; native/public1.0/independent sort/reverse/neighbor/quant models',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress446:' not in text
note=('Progress444/445/446: native registry distinguishes mapping free_info from look; floor1 lookup/comparator/retirement200instructions fully audited. '
      'PASS3072cases/8060928bytes twice; posts2..65/mult1..4/ranges64,256,2048/varied partitions and order, whole public bytes plus independent sort/reverse/neighbor/count/quant checks. '
      'Exact guarded multiplier table/typed unique qsort/source immutability/zero-before-free/null retirement; static cursor and public C-header build failures retained. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeFloorLook446Acceptance.json; Doc/NativeCodecFloorLookup.md. '
      'No native parsed floor/shared DSP/audio/Unity/C3 acceptance; next common residue lookup/math/retirement then complete setup; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped floor lookup446 evidence published; C3 remains open.")
