"""Derive new build/test scripts; accepted469 scripts remain immutable."""
from pathlib import Path
r=Path.cwd()
p=r/'Tools/Automation/Build-NativeOgg469.ps1';s=p.read_text(encoding='utf-8-sig')
s=s.replace('Build-NativeOgg469','Build-NativeOggPreamble470').replace('codec_ogg_family_oracle469.cpp','codec_ogg_preamble_oracle470.cpp').replace('codec_ogg_family469.exe','codec_ogg_preamble470.exe')
s=s.replace("$folder=Join-Path $output 'x86';New-Item -ItemType Directory -Path $folder|Out-Null", "$folder=Join-Path $output 'x86'")
s=s.replace("& python Tools/Automation/Generate-NativeOgg469Headers.py --output (Join-Path $ArtifactDirectory 'x86/ogg_audit469.h')", "& python Tools/Automation/Prepare-NativeOggPreamble470.py --output-directory (Join-Path $ArtifactDirectory 'x86')")
s=s.replace("'Tools/Automation/Generate-NativeOgg469Headers.py','Tools/Automation/Audit-NativeOgg469.py'", "'Tools/Automation/Generate-NativeOgg469Headers.py','Tools/Automation/Audit-NativeOgg469.py','Tools/Automation/Prepare-NativeOggPreamble470.py','Tools/Automation/Prepare-NativeOggPreamble470Runner.py','Tools/Automation/Audit-NativeOggOwner470.py','Tools/Native/CodecOverlapOracle/codec_ogg_family_oracle469.cpp'")
s=s.replace("$generated=@('ogg_audit469.h')|ForEach-Object{Ref (Join-Path $ArtifactDirectory ('x86/'+$_))}", "$generated=@(@('ogg_audit469.h','ogg469_helpers.h','owner_audit470.h','audit.json','audit_preamble470.py')|ForEach-Object{Ref (Join-Path $ArtifactDirectory ('x86/'+$_))})")
s=s.replace("audits=@(Ref 'Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json')+@($audit.evidence)", "audits=@(Ref 'Tools/Artifacts/CombatC3Animated/NativeOgg469FamilyAudit/audit.json')+@($audit.evidence)+@((Get-Content -LiteralPath (Join-Path $folder 'audit.json') -Raw|ConvertFrom-Json).evidence)")
q=r/'Tools/Automation/Build-NativeOggPreamble470.ps1';q.write_text(s,encoding='utf-8')
p=r/'Tools/Automation/Test-NativeOgg469.ps1';s=p.read_text(encoding='utf-8-sig')
s=s.replace('Test-NativeOgg469','Test-NativeOggPreamble470').replace('PASS_SCOPED_NATIVE_OGG_FAMILY_ORACLE','PASS_SCOPED_NATIVE_OGG_PREAMBLE_ORACLE')
start=s.index("$fixtureRoot=");end=s.index('New-Item -ItemType Directory -Path $output',start)
s=s[:start]+"$fixtures=@();$provenance=@()\n"+s[end:]
s=s.replace("$result.packets -ne 564-or$result.pages -le 0-or$result.retirements -le 0", "$result.acquires -ne 20-or$result.releases -ne 20-or$result.rewinds -ne 8-or$result.retirements -ne 8")
start=s.rindex('$provenance=@(');end=s.index('[ordered]@{status=',start);s=s[:start]+s[end:]
assert '$process=[Diagnostics.Process]::Start' in s and '$reports[0]' in s
q=r/'Tools/Automation/Test-NativeOggPreamble470.ps1';q.write_text(s,encoding='utf-8')
print('PASS new bounded preamble build and exact-binary two-run scripts prepared')
