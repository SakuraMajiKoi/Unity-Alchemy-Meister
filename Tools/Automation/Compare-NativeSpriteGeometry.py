"""Independent exact24 sprite UV/quad/Begin16 viewport projection oracle."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('math',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);r=m.rounding
op=m.operation;ONE=r.bits(1.);NEG_TWO=r.bits(-2.)
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(230);rows=[]
 for n in range(4096):
  rect=[rng.randint(-16777216,16777216) for _ in range(4)]
  if n<16:rect=rng.choice([(0,0,128,128),(-1,-1,1,1),(0,0,0,0),(-16777216,-16777216,16777216,16777216)])
  tw,th=[rng.choice([1,3,17,128,304,1024,2048,65536,16777216]) for _ in range(2)]
  raw=lambda:rng.getrandbits(23)|rng.randrange(97,155)<<23|rng.getrandbits(1)<<31
  xyz=[raw() for _ in range(3)] if n>=16 else [r.bits(-0.),r.bits(-0.),r.bits(-0.)]
  viewport=[rng.choice([0,1,17,16777215,16777216]) for _ in range(2)]+[rng.choice([1,3,17,304,576,720,1024,1280,16777216]) for _ in range(2)]
  rows.append((*rect,tw,th,*xyz,rng.getrandbits(32),*viewport))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<6i4I4i',*row) for row in rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==4096 and len(data)==4+56*count and len(native)==4+168*count
 oracle=bytearray(struct.pack('<I',count));divisionDifferences=0
 for n in range(count):
  rect0,rect1,rect2,rect3,tw,th,x,y,z,argb,vx,vy,vw,vh=struct.unpack_from('<6i4I4i',data,4+56*n)
  iw=r.single_rational(Fraction(1,tw));ih=r.single_rational(Fraction(1,th))
  def uv(value,inv):return r.single_rational(Fraction(value)*r.rational(inv))
  u0,u1,v0,v1=uv(rect0,iw),uv(rect2,iw),uv(rect1,ih),uv(rect3,ih)
  right=op(x,r.bits(rect2-rect0));bottom=op(y,r.bits(rect3-rect1));gold=[]
  for corner in range(4):gold.extend([right if corner>=2 else x,bottom if corner&1 else y,z,argb,u1 if corner>=2 else u0,v1 if corner&1 else v0])
  projection=[0]*16;ix=r.single_rational(Fraction(1,vw));iy=r.single_rational(Fraction(1,vh))
  projection[0]=op(ix,ix);projection[5]=op(iy,NEG_TWO,True);projection[10]=projection[15]=ONE
  tx=op(op(r.bits(vx),ix,True),NEG_TWO,True);tx=op(op(tx,ix^0x80000000),ONE^0x80000000)
  ty=op(op(op(op(r.bits(vy),r.bits(vy)),ONE),iy,True),ONE);projection[12]=tx;projection[13]=ty
  gold.extend(projection+[iw,ih]);actual=struct.unpack_from('<42I',native,4+168*n);assert tuple(gold)==actual,f'Independent sprite geometry mismatch{n}'
  divisionDifferences+=u0!=r.single_rational(Fraction(rect0,tw))
  oracle.extend(struct.pack('<42I',*gold))
 assert divisionDifferences>0,'Fixture must expose direct-division approximation'
 (directory/'oracle-geometry.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=count*42,uvDirectDivisionDifferences=divisionDifferences,identicalRepeats=2,scope='Numeric no-center sprite quad/UV and explicit Begin16 viewport projection; no source/device/projection pixels/production/native-video/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
