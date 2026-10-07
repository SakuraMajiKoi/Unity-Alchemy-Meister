"""Owned numeric x87 fixtures. No original execution/content decoding."""
import json, pathlib, random, struct, sys
from fractions import Fraction

def single_rational(value):
    if value == 0:
        return 0
    sign=0x80000000 if value<0 else 0
    value=abs(value);n,d=value.numerator,value.denominator
    exponent=n.bit_length()-d.bit_length()
    if value < Fraction(2)**exponent:
        exponent-=1
    shift=23-exponent
    numerator=n<<shift if shift>=0 else n
    denominator=d if shift>=0 else d<<-shift
    quotient,remainder=divmod(numerator,denominator)
    if remainder*2>denominator or remainder*2==denominator and quotient&1:
        quotient+=1
    if quotient==1<<24:
        quotient>>=1;exponent+=1
    assert -126<=exponent<=127
    return sign | (exponent+127)<<23 | (quotient&0x7fffff)

def rational(raw):
    return Fraction(struct.unpack('<f',struct.pack('<I',raw))[0])

def bits(value):
    return struct.unpack('<I', struct.pack('<f', value))[0]

def prepare(directory):
    directory.mkdir(parents=True, exist_ok=True)
    rows=[]
    for current,target in [(0.,1.),(1.,0.),(560.,30.),(-560.,30.),(1.,1.),(-0.,-0.),(0.,-0.),(100.,-100.),(0.1,0.9),(1.0000001192092896,1.)]:
        for duration in [2,3,7,300,1000,16777217,2147483647]:
            for elapsed in sorted(set([1,duration//2,duration-1])):
                rows.append((bits(current),bits(target),elapsed,duration-elapsed,duration))
    rng=random.Random(210)
    for _ in range(24000):
        current=rng.getrandbits(23)|rng.randrange(90,146)<<23|rng.getrandbits(1)<<31
        target=rng.getrandbits(23)|rng.randrange(90,146)<<23|rng.getrandbits(1)<<31
        duration=rng.randrange(2,2147483648);elapsed=rng.randrange(1,duration)
        rows.append((current,target,elapsed,duration-elapsed,duration))
    (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<IIiii',*r) for r in rows))
    (directory/'fixture.json').write_text(json.dumps({'cases':len(rows),'seed':210,'scope':'Finite normal-result weighted coefficients; no channel/rendering proof'},indent=2))

def compare(directory):
    first=(directory/'repeat-0.bin').read_bytes()
    assert first==(directory/'repeat-1.bin').read_bytes(),'Owned oracle repeats differ'
    count=struct.unpack_from('<I',(directory/'input.bin').read_bytes())[0]
    assert len(first)==4+4*count and struct.unpack_from('<I',first)[0]==count
    data=(directory/'input.bin').read_bytes()
    for row in range(count):
        current,target,elapsed,remaining,duration=struct.unpack_from('<IIiii',data,4+20*row)
        a=rational(single_rational(rational(target)*rational(bits(elapsed))))
        b=rational(single_rational(rational(current)*rational(bits(remaining))))
        summed=rational(single_rational(a+b))
        reciprocal=rational(single_rational(Fraction(1,duration)))
        expected=single_rational(summed*reciprocal)
        # Rational zero loses sign; x87 nearest preserves two negative zero terms.
        if summed==0 and current==0x80000000 and target==0x80000000:
            expected=0x80000000
        actual=struct.unpack_from('<I',first,4+4*row)[0]
        assert expected==actual,f'Independent rational mismatch row{row}: {expected:08X}/{actual:08X}'
    (directory/'oracle-report.json').write_text(json.dumps({'status':'PASS','cases':count,'identicalRepeats':2,'independentRationalChecks':count},indent=2))

if __name__=='__main__':
    {'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
