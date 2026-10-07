param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/TargetDevice193ManagedVerified')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Device evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh device evidence required'}
New-Item -ItemType Directory $output|Out-Null
function Invoke-Owned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
    $process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned managed device timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned managed device failed: $Stem exit$($process.ExitCode)"}
    return $stdout.Result
}
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$null=Invoke-Owned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
$probe=Join-Path $root 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll'
$library=Join-Path $root 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$hash=(Get-FileHash -LiteralPath $library).Hash
foreach($repeat in 0..1){
    $report=(Invoke-Owned @($probe,'--target-device-path',$library) "repeat-$repeat")|ConvertFrom-Json
    if($report.result -ne '0x00000000' -or $report.stage -ne 9 -or $report.architecture -ne 'X64'){throw 'Incomplete device creation'}
    $loaded=@($report.modules|Where-Object {$_.path -eq $library})
    if($loaded.Count -ne 1 -or $loaded[0].sha256 -ne $hash){throw 'Loaded backend identity differs'}
}
for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected file changed'}}
if((Get-FileHash -LiteralPath $library).Hash -ne $hash){throw 'Backend changed during proof'}
[ordered]@{status='PASS';repeats=2;librarySha256=$hash;probeSha256=(Get-FileHash -LiteralPath $probe).Hash;sourceSha256=(Get-FileHash -LiteralPath 'Tools/Probes/CombatBoundaryProbe/TargetDeviceCreationTests.cs').Hash;protectedHashes=$before;scope='Absolute-path managed native-device creation and loaded module identities; no cause claim for earlier transient failure'}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated managed device creation; exact loaded library/driver identities retained; protected files unchanged.'
