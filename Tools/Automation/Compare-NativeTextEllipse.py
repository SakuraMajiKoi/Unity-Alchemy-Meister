"""Independent rational24/decimal sqrt/native SSE2 instruction interpreter; numeric data only."""
from pathlib import Path
import decimal,hashlib,importlib.util,json,math,random,re,struct,sys
from fractions import Fraction as F
spec=importlib.util.spec_from_file_location('rational',Path(__file__).with_name('Compare-NativeQueueProgress.py'))
r=importlib.util.module_from_spec(spec);spec.loader.exec_module(r)
root=Path.cwd();folder=Path(sys.argv[2]);mode=sys.argv[1]
if mode=='prepare':
    folder.mkdir(parents=True,exist_ok=False)
    rows=[(x,y) for x in range(21) for y in range(21)]+[(4096,4096),(-4096,4096),(4096,-4096),(0,4096),(4096,0),(-2,3),(3,-2),(-1,1),(1,-1)]
    rng=random.Random(268)
    while len(rows)<512:
        row=(rng.randrange(-64,65),rng.randrange(-64,65))
        if sum(row)>=0 and row not in rows:rows.append(row)
    (folder/'input.bin').write_bytes(struct.pack('<I',512)+b''.join(struct.pack('<ii',*row) for row in rows));sys.exit()

binary=(root/'Original Translated Game/age.exe').read_bytes();assert hashlib.sha256(binary).hexdigest().upper()=='977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe=struct.unpack_from('<I',binary,60)[0];start=pe+24+struct.unpack_from('<H',binary,pe+20)[0];sections=[]
for n in range(struct.unpack_from('<H',binary,pe+6)[0]):
    vs,rva,size,raw=struct.unpack_from('<4I',binary,start+n*40+8);sections.append((rva,max(vs,size),raw))
def memory(address,count):
    for v,size,raw in sections:
        if v<=address-0x400000<v+size:return struct.unpack_from('<'+'d'*count,binary,raw+address-0x400000-v)
    raise ValueError('Numeric table address')
code={}
for name,entry,first,last in [('sin','0056680E',0x566825,0x566955),('cos','0056665E',0x566675,0x5667a5)]:
    rows=[]
    for line in (root/f'Tools/Artifacts/CombatC3Animated/NativeTextEllipse268TrigCore/function-{entry}.txt').read_text(encoding='utf-8').splitlines():
        m=re.fullmatch(r'([0-9a-f]{8})  (.*)',line)
        if m and first<=int(m[1],16)<=last:rows.append(m[2])
    code[name]=rows
def trig(name,argument):
    if argument==0:return 0.0 if name=='sin' else 1.0
    registers=[[0.0,0.0] for _ in range(8)];registers[0][0]=argument;integers={'EAX':0,'EDX':0}
    for instruction in code[name]:
        op,rest=instruction.split(' ',1);dest,source=rest.split(',',1)
        if dest=='ESP':continue
        if op=='CVTSD2SI':integers[dest]=round(registers[int(source[3:])][0]);continue
        if op=='LEA':integers[dest]=int(re.search(r'0x([0-9a-f]+)',source)[1],16);continue
        if op in ('ADD','AND','SHL'):
            value=integers[source] if source in integers else int(source,0)
            integers[dest]=(integers[dest]+value if op=='ADD' else integers[dest]&value if op=='AND' else integers[dest]<<value)&0xffffffff;continue
        index=int(dest[3:]);old=registers[index][:]
        if source.startswith('XMM'):value=registers[int(source[3:])][:]
        else:
            m=re.search(r'\[(?:0x([0-9a-f]+)|EAX(?: \+ 0x([0-9a-f]+))?)\]',source)
            address=int(m[1],16) if m[1] else integers['EAX']+(int(m[2],16) if m[2] else 0)
            value=list(memory(address,2 if 'xmmword' in source else 1));value+=([0.0] if len(value)==1 else [])
        if op in ('MOVSD','MOVLPD'):registers[index][0]=value[0]
        elif op=='MOVAPD':registers[index]=value
        elif op=='UNPCKLPD':registers[index]=[old[0],value[0]]
        elif op=='UNPCKHPD':registers[index]=[old[1],value[1]]
        else:
            for lane in range(2 if op.endswith('PD') else 1):
                registers[index][lane]=old[lane]+value[lane] if op.startswith('ADD') else old[lane]-value[lane] if op.startswith('SUB') else old[lane]*value[lane]
    return registers[4][0]
def f(value):return r.rounding(value,24)
def bits(value):return struct.pack('<I',r.float_bits(value))
def coordinate(value,radius):
    product=f(F(value)*radius)
    return int(f(product+(F(1,2) if product>0 else -F(1,2) if product<0 else 0)))
source=(folder/'input.bin').read_bytes();native=(folder/'repeat-0.bin').read_bytes();assert native==(folder/'repeat-1.bin').read_bytes()
count=struct.unpack_from('<I',source)[0];expected=[struct.pack('<I',count)];offsets=0;decimal.getcontext().prec=110
for n in range(count):
    x,y=struct.unpack_from('<ii',source,4+n*8);total=F(x+y)
    root=f(F(decimal.Decimal(x+y).sqrt()));den=f(root*8)
    step=f(F(360)/den) if den else None;angle=F(0);points=[]
    while True:
        argument=f(f(angle*180)/F(math.pi));sin=trig('sin',float(argument));cos=trig('cos',float(argument))
        points.append(bits(angle)+bits(argument)+struct.pack('<ddii',sin,cos,coordinate(sin,x),coordinate(cos,y)))
        if step is None:break
        angle=f(angle+step)
        if angle>=360:break
    expected.append(bits(total)+bits(root)+bits(den)+(bits(step) if step is not None else struct.pack('<I',0x7f800000))+struct.pack('<I',len(points))+b''.join(points));offsets+=len(points)
result=b''.join(expected);(folder/'oracle.bin').write_bytes(result)
assert result==native,'Exact independent native ellipse numeric packet mismatch'
(folder/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,offsets=offsets,bytes=len(result),sha256=hashlib.sha256(result).hexdigest().upper(),scope='Exact rational24 argument/step/rounding, decimal sqrt and independent original SSE2/table interpreter versus owned x86 instruction reconstruction; no original code execution/render/gameplay acceptance'),indent=2),encoding='utf-8')
