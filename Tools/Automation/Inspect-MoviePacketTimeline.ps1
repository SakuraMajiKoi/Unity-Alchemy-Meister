param([string]$ArtifactDirectory = 'Tools/Artifacts/CombatC2f/Packets',
    [string]$MediaFile = 'Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg',
    [string]$ProbeExecutable = 'Tools/Artifacts/CombatC2e/Dependencies/SDK/ffmpeg-n8.1-latest-win64-lgpl-shared-8.1/bin/ffprobe.exe')
$ErrorActionPreference = 'Stop'
$root = (Get-Location).Path
$output = [IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if (-not $output.StartsWith($root + [IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Output outside workspace' }
if ((Get-FileHash -LiteralPath $MediaFile).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11') { throw 'Movie payload differs' }
New-Item -ItemType Directory -Force $output | Out-Null
[ordered]@{mediaSha256=(Get-FileHash -LiteralPath $MediaFile).Hash
    ffprobeSha256=(Get-FileHash -LiteralPath $ProbeExecutable).Hash
    scope='numeric packet metadata only; no decoded image or playback'} | ConvertTo-Json |
    Set-Content (Join-Path $output 'identity.json')
$info = [Diagnostics.ProcessStartInfo]::new((Resolve-Path $ProbeExecutable).Path)
$info.UseShellExecute = $false; $info.CreateNoWindow = $true
$info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true
foreach ($argument in @('-v','error','-show_entries',
    'stream=index,codec_name,codec_type,width,height,time_base,start_pts,start_time,duration_ts,duration:format=start_time,duration:packet=stream_index,pts,pts_time,dts,dts_time,duration,duration_time',
    '-of','json',(Resolve-Path $MediaFile).Path)) { $info.ArgumentList.Add($argument) }
$process = [Diagnostics.Process]::Start($info)
$stdout = $process.StandardOutput.ReadToEndAsync(); $stderr = $process.StandardError.ReadToEndAsync()
if (-not $process.WaitForExit(60000)) { $process.Kill($true); throw 'Owned packet probe timeout' }
[IO.File]::WriteAllText((Join-Path $output 'packets.json'),$stdout.Result)
[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
if ($process.ExitCode -ne 0) { throw "Packet probe exit $($process.ExitCode)" }
$data = $stdout.Result | ConvertFrom-Json
$summary = foreach ($stream in $data.streams) {
    $packets = @($data.packets | Where-Object { $_.stream_index -eq $stream.index })
    $timed = @($packets | Where-Object { $null -ne $_.pts_time })
    [pscustomobject]@{ index=$stream.index; type=$stream.codec_type; packets=$packets.Count
        firstPtsSeconds=$timed[0].pts_time; lastPtsSeconds=$timed[-1].pts_time
        maxPacketEndSeconds=($timed | ForEach-Object { [double]$_.pts_time + [double]$_.duration_time } | Measure-Object -Maximum).Maximum
        startSeconds=$stream.start_time; durationSeconds=$stream.duration }
}
$summary | ConvertTo-Json | Set-Content (Join-Path $output 'summary.json')
$summary | Format-Table
