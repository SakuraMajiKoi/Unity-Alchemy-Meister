from pathlib import Path
import json,sys
r=Path.cwd();a=r/'Tools/Artifacts/Room697';suffix=sys.argv[1];assert suffix in ('A','B','C','D')
stages=[]
for name,tag,mode,reason,reaches in [
 ('replay-navigation','Navigation','replaynavigation','New input-only fixture must reach actual page/category callbacks, pre-decode protected source guard and return. Metadata cannot establish native input/render lifecycle.','Initial8 black thumbnail centers/optional presentation; native Left/Right wrap, every category via wheel plus both directions/restoration and clean Room return.'),
 ('normal-title','Title','title','User wrapper needs same-binary ordinary input admission; no diagnostic driver attached.','Normal Title1052 after unchanged combined696 preparation; actual local input handoff.')]:
 stages.append(dict(name=name,command=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Test-CodexReplay697.py','CodexReplay697Player'+tag+suffix,'CodexReplay697'+suffix,mode],reason=reason,reaches=reaches,timeoutSeconds=650))
p=a/('acceptance-plan'+suffix+'.json');assert not p.exists();p.write_text(json.dumps(dict(milestone='697',changed=['Input-only Replay page/category fixture and diagnostic-mode dispatch only; production dependencies pinned to696A'],stopOnFailure=True,stages=stages),indent=2),encoding='utf-8')
