from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2];TOOLS=ROOT/'Tools/Automation'
s=(TOOLS/'Run-NativeThumbnail735.py').read_text().replace("Tools/Artifacts/Save735","Tools/Artifacts/Save736")
s=s.replace("[('listing','--native-thumbnail735'),","[('caller736','--native-caller736'),('thumbnail735','--native-thumbnail735'),")
s=s.replace('frozen735','frozen736').replace('Guarded handle thumbnail loader; native replacement and descriptor preservation. Header-only black producer, no original pixels. Reachable effective SAVE6C5C.','Guarded TitleSAVEinput binding, exactsafeSlot/mode/page/caller admission and source/fixture pins;current1A1/effect/writes/adoption remain refused.')
with (TOOLS/'Run-NativeCaller736.py').open('x',encoding='utf-8') as f:f.write(s)
s=(TOOLS/'Test-TitleLoad735.py').read_text()
s=s.replace('build,name=sys.argv[1:]','build,name,mode=sys.argv[1:]\nassert mode in ("load","reject")')
s=s.replace("cmd.append('--canonical-title-load735-test')","cmd.append('--canonical-title-load736-test' if mode=='load' else '--canonical-title-reject736-test')")
start=s.index('            marker=re.search(');end=s.index('            if process.poll()',start)
s=s[:start]+'''            if mode=='load':
                marker=re.search(r'CANONICAL_TITLE_LOAD736_BOUNDARY opcode=([0-9A-F]+) byte=([0-9A-F]+) slot=(-?\\d+) flags=([0-9A-F]+) bgm=(-?\\d+) progress=(-?\\d+) step=(-?\\d+) D3=(\\d+) D4=(\\d+) D5=(\\d+) inputSlot=(-?\\d+) guarded=True shippingLoad=False',log)
                if marker:
                    boundary=dict(zip(('opcode','offset','slot','flags','bgm','progress','step','D3','D4','D5','inputSlot'),marker.groups()))
                    if marker[1]!='1A1' or marker[2]!='2D28' or marker[3]!='5' or int(marker[8])<1 or int(marker[9])<2 or int(marker[10])<1:
                        status='FAIL_DIFFERENT_REACHED_GUARD';break
                    if 'Development SAVE listing guard failed closed before authored effects: opcode 0x1A1 at 0x2D28' in log:
                        status='PASS_EXPECTED_LOAD_CALLER_GUARD';break
            elif 'CANONICAL_TITLE_LOAD736_DEFAULT_DENIED' in log:
                boundary=dict(defaultRowDenied=True,inputBound=True)
                status='PASS_DEFAULT_ROW_REJECTED';break
            if 'Exception:' in log or 'Exception ' in log:
                status='FAIL_EXCEPTION';break
'''+s[end:]
s=s.replace("status=='PASS_GUARDED_POPULATED_MENU'","status in ('PASS_EXPECTED_LOAD_CALLER_GUARD','PASS_DEFAULT_ROW_REJECTED')")
s=s.replace('header-only black1AF must reach authored SAVE B0C poll after a completed publication; no real thumbnail pixels or1A1load.','736early input guard:default row5rejection or explicit input-onlypinnedTownslot5→pre1A1effect guard. No1A1execution/normalcandidate/adoption.')
s=s.replace('Guarded populated SAVE menu and opaque thumbnail resource publication only;no real pixel/native acceptance,load commit,callback/adoption,resumed-gameplay or performance acceptance.','Guarded pre1A1caller or default rejection only;no native load execution,callback/adoption,resumed gameplay,real pixels/native acceptance or performance acceptance.')
with (TOOLS/'Test-TitleLoad736.py').open('x',encoding='utf-8') as f:f.write(s)
for name in ('Sys4CanonicalLoadCaller736.cs','DevelopmentFixtures/CanonicalTitleLoad736.cs'):
    with (ROOT/'Ported Game/Assets/Scripts'/(name+'.meta')).open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
