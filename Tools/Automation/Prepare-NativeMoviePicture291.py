"""Independent bottom-up padded BGR24/native68230 sample oracle; synthetic pixels, never displayed."""
from pathlib import Path
import struct,json
p=Path('Tools/Artifacts/CombatC3Animated/NativeMoviePicture291Prepared');p.mkdir(parents=True,exist_ok=True)
inputs=[];outputs=[];pixels=0
for n in range(128):
    dw,dh=(304,304) if n%16==15 else (17,13)
    sw,sh=(368,368) if n%16==15 else [(17,13),(9,7),(23,19),(17,7)][n%4]
    bounds=[(0,0,dw,dh),(-3,-2,dw-2,dh-1),(2,1,dw-1,dh-1),(dw,dh,dw,dh)][n%4]
    if n==127:bounds=(0,0,dw,dh)
    normalized=bytearray(sw*sh*4);stride=(sw*3+3)&~3;bgr=bytearray(stride*sh)
    for y in range(sh):
        for x in range(sw):
            r,g,b=(x*17+y*73+n)&255,(x*47+y*13+n*3)&255,(x*37+y*11+n*7)&255
            at=(y*sw+x)*4;normalized[at:at+4]=bytes([r,g,b,(x+y+n)&255])
            at=(sh-y-1)*stride+x*3;bgr[at:at+3]=bytes([b,g,r])
    initial=bytearray((x*43+n*19)&255 for x in range(dw*dh*4));expected=bytearray(initial)
    l,t,r,b=bounds
    for y in range(max(0,t),max(max(0,t),min(sh,b))):
        for x in range(max(0,l),max(max(0,l),min(sw,r))):
            at=(sh-y-1)*stride+x*3;to=(y*dw+x)*4;expected[to:to+4]=bytes([bgr[at+2],bgr[at+1],bgr[at],255])
    inputs.append(struct.pack('<8i',dw,dh,sw,sh,*bounds)+normalized+initial);outputs.append(expected);pixels+=dw*dh
(p/'input.bin').write_bytes(struct.pack('<I',128)+b''.join(inputs));(p/'oracle.bin').write_bytes(struct.pack('<I',128)+b''.join(outputs))
(p/'metadata.json').write_text(json.dumps(dict(cases=128,pixels=pixels,scope='Native68230 known unmaskedRGB24/bottom-up stride/clip oracle including368-to304; no actual movie sequence/timing acceptance'))+'\n',encoding='utf-8')
print('Prepared128 independent native movie picture cases.')
