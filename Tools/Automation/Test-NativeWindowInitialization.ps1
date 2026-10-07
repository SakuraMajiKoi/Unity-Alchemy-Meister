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
    $fixture=Join-Path $taskRoot 'Tools/Artifacts/CombatC3Animated/NativeWindowGeometry218Verified/x86'
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-window-initialization') "managed-$repeat" 180000
        $double=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-window-geometry-53-tests.json') | ConvertFrom-Json
        if($double.status -ne 'PASS' -or $double.cases -ne 4410 -or $double.allocationBytes -ne 0){throw 'Incomplete53-bit geometry proof'}
        $doubleInit=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-window-initialization-53-tests.json') | ConvertFrom-Json
        if($doubleInit.status -ne 'PASS' -or $doubleInit.checks -ne 15){throw 'Incomplete53-bit numeric initialization proof'}
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-window-initialization-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.checks -ne 15){throw 'Incomplete retained geometry proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4NativeWindowInitialization.cs','Ported Game/Assets/Editor/NativeWindowInitializationTests.cs','Ported Game/Assets/Scripts/Sys4NativeWindowState.cs','Ported Game/Assets/Scripts/Sys4NativeQueueProgress.cs','Tools/Native/WindowGeometryProbe/window_geometry_probe.cpp','Tools/Automation/Compare-NativeWindowGeometry.py','Ported Game/Assets/Editor/NativeWindowGeometryTests.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Numeric native defaults/initialization/provider order with effective catalog; scoped geometry arithmetic proven218; no platform device/display preference integration; no OS/device/settings producer/native-video/FPS proof'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: scoped numeric native window initialization; protected files unchanged.'

