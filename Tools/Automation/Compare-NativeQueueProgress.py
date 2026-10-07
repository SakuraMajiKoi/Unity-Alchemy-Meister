"""Exact rational reference for recovered operations; no binary64 arithmetic oracle."""
import argparse, hashlib, json, struct, re
from fractions import Fraction as F
from pathlib import Path

def signed(n):
    n &= 0xffffffff
    return n if n < 0x80000000 else n-0x100000000

def rounding(value, precision):
    if not value: return F(0)
    sign = -1 if value < 0 else 1
    n,d=abs(value.numerator),value.denominator
    exponent=n.bit_length()-d.bit_length()
    if exponent>=0:
        if n < d << exponent: exponent-=1
    elif n << -exponent < d: exponent-=1
    shift=precision-1-exponent
    q,r=divmod(n << max(shift,0),d << max(-shift,0))
    divisor=d << max(-shift,0)
    if r*2>divisor or r*2==divisor and q&1: q+=1
    return sign*F(q,1 << shift) if shift>=0 else F(sign*q*(1 << -shift))

def float_bits(value, negative_zero=False):
    if not value: return 0x80000000 if negative_zero else 0
    exact=rounding(value,24)
    return struct.unpack('<I',struct.pack('<f',float(exact)))[0]

def fraction_bits(bits):
    sign=-1 if bits>>31 else 1
    exponent=(bits>>23)&255;mantissa=bits&0x7fffff
    if exponent==255: return None
    if exponent: mantissa|=0x800000;power=exponent-150
    else: power=-149
    return sign*F(mantissa*(1<<max(power,0)),1<<max(-power,0))

def alpha(bits,p):
    value=fraction_bits(bits)
    if value is None: return 0xffffff # Masked FISTP integer indefinite low32=0.
    product=rounding(value*255,p)
    integer=abs(product.numerator)//product.denominator
    if product<0: integer=-integer
    if integer < -(1<<63) or integer >= 1<<63: integer=0
    return ((integer&255)<<24)|0xffffff

def sample(row,p):
    clock,start,delay,duration,force=row
    pending=signed(clock)<signed(start+delay+duration) and force!=1
    bits=0
    if not pending: bits=0x3f800000
    elif signed(clock)>signed(start+delay):
        c=F(signed(clock))
        if signed(clock)<0: c=rounding(c+(1<<32),p)
        base=rounding(F(start)+delay,p)
        numerator=rounding(c-base,p)
        quotient=rounding(numerator/duration,p)
        bits=float_bits(quotient,not numerator and duration<0)
    return (int(pending),bits,alpha(bits,p),1)

def prepare(prefix):
    rows=[]
    starts=[0,1,-1,100,0x7fffffff,-0x80000000,0x7ffffff0,-16]
    delays=[0,1,-1,40,0x7fffffff,-0x80000000]
    durations=[0,1,-1,80,255,16777217,0x7fffffff,-0x80000000]
    for s in starts:
        for d in delays:
            for dur in durations:
                for c in [s,s+d-1,s+d,s+d+1,s+d+dur-1,s+d+dur,s+d+dur+1]:
                    for force in [0,1,2,-1]: rows.append((c&0xffffffff,s,d,dur,force))
    seed=0x223190
    def random():
        nonlocal seed
        seed=(seed*1664525+1013904223)&0xffffffff
        return seed
    for _ in range(12000):
        s,d,dur=signed(random()),signed(random()),signed(random())
        rows.append((random(),s,d,dur,signed(random()%4)-1))
    # Quotients one rational step either side of a float midpoint below1.
    # A binary64 division can round onto that midpoint; extended precision must not.
    for q in range(1,256,2):
        coefficient=(1<<24)+q;modulus=1<<25
        for sign in [-1,1]:
            residue=(sign*pow(coefficient,-1,modulus))%modulus
            denominator=residue+((0x7fffffff-residue)//modulus)*modulus
            numerator=(denominator*coefficient-sign)//modulus
            rows.append((numerator-1000,-1000,0,denominator,0))
    alphas={0,0x80000000,0x7f800000,0xff800000,0x7fc00000,0xffc00000,0x7f7fffff,0xff7fffff,1,0x80000001}
    for k in range(-512,513):
        bits=float_bits(F(k,255))
        alphas.update([(bits-1)&0xffffffff,bits,(bits+1)&0xffffffff])
    prefix.parent.mkdir(parents=True,exist_ok=True)
    Path(str(prefix)+'-clocks.bin').write_bytes(b''.join(struct.pack('<Iiiii',*r) for r in rows))
    Path(str(prefix)+'-alphas.bin').write_bytes(b''.join(struct.pack('<I',v) for v in sorted(alphas)))
    return rows,sorted(alphas)

def compare(root):
    prefix=root/'input'
    data=Path(str(prefix)+'-clocks.bin').read_bytes();rows=list(struct.iter_unpack('<Iiiii',data))
    alphas=[v[0] for v in struct.iter_unpack('<I',Path(str(prefix)+'-alphas.bin').read_bytes())]
    device_controls=[]
    for repeat in [0,1]:
        log=(root/f'repeat-{repeat}/probe.stdout.log').read_text(encoding='utf-8')
        found=re.search(r'Native-shaped device flags36 selected x87 control=(\d+)',log)
        if not found: raise AssertionError('Owned device precision observation absent')
        word=int(found[1])
        if word&0xf00 or word&0x3f!=0x3f: raise AssertionError('Device did not select24/nearest/masked')
        device_controls.append(word)
    count=0;first=None;profile_differences={};prior=None;precision_examples=[]
    for precision,word in [(24,0),(53,512),(64,768)]:
        expected=[sample(r,precision) for r in rows]+[(0,b,alpha(b,precision),1) for b in alphas]
        for repeat in [0,1]:
            payload=(root/f'repeat-{repeat}/results-{word}.bin').read_bytes()
            observed=list(struct.iter_unpack('<IIII',payload))
            if len(expected)!=len(observed): raise AssertionError('Incomplete numeric result')
            for index,(a,b) in enumerate(zip(expected,observed)):
                if a!=b: raise AssertionError(f'precision{precision} row{index}: expected{a}, got{b}')
            count+=len(expected)
        if precision==64:
            profile_differences['64vs53']=sum(a!=b for a,b in zip(prior,expected))
            precision_examples=[{'input':rows[i], 'precision53':a, 'precision64':b} for i,(a,b) in enumerate(zip(prior[:len(rows)],expected)) if a!=b][:3]
        prior=expected
        if first is None: first=expected
        else: profile_differences[str(precision)]=sum(a!=b for a,b in zip(first,expected))
    report={'status':'PASS','scope':'Exact rational staged x87 nearest profiles24/53/64 versus owned x86 instructions; native-shaped device selects24/nearest/masked; full host FPU ownership unjoined',
            'ownedDeviceControlWords':device_controls,'clockCases':len(rows),'alphaCases':len(alphas),'comparedRecords':count,'assertedFields':count*4,
            'differencesFromPrecision24':profile_differences,'precisionCounterexamples':precision_examples,'files':[{'path':str(p.relative_to(root)), 'sha256':hashlib.sha256(p.read_bytes()).hexdigest()} for p in root.rglob('*.bin')]}
    (root/'comparison.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
    print(f'PASS numeric records={count}; native precision policy OPEN')

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('action',choices=['prepare','compare']);parser.add_argument('directory',type=Path);args=parser.parse_args()
    if args.action=='prepare': prepare(args.directory/'input')
    else: compare(args.directory)
