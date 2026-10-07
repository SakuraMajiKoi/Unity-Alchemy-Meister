"""Independent integer/rational24 row-major divided traversal and quad oracle."""
import importlib.util,json,pathlib,random,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('geometry',pathlib.Path(__file__).with_name('Compare-NativeSpriteGeometry.py'));g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g);r=g.r;op=g.op
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(232);rows=[]
 for n in range(2048):
  d=rng.choice([1,3,17,128,256,1023]);columns=rng.randint(1,4);lines=rng.randint(1,4)
  width=(columns-1)*d+rng.randint(1,d);height=(lines-1)*d+rng.randint(1,d)
  left=rng.randrange(columns*d);right=rng.randint(left+1,columns*d);top=rng.randrange(lines*d);bottom=rng.randint(top+1,lines*d)
  raw=lambda:rng.getrandbits(23)|rng.randrange(97,153)<<23|rng.getrandbits(1)<<31
  x,y=raw(),raw();z=rng.getrandbits(32);argb=rng.getrandbits(32);dimensions=[]
  for tile in range(16):
   if tile<columns*lines:
    requestedW=min(d,width-tile%columns*d);requestedH=min(d,height-tile//columns*d)
    dimensions.extend([rng.choice([requestedW,d,1<<(requestedW-1).bit_length()]),rng.choice([requestedH,d,1<<(requestedH-1).bit_length()])])
   else:dimensions.extend([1,1])
  if n<8:
   d=1;width=columns=4;height=lines=1;left=top=0;right=4;bottom=1;x=r.bits(16777216.);y=r.bits(-0.);dimensions=[1]*32
  rows.append((width,height,d,left,top,right,bottom,x,y,z,argb,*dimensions))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<7i4I32i',*row) for row in rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==2048 and len(data)==4+172*count and len(native)==4+2052*count
 oracle=bytearray(struct.pack('<I',count));positionDifferences=0;outsideUv=0
 for n in range(count):
  width,height,d,left,top,right,bottom,x,y,z,argb,*dimensions=struct.unpack_from('<7i4I32i',data,4+172*n)
  columns=(width+d-1)//d;firstX=left//d;firstY=top//d;lastX=(right+d-1)//d;lastY=(bottom+d-1)//d;gold=[0]*513;used=0;currentY=y
  for row in range(firstY,lastY):
   t=top%d if row==firstY else 0;b=bottom%d if row==lastY-1 and bottom%d else d;currentX=x
   for column in range(firstX,lastX):
    l=left%d if column==firstX else 0;rr=right%d if column==lastX-1 and right%d else d;tile=row*columns+column
    iw=r.single_rational(Fraction(1,dimensions[2*tile]));ih=r.single_rational(Fraction(1,dimensions[2*tile+1]))
    uv=lambda value,inv:r.single_rational(Fraction(value)*r.rational(inv))
    u0,u1,v0,v1=uv(l,iw),uv(rr,iw),uv(t,ih),uv(b,ih);xr=op(currentX,r.bits(rr-l));yb=op(currentY,r.bits(b-t))
    entry=[tile,l,t,rr,b,currentX,currentY,0]
    for corner in range(4):entry.extend([xr if corner>=2 else currentX,yb if corner&1 else currentY,0,argb,u1 if corner>=2 else u0,v1 if corner&1 else v0])
    gold[1+32*used:1+32*(used+1)]=entry;used+=1
    positionDifferences+=currentX!=op(x,r.bits(column*d+l-left))
    outsideUv+=rr>dimensions[2*tile] or b>dimensions[2*tile+1]
    currentX=xr
   currentY=op(currentY,r.bits(b-t))
  gold[0]=used;actual=struct.unpack_from('<513I',native,4+2052*n);assert tuple(gold)==actual,f'Divided source mismatch{n}'
  oracle.extend(struct.pack('<513I',*gold))
 assert positionDifferences>0 and outsideUv>0
 (directory/'oracle-divided.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=count*513,accumulatedPositionDifferences=positionDifferences,outsideActualChildRectangle=outsideUv,identicalRepeats=2,scope='Prepared numeric divided traversal/quad with supplied actual texture facts, not live source/capabilities/device/physical/native-video/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
