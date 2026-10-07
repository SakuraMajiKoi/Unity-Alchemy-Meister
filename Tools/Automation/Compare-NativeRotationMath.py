"""Independent rational24 angle/matrix oracle; FSINCOS/RSQRT inputs are hardware witnesses."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('matrix',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'))
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
r=m.rounding
def op(a,b,multiply=False):return m.operation(a,b,multiply)
def sub(a,b):return op(a,b^0x80000000)
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True)
 axes=[(0,0,1),(0,0,-1),(1,0,0),(0,1,0),(1,2,-3),(-10,13,2),(0,0,0),(1e-8,-1e-8,1e-8)]
 rows=[(*axis,float(degrees)) for axis in axes for degrees in range(-360,361)]
 rng=random.Random(223)
 rows.extend((rng.uniform(-4,4),rng.uniform(-4,4),rng.uniform(-4,4),rng.uniform(-720,720)) for _ in range(512))
 rows.extend([(0.,0.,1.,-0.),(0.,0.,1.,1e-4),(0.,0.,1.,-1e-4)])
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<4f',*row) for row in rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes()
 assert native==(directory/'repeat-1.bin').read_bytes(),'Native rotation repeats differ'
 count=struct.unpack_from('<I',data)[0]
 assert len(data)==4+16*count and len(native)==4+88*count and struct.unpack_from('<I',native)[0]==count
 pi=0x40490fdb;one=0x3f800000;coefficients=[]
 for case in range(count):
  args=struct.unpack_from('<4I',data,4+16*case);w=struct.unpack_from('<22I',native,4+88*case)
  product=op(args[3],pi,True)
  radians=(product&0x80000000) if product&0x7fffffff==0 else r.single_rational(r.rational(product)/180)
  assert radians==w[0],f'Angle staging mismatch{case}'
  a,b,c,s,co=w[1:6];d=sub(one,co)
  ab=op(op(b,a,True),d,True);bc=op(op(b,c,True),d,True);ca=op(op(c,a,True),d,True)
  expected=[op(op(op(a,a,True),d,True),co),op(ab,op(c,s,True)),sub(ca,op(b,s,True)),0,
   sub(ab,op(c,s,True)),op(op(op(b,b,True),d,True),co),op(op(a,s,True),bc),0,
   op(op(b,s,True),ca),sub(bc,op(a,s,True)),op(op(op(c,c,True),d,True),co),0,0,0,0,one]
  assert tuple(expected)==w[6:],f'Independent rotation matrix mismatch{case}'
  coefficients.extend(expected)
 (directory/'oracle-matrices.bin').write_bytes(struct.pack('<I',count)+struct.pack('<'+str(len(coefficients))+'I',*coefficients))
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,angleChecks=count,coefficientChecks=16*count,identicalRepeats=2,scope='Rational angle/staged matrix arithmetic; x86 hardware sincos and explicit SSE rsqrt witnesses, not mathematical/CPU-independent transcendental oracle'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
