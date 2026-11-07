"""Derive735 isolated runners from reviewed734 mechanics; originals unchanged."""
from pathlib import Path
import uuid
ROOT=Path(__file__).resolve().parents[2]
p=ROOT/'Tools/Automation/Run-NativeListing734.py'
s=p.read_text().replace('734','735').replace('listing735','thumbnail735').replace('--native-thumbnail735','--native-thumbnail735')
s=s.replace("('listing','--native-listing735')","('thumbnail','--native-thumbnail735')")
s=s.replace("('legacy-listing','--save663')","('listing734','--native-listing734'),('legacy-listing','--save663')")
s=s.replace('New opt-in existing-slot header reader and VM1A0success/failure output order. Reachable source is effective SAVE517C.', 'Guarded handle thumbnail loader; native replacement and descriptor preservation. Header-only black producer, no original pixels. Reachable effective SAVE6C5C.')
s=s.replace('Opt-in header listing/actual VM outputs and existing listing/quarantine guards. No complete Title menu, thumbnail, initialized load caller, callback, adoption, gameplay or performance acceptance.','Guarded BMP24 header-only thumbnail component/VM lifetime plus734/663/quarantine regressions. No full native formats/pixels/load/adoption/gameplay acceptance.')
with (p.parent/'Run-NativeThumbnail735.py').open('x',encoding='utf-8') as f:f.write(s)
p=ROOT/'Tools/Automation/Test-TitleLoad734.py';s=p.read_text().replace('734','735')
s=s.replace("marker=re.search(r'CANONICAL_TITLE_LOAD735_GUARDED_BOUNDARY", "marker=re.search(r'CANONICAL_TITLE_LOAD734_GUARDED_BOUNDARY")
start=s.index('            marker=re.search(');end=s.index("            if process.poll()",start)
s=s[:start]+'''            marker=re.search(r'CANONICAL_TITLE_LOAD735_POLL loads=(\\d+) queries=(\\d+) headerBytes=(\\d+) headers=(\\d+) hostFlags=([0-9A-F]+) guarded=True shippingLoad=False',log)
            if marker:
                boundary=dict(zip(('loads','queries','headerBytes','headerQueries','hostFlags'),marker.groups()))
                status='PASS_GUARDED_POPULATED_MENU';break
            if 'Exception:' in log or 'Exception ' in log:
                status='FAIL_EXCEPTION';break
'''+s[end:]
s=s.replace("status=='PASS_EXPECTED_GUARDED_BOUNDARY'","status=='PASS_GUARDED_POPULATED_MENU'")
s=s.replace('must stop at unchanged1AFthumbnail guard before protected resolution/decode or1A1load.','header-only black1AF must reach authored SAVE B0C poll after a completed publication; no real thumbnail pixels or1A1load.')
s=s.replace('Reached guarded boundary only;no thumbnail,complete menu,load commit,callback/adoption/resumed-gameplay or performance acceptance.','Guarded populated SAVE menu and opaque thumbnail resource publication only;no real pixel/native acceptance,load commit,callback/adoption,resumed-gameplay or performance acceptance.')
with (p.parent/'Test-TitleLoad735.py').open('x',encoding='utf-8') as f:f.write(s)
p=ROOT/'Ported Game/Assets/Scripts/Sys4NativeSaveThumbnail735.cs.meta'
with p.open('x',encoding='utf-8') as f:f.write('fileFormatVersion: 2\nguid: '+uuid.uuid4().hex+'\n')
