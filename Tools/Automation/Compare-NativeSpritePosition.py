"""Independent rational24 proof of47DAC0 no-center window position."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('arithmetic',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'));op=importlib.util.module_from_spec(spec);spec.loader.exec_module(op);r=op.rounding

def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(238);rows=[]
 for n in range(4096):
  raw=lambda:rng.getrandbits(23)|rng.randrange(104,147)<<23|rng.getrandbits(1)<<31
  x,y=raw(),raw();source=rng.choice([-1,0,19,20,29,30,192]);outer=rng.choice([0,0,0,1]);selected=rng.choice([-2,-1,0,37,38,39])
  flag=rng.randrange(2);mode=rng.randrange(4);ox,oy=rng.randint(-2147483648,2147483647),rng.randint(-2147483648,2147483647)
  sx,sy=r.bits(rng.choice([.5,.75,1.,1.5,2.,3.])),r.bits(rng.choice([.5,.75,1.,1.5,2.,3.]))
  if n<256:x=r.bits([-2.5,-1.5,-.5,-0.,0.,.5,1.5,16777216.][n%8]);y=x;source=20;outer=0;selected=[-1,0,38,39][n//8%4];flag=n//32%2;mode=n//64%4;ox=oy=0;sx=sy=r.bits(1.)
  rows.append((x,y,rng.getrandbits(32),source,outer,selected,flag,mode,ox,oy,sx,sy))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<3I7i2I',*v) for v in rows))

def compare(directory):
 data=(directory/'input.bin').read_bytes();actual=(directory/'repeat-0.bin').read_bytes();assert actual==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==4096 and len(data)==4+48*count and len(actual)==4+12*count
 oracle=bytearray(struct.pack('<I',count));negativeBias=0
 def scale(value,factor):
  product=op.operation(value,factor,True);biased=op.operation(product,r.bits(.5));rounded=int(r.rational(biased))
  assert -2147483648<=rounded<=2147483647
  return r.single_rational(Fraction(rounded))
 for n in range(count):
  x,y,z,source,outer,selected,flag,mode,ox,oy,sx,sy=struct.unpack_from('<3I7i2I',data,4+48*n)
  original=x
  if not outer:
   special=20<=source<30
   if flag:ox=oy=0;sx=sy=r.bits(1.)
   if selected>=0 and selected!=38:
    if special:x,y=scale(x,sx),scale(y,sy)
   else:
    dx=dy=0
    if mode!=1 or selected>=0:
     if special:x,y=scale(x,sx),scale(y,sy);dx=r.single_rational(Fraction(ox));dy=r.single_rational(Fraction(oy))
     elif not flag:dx=r.single_rational(Fraction(ox)/r.rational(sx));dy=r.single_rational(Fraction(oy)/r.rational(sy))
    x,y=op.operation(x,dx),op.operation(y,dy)
   negativeBias+=special and r.rational(original)<0 and x!=original
  gold=(x,y,z);observed=struct.unpack_from('<3I',actual,4+12*n);assert gold==observed,f'Position row{n}: {gold}/{observed}'
  oracle.extend(struct.pack('<3I',*gold))
 assert negativeBias>0
 (directory/'oracle-position.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps({'status':'PASS','cases':count,'wordChecks':count*3,'negativeBiasedConversions':negativeBias,'identicalRepeats':2,'scope':'Captured no-center numeric sprite position; no live OS/source/graphics factory/video/FPS acceptance'},indent=2),encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
