"""Compose independent native plain-text oracle from independently verified x86 GDI bytes."""
import struct,json,sys,hashlib
from pathlib import Path
font_folder,folder=sys.argv[1:3];metric_folder=sys.argv[3] if len(sys.argv)>3 and sys.argv[3]!='-' else None;shadow=len(sys.argv)>4 and sys.argv[4]=='shadow';repeat=len(sys.argv)>4 and sys.argv[4]=='repeat-sar';ellipse=len(sys.argv)>4 and sys.argv[4]=='ellipse';p=Path(folder);p.mkdir(parents=True,exist_ok=False)
font=Path(font_folder);source=(font/'input.bin').read_bytes();a=(font/'repeat-0.bin').read_bytes()
assert a==(font/'repeat-1.bin').read_bytes()
chars=struct.unpack_from('<16I',source,64);ascent=struct.unpack_from('<i',a,8)[0];at=60;glyphs={}
for ch in chars:
    for fmt in (1,5,6):
        gm=struct.unpack_from('<IIiihh',a,at);length=struct.unpack_from('<I',a,at+20)[0];at+=24
        glyphs[ch,fmt]=(gm,a[at:at+length]);at+=length+16384
extents={}
if metric_folder:
    metrics=Path(metric_folder);meta=(metrics/'input.bin').read_bytes();packets=(metrics/'repeat-0.bin').read_bytes();assert packets==(metrics/'repeat-1.bin').read_bytes()
    for i,ch in enumerate(struct.unpack_from('<18I',meta,64)):extents[ch]=struct.unpack_from('<i',packets,60+i*28+20)[0]
ellipse_offsets={}
if ellipse:
    fixture=Path('Tools/Artifacts/CombatC3Animated/NativeTextEllipse268Final/x86');pairs=(fixture/'input.bin').read_bytes();points=(fixture/'oracle.bin').read_bytes()
    assert points==(fixture/'repeat-0.bin').read_bytes()==(fixture/'repeat-1.bin').read_bytes()
    cursor=4
    for n in range(struct.unpack_from('<I',pairs)[0]):
        pair=struct.unpack_from('<ii',pairs,4+n*8);count=struct.unpack_from('<I',points,cursor+16)[0];cursor+=20
        ellipse_offsets[pair]=[struct.unpack_from('<ii',points,cursor+i*32+24) for i in range(count)];cursor+=count*32
    assert cursor==len(points)
rows=[];output=[]
for fmt in (1,5,6):
  for dx,dy in ([(0,0),(1,1),(-2,3),(3,-2),(-6,-5),(61,61),(2147483647,-2147483648),(-2147483648,2147483647)] if shadow else [(0,0),(1,1),(0,1),(1,0),(2,3),(-2,3),(3,-2),(8,8)] if ellipse else [(0,0)]):
    for n in range(16):
        op=0x204 if n<8 else 0x205;x=9;y=48-ascent;value=width=flags=0
        if n<8:text=['12+3','A-19','#','０００','12 3','0　0',' 7' if metric_folder else '\t7',''][n].encode('cp932')
        else:
            value,width,flags=[(7,3,0x10000),(-19,4,0x10000),(0,3,0),(0,3,1),(1007,2,0x10004),(99,3,0x10002),(1,1,0x10008),(0,1,0x10010)][n-8]
            plus=value>0 and flags&8 or value==0 and flags&0x10
            reserve=value<0 or plus or value==0 and flags&0x20;v=abs(value);first=0;last=width-1-int(bool(reserve));raw=[0]*32
            for i in range(last,-1,-1):
                if i==last or v or flags&1:raw[i+int(bool(reserve))]=48+v%10;first=i
                v//=10
            if reserve:raw[first]=35 if last<0 else 43 if plus else 45
            half=bool(flags&0x10000);blank=(2*extents[0x20] if half else extents[0x8140]) if metric_folder else 14;product=blank*first
            x+=product//(4 if half else 2) if flags&2 else 0 if flags&4 else product//2 if half else product
            formatted=[]
            for c in raw[first:]:
                if not c:break
                if half:formatted.append(c)
                else:formatted.extend([0x82, c+0x1f]) #Chosen full-width rows are zeros only.
            text=bytes(formatted)
        #Input retains original X; expected source uses actual formatter-adjusted X.
        payload=(['12+3','A-19','#','０００','12 3','0　0',' 7' if metric_folder else '\t7',''][n].encode('cp932') if n<8 else b'')
        rows.append(struct.pack('<7i',op,9,y,value,width,flags,fmt)+(struct.pack('<2i',dx,dy) if shadow or ellipse else b'')+payload.ljust(64,b'\0'))
        pixels=[(i*29%256)|((i*13%256)<<8)|((i*7%256)<<16)|((0 if i%4==0 else 1 if i%4==1 else 127 if i%4==2 else 255)<<24) for i in range(4096)]
        at_text=0
        while at_text<len(text) and text[at_text]:
            ch=text[at_text];at_text+=1
            if not(0x20<=ch<0x7f or 0xa0<=ch<=0xdf):
                if ch<0x80:pass
                else:ch=(ch<<8)|text[at_text];at_text+=1
            if ch<=0x20 or ch in (0x7f,0x8140):x+=extents[ch] if metric_folder else 7 if ch<0x100 else 14;continue
            gm,bitmap=glyphs[ch,fmt];w,h,ox,oy,ax,ay=gm;stride=((w+31)//32)*4 if fmt==1 else (w+3)&~3
            for draw_x,draw_y,color,sar in ([(x+ex,y+ascent+ey,0x93c517,False) for ex,ey in ellipse_offsets[dx,dy]]+[(x,y+ascent,0x2f72ca,False)] if ellipse else [(x+dx,y+ascent+dy,0x93c517,False),(x,y+ascent,0x2f72ca,False)] if shadow else [(x,y+ascent,0x2f72ca,False),(x,y+ascent,0x2f72ca,True)] if repeat else [(x,y+ascent,0x2f72ca,False)]):
                for gy in range(h if bitmap else 0):
                    for gx in range(w):
                        sample=bitmap[gy*stride+(gx//8 if fmt==1 else gx)]
                        if sar:sample=((sample if sample<128 else sample-256)>>2)&255
                        coverage=((sample>>(7-gx%8))&1)*255 if fmt==1 else sample*255//(65 if fmt==6 else 17)
                        px,py=((draw_x+ox+gx+2**31)%2**32)-2**31,((draw_y-oy+gy+2**31)%2**32)-2**31
                        if not coverage or not(3<=px<61 and 2<=py<62):continue
                        old=pixels[py*64+px];result=max(old>>24,coverage)<<24
                        for shift in (0,8,16):
                            c=(color>>shift)&255
                            if old>>24 and coverage!=255:c=(((old>>shift)&255)*(255-coverage)+c*coverage)//255
                            result|=c<<shift
                        pixels[py*64+px]=result
            x+=ax
        output.append(struct.pack('<4096I',*pixels))
(p/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(rows))
result=struct.pack('<I',len(rows))+b''.join(output);(p/'oracle.bin').write_bytes(result)
(p/'identity.json').write_text(json.dumps(dict(status='PASS',cases=len(rows),pixels=len(rows)*4096,effect=3 if ellipse else 1 if shadow else 2 if repeat else 0,fontOracleSha256=hashlib.sha256(a).hexdigest().upper(),sha256=hashlib.sha256(result).hexdigest().upper(),extentMode=1 if metric_folder else 0,scope='Independent Python string/numeric/source composition using verified owned x86 ANSI GDI packets/extents; captured mode0/plain domain only')),encoding='utf-8')
