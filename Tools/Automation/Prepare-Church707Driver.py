from pathlib import Path
r=Path.cwd()
p=r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalMap681.cs';s=p.read_text();assert 'bool startsInChurch' not in s
s=s.replace('IReadOnlyDictionary<int,Sys4ResolvedScript>? arenaScripts=null){','IReadOnlyDictionary<int,Sys4ResolvedScript>? arenaScripts=null,bool startsInChurch=false){').replace('phase=startsInMap?1:0;','phase=startsInChurch?4:startsInMap?1:0;');p.write_text(s)
p=r/'Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs';s=p.read_text().replace('enhance706Requested=false;enhance706=null;','enhance706Requested=false;enhance706=null;church707Requested=false;church707=null;');p.write_text(s)
p=r/'Tools/Automation/Test-Church707.py';s=(r/'Tools/Automation/Test-Enhance706.py').read_text().replace('enhance706-tour','church707-tour').replace('CANONICAL_ENHANCE706_READY','CANONICAL_CHURCH707_READY').replace("'--canonical-workshop-base-game']","'--canonical-workshop-base-game','--canonical-opcode-audit707']");p.write_text(s)
print('Native Church continuation fixture/runner prepared')
