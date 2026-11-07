from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save739';OUT.mkdir(exist_ok=False)
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text());assert d['document_version']==29
create(OUT/'checklist-before.json',d);d.update(document_version=30,session='20261026-739',session_status='Original caller Sound startup/coherence gate in progress; broader native preservation remains open.')
d['requirements'].append(dict(id='A19',group='audio',state='unfinished',requirement='Opt-in Title-load diagnostic must configure its actual caller from explicit original Sound input before facade attachment and refuse private reconstruction if live master/category/paired gains, enables or selector diverge from that input.',target_level='integration',stages=dict(implementation='739original-input startup and coherence guard implemented;pending verification',component='pending',integration='pending actual caller proof',gameplay='not accepted;this narrow diagnostic gate does not close general configuration merge or resumed gameplay'),evidence=['Doc/NativeCallerSound739.md'],introduced_session='20261026-739',revealed_by=['A04','A06','A16'],blocking_dependencies=[]))
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
s=(ROOT/'Tools/Automation/Run-StoredSound738.py').read_text().replace('Save738','Save739')
s=s.replace("[('sound738','--native-sound-owner738'),", "[('caller739','--native-caller-sound739'),('sound738','--native-sound-owner738'),")
s=s.replace('PASS_SCOPED frozen738','PASS_SCOPED frozen739')
with (ROOT/'Tools/Automation/Run-CallerSound739.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Test-TitleLoad738.py').read_text().replace('title-load738-test','title-load739-test').replace('PASS_STORED_GAINS_PRIVATE_PREFIX','PASS_COHERENT_CALLER_PRIVATE_PREFIX')
s=s.replace("if 'CANONICAL_TITLE_LOAD738_SOUND", "if 'CANONICAL_TITLE_LOAD739_CALLER_COHERENT master=6100 music=7100 paired=7100 guarded=True shippingLoad=False' not in log or 'CANONICAL_TITLE_LOAD738_SOUND")
with (ROOT/'Tools/Automation/Test-TitleLoad739.py').open('x',encoding='utf-8') as f:f.write(s)
s=(ROOT/'Tools/Automation/Ledger-Save738.py').read_text().replace('738','739')
with (ROOT/'Tools/Automation/Ledger-Save739.py').open('x',encoding='utf-8') as f:f.write(s)
create(OUT/'risk.json',dict(discovery='738private original gains contrasted with first-run live canonical Title caller. A19 makes source-profile coherence explicit;loading must not silently replace current settings from INI.',changed='Explicit developer host sound input;stored bootstrap attaches Sound settings before BGM facade;default order unchanged. Narrow admission compares current master/allSE/music/voice/paired gains and category enables/selector before private work.',tests='New two-original-profile actual SoundSeam and changed-setting refusals plus frozen738/737/733/726/guard regression;actual Unity required for canonical startup ordering. NativeA16/B7/adoption remainclosed.',delegation='Primary owns shared startup/audio integration and finalacceptance;no delegated session.'))
