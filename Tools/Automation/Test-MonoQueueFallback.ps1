param([string]$ArtifactDirectory='Tools/Artifacts/CombatC3Animated/PreparedQueueFallback192Mono',
[string]$OracleDirectory='Tools/Artifacts/CombatC3Animated/NativeQueueFallback192Oracle')
$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $taskRoot $ArtifactDirectory))
if(-not $output.StartsWith($taskRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Exchange output outside workspace'}
if(Test-Path -LiteralPath $output){throw 'Fresh arithmetic evidence required'}
New-Item -ItemType Directory -Force $output|Out-Null
function Invoke-ExchangeOwned([string[]]$Arguments,[string]$Stem) {
    $info=[Diagnostics.ProcessStartInfo]::new($mono);$info.UseShellExecute=$false;$info.CreateNoWindow=$true
    $info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
    foreach($arg in $Arguments){$info.ArgumentList.Add($arg)}
    $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
    if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned exchange probe timeout'}
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stdout.log"),$stdout.Result)
    [IO.File]::WriteAllText((Join-Path $output "$Stem.stderr.log"),$stderr.Result)
    if($process.ExitCode -ne 0){throw "Exchange probe failed: $Stem"}
}
$protectedPaths=@('Ported Game/Saves/QUICKSAVE.KPS','Ported Game/Saves/QUICKSAVE.KPS.bak','Original Translated Game/age.exe','Ported Game/Build/KamidoriPort_Data/Managed/Assembly-CSharp.dll')
$protectedHashes=@($protectedPaths|ForEach-Object {(Get-FileHash -LiteralPath $_).Hash})
$oracle=[IO.Path]::GetFullPath((Join-Path $taskRoot $OracleDirectory))
$manifest=Get-Content -Raw (Join-Path $oracle 'selection.json')|ConvertFrom-Json
if($manifest.status -ne 'PASS' -or $manifest.rows -ne 1258){throw 'Incomplete fallback oracle'}
$physical=Get-Content -Raw (Join-Path $oracle 'identity.json')|ConvertFrom-Json
foreach($entry in $physical.files){if((Get-FileHash -LiteralPath $entry.path).Hash -ne $entry.sha256){throw 'Fallback oracle changed'}}
$rasterLibrary=Join-Path $taskRoot 'Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll'
$rasterHash=(Get-FileHash -LiteralPath $rasterLibrary).Hash
Copy-Item -LiteralPath $rasterLibrary -Destination (Join-Path $output 'sys4_target_raster.dll')
$editorData='C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Data'
$mono=Join-Path $editorData 'MonoBleedingEdge/bin/mono.exe'
$compiler=Join-Path $editorData 'MonoBleedingEdge/lib/mono/msbuild/Current/bin/Roslyn/csc.exe'
$source=Get-Content -Raw 'Tools/Probes/CombatBoundaryProbe/PreparedQueueFallbackTests.cs'
$source=$source.Replace('using System.Text.Json;','using System;'+[Environment]::NewLine+'using System.IO;'+[Environment]::NewLine+'using System.Collections.Generic;'+[Environment]::NewLine+'using System.Linq;'+[Environment]::NewLine+'using System.Threading;')
$start=$source.IndexOf('        File.WriteAllText(')
$source=$source.Substring(0,$start)+'        Console.WriteLine("PASS checks="+checks+" allocationBytes="+allocation+" pixels="+(count*256*2));'+[Environment]::NewLine+'    }'+[Environment]::NewLine+'}'+[Environment]::NewLine+'class OwnedMain { static void Main(string[] args) { try { ProbeProcessSafety.Initialize(); Console.WriteLine("Owned runtime Windows="+System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows)+" architecture="+System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture+" pointerBytes="+IntPtr.Size+" drawBytes="+System.Runtime.InteropServices.Marshal.SizeOf<Kamidori.Scripting.Sys4PreparedTargetRaster.Draw>()); PreparedQueueFallbackTests.Run(args[0],args[1]); } catch(Exception error) { Console.Error.WriteLine("FAIL: "+error); Environment.ExitCode=1; } } }'
$harness=Join-Path $output 'owned-harness.cs'
[IO.File]::WriteAllText($harness,$source)
$exe=Join-Path $output 'queue-progress.exe'
Invoke-ExchangeOwned @($compiler,'/nologo','/langversion:latest','/optimize+',('/out:'+$exe),$harness,
    (Join-Path $taskRoot 'Tools/Probes/CombatBoundaryProbe/ProbeProcessSafety.cs'),
    (Join-Path $taskRoot 'Ported Game/Assets/Scripts/Sys4NativeQueueProgress.cs'),
    (Join-Path $taskRoot 'Ported Game/Assets/Scripts/Sys4NativeSurfaceTransitionQueue.cs'),
    (Join-Path $taskRoot 'Ported Game/Assets/Scripts/Sys4PreparedTargetRaster.cs'),
    (Join-Path $taskRoot 'Ported Game/Assets/Scripts/Sys4PreparedQueueFallback.cs')) 'compile'
foreach($repeat in 0..1){Invoke-ExchangeOwned @($exe,$oracle,$output) "repeat-$repeat"}
for($n=0;$n -lt $protectedPaths.Count;$n++){if((Get-FileHash -LiteralPath $protectedPaths[$n]).Hash -ne $protectedHashes[$n]){throw 'Protected exchange input/save changed'}}
[ordered]@{status='PASS';librarySha256=$rasterHash;protectedHashes=$protectedHashes;sourceSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4NativeQueueProgress.cs').Hash;queueSha256=(Get-FileHash -LiteralPath 'Ported Game/Assets/Scripts/Sys4NativeSurfaceTransitionQueue.cs').Hash;oracleManifestSha256=(Get-FileHash -LiteralPath (Join-Path $oracle 'identity.json')).Hash;probeSha256=(Get-FileHash -LiteralPath $exe).Hash;monoSha256=(Get-FileHash -LiteralPath $mono).Hash;compilerSha256=(Get-FileHash -LiteralPath $compiler).Hash;harnessSha256=(Get-FileHash -LiteralPath $harness).Hash}|ConvertTo-Json|Set-Content (Join-Path $output 'identity.json')
'PASS: repeated managed24 arithmetic against physical oracle; zero prewarmed allocation; protected files unchanged.'
