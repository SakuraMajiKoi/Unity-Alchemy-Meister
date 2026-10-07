"""Rational24 finite rotation; x86 FSINCOS/RSQRT values remain hardware witnesses."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('rotation',pathlib.Path(__file__).with_name('Compare-NativeRotationMath.py'))
m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
r=m.r
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(244);rows=[]
 durations=[3,31,255,500,1000,16777217,33554435,2147483647]
 for n in range(4096):
  d=durations[n%len(durations)];e=rng.randrange(1,d)
  c=[rng.uniform(-3,3) for _ in range(3)]+[rng.uniform(-360,360)]
  t=[rng.uniform(-3,3) for _ in range(3)]+[rng.uniform(-360,360)]
  rows.append(struct.pack('<8f3i',*c,*t,e,d-e,d))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==4096 and len(data)==4+44*count and len(native)==4+100*count
 words=[];duration_differences=0;angle_differences=0
 for n in range(count):
  raw=struct.unpack_from('<8I3i',data,4+44*n);got=struct.unpack_from('<25I',native,4+100*n)
  e,remaining,d=raw[8:];ew=r.single_rational(e);rw=r.single_rational(remaining);dw=r.single_rational(d)
  reciprocal=r.single_rational(1/r.rational(dw));expected=[]
  for p in range(4):
   total=m.op(m.op(raw[p],rw,True),m.op(raw[p+4],ew,True))
   if p==3:
    degrees=r.single_rational(r.rational(total)/r.rational(dw))
    value=r.single_rational(r.rational(m.op(degrees,0x40490fdb,True))/180)
    reciprocal_degrees=m.op(total,reciprocal,True)
    angle_differences+=reciprocal_degrees!=degrees
   else:
    value=m.op(total,reciprocal,True)
    exact_duration=m.op(total,r.single_rational(Fraction(1,d)),True)
    duration_differences+=value!=exact_duration
   expected.append(value)
  assert tuple(expected)==got[:4],f'Rotation interpolation {n}'
  a,b,c,s,co=got[4:9];one=0x3f800000;delta=m.sub(one,co)
  ab=m.op(m.op(b,a,True),delta,True);bc=m.op(m.op(b,c,True),delta,True);ca=m.op(m.op(c,a,True),delta,True)
  matrix=[m.op(m.op(m.op(a,a,True),delta,True),co),m.op(ab,m.op(c,s,True)),m.sub(ca,m.op(b,s,True)),0,
   m.sub(ab,m.op(c,s,True)),m.op(m.op(m.op(b,b,True),delta,True),co),m.op(m.op(a,s,True),bc),0,
   m.op(m.op(b,s,True),ca),m.sub(bc,m.op(a,s,True)),m.op(m.op(m.op(c,c,True),delta,True),co),0,0,0,0,one]
  assert tuple(matrix)==got[9:],f'Rotation matrix {n}';words.extend(expected+matrix)
 (directory/'oracle.bin').write_bytes(struct.pack('<I',count)+struct.pack('<'+str(len(words))+'I',*words))
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,words=len(words),durationDifferences=duration_differences,angleDifferences=angle_differences,scope='Rational24 interpolation/matrix; hardware sincos/rsqrt witnesses; no native gameplay acceptance'),indent=2),encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
