param(
    [Parameter(Mandatory)][string]$FirstDirectory,
    [Parameter(Mandatory)][string]$SecondDirectory,
    [Parameter(Mandatory)][string]$OutputPath
)
$ErrorActionPreference = 'Stop'
$workspace = (Get-Location).Path
$output = [IO.Path]::GetFullPath($OutputPath, $workspace)
if (-not $output.StartsWith($workspace + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Budget evidence outside workspace' }
New-Item -ItemType Directory -Force (Split-Path -Parent $output) | Out-Null
$firstIdentity = Get-Content -LiteralPath (Join-Path $FirstDirectory 'identity.json') -Raw | ConvertFrom-Json
$secondIdentity = Get-Content -LiteralPath (Join-Path $SecondDirectory 'identity.json') -Raw | ConvertFrom-Json
foreach ($property in @('assemblySha256', 'integerKernelSha256', 'pixelKernelSha256', 'workerSha256', 'mode', 'systemClock')) {
    if ($firstIdentity.$property -ne $secondIdentity.$property) { throw "Incomparable gameplay identity: $property" }
}
if (-not $firstIdentity.gameplayProfile -or -not $secondIdentity.gameplayProfile) { throw 'Gameplay profiles required' }
if ([IO.Path]::GetFullPath($FirstDirectory) -eq [IO.Path]::GetFullPath($SecondDirectory)) { throw 'Two independent runs required' }
function Read-GameplayRun([string]$directory) {
    $lines = Get-Content -LiteralPath (Join-Path $directory 'result.txt')
    $summary = @($lines | Where-Object { $_ -like 'gameplay_budget=*setup-capture-save-replay-excluded' })
    if ($summary.Count -ne 1 -or -not ($lines -like 'compact_save=PASS:*')) { throw 'Incomplete gameplay/save proof' }
    if ($summary[0] -notmatch ':longest_slow_run(?<length>\d+):') { throw 'Missing consecutive-frame measurement' }
    $consecutive = [int]$Matches.length
    $groups = @{}
    foreach ($line in $lines) {
        if ($line -match '^gameplay_slow_frame=(?<frame>\d+):from(?<source>[^:]+):to(?<target>[^:]+):ms(?<cost>[\d.]+):') {
            $key = "$($Matches.source)->$($Matches.target)"
            if (-not $groups.ContainsKey($key)) { $groups[$key] = [Collections.Generic.List[object]]::new() }
            $groups[$key].Add([ordered]@{ frame = [int]$Matches.frame; milliseconds = [double]::Parse($Matches.cost, [Globalization.CultureInfo]::InvariantCulture) })
        }
    }
    return @{ summary = $summary[0]; consecutive = $consecutive; groups = $groups }
}
$first = Read-GameplayRun $FirstDirectory
$second = Read-GameplayRun $SecondDirectory
$repeated = @($first.groups.Keys | Where-Object { $second.groups.ContainsKey($_) } | Sort-Object)
$fail = $first.consecutive -ge 2 -or $second.consecutive -ge 2 -or $repeated.Count -gt 0
$evidence = [ordered]@{
    passed = -not $fail
    budgetMilliseconds = 16.67
    identity = $firstIdentity
    first = $first
    second = $second
    repeatedGameplayBoundaries = $repeated
    interpretation = 'Only active gameplay VM/composition/upload. Setup, loading, captures and save replay excluded. Repeated owner-boundary overruns require correction or explicit visible-stall attribution; averages cannot waive them.'
}
$evidence | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $output
if ($fail) { throw "Repeatable gameplay overruns: $($repeated -join ', ')" }
Write-Output 'Gameplay frame comparison PASS'
