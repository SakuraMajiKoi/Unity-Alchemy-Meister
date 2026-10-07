param([string]$ArtifactDirectory,[ValidateSet('Animated','Compact')][string]$Mode='Animated',
    [switch]$SystemClock,[switch]$FrameProfile,[switch]$CostProfile,[switch]$GameplayProfile,[switch]$PresentationProbe)
$ErrorActionPreference='Stop'
if($PresentationProbe -and $GameplayProfile){throw 'Temporal captures are diagnostic; run gameplay performance separately'}
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Player output outside workspace'}
New-Item -ItemType Directory -Force $output|Out-Null
$protected=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
$info=[Diagnostics.ProcessStartInfo]::new((Join-Path $root 'Ported Game/Build/KamidoriPort.exe'))
$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$arguments=@('-batchmode','-force-d3d11','-screen-fullscreen','0','-screen-width','1280','-screen-height','720',
    '-logFile',(Join-Path $output 'Player.log'),'--game-data',(Join-Path $root 'Ported Game/Original Game'),
    '--workspace-path-probe','--combat-forecast-probe','--snapshot',(Join-Path $output 'forecast.png'),'--test-result',(Join-Path $output 'result.txt'))
$arguments+=if($Mode -eq 'Animated'){'--combat-animated-probe'}else{'--combat-compact-probe'}
if($SystemClock){$arguments+='--combat-movie-system-clock'}
if($FrameProfile){$arguments+='--combat-frame-profile'}
if($CostProfile){$arguments+='--combat-cost-profile'}
if($GameplayProfile){$arguments+='--combat-gameplay-profile'}
if($PresentationProbe){$arguments+='--combat-presentation-probe'}
foreach($argument in $arguments){$info.ArgumentList.Add($argument)}
[ordered]@{assemblySha256=(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll').Hash;
    integerKernelSha256=$(if(Test-Path -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Plugins/x86_64/sys4_integer_kernel.dll'){(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Plugins/x86_64/sys4_integer_kernel.dll').Hash}else{$null});
    pixelKernelSha256=$(if(Test-Path -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Plugins/x86_64/sys4_pixel_kernels.dll'){(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/Plugins/x86_64/sys4_pixel_kernels.dll').Hash}else{$null});
    workerSha256=(Get-FileHash -LiteralPath 'Ported Game/Build/KamidoriPort_Data/StreamingAssets/MovieRuntime/movie_graph_probe.exe').Hash;
    protectedHashes=$before;mode=$Mode;systemClock=[bool]$SystemClock;gameplayProfile=[bool]$GameplayProfile;presentationProbe=[bool]$PresentationProbe}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
$process=[Diagnostics.Process]::Start($info)
try{if(-not $process.WaitForExit(60000)){$process.Kill($true);throw 'Owned C3 player deadline'}
    if($process.ExitCode -ne 0){throw "C3 player exit $($process.ExitCode)"}}
finally{
    $process.Dispose()
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected checkpoint changed'}}
}
$result=Get-Content -LiteralPath (Join-Path $output 'result.txt')
if($result[0] -ne 'PASS'){throw 'C3 player failed; inspect result.txt'}
$result|Select-String 'gameplay_budget|slow_frame|frame_components|movie_timing|movie_runtime|save=|return=|work_ms|work_max'
