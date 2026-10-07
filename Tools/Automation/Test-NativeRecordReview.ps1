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
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-record-matrices') "managed-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-record-matrix-review.json')|ConvertFrom-Json
        if($report.status -ne 'OBSERVATION_ONLY' -or $report.inputs -ne 142371 -or $report.rng -ne 2888055511){throw 'Incomplete rotation arithmetic proof'}
        $raw=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-raw-record-vm-tests.json')|ConvertFrom-Json
        if($raw.status -ne 'PASS' -or $raw.checks -lt 12421){throw 'Incomplete actual VM canonical record proof'}
        $selection=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-selection-vm-tests.json')|ConvertFrom-Json
        if($selection.status -ne 'PASS' -or $selection.opcodes -ne 1 -or $selection.checks -ne 55){throw 'Incomplete current native font selection sequencing proof'}
        $catalogCommands=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-catalog-command-vm-tests.json')|ConvertFrom-Json
        if($catalogCommands.status -ne 'PASS' -or $catalogCommands.opcodes -ne 3 -or $catalogCommands.checks -ne 74){throw 'Incomplete canonical native font catalog command proof'}
        $fontCommands=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-command-vm-tests.json')|ConvertFrom-Json
        if($fontCommands.status -ne 'PASS' -or $fontCommands.opcodes -ne 6 -or $fontCommands.checks -lt 100){throw 'Incomplete actual VM native font command proof'}
        $image=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-image-rgba-tests.json')|ConvertFrom-Json
        if($image.status -ne 'PASS' -or $image.packets -ne 10 -or $image.originalPixels -ne 1275400){throw 'Incomplete native logical image decode proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4Vm.NativeText.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceWriter.cs','Ported Game/Assets/Scripts/Sys4NativeImageRgba.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeImagePreparation.cs','Ported Game/Assets/Editor/NativeImageRgbaTests.cs','Ported Game/Assets/Scripts/Sys4PreparedCachedImageLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceLoader.cs','Ported Game/Assets/Scripts/Sys4PreparedNativeSurfaceCreator.cs','Ported Game/Assets/Scripts/Sys4NativeSurfaceGeometry.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeSurfaces.cs','Ported Game/Assets/Scripts/Sys4NativeFiniteRotation.cs','Ported Game/Assets/Editor/NativeFiniteRotationTests.cs','Ported Game/Assets/Editor/NativeRecordMatrixTests.cs','Ported Game/Assets/Scripts/Sys4Vm.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeRecords.cs','Ported Game/Assets/Scripts/Sys4Vm.NativeDigits.cs','Ported Game/Assets/Scripts/Sys4NativeDigitConfigurations.cs','Ported Game/Assets/Scripts/Sys4NativeRecordRegistry.cs','Ported Game/Assets/Scripts/Sys4NativeRecordMatrices.cs','Ported Game/Assets/Scripts/Sys4NativeRecordAmbient.cs','Ported Game/Assets/Scripts/Sys4NativeRotationMath.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.RawRecords.cs','Ported Game/Assets/Scripts/Sys4RenderState.cs','Ported Game/Assets/Scripts/Sys4SceneEntityState.cs','Ported Game/Assets/Editor/NativeConfiguredViewVmTests.cs','Tools/Probes/CombatBoundaryProbe/Program.cs','Tools/Probes/CombatBoundaryProbe/NativeRecordMatrixReview.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Actual VM partial canonical raw binding plus numeric effective BTL/FIELD sites/saved-prefix observation; no full raw authentic prefix/live producers, resource decode, production/native-video/FPS acceptance'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: scoped numeric record review; protected files unchanged.'

