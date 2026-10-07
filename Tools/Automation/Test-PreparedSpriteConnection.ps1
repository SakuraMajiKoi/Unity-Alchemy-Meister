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
    if($process.ExitCode -ne 0){throw "Owned sprite failed: $Stem exit$($process.ExitCode)"}
}
$status='FAIL'
try{
    $fixture=Join-Path $output 'x64'
    Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Prepare-NativeSpriteConnection.py'),$fixture) 'prepare' 60000
    $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    if(-not $vs){throw 'Visual C++ tools unavailable'}
    $vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvars64.bat'
    $source=Join-Path $taskRoot 'Tools/Native/SpriteVerticesProbe/sprite_vertices_probe.cpp'
    $exe=Join-Path $fixture 'sprite_vertices_probe.exe'
    $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" user32.lib d3d9.lib' -f $vcvars,$fixture,$source,$exe
    Invoke-Owned 'cmd.exe' @($command) 'native-build' 180000
    foreach($repeat in 0..1){Invoke-Owned $exe @((Join-Path $fixture 'packets.bin'),(Join-Path $fixture "native-rgba-$repeat.bin")) "native-$repeat" 60000}
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--prepared-sprite-connection',$fixture) "managed-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'prepared-sprite-connection-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.cases -ne 64 -or $report.allocationBytes -ne 0){throw 'Incomplete matrix proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4PreparedSpriteRasterHost.cs','Ported Game/Assets/Scripts/Sys4PreparedDividedSource.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteGeometry.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteBatchState.cs','Ported Game/Assets/Scripts/Sys4NativeSpriteTransformMath.cs','Tools/Native/TargetRaster/sys4_target_raster.cpp','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll','Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs','Tools/Native/SpriteVerticesProbe/sprite_vertices_probe.cpp','Tools/Automation/Prepare-NativeSpriteConnection.py','Ported Game/Assets/Editor/PreparedSpriteConnectionTests.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Owned x64 native-shaped D3D vertex/index-buffer physical oracle versus optional XYZ/UV raster extension, repeated .NET agreement; synthetic physical proof, no live native-video/gameplay FPS acceptance'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: complete prepared divided-source/CPU/physical connection; protected files unchanged.'

