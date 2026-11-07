$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$taskOut=Join-Path $taskRoot 'Tools/Artifacts/Save767/TextAuditC'
$null=New-Item -ItemType Directory -Path $taskOut -ErrorAction Stop
$taskDll=Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/Build/CombatBoundaryProbe.dll'
$taskIdentity=Get-Content -Raw (Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/execution.json') | ConvertFrom-Json
if((Get-FileHash -Algorithm SHA256 -LiteralPath $taskDll).Hash.ToLowerInvariant() -ne $taskIdentity.assemblySha256){throw 'Frozen component assembly identity mismatch'}
$null=[System.Reflection.Assembly]::LoadFrom($taskDll)
$taskVfs=[Kamidori.Vfs.LegacyGameVfs]::WithBuiltInAppends((Join-Path $taskRoot 'Ported Game/Original Game'),(Join-Path $taskOut 'NoMods'),(Join-Path $taskOut 'NoRemaster'))
$taskBytes=$taskVfs.ResolveNumeric(17529).ReadAllBytes()
$taskScript=[Kamidori.Scripting.Sys4ScriptParser]::Parse($taskBytes)
$taskRows=@($taskScript.Instructions | Where-Object {
    $_.Opcode -eq 0x1aa -or ($_.Opcode -eq 0x192 -and $_.Arguments[0].Type -eq 11 -and $_.Arguments[0].RawValue -le 16) -or ($_.Opcode -eq 0x61 -and $_.Arguments[0].Type -eq 14)
} | ForEach-Object {
    $taskIns=$_
    [ordered]@{offset=$taskIns.ByteOffset;opcode=$taskIns.Opcode;args=@($taskIns.Arguments | ForEach-Object {[ordered]@{type=$_.Type;raw=$_.RawValue}})}
})
$taskResult=[ordered]@{status='PINNED_NUMERIC_SOURCE_SITES_ONLY';sourceId=17529;sourceSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($taskBytes)).ToLowerInvariant();assemblySha256=$taskIdentity.assemblySha256;instructions=$taskRows;scope='Read-only numeric1AA/local string assignments/local string-pointer bindings;no literal/string data, pixels, voice or VM execution. Local<=16 is a bounded investigation filter, not an engine constant.'}
$taskResult | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $taskOut 'result.json') -Encoding utf8NoBOM
Write-Output ('Numeric source sites: '+$taskRows.Count)
$taskRows | ConvertTo-Json -Depth 8
