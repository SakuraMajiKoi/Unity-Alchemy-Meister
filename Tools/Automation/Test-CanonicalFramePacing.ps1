param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Requires a fresh evidence directory'}
New-Item -ItemType Directory -Path $output | Out-Null
$measurement=Join-Path $output 'measurement'
New-Item -ItemType Directory -Path $measurement | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected | ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$sources=@('Ported Game/Assets/Editor/CanonicalFramePacingProbe.cs','Ported Game/Assets/Editor/CanonicalProbeFramePacer.cs','Ported Game/Assets/Editor/CanonicalCaptureBandDifferences.cs','Ported Game/Assets/Editor/CanonicalCaptureFrameHash.cs','Tools/Automation/Test-CanonicalFramePacing.ps1','Ported Game/ProjectSettings/ProjectVersion.txt')
$pins=@($sources | ForEach-Object {[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}})
$version=(Get-Content -LiteralPath 'Ported Game/ProjectSettings/ProjectVersion.txt' | Select-String '^m_EditorVersion: (.+)$').Matches[0].Groups[1].Value
if($version -ne '6000.5.8f1'){throw "Unexpected project editor version $version"}
$editor="C:/Program Files/Unity/Hub/Editor/$version/Editor/Unity.exe"
if(-not (Test-Path -LiteralPath $editor)){throw 'Pinned editor unavailable'}
$info=[Diagnostics.ProcessStartInfo]::new($editor)
$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle=[Diagnostics.ProcessWindowStyle]::Hidden
foreach($arg in @('-batchmode','-releaseCodeOptimization','-projectPath',(Join-Path $taskRoot 'Ported Game'),'-executeMethod','Kamidori.Editor.CanonicalFramePacingProbe.Run','-canonicalFramePacingArtifacts',$measurement,'-logFile',(Join-Path $output 'unity.log'))){$info.ArgumentList.Add($arg)}
$status='FAIL';$sw=[Diagnostics.Stopwatch]::StartNew();$process=$null
try{
    $process=[Diagnostics.Process]::Start($info)
    while(-not $process.WaitForExit(1000)){
        $log=Join-Path $output 'unity.log'
        if($sw.Elapsed.TotalSeconds -gt 180 -or ((Test-Path -LiteralPath $log) -and (Get-Item -LiteralPath $log).Length -gt 32MB)){
            $process.Kill($true);$process.WaitForExit();throw 'Owned frame pacing editor exceeded time/log bound'
        }
    }
    $resultPath=Join-Path $measurement 'frame-pacing.json'
    if(-not (Test-Path -LiteralPath $resultPath)){throw "No frame pacing report; exit $($process.ExitCode), inspect retained Unity log"}
    $report=Get-Content -LiteralPath $resultPath -Raw | ConvertFrom-Json
    if($process.ExitCode -ne 0 -or $report.status -ne 'PASS_MEASUREMENT_ONLY'){throw "Frame pacing measurement failed: $($report.failure)"}
    $status='PASS_MEASUREMENT_ONLY'
    $report.samples | ForEach-Object {"$($_.mode): median $([Math]::Round($_.medianMs,3)) ms; max $([Math]::Round($_.maxMs,3)) ms"}
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/save/shipping player changed'}}
    foreach($pin in $pins){if((Get-FileHash -LiteralPath $pin.path).Hash -ne $pin.sha256){throw 'Tested source changed during measurement'}}
    [ordered]@{status=$status;seconds=$sw.Elapsed.TotalSeconds;unityVersion=$version;releaseCodeOptimization=$true;sources=$pins;protectedPaths=$protected;protectedHashes=$before;scope='Synthetic frame-pacing measurement only; no game/VFS/raster/native/player/route acceptance'} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $output 'identity.json')
    if($null -ne $process){$process.Dispose()}
}
