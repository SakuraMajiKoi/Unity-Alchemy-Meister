$ErrorActionPreference='Stop'
$taskRoot=(Get-Location).Path
$taskOut=Join-Path $taskRoot 'Tools/Artifacts/Save767/TextAuditA'
$null=New-Item -ItemType Directory -Path $taskOut -ErrorAction Stop
$taskDll=Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/Build/CombatBoundaryProbe.dll'
$taskIntent=Get-Content -Raw (Join-Path $taskRoot 'Tools/Artifacts/Save767/HeadlessB/execution.json') | ConvertFrom-Json
if((Get-FileHash -Algorithm SHA256 -LiteralPath $taskDll).Hash.ToLowerInvariant() -ne $taskIntent.assemblySha256){throw 'Frozen component assembly identity mismatch'}
$null=[System.Reflection.Assembly]::LoadFrom($taskDll)
$taskVfs=[Kamidori.Vfs.LegacyGameVfs]::WithBuiltInAppends((Join-Path $taskRoot 'Ported Game/Original Game'),(Join-Path $taskOut 'NoMods'),(Join-Path $taskOut 'NoRemaster'))
$taskBytes=$taskVfs.ResolveNumeric(17529).ReadAllBytes()
$taskSourceHash=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($taskBytes)).ToLowerInvariant()
$taskReference=Join-Path $taskRoot 'Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN'
$taskReferenceHash=(Get-FileHash -Algorithm SHA256 -LiteralPath $taskReference).Hash.ToLowerInvariant()
$taskScript=[Kamidori.Scripting.Sys4ScriptParser]::Parse($taskBytes)
$taskRows=@($taskScript.Instructions | Where-Object {$_.ByteOffset -ge 0x64c0 -and $_.ByteOffset -le 0x6550} | ForEach-Object {
    $taskIns=$_
    [ordered]@{offset=$taskIns.ByteOffset;opcode=$taskIns.Opcode;args=@($taskIns.Arguments | ForEach-Object {[ordered]@{type=$_.Type;raw=$_.RawValue}})}
})
$taskResult=[ordered]@{status='PINNED_NUMERIC_CALLSITE_ONLY';sourceId=17529;sourceSha256=$taskSourceHash;readableReferenceSha256=$taskReferenceHash;matchesReadable=($taskSourceHash -eq $taskReferenceHash);assemblySha256=$taskIntent.assemblySha256;instructions=$taskRows;scope='Read-only effectiveVFS/SAVE numeric instructions near failed204. No strings, glyphs, pixels, voices or VM execution; mismatched Readable reference is not used as source proof.'}
$taskResult | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $taskOut 'result.json') -Encoding utf8NoBOM
$taskResult | ConvertTo-Json -Depth 8
