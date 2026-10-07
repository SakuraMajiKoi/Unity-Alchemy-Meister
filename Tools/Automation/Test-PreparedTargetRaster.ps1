param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[switch]$Sampling)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Raster evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Raster probe requires fresh evidence directory'}
New-Item -ItemType Directory -Path $output | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected | ForEach-Object { (Get-FileHash -LiteralPath $_).Hash })
$sourceDll=Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$probeDll=Join-Path $taskRoot 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/sys4_target_raster.dll'
$dllHash=(Get-FileHash -LiteralPath $sourceDll).Hash
if((Get-FileHash -LiteralPath $probeDll).Hash -ne $dllHash){throw 'Probe DLL stale; compile headless project first'}
$info=[Diagnostics.ProcessStartInfo]::new('dotnet')
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
foreach($arg in @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$output,$(if($Sampling){'--prepared-target-sampling'}else{'--prepared-target-raster'}))){$info.ArgumentList.Add($arg)}
$status='FAIL'
try {
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned prepared raster timeout'}
    [IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
    if($process.ExitCode -ne 0){throw 'Prepared raster failed; inspect retained stderr'}
    $report=Get-Content -Raw -LiteralPath (Join-Path $output $(if($Sampling){'prepared-target-sampling.json'}else{'prepared-target-raster.json'})) | ConvertFrom-Json
    if($report.status -ne 'PASS' -or $(if($Sampling){$report.checks -ne 8 -or $report.pixels -ne 262144}else{$report.frames -ne 97 -or $report.repeats -ne 2 -or $report.pixels -ne 6356992})){throw 'Incomplete prepared raster evidence'}
    $status='PASS'
    "PASS: $($report.pixels) exact comparison pixels; prepared backend maximum $($report.maxBackendMs) ms; isolated backend only."
} finally {
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    if((Get-FileHash -LiteralPath $sourceDll).Hash -ne $dllHash -or (Get-FileHash -LiteralPath $probeDll).Hash -ne $dllHash){throw 'Raster binary changed during probe'}
    [ordered]@{status=$status;sampling=[bool]$Sampling;protectedPaths=$protected;protectedHashes=$before;librarySha256=$dllHash;scope=$(if($Sampling){'Owned direct GPU target sampling versus exact scratch-result upload; no shader/queue/video/gameplay FPS acceptance'}else{'Prepared owned D3D9/static retained inputs/isolated range host/bank; no Unity rendering, video timing or gameplay FPS acceptance'})} |
        ConvertTo-Json | Set-Content (Join-Path $output 'identity.json')
}
