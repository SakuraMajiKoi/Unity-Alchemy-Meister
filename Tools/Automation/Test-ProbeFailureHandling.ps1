param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/ProbeFailureHandling192Verified')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh failure evidence required'}
New-Item -ItemType Directory $output|Out-Null
function Invoke-Owned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet')
    $info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned probe timeout'}
    $result=[ordered]@{exitCode=$process.ExitCode;stdout=$stdout.Result;stderr=$stderr.Result}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$result.stdout)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$result.stderr)
    return $result
}
$protected=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Original Translated Game/age.exe','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$build=Invoke-Owned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
if($build.exitCode -ne 0){throw 'Probe build failed'}
$binary=Join-Path $taskRoot 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'
$controlled=Invoke-Owned @($binary,'--probe-failure-test') 'controlled'
if($controlled.exitCode -ne 1 -or $controlled.stdout -notmatch 'Owned error mode=0x8003' -or $controlled.stderr -notmatch 'FAIL: System.InvalidOperationException: Controlled owned probe failure'){throw 'Controlled exception handling failed'}
$usage=Invoke-Owned @($binary) 'usage'
if($usage.exitCode -ne 1 -or $usage.stderr -notmatch 'FAIL: System.ArgumentException: Usage: CombatBoundaryProbe'){throw 'Argument exception handling failed'}
for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected file changed'}}
[ordered]@{status='PASS';checks=2;errorMode='0x8003';controlledExitCode=$controlled.exitCode;usageExitCode=$usage.exitCode;probeSha256=(Get-FileHash -LiteralPath $binary).Hash;programSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/Program.cs').Hash;safetySha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/ProbeProcessSafety.cs').Hash;protectedHashes=$before}|ConvertTo-Json|Set-Content (Join-Path $output 'result.json')
'PASS: controlled and argument failures logged; clean exit1; current-process error mode verified; protected files unchanged.'
