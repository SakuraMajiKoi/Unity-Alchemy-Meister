param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,
 [Parameter(Mandatory=$true)][ValidatePattern("^[0-9a-fA-F]{8}$")][string]$Start,
 [Parameter(Mandatory=$true)][ValidatePattern("^[0-9a-fA-F]{8}$")][string]$End)
$ErrorActionPreference='Stop'
if(($InstructionStart -or $InstructionEnd) -and (-not $InstructionStart -or -not $InstructionEnd -or $Addresses.Count -ne 1 -or $DataReferences -or $FieldOffsets)){throw 'Instruction range requires one function address and both bounds'}
if($FieldOffsets -and $DataReferences){throw 'Numeric field scan and data references are separate exports'}
$root=(Get-Location).Path
$output=[IO.Path]::GetFullPath((Join-Path $root $ArtifactDirectory))
if(-not $output.StartsWith($root+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or(Test-Path -LiteralPath $output)){throw 'Fresh workspace evidence required'}
New-Item -ItemType Directory -Path $output|Out-Null
$original=Join-Path $root 'Original Translated Game/age.exe'
$hash=(Get-FileHash -LiteralPath $original).Hash
if($hash -ne '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'){throw 'Native reference identity changed'}
$info=[Diagnostics.ProcessStartInfo]::new('pwsh');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.WorkingDirectory=$root
$ownedHome=Join-Path $root 'Tools/Artifacts/GhidraOwnedHome'
New-Item -ItemType Directory -Force -Path $ownedHome|Out-Null
$info.Environment['APPDATA']=$ownedHome
$info.Environment['JAVA_TOOL_OPTIONS']='-Duser.home="'+$ownedHome+'"'
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
foreach($arg in @('-NoProfile','-File','Tools/Automation/Start-Ghidra.ps1','-Headless','Tools/Artifacts/Ghidra','Kamidori','-process','age.exe','-readOnly','-noanalysis','-scriptPath','Tools/Automation/GhidraScripts')){$info.ArgumentList.Add($arg)}
foreach($arg in @('-postScript','DumpNativeInstructionWindow.java',$Start,$End,(Join-Path $ArtifactDirectory 'window.txt'))){$info.ArgumentList.Add($arg)}
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned native static export timeout'}
[IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
if($process.ExitCode -ne 0){throw 'Static export failed; inspect retained logs'}
if($stdout.Result -match 'Failed to find a supported JDK|ERROR REPORT SCRIPT ERROR') {throw 'Static export launcher/script failed; inspect retained logs'}
$path=Join-Path $output 'window.txt';if(-not(Test-Path -LiteralPath $path)){throw 'Missing static instruction window'}
$files=@(@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash})
if((Get-FileHash -LiteralPath $original).Hash -ne $hash){throw 'Original changed during static export'}
[ordered]@{status='PASS_STATIC_EXPORT';originalSha256=$hash;start=$Start;end=$End;files=$files;scope='Read-only Ghidra bounded numeric instruction window. Static evidence only; no original process/code execution or runtime parity acceptance.'}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'identity.json')
'PASS:bounded numeric instruction window statically exported.'
