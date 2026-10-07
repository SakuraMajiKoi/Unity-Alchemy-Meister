"""Independent unsigned32/signed rectangle oracle for79170 color and finite atlas."""
import json,pathlib,random,struct,sys
def u(x):return x&0xffffffff
def s(x):return x if x<0x80000000 else x-0x100000000
def div(x,y):return abs(x)//abs(y)*(-1 if (x<0)!=(y<0) else 1)
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(224);rows=[]
 for n in range(2048):
  w=[rng.getrandbits(32) for _ in range(185)]
  for at in [0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290]:w[at//4:at//4+16]=[0x3f800000 if p%5==0 else 0 for p in range(16)]
  w[0]=[1,3,7,0x10003][n%4];w[0x34//4]=rng.choice([0,1,100,0xfffffff0])
  for at in [0x3c,0x50,0x40,0x54,0x44,0x58]:w[at//4]=0
  w[2:6]=[u(v) for v in rng.choice([(-3,4,13,28),(0,0,32,64),(-2147483648,2147483647,2147483647,-2147483648)])]
  w[0x38//4]=u(rng.choice([-10,0,40,60000]));w[0x4c//4]=u(rng.choice([-1,0,1,100,1000,0x7fffffff]))
  w[0x48//4]=u(rng.choice([-10,0,40,60000]));w[0x5c//4]=u(rng.choice([-1,0,1,300,1000,0x7fffffff]))
  w[0x234//4]=rng.randrange(4);w[0x238//4]=rng.choice([1,2,28,1000,16777216,0x7fffffff]);w[0x23c//4]=rng.choice([1,7,13,1000])
  w[0x2d0//4]=rng.choice([0,1,0x80000000,0x80000001])
  clock=rng.choice([0,1,100,140,141,277,1000,2000,0xfffffff0,0xffffffff]);rows.append((*w,clock,rng.randrange(2)))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<187I',*row) for row in rows))
def expected(row):
 w=list(row[:185]);clock,force=row[185:];rect=w[2:6];color=w[0x60//4];dirty=pending=0
 def offset(frame):
  columns=s(w[0x23c//4]);dx=u(s(u(w[4]-w[2]))*(frame-div(frame,columns)*columns));dy=u(s(u(w[5]-w[3]))*div(frame,columns))
  rect[0]=u(rect[0]+dx);rect[2]=u(rect[2]+dx);rect[1]=u(rect[1]+dy);rect[3]=u(rect[3]+dy)
 if w[0]&2:
  if w[0x34//4]==0:w[0x34//4]=clock
  force=force==1 and w[0x2d0//4]&1==0;finite=False
  for kind,delayAt,durationAt in [('color',0x38,0x4c),('atlas',0x48,0x5c)]:
   duration=w[durationAt//4]
   if s(duration)<=0:continue
   delayed=u(w[0x34//4]+w[delayAt//4]);end=u(delayed+duration)
   if clock<end and not force:
    finite=True
    if clock>delayed:
     if kind=='color':
      elapsed=u(clock-delayed);remaining=u(end-clock)
      color=sum(((u(((w[0x60//4]>>shift)&255)*remaining+((w[0x64//4]>>shift)&255)*elapsed)//duration)&255)<<shift for shift in range(0,32,8))
     else:offset(s(u(u(clock-delayed)*w[0x238//4])//duration))
    elif kind=='atlas' and not w[0x234//4]&2:rect[2:]=rect[:2]
   else:
    w[delayAt//4]=w[durationAt//4]=0
    if kind=='color':w[0x60//4]=w[0x64//4];w[0x64//4]=0xffffffff;color=w[0x60//4]
    else:
     if w[0x234//4]&1:offset(s(u(w[0x238//4]-1)))
     else:rect[2:]=rect[:2]
     w[2:6]=rect
  if not finite:w[0]&=~2;w[0x2d0//4]&=~1;w[0x34//4]=0
  dirty=1;pending=int(finite and not w[0x2d0//4]&1)
 return w+[color]+rect+[dirty,pending]
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert len(data)==4+748*count and len(native)==4+768*count
 oracle=bytearray(struct.pack('<I',count))
 for n in range(count):
  row=struct.unpack_from('<187I',data,4+748*n);gold=expected(row);actual=struct.unpack_from('<192I',native,4+768*n)
  assert tuple(gold)==actual,f'Independent finite local output mismatch{n}'
  oracle.extend(struct.pack('<192I',*gold))
 (directory/'oracle-records.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=count*192,identicalRepeats=2,scope='Copied finite color/atlas raw words/local outputs/native clock and pending branches; no raster/VM/production/native-video/FPS proof'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
