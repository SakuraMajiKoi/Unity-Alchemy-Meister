"""Independent exact-rational proof for owned SSE matrix instruction ordering."""
import importlib.util,json,pathlib,random,struct,sys
spec=importlib.util.spec_from_file_location('rounding',pathlib.Path(__file__).with_name('Compare-NativeMatrixBlend.py'))
rounding=importlib.util.module_from_spec(spec);spec.loader.exec_module(rounding)

def operation(a,b,multiply=False):
    x,y=rounding.rational(a),rounding.rational(b)
    value=x*y if multiply else x+y
    if value==0:
        if multiply:return (a^b)&0x80000000
        return 0x80000000 if a==b==0x80000000 else 0
    return rounding.single_rational(value)

def prepare(directory):
    directory.mkdir(parents=True,exist_ok=True)
    identity=[rounding.bits(1.) if n%5==0 else 0 for n in range(16)]
    pairs=[(identity,identity)]
    weights=[rounding.bits(1.)]*16
    cancellation=[rounding.bits(x) for x in [16777216.]*4+[1.]*4+[-16777216.]*4+[1.]*4]
    pairs.append((weights,cancellation))
    rng=random.Random(212)
    for _ in range(2048):
        def matrix():return [rng.getrandbits(23)|rng.randrange(106,143)<<23|rng.getrandbits(1)<<31 for n in range(16)]
        pairs.append((matrix(),matrix()))
    (directory/'input.bin').write_bytes(struct.pack('<I',len(pairs))+b''.join(struct.pack('<32I',*(a+b)) for a,b in pairs))

def compare(directory):
    data=(directory/'input.bin').read_bytes();first=(directory/'repeat-0.bin').read_bytes()
    assert first==(directory/'repeat-1.bin').read_bytes(),'SSE repeats differ'
    count=struct.unpack_from('<I',data)[0]
    assert len(data)==4+128*count and len(first)==4+64*count and struct.unpack_from('<I',first)[0]==count
    differences=0
    for case in range(count):
        words=struct.unpack_from('<32I',data,4+128*case)
        for row in range(4):
            for column in range(4):
                p=[operation(words[4*row+k],words[16+4*k+column],True) for k in range(4)]
                paired=operation(operation(p[0],p[1]),operation(p[2],p[3]))
                sequential=operation(operation(operation(p[0],p[1]),p[2]),p[3])
                expected=paired if row in (0,3) else sequential
                actual=struct.unpack_from('<I',first,4+64*case+4*(4*row+column))[0]
                assert expected==actual,f'Independent SSE mismatch case{case} row{row} col{column}'
                differences+=paired!=sequential
    assert differences>0,'Fixture must expose distinct row summation'
    (directory/'oracle-report.json').write_text(json.dumps({'status':'PASS','cases':count,'coefficientChecks':count*16,'rowOrderDifferences':differences,'identicalRepeats':2},indent=2))

if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
