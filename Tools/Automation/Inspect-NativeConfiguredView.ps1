param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
function Invoke-ViewOwned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned view inspector timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "View inspection failed: $Stem"}
}
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
Invoke-ViewOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
Invoke-ViewOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$output,'--native-view-sites') 'inspect'
$report=Get-Content -Raw (Join-Path $output 'native-configured-view-sites.json')|ConvertFrom-Json
if($report.status -ne 'PASS' -or $report.files.Count -ne 2){throw 'Incomplete view inspection'}
for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected input/save changed'}}
[ordered]@{status='PASS';protectedPaths=$protected;protectedHashes=$before;probeSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: numeric view sites only; no future VM execution or protected changes.'
