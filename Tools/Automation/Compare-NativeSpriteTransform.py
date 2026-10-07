"""Independent rational32 sums/refinement with native CPU reciprocal witnesses."""
import importlib.util,json,pathlib,random,struct,sys
spec=importlib.util.spec_from_file_location('math',pathlib.Path(__file__).with_name('Compare-NativeMatrixMath.py'));m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);r=m.rounding
op=m.operation
def prepare(directory):
 directory.mkdir(parents=True,exist_ok=True);rng=random.Random(229);rows=[]
 counts=[0,1,4,8,10,11,12,13,16,17,20]
 for pair in range(2048):
  raw=lambda:rng.getrandbits(23)|rng.randrange(112,137)<<23|rng.getrandbits(1)<<31
  matrix=[raw() for _ in range(16)]
  if pair%4==0:matrix[3]=matrix[7]=matrix[11]=0;matrix[15]=r.bits(1.)
  #Strong cancellation exposes scalar-versus-bulk grouping at threshold.
  if pair<11:
   matrix=[r.bits(v) for v in [1.,1.,1.,0.,0.,0.,0.,0.,16777216.,16777216.,16777216.,0.,-16777216.,-16777216.,-16777216.,1.]]
  vertices=[]
  for n in range(20):vertices.extend(([r.bits(1.)]*3 if pair<11 else [raw(),raw(),raw()])+[rng.getrandbits(32) for _ in range(3)])
  count=counts[pair%len(counts)]
  for threshold in [10,12]:rows.append((*matrix,*vertices,count,threshold))
 (directory/'input.bin').write_bytes(struct.pack('<I',len(rows))+b''.join(struct.pack('<138I',*row) for row in rows))
def compare(directory):
 data=(directory/'input.bin').read_bytes();native=(directory/'repeat-0.bin').read_bytes();assert native==(directory/'repeat-1.bin').read_bytes()
 count=struct.unpack_from('<I',data)[0];assert count==4096 and len(data)==4+552*count and len(native)==4+640*count
 oracle=bytearray(struct.pack('<I',count));profileDifferences=0;previous=None
 for case in range(count):
  row=struct.unpack_from('<138I',data,4+552*case);matrix=row[:16];source=row[16:136];points,threshold=row[136:];actual=struct.unpack_from('<160I',native,4+640*case);gold=list(source)+[0]*40
  bulk=points&~3 if points>threshold else 0
  for n in range(points):
   xyz=source[6*n:6*n+3];summed=[]
   for c in range(4):
    products=[op(xyz[i],matrix[4*i+c],True) for i in range(3)];first=op(products[0],products[1])
    total=op(op(first,products[2]),matrix[12+c]) if n<bulk else op(first,op(products[2],matrix[12+c]));summed.append(total)
   gold[120+n]=summed[3];estimate=actual[140+n];gold[140+n]=estimate
   #Reciprocal estimate remains CPU witness; all refinement arithmetic independent.
   product=op(op(estimate,summed[3],True),estimate,True);refined=op(op(estimate,estimate),product^0x80000000)
   for c in range(3):gold[6*n+c]=op(summed[c],refined,True)
  assert tuple(gold)==actual,f'Independent sprite array mismatch{case}'
  if case%2==0:previous=gold
  else:profileDifferences+=sum(a!=b for a,b in zip(previous,gold))
  oracle.extend(struct.pack('<160I',*gold))
 assert profileDifferences>0,'Fixture must expose required native threshold/profile differences'
 (directory/'oracle-vertices.bin').write_bytes(oracle)
 (directory/'oracle-report.json').write_text(json.dumps(dict(status='PASS',cases=count,wordChecks=160*count,thresholdProfileDifferences=profileDifferences,identicalRepeats=2,scope='Independent rational32 sums/reciprocal refinement/vertices with CPU RCPPS estimate witnesses, not mathematical CPU-independent reciprocal or native dispatch/batch/renderer/FPS acceptance'),indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':{'prepare':prepare,'compare':compare}[sys.argv[1]](pathlib.Path(sys.argv[2]))
