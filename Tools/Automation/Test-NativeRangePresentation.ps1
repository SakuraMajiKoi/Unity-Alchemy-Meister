param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Range evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Range trace requires fresh evidence directory'}
New-Item -ItemType Directory $output | Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak')
$before=@($protected | ForEach-Object { (Get-FileHash -LiteralPath $_).Hash })
$info=[Diagnostics.ProcessStartInfo]::new('dotnet')
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
foreach($arg in @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,(Join-Path $output 'trace'),'--animated-engage')){$info.ArgumentList.Add($arg)}
$status='FAIL'
try {
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned animated range trace timeout'}
    [IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
    if($process.ExitCode -ne 0){throw 'Animated range trace failed; inspect retained stderr'}
    $captures=Get-Content -Raw -LiteralPath (Join-Path $output 'trace/native-range-presentation-inputs.json') | ConvertFrom-Json
    if($captures.status -ne 'CAPTURED' -or $captures.count -lt 1){throw 'Authored BTL range was not captured'}
    foreach($capture in $captures.captures){
        if($capture.divisionSize -ne 128){throw 'Authored SYSTEM4 division was not initialized'}
        foreach($record in $capture.records){
            $expected=if($record.X -eq 635){4}elseif($record.X -eq 695){2}else{throw 'Authored gauge source crop changed'}
            if($record.divided.Count -ne $expected){throw 'Authored gauge child count differs from native tile geometry'}
        }
    }
    $status='PASS'
    "PASS: $($captures.count) actual authored range captures; native128 child geometry; diagnostic only."
} finally {
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint changed'}}
    [ordered]@{status=$status;protectedHashes=$before;scope='Actual authored producer and immutable divided geometry; not production target pixels, native timing or FPS acceptance'} |
        ConvertTo-Json | Set-Content (Join-Path $output 'identity.json')
}
