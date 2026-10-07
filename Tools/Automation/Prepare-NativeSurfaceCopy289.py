"""Independent paired integer interval oracle for native47E670; synthetic numeric data only."""
from pathlib import Path
import random, struct, json
p=Path('Tools/Artifacts/CombatC3Animated/NativeSurfaceCopy289Prepared');p.mkdir(parents=True,exist_ok=True)
r=random.Random(289);inputs=[];outputs=[];empty=0
def signed(x):return (x+2**31)%2**32-2**31
for n in range(4096):
    row=[r.randrange(-48,80) for _ in range(6)]
    if n%16==0:row[n//16%6]=[-2**31,2**31-1,-1,0,1][n//96%5]
    bounds=[]
    for side in range(2):
        x,y=r.randrange(-10,10),r.randrange(-10,10)
        bounds += [x,y,x+r.randrange(1,65),y+r.randrange(1,65)]
    inputs.append(row+bounds)
    x,y,w,h,dx,dy=row
    s=[x,y,signed(x+w),signed(y+h)];d=[dx,dy,signed(dx+w),signed(dy+h)]
    # Intersect each destination edge, shift corresponding source edge; then converse.
    for target,other,b in [(d,s,bounds[4:]),(s,d,bounds[:4])]:
        for edge in range(4):
            clipped=max(target[edge],b[edge]) if edge<2 else min(target[edge],b[edge])
            other[edge]=signed(other[edge]+clipped-target[edge]);target[edge]=clipped
    live=int(s[2]>s[0] and s[3]>s[1]);empty+=1-live
    outputs.append([live]+s+d)
(p/'input.bin').write_bytes(struct.pack('<I',len(inputs))+b''.join(struct.pack('<14i',*row) for row in inputs))
(p/'oracle.bin').write_bytes(struct.pack('<I',len(outputs))+b''.join(struct.pack('<9i',*row) for row in outputs))
(p/'metadata.json').write_text(json.dumps(dict(cases=4096,empty=empty,scope='Independent numeric clipping/actual dispatcher oracle; physical D3DX pixels and failure/log policy separate'))+'\n',encoding='utf-8')
print('Prepared4096 independent native copy rectangle cases.')
