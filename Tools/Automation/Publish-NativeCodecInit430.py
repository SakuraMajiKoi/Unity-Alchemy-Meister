"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeCodecInit430Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeCodecInit430Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_CODEC_INIT_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['infoCases']==32 and report['commentCases']==16 and report['blockCases']==16 and report['modeCases']==65588
    assert report['comparedBytes']==326480 and report['auditedInstructions']==92
    reports.append(pin(p))
audits=[art/'NativeCodecInit429Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_CODEC_INIT_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeCodecInit429.py','Tools/Automation/Generate-NativeCodecInit430Headers.py',
    'Tools/Automation/Build-NativeCodecInit430.ps1','Tools/Automation/Test-NativeCodecInit430.ps1',
    'Tools/Native/CodecOverlapOracle/codec_init_oracle.cpp','Doc/NativeCodecInitialization.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/p) for p in ('NativeCodecInit429Rejected/result.json','NativeCodecInit429FstpRejected/result.json','NativeCodecInit429WhitespaceRejected/result.json')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Primitive initialization only; parsed setup/shared synthesis initialization and source lifetimes unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native primitive codec constructors and mode oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete429 five-function92instruction audit; shared wrapper static only',oracle='32info/16comment/16block/65588mode cases twice against public and byte/bit models',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress430:' not in text
note=('Progress430: native primitive info/comment/decoder-block/mode initialization PASS32/16/16/65588 cases twice; '
      'complete92instruction audit and326480compared bytes per run. Real public initialization plus independent byte/bit '
      'models; guarded owned calloc/memset and labelled NULL response only. Shared initializer wrapper customEBX ABI '
      'recovered, still statically audited/unexecuted; full parsed setup/book/floor/residue initialization unproved. Three '
      'static address/FSTPmetadata/whitespace failures retained. Evidence:Tools/Artifacts/CombatC3Animated/NativeCodecInit430Acceptance.json; '
      'Doc/NativeCodecInitialization.md. Next decode-book construction and canonical-code/unquantization/destruction closure; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped codec init430 evidence published; C3 remains open.")
