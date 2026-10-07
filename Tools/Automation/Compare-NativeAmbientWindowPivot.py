"""Independent rational native pivot/window ordering; numeric data only."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('rounding',pathlib.Path(__file__).with_name('Compare-NativeMatrixBlend.py'))
r=importlib.util.module_from_spec(spec);spec.loader.exec_module(r)
spec=importlib.util.spec_from_file_location('operations',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'))
op=importlib.util.module_from_spec(spec);spec.loader.exec_module(op)
def prepare(directory):
    directory.mkdir(parents=True,exist_ok=True);rows=[]
    for kind in [0,19,20,29,30]:
        for mode in [0,1,2,3]:
            for flag in [0,1]:
                for offset in [0,1,-1,16777217,2147483647,-2147483648]:
                    for pivot in [0.,-0.,1.,-1.,16777216.,-16777216.,2**-40]:
                        rows.append((r.bits(pivot),r.bits(-pivot),r.bits(-0.),kind,0,-1,flag,mode,offset,-offset if offset!=-2147483648 else offset,r.bits(1.5),r.bits(.75)))
    for selected in [0,37,38,39]:
        for mode in [0,1,2,3]:
            for flag in [0,1]:
                for kind in [0,20,29,30]:
                    rows.append((r.bits(10.),r.bits(20.),r.bits(-0.),kind,0,selected,flag,mode,17,-19,r.bits(1.5),r.bits(.75)))
    rng=random.Random(225)
    for _ in range(8192):
        raw=lambda:rng.getrandbits(23)|rng.randrange(95,157)<<23|rng.getrandbits(1)<<31
        factor=lambda:rng.getrandbits(23)|rng.randrange(120,135)<<23|rng.getrandbits(1)<<31
        rows.append((raw(),raw(),raw(),rng.choice([0,19,20,29,30]),rng.choice([0,0,1]),rng.choice([-1,0,37,38,39]),rng.choice([0,0,1]),rng.choice([0,1,2,2,3]),rng.randrange(-2147483648,2147483648),rng.randrange(-2147483648,2147483648),factor(),factor()))
    (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<III7iII',*row) for row in rows))
def axis(pivot,factor,offset,branch):
    if branch==1:
        product=op.operation(pivot,factor,True)
        return r.single_rational(r.rational(product)+offset)
    if branch==2:
        quotient=r.single_rational(Fraction(offset)/r.rational(factor)) if offset else factor&0x80000000
        return op.operation(quotient,pivot)
    return r.single_rational(Fraction(offset)+r.rational(pivot))
def compare(directory):
    data=(directory/'input.bin').read_bytes();first=(directory/'repeat-0.bin').read_bytes()
    assert first==(directory/'repeat-1.bin').read_bytes(),'Native pivot repeats differ'
    count=struct.unpack_from('<I',data)[0]
    assert len(data)==4+count*48 and len(first)==4+count*12 and struct.unpack_from('<I',first)[0]==count
    for n in range(count):
        x,y,z,kind,outer,selected,flag,mode,ox,oy,sx,sy=struct.unpack_from('<III7iII',data,4+48*n)
        if not outer and (selected<0 or mode==1 and selected==38):
            if flag:ox=oy=0;sx=sy=r.bits(1.)
            branch=(1 if 20<=kind<30 else 2) if mode==2 else 0
            x,y=axis(x,sx,ox,branch),axis(y,sy,oy,branch)
        expected=(x,y,z);actual=struct.unpack_from('<III',first,4+12*n)
        assert expected==actual,f'Independent pivot mismatch row{n}: {expected}/{actual}'
    (directory/'oracle-report.json').write_text(json.dumps({'status':'PASS','cases':count,'coefficientChecks':3*count,'identicalRepeats':2,'integerLoad':'FILD exact integer; arithmetic rounds24, no early integer rounding'},indent=2))
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
