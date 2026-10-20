"""Select the tested owned helper for future editor runs; preserve prior fixture."""
from pathlib import Path
import hashlib,json,uuid
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';out=a/('CodexMovieTiming547FixtureSelection-'+uuid.uuid4().hex);out.mkdir()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
old='NativeMovieControls172/Native/x86/movie_graph_probe.exe';new='NativeMovieTiming547C/Native/x86/movie_graph_probe.exe'
helper=a/'NativeMovieTiming547C/Native/x86/movie_graph_probe.exe';assert sha(helper)=='1457c48ceac1caa09812a5f9d09c28991ecb4347ac1c8b3da36fed43a4a5c1cb'
paths=['Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs','Tools/Automation/Test-UnityCanonicalSession533.ps1']
identities=[]
for name in paths:
    p=r/name;data=p.read_bytes();(out/p.name).write_bytes(data);text=data.decode('utf-8');assert text.count(old)==1,name
    text=text.replace(old,new)
    if p.suffix=='.cs':
        text=text.replace('(NativeMovieControls172; the StreamingAssets helper\'s identity is unverified), clock origin 1000 held during cold preparation, and a 16 ms host pacing between',"(NativeMovieTiming547C; KMB5 timing diagnostics; StreamingAssets helper identity unverified), clock origin 1000 held during cold preparation, and actual60Hz deadlines between")
        text=text.replace("// frame starts (the probe's Sleep(16); native pacing is unrecovered). Metadata only: no frame readback, capture or protected content.","// frame starts (missed slots skip, unpaced D5 rebases; native parity remains open). Battle capture is opt-in and game-owned; protected content stays excluded.")
        assert text.count('cold preparation, 16 ms host pacing.')==1
        text=text.replace('cold preparation, 16 ms host pacing.','cold preparation, actual60Hz editor deadlines with skipped late slots/unpaced rebase.')
    else:
        anchor="'Ported Game/Assets/Scripts/Sys4PreparedBattleMovieRuntime.cs',"
        assert text.count(anchor)==1
        text=text.replace(anchor,anchor+"'Ported Game/Assets/Scripts/Sys4NativeMovieBridgeProbe.cs','Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs',")
    p.write_bytes(text.encode('utf-8'));identities.append(dict(path=name,beforeSha256=hashlib.sha256(data).hexdigest(),afterSha256=sha(p)))
with (out/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='FUTURE_EDITOR_FIXTURE_SELECTED_NOT_UNITY_TESTED',sources=identities,helperSha256=sha(helper),scope='No shipping helper/player overwrite; helper passed39 ordinary transport checks, but Unity/runtime timing must still be measured on a frozen build.'),f,indent=2)
print(out.relative_to(r))
