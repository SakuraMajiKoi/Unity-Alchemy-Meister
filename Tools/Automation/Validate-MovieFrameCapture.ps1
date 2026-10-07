param([string]$ArtifactDirectory='Tools/Artifacts/CombatC2f4e/Frames',
    [ValidateSet('RGB24','YUY2')][string]$Format='RGB24',
    [string]$NativeDirectory='Tools/Artifacts/CombatC2f4e/Native',
    [string]$EntryFixture='Tools/Artifacts/CombatC2d/Final/TraceFinal/engage-boundary.json',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg',
    [string]$DecoderOracle='Tools/Artifacts/CombatC2f4c/Final/DecoderRegression/canonical-copy.json')
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
$payloadHash='426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'
if((Get-FileHash -LiteralPath $media).Hash -ne $payloadHash){throw 'Known ordinary payload differs; capture forbidden'}
$entry=(Get-Content $EntryFixture -Raw|ConvertFrom-Json).movieEntry
$oracle=@(Get-Content $DecoderOracle -Raw|ConvertFrom-Json)[0]
if($entry.resource -ne 13419 -or $entry.texture.Width -ne $oracle.width -or $entry.texture.Height -ne $oracle.height){throw 'Authored surface/oracle differs'}
New-Item -ItemType Directory -Force $output|Out-Null
$summaries=@();$nativeFirst=@{}
foreach($architecture in @('x86','x64')) {
    foreach($repeat in 0..1) {
        $directory=Join-Path $output "$architecture-$repeat"
        New-Item -ItemType Directory -Force $directory|Out-Null
        $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
        $info=[Diagnostics.ProcessStartInfo]::new($exe)
        $info.UseShellExecute=$false;$info.CreateNoWindow=$true
        $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
        $mode=if($Format -eq 'YUY2'){'--yuv-frames'}else{'--frames'}
        foreach($arg in @($media,$mode,$directory,[string]$entry.texture.Width,[string]$entry.texture.Height)){$info.ArgumentList.Add($arg)}
        $process=[Diagnostics.Process]::Start($info)
        $stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
        if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned frame capture timeout'}
        [IO.File]::WriteAllText((Join-Path $directory 'trace.json'),$stdout.Result)
        [IO.File]::WriteAllText((Join-Path $directory 'stderr.log'),$stderr.Result)
        if($process.ExitCode -ne 0){throw "Frame probe failed: $architecture/$repeat"}
        $data=$stdout.Result|ConvertFrom-Json
        if($data.verifiedVolume -ne -10000 -or $data.deliveredBeforeRun -lt 1 -or $data.stopSeconds -ne 0.9970056 -or $data.currentSeconds -lt $data.stopSeconds){throw 'Preroll/mute/native EOF differs'}
        if($data.transport -ne $Format){throw 'Negotiated transport differs'}
        $expectedBytes=$entry.texture.Width*$entry.texture.Height*$(if($Format -eq 'YUY2'){2}else{4})
        $hashes=@{}
        foreach($frame in @($data.preroll)+@($data.delivered)+@($data.rendered)) {
            $file=Join-Path $directory $frame.file
            if((Get-Item -LiteralPath $file).Length -ne $expectedBytes){throw 'Canonical byte count differs'}
            $hashes[$frame.file]=(Get-FileHash -LiteralPath $file).Hash
        }
        $first=$hashes[$data.preroll[0].file]
        if(-not $nativeFirst.ContainsKey($architecture)){$nativeFirst[$architecture]=$first}
        if($first -ne $nativeFirst[$architecture] -or $hashes[$data.rendered[0].file] -ne $first){throw 'Preroll/first render or repeat pixels differ'}
        if(@($data.rendered|ForEach-Object {$hashes[$_.file]}|Select-Object -Unique).Count -lt 2){throw 'No changing rendered pictures'}
        $previous=[long]::MinValue
        foreach($frame in $data.rendered) {
            if($frame.start100ns -lt $previous){throw 'Rendered callback order regressed'}
            $matches=@($data.delivered|Where-Object {$_.start100ns -eq $frame.start100ns -and $hashes[$_.file] -eq $hashes[$frame.file]})
            if($matches.Count -ne 1){throw 'Rendered pixels lack exact delivered owner'}
            $previous=$frame.start100ns
        }
        $hashes|ConvertTo-Json|Set-Content (Join-Path $directory 'frame-hashes.json')
        if($Format -eq 'RGB24') {
            [ordered]@{sourceSha256=$payloadHash;surface=$entry.surface;width=$entry.texture.Width;height=$entry.texture.Height;architecture=$architecture;scope='retained-native-callback-replay:not-live-clock';frames=@($data.rendered|Select-Object -First 3|ForEach-Object {[ordered]@{file=$_.file;sha256=$hashes[$_.file];start100ns=$_.start100ns}})}|ConvertTo-Json -Depth 5|Set-Content (Join-Path $directory 'upload-manifest.json')
        }
        $summaries += [pscustomobject]@{architecture=$architecture;repeat=$repeat;transport=$Format;prerollCount=$data.deliveredBeforeRun;renderedBeforeRun=$data.renderedBeforeRun;deliveredCount=$data.delivered.Count;renderedCount=$data.rendered.Count;firstNativeSha256=$first;decoderFirstSha256=if($Format -eq 'RGB24'){$oracle.sha256}else{$null};decoderMatchesNative=if($Format -eq 'RGB24'){$first -eq $oracle.sha256}else{$null};runMs=$data.runMs;firstCallbackMs=$data.rendered[0].observedFromRunMs;sourceSha256=$payloadHash}
    }
}
$summaries|ConvertTo-Json|Set-Content (Join-Path $output 'summary.json')
& (Join-Path $PSScriptRoot 'Read-MovieDecoderProvenance.ps1') -CaptureDirectory $output
$suffix=if($Format -eq 'YUY2'){'yuy2'}else{'rgba'}
$x86=[IO.File]::ReadAllBytes((Join-Path $output "x86-0/preroll-0.$suffix"))
$x64=[IO.File]::ReadAllBytes((Join-Path $output "x64-0/preroll-0.$suffix"))
$differentPixels=0;$differentChannels=0;$maximumDelta=0;$totalDelta=0L
$channels=if($Format -eq 'YUY2'){2}else{3};$pixelBytes=if($Format -eq 'YUY2'){2}else{4}
for($pixel=0;$pixel -lt $x86.Length;$pixel+=$pixelBytes) {
    if($Format -eq 'RGB24' -and ($x86[$pixel+3] -ne 255 -or $x64[$pixel+3] -ne 255)){throw 'Nonopaque native copy'}
    $different=$false
    for($channel=0;$channel -lt $channels;$channel++) {
        $delta=[Math]::Abs([int]$x86[$pixel+$channel]-[int]$x64[$pixel+$channel])
        if($delta){$different=$true;$differentChannels++;$totalDelta+=$delta;$maximumDelta=[Math]::Max($maximumDelta,$delta)}
    }
    if($different){$differentPixels++}
}
[ordered]@{transport=$Format;differentPixels=if($Format -eq 'RGB24'){$differentPixels}else{$null};differentTransportUnits=$differentPixels;differentChannels=$differentChannels;maximumChannelDelta=$maximumDelta;totalChannelDelta=$totalDelta;x86Sha256=$nativeFirst.x86;x64Sha256=$nativeFirst.x64;parityOpen=($nativeFirst.x86 -ne $nativeFirst.x64)}|ConvertTo-Json|Set-Content (Join-Path $output 'architecture-comparison.json')
if($Format -eq 'YUY2') {
    $planes=@()
    foreach($plane in @('Y','U','V')) {
        $count=0;$max=0;$total=0L
        for($i=0;$i -lt $x86.Length;$i++) {
            if(($plane -eq 'Y' -and $i%2 -ne 0) -or ($plane -eq 'U' -and $i%4 -ne 1) -or ($plane -eq 'V' -and $i%4 -ne 3)){continue}
            $delta=[Math]::Abs([int]$x86[$i]-[int]$x64[$i])
            if($delta){$count++;$max=[Math]::Max($max,$delta);$total+=$delta}
        }
        $planes += [pscustomobject]@{plane=$plane;differentSamples=$count;maximumDelta=$max;totalDelta=$total}
    }
    $planes|ConvertTo-Json|Set-Content (Join-Path $output 'plane-comparison.json')
}
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'source-identity.json')
'PASS: retained preroll equals first rendered native picture per architecture; callback pixels/order and current>=stop verified. Cross-architecture pixels, Unity bridge/audio onset remain open.'|Set-Content (Join-Path $output 'result.txt')
Get-Content (Join-Path $output 'result.txt');$summaries|Format-Table
