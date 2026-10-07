"""Independent rendered oracle for native font changes followed by actual204/205."""
from pathlib import Path
import struct,json,hashlib,sys
p=Path(sys.argv[1]);raw=(p/'repeat-0.bin').read_bytes();glyph_data=(p/'glyph-0.bin').read_bytes();ops=(p/'input.bin').read_bytes()
assert raw==(p/'repeat-1.bin').read_bytes() and glyph_data==(p/'glyph-1.bin').read_bytes()
assert raw==(Path('Tools/Artifacts/CombatC3Animated/NativeFontSession286Preparation/x86/repeat-0.bin')).read_bytes()
ef=Path('Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Final/x86');pairs=(ef/'input.bin').read_bytes();points=(ef/'oracle.bin').read_bytes();cursor=4;ellipse=None
for n in range(struct.unpack_from('<I',pairs)[0]):
 pair=struct.unpack_from('<ii',pairs,4+n*8);count=struct.unpack_from('<I',points,cursor+16)[0];cursor+=20
 if pair==(1,1):ellipse=[struct.unpack_from('<ii',points,cursor+i*32+24) for i in range(count)]
 cursor+=count*32
assert ellipse is not None
def bgr(value):return ((value&255)<<16)|(value&0xff00)|((value>>16)&255)
glyph_at=0;frames=[];states=[]
for sequence in range(32):
 primary=0xffffff;secondary=0;effect=1;family=2;cache={};flag=99
 for stage in range(17):
  if stage:
   op,value=struct.unpack_from('<ii',ops,4+(sequence*16+stage-1)*8)
   if op==0x76:primary=bgr(value)
   if op==0x77:secondary=bgr(value)
   if op==0x78:effect=value
   if op==0x1a5:family=4 if value==1 else 2
  at=4+(sequence*17+stage)*356
  size,aspect,weight,ascent,branch=struct.unpack_from('<5i',glyph_data,glyph_at);current=glyph_data[glyph_at+20:glyph_at+40];gm=struct.unpack_from('<IIiihh',glyph_data,glyph_at+40);length=struct.unpack_from('<I',glyph_data,glyph_at+60)[0];bitmap=glyph_data[glyph_at+64:glyph_at+64+length];glyph_at+=64+length
  assert length>0
  live=raw[at+336:at+356];ref_ascent=struct.unpack_from('<i',raw,at+264)[0];ref_advance=struct.unpack_from('<h',raw,at+332)[0];height=struct.unpack_from('<i',raw,at)[0]
  for opcode in [0x204,0x205]:
   surface=[(i*29%256)|((i*13%256)<<8)|((i*7%256)<<16)|((0 if i%4==0 else 1 if i%4==1 else 127 if i%4==2 else 255)<<24) for i in range(4096)];x=9;baseline=9+(ref_ascent if aspect==1 else ascent)
   for character in [0x30,0x30]:
    if effect==0:
     selected=(gm,bitmap)
     if aspect:flag=1
     if aspect==2 and branch==3:live=current
    else:
     encoded=((((family&0xffc0)|0xc040)*2)|(family&0x7f))&65535
     key=(bytes([(-height)&255,(weight+1)&255])+struct.pack('<HH',encoded,character)).split(b'\0',1)[0]
     if key not in cache:
      cache[key]=(gm,bitmap)
      if aspect==2 and branch==3:live=current
     selected=cache[key]
    g,b=selected;w,h,ox,oy,advance,_=g;stride=(w+3)&~3;sar=bytes((((v if v<128 else v-256)>>2)&255) for v in b)
    draws=([(x+1,baseline+1,secondary,b)] if effect==1 else [(x+ex,baseline+ey,secondary,b) for ex,ey in ellipse] if effect==3 else [])+[(x,baseline,primary,b)]+([(x,baseline,primary,sar)] if effect==2 else [])
    for dx,dy,color,samples in draws:
     for gy in range(h):
      for gx in range(w):
       coverage=samples[gy*stride+gx]*255//17;px,py=dx+ox+gx,dy-oy+gy
       if not coverage or not(3<=px<61 and 2<=py<62):continue
       old=surface[py*64+px];result=max(old>>24,coverage)<<24
       for shift in (0,8,16):
        c=(color>>shift)&255
        if old>>24 and coverage!=255:c=(((old>>shift)&255)*(255-coverage)+c*coverage)//255
        result|=c<<shift
       surface[py*64+px]=result
    x+=advance if effect==0 or aspect==0 else int(ref_advance/2+.5)
   frames.append(struct.pack('<4096I',*surface));states.append(live+struct.pack('<3i',flag,len(cache),len(cache)*2))
assert glyph_at==len(glyph_data) and len(frames)==1088
result=struct.pack('<I',len(frames))+b''.join(frames);(p/'draw-oracle.bin').write_bytes(result);(p/'state-oracle.bin').write_bytes(struct.pack('<I',len(states))+b''.join(states))
(p/'draw-identity.json').write_text(json.dumps(dict(status='PASS',sequences=32,states=544,draws=1088,pixels=1088*4096,sha256=hashlib.sha256(result).hexdigest().upper(),scope='Independent Python direct glyph/cache/effects/spacing/source pixels after each native raw font callback, preserving native residency across aspect/weight/face/color changes. Known fonts/synthetic text; not startup/save/factory/video/full gameplay acceptance.'),indent=2)+'\n',encoding='utf-8')
print('PASS1088 independent font-transition/source/state oracles.')
