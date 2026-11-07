from pathlib import Path
import json,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room700';suffix=sys.argv[1];assert suffix in ('A','B','C','D')
stages=[]
for name,tag,mode,reason in [
 ('replay-repeat','Repeat','replayrepeat','Shared Replay origin/physical/image/text predicates now have a manual-only branch; verify two entries with all agent guards active.'),
 ('gallery','Gallery','gallerynavigation','Gallery constructor/live image preparation now separates user and agent caches; prove opaque agent navigation/full viewer/return.'),
 ('music-reset','Music','music','Manual profile flag joins canonical options and must preserve guarded reset epoch and Sound owners.'),
 ('appendix','Appendix','appendixtour','Manual profile omits Appendix presentation override; guarded default must still retain origin until return.'),
 ('normal-title','Title','title','Verify same-binary normal local-input Title before adopting any user wrapper.')]:
 stages.append(dict(name=name,command=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-CodexRoom700.py','CodexRoom700Player'+tag+suffix,'CodexRoom700'+suffix,mode],reason=reason,reaches='Known canonical Title/Room route with explicit quarantine flags, no user-only flag, safe Title export only; '+mode,timeoutSeconds=650))
stages.append(dict(name='default-off-extra',command=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-CodexTitle688.py','CodexRoom700PlayerExtra'+suffix,'CodexRoom700'+suffix,'extra'],reason='Ordinary scenario preparation was factored to share a supplied-root manual case; default root/dependency admission and actual Extra Stories must remain unchanged.',reaches='Original default-off Extra Stories→Field Mode, all Room/user flags absent.',timeoutSeconds=650))
p=a/('acceptance-plan'+suffix+'.json');assert not p.exists();p.write_text(json.dumps(dict(milestone='700',changed=['Explicit manual-only user presentation profile; guarded agents/defaults unchanged','Normal images/text preparation in a fresh user-owned cache after existing exact first-scene capability; default source guards unchanged','Capture/diagnostic incompatibility and hard export refusal','Shared Gallery/Replay/Appendix owners retain guarded automation'],stopOnFailure=True,stages=stages),indent=2),encoding='utf-8')
