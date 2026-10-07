param([string]$ArtifactDirectory = 'Tools/Artifacts/CombatC2b/Native',
    [string[]]$Addresses = @('004695b0','00467fe0','004693e0','00411a40','0048ff60'),
    [switch]$FindMovieFields,[switch]$MovieOwnerTables,
    [string[]]$InstructionNeedles = @(),
    [string]$DisassemblyStart = '',[string]$DisassemblyEnd = '')
$ErrorActionPreference = 'Stop'
if (($DisassemblyStart -eq '') -ne ($DisassemblyEnd -eq '')) { throw 'Provide both disassembly range bounds.' }
if ($DisassemblyStart -ne '' -and ($DisassemblyStart -notmatch '^[0-9a-fA-F]{8}$' -or $DisassemblyEnd -notmatch '^[0-9a-fA-F]{8}$')) { throw 'Disassembly bounds require eight hexadecimal digits.' }
New-Item -ItemType Directory -Force $ArtifactDirectory | Out-Null
$taskStart = [System.Diagnostics.ProcessStartInfo]::new()
$taskStart.FileName = (Get-Process -Id $PID).Path
$taskStart.UseShellExecute = $false
$taskStart.CreateNoWindow = $true
$taskStart.RedirectStandardOutput = $true
$taskStart.RedirectStandardError = $true
foreach ($argument in @('-NoProfile','-File','Tools/Automation/Start-Ghidra.ps1','-Headless',
    'Tools/Artifacts/Ghidra','Kamidori','-process','age.exe','-readOnly','-noanalysis',
    '-scriptPath','Tools/Automation/GhidraScripts')) { $taskStart.ArgumentList.Add($argument) }
foreach ($argument in @('-postScript','DumpFpuOwnership.java',"$ArtifactDirectory/fpu-ownership.txt")) { $taskStart.ArgumentList.Add($argument) }
foreach ($argument in @('-postScript','DumpCombatServiceEvidence.java',"$ArtifactDirectory/constants.txt",
    '-log',"$ArtifactDirectory/ghidra.log")) { $taskStart.ArgumentList.Add($argument) }
$taskProcess = [System.Diagnostics.Process]::Start($taskStart)
$taskOutput = $taskProcess.StandardOutput.ReadToEndAsync()
$taskError = $taskProcess.StandardError.ReadToEndAsync()
if (-not $taskProcess.WaitForExit(180000)) { $taskProcess.Kill($true); throw 'Owned Ghidra timed out.' }
[System.IO.File]::WriteAllText((Join-Path $PWD "$ArtifactDirectory/stdout.log"),$taskOutput.Result)
[System.IO.File]::WriteAllText((Join-Path $PWD "$ArtifactDirectory/stderr.log"),$taskError.Result)
if ($taskProcess.ExitCode -ne 0) { throw "Ghidra exit $($taskProcess.ExitCode)." }
if (-not (Test-Path -LiteralPath "$ArtifactDirectory/fpu-ownership.txt")) {throw 'Missing FPU ownership evidence'}
"PASS: read-only FPU sites/references retained in $ArtifactDirectory/fpu-ownership.txt"
