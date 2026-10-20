"""Apply reviewed, owned C020 telemetry candidates with byte-identity gates."""
from pathlib import Path
import hashlib, json, uuid, datetime, subprocess, sys
r=Path.cwd(); a=r/'Tools/Artifacts/CombatC3Animated'
def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,x):
    with p.open('x',encoding='utf-8') as f: json.dump(x,f,indent=2);f.write('\n')
def pin(p,scope): return dict(path=p.relative_to(r).as_posix(),sha256=digest(p),scope=scope)
ident='codex-response-'+uuid.uuid4().hex
record=dict(schema=1,id=ident,author='codex',kind='response',created_utc=datetime.datetime.now(datetime.timezone.utc).isoformat().replace('+00:00','Z'),request_id='claude-request-a14fc76794724d6683426940be255cfb',disposition='partial',
    answer='C020 coverage continues. Published546 actual60Hz driver cadence: median16.6666ms, canonical compact route/frame ledger pass, gated maximum25.6239ms. Native comparison remains DIFFERENT at dim/cards and counter/hit2; cadence-only explanation is insufficient. Threshold sensitivity did not move the prior anchors. Prioritize exact resolved BTL identity/authored dispatch clocks and FB012 split telemetry, then FB006. No unchanged route replay or acceptance promotion.',
    verification_scope='546A41checks38actualtimestamps;546B258Unity syntheticchecks;546C245capture samples,31over-target observations ledgered. Sources frozen and matched at publication; exact immutable manifest retains provenance and failure IDs. Progress regenerated and checked.',
    unknowns='Native compact event cause/parameter dependence, effective input identity in historical runs, FB012 acknowledged Run/queue/host split, FB006 and remaining C3 production/player/persistence/manual gates. A delegated duplicate launch was refused before Unity by fresh-directory admission; retained separately from platform restrictions. C3 remains open/C4 gated.',
    evidence=[pin(a/'CodexFramePacing546Manifest.json','Scoped cadence proofs, native timing mismatches, source/report identities, preserved failures and acceptance limits.')])
draft=r/'Doc/AgentCoordination'/('codex-draft-'+uuid.uuid4().hex+'.json');save(draft,record)
subprocess.run([sys.executable,str(r/'Doc/AgentCoordination/exchange.py'),'publish','--owner','codex','--record',str(draft)],check=True)
d=a/'CodexMovieTelemetryDesign-e3fe75f474994b98a945f0eaa9f5e517'
items=json.loads((d/'candidateSources/manifest.json').read_text(encoding='utf-8'))['sources']
items.append(json.loads((d/'candidateSources/transport-test-provenance.json').read_text(encoding='utf-8')))
extra=[('Sys4MovieControlTiming.cs.candidate','6f42ac864f25bdf36305ee08bf1f332ef3e2fa3038a62f6b5680c15722910a24'),('TimingParserProgram.cs.candidate','81c6d7edbf598832da272330ace0d68828b8ff8064b7a2d43727f77163b45437')]
for x in items:
    assert digest(r/x['path'])==x['beforeSha256'],x['path']
    assert digest(r/x['candidate'])==x['candidateSha256'],x['candidate']
for name,h in extra: assert digest(d/name)==h,name
parser=r/'Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs'
probe=r/'Tools/Probes/NativeMovieTimingProbe'
assert not parser.exists() and not probe.exists()
before=a/('CodexMovieTiming547Integration-'+uuid.uuid4().hex);before.mkdir()
save(before/'review.json',dict(status='SOURCE_REVIEW_PASS_NOT_EXECUTION',reviewer='/root/movie_timing_protocol_review',method='Focused source/ABI/knownness/call-order/ownership review; primary verifies exact reviewed candidate identities before apply.',limits='No compile, execution, latency or native parity proof.',sources=items,parser=[dict(path=n,sha256=h) for n,h in extra]))
for x in items:
    target=r/x['path'];out=before/'before'/x['path'];out.parent.mkdir(parents=True,exist_ok=True);out.write_bytes(target.read_bytes())
for x in items: (r/x['path']).write_bytes((r/x['candidate']).read_bytes())
with parser.open('xb') as f:f.write((d/extra[0][0]).read_bytes())
probe.mkdir()
(probe/'Program.cs').write_bytes((d/extra[1][0]).read_bytes())
(probe/'global.json').write_bytes((r/'Tools/Probes/CanonicalCaptureHashProbe/global.json').read_bytes())
(probe/'NuGet.Config').write_bytes((r/'Tools/Probes/CanonicalCaptureHashProbe/NuGet.Config').read_bytes())
(probe/'NativeMovieTimingProbe.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>enable</Nullable><ImplicitUsings>enable</ImplicitUsings></PropertyGroup>
  <ItemGroup><Compile Include="../../../Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs" Link="Sys4MovieControlTiming.cs" /></ItemGroup>
</Project>
''',encoding='utf-8')
save(before/'result.json',dict(status='APPLIED_REVIEWED_SOURCE_NOT_BUILT',response=ident,sources=[pin(r/x['path'],'Exact reviewed candidate applied; original bytes retained.') for x in items]+[pin(parser,'New diagnostic parser; null means legacy unknown.')],next='Build/test exact parser and fresh owned native helper before integration; no shipping helper overwrite.'))
print(before.relative_to(r))
