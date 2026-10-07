"""Native numeric metadata, independent rational24 oracle and owned-x86 comparison only."""
from pathlib import Path
from fractions import Fraction
import hashlib, json, random, struct, sys

root=Path.cwd();mode=sys.argv[1];out=Path(sys.argv[2]);out.mkdir(parents=True,exist_ok=True)
binary=(root/'Original Translated Game/age.exe').read_bytes()
assert hashlib.sha256(binary).hexdigest().upper()=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',binary,60)[0];sections=pe+24+struct.unpack_from('<H',binary,pe+20)[0]
def read(va,length):
    for i in range(struct.unpack_from('<H',binary,pe+6)[0]):
        vs,rva,size,raw=struct.unpack_from('<4I',binary,sections+i*40+8)
        if rva<=va-0x400000<rva+max(vs,size):return binary[raw+va-0x400000-rva:raw+va-0x400000-rva+length]
    raise ValueError('Native numeric metadata outside mapped image')
face=read(0x57d0d4,32).split(b'\0',1)[0]
assert face.hex().upper()=='826C827220835383568362834E'
assert read(0x574620,8)==struct.pack('<d',0.5)
def rn24(value):
    value=Fraction(value)
    if value==0:return value
    sign=-1 if value<0 else 1;value=abs(value);e=value.numerator.bit_length()-value.denominator.bit_length()
    power=lambda n:Fraction(1<<n) if n>=0 else Fraction(1,1<<-n)
    if value<power(e):e-=1
    step=power(e-23);scaled=value/step;q,r=divmod(scaled.numerator,scaled.denominator)
    if r*2>scaled.denominator or r*2==scaled.denominator and q&1:q+=1
    return sign*q*step
def half(n,d):return abs(n)//d*(-1 if n<0 else 1)
def put(raw,at,value):struct.pack_into('<i',raw,at,value)
def packet(raw):
    size,changed,b61c,aspect,sx,sy=struct.unpack_from('<4i2f',raw)
    p=bytearray(raw[24:84]);r=bytearray(raw[84:144]);ref=bytearray(60);height=-size
    if changed:put(p,4,-half(size,2));put(r,4,-half(size,2))
    put(p,0,height);put(r,0,height);put(ref,0,height);put(ref,4,-half(size,2));ref[16:20]=p[16:20];ref[23]=1;ref[28:28+len(face)]=face
    scaled=bytearray(p)
    if b61c==0:
        h=int(rn24(rn24(Fraction(height)*Fraction(sy))+Fraction(1,2)));w=half(h,2)
        if aspect==1 and sx!=sy:w=int(rn24(rn24(Fraction(w)/Fraction(sy))*Fraction(sx)))
        put(scaled,0,h);put(scaled,4,w)
    primaryExtent=half(height,4)-1;rotatedExtent=abs(half(height,4)*4+4)
    return p+r+ref+scaled+struct.pack('<5i',struct.unpack_from('<i',p,4)[0],struct.unpack_from('<i',scaled,4)[0],struct.unpack_from('<i',scaled,0)[0],primaryExtent**2*16,rotatedExtent**2*4)
if mode=='prepare':
    rng=random.Random(271);cases=[];sizes=[-4096,-33,-32,-25,-24,-15,-5,-4,-3,-1,0,1,3,4,5,15,24,25,31,32,33,4096]
    scales=[1/64,0.5,1,1.25,1.5,2,64,struct.unpack('<f',struct.pack('<I',0x3f800001))[0],struct.unpack('<f',struct.pack('<I',0x3f7fffff))[0]]
    for n in range(512):
        p=bytearray(rng.randrange(256) for _ in range(60));r=bytearray(rng.randrange(256) for _ in range(60));p[28:60]=b'FontFixture\0'+bytes(20)
        put(p,4,rng.randint(-512,512));put(r,4,rng.randint(-512,512));put(p,16,rng.choice([0,400,700,-1]));put(r,16,rng.choice([0,300,600]))
        size=sizes[n%len(sizes)] if n<352 else rng.randint(-4096,4096)
        sx=scales[n%len(scales)];sy=scales[(n//len(scales))%len(scales)]
        cases.append(struct.pack('<4i2f',size,n%2,[0,1,-1][(n//2)%3],(n//6)%3,sx,sy)+p+r)
    data=struct.pack('<I',len(cases))+b''.join(cases)
    (out/'input.bin').write_bytes(data);(out/'oracle.bin').write_bytes(struct.pack('<I',len(cases))+b''.join(packet(p) for p in cases))
    (out/'font_layout_constants.h').write_text('static const unsigned char reference_face[]={'+','.join(str(b) for b in face)+'};\n',encoding='utf-8')
    (out/'metadata.json').write_text(json.dumps(dict(originalSha256=hashlib.sha256(binary).hexdigest().upper(),referenceFaceHex=face.hex().upper(),halfConstantHex=read(0x574620,8).hex().upper(),cases=512),indent=2)+'\n',encoding='utf-8')
elif mode=='compare':
    data=(out/'input.bin').read_bytes();expected=struct.pack('<I',512)+b''.join(packet(data[4+n*144:4+(n+1)*144]) for n in range(512))
    assert expected==(out/'oracle.bin').read_bytes()
    for repeat in range(2):
        actual=(out/f'repeat-{repeat}.bin').read_bytes()
        if actual!=expected:
            mismatch=next((n for n,(a,b) in enumerate(zip(actual,expected)) if a!=b),min(len(actual),len(expected)))
            raise AssertionError(f'Native font layout mismatch byte{mismatch}, case{(mismatch-4)//260}')
    print('PASS512 native font layouts/133124 bytes/two owned x86 repeats/independent rational24.')
else:raise ValueError(mode)
