"""Synthetic packed XYZ/UV GPU packets; no original imagery."""
import importlib.util,json,pathlib,struct,sys
from fractions import Fraction
spec=importlib.util.spec_from_file_location('geometry',pathlib.Path(__file__).with_name('Compare-NativeSpriteGeometry.py'));g=importlib.util.module_from_spec(spec);spec.loader.exec_module(g);r=g.r;op=g.op
def prepare(directory):
 if directory.exists():raise SystemExit('Fresh packet fixture required')
 directory.mkdir(parents=True)
 width,height,sw,sh,edge,count=64,48,17,13,8,128
 rgba=bytes(channel for y in range(sh) for x in range(sw) for channel in ((x*37+y*13)%256,(x*11+y*43)%256,(x*29+y*17)%256,[0,64,128,255][(x+y)%4]))
 projection=[0]*16;ix=r.single_rational(Fraction(1,width));iy=r.single_rational(Fraction(1,height));projection[0]=op(ix,ix);projection[5]=op(iy,r.bits(-2.),True);projection[10]=projection[15]=r.bits(1.);projection[12]=op(ix^0x80000000,r.bits(-1.));projection[13]=op(iy,r.bits(1.))
 packed=bytearray(struct.pack('<8I',0x3333324d,count,width,height,sw,sh,edge,len(rgba))+rgba)
 for n in range(count):
  tile=n%6;tw=min(edge,sw-tile%3*edge);th=min(edge,sh-tile//3*edge);quads=1+n%4;blend=n%2;vertices=[]
  for q in range(quads):
   x=r.bits((n*7+q*11)%61-4+(n%4)*.25);y=r.bits((n*3+q*5)%47-3+(q%4)*.25)
   l,t=(-1 if n%5==0 else 0),(-1 if n%7==0 else 0);rr,b=tw+(n%3),th+(n%2)
   iw=r.single_rational(Fraction(1,tw));ih=r.single_rational(Fraction(1,th));uv=lambda value,inv:r.single_rational(Fraction(value)*r.rational(inv))
   u0,u1,v0,v1=uv(l,iw),uv(rr,iw),uv(t,ih),uv(b,ih)
   right=op(x,r.bits(rr-l));bottom=op(y,r.bits(b-t));argb=[0xffffffff,0x80ffffff,0xffa070d0,0x4030a0e0][n%4]
   for corner in range(4):
    z=r.bits([0.,.25,.75,1.25][(n+corner)%4] if n%8==0 else .25)
    vertices.extend([right if corner>=2 else x,bottom if corner&1 else y,z,argb,u1 if corner>=2 else u0,v1 if corner&1 else v0])
  vertices.extend([0]*(96-len(vertices)));packed.extend(struct.pack('<115I',tile,blend,quads,*projection,*vertices))
 (directory/'packets.bin').write_bytes(packed)
 (directory/'fixture.json').write_text(json.dumps(dict(status='PREPARED',cases=count,target=[width,height],source=[sw,sh],edge=edge,scope='Synthetic source alpha, clipping Z, partial-child UV and contiguous full XYZ batches; no original content/native-video/gameplay timing acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':prepare(pathlib.Path(sys.argv[1]))
