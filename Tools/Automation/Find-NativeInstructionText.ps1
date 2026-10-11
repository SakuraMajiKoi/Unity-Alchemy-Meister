param([Parameter(Mandatory=$true)][string]$ArtifactDirectory,[string[]]$Needles=@(),[ValidatePattern('^[0-9a-fA-F]{8}$')][string[]]$Functions=@(),[ValidatePattern('^[0-9a-fA-F]{8}$')][string[]]$Strings=@())
# Read-only Ghidra instruction-text search and function evidence over age.exe (owned home, -readOnly -noanalysis).
if($Needles.Count+$Functions.Count+$Strings.Count -eq 0){throw 'Nothing to export'}
$ErrorActionPreference='Stop'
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
for($n=0;$n -lt $Needles.Count;$n++){foreach($arg in @('-postScript','FindInstructionText.java',$Needles[$n].ToLowerInvariant(),(Join-Path $ArtifactDirectory "find-$n.txt"))){$info.ArgumentList.Add($arg)}}
foreach($f in $Functions){foreach($arg in @('-postScript','DumpNativeEvidence.java',$f,(Join-Path $ArtifactDirectory "function-$f.txt"))){$info.ArgumentList.Add($arg)}}
if($Strings.Count){foreach($arg in @('-postScript','DumpMemoryStrings.java',(Join-Path $ArtifactDirectory 'strings.txt'))+$Strings){$info.ArgumentList.Add($arg)}}
$process=[Diagnostics.Process]::Start($info);$stdout=$process.StandardOutput.ReadToEndAsync();$stderr=$process.StandardError.ReadToEndAsync()
if(-not $process.WaitForExit(600000)){$process.Kill($true);throw 'Owned native static search timeout'}
[IO.File]::WriteAllText((Join-Path $output 'stdout.log'),$stdout.Result);[IO.File]::WriteAllText((Join-Path $output 'stderr.log'),$stderr.Result)
if($process.ExitCode -ne 0){throw 'Static search failed; inspect retained logs'}
if($stdout.Result -match 'Failed to find a supported JDK|ERROR REPORT SCRIPT ERROR'){throw 'Static search launcher/script failed; inspect retained logs'}
$files=@(for($n=0;$n -lt $Needles.Count;$n++){$p=Join-Path $output "find-$n.txt";if(-not(Test-Path -LiteralPath $p)){throw "Missing search output $n"};[ordered]@{needle=$Needles[$n];path="find-$n.txt";sha256=(Get-FileHash -LiteralPath $p).Hash}})+@(foreach($f in $Functions){$p=Join-Path $output "function-$f.txt";if(-not(Test-Path -LiteralPath $p)){throw "Missing function evidence $f"};[ordered]@{function=$f;path="function-$f.txt";sha256=(Get-FileHash -LiteralPath $p).Hash}})+@(if($Strings.Count){$p=Join-Path $output 'strings.txt';if(-not(Test-Path -LiteralPath $p)){throw 'Missing string evidence'};[ordered]@{strings=$Strings;path='strings.txt';sha256=(Get-FileHash -LiteralPath $p).Hash}})
if((Get-FileHash -LiteralPath $original).Hash -ne $hash){throw 'Original changed during static search'}
[ordered]@{status='PASS_STATIC_SEARCH';originalSha256=$hash;files=$files;scope='Read-only Ghidra instruction-text search. Static evidence only; no original process/code execution.'}|ConvertTo-Json -Depth 4|Set-Content (Join-Path $output 'identity.json')
'PASS: static instruction-text search exported.'
