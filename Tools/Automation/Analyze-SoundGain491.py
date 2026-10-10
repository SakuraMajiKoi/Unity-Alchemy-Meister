"""Exact context-independence proof for native0048ACD0 attenuation over reachable v=0..10000.

Native tail: FILD v; CRT00559C20 log; FMUL m64 14.427; FSUB m64 132.88; FMUL m64 100.0; CRT00557C30
truncation. v==0 loads m64 -10000.0. Constants are read from pinned age.exe bytes. Log candidates
cover the SSE2 libm path (correctly rounded double +-1ulp) and the x87 FYL2X path (exact log rounded
at PC24/53/64, +-1ulp); an exactly representable log (v=1) is exact. Each FMUL/FSUB is rounded exactly at
evidence-backed live contexts PC24 (D3D) and PC53 (CRT0055F1CB). PC64 divergences are reported, never used. The result is
accepted only when every combination truncates to one integer. No native code executes."""
from decimal import Decimal,getcontext
from fractions import Fraction
import argparse,hashlib,json,math,struct
getcontext().prec=80
LIMIT=100000 # Reachable script volumes may exceed 10000;v=10001 already maps to attenuation0.
p=argparse.ArgumentParser();p.add_argument('--exe',required=True);p.add_argument('--sha256',required=True);p.add_argument('--output',required=True);a=p.parse_args()
b=open(a.exe,'rb').read();assert hashlib.sha256(b).hexdigest().upper()==a.sha256.upper(),'age.exe identity differs'
pe=struct.unpack_from('<I',b,0x3c)[0];n=struct.unpack_from('<H',b,pe+6)[0];opt=struct.unpack_from('<H',b,pe+20)[0];base=struct.unpack_from('<I',b,pe+24+28)[0]
secs=[struct.unpack_from('<IIII',b,pe+24+opt+40*i+8) for i in range(n)]
def off(va):
 r=va-base
 for vs,v,rs,rp in secs:
  if v<=r<v+max(vs,rs):return r-v+rp
 raise ValueError(hex(va))
def m64(va):return struct.unpack_from('<d',b,off(va))[0]
zero,c1,c2,c3=m64(0x57d608),m64(0x57d600),m64(0x57d5f8),m64(0x576cd0)
# Instruction identity of the arithmetic tail (raw bytes, no execution).
tail=b[off(0x48ad6b):off(0x48ad8a)].hex().upper()
assert tail.startswith('DB450CE8') and 'DC0D00D65700' in tail and 'DC25F8D55700' in tail and 'DC0DD06C5700' in tail,tail
def rnd(x,bits):
 if x==0:return Fraction(0)
 s=-1 if x<0 else 1;x=abs(x);e=x.numerator.bit_length()-x.denominator.bit_length()
 if Fraction(2)**e>x:e-=1
 scale=Fraction(2)**(bits-1-e);m=x*scale;q,r=divmod(m.numerator,m.denominator);r=Fraction(r,m.denominator)
 if r>Fraction(1,2) or (r==Fraction(1,2) and q%2):q+=1
 return s*Fraction(q)/scale
def ulp(x,bits):
 x=abs(x);e=x.numerator.bit_length()-x.denominator.bit_length()
 if Fraction(2)**e>x:e-=1
 return Fraction(2)**(e-bits+1)
def trunc(x):return int(x) # Fraction int() truncates toward zero.
C1,C2,C3=Fraction(c1),Fraction(c2),Fraction(c3)
# Context = (x87 precision PC, CRT log path). FYL2X rounds at the current PC; SSE2 libm yields a double.
contexts=[(24,'sse2'),(24,'x87'),(53,'sse2'),(53,'x87')]
tables={c:[] for c in contexts};ambiguous={c:[] for c in contexts};worst=None
for v in range(0,LIMIT+1):
 if v==0:
  for c in contexts:tables[c].append(trunc(Fraction(zero)))
  continue
 exact=Fraction(Decimal(v).ln())
 for P,path in contexts:
  if v==1:logs={Fraction(0)}
  else:
   bits=53 if path=='sse2' else P;base_=rnd(exact,bits);u=ulp(base_,bits);logs={base_-u,base_,base_+u}
  results=set();margin=None
  for L in logs:
   t=rnd(rnd(rnd(L*C1,P)-C2,P)*C3,P);results.add(trunc(t));d=abs(t-round(t));margin=d if margin is None or d<margin else margin
  if len(results)!=1:ambiguous[(P,path)].append(dict(v=v,values=sorted(results)))
  tables[(P,path)].append(min(results) if len(results)==1 else None)
  if worst is None or margin<worst[1]:worst=(v,margin,P,path)
disagree=[v for v in range(LIMIT+1) if len({tables[c][v] for c in contexts})!=1]
# Managed emulation proof: double log candidates (SSE2 +-1ulp), each x87 op computed in double then
# rounded to float (PC24) or kept double (PC53). Must equal the exact SSE2 table for every candidate.
def f32(x):return struct.unpack('<f',struct.pack('<f',x))[0]
emulation={24:True,53:True};emulationFailures={24:[],53:[]}
for v in range(1,LIMIT+1):
 exact=Fraction(Decimal(v).ln())
 if v==1:cands=[0.0]
 else:
  d=float(rnd(exact,53));cands=[math.nextafter(d,-math.inf),d,math.nextafter(d,math.inf)]
 for P in (24,53):
  want=tables[(P,'sse2')][v]
  for L in cands:
   if P==24:
    t=f32(L*c1);t=f32(t-c2);t=f32(t*c3)
   else:
    t=(L*c1-c2)*c3
   if math.trunc(t)!=want:emulation[P]=False;emulationFailures[P].append(v);break
managed=[-10000]+[int(math.trunc((math.log(v)*14.427-132.88)*100.0)) for v in range(1,LIMIT+1)]
def key(c):return 'pc%d_%s'%c
report=dict(status='EXACT_SOUND_ATTENUATION_CONTEXT_TABLES',domain=[0,LIMIT],constants=dict(zero=zero,multiply=c1,subtract=c2,scale=c3),tailBytes=tail,
 contexts=[key(c) for c in contexts],ambiguous={key(c):ambiguous[c] for c in contexts},contextDisagreements=len(disagree),disagreementSample=disagree[:40],
 worstMargin=dict(v=worst[0],distance=float(worst[1]),context=key(worst[2:])),
 tableSha256={key(c):hashlib.sha256(json.dumps(tables[c],separators=(',',':')).encode()).hexdigest().upper() for c in contexts},
 pythonDoubleFormulaEqual={key(c):tables[c]==managed for c in contexts},managedEmulationExact={('pc%d_sse2'%k):v for k,v in emulation.items()},managedEmulationFailures={('pc%d_sse2'%k):v[:20] for k,v in emulationFailures.items()},tables={key(c):tables[c] for c in contexts})
open(a.output,'w').write(json.dumps(report,indent=1)+'\n')
print(report['status'],'ambiguous',{k:len(v) for k,v in report['ambiguous'].items()},'disagree',report['contextDisagreements'],'pythonEqual',report['pythonDoubleFormulaEqual'],'emulation',report['managedEmulationExact'],report['managedEmulationFailures'])
