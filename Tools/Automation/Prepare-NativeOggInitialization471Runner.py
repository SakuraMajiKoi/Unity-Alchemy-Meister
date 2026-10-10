"""Derive new471 build/test scripts, preserving every accepted dependency."""
from pathlib import Path
r=Path.cwd()
s=(r/'Tools/Automation/Build-NativeGenuineStream467.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Build-NativeGenuineStream467','Build-NativeOggInitialization471')
s=s.replace("$generator='Tools/Automation/Generate-NativeGenuineStream467Headers.py'", "$generator='Tools/Automation/Prepare-NativeOggInitialization471.py'")
s=s.replace('codec_genuine_stream_oracle467.cpp','codec_ogg_initialization_oracle471.cpp').replace('codec_genuine_stream467.exe','codec_ogg_initialization471.exe')
s=s.replace("(Join-Path $fixture 'codec_genuine_stream_inverse_bridge467.cpp')", "(Join-Path $folder 'block471_bridge.cpp')")
s=s.replace("$sourcePins=$files|", "$files+=@('Tools/Automation/Prepare-NativeOggInitialization471Runner.py','Tools/Automation/Prepare-NativeOggInitialization471Sources.py','Tools/Automation/Prepare-NativeOggPreamble470.py','Tools/Automation/Audit-NativeOggOwner470.py','Tools/Automation/Generate-NativeOgg469Headers.py','Tools/Native/CodecOverlapOracle/codec_ogg_family_oracle469.cpp','Tools/Native/CodecOverlapOracle/codec_ogg_preamble_oracle470.cpp')\n$sourcePins=$files|")
s=s.replace("$identity=[ordered]@", "$ownerAudit=Get-Content -LiteralPath (Join-Path $folder 'audit.json') -Raw|ConvertFrom-Json;Pin-Refs $ownerAudit.evidence 'Actual owner initialization471 audit';$auditPins+=@(@{path=(Join-Path $relativeOutput 'audit.json').Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath (Join-Path $folder 'audit.json')).Hash})+@($ownerAudit.evidence)\n$oggAudit=Get-Content -LiteralPath (Join-Path $combat 'NativeOgg469FamilyAudit/audit.json') -Raw|ConvertFrom-Json;Pin-Refs $oggAudit.evidence 'Ogg469 audit';$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeOgg469FamilyAudit/audit.json')).Hash})+@($oggAudit.evidence)\n$identity=[ordered]@")
(r/'Tools/Automation/Build-NativeOggInitialization471.ps1').write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeOgg469.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Test-NativeOgg469','Test-NativeOggInitialization471').replace('PASS_SCOPED_NATIVE_OGG_FAMILY_ORACLE','PASS_SCOPED_NATIVE_OGG_INITIALIZATION_ORACLE').replace('BUILD_ONLY_NO_ORIGINAL_EXECUTION','BUILD_ONLY_NO_ORIGINAL_EXECUTION')
#467 build identity uses a slightly different status; preserve its exact ABI.
s=s.replace("$build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'", "$build.status -ne 'BUILD_ONLY_NO_ORIGINAL_EXECUTION'")
s=s.replace('$result.packets -ne 564-or$result.pages -le 0-or$result.retirements -le 0', '$result.initializations -ne 16-or$result.decodedBooks -ne 672-or$result.reads -le 0-or$result.retirements -le 0')
(r/'Tools/Automation/Test-NativeOggInitialization471.ps1').write_text(s,encoding='utf-8')
print('PASS471 build/test prepared; no execution')
