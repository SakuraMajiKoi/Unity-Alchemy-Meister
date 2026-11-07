from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def write(name,text):
    with (ROOT/'Tools/Automation'/name).open('x',encoding='utf-8') as f:f.write(text)
s=(ROOT/'Tools/Automation/Run-NativeBoundary737.py').read_text().replace('Save737','Save738')
s=s.replace("[('boundary737','--native-boundary737'),('preparation733','--native-load-preparation733'),('caller736','--native-caller736'),('audio730','--native-caller730'),('guard','--canonical-guard567')]","[('sound738','--native-sound-owner738'),('boundary737','--native-boundary737'),('preparation733','--native-load-preparation733'),('sound726','--native-preferences726'),('guard','--canonical-guard567')]")
s=s.replace('Guarded BMP24 header-only thumbnail component/VM lifetime plus734/663/quarantine regressions. No full native formats/pixels/load/adoption/gameplay acceptance.','Stored original gains on same private VM/SE/Sound graph, failed setup consumed, actual admitted prefix/B7 guard;boundary/preparation/726boot regressions. No native preservation, B7, full configuration or gameplay acceptance.')
s=s.replace('PASS_SCOPED frozen736','PASS_SCOPED frozen738')
s=s.replace('Private exact caller capture/preparation; changed execution lease/audio access requires new tests plus existing preparation/caller/audio/guard regressions. Headless physical devices not exercised; Unity proof required. Native B7/adoption remains blocked.','Changed same-owner stored-volume boot and consumed-failure prefix admission. Actual muted private Sound tests plus737boundary/733preparation/726boot/guard regressions;fresh Unity integration required. Native B7/adoption remains blocked.')
write('Run-StoredSound738.py',s)
s=(ROOT/'Tools/Automation/Test-TitleLoad737.py').read_text().replace('title-load737-test','title-load738-test')
s=s.replace("if 'CANONICAL_TITLE_LOAD737_PRIVATE executed=12 opcode=B7 byte=228 root=0 sources=3' not in log", "if 'CANONICAL_TITLE_LOAD738_SOUND master=6100 music=7100 se=10000 voice=10000 seEnabled=1 voiceEnabled=1 storedWrites=0 settingsBound=True soundBound=True guarded=True shippingLoad=False' not in log or 'CANONICAL_TITLE_LOAD738_PRIVATE_TOTAL ms=' not in log or 'CANONICAL_TITLE_LOAD737_PRIVATE executed=12 opcode=B7 byte=228 root=0 sources=3' not in log")
s=s.replace('PASS_PRIVATE_PREFIX_AND_CALLER_GUARD','PASS_STORED_GAINS_PRIVATE_PREFIX')
s=s.replace('No1A1execution/normalcandidate/adoption. No frames exported or shipping writes/adoption.','738applies original stored gains to same candidateSound before12instruction callback prefix/B7guard;no1A1dispatch/adoption/normalframes/writes. No frame exports.')
write('Test-TitleLoad738.py',s)
s=(ROOT/'Tools/Automation/Ledger-Save737.py').read_text().replace('737','738')
write('Ledger-Save738.py',s)
