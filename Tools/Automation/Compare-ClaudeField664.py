"""Read-only evidence comparison; no state restoration or formal acceptance."""
from pathlib import Path
import json,hashlib
r=Path.cwd();base=r/'Tools/Artifacts/Frontend576'
ref=base/'CodexFieldDevelopment652ReferenceA';import sys
fast=base/sys.argv[1]
def load(p):return json.loads(p.read_text(encoding='utf-8'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert load(ref/'execution.json')['status']=='REFERENCE_READY'
assert load(fast/'execution.json')['status']=='PARTY_READY'
def fields(p):
    return dict(line.split('=',1) for line in p.read_text(encoding='utf-8').splitlines() if '=' in line)
a=fields(ref/'Reference/field-readiness.txt');b=fields(fast/'Reference/field-readiness.txt')
keys=['globalsSha256','script','depth','rng','inputCallback','bgm','advLatch','moviePending']
checks={k:a[k]==b[k] for k in keys}
checks['closureAndPartySources']=a['closure'].split(' publications=')[0]==b['closure'].split(' publications=')[0]
checks['exactGlobalBytes']=(ref/'Reference/field-globals.tsv').read_bytes()==(fast/'Reference/field-globals.tsv').read_bytes()
assert all(checks.values()),json.dumps(checks)
intent=load(fast/'intent.json')
events=(fast/'Reference/party-smoke-events.txt').read_text(encoding='utf-8').splitlines()
for e in ['weapon-removed:1000','weapon-restored:1000','FIELD-clothing-change-authored-refusal:101','skill-removed:40','skill-restored:40','authored-Status-after-actions-published','authored-Party-cancel-returned-FIELD']:assert e in events,e
cfg=(fast/'Reference/config-events.txt').read_text(encoding='utf-8').splitlines()
for e in ['open:page0-published FD49B=0','basic-objects-set:page0-published','basic-objects-restore:page0-published','text:page1-published','audio-se-off:page2-published','audio-se-on:page2-published','character:page3-published','gamepad:page3-published']:assert e in cfg,e
assert any(x.startswith('audio:page2-published') and 'enables=1/1/1' in x for x in cfg)
if fast.name!='ClaudeConfig663A':
    assert any(x.startswith('audio-music-volume-while-off:page2-published music=') and ' ch11=' in x for x in cfg)
    on=[x for x in cfg if x.startswith('audio-music-on:page2-published')];assert len(on)==1 and on[0].split(' music=')[1].split(' ')[0]==on[0].split(' ch11=')[1].split(' ')[0]!='10000',on
    assert any(x.startswith('audio-music-volume-restore:page2-published music=10000 ch11=10000') for x in cfg)
if fast.name not in ('ClaudeConfig663A','ClaudeConfig663B'):assert any(x.startswith('audio-music-off:page2-published music=10000 ch11=10000 ') for x in cfg)
for k,e in [('audio-music-off','0/1/1'),('audio-music-on','1/1/1'),('audio-overall-off','0/0/0'),('audio-overall-on','1/1/1')]:assert any(x.startswith(k+':page2-published ') and ' track=' in x and x.endswith('enables='+e) and 'track=-1' not in x and 'track=0 ' not in x for x in cfg),k
assert any(x.startswith('audio-se-volume-change:page2-published se=2500') for x in cfg) and any(x.startswith('audio-se-volume-restore:page2-published se=10000') for x in cfg)
# 664: the font steps end with CONFIG2 Default (INITCONFIG2 restores SE 5000 and the patched faces).
assert any(x.startswith('authored-Config-right-close-returned-FIELD FD431=-1 G321D=0 se=5000/1') and x.endswith('rngUnchanged=True') for x in cfg)
for e in ['text-font-open:selfont-waiting','text-font-select:page1-published','text-font-default:page1-published']+(['text-gamefont-open:selfont-waiting','text-gamefont-select:page1-published','text-gamefont-default:page1-published'] if fast.name not in ('ClaudeFont664E','ClaudeFont664F') else []):assert any(x.startswith(e) for x in cfg),e
log=(fast/'Player.log').read_text(encoding='utf-8',errors='replace').splitlines()
ext=[x for x in log if x.startswith('CANONICAL_FONT_SELECTION_EXTENSION ')];assert sum(x.split(' ',1)[1].startswith('region:') for x in ext)>=1 and sum(x.split(' ',1)[1].startswith('list:') for x in ext)>=1,ext
save=(fast/'Reference/save-events.txt').read_text(encoding='utf-8').splitlines()
assert any(x.startswith('authored-save-right-close-returned-FIELD') and x.endswith('rngUnchanged=True') for x in save) and any(x.startswith('authored-load-right-close-returned-FIELD') and x.endswith('rngUnchanged=True') for x in save)
mission=(fast/'Reference/mission-events.txt').read_text(encoding='utf-8').splitlines()
ctl=(fast/'Reference/controls-events.txt').read_text(encoding='utf-8').splitlines()
for k,m in [('element',4),('none',0),('control',2)]:assert any(x.startswith(k+':returned-FIELD mode=%d '%m) and x.endswith('rngUnchanged=True') for x in ctl),k
assert any(x.startswith('minus-toggle:returned-FIELD mode=2 minimapBit=256') for x in ctl) and any(x.startswith('minus-restore:returned-FIELD mode=2 minimapBit=0') for x in ctl)
assert any(x.startswith('minimap:returned-FIELD') and 'cell=' in x for x in ctl) and 'quit-entry21-authored-disabled L[FF8]=2000 G537F8=0' in ctl
assert 'turn:declined-tutorial-row1' in ctl and any(x.startswith('turn:returned-FIELD') and 'i429B:1>2' in x for x in ctl)
info=(fast/'Reference/info-events.txt').read_text(encoding='utf-8').splitlines()
for p in range(8):assert any(x.startswith('page%d:authored-page-published:'%p) for x in info),p
for e in ['page0:authored-description-ran:15634','page5:authored-description-ran:17046','page6:authored-description-ran:13702','page7:authored-description-ran:17450']+['page%d:row-selected-republished'%p for p in (1,2,3,4)]:assert e in info,e
assert any(x.startswith('authored-Info-right-close-returned-FIELD FD431=-1') and x.endswith('rngUnchanged=True') for x in info)
for e in ['round0:authored-AIM-published','round0:authored-AIM-left-close-returned-FIELD globalsChanged=0 rngUnchanged=True','round1:authored-AIM-published','round1:authored-AIM-right-close-returned-FIELD globalsChanged=0 rngUnchanged=True']:assert e in mission,e
result=dict(status='OBSERVED_SEMANTIC_STATE_MATCH_VISUAL_AND_LIFETIME_GATES_OPEN',developmentProfileApproved=True,
    scope='Admission for persistent development user test only (Claude664): adds the CONFIG2 font chooser (SELFONT list faces prepared per face, one region re-preparation after the list closes, Default restore) and the listing-only Save/Load; Claude663: adds native Music Off/On and Overall Off/On (004083C0 on the music base selector, shared null backend) on the Audio tab with the FIELD track retained; Claude662 added FIELD Config focus15 to CONFIG17530 (five tabs, Dungeon animation off/on, SFX volume change/restore and SE off/on through the native sound-setting owner, Gamepad tab blocked without a detected joystick, right close to FIELD) between Info and the controls. Earlier scope: same-VM Party entry/Status/categories, weapon remove/re-equip, authored FIELD clothing refusal, skill remove/restore, second Status and FIELD return, then Mission focus11 to AIM17524 with left and right close returning FIELD (zero global changes, RNG unchanged), then Info focus12 to INFO17528 with all eight pages by tab click, a row selection on each page (mission/skill/character/lexicon descriptions; unknown quest/item/recipe/monster rows) and right close to FIELD (authored selection/seen writes only, RNG unchanged), then FIELD controls Element/None/Control display modes, minus minimap toggle/restore, minimap scroll, authored-disabled quit, and turn advance through the SC2500 turn-2 event (tutorial declined) back to controllable FIELD at turn 2, passed in the owned diagnostic. Not native pixel/timing/resource-lifetime/C3 or complete Party acceptance. Source delta since653 includes Codex654-657 and Claude658-659 changes (helper657 package, Party description text, ADV vertical-overflow break, 0x80 current window, 0x198 window origin; 659 adds the diagnostic Mission driver; 660 adds Info image admission, Info description text sites and same-script local-string banks in the direct-text planner; 661 adds only the controls diagnostic driver).',
    targetAssemblySha256=intent['buildIdentity']['assemblySha256'],checks=checks,
    globalsRows=len((fast/'Reference/field-globals.tsv').read_text(encoding='utf-8').splitlines()),
    reference=a,accelerated=b,pixelsEqual=a['fieldPixelsSha256']==b['fieldPixelsSha256'],
    unknowns=['Pixel difference location/cause; older reference stored hashes only','Complete caller/context PC and per-resource/lifetime graph','Readmarks/detailed Sound state','Physical mouse/keyboard and user close','Item use/consumables and remaining character/item interactions','Native timing and all C3/performance gates'],
    evidence=[dict(path=p.relative_to(r).as_posix(),sha256=sha(p)) for p in [ref/'execution.json',ref/'supplementary-review.json',ref/'Reference/field-globals.tsv',ref/'Reference/field-readiness.txt',fast/'execution.json',fast/'Reference/field-globals.tsv',fast/'Reference/field-readiness.txt',fast/'Reference/party-smoke-events.txt',fast/'Reference/mission-events.txt',fast/'Reference/info-events.txt',fast/'Reference/controls-events.txt',fast/'Reference/config-events.txt']])
with (fast/'reference-comparison.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2)
print(json.dumps(dict(status=result['status'],checks=checks,globalsRows=result['globalsRows'],pixelsEqual=result['pixelsEqual'])))
