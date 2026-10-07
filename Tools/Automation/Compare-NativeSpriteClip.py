"""Independent signed32 rectangle/round24 draw-position oracle."""
import importlib.util,json,pathlib,random,struct,sys
spec=importlib.util.spec_from_file_location('math',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);r=m.rounding
def u(v):return v&0xffffffff
def s(v):return v if v<0x80000000 else v-0x100000000
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rows=[];rng=random.Random(228)
 rects=[(-1,-1,17,19),(0,0,32,64),(-2147483648,-2147483648,2147483647,2147483647),(0,0,0,0)]
 bounds=[(0,0,16,16),(2147483647,2147483647,2147483647,2147483647),(-10,-20,100,200),(-1,-1,1,1)]
 for rect in rects:
  for bound in bounds:
   for xy in [0.,-0.,1.,16777216.]:
    for flag in [0,1]:rows.append((*rect,*bound,r.bits(xy),r.bits(-xy),r.bits(-0.),flag,16777217,-2147483648))
 for _ in range(8192):
  raw=lambda:rng.getrandbits(23)|rng.randrange(95,157)<<23|rng.getrandbits(1)<<31
  ints=[rng.randrange(-2147483648,2147483648) for _ in range(8)]
  rows.append((*ints,raw(),raw(),raw(),rng.randrange(2),rng.randrange(-2147483648,2147483648),rng.randrange(-2147483648,2147483648)))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<8i3I3i',*row) for row in rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert len(data)==4+56*count and len(native)==4+32*count
 oracle=bytearray(struct.pack('<I',count))
 for n in range(count):
  row=struct.unpack_from('<8i3I3i',data,4+56*n);rect=list(row[:4]);bounds=row[4:8];xyz=list(row[8:11]);expand,ox,oy=row[11:]
  for axis in range(2):
   if rect[axis]<bounds[axis]:
    delta=r.bits(s(u(bounds[axis]-rect[axis])));rect[axis]=bounds[axis]
    xyz=[m.operation(delta if i==axis else 0,xyz[i]) for i in range(3)]
  rect[2]=min(rect[2],bounds[2]);rect[3]=min(rect[3],bounds[3])
  if expand:rect[2]=s(u(rect[2]+2*ox));rect[3]=s(u(rect[3]+2*oy))
  expected=tuple(u(v) for v in rect)+tuple(xyz)+(int(rect[0]<rect[2] and rect[1]<rect[3]),)
  actual=struct.unpack_from('<8I',native,4+32*n);assert expected==actual,f'Clip oracle mismatch{n}: {expected}/{actual}'
  oracle.extend(struct.pack('<8I',*expected))
 (directory/'oracle-clip.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=8*count,identicalRepeats=2,scope='Native numeric source clipping/position/expansion before draw, not live source bounds/renderer/production/native-video/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
