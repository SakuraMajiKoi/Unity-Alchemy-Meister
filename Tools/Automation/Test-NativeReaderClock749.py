"""Prove pinned source-reader tick quantization; no live clock sampling or VM grant."""
from pathlib import Path
import hashlib,json
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save749/ReaderClockA';OUT.mkdir(exist_ok=False)
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/234a6adbb6c749f9b3f52ff192f3d711/exports/function-00431090.txt'
pin='a32e1e6952c712284d5afd7c3a16192b69f16ebe87ac46cce33724a01fc8a445';assert hashlib.sha256(p.read_bytes()).hexdigest()==pin
s=p.read_text(encoding='utf-8');sequence=['00431093  MOV EAX,dword ptr [ESI + 0x410]','00431099  MOV dword ptr [ESI + 0x40c],EAX','0043109f  CALL dword ptr [0x005743f0]','004310a7  MOV EAX,0x10624dd3','004310ac  MUL ECX','004310ae  SHR EDX,0x6','004310b1  MOV dword ptr [ESI + 0x408],EDX']
indices=[s.index(x) for x in sequence];assert indices==sorted(indices)
imports=json.loads((ROOT/'Tools/Artifacts/Save749/fixed-imports-A.json').read_text(encoding='utf-8'))['imports'];assert any(r['iat']=='005743f0' and r['symbol']=='timeGetTime' and r['dll']=='WINMM.dll' for r in imports)
maximum=0xffffffff;buckets=maximum//1000+1;checked=0
for q in range(buckets):
    low=q*1000;high=min(low+999,maximum)
    # NativeMUL's full unsigned64-bit product; EDX=high32,thenSHR6.
    if ((low*0x10624dd3)>>38)!=q or ((high*0x10624dd3)>>38)!=q:raise AssertionError('readerclockbucket'+str(q))
    checked+=2
# Both functions are monotone on each nonwrapping uint interval. Equal endpoint
# results establish equality at all interior uint values; wrapping restarts at0.
with (OUT/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS_SCOPED_QUANTIZATION',properties=3,buckets=buckets,endpointCases=checked,uintDomainValues=maximum+1,source=dict(path=p.relative_to(ROOT).as_posix(),sha256=pin),proof='For everyfloor(tick/1000)bucket,the unsignedmultiply/shift formula equals thatquotient at bothends. Monotonicity implies equality throughout eachbucket. No epoch/rebase/fade/timedmanagerclock or actual recorder/replay knownness inferred.',scope='Pinned instruction/store ordering+fixedimportidentity+entireuint quantization property only;no native executable/liveclock/VM integration/persistence/nativepreservation/gameplay acceptance.'),f,indent=2);f.write('\n')
print('PASS readerclock749:3properties/'+str(checked)+'bucket endpoints;source-reader owner/recording stillunbound')
