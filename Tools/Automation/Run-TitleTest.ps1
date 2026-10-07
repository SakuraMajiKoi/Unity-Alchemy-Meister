param(
    [Parameter(Mandatory = $true)] [string] $Player,
    [string] $GameData,
    [Parameter(Mandatory = $true)] [string] $Artifacts,
    [ValidateRange(1, 600)] [int] $TimeoutSeconds = 120
)

$ErrorActionPreference = 'Stop'
$playerPath = (Resolve-Path -LiteralPath $Player).Path
$artifactPath = [System.IO.Path]::GetFullPath($Artifacts)
[System.IO.Directory]::CreateDirectory($artifactPath) | Out-Null
$snapshotPath = [System.IO.Path]::Combine($artifactPath, 'title-screen.png')
$resultPath = [System.IO.Path]::Combine($artifactPath, 'title-screen.result.txt')
$logPath = [System.IO.Path]::Combine($artifactPath, 'title-screen.log')
$hashPath = [System.IO.Path]::Combine($artifactPath, 'title-screen.sha256')
$priorHash = if (Test-Path -LiteralPath $snapshotPath) {
    (Get-FileHash -LiteralPath $snapshotPath -Algorithm SHA256).Hash
} else { $null }
$arguments = @(
    '-batchmode',
    '-force-d3d11',
    '-screen-fullscreen', '0',
    '-screen-width', '1280',
    '-screen-height', '720',
    '-logFile', $logPath,
    '--title-test',
    '--snapshot', $snapshotPath,
    '--test-result', $resultPath
)
if (-not [string]::IsNullOrWhiteSpace($GameData)) {
    $gameDataPath = (Resolve-Path -LiteralPath $GameData).Path
    $arguments += @('--game-data', $gameDataPath)
}

$startInfo = [System.Diagnostics.ProcessStartInfo]::new()
$startInfo.FileName = $playerPath
$startInfo.UseShellExecute = $false
$startInfo.CreateNoWindow = $true
foreach ($argument in $arguments) {
    $startInfo.ArgumentList.Add($argument)
}
$process = [System.Diagnostics.Process]::Start($startInfo)
if (-not $process.WaitForExit($TimeoutSeconds * 1000)) {
    Stop-Process -Id $process.Id -Force
    throw "Title test timed out after $TimeoutSeconds seconds. Owned player process stopped. See $logPath"
}
if (-not (Test-Path -LiteralPath $resultPath)) {
    throw "Title test produced no result file. Exit code: $($process.ExitCode). See $logPath"
}
$result = Get-Content -LiteralPath $resultPath
if ($process.ExitCode -ne 0 -or $result[0] -ne 'PASS') {
    throw "Title test failed. Exit code: $($process.ExitCode). Result: $($result -join '; ')"
}
$currentHash = (Get-FileHash -LiteralPath $snapshotPath -Algorithm SHA256).Hash
Set-Content -LiteralPath $hashPath -Value $currentHash -Encoding ascii
$result
"snapshot_sha256=$currentHash"
"snapshot_changed=$($null -eq $priorHash -or $priorHash -ne $currentHash)"
