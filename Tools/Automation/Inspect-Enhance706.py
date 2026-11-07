"""Read retained numeric-only source evidence; never decode script strings."""
from pathlib import Path
import json,sys
p=Path('Tools/Artifacts/Enhance705/SourceC')/(sys.argv[1]+'.BIN.numeric.json')
d=json.loads(p.read_text());lo=int(sys.argv[2],16);hi=int(sys.argv[3],16)
def arg(a):
 t=a['type'];v=a['value']
 return ('#' if t==0 else {3:'G',9:'L',12:'P'}.get(t,str(t)+':'))+format(v,'X') if isinstance(v,int) else '[redacted]'
for i in d['instructions']:
 if lo<=i['at']<=hi:print(f"{i['at']:04X} {i['op']:03X} "+' '.join(map(arg,i['args'])))
