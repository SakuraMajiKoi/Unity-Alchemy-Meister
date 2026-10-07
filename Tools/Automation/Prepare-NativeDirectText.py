"""Bounded owned direct text preparation. No original process or presentation."""
from pathlib import Path
import struct,subprocess,sys,json,hashlib
p=Path(sys.argv[1]);mode=sys.argv[2] if len(sys.argv)>2 else 'input'
if mode=='input':
 subprocess.run([sys.executable,'Tools/Automation/Prepare-NativeDirectGlyph.py',str(p)],check=True,timeout=60)
 data=bytearray((p/'input.bin').read_bytes())
 for n in range(128):
  struct.pack_into('<i',data,4+n*116+84,0)
  #Successful decorated allocations only; original282 retains empty-bitmap descriptor cases.
  if struct.unpack_from('<i',data,4+n*116+88)[0]==0x82a0:struct.pack_into('<i',data,4+n*116+88,0x8c83)
 (p/'input.bin').write_bytes(data)
 sys.exit(0)
data=(p/'input.bin').read_bytes();capture=(p/'repeat-0.bin').read_bytes()
assert capture==(p/'repeat-1.bin').read_bytes()
at=4;rows=[];pixels=[];states=[]
def word(ch):return bytes([ch]) if ch<256 else bytes([ch>>8,ch&255])
def truncdiv(a,b):return a//b if a>=0 else -((-a)//b)
ellipse=[(0,1),(1,1),(1,0),(1,-1),(0,-1),(-1,-1),(-1,0),(-1,1)]
# Obtain exact ordered native ellipse offsets, including repeated integer points.
ef=Path('Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Final/x86');pairs=(ef/'input.bin').read_bytes();points=(ef/'oracle.bin').read_bytes();cursor=4
for n in range(struct.unpack_from('<I',pairs)[0]):
 pair=struct.unpack_from('<ii',pairs,4+n*8);count=struct.unpack_from('<I',points,cursor+16)[0];cursor+=20
 if pair==(1,1):ellipse=[struct.unpack_from('<ii',points,cursor+i*32+24) for i in range(count)]
 cursor+=count*32
for case in range(128):
 start=4+case*116;size,aspect,weight,index,pitch,box,flag,original,fmt=struct.unpack_from('<9i',data,start+60)
 base_ascent,ref_ascent,advance,space,full=struct.unpack_from('<5i',capture,at);at+=20;glyphs={}
 for ch in [original,0x30,0x8c83]:
  branch=struct.unpack_from('<i',capture,at)[0];at+=4;raw=capture[at:at+80];at+=80
  gm=struct.unpack_from('<IIiihh',capture,at);at+=20;calibrated,length=struct.unpack_from('<2i',capture,at);at+=8
  bitmap=capture[at:at+length];at+=length;sar=capture[at:at+length];at+=length;glyphs[ch]=(gm,bitmap,sar,raw,branch,calibrated)
 cache={};live=data[start+96:start+116];temp_flag=99
 for effect in range(4):
  for extent in range(2):
   for op in [0x204,0x205]:
    text=(word(original)+b' '+b'0'+word(0x8c83)+word(original)+b'0') if op==0x204 else b'00'
    rows.append(struct.pack('<4i',case,effect,extent,op)+text.ljust(32,b'\0'))
    color_primary=0x2f72ca;color_secondary=0x93c517;x=9;baseline=9+(ref_ascent if aspect==1 else base_ascent);temporary=False
    surface=[(i*29%256)|((i*13%256)<<8)|((i*7%256)<<16)|((0 if i%4==0 else 1 if i%4==1 else 127 if i%4==2 else 255)<<24) for i in range(4096)]
    cursor_text=0
    while cursor_text<len(text):
     ch=text[cursor_text];cursor_text+=1
     if not(ch<0x80 or 0xa0<=ch<=0xdf):ch=(ch<<8)|text[cursor_text];cursor_text+=1
     if ch==0x20:
      x+=space if extent and (effect==0 or aspect<=1) else truncdiv(advance if effect==0 else size,2);continue
     current=glyphs[ch]
     if effect==0:
      if aspect and temporary:temporary=False;temp_flag=0
      g=current
      if aspect==2 and g[4]==3:live=g[3][60:80]
      if g[5]:temporary=True;temp_flag=1
     else:
      family=(((2&0xffc0)|0xc040)*2)|(2&0x7f)
      key=bytes([size&255,(weight+1)&255])+struct.pack('<HH',family&65535,ch)
      key=key.split(b'\0',1)[0]
      if key not in cache:
       cache[key]=current
       if aspect==2 and current[4]==3:live=current[3][60:80]
      g=cache[key]
     gm,bitmap,sar,_,_,_=g;w,h,ox,oy,ax,ay=gm;stride=((w+31)//32)*4 if fmt==1 else (w+3)&~3
     draws=([(x+1,baseline+1,color_secondary,bitmap)] if effect==1 else [(x+ex,baseline+ey,color_secondary,bitmap) for ex,ey in ellipse] if effect==3 else [])+[(x,baseline,color_primary,bitmap)]+([(x,baseline,color_primary,sar)] if effect==2 else [])
     for dx,dy,color,source in draws:
      for gy in range(h if source else 0):
       for gx in range(w):
        sample=source[gy*stride+(gx//8 if fmt==1 else gx)]
        coverage=((sample>>(7-gx%8))&1)*255 if fmt==1 else sample*255//(65 if fmt==6 else 17)
        px,py=dx+ox+gx,dy-oy+gy
        if not coverage or not(3<=px<61 and 2<=py<62):continue
        old=surface[py*64+px];result=max(old>>24,coverage)<<24
        for shift in (0,8,16):
         c=(color>>shift)&255
         if old>>24 and coverage!=255:c=(((old>>shift)&255)*(255-coverage)+c*coverage)//255
         result|=c<<shift
        surface[py*64+px]=result
     x+=ax if effect==0 or aspect==0 else truncdiv(advance+1,2) if ch<256 else advance
    pixels.append(struct.pack('<4096I',*surface));states.append(live+struct.pack('<3i',temp_flag,len(cache),len(cache)*2))
assert at==len(capture) and len(rows)==2048
(p/'draw-input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(rows));result=struct.pack('<I',len(rows))+b''.join(pixels);(p/'draw-oracle.bin').write_bytes(result)
(p/'state-oracle.bin').write_bytes(struct.pack('<I',len(states))+b''.join(states))
(p/'draw-identity.json').write_text(json.dumps(dict(status='PASS',cases=len(rows),pixels=len(rows)*4096,sourceSha256=hashlib.sha256(result).hexdigest().upper(),captureSha256=hashlib.sha256(capture).hexdigest().upper(),scope='Independent Python native direct spacing/baseline/cache/state/effects and exact owned GDI bitmap composition. Captured profiles; not dynamic startup/save/factory/video/full gameplay acceptance.'),indent=2)+'\n',encoding='utf-8')
print('PASS2048 independent direct text source/state oracles.')
