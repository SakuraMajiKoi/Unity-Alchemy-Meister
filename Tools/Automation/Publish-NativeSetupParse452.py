"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeSetupParse452Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeSetupParse452HeaderCompared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_SETUP_PARSE_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==5544 and report['comparedBytes']==8768880
    assert report['outputSha256']=='4C7A595FAB4246A5E62037041883CE7CF07092D65671399F2CA1B39BFF09F9FC'
    reports.append(pin(p))
audits=[art/'NativeResidueParse449ClosedAudit/audit.json',art/'NativeFloorParse451ClosedAudit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_RESIDUE_PARSE_AUDIT' and read(audits[1])['status']=='PASS_STATIC_NATIVE_FLOOR_PARSE_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeResidueParse449.py','Tools/Automation/Audit-NativeFloorParse451.py','Tools/Automation/Generate-NativeSetupParse452Headers.py','Tools/Automation/Build-NativeSetupParse452.ps1','Tools/Automation/Test-NativeSetupParse452.ps1','Tools/Native/CodecOverlapOracle/codec_setup_parse_oracle.cpp','Tools/Native/CodecOverlapOracle/public_setup_parse_fixture.c','Doc/NativeCodecSetupParsing.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeSetupParse452Build/x86/build.stdout.log','NativeSetupParse452Compared/start-failure.json')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Valid bounded headers/controlled invalid indices/safe zero-partition floor EOF only; unsafe incomplete headers excluded",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native floor1 and residue setup parsing and retirement oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete449 residue146instruction and451 floor197instruction audits; frozen404 reader',oracle='5544cases/2094valid/1722invalid/1728safe EOF/8768880bytes twice; full public record/cursor and independent packed model;nearest24,53',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress449/451/452:' not in text
note=('Progress449/451/452: actual floor1/residue unpack/popcount/free_info343instructions audited. '
      'PASS5544cases/2094valid/1722controlled-invalid/1728safe zero-partition EOF/8768880bytes twice nearest24/53. '
      'Full public1120/1812-byte record/cursor and independent packed class/stage/post/book fields; exact zero/free/guards/source/FPU. '
      'Unsafe malformed/EOF graphs excluded; parser success is not valid lookup. Compile and pre-execution elevation failures retained. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeSetupParse452Acceptance.json; Doc/NativeCodecSetupParsing.md. '
      'Next parsed-to-look native composition then complete header/shared DSP; live audio/Unity/C3 still open; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped setup parsing452 evidence published; C3 remains open.")
