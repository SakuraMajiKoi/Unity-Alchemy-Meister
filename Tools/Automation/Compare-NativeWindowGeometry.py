"""Independent exact-rational00476820 geometry and retained-field oracle."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('rounding',pathlib.Path(__file__).with_name('Compare-NativeMatrixBlend.py'))
r=importlib.util.module_from_spec(spec);spec.loader.exec_module(r)
def single(value):return r.rational(r.single_rational(Fraction(value)))
def signed(value):return value if value<2147483648 else value-4294967296
def trunc(value):return int(value)
def rounded(value,precision):
 value=Fraction(value)
 if value==0:return value
 negative=value<0;value=abs(value);n,d=value.numerator,value.denominator
 exponent=n.bit_length()-d.bit_length()
 if value<Fraction(2)**exponent:exponent-=1
 shift=precision-1-exponent;num=n<<shift if shift>=0 else n;den=d if shift>=0 else d<<-shift
 q,rem=divmod(num,den)
 if rem*2>den or rem*2==den and q&1:q+=1
 result=Fraction(q)*Fraction(2)**(exponent-precision+1)
 return -result if negative else result

def expected(row,precision=24):
 w=list(row[:32]);width,height=row[32:];lw,lh=map(signed,w[:2])
 if not w[4]:
  ox=trunc(Fraction(signed((w[2]-w[0])&0xffffffff),2));oy=trunc(Fraction(signed((w[3]-w[1])&0xffffffff),2))
  w[10:16]=[ox&0xffffffff,oy&0xffffffff,(w[2]-2*ox)&0xffffffff,(w[3]-2*oy)&0xffffffff,r.bits(1.),r.bits(1.)];return w
 w[16:]=[r.bits(1.) if i%5==0 else 0 for i in range(16)];w[5:7]=[width&0xffffffff,height&0xffffffff]
 mode=signed(w[9])
 if not 0<=mode<=2:return w
 pw,ph=width,height
 if mode!=2:
  pw,ph=lw,lh
  if not w[7]:
   ratio=single(rounded(Fraction(height,width),precision));ph=trunc(rounded(lw*ratio,precision))
   if ph<lh:ph=lh;pw=trunc(rounded(rounded(1/ratio,precision)*lh,precision))
 sx=single(Fraction(pw,lw));sy=single(Fraction(ph,lh));mx=my=Fraction(1);ox=oy=0
 if mode==1:mx=single(Fraction(width,lw));my=single(Fraction(height,lh))
 elif mode==2:mx,my=sx,sy
 def center(p,l,f):return trunc(rounded(rounded(single(p)-rounded(single(l)*f,precision),precision)/2,precision))
 if not w[7]:
  if sy>sx:
   oy=center(ph,lh,sx);sy=sx
   if mode:my=mx
  else:
   ox=center(pw,lw,sy);sx=sy
   if mode:mx=my
 w[2:4]=[pw,ph];w[10:16]=[ox&0xffffffff,oy&0xffffffff,(pw-2*ox)&0xffffffff,(ph-2*oy)&0xffffffff,r.single_rational(sx),r.single_rational(sy)]
 w[16]=r.single_rational(mx);w[21]=r.single_rational(my);return w
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(218);rows=[]
 for virtual in [0,1,2]:
  for mode in [-1,0,1,2,3]:
   for aspect in [0,1,2]:
    for size in [(1024,576,1280,720),(1024,576,1920,1080),(1024,576,1440,900),(1024,576,576,1024),(3,7,17,9),(7,3,9,17),(16777216,16777215,16777215,16777216)]:
     # Fitted mode0/1 result outside exact-single domain remains an explicit gate.
     if virtual and mode in [0,1] and not aspect and size[0]>16000000:continue
     lw,lh,width,height=size;w=[rng.getrandbits(32) for _ in range(32)];w[:2]=[lw,lh];w[4]=virtual;w[7]=aspect;w[9]=mode&0xffffffff;rows.append(w+[width,height])
 for n in range(4096):
  w=[rng.getrandbits(32) for _ in range(32)];w[:2]=[rng.randrange(1,4097),rng.randrange(1,4097)];w[4]=rng.randrange(3);w[7]=rng.randrange(3);w[9]=rng.randrange(3);rows.append(w+[rng.randrange(1,4097),rng.randrange(1,4097)])
 for values in [(0x80000000,0x7fffffff,0x7fffffff,0x80000000),(1,3,0,0),(1024,576,1023,575)]:
  w=[rng.getrandbits(32) for _ in range(32)];w[:4]=values;w[4]=0;rows.append(w+[-2147483648,0])
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<32I2i',*row) for row in rows))
def compare(directory,precision=24):
 data=(directory/'input.bin').read_bytes();a=(directory/('repeat-53-0.bin' if precision==53 else 'repeat-0.bin')).read_bytes();assert a==(directory/('repeat-53-1.bin' if precision==53 else 'repeat-1.bin')).read_bytes(),'Native geometry repeats differ'
 count=struct.unpack_from('<I',data)[0];assert len(data)==4+136*count and len(a)==4+128*count and struct.unpack_from('<I',a)[0]==count
 for n in range(count):
  row=struct.unpack_from('<32I2i',data,4+136*n);gold=expected(row,precision);actual=struct.unpack_from('<32I',a,4+128*n)
  assert gold==list(actual),f'Geometry mismatch row{n}: '+str([(i,x,y) for i,(x,y) in enumerate(zip(gold,actual)) if x!=y])
 (directory/('oracle-report-53.json' if precision==53 else 'oracle-report.json')).write_text(json.dumps({'status':'PASS','precision':precision,'cases':count,'wordChecks':32*count,'identicalRepeats':2,'scope':'Retained00476820 numeric geometry; sizes/settings required, no OS/device/default/preferences or gameplay FPS proof'},indent=2))
if __name__=='__main__':{'prepare':prepare,'compare':compare,'compare53':lambda p:compare(p,53)}[sys.argv[1]](pathlib.Path(sys.argv[2]))
