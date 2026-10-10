param([Parameter(Mandatory=$true)][string]$PreparedDirectory,[Parameter(Mandatory=$true)][string]$ArtifactDirectory)
$ErrorActionPreference='Stop';$root=(Get-Location).Path
$artifactRoot=[IO.Path]::GetFullPath((Join-Path $root 'Tools/Artifacts'))+[IO.Path]::DirectorySeparatorChar
$prepared=[IO.Path]::GetFullPath((Join-Path $root $PreparedDirectory));$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $prepared.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or -not $output.StartsWith($artifactRoot,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh owned evidence directory required'}
function Pin([string]$Path){@{path=$Path.Substring($root.Length+1).Replace('\','/');sha256=(Get-FileHash -LiteralPath $Path).Hash}}
function Verify($Refs){foreach($ref in $Refs){if((Get-FileHash -LiteralPath (Join-Path $root $ref.path)).Hash -ne $ref.sha256){throw "Changed identity:$($ref.path)"}}}
function Owned([string]$Executable,[string[]]$Arguments,[string]$Log,[int]$Timeout){
 $info=[Diagnostics.ProcessStartInfo]::new($Executable);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WindowStyle='Hidden';$info.WorkingDirectory=$root;$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true;foreach($argument in $Arguments){$info.ArgumentList.Add($argument)}
 $process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync();$timer=[Diagnostics.Stopwatch]::StartNew();$timeout=-not $process.WaitForExit($Timeout);if($timeout){$process.Kill($true);$process.WaitForExit()};$timer.Stop()
 [IO.File]::WriteAllText($Log+'.stdout.log',$stdout.GetAwaiter().GetResult());[IO.File]::WriteAllText($Log+'.stderr.log',$stderr.GetAwaiter().GetResult());@{exitCode=$process.ExitCode;timedOut=$timeout;seconds=$timer.Elapsed.TotalSeconds}|ConvertTo-Json|Set-Content -LiteralPath ($Log+'.process.json')
 if($timeout-or$process.ExitCode -ne 0){throw "Owned process failed:$Log"};$process.Dispose()
}
$identityPath=Join-Path $prepared 'identity.json';$build=Get-Content -LiteralPath $identityPath -Raw|ConvertFrom-Json
if($build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'){throw 'Successful exact native build required'}
$pins=@($build.publicSources)+@($build.sourcePins)+@($build.generatedIncludes)+@($build.responseFiles)+@($build.audits)+@($build.acceptances)+@($build.protected)+@($build.binary)
Verify $pins
$binary=Join-Path $root $build.binary.path;if((Get-Item -LiteralPath $binary).LastWriteTimeUtc.Ticks -ne ([DateTime]$build.binary.writtenUtc).ToUniversalTime().Ticks){throw 'Exact binary timestamp changed'}
$fixtureRoot='Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0'
$prior=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggVtable481Compared/identity.json' -Raw|ConvertFrom-Json
$fixtures=@($prior.fixtures);Verify ($fixtures+@($prior.provenance));if($fixtures.Count -ne 4){throw 'Four proven owned fixtures required'}
New-Item -ItemType Directory -Path $output|Out-Null
$files=@('Tools/Probes/NativeSoundLifetime484/Host.cs','Ported Game/Assets/Scripts/Sys4NativeSoundBankGate.cs','Ported Game/Assets/Scripts/Sys4NativeSoundBufferPlayback.cs','Ported Game/Assets/Scripts/Sys4NativeSoundStreamRefill.cs')
$sourcePins=@($files|ForEach-Object {Pin (Join-Path $root $_)})+@(Pin $PSCommandPath)
$project=Join-Path $output 'Host.csproj';$xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'
foreach($file in $files){$xml+='<Compile Include="'+[Security.SecurityElement]::Escape((Join-Path $root $file))+'" />'};$xml+='</ItemGroup></Project>';[IO.File]::WriteAllText($project,$xml)
Owned 'dotnet.exe' @('build',$project,'--configuration','Release','--output',(Join-Path $output 'Host')) (Join-Path $output 'managed-build') 180000
$hostAssembly=Join-Path $output 'Host/Host.dll';$binaries=@((Pin $hostAssembly),(Pin (Join-Path $output 'Host/Host.runtimeconfig.json')),$build.binary)
$reports=@();$results=@()
for($repeat=0;$repeat -lt 2;$repeat++){
 $run=Join-Path $output "repeat-$repeat";$arguments=@($hostAssembly,$run,$binary,(Join-Path $root 'Original Translated Game/age.exe'))+@($fixtures|ForEach-Object {Join-Path $root $_.path})
 Owned 'dotnet.exe' $arguments (Join-Path $output "repeat-$repeat") 180000
 $report=Join-Path $run 'comparison484.json';$result=Get-Content -LiteralPath $report -Raw|ConvertFrom-Json
 if($result.status -ne 'PASS_SCOPED_NATIVE_MANAGED_SOUND_SETUP_LIFETIME'-or$result.cases -ne 32-or$result.actions -lt 90-or$result.workerCalls -le 0-or$result.decodeCalls -le 0-or$result.checks -ne $result.actions*4-or$result.integerBytes -le 1198080){throw 'Incomplete genuine joined workload'}
 $results+=,$result;$reports+=@((Pin $report),(Pin (Join-Path $run 'native-ring484.json')),(Pin (Join-Path $run 'managed-ring484.json')),(Pin (Join-Path $run 'native-process484.json')))
 Verify ($pins+$fixtures+$binaries+$sourcePins)
}
if(($results[0]|ConvertTo-Json -Compress)-ne($results[1]|ConvertTo-Json -Compress)){throw 'Joined report nondeterministic'}
@{status='PASS_SCOPED_NATIVE_MANAGED_SOUND_SETUP_LIFETIME';build=(Pin $identityPath);binaries=$binaries;reports=$reports;results=$results;sources=$sourcePins;fixtures=$fixtures;provenance=$prior.provenance;protected=$build.protected;scope=$results[0].scope}|ConvertTo-Json -Depth 12|Set-Content -LiteralPath (Join-Path $output 'identity.json')
'PASS: actual native joined ring/genuine codec/event worker twice; independent existing C# protocol replay; factory off.'
