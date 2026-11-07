$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$taskOut=Join-Path $taskRoot 'Tools/Artifacts/Save767/TextAuditD'
$null=New-Item -ItemType Directory -Path $taskOut -ErrorAction Stop
$taskDll=Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/Build/CombatBoundaryProbe.dll'
$taskIdentity=Get-Content -Raw (Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/execution.json') | ConvertFrom-Json
if((Get-FileHash -Algorithm SHA256 -LiteralPath $taskDll).Hash.ToLowerInvariant() -ne $taskIdentity.assemblySha256){throw 'Frozen component assembly identity mismatch'}
$null=[System.Reflection.Assembly]::LoadFrom($taskDll)
$taskVfs=[Kamidori.Vfs.LegacyGameVfs]::WithBuiltInAppends((Join-Path $taskRoot 'Ported Game/Original Game'),(Join-Path $taskOut 'NoMods'),(Join-Path $taskOut 'NoRemaster'))
$taskBytes=$taskVfs.ResolveNumeric(17529).ReadAllBytes()
$taskScript=[Kamidori.Scripting.Sys4ScriptParser]::Parse($taskBytes)
$taskRows=@($taskScript.Instructions | Where-Object {$_.ByteOffset -ge 0x5300 -and $_.ByteOffset -le 0x5430} | ForEach-Object {
    $taskIns=$_
    [ordered]@{offset=$taskIns.ByteOffset;opcode=$taskIns.Opcode;args=@($taskIns.Arguments | ForEach-Object {[ordered]@{type=$_.Type;raw=$_.RawValue}})}
})
$taskResult=[ordered]@{status='PINNED_NUMERIC_COPY_SITES_ONLY';sourceId=17529;sourceSha256=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($taskBytes)).ToLowerInvariant();assemblySha256=$taskIdentity.assemblySha256;instructions=$taskRows;scope='Read-only bounded numeric1AA/pointer/string-copy sequence;no literal/string data, pixels, voice or VM execution.'}
$taskResult | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $taskOut 'result.json') -Encoding utf8NoBOM
foreach($taskRow in $taskRows){Write-Output (('{0:X}: {1:X} ' -f $taskRow.offset,$taskRow.opcode)+(($taskRow.args | ForEach-Object {('{0}:{1:X}' -f $_.type,$_.raw)}) -join ','))}
