param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2j/Verified/FinalExchange')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Exchange output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh exchange evidence directory required'}
New-Item -ItemType Directory -Force $output|Out-Null
function Invoke-ExchangeOwned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new('dotnet');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned exchange probe timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Exchange probe failed: $Stem"}
}
$protectedPaths=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Tools/Artifacts/CombatC2j/Verified/CallerObserved/TraceFinal/exchange-calculation-input.json')
$protectedHashes=@($protectedPaths|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
Invoke-ExchangeOwned @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'build'
foreach($repeat in 0..1) {
    $destination=Join-Path $output "repeat-$repeat"
    Invoke-ExchangeOwned @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--exchange-fixture') "repeat-$repeat"
    Get-Content -LiteralPath (Join-Path $destination 'result.txt')
}
$firstHash=(Get-FileHash -LiteralPath (Join-Path $output 'repeat-0/exchange-fixture.json')).Hash
if($firstHash -ne (Get-FileHash -LiteralPath (Join-Path $output 'repeat-1/exchange-fixture.json')).Hash){throw 'Repeated exchange fixture differs'}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
[ordered]@{status='PASS';fixtureSha256=$firstHash;repeated='byte-identical';protectedHashes=$protectedHashes;shippingAssemblySha256=(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll').Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated numeric exchange, branch/passive/resource bounds and unchanged protected inputs/saves.'|Set-Content (Join-Path $output 'result.txt')
Get-Content -LiteralPath (Join-Path $output 'result.txt')
