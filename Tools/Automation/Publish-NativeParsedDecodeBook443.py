"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeParsedDecodeBook443Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeParsedDecodeBook443Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_PARSED_DECODE_BOOK_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["publicSources"] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==8568 and report['successes']==288 and report['truncatedFailures']==8280
    assert report['decodedBooks']==288 and report['decodedComparedBytes']==82032
    assert report['outputSha256']=='3A4A0292C07F69A41C6CD26C23A60328202FE11C6551A9F7B3BCE6A134A58650'
    reports.append(pin(p))
audits=[art/'NativeStaticBook441Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_STATICBOOK_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativeStaticBook441.py','Tools/Automation/Generate-NativeDecodedBook436Headers.py',
    'Tools/Automation/Build-NativeParsedDecodeBook443.ps1','Tools/Automation/Test-NativeParsedDecodeBook443.ps1',
    'Tools/Native/CodecOverlapOracle/codec_parsed_decode_book_oracle.cpp','Doc/NativeCodecParsedDecodeBooks.md','Tools/Native/CodecOverlapOracle/owned_book_buffer440.h')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[] # No439 failed execution;438 retained failures remain in dependency acceptance.
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Parsed-to-decoded roots only; full header/shared DSP/live math flags unproved",
                 "Native full setup/retirement/live context/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n",encoding="utf-8")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native parsed-to-decoded book ownership composition oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete441 staticbook218instruction audit; frozen404 reader/432 cleanup/438 math',oracle='8568parsercases/288parsed-to-decoded/82032decodedbytes twice; full public graph/arrays/independent packed data;4profiles',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Full native header/setup/decoder lifetime/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress443:' not in text
note=('Progress443: actual native parsed source feeds full native decoded constructor, no public graph substitution. '
      'Two PASS8568parsercases/288parsed-to-decodedbooks/82032decodedbytes, full public52/44-byte object/array/cursor and independent data checks. '
      'Read-only parsed allocations survive decoded retirement; both native allocation graphs then retire once, zero objects, preserve source/guards/FPU controls. '
      'Evidence:Tools/Artifacts/CombatC3Animated/NativeParsedDecodeBook443Acceptance.json; Doc/NativeCodecParsedDecodeBooks.md. '
      'Full header/shared look/DSP/live audio/Unity/C3 still open; next registry-backed setup and decoder construction; factory off.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped parsed decode443 evidence published; C3 remains open.")
