param([Parameter(Mandatory=$true)][string]$PreparedDirectory,
      [Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
$prepared=[IO.Path]::GetFullPath((Join-Path $root $PreparedDirectory));$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $prepared.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or-not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned Tools/Artifacts evidence required'}
$build=Get-Content -LiteralPath (Join-Path $prepared 'identity.json') -Raw|ConvertFrom-Json
if($build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'){throw 'Successful exact build required'}
$binary=Join-Path $root $build.binary.path
if((Get-FileHash -LiteralPath $binary).Hash -ne $build.binary.sha256-or(Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne ([DateTime]$build.binary.writtenUtc).ToUniversalTime().Ticks){throw 'Exact binary changed'}
$pins=@($build.sourcePins)+@($build.generatedIncludes)+@($build.responseFiles)+@($build.audits)+@($build.acceptances)+@($build.protected)
foreach($ref in $pins){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed reviewed dependency: $($ref.path)"}}
New-Item -ItemType Directory -Path $output|Out-Null
$reports=@()
for($repeat=0;$repeat -lt 2;$repeat++){
    $info=[Diagnostics.ProcessStartInfo]::new($binary);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;$info.ArgumentList.Add((Join-Path $root 'Original Translated Game/age.exe'))
    $timer=[Diagnostics.Stopwatch]::StartNew();$process=[Diagnostics.Process]::Start($info)
    $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$timedOut=-not $process.WaitForExit(60000)
    if($timedOut){$process.Kill($true);$process.WaitForExit()};$timer.Stop()
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.stderr.log"),$stderr.Result)
    [ordered]@{exitCode=$process.ExitCode;timedOut=$timedOut;seconds=$timer.Elapsed.TotalSeconds;binary=$build.binary}|ConvertTo-Json -Depth 4|Set-Content -LiteralPath (Join-Path $output "repeat-$repeat.process.json")
    if($timedOut-or$process.ExitCode -ne 0){throw "Owned native CRT helper failed: repeat-$repeat exit$($process.ExitCode); evidence retained"}
    $result=$stdout.Result|ConvertFrom-Json
    if($result.status -ne 'PASS_SCOPED_NATIVE_TRUNCATION_ORACLE'-or$result.samples -ne 90124-or$result.nativeCalls -ne 540744-or$result.comparisons -ne 1081488-or$result.initializerCalls -ne 3-or$result.helperInstructions -ne 47-or$result.helperBytes -ne 145-or$result.initializerBytes -ne 16-or$result.hostRawBool -eq 0-or$result.rows.Count -ne 6){throw 'Incomplete scoped CRT oracle'}
    for($i=0;$i -lt 6;$i++){
        $row=$result.rows[$i]
        if($row.bits -ne @(24,53,64)[$i%3]-or$row.fixtureRawFlag -ne [int][Math]::Floor($i/3)-or$row.sha256 -notmatch '^[0-9A-F]{64}$'){throw 'Unexpected numeric profile provenance'}
        if($i -ge 3-and$row.sha256 -ne $result.rows[$i-3].sha256){throw 'Branch raw integer bytes differ'}
    }
    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result);$reports+=@{result=$result;seconds=$timer.Elapsed.TotalSeconds}
}
if(($reports[0].result|ConvertTo-Json -Depth 5 -Compress) -ne ($reports[1].result|ConvertTo-Json -Depth 5 -Compress)){throw 'Nondeterministic oracle report'}
foreach($ref in $pins+@($build.binary)){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw 'Evidence changed during test'}}
[ordered]@{status='PASS_SCOPED_NATIVE_TRUNCATION_ORACLE';reports=$reports;binary=$build.binary;build=@{path=(Join-Path $prepared 'identity.json').Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath (Join-Path $prepared 'identity.json')).Hash};runner=@{path='Tools/Automation/Test-NativeTruncation425.ps1';sha256=(Get-FileHash -LiteralPath 'Tools/Automation/Test-NativeTruncation425.ps1').Hash};protected=$build.protected;scope=$reports[0].result.scope}|ConvertTo-Json -Depth 10|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: scoped native CRT truncation twice; protected files unchanged.'
