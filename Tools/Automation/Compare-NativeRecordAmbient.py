"""Independent integer/rational24 ambient outputs; hardware rotation primitive witnesses."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
def load(name):
 spec=importlib.util.spec_from_file_location(name,pathlib.Path(__file__).with_name(name+'.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m
finite=load('Compare-NativeRecordColorAtlas');rot=load('Compare-NativeRotationMath');r=rot.r
u=finite.u;s=finite.s;op=rot.op;sub=rot.sub
ONE=0x3f800000
def prepare(directory):
 finite.prepare(directory);data=(directory/'input.bin').read_bytes();rng=random.Random(226);rows=[]
 for n in range(2048):
  row=list(struct.unpack_from('<187I',data,4+748*n));w=row[:185]
  w[0]=[1,5,5,7][n%4]
  for at in [0x20c,0x210,0x214,0x218,0x21c]:w[at//4]=rng.choice([0,1,100,0xfffffff0])
  for at in [0x220,0x224,0x228,0x22c,0x230]:w[at//4]=u(rng.choice([-1,0,1,2,3,5,1000,0x7fffffff]))
  w[0x240//4]=rng.getrandbits(32)
  axis=rng.choice([(0.,0.,1.),(1.,2.,-3.),(-10.,13.,2.),(0.,0.,0.)]);w[0x244//4:0x250//4]=[r.bits(v) for v in axis]
  for at in [0x250,0x290]:
   w[at//4:at//4+16]=[r.bits(rng.uniform(-10,10)) for _ in range(16)]
  # Exact odd-period/midpoint and wrapping clocks, including period1 overshoot.
  if n<32:
   w[0]=5;w[0x224//4]=[1,3,5,0x7fffffff][n%4];w[0x210//4]=100;row[185]=u(100+w[0x224//4]//2)
   for at in [0x220,0x228,0x22c,0x230]:w[at//4]=0
  previous=rng.choice([0,1,row[185],u(row[185]-1),u(row[185]-17),0xffffffff]);rows.append((*w,*row[185:],previous))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<188I',*row) for row in rows))
def blend(current,target,weight,remaining,period):
 a=op(target,r.bits(weight),True);b=op(current,r.bits(remaining),True)
 total=op(b,a);reciprocal=r.single_rational(Fraction(1,period));return op(total,reciprocal,True)
def expected(row,witness):
 result=finite.expected(row[:187]);w=result[:185];clock,force,previous=row[185:];matrices=[ONE if n%16%5==0 else 0 for n in range(48)]
 def elapsed(at):
  if w[at//4]==0:w[at//4]=clock
  return u(clock-w[at//4])
 def triangle(time,period):
  phase=time%period
  if phase>=period//2:phase=period-phase
  return u(phase*2)
 if w[0]&4:
  period=s(w[0x220//4])
  if period>0:
   weight=triangle(elapsed(0x20c),period);remaining=u(period-weight);color=result[185]
   result[185]=sum(((u(((color>>shift)&255)*remaining+((w[0x240//4]>>shift)&255)*weight)//period)&255)<<shift for shift in range(0,32,8));result[190]=1
  for start,at,target,output in [(0x210,0x224,0x250,0),(0x218,0x22c,0x290,32)]:
   period=s(w[at//4])
   if period<=0:continue
   weight=triangle(elapsed(start),period);remaining=u(period-weight)
   matrices[output:output+16]=[blend(ONE if n%5==0 else 0,w[target//4+n],s(weight),s(remaining),period) for n in range(16)];result[190]=1
  period=s(w[0x228//4])
  if period>0:
   degrees=u((elapsed(0x214)%period)*360)//period;product=op(r.bits(degrees),0x40490fdb,True)
   radians=r.single_rational(r.rational(product)/180) if product&0x7fffffff else product
   assert witness[0]==radians,'Ambient degree/radians conversion'
   a,b,c,si,co=witness[1:];d=sub(ONE,co);ab=op(op(b,a,True),d,True);bc=op(op(b,c,True),d,True);ca=op(op(c,a,True),d,True)
   matrices[16:32]=[op(op(op(a,a,True),d,True),co),op(ab,op(c,si,True)),sub(ca,op(b,si,True)),0,sub(ab,op(c,si,True)),op(op(op(b,b,True),d,True),co),op(op(a,si,True),bc),0,op(op(b,si,True),ca),sub(bc,op(a,si,True)),op(op(op(c,c,True),d,True),co),0,0,0,0,ONE];result[190]=1
  else:assert witness==(0,0,0,0,0,0)
  period=s(w[0x230//4])
  if period>0:
   frame=(elapsed(0x21c)//period)%w[0x238//4];columns=s(w[0x23c//4]);q=finite.div(s(frame),columns);rem=s(frame)-q*columns
   dx=u(s(u(w[4]-w[2]))*rem);dy=u(s(u(w[5]-w[3]))*q)
   result[186]=u(result[186]+dx);result[188]=u(result[188]+dx);result[187]=u(result[187]+dy);result[189]=u(result[189]+dy)
   if frame!=(u(previous-w[0x21c//4])//period)%w[0x238//4]:result[190]=1
 else:assert witness==(0,0,0,0,0,0)
 result[:185]=w
 return result+matrices+list(witness)
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==2048 and len(data)==4+752*count and len(native)==4+984*count
 oracle=bytearray(struct.pack('<I',count))
 for n in range(count):
  row=struct.unpack_from('<188I',data,4+752*n);actual=struct.unpack_from('<246I',native,4+984*n);gold=expected(row,actual[240:])
  for i,(a,b) in enumerate(zip(gold,actual)):assert a==b,f'Ambient oracle mismatch case{n} word{i}: {a:08x}/{b:08x}'
  oracle.extend(struct.pack('<246I',*gold))
 (directory/'oracle-records.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=count*246,identicalRepeats=2,scope='Independent integer/rational24 ambient clocks/raw/local/matrices; native CPU rotation primitive witnesses; no physical draw/VM/production/native-video/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
