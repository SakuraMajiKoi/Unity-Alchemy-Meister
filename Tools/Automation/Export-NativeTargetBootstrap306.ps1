param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,
 [ValidatePattern('^[0-9a-fA-F]{8}$')][string[]]$Addresses=@('00481c60','00481d70','00481fb0','00481cc0'),[switch]$DataReferences,[switch]$FieldOffsets,
 [ValidatePattern('^[0-9a-fA-F]{8}$')][string]$InstructionStart,
 [ValidatePattern('^[0-9a-fA-F]{8}$')][string]$InstructionEnd)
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
# Targets come from references to proved native source creator0047D980 and
# selected-target480020; no original instruction executes during export.
$info=[Diagnostics.ProcessStartInfo]::new('pwsh');$info.UseShellExecute=$false;$info.CreateNoWindow=$true
$info.WorkingDirectory=$root
$ownedHome=Join-Path $root 'Tools/Artifacts/GhidraOwnedHome'
New-Item -ItemType Directory -Force -Path $ownedHome|Out-Null
$info.Environment['APPDATA']=$ownedHome
$info.Environment['JAVA_TOOL_OPTIONS']='-Duser.home="'+$ownedHome+'"'
$info.RedirectStandardOutput=$true;$info.RedirectStandardError=$true
foreach($arg in @('-NoProfile','-File','Tools/Automation/Start-Ghidra.ps1','-Headless','Tools/Artifacts/Ghidra','Kamidori','-process','age.exe','-readOnly','-noanalysis','-scriptPath','Tools/Automation/GhidraScripts')){$info.ArgumentList.Add($arg)}
$scriptName=if($DataReferences){'DumpNativeDataReferences.java'}else{'DumpNativeEvidence.java'}
$prefix=if($DataReferences){'data'}else{'function'}
if($FieldOffsets){
 foreach($arg in @('-postScript','DumpNativeFieldOffsets.java',(Join-Path $ArtifactDirectory 'numeric-field-references.txt'))){$info.ArgumentList.Add($arg)}
 foreach($address in $Addresses){$info.ArgumentList.Add($address)}
}else{
 foreach($address in $addresses){foreach($arg in @('-postScript',$scriptName,$address,(Join-Path $ArtifactDirectory "$prefix-$address.txt"))){$info.ArgumentList.Add($arg)};if($InstructionStart){$info.ArgumentList.Add($InstructionStart);$info.ArgumentList.Add($InstructionEnd)}}
}
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(180000)){$process.Kill($true);throw 'Owned native static export timeout'}
[IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
if($process.ExitCode -ne 0){throw 'Static export failed; inspect retained logs'}
if($stdout.Result -match 'Failed to find a supported JDK|ERROR REPORT SCRIPT ERROR') {throw 'Static export launcher/script failed; inspect retained logs'}
$files=@();$expectedFiles=if($FieldOffsets){@('numeric-field-references.txt')}else{@($addresses|ForEach-Object{"$prefix-$_.txt"})}
foreach($name in $expectedFiles){$path=Join-Path $output $name;if(-not(Test-Path -LiteralPath $path)){throw 'Missing native static export'};$files+=@{path=$path;sha256=(Get-FileHash -LiteralPath $path).Hash}}
if((Get-FileHash -LiteralPath $original).Hash -ne $hash){throw 'Original changed during static export'}
[ordered]@{status='PASS_STATIC_EXPORT';originalSha256=$hash;addresses=$addresses;files=$files;scope='Read-only Ghidra source/target bootstrap references. Static evidence only; no original process/code execution or runtime parity acceptance.'}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'identity.json')
'PASS:requested native source/target functions statically exported.'
