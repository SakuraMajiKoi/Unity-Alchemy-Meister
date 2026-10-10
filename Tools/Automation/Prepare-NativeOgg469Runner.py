"""Create the bounded exact-build runner using retained fixture provenance."""
from pathlib import Path
r=Path.cwd();a=r/'Tools/Automation';s=(a/'Test-NativeGenuineStream467.ps1').read_text(encoding='utf-8')
start=s.index('$baselineManifest=');end=s.index('for($repeat=',start);s=s[:start]+s[end:]
s=s.replace('Test-NativeGenuineStream467.ps1','Test-NativeOgg469.ps1').replace('PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE','PASS_SCOPED_NATIVE_OGG_FAMILY_ORACLE')
s=s.replace("-or$result.decodedBooks -le 0-or$result.audioPackets -ne 540-or$result.preflights -ne 1056-or$result.frames -le 0",'-or$result.packets -ne 564-or$result.pages -le 0-or$result.retirements -le 0')
s='\n'.join(line for line in s.splitlines() if 'Genuine initialization changed established whole PCM output' not in line)+'\n'
s=s.replace(",$baselineRef.path,'Tools/Artifacts/CombatC3Animated/NativeStream423Acceptance.json'",'')
s=s.replace('genuine owned-fixture native whole float PCM twice','native owned-fixture Ogg page/packet/lifetime family twice')
(a/'Test-NativeOgg469.ps1').write_text(s,encoding='utf-8');print('Created bounded owned Ogg runner')
