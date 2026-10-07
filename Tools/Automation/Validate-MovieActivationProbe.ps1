param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4b/Activation',
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f4b/Native',
    [int]$Repeats=2,
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
if($Repeats -lt 1 -or $Repeats -gt 3){throw 'Repeat count outside bounded scope'}
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Payload differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@()
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..($Repeats-1)) {
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        $info.ArgumentList.Add($media);$info.ArgumentList.Add('--activation')
        $process=[Diagnostics.Process]::Start($info)
        $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned activation probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.json"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.stderr.log"),$stderr.Result)
        if($process.ExitCode -ne 0){throw "Activation probe exit $($process.ExitCode): $architecture"}
        $data=$stdout.Result|ConvertFrom-Json
        if($data.verifiedVolume -ne -10000 -or $data.stoppedFilters -ne 8 -or $data.filters.Count -ne 8){throw 'Mute/topology/stop differs'}
        foreach($filter in $data.filters){$summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;clsid=$filter.clsid;runMs=$filter.runMs}}
    }
}
$summaries|ConvertTo-Json -Depth 5|Set-Content (Join-Path $output 'summary.json')
Get-Content (Join-Path $NativeDirectory 'source-identity.json')|Set-Content (Join-Path $output 'source-identity.json')
'PASS: diagnostic per-filter activation, muted exact fixture, all filters stopped; not graph parity.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
$summaries|Sort-Object runMs -Descending|Select-Object -First 5|Format-Table
