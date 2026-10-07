param([string]$NativeDirectory='Tools/Artifacts/CombatC2g/Final/Native',
    [string]$ArtifactDirectory='Tools/Artifacts/CombatC2g/Final/Audio',
    [string]$MediaFile='Tools/Artifacts/CombatC2e/DecoderVerified/MetadataCache/MVB010-426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11.mpg')
$ErrorActionPreference='Stop';$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Output outside workspace'}
$media=(Resolve-Path $MediaFile).Path
if((Get-FileHash -LiteralPath $media).Hash -ne '426C91DBFEFB908D64147F688C93E527A73478B656D1C16D90960189E595BA11'){throw 'Approved movie differs; launch forbidden'}
function Invoke-Probe([string]$Exe,[string[]]$Arguments,[string]$Stem) {
    New-Item -ItemType Directory -Force (Split-Path $Stem)|Out-Null
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
    $owned=[Diagnostics.Process]::Start($info);$stdout=$owned.StandardOutput.ReadToEndAsync();$stderr=$owned.StandardError.ReadToEndAsync()
    if(-not $owned.WaitForExit(60000)){$owned.Kill($true);throw 'Owned audio proof timeout'}
    [IO.File]::WriteAllText($Stem+'.json',$stdout.Result);[IO.File]::WriteAllText($Stem+'.stderr.log',$stderr.Result)
    if($owned.ExitCode -ne 0){throw "Audio proof failed: $Stem"}
}
foreach($architecture in @('x86','x64')) {foreach($repeat in 0..1) {
    $exe=(Resolve-Path (Join-Path $NativeDirectory "$architecture/movie_graph_probe.exe")).Path
    $directory=Join-Path $output "$architecture-$repeat"
    Invoke-Probe $exe @($media,'--audio-policy') (Join-Path $directory 'trace')
    [ordered]@{sourceSha256=(Get-FileHash -LiteralPath $media).Hash;executableSha256=(Get-FileHash -LiteralPath $exe).Hash}|ConvertTo-Json|Set-Content (Join-Path $directory 'identity.json')
}}
Invoke-Probe 'dotnet' @('run','--no-build','--project','Tools/Probes/MovieDecoderProbe','--',$output,(Join-Path $output 'Managed'),'--audio-policy') (Join-Path $output 'managed-proof')
Copy-Item -LiteralPath (Join-Path $NativeDirectory 'source-identity.json') -Destination (Join-Path $output 'native-source-identity.json')
Get-Content (Join-Path $output 'Managed/result.txt')
