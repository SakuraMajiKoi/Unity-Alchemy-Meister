"""407260 numeric text oracle. Synthetic numeric input/output only."""
import json,random,struct,sys,hashlib
from pathlib import Path
mode,folder=sys.argv[1:];p=Path(folder)
def signed(x):return (x+2**31)%2**32-2**31
def div(x,d):return (-1 if x<0 else 1)*(abs(x)//d)
if mode=='prepare':
    p.mkdir(parents=True,exist_ok=False);rng=random.Random(260)
    values=[0,1,-1,9,-9,10,-10,99,100,-100,999,1000,-1000,2147483647,-2147483648]
    rows=[]
    for n in range(8192):
        flags=(n%64)|(0x10000 if (n//64)%2 else 0)|(0x40000000 if n%5==0 else 0)
        width=(n//128)%(32 if flags&0x10000 else 16)
        value=values[n%len(values)] if n%3 else rng.randrange(-2**31,2**31)
        extent=[14,22,-7,0,2147483647,-2147483648][n%6]
        origin=[443,538,-1,2147483647,-2147483648][n%5]
        rows.append(struct.pack('<5i',value,width,flags,origin,extent))
    (p/'input.bin').write_bytes(struct.pack('<I',8192)+b''.join(rows))
else:
    source=(p/'input.bin').read_bytes();a=(p/'repeat-0.bin').read_bytes();b=(p/'repeat-1.bin').read_bytes()
    assert a==b and len(a)==4+8192*40
    for n in range(8192):
        value,width,flags,x,extent=struct.unpack_from('<5i',source,4+n*20)
        half=bool(flags&0x10000);reserve=value<0 or value>0 and flags&8 or value==0 and flags&0x30
        plus=value>=0 and (bool(flags&8) if value>0 else bool(flags&0x10))
        if value<0:value=signed(-value)
        last=width-1-int(bool(reserve));raw=[0]*32;first=0
        for i in range(last,-1,-1):
            quotient=div(value,10)
            if i==last or value or flags&1:raw[i+int(bool(reserve))]=(48+value-10*quotient)%256;first=i
            value=quotient
        if reserve:raw[first]=35 if last<0 else 43 if plus else 45
        product=signed(extent*first);shift=div(product,4 if half else 2) if flags&2 else 0 if flags&4 else div(product,2) if half else product
        out=[]
        for c in raw[first:]:
            if not c:break
            if half:out.append(c)
            else:
                out.extend([0x82 if 48<=c<=90 or 97<=c<=122 else 0x81,0x7c if c==45 else 0x7b if c==43 else 0x94 if c==35 else c+0x1f if 48<=c<=90 else c+0x20 if 97<=c<=122 else 0x48])
        packet=struct.pack('<ii',signed(x+shift),len(out))+bytes(out+[0]+[0xc7]*(31-len(out)))
        assert packet==a[4+n*40:4+(n+1)*40],n
    (p/'oracle.json').write_text(json.dumps(dict(status='PASS',cases=8192,bytes=8192*32,sha256=hashlib.sha256(a).hexdigest().upper())),encoding='utf-8')
