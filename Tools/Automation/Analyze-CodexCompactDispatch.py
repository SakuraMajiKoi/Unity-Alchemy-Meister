"""Infer managed compact dispatch from held pre-D5 observations; no native oracle claim."""
from pathlib import Path
import argparse,json,hashlib
p=argparse.ArgumentParser();p.add_argument('run',type=Path);p.add_argument('output',type=Path);p.add_argument('--model',choices=['scheduled-reentry','recorded-manager553'],required=True);args=p.parse_args()
r=Path.cwd();run=args.run.resolve();out=args.output.resolve()
assert run.is_relative_to(r) and out.is_relative_to(r) and not out.exists()
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def pin(p):return dict(path=p.relative_to(r).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest())
identity=read(run/'identity.json');report=read(run/'canonical-session533.json')
assert identity['status']==report['status']=='PASS'
path=run/'presentation-timeline.json';timeline=read(path)
assert len(timeline['inputs'])==1 and timeline['inputs'][0]['sha256']=='8687a3d9f18fa8f114e8b01fa010286f0c99cb012f22e3146d845c9c4e1d4404'
out.mkdir();groups=[];group=None
for v in timeline['timedPoints']:
    if v['opcode']==0xd3 and v['offset']==0x14030:group=[];groups.append(group)
    elif group is not None and v['opcode']==0xd5 and v['offset']==0x140ac:group.append(v)
def signed(x):return (x+2**31)%2**32-2**31
phases=[]
for points in groups:
    assert points
    origin=points[0]['virtualMs'];stamps={v['cursor']:v['timestamp'] for v in points if v['recordPresent']};decisions=[];unknown=[];waits=0
    for v in points:
        if not v['recordPresent'] or v['cursor']>=v['records']-1:continue
        elapsed=(v['virtualMs']-origin)&0xffffffff;delay=signed(v['timestamp']-elapsed)
        if delay>=(50 if args.model=='recorded-manager553' else 1):waits+=1;continue
        nextStamp=stamps.get(v['cursor']+1)
        if nextStamp is None:unknown.append(v);continue
        overdue=signed(nextStamp-elapsed)<0
        decisions.append(dict(cursor=v['cursor'],elapsed=elapsed,timestamp=v['timestamp'],nextTimestamp=nextStamp,positiveInCallSleep=max(delay,0) if args.model=='recorded-manager553' else 0,target=v['overdue'] if overdue else v['onTime'],overdue=overdue,nextSample=v['nextSample']))
    phases.append(dict(origin=origin,onTime=sum(not v['overdue'] for v in decisions),overdue=sum(v['overdue'] for v in decisions),waits=waits,unknown=unknown,decisions=decisions))
result=dict(status='MANAGED_SOURCE_INFERENCE_ONLY',model=args.model,inputs=[pin(path),pin(run/'identity.json'),pin(Path(__file__).resolve())],vmSource=next(v for v in identity['sources'] if v['path'].endswith('/Sys4Vm.cs')),phases=phases,scope='Held VM time, pre-D5 record/cursor and explicitly selected reviewed managed equation. FirstD5 is managed origin; next timestamps taken from same observed sequence. Not direct callback target instrumentation, independent native oracle, native timing, visual parity or mismatch causation. D5 completion bound models current managed behavior only; full native final-record contract remains partial.')
(out/'result.json').write_text(json.dumps(result,indent=2)+'\n');print([(x['onTime'],x['overdue'],x['waits'],len(x['unknown'])) for x in phases])
