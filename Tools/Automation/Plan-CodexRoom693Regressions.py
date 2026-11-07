from pathlib import Path
import json
r=Path.cwd();a=r/'Tools/Artifacts/Room693';python='C:/Python314/python.exe'
stages=[]
for name,runner,run,mode,reason,reaches in [
 ('music-reset','Test-CodexRoom693.py','CodexRoom693PlayerMusicD','music','Record draw/cache/preparation and Room profile changed; old691 Music proof cannot establish693D reset/profile behavior.','TITLE→ROOM Music38/track2/cancel→Return9→fresh TITLE; both initial and reset Gallery live-preparation hook with guard inactive.'),
 ('normal-title','Test-CodexRoom693.py','CodexRoom693PlayerTitleD','title','Prove user-style Title handoff without test attachment after metadata-backed Gallery preparation; existing driver passes do not establish this admission.','Normal isolated Title/Room/Gallery profile reaches native TITLE1052; live catalog hook precedes local input and safe Title capture.'),
 ('extra-default','Test-CodexExtra690.py','CodexRoom693PlayerExtraD','extra','Shared image/cache/record code changed. Flag-default-off source/control behavior needs current-binary regression across another profile; old690B pass cannot establish693D behavior.','TITLE5→SC2800 first message boundary plus full glyph scan oracle, default Gallery flag absent/source exclusion null/record override null. No scene exports or deeper progression.')]:
 stages.append(dict(name=name,command=[python,'-I','-S','-B','-X','utf8','Tools/Automation/'+runner,run,'CodexRoom693D',mode],reason=reason,reaches=reaches,timeoutSeconds=650))
p=a/'regression-plan.json';assert not p.exists();p.write_text(json.dumps(dict(milestone='693',changed=['Canonical image preparation/cache/record draw','Opt-in Room/Gallery cold and live initialization/profile/input dispatch'],stopOnFailure=True,stages=stages),indent=2)+'\n',encoding='utf-8')
