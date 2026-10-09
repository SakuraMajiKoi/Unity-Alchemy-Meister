"""One-shot scoped CRT initializer/conversion publication; no C3 promotion."""
from pathlib import Path
import hashlib
import json

root = Path.cwd()
art = root / "Tools/Artifacts/CombatC3Animated"
def read(p): return json.loads(p.read_text(encoding="utf-8-sig"))
def pin(p): return dict(path=p.relative_to(root).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper())
manifest = art / "NativeTruncation425Acceptance.json"
assert not manifest.exists(), "Fresh one-shot publication required"
identity_path = art / "NativeTruncation425Compared/identity.json"
identity = read(identity_path)
assert identity["status"] == "PASS_SCOPED_NATIVE_TRUNCATION_ORACLE"
build = read(root / identity["build"]["path"])
for ref in identity["protected"] + [identity["binary"],identity["build"],identity["runner"]] + build["sourcePins"] + build["generatedIncludes"] + build["audits"] + build["acceptances"] + build["responseFiles"]:
    assert pin(root / ref["path"])["sha256"] == ref["sha256"]
reports = []
for repeat in range(2):
    p = identity_path.parent / f"repeat-{repeat}.json"
    report = read(p)
    assert report == identity["reports"][repeat]["result"]
    assert report["samples"] == 90124 and report["nativeCalls"] == 540744 and report["comparisons"] == 1081488
    assert report["initializerCalls"] == 3 and len(report["rows"]) == 6
    reports.append(pin(p))
audits = [art / name for name in ("NativeTruncation424Audit/audit.json","NativeInteger424InitializerAudit/audit.json")]
assert read(audits[0])["status"] == "PASS_STATIC_NATIVE_TRUNCATION_AUDIT"
assert read(audits[1])["status"] == "PASS_STATIC_CRT_SSE_INITIALIZATION"
sources = [root / p for p in (
    "Tools/Automation/Audit-NativeTruncation424.py","Tools/Automation/Audit-NativeTruncationInit424.py",
    "Tools/Automation/Generate-NativeTruncation425Header.py","Tools/Automation/Build-NativeTruncation425.ps1",
    "Tools/Automation/Test-NativeTruncation425.ps1","Tools/Native/CodecOverlapOracle/codec_truncation_oracle.cpp",
    "Doc/NativeCodecTruncation.md")]
static = []
for p in audits: static += [pin(p)] + read(p)["evidence"]
failures = [pin(art / name) for name in ("NativeTruncation425Build/result.json","NativeTruncation425NumericBuild/result.json")]
manifest.write_text(json.dumps(dict(status=identity["status"],scope=identity["scope"],reports=reports,
    regressions=[pin(identity_path),identity["build"],identity["binary"]],static=static,sources=[pin(p) for p in sources],
    protected=identity["protected"],dependencies=build["acceptances"],retainedFailures=failures,productionFactoryInstalled=False,
    limitations=["Explicit profiles and labelled dispatch fixtures; no original live initialization/context",
                 "Bounded CRT helper only; full PCM owner/audio/persistence/Unity/production/C3 open"]),indent=2)+"\n")
p = root / "Doc/ProjectProgress.metadata.json";metadata=read(p)
metadata["boundaries"].append(dict(id="Native CRT truncation and CPU initializer oracle",manifest=manifest.relative_to(root).as_posix(),sha256=pin(manifest)["sha256"].lower(),scope=identity["scope"],
    stages=dict(native="complete424 helper47 and initializer5 instruction audits",oracle="540744 native conversions/1081488 comparisons per repeat twice; host plus rawBOOL fixtures",managed="not exercised",unity="not exercised",production="not integrated",acceptance="open"),
    blockers="Complete PCM owner/native setup/live numeric context/audio/persistence/Unity/C3 open."))
p.write_text(json.dumps(metadata,indent=2)+"\n")
p=root/"Doc/Plan.md";text=p.read_text(encoding="utf-8-sig");marker="Remaining gates, in dependency order:"
assert text.count(marker)==1 and "Progress425:" not in text
note=("Progress425: complete native CRT truncation47instructions/145bytes and separate CPU initializer5instructions/16bytes PASS. "
      "90124samples/540744native calls/1081488 independent comparisons twice; explicit24/53/64 and labelled rawBOOL0/1. "
      "Actual owned host callback reports1; original live startup/flag/profile unobserved. Both precompile pin/schema failures retained; "
      "only unchanged historical370 numeric source/factor reused. Evidence:Tools/Artifacts/CombatC3Animated/NativeTruncation425Acceptance.json; "
      "Doc/NativeCodecTruncation.md. Next complete0046D9F0 PCM owner/clipping/publication audit; native init/live audio/Unity remain open, factory off/C3 open.\n\n")
p.write_text(text.replace(marker,note+marker,1),encoding="utf-8")
print("PASS: scoped CRT425 evidence published; C3 remains open.")
