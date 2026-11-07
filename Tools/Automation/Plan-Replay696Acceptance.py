from pathlib import Path
import json,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room696';suffix=sys.argv[1];assert suffix in ('A','B','C','D')
stages=[]
for name,tag,mode,reason,reaches in [
 ('replay-shell','Shell','replayshell','New source exclusion/header preparation, physical record predicate and cold admission need actual Replay proof. Metadata checks cannot establish rendering/input/return.','TITLE2→ROOM1→HMODE75C, all8 black thumbnail centers/optional presentation, raw right cancel→clean Room. No entry selection.'),
 ('gallery','Gallery','gallerynavigation','Replay source union and composed record/voice predicates share Gallery preparation; unchanged695F cannot establish the new joined profile.','Gallery page/category round trip, optional50332358 black destination, four diagnostic pan clamps/restoration, next/Cancel→Room.'),
 ('music-reset','Music','music','Title live reconciliation and new source union run in initial and reset epochs; prove Music/Room reset remains usable.','Room Music selection/cancel/Return9→fresh Title, both metadata preparation epochs.'),
 ('appendix','Appendix','appendixtour','Replay origin voice/record predicates compose Gallery/Appendix; require same-binary opaque Appendix lifecycle proof.','Three visits/both opaque outcomes/repeat/top and nested Cancel/RMB; background/voice retained.'),
 ('normal-title','Title','title','Corrected normal user launcher must reach local Title input with Replay flag and no diagnostic attached.','Ordinary TITLE1052 after combined preparation, no automatic Room entry.')]:
 stages.append(dict(name=name,command=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-CodexReplay696.py','CodexReplay696Player'+tag+suffix,'CodexReplay696'+suffix,mode],reason=reason,reaches=reaches,timeoutSeconds=650))
p=a/('acceptance-plan'+suffix+'.json');assert not p.exists();p.write_text(json.dumps(dict(milestone='696',changed=['Opt-in Replay shell cold admission/preparation/metadata source union','Composed physical record and retained origin/voice guard','Replay UI readiness and input-only shell/cancel fixture'],stopOnFailure=True,stages=stages),indent=2),encoding='utf-8')
