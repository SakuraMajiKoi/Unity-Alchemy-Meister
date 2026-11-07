"""One frozen707C binary, sequential guarded cross-mode diagnostic routes."""
from pathlib import Path
import json,subprocess,sys,time
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707/AcceptanceC';a.mkdir();build='CodexOpcode707C'
routes=[
 ('Church','Test-Church707.py',[],'Field Mode objects/victory -> Workshop Mode full Enhance -> Town -> Church/Shop twice at low funds'),
 ('VN','Test-CodexVisualNovel679.py',['unused707'],'Visual Novel Mode controls/crafting/Workshop return; removes legacy named-state write switch'),
 ('Map','Test-CodexTown683.py',['repeat-shop'],'Map Mode -> Town -> repeated Church/Shop -> Town'),
 ('Arena','Test-CodexArena684.py',['arena684'],'Map Mode/Town/Arena highest-level roster/combat/outcome -> Town'),
 ('Title','Test-CodexTitle688.py',['title'],'Default-off canonical Title'),
 ('Extra','Test-CodexExtra690.py',['extra'],'Extra Stories safe entry/first message boundary, no scene exports'),
 ('Gallery','Test-GalleryClothing704.py',['galleryclothing704'],'Guarded Gallery all live wardrobe choices/navigation, protected layers excluded'),
 ('Replay','Test-Collection704.py',['replaycatalog704'],'Guarded reviewed Replay52 roots plus repeat/skip; black/ID-only/voice suppressed, no protected capture'),
 ('Music','Test-CodexRoom700.py',['music'],'Room Music/native reset/clean Title return with collection guards'),
 ('Appendix','Test-CodexRoom700.py',['appendixtour'],'Guarded Appendix background-only navigation/cancel'),
 ('Entry','Test-Enhance705.py',[],'Exact fresh Workshop manual-launch Enhance entry route without purchases')]
plan=[dict(stage=label,runner=script,run='CodexOpcode707Player'+label+'C',args=extra,reason=reason) for label,script,extra,reason in routes]
(a/'plan.json').write_text(json.dumps(dict(build=build,stopOnFailure=True,sourceFrozen=True,scope='One binary coverage, not all437 opcode semantics or timing acceptance',routes=plan),indent=2));stages=[]
for row in plan:
 cmd=['C:/Python314/python.exe','-I','-S','-B','-X','utf8','Tools/Automation/Run-Opcode707Route.py',row['runner'],row['run'],build]+row['args'];start=time.monotonic()
 with (a/(row['stage']+'.log')).open('xb') as f:x=subprocess.run(cmd,cwd=r,stdout=f,stderr=subprocess.STDOUT,timeout=1400)
 d=dict(**row,exit=x.returncode,seconds=time.monotonic()-start,command=cmd);stages.append(d);(a/'stages.json').write_text(json.dumps(stages,indent=2));print(row['stage'],x.returncode,round(d['seconds'],1),flush=True)
 if x.returncode:sys.exit(x.returncode)
print('PASS all11 guarded same707C build routes; ready for coverage aggregation')
