param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Matrix evidence outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh matrix evidence required'}
New-Item -ItemType Directory $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
    $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw "Owned matrix timeout: $Stem"}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Owned matrix failed: $Stem"}
}
$status='FAIL'
try{
    $fixture=Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/NativeSpriteTransform229Native/x86'
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-sprite-batch',$fixture) "managed-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-sprite-batch-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.cases -lt 1000 -or $report.allocationBytes -ne 0){throw 'Incomplete matrix proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4NativeSpriteTransformMath.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteBatchState.cs','Tools/Native/SpriteMath/vector_transform_probe.cpp','Tools/Automation/Compare-NativeSpriteTransform.py','Ported Game/Assets/Editor/NativeSpriteBatchTests.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Prepared CPU sprite batch cursor/matrix/identity/contiguous texture ownership using independent229 native/rational32 fixture; no live device/source/ringbuffer/render/FPS proof'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: native CPU sprite batch ownership; protected files unchanged.'

