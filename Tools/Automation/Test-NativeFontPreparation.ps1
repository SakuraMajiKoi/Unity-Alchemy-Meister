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
    if($process.ExitCode -ne 0){throw "Owned font probe failed: $Stem exit=$($process.ExitCode)"}
}
$status='FAIL'
try{
    $fixture=Join-Path $output 'x86'
    Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Compare-NativeFontPreparation.py'),'prepare',$fixture) 'prepare' 60000
    $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    if(-not $vs){throw 'Visual C++ tools unavailable'}
    $vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvars32.bat'
    $source=Join-Path $taskRoot 'Tools/Native/FontPreparationProbe/font_preparation_probe.cpp'
    $exe=Join-Path $fixture 'font_preparation_probe.exe'
    $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" user32.lib gdi32.lib' -f $vcvars,$fixture,$source,$exe
    Invoke-Owned 'cmd.exe' @($command) 'native-build' 180000
    foreach($repeat in 0..1){Invoke-Owned $exe @((Join-Path $fixture 'input.bin'),(Join-Path $fixture "repeat-$repeat.bin")) "native-$repeat" 60000}
    Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Compare-NativeFontPreparation.py'),'compare',$fixture) 'compare' 60000
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-font-preparation',$fixture) "managed-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-preparation-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.fonts -ne 12 -or $report.cases -ne 576 -or $report.pixels -ne 2359296 -or $report.activeGdiCalls -ne 0 -or $report.allocationBytes -ne 0){throw 'Incomplete matrix proof'}
    }
    foreach($repeat in 0..1){
        $destination=Join-Path $output "gpu-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-font-gpu',$fixture) "gpu-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-gpu-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.cases -ne 576 -or $report.renderedComparisons -ne 576 -or $report.pixels -ne 2359296 -or $report.allocationBytes -ne 0 -or $report.p95Ms -gt 16.67){throw 'Incomplete physical selected-font proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4PreparedNativeFont.cs','Ported Game/Assets/Editor/NativeFontPreparationTests.cs','Tools/Native/FontPreparationProbe/font_preparation_probe.cpp','Tools/Automation/Compare-NativeFontPreparation.py'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Owned x86 selected ANSI font/GDI metric/bitmap producer and independent Python rendered byte oracle, repeated .NET agreement; physical glyph/frame proof included; no script font/VM/production/native-video/FPS acceptance'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: exact native selected ANSI font/GDI bytes; protected files unchanged.'

