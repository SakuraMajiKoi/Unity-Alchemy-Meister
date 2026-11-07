"""Fixed CRT API metadata only; no arbitrary text or live state."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save755';image=ROOT/'Original Translated Game/age.exe'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(image)=='977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4'
reader=ROOT/'Tools/Automation/Inspect-NativeLoad741.py';Pe=runpy.run_path(str(reader))['Pe'];pe=Pe(image.read_bytes());imports={x['iat']:x for x in pe.imports()}
requested=('00574094','005741a4','005741d4','005740bc','00574270','005741b0','005741ac','005741b4','005741a8','005741c0','005740c8','005741d8')
assert all(x in imports for x in requested)
names=[];allowed={b'FlsAlloc',b'FlsGetValue',b'FlsSetValue',b'FlsFree'}
for address in (0x59eddc,0x59edd0,0x59edc4,0x59edbc):
    # These four fixed addresses are GetProcAddress operands in completed755B.
    raw=pe.va_bytes(address,32).split(b'\0',1)[0]
    if raw not in allowed:raise ValueError('Unadmitted CRT system symbol;never emit unknown bytes')
    names.append(dict(address=f'{address:08x}',symbol=raw.decode('ascii')))
result=dict(status='PASS_FIXED_SYSTEM_METADATA',imageSha256=sha(image),imports=[imports[x] for x in requested],fixedSystemNames=names,scope='Only fixedWindowsAPIimports andfourknownFLSsymbolnames from755BGetProcAddressoperands;unknownbytesrefusewithoutprinting. No game/scene text,liveTLS or functionpointervalue inferred.',sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in (reader,Path(__file__))])
with (OUT/'fixed-thread-metadata-A.json').open('x',encoding='utf-8') as f:json.dump(result,f,indent=2);f.write('\n')
print(json.dumps(dict(status=result['status'],imports=[dict(iat=x['iat'],symbol=x['symbol']) for x in result['imports']],systemNames=names)))
