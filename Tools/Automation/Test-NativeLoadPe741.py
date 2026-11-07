"""Synthetic bounded PE-reader checks; no native process or original-file IO."""
from pathlib import Path
import json,runpy,struct
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save741'
Pe=runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))['Pe']
checks=0
def check(value):
    global checks
    checks+=1
    if not value:raise AssertionError('PE741 synthetic check')
def refuse(action):
    global checks
    try:action()
    except (ValueError,UnicodeDecodeError,struct.error):checks+=1;return
    raise AssertionError('PE741 missing bounded refusal')
def image(fallback=False):
    d=bytearray(0x1600)
    def u16(at,n):struct.pack_into('<H',d,at,n)
    def u32(at,n):struct.pack_into('<I',d,at,n)
    d[:2]=b'MZ';u32(0x3c,0x80);d[0x80:0x84]=b'PE\0\0';u16(0x84,0x14c);u16(0x86,1);u16(0x94,0xe0)
    opt=0x98;u16(opt,0x10b);u32(opt+28,0x400000);u32(opt+104,0x1000);u32(opt+108,40)
    sec=opt+0xe0;u32(sec+12,0x1000);u32(sec+16,0x1400);u32(sec+20,0x200)
    struct.pack_into('<5I',d,0x200,0 if fallback else 0x1100,0,0,0x1200,0x1180)
    u32(0x300,0x1300);u32(0x380,0x1300)
    d[0x400:0x40d]=b'KERNEL32.dll\0';d[0x502:0x50b]=b'ReadFile\0'
    return d
for fallback in (False,True):
    d=image(fallback);p=Pe(d)
    check(p.imports()==[dict(iat='00401180',dll='KERNEL32.dll',symbol='ReadFile')])
    check(p.va_bytes(0x401300,2)==b'\0\0')
    d[0x380:0x384]=struct.pack('<I',0x80000007)
    if not fallback:d[0x300:0x304]=struct.pack('<I',0x80000007)
    check(Pe(d).imports()[0]['symbol']=='#7')
for at,value,size in [(0,0,2),(0x80,0,4),(0x84,0,2),(0x86,0,2),(0x94,8,2),(0x98,0x20b,2)]:
    d=image();struct.pack_into('<H' if size==2 else '<I',d,at,value);refuse(lambda:Pe(d))
refuse(lambda:Pe(b'MZ'))
d=image(True);struct.pack_into('<I',d,0x380,0x401000);refuse(lambda:Pe(d).imports())
d=image();d[0x400:0x480]=b'A'*128;refuse(lambda:Pe(d).imports())
d=image();struct.pack_into('<I',d,0x98+108,20);refuse(lambda:Pe(d).imports())
p=Pe(image());p.sections.append(p.sections[0]);refuse(lambda:p.offset(0x1000))
refuse(lambda:Pe(image()).offset(0xfff))
refuse(lambda:Pe(image()).offset(0x23ff,2))
with (OUT/'pe-parser-tests-A.json').open('x',encoding='utf-8') as f:
    json.dump(dict(status='PASS',checks=checks,scope='Synthetic explicit/fallback name tables,ordinal imports,signature/layout/bounds/termination/ambiguous section and bound-function refusal;no original image/process read by tests.'),f,indent=2);f.write('\n')
print('PASS PE741:',checks,'synthetic checks')
