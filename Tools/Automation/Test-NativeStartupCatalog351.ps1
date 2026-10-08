param([Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop'
$root=(Get-Location).Path
& "$root/Tools/Automation/Test-NativeStartupImages337.ps1" -BootCatalog -ArtifactDirectory $ArtifactDirectory
$out=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
function Invoke-Owned([string]$Exe,[string[]]$Arguments,[string]$Stem,[int]$Deadline){
 $info=[Diagnostics.ProcessStartInfo]::new($Exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
 if($Exe -eq 'cmd.exe'){$info.Arguments='/d /s /c "'+$Arguments[0]+'"'}else{foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
 if(-not $process.WaitForExit($Deadline)){$process.Kill($true);throw "Owned native catalog timeout: $Stem"}
 [IO.File]::WriteAllText((Join-Path $out "$Stem.stdout.log"),$stdout.Result);[IO.File]::WriteAllText((Join-Path $out "$Stem.stderr.log"),$stderr.Result)
 if($process.ExitCode -ne 0){throw "Owned native catalog failure: $Stem"}
}
$fixture=Join-Path $out 'x86'
Invoke-Owned 'python' @('Tools/Automation/Prepare-NativeFontCatalog.py',$fixture) 'prepare-native-constants' 60000
$vswhere=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$vs=& $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
if(-not $vs){throw 'Visual C++ tools unavailable'}
$vcvars=Join-Path $vs 'VC/Auxiliary/Build/vcvars32.bat'
$source=Join-Path $root 'Tools/Native/FontCatalogProbe/font_catalog_probe.cpp';$exe=Join-Path $fixture 'font_catalog_probe.exe'
$command='call "{0}" 10.0.26100.0 && cl.exe /nologo /std:c++17 /EHsc /MD /O2 /fp:strict /arch:SSE2 /I"{1}" /Fo"{1}/probe.obj" "{2}" /link /OUT:"{3}" user32.lib gdi32.lib' -f $vcvars,$fixture,$source,$exe
Invoke-Owned 'cmd.exe' @($command) 'native-build' 180000
foreach($repeat in 0..1){
 $folder=Join-Path $out "repeat-$repeat"
 Invoke-Owned $exe @((Join-Path $folder 'native-catalog351-input.bin'),(Join-Path $folder 'native-catalog351-x86.bin'),'--startup351') "native-$repeat" 60000
 if((Get-FileHash (Join-Path $folder 'native-catalog351-managed.bin')).Hash -ne (Get-FileHash (Join-Path $folder 'native-catalog351-x86.bin')).Hash){throw 'Actual boot ordered ANSI catalog/pitch/stock differs from owned x86'}
}
Invoke-Owned $exe @((Join-Path $fixture 'input.bin'),(Join-Path $fixture 'legacy32.bin')) 'legacy32' 60000
if((Get-FileHash (Join-Path $fixture 'legacy32.bin')).Hash -ne (Get-FileHash 'Tools/Artifacts/CombatC3Animated/NativeFontCatalog273Checked/x86/repeat-0.bin').Hash){throw 'Legacy32 native catalog oracle changed'}
foreach($name in @('native-catalog351-input.bin','native-catalog351-managed.bin')){
 if((Get-FileHash (Join-Path $out "repeat-0/$name")).Hash -ne (Get-FileHash (Join-Path $out "repeat-1/$name")).Hash){throw 'Fresh actual boot catalog occurrences differ'}
}
[ordered]@{status='PASS_SCOPED_NATIVE_BOOT_CATALOG';probeSha256=(Get-FileHash 'Tools/Probes/CombatBoundaryProbe/bin/Debug/net8.0/CombatBoundaryProbe.dll').Hash;nativeProbeSha256=(Get-FileHash $exe).Hash;scope='Two fresh same-VM boot catalog/startup prefixes; exact ordered ANSI face/pitch/stock against independent owned x86 GDI with actual74 blocked/three checker inputs. Synthetic clock/unit window, no factory/native timing/save/video/gameplay acceptance.'}|ConvertTo-Json|Set-Content (Join-Path $out 'identity.json')
'PASS351: actual boot catalog matches owned x86; startup reaches display query130.'
