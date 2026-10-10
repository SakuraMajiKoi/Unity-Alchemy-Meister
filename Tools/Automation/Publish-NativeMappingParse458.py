"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeMappingParse458Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeMappingParse458CursorCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_MAPPING_PARSE_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==38164 and report['comparedBytes']==88823104
    assert report['outputSha256']=='C9D4CB3AB3FE41F2A8A717440BC813565858374FF1C1BDE8839418808C9BDDC4'
    reports.append(pin(p))
audits=[art/'NativeMappingParse455CorrectedAudit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_MAPPING_PARSE_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeMappingParse455.py','Tools/Automation/Generate-NativeMappingParse458Headers.py','Tools/Automation/Build-NativeMappingParse458.ps1','Tools/Automation/Test-NativeMappingParse458.ps1','Tools/Native/CodecOverlapOracle/codec_mapping_parse_oracle.cpp','Tools/Native/CodecOverlapOracle/public_mapping_parse_fixture.c','Doc/NativeCodecMappingParsing.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeMappingParse455CursorReview/result.json',)]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Valid bounded headers/controlled invalid indices/safe zero-partition floor EOF only; unsafe incomplete headers excluded",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native mapping setup parsing and retirement oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete455 mapping185instruction audit; frozen404 reader/exact native channel-width',oracle='38164cases/294valid/1268invalid/13550EOF-success/23052EOF-null/88823104bytes twice; full public record/cursor and independent packed model;nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress455/458:' not in text
note=('Progress455/458: complete native mapping unpack/free/channel-width185instructions audited. '
      'PASS38164cases/294valid/1268controlled-invalid/13550EOF-success/23052EOF-null/88823104bytes twice nearest24/53. '
      'Full public3208-byte object/reader state and independent packed coupling/mux/submap fields; exact zero/free/guards/source/FPU. '
      'Cursor semantic audit invalidation retained; corrected fresh build matches prior output. EOF success is not valid downstream state. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeMappingParse458Acceptance.json; Doc/NativeCodecMappingParsing.md. '
      'Next full native setup/header cleanup/shared DSP; live audio/Unity/C3 open; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped mapping parsing458 evidence published; C3 remains open.")
