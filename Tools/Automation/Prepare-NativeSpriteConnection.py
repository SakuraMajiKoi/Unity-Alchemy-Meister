"""Independent native-shaped divided/CPU packet chain with hardware witnesses."""
import ctypes,hashlib,importlib.util,json,pathlib,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('geometry',pathlib.Path(__file__).with_name('Compare-NativeSpriteGeometry.py'));g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g);r=g.r;op=g.op
def prepare(directory):
 if directory.exists():raise SystemExit('Fresh connection fixture required')
 directory.mkdir(parents=True);libpath=pathlib.Path('Ported Game/Assets/Plugins/x86_64/sys4_sprite_math.dll').resolve();digest=hashlib.sha256(libpath.read_bytes()).hexdigest().upper()
 assert digest=='FB2C6D7C10E7717B38046882F8356BD494C351FDB238B59345894C7A19CBACC3'
 lib=ctypes.CDLL(str(libpath));lib.Sys4SpriteReciprocalEstimate.argtypes=[ctypes.c_float,ctypes.POINTER(ctypes.c_float)];assert lib.Sys4SpriteMathAbi()==1
 def estimate(bits):
  value=ctypes.c_float();assert lib.Sys4SpriteReciprocalEstimate(struct.unpack('<f',struct.pack('<I',bits))[0],ctypes.byref(value))==0
  return r.bits(value.value)
 width,height,sw,sh,edge,count=64,48,17,13,8,64
 rgba=bytes(channel for y in range(sh) for x in range(sw) for channel in ((x*37+y*13)%256,(x*11+y*43)%256,(x*29+y*17)%256,[0,64,128,255][(x+y)%4]))
 projection=[0]*16;ix=r.single_rational(Fraction(1,width));iy=r.single_rational(Fraction(1,height));projection[0]=op(ix,ix);projection[5]=op(iy,r.bits(-2.),True);projection[10]=projection[15]=r.bits(1.);projection[12]=op(ix^0x80000000,r.bits(-1.));projection[13]=op(iy,r.bits(1.))
 packets=bytearray(struct.pack('<8I',0x3433324d,count,width,height,sw,sh,edge,len(rgba))+rgba);inputs=bytearray(struct.pack('<8I',0x3433324d,count,width,height,sw,sh,edge,len(rgba))+rgba);witnesses=[];wordChecks=0
 rectangles=[(0,0,17,13),(1,1,24,16),(7,3,17,13),(8,8,24,16),(0,0,8,8),(16,0,24,16)]
 for n in range(count):
  left,top,right,bottom=rectangles[n%len(rectangles)];x=r.bits(3.+(n%4)*.25);y=r.bits(4.+(n%3)*.25);z=0x7fc00000;argb=[0xffffffff,0x80ffffff,0xffa070d0,0x4030a0e0][n%4];blend=n%2;threshold=10 if n%2==0 else 12
  matrix=[r.bits(v) for v in [1.25,.125,.01,.005 if n%3==0 else 0.,-.25,1.,.015,0.,0.,0.,1.,0.,1.25,-.75,.125,1.]]
  inputs.extend(struct.pack('<42I',left,top,right,bottom,x,y,z,argb,blend,threshold,*matrix,*projection))
  groups=[];currentY=y;firstX=left//edge;firstY=top//edge;lastX=(right+edge-1)//edge;lastY=(bottom+edge-1)//edge
  for row in range(firstY,lastY):
   t=top%edge if row==firstY else 0;b=bottom%edge if row==lastY-1 and bottom%edge else edge;currentX=x
   for column in range(firstX,lastX):
    l=left%edge if column==firstX else 0;rr=right%edge if column==lastX-1 and right%edge else edge;tile=row*3+column;tw=min(edge,sw-column*edge);th=min(edge,sh-row*edge)
    iw=r.single_rational(Fraction(1,tw));ih=r.single_rational(Fraction(1,th));uv=lambda value,inv:r.single_rational(Fraction(value)*r.rational(inv))
    u0,u1,v0,v1=uv(l,iw),uv(rr,iw),uv(t,ih),uv(b,ih);xr=op(currentX,r.bits(rr-l));yb=op(currentY,r.bits(b-t));vertices=[]
    for corner in range(4):vertices.extend([xr if corner>=2 else currentX,yb if corner&1 else currentY,0,argb,u1 if corner>=2 else u0,v1 if corner&1 else v0])
    groups.append([tile,vertices]);currentX=xr
   currentY=op(currentY,r.bits(b-t))
  points=len(groups)*4;bulk=points&~3 if points>threshold else 0;caseWitness=[]
  for groupIndex,(tile,vertices) in enumerate(groups):
   for corner in range(4):
    xyz=vertices[corner*6:corner*6+3];summed=[]
    for c in range(4):
     products=[op(xyz[i],matrix[4*i+c],True) for i in range(3)];first=op(products[0],products[1]);summed.append(op(op(first,products[2]),matrix[12+c]) if groupIndex*4+corner<bulk else op(first,op(products[2],matrix[12+c])))
    witness=estimate(summed[3]);caseWitness.append([summed[3],witness]);product=op(op(witness,summed[3],True),witness,True);refined=op(op(witness,witness),product^0x80000000)
    for c in range(3):vertices[corner*6+c]=op(summed[c],refined,True)
   packets.extend(b'')
  packets.extend(struct.pack('<I',len(groups)))
  for tile,vertices in groups:packets.extend(struct.pack('<115I',tile,blend,1,*projection,*vertices,*([0]*72)));wordChecks+=24
  witnesses.append(caseWitness)
 (directory/'packets.bin').write_bytes(packets);(directory/'connection.bin').write_bytes(inputs)
 (directory/'witnesses.json').write_text(json.dumps({'hardwareHelperSha256':digest,'cases':witnesses,'packetVertexWords':wordChecks},indent=2)+'\n',encoding='utf-8')
 (directory/'fixture.json').write_text(json.dumps(dict(status='PREPARED',cases=count,target=[width,height],source=[sw,sh],edge=edge,scope='Independent integer/rational24 divided traversal and rational32 CPU transform/refinement using RCPPS hardware witnesses; separate native-shaped D3D buffers receive complete packets; no original content/live owner/native-video/gameplay FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':prepare(pathlib.Path(sys.argv[1]))
