"""Numeric synthetic font packets; never prints/renders game text or original images."""
import hashlib,json,struct,sys
from pathlib import Path
mode,folder=sys.argv[1:]
p=Path(folder)
if mode=='prepare':
    p.mkdir(parents=True,exist_ok=False)
    chars=[*range(0x30,0x3a),0x23,0x2b,0x2d,0x41,0x8140,0x824f]
    packets=[]
    for face in ('Arial','MS Gothic'):
        for size in (14,22,32):
            for weight in (0,700):
                width=-size//2 if face=='MS Gothic' else 0
                header=struct.pack('<5i8B',-size,width,0,0,weight,0,0,0,1,0,0,0,0)
                packets.append(header+face.encode('ascii').ljust(32,b'\0')+struct.pack('<16I',*chars))
    (p/'input.bin').write_bytes(struct.pack('<I',12)+b''.join(packets))
else:
    a=(p/'repeat-0.bin').read_bytes();b=(p/'repeat-1.bin').read_bytes()
    assert a==b and struct.unpack_from('<I',a)[0]==12
    at=4;bitmap_bytes=0;cases=0
    for f in range(12):
        tm=struct.unpack_from('<11i9B',a,at);assert tm[0]>0 and tm[1]>0;at+=56
        for n in range(48):
            w,h,ox,oy,ax,ay,length=struct.unpack_from('<IIiihhI',a,at);at+=24
            bitmap=a[at:at+length];at+=length;bitmap_bytes+=length
            format=(1,5,6)[n%3];stride=((w+31)//32)*4 if format==1 else (w+3)&~3
            assert len(bitmap)==length and (length==0 or stride*h<=length)
            # Independent Python implementation validates each complete x86 canvas.
            pixels=[(i*29%256)|((i*13%256)<<8)|((i*7%256)<<16)|((0 if i%4==0 else 1 if i%4==1 else 127 if i%4==2 else 255)<<24) for i in range(4096)]
            for y in range(h if length else 0):
                for x in range(w):
                    coverage=((bitmap[y*stride+x//8]>>(7-x%8))&1)*255 if format==1 else bitmap[y*stride+x]*255//(65 if format==6 else 17)
                    px,py=9+ox+x,48-oy+y
                    if not coverage or not(3<=px<61 and 2<=py<62):continue
                    old=pixels[py*64+px];out=max(old>>24,coverage)<<24
                    for shift in (0,8,16):
                        c=(0x2f72ca>>shift)&255
                        if old>>24 and coverage!=255:c=(((old>>shift)&255)*(255-coverage)+c*coverage)//255
                        out|=c<<shift
                    pixels[py*64+px]=out
            assert struct.pack('<4096I',*pixels)==a[at:at+16384];at+=16384;cases+=1
    assert at==len(a) and cases==576
    (p/'oracle.json').write_text(json.dumps(dict(status='PASS',fonts=12,cases=cases,pixels=cases*4096,bitmapBytes=bitmap_bytes,sha256=hashlib.sha256(a).hexdigest().upper())),encoding='utf-8')
