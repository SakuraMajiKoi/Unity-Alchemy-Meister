"""Derive exact-binary472 build/test and check accepted PCM/S16 baselines."""
from pathlib import Path
r=Path.cwd()
s=(r/'Tools/Automation/Build-NativeOggInitialization471.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Build-NativeOggInitialization471','Build-NativeOggDecode472').replace("$generator='Tools/Automation/Prepare-NativeOggInitialization471.py'", "$generator='Tools/Automation/Prepare-NativeOggDecode472.py'")
s=s.replace('codec_ogg_initialization_oracle471.cpp','codec_ogg_decode_oracle472.cpp').replace('codec_ogg_initialization471.exe','codec_ogg_decode472.exe').replace("(Join-Path $folder 'block471_bridge.cpp')", "(Join-Path $folder 'decode472_bridge.cpp')")
s=s.replace("$sourcePins=$files|", "$files+=@('Tools/Automation/Prepare-NativeOggDecode472Runner.py','Tools/Automation/Prepare-NativeOggDecode472Sources.py','Tools/Automation/Generate-NativeOwnerDecode472Bridge.py','Tools/Automation/Prepare-NativeOggDecode472.py','Tools/Automation/Prepare-NativeOggInitialization471.py','Tools/Native/CodecOverlapOracle/codec_ogg_initialization_oracle471.cpp','Tools/Native/CodecOverlapOracle/native_owner_decode472_bridge.h')\n$sourcePins=$files|")
s=s.replace("$ownerAudit=Get-Content -LiteralPath (Join-Path $folder 'audit.json')", "$ownerAudit=Get-Content -LiteralPath (Join-Path $folder 'decode_audit.json')").replace("(Join-Path $relativeOutput 'audit.json')", "(Join-Path $relativeOutput 'decode_audit.json')").replace("(Join-Path $folder 'audit.json')).Hash", "(Join-Path $folder 'decode_audit.json')).Hash")
(r/'Tools/Automation/Build-NativeOggDecode472.ps1').write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeOggInitialization471.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Test-NativeOggInitialization471','Test-NativeOggDecode472').replace('PASS_SCOPED_NATIVE_OGG_INITIALIZATION_ORACLE','PASS_SCOPED_NATIVE_OGG_DECODE_ORACLE')
s=s.replace('$result.cases -ne 8-or$result.initializations -ne 16-or$result.decodedBooks -ne 672-or$result.reads -le 0-or$result.retirements -le 0', '$result.cases -ne 16-or$result.streams -ne 32-or$result.audioPackets -ne 2160-or$result.frames -ne 336896-or$result.preflights -ne 4224-or$result.integerBytes -ne 1198080-or$result.decodedBooks -ne 1344-or$result.reads -le 0-or$result.retirements -le 0')
needle='    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json"),$stdout.Result);'
check='''    $priorInteger=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeGenuineInteger468QualifiedCompared/repeat-0.json' -Raw|ConvertFrom-Json
    $priorFloat=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/NativeGenuineStream467BaselineCompared/repeat-0.json' -Raw|ConvertFrom-Json
    if($result.integerHashes.Count -ne 32-or$result.pcmHashes.Count -ne 32){throw 'Incomplete actual owner PCM hash list'}
    for($i=0;$i -lt 32;$i++){if($result.integerHashes[$i] -ne $priorInteger.integerHashes[[int][Math]::Floor($i/2)]-or$result.pcmHashes[$i] -ne $priorFloat.pcmHashes[[int][Math]::Floor($i/4)]){throw 'Genuine complete native owner changed accepted float/S16 baseline'}}
'''
assert needle in s;s=s.replace(needle,check+needle)
(r/'Tools/Automation/Test-NativeOggDecode472.ps1').write_text(s,encoding='utf-8')
print('PASS472 build/exact-binary runner plus float/integer baselines prepared')
