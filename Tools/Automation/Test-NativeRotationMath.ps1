param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Rotation output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh rotation evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$protected=@('Original Translated Game/age.exe','Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll','Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll','Ported Game/Assets/Plugins/x86_64/sys4_integer_kernel.dll')
$before=@($protected|ForEach-Object{(Get-FileHash -LiteralPath $_).Hash})
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
 $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
 $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw "Owned rotation timeout: $Stem"}
 [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned rotation failed: $Stem"}
}
$status='FAIL'
try{
 $fixture=Join-Path $output 'x86'
 Invoke-Owned 'python' @('Tools/Automation/Compare-NativeRotationMath.py','prepare',$fixture) 'prepare' 60000
 $vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
 $vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
 if(-not $vs){throw 'Visual C++ tools unavailable'}
 $vc32=Join-Path $vs 'VC/Auxiliary/Build/vcvars32.bat';$vc64=Join-Path $vs 'VC/Auxiliary/Build/vcvars64.bat'
 $source=Join-Path $taskRoot 'Tools/Native/RotationMath/rotation_math_probe.cpp'
 $exe=Join-Path $fixture 'rotation_math_probe.exe'
 $command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /fp:strict /arch:SSE2 /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" user32.lib' -f $vc32,$fixture,$source,$exe
 Invoke-Owned 'cmd.exe' @($command) 'native-x86-build' 180000
 foreach($repeat in 0..1){Invoke-Owned $exe @((Join-Path $fixture 'input.bin'),(Join-Path $fixture "repeat-$repeat.bin")) "native-$repeat" 60000}
 Invoke-Owned 'python' @('Tools/Automation/Compare-NativeRotationMath.py','compare',$fixture) 'compare' 60000
 $cpp=Join-Path $taskRoot 'Tools/Native/RotationMath/sys4_rotation_math.cpp';$asm=Join-Path $taskRoot 'Tools/Native/RotationMath/sys4_x87_sincos.asm'
 $library=Join-Path $output 'sys4_rotation_math.dll';$asmObject=Join-Path $output 'sincos.obj'
 $command='call "{0}" 10.0.26100.0 && ml64.exe /nologo /c /Fo"{1}" "{2}" && cl.exe /nologo /std:c++17 /EHsc /MT /O2 /fp:strict /LD /Fo"{3}/rotation.obj" "{4}" "{1}" /link /OUT:"{5}" /IMPLIB:"{3}/rotation.lib"' -f $vc64,$asmObject,$asm,$output,$cpp,$library
 Invoke-Owned 'cmd.exe' @($command) 'native-x64-build' 180000
 Copy-Item -LiteralPath $library -Destination (Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_rotation_math.dll')
 $status='PASS'
}finally{
 for($n=0;$n -lt $protected.Count;$n++){if((Get-FileHash -LiteralPath $protected[$n]).Hash -ne $before[$n]){throw 'Protected original/checkpoint/player/backend changed'}}
 [ordered]@{status=$status;protectedPaths=$protected;protectedHashes=$before;sources=@('Tools/Native/RotationMath/rotation_math_probe.cpp','Tools/Native/RotationMath/sys4_rotation_math.cpp','Tools/Native/RotationMath/sys4_x87_sincos.asm','Tools/Automation/Compare-NativeRotationMath.py','Ported Game/Assets/Scripts/Sys4NativeRotationMath.cs'|ForEach-Object{[ordered]@{path=$_;sha256=(Get-FileHash -LiteralPath $_).Hash}});scope='Owned hardware rotation primitives and independent rational24 matrix/angle oracle; x64 helper built for subsequent shared comparison; no production adoption/native-video/FPS proof'}|ConvertTo-Json -Depth 5|Set-Content -LiteralPath (Join-Path $output 'identity.json')
}
'PASS: native rotation oracle and owned x64 hardware helper built; existing backends unchanged.'
