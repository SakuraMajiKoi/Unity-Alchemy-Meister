"""Source-derived budget estimate only, not gameplay/native acceptance."""
from pathlib import Path
import json,heapq,collections
r=Path.cwd();grid={}
for w in json.loads((r/'Doc/Game Systems/Tables/coinit-02/case-writes.json').read_text())['101']:
 grid.update({int(w['destination'],16)+n:v for n,v in enumerate(w['values'])})
nodes=[grid.get(0x3a092a+(y*2+2)*33+x*2+2,0) for y in range(15) for x in range(15)]
def neighbors(n):
 x,y=n%15,n//15
 for dx,dy in [(-1,0),(1,0),(0,-1),(0,1)]:
  nx,ny=x+dx,y+dy
  if 0<=nx<15 and 0<=ny<15 and nodes[ny*15+nx] and grid.get(0x3a092a+(y*2+2+dy)*33+x*2+2+dx):yield ny*15+nx
data=json.loads((r/'Tools/Artifacts/Enhance705/SourceC/AFINIT.BIN.numeric.json').read_text())
prices={i['args'][0]['value']-0x3a0fb9:i['args'][1]['value'] for i in data['instructions'] if i['op']==85 and len(i['args'])==2 and i['args'][0]['type']==3 and i['args'][1]['type']==0 and 0x3a0fb9<=i['args'][0]['value']<0x3a0fd7}
start=nodes.index(100);unlocked={start};origin=start;spent=0;gem=False;steps=[]
while True:
 costs={origin:0};q=[(0,origin)]
 while q:
  cost,n=heapq.heappop(q)
  if cost!=costs[n] or n not in unlocked:continue
  for v in neighbors(n):
   fee=prices[nodes[v]-100] if nodes[v]>100 else 0
   candidate=cost+len(unlocked)*100+(fee//10 if v in unlocked else fee)
   if candidate<costs.get(v,10**12):costs[v]=candidate;heapq.heappush(q,(candidate,v))
 distance={n:0 for n,c in enumerate(nodes) if c==126 and n not in unlocked};q=collections.deque(distance)
 while q:
  n=q.popleft()
  for v in neighbors(n):
   if v not in distance:distance[v]=distance[n]+1;q.append(v)
 choices=[n for n in costs if nodes[n]>100 and n not in unlocked]
 if not choices:break
 n=min(choices,key=lambda n:(distance.get(n,10000) if not gem else 0,costs[n],n));spent+=costs[n];unlocked.add(n);unlocked.update(v for v in neighbors(n) if nodes[v]<0);origin=n
 if nodes[n]==126:gem=True
 steps.append(dict(node=n,price=costs[n],total=spent,unlocked=len(unlocked)))
out=dict(scope='Source-derived single-cloth101 fixture-order budget estimate, no material/animation/native validation',purchases=len(steps),total=spent,available=96970,steps=steps)
(r/'Tools/Artifacts/Enhance706/budget-estimate.json').write_text(json.dumps(out,indent=2));print({k:out[k] for k in ('purchases','total','available')})
