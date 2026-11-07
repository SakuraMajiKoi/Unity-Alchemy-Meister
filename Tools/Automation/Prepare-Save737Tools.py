from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def write(name,text):
    with (ROOT/'Tools/Automation'/name).open('x',encoding='utf-8') as f:f.write(text)
s=(ROOT/'Tools/Automation/Run-NativeCaller736.py').read_text()
s=s.replace('Save736','Save737').replace("('HeadlessA','HeadlessB','HeadlessC','HeadlessD')","('HeadlessA','HeadlessB')")
s=s.replace("[('caller736','--native-caller736'),('thumbnail735','--native-thumbnail735'),('listing734','--native-listing734'),('legacy-listing','--save663'),('guard','--canonical-guard567')]","[('boundary737','--native-boundary737'),('preparation733','--native-load-preparation733'),('caller736','--native-caller736'),('audio730','--native-caller730'),('guard','--canonical-guard567')]")
s=s.replace("Guarded TitleSAVEinput binding, exactsafeSlot/mode/page/caller admission and source/fixture pins;current1A1/effect/writes/adoption remain refused. Existing missing-only/default path remains;run663source/input/listing guard checks and quarantine lifetime checks. No device/player/callback/adoption/runtime save writes.","Private exact caller capture/preparation; changed execution lease/audio access requires new tests plus existing preparation/caller/audio/guard regressions. Headless physical devices not exercised; Unity proof required. Native B7/adoption remains blocked.")
write('Run-NativeBoundary737.py',s)
s=(ROOT/'Tools/Automation/Test-TitleLoad736.py').read_text()
s=s.replace('title-load736-test','title-load737-test')
s=s.replace("if marker[1]!='1A1'", "if 'CANONICAL_TITLE_LOAD737_PRIVATE executed=12 opcode=B7 byte=228 root=17734 sources=3' not in log or 'callerUnchanged=True privateOwnersRetired=True guarded=True shippingLoad=False' not in log or marker[1]!='1A1'")
s=s.replace('PASS_EXPECTED_LOAD_CALLER_GUARD','PASS_PRIVATE_PREFIX_AND_CALLER_GUARD')
write('Test-TitleLoad737.py',s)
s=(ROOT/'Tools/Automation/Ledger-Save736.py').read_text().replace('736','737')
s=s.replace("('CodexLoad737RejectA','CodexLoad737PlayerA','CodexLoad737RejectB','CodexLoad737PlayerB','CodexLoad737PlayerC')","('CodexLoad737PlayerA','CodexLoad737PlayerB')")
write('Ledger-Save737.py',s)
