param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f2/Graph',
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f2/Native',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output outside workspace' }
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11') {throw 'Payload differs'}
New-Item -ItemType Directory -Force $output | Out-Null
$summaries=foreach($architecture in @('x86','x64')) {
    $previous=$null
    foreach($repeat in 0..2) {
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        $info.ArgumentList.Add($media)
        $process=[Diagnostics.Process]::Start($info)
        $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(60000)) {$process.Kill($true);throw 'Owned metadata probe timeout'}
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.json"),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $output "$architecture-$repeat.stderr.log"),$stderr.Result)
        if($process.ExitCode -ne 0) {throw "Metadata probe exit $($process.ExitCode): $architecture"}
        $data=$stdout.Result|ConvertFrom-Json
        $fileGraph=$data.graphs[0]; $byteGraph=$data.graphs[1]
        if($fileGraph.duration100ns -ne $byteGraph.duration100ns -or $fileGraph.stop100ns -ne $byteGraph.stop100ns) {throw 'Byte-source/file-source metadata differs'}
        $fast=$data.graphs[2];$slow=$data.graphs[3]
        if($fast.duration100ns -ge $byteGraph.duration100ns -or $slow.duration100ns -le $byteGraph.duration100ns -or
            $fast.durationSeconds -le $fast.byteLengthDivMuxSeconds) {throw 'Header-rate duration/floor evidence differs'}
        if([Math]::Abs($byteGraph.durationSeconds-$byteGraph.byteLengthDivMuxSeconds) -gt 0.00001 -or
            [Math]::Abs($slow.durationSeconds-$slow.byteLengthDivMuxSeconds) -gt 0.00001) {throw 'Header-rate byte-duration estimate differs beyond measured tolerance'}
        foreach($graph in $data.graphs) {
            if($graph.state -ne 0 -or $graph.samples -ne 0 -or $graph.width -ne 368 -or [Math]::Abs($graph.height) -ne 368) {throw 'Graph stop/sample/dimensions proof failed'}
            if($graph.pointerBytes -ne $(if($architecture -eq 'x86'){4}else{8})) {throw 'Probe architecture differs'}
            foreach($seek in $graph.seeks) {if($seek.hresult -lt 0) {throw 'Metadata seek failed'}}
        }
        # Numeric graph metadata must repeat identically. Never claim original execution.
        $signature=$data.graphs|Select-Object source,pointerBytes,durationSeconds,currentSeconds,stopSeconds,duration100ns,stop100ns,width,height,filters,seeks,state,samples|ConvertTo-Json -Depth 10 -Compress
        if($null -ne $previous -and $signature -ne $previous) {throw 'Metadata graph nondeterministic'}
        $previous=$signature
        [pscustomobject]@{architecture=$architecture;repeat=$repeat;exeSha256=(Get-FileHash -LiteralPath $exe).Hash;graphs=$data.graphs}
    }
}
$summaries|ConvertTo-Json -Depth 12|Set-Content (Join-Path $output 'summary.json')
$platform=@{
    windowsVersion=[Environment]::OSVersion.VersionString
    sdk='10.0.26100.0'
    filterLibraries=@(foreach($directory in @('System32','SysWOW64')) {
        foreach($name in @('quartz.dll','dsound.dll')) {
            $path=Join-Path $env:windir "$directory/$name"
            [ordered]@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash;version=(Get-Item -LiteralPath $path).VersionInfo.FileVersion}
        }
    })
}
$platform|ConvertTo-Json -Depth 6|Set-Content (Join-Path $output 'platform.json')
'PASS: x86/x64 stopped graph metadata, seek and repeated identity.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt')
