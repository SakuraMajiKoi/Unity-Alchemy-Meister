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
    $fixture=Join-Path $output 'x86'
    Invoke-Owned 'python' @((Join-Path $taskRoot 'Tools/Automation/Prepare-NativeFontBootstrap.py'),$fixture) 'prepare' 60000
    $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
    $vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
    if(-not $vs){throw 'Visual C++ tools unavailable'}
    $vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvars32.bat'
    $source=Join-Path $taskRoot 'Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp'
    $exe=Join-Path $fixture 'font_bootstrap_probe.exe'
    $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /arch:SSE2 /I"{1}" /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" user32.lib gdi32.lib' -f $vcvars,$fixture,$source,$exe
    Invoke-Owned 'cmd.exe' @($command) 'native-build' 180000
    foreach($repeat in 0..1){Invoke-Owned $exe @((Join-Path $fixture 'input.bin'),(Join-Path $fixture "repeat-$repeat.bin")) "native-$repeat" 60000}
    if((Get-FileHash -LiteralPath (Join-Path $fixture 'repeat-0.bin')).Hash -ne (Get-FileHash -LiteralPath (Join-Path $fixture 'repeat-1.bin')).Hash){throw 'Owned native GDI repetitions differ'}
    if((Get-FileHash -LiteralPath (Join-Path $fixture 'repeat-0.bin')).Hash -ne (Get-FileHash -LiteralPath (Join-Path $fixture 'oracle.bin')).Hash){throw 'Independent/native bootstrap bytes differ'}
    Invoke-Owned 'dotnet' @('build','Tools/Probes/CombatBoundaryProbe','--no-restore','-v','quiet') 'managed-build' 180000
    foreach($repeat in 0..1){
        $destination=Join-Path $output "managed-$repeat"
        Invoke-Owned 'dotnet' @('run','--no-build','--project','Tools/Probes/CombatBoundaryProbe','--',$taskRoot,$destination,'--native-font-bootstrap',$fixture) "managed-$repeat" 180000
        $report=Get-Content -Raw -LiteralPath (Join-Path $destination 'native-font-bootstrap-tests.json')|ConvertFrom-Json
        if($report.status -ne 'PASS' -or $report.cases -ne 64 -or $report.bytes -ne 17412 -or $report.allocationBytes -ne 0){throw 'Incomplete matrix proof'}
    }
    $status='PASS'
}finally{
    for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player changed'}}
    [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Ported Game/Assets/Scripts/Sys4PreparedNativeFontBootstrap.cs','Ported Game/Assets/Editor/NativeFontBootstrapTests.cs','Tools/Native/FontBootstrapProbe/font_bootstrap_probe.cpp','Tools/Automation/Prepare-NativeFontBootstrap.py'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Owned x8658C10 raw font/scalar initialization versus independent Python, repeated .NET agreement; no physical draw/VM/production/native-video/FPS acceptance'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: exact native pre-rebuild font bootstrap; protected files unchanged.'

