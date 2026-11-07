"""Bounded listed CALL references across both admitted native evidence classes."""
from pathlib import Path
import json,hashlib,runpy,re,sys
ROOT=Path(__file__).resolve().parents[2]
def find(targets):
    if not 1<=len(targets)<=8 or any(not re.fullmatch('[0-9a-f]{8}',x) for x in targets):raise ValueError('1..8 fixed native addresses required')
    read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
    g=read(ROOT/'Doc/SaveLoadRestorationGraph.json');parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];pins={}
    for job in g['sourceJobs']:
        p=ROOT/job['path'];assert sha(p)==job['sha256'];d=read(p)
        assert d['status']=='PASS' and d['protected_input_sha256_after']==g['nativeImageSha256']
        for f in d['acceptance']['functions']:
            q=p.parent/'exports'/('function-'+f['address']+'.txt')
            if q.is_file():pins[q.relative_to(ROOT).as_posix()]=dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=f['disassembly_sha256'])
    pins.update((pin['path'],pin) for pin in g['historicalSourceListings'])
    found={t:[] for t in targets}
    for pin in pins.values():
        p=ROOT/pin['path'];assert p.resolve().is_relative_to(ROOT) and sha(p)==pin['sha256'];rows=parse(p.read_text(encoding='utf-8-sig').split('\nDECOMPILATION',1)[0])
        for i,(at,op,arg) in enumerate(rows):
            if op=='CALL' and arg.startswith('0x') and arg[2:].zfill(8) in found:
                found[arg[2:].zfill(8)].append(dict(function=pin['address'],at=at,source=pin,preceding=[dict(at=a,op=o,operand=v) for a,o,v in rows[max(0,i-7):i]],following=[dict(at=a,op=o,operand=v) for a,o,v in rows[i+1:i+4]]))
    return dict(status='BOUNDED_LISTED_CALLER_LOOKUP782',indexedListings=len(pins),targets=found,scope='ListedCALLopcodesonly,notallprogramcallers/dynamicreachability/indirectcalls/datareferences/supplementalwindowsorsemanticacceptance. Missingmatchesnotproofofnocallers.')
if __name__=='__main__':print(json.dumps(find(sys.argv[1:])))
