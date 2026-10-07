"""Independent normalized cache oracle. Numeric packet IDs only; no glyph/text exposure."""
from pathlib import Path
import json,random,struct,sys
out=Path(sys.argv[1]);out.mkdir(parents=True,exist_ok=True);rng=random.Random(283)
def raw_key(height,weight,family,word):
    f=((((family&0xffc0)|0xc040)*2)|(family&0x7f))&65535
    return bytes([(-height)&255,(weight+1)&255])+struct.pack('<HH',f,word)+b'\0'
def hashed(key):
    value=0
    for byte in key:value=(value*33+(byte if byte<128 else byte-256))&0xffffffff
    return value
class Cache:
    def reset(self):self.keys=[b'']*4097;self.values=[0]*4097;self.packets=[0]*2048;self.next=0;self.count=0
    def __init__(self):self.reset();self.hidden=0;self.growth=0
    def find(self,key):
        at=hashed(key)%len(self.keys)
        while self.keys[at]:
            if self.keys[at]==key:return at
            at=(at+1)%len(self.keys)
        return -1
    def miss(self,key,packet):
        if key in self.keys and key:self.hidden+=1
        previous=self.packets[self.next//2]
        if previous:
            for n,k in enumerate(self.keys):
                if k and self.values[n]==self.next:self.keys[n]=b'';break
        self.packets[self.next//2]=packet;at=self.find(key)
        inserted=at<0
        if inserted:
            at=hashed(key)%len(self.keys)
            while self.keys[at]:at=(at+1)%len(self.keys)
            self.count+=1
        self.keys[at]=key;self.values[at]=self.next
        if inserted and self.count>len(self.keys)*75//100:
            old=list(zip(self.keys,self.values));self.keys=[b'']*(len(self.keys)+4097);self.values=[0]*len(self.keys)
            for k,v in old:
                if not k:continue
                at=hashed(k)%len(self.keys)
                while self.keys[at]:at=(at+1)%len(self.keys)
                self.keys[at]=k;self.values[at]=v
            self.growth+=1
        self.next=(self.next+2)%4096
        return previous
collisions={};pair=None
for word in range(1,65536):
    bucket=hashed(raw_key(-24,0,2,word).split(b'\0',1)[0])%4097
    if bucket in collisions:pair=(collisions[bucket],word);break
    collisions[bucket]=word
cases=[(0,-24,0,2,pair[0]),(0,-24,0,2,pair[1])]
word=1000
for n in range(2047):
    while word&255==0:word+=1
    cases.append((0,-25,700,4,word));word+=1
cases.append(cases[1])
while len(cases)<8192:
    n=len(cases)
    if n==7800:cases.append((1,0,0,0,0));continue
    if n%37==0:cases.append(cases[-1]);continue
    height=-256 if n%97==0 else -rng.randint(1,4096)
    weight=-1 if n%89==0 else [0,700][n%2]
    cases.append((0,height,weight,2+2*(n%2046),1+n%65535))
cache=Cache();records=[];hits=0;misses=0
for n,(reset,height,weight,family,word) in enumerate(cases):
    raw=bytes(7) if reset else raw_key(height,weight,family,word);key=raw.split(b'\0',1)[0]
    if reset:cache.reset();fields=(-1,-1,0,0,cache.next,cache.count,len(cache.keys))
    else:
        index=cache.find(key);hit=index>=0
        if hit:slot=cache.values[index];packet=cache.packets[slot//2];old=0;hits+=1
        else:slot=cache.next;packet=n+1;old=cache.miss(key,packet);misses+=1
        fields=(int(hit),slot,packet,old,cache.next,cache.count,len(cache.keys))
    records.append(raw+bytes([len(key)])+struct.pack('<I7i',hashed(key),*fields))
tail=b''.join(k+bytes(8-len(k))+struct.pack('<2i',len(k),v if k else -1) for k,v in zip(cache.keys,cache.values))+struct.pack('<2048i',*cache.packets)
assert cache.hidden>0 and cache.growth>=2
(out/'input.bin').write_bytes(struct.pack('<I',8192)+b''.join(struct.pack('<5i',*c) for c in cases))
(out/'independent.bin').write_bytes(struct.pack('<I',8192)+b''.join(records)+tail)
(out/'metadata.json').write_text(json.dumps(dict(cases=8192,hits=hits,misses=misses,hiddenByEraseHoles=cache.hidden,growths=cache.growth,scope='Native direct decorated key/hash/positive prepared packet residency, C-string collisions/holes/count/growth/ring/reset; no GDI/failure/physical pointers'))+'\n',encoding='utf-8')
print('Prepared8192 independent native cache operations.')
