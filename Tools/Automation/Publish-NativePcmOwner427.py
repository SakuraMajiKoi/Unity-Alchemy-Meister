"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativePcmOwner427Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativePcmOwner427Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_PCM_OWNER_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report['cases']==936 and report['frames']==412830 and report['clippedCases']==192 and report['eofCases']==6
    assert report['comparedBytes']==9421848 and report['pcmBytes']==1164816 and report['ownerInstructions']==209
    reports.append(pin(p))
audits = [art/'NativePcmOwner426Audit/audit.json']
assert read(audits[0])['status']=='PASS_STATIC_NATIVE_PCM_OWNER_AUDIT'
sources=[root/p for p in ('Tools/Automation/Audit-NativePcmOwner426.py','Tools/Automation/Generate-NativePcmOwner427Headers.py',
    'Tools/Automation/Build-NativePcmOwner427.ps1','Tools/Automation/Test-NativePcmOwner427.ps1',
    'Tools/Native/CodecOverlapOracle/codec_pcm_owner_oracle.cpp','Doc/NativeCodecPcmOwner.md')]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures=[pin(art/'NativePcmOwner427Build/result.json'),pin(art/'NativePcmOwner427Build/failed-oracle427.cpp')]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Synthetic prepared owner and explicit profiles; no native source initialization/live context",
                 "Whole stream integer composition/native setup/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata['boundaries'].append(dict(id='Native complete prepared PCM conversion owner oracle',manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)['sha256'].lower(),scope=identity['scope'],
    stages=dict(native='complete426 owner209 instructions/813bytes',oracle='936prepared/6EOF cases twice; complete owner/interleave/pointer/clip callback model',managed='not exercised',unity='not exercised',production='not integrated',acceptance='open'),
    blockers='Whole stream integer/native setup/live context/audio/persistence/Unity/C3 open.'))
p.write_text(json.dumps(metadata,indent=2)+"\n")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and 'Progress427:' not in text
note=('Progress427: complete209instruction PCM owner with native retrieval/read/truncation/cookie leaves PASS936prepared/6EOF cases twice; '
      '412830frames/192clip cases/9421848compared owner bytes/1164816S16 bytes per run. Whole owner/caps/prior consumption/interleave/pointer publication '
      'and opaque diagnostic ID/sequence/callback order match independent model; alternate source routes trap. Synthetic HasPCM graphs/explicit24/53/64 '
      'and flag0/1 only; native constructors/live context not claimed. Failed SP-register compilation retained. Evidence:Tools/Artifacts/CombatC3Animated/'
      'NativePcmOwner427Acceptance.json; Doc/NativeCodecPcmOwner.md. Next whole integer PCM stream composition, then native initialization/lifetime; factory off/C3 open.\n\n')
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped PCM owner427 evidence published; C3 remains open.")
