param([switch]$BuildPlayer,[switch]$SkipBuild,[switch]$CanonicalMovieProbe,[switch]$RetainedMovieProbe,[switch]$CanonicalSurfaceProbe,[switch]$TimedCallbacks,[string[]]$PlayerModes = @('Forecast','Load'),
    [string]$ArtifactDirectory = 'Tools/Artifacts/CombatC2b',
    [string]$CanonicalMovieOracle = 'Tools/Artifacts/CombatC2f3/DecoderRegression/canonical-copy.json',
    [string]$ControlBridgeOracle = 'Tools/Artifacts/CombatC2f4e9/FirstCallback/Headless/control-bridge.json',
    [string]$MovieAudioOracle = 'Tools/Artifacts/CombatC2g/Final/Audio/x86-0/trace.json',
    [string]$NativeCapturedManifest,
    [string]$NativeBridgeDirectory='Tools/Artifacts/CombatC2f4e3/Final/Native',
    [string]$MovieEntryFixture,
    [string]$NativeMovieDirectory = 'Tools/Artifacts/CombatC2e/Native')
$ErrorActionPreference = 'Stop'
$taskRoot = (Get-Location).Path
$artifactRoot = Join-Path $taskRoot $ArtifactDirectory
function Invoke-Owned([string]$Executable,[string[]]$Arguments,[int]$TimeoutSeconds,[string]$OutputStem) {
    [System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($OutputStem)) | Out-Null
    $info = [System.Diagnostics.ProcessStartInfo]::new()
    $info.FileName = $Executable
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    foreach ($argument in $Arguments) { $info.ArgumentList.Add($argument) }
    $owned = [System.Diagnostics.Process]::Start($info)
    $stdout = $owned.StandardOutput.ReadToEndAsync()
    $stderr = $owned.StandardError.ReadToEndAsync()
    if (-not $owned.WaitForExit($TimeoutSeconds*1000)) { $owned.Kill($true); throw "Owned process timed out: $Executable" }
    [System.IO.File]::WriteAllText("$OutputStem.stdout.log",$stdout.Result)
    [System.IO.File]::WriteAllText("$OutputStem.stderr.log",$stderr.Result)
    if ($owned.ExitCode -ne 0) { throw "Owned process exit $($owned.ExitCode): $OutputStem" }
}
if ($TimedCallbacks) {
    Invoke-Owned 'dotnet' @('run','--no-restore','--project','Tools/Probes/CombatBoundaryProbe','--',
        $taskRoot,$artifactRoot,'--timed') 180 (Join-Path $artifactRoot 'probe')
    Get-Content (Join-Path $artifactRoot 'probe.stdout.log')
    exit
}
if (-not $BuildPlayer) {
    foreach ($mode in @('engage','cancel')) {
        $directory = Join-Path $artifactRoot $(if ($mode -eq 'engage') { 'TraceFinal' } else { 'CancelRegression' })
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',
            $taskRoot,$directory,"--$mode") 180 (Join-Path $directory 'probe')
        Get-Content (Join-Path $directory 'result.txt')
    }
    exit
}
$editor = 'C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
$project = Join-Path $taskRoot 'Ported Game'
$playerRoot = Join-Path $artifactRoot 'Player'
$buildLog = Join-Path $playerRoot 'build.log'
$player = Join-Path $project 'Build/KamidoriPort.exe'
$assembly = Join-Path $project 'Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll'
if (-not $SkipBuild) {
    $buildStarted = [DateTime]::UtcNow
    Invoke-Owned $editor @('-batchmode','-quit','-accept-apiupdate','-projectPath',$project,
        '-executeMethod','Kamidori.Editor.BuildAutomation.BuildWindowsTitleSlice','-logFile',$buildLog) 300 (Join-Path $playerRoot 'build')
    if ((Get-Item -LiteralPath $assembly).LastWriteTimeUtc -lt $buildStarted) { throw 'Build assembly timestamp predates build.' }
    $identity = [ordered]@{ editor='6000.5.8f1'; assembly_sha256=(Get-FileHash -LiteralPath $assembly).Hash;
        assembly_utc=(Get-Item -LiteralPath $assembly).LastWriteTimeUtc.ToString('O') }
    $identity | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $playerRoot 'identity.json')
} else {
    $identity = Get-Content (Join-Path $playerRoot 'identity.json') -Raw | ConvertFrom-Json
    if ((Get-FileHash -LiteralPath $assembly).Hash -ne $identity.assembly_sha256) { throw 'Player assembly changed.' }
}
foreach ($mode in $PlayerModes) {
    $directory = Join-Path $playerRoot $mode
    [System.IO.Directory]::CreateDirectory($directory) | Out-Null
    $result = Join-Path $directory 'result.txt'
    $arguments = @('-batchmode','-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720',
        '-logFile',(Join-Path $directory 'Player.log'),'--game-data',(Join-Path $project 'Original Game'),
        '--test-result',$result)
    if ($mode -eq 'Forecast') {
        $arguments += @('--workspace-path-probe','--combat-forecast-probe','--combat-cancel-probe','--combat-display-clock-probe',
            '--snapshot',(Join-Path $directory 'forecast.png'))
    } elseif ($mode -in 'Movie','Decoder','Bridge','BridgeControls','BridgeAudio') {
        $fixture = if ($MovieEntryFixture) { $MovieEntryFixture } else { Join-Path $artifactRoot 'TraceFinal/engage-boundary.json' }
        $movieEntry = (Get-Content $fixture -Raw | ConvertFrom-Json).movieEntry
        if (-not $movieEntry -or -not $movieEntry.hasSurface) { throw 'Movie entry fixture missing.' }
        $probe = if ($mode -in 'Bridge','BridgeControls','BridgeAudio') {'--combat-native-movie-bridge-probe'} elseif ($mode -eq 'Decoder') { '--combat-movie-decoder-probe' } else { '--combat-movie-prepare-probe' }
        $arguments += @($probe,'--movie-probe-resource',"$($movieEntry.resource)",
            '--movie-probe-sha256',"$($movieEntry.asset.sha256)")
        if ($mode -eq 'Decoder') { $arguments += @('--movie-probe-native',(Resolve-Path $NativeMovieDirectory).Path) }
        if($mode -in 'Bridge','BridgeControls','BridgeAudio') {
            if($mode -eq 'BridgeAudio'){$arguments+='--movie-probe-audio-controls'}
            if($mode -eq 'BridgeControls'){$controlOracle=Get-Content $ControlBridgeOracle -Raw|ConvertFrom-Json
                $arguments+=@('--movie-probe-controls','--movie-probe-seek-first-sha256',$controlOracle.passes[1].first)}
            if($CanonicalSurfaceProbe){$arguments+='--movie-probe-canonical-surface'}
            $executable=(Resolve-Path (Join-Path $NativeBridgeDirectory 'x86/movie_graph_probe.exe')).Path
            $oracle=Get-Content (Join-Path $taskRoot $CanonicalMovieOracle) -Raw|ConvertFrom-Json
            if($oracle[0].width -ne $movieEntry.texture.Width -or $oracle[0].height -ne $movieEntry.texture.Height){throw 'Native first oracle dimensions differ'}
            $arguments += @('--movie-probe-bridge-executable',$executable,'--movie-probe-bridge-sha256',(Get-FileHash -LiteralPath $executable).Hash,
                '--movie-probe-canonical-width',"$($movieEntry.texture.Width)",'--movie-probe-canonical-height',"$($movieEntry.texture.Height)",
                '--movie-probe-surface',"$($movieEntry.surface)",'--movie-probe-first-frame-sha256',$oracle[0].sha256)
        }
        if ($mode -eq 'Decoder' -and $CanonicalMovieProbe) {
            if($NativeCapturedManifest) {
                if($RetainedMovieProbe){throw 'Native capture replay and FFmpeg retained preparation are separate proofs'}
                $manifestPath=(Resolve-Path $NativeCapturedManifest).Path
                $manifest=Get-Content $manifestPath -Raw|ConvertFrom-Json
                if($manifest.architecture -ne 'x86' -or $manifest.sourceSha256 -ne $movieEntry.asset.sha256 -or $manifest.surface -ne $movieEntry.surface -or $manifest.width -ne $movieEntry.texture.Width -or $manifest.height -ne $movieEntry.texture.Height){throw 'Native capture source/surface identity differs'}
                $playerManifest=[IO.Path]::ChangeExtension($manifestPath,'.tsv')
                @('native-callback-replay-v1',(@($manifest.sourceSha256,$manifest.architecture,$manifest.width,$manifest.height,$manifest.surface)-join "`t"),$manifest.scope)+@($manifest.frames|ForEach-Object {@($_.file,$_.sha256,$_.start100ns)-join "`t"})|Set-Content -LiteralPath $playerManifest
                $arguments += @('--movie-probe-captured-manifest',$playerManifest,'--movie-probe-surface',"$($movieEntry.surface)")
                $oracle=@([pscustomobject]@{width=$manifest.width;height=$manifest.height;sha256=$manifest.frames[0].sha256})
            } else {
            $oracle=Get-Content (Join-Path $taskRoot $CanonicalMovieOracle) -Raw|ConvertFrom-Json
            }
            if($oracle[0].width -ne $movieEntry.texture.Width -or $oracle[0].height -ne $movieEntry.texture.Height){throw 'Canonical oracle dimensions differ'}
            $arguments += @('--movie-probe-canonical-width',"$($movieEntry.texture.Width)",'--movie-probe-canonical-height',"$($movieEntry.texture.Height)",
                '--movie-probe-first-frame-sha256',$oracle[0].sha256)
            if($RetainedMovieProbe){$arguments += @('--movie-probe-retained-frames','--movie-probe-surface',"$($movieEntry.surface)")}
        }
    } elseif ($mode -eq 'MovieAudioPolicy') {
        $nativeAudioTrace=(Resolve-Path $MovieAudioOracle).Path
        $audioRows=(Get-Content -LiteralPath $nativeAudioTrace -Raw|ConvertFrom-Json).attenuation
        if($audioRows.Count -ne 10004){throw 'Native audio oracle incomplete'}
        $numericOracle=Join-Path $directory 'numeric-oracle.tsv'
        $oracleLines=@('movie-audio-oracle-v1')+@($audioRows|ForEach-Object {"$($_.raw)`t$($_.attenuation)"})
        [IO.File]::WriteAllLines($numericOracle,$oracleLines)
        [ordered]@{nativeTraceSha256=(Get-FileHash -LiteralPath $nativeAudioTrace).Hash;numericOracleSha256=(Get-FileHash -LiteralPath $numericOracle).Hash}|ConvertTo-Json|Set-Content (Join-Path $directory 'oracle-identity.json')
        $arguments += @('--combat-movie-audio-policy-probe','--movie-audio-oracle',$numericOracle,
            '--movie-audio-oracle-sha256',(Get-FileHash -LiteralPath $numericOracle).Hash)
    } elseif ($mode -eq 'Audio') { $arguments += '--combat-audio-probe' }
    else { $arguments += '--workspace-load-probe' }
    Invoke-Owned $player $arguments 60 (Join-Path $directory 'run')
    if ((Get-Content -LiteralPath $result -TotalCount 1) -ne 'PASS') { throw "Player test failed: $result" }
    Get-Content -LiteralPath $result
}
