"""Generate versioned graph/lookup tools; preserve predecessor tool bytes."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
old=(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py').read_text()
source=old.split('\ndef main():',1)[0]
mark="    pe_module = runpy.run_path(str(ROOT/'Tools/Automation/Inspect-NativeLoad741.py'))"
extra='''    historical_manifests=set()
    for pin in a.get('historicalSourceListings',[]):
        q=ROOT/pin['path'];mp=ROOT/pin['manifest']['path']
        assert q.resolve().is_relative_to(ROOT) and q.parent==mp.parent and sha(q)==pin['sha256']
        assert sha(mp)==pin['manifest']['sha256']
        metadata=read(mp)
        assert metadata['status']=='PASS_STATIC_EXPORT' and metadata['originalSha256'].lower()==a['nativeImageSha256']
        assert any(Path(f.get('path',''))==q and f.get('sha256','').lower()==pin['sha256'] for f in metadata['files'])
        text=q.read_text(encoding='utf-8-sig').split('\\nDECOMPILATION',1)[0]
        rows=parse(text);assert len(rows)==pin['instructions'] and rows[0][0]==pin['address']
        key=pin['path'];listings[key]=pin,rows,coverage(text);entries[pin['address']].append(key)
        for at,_,_ in rows:contains[at].append(key)
        historical_manifests.add(pin['manifest']['path'])
'''
assert mark in source;source=source.replace(mark,extra+mark)
source=source.replace("acceptedJobs=len(a['sourceJobs']), indexedExports=len(listings),","acceptedJobs=len(a['sourceJobs']), indexedExports=len(listings), historicalManifests=len(historical_manifests), historicalListings=len(a.get('historicalSourceListings',[])),")
source+='''\nif __name__=='__main__':
    graph=read(ROOT/'Doc/SaveLoadRestorationGraph.json')
    historical=read(ROOT/'Tools/Artifacts/Save780/historical-native-index-B.json')
    assert graph['nativeImageSha256']==historical['nativeImageSha256']
    graph['historicalSourceListings']=historical['listings']
    result=build(graph)
    create(ROOT/'Tools/Artifacts/Save780/restoration-graph-AA.json',result)
    print(json.dumps(dict(status='PINNED_GRAPH_WITH_HISTORICAL780',stats=result['indexStats'])))
'''
with (ROOT/'Tools/Automation/Audit-SaveLoadDomains780.py').open('x',encoding='utf-8') as f:f.write(source)
lookup='''"""Current full-job/interior plus historical pinned-listing admission lookup780."""
from pathlib import Path
import json,hashlib,re,runpy,sys
ROOT=Path(__file__).resolve().parents[2]
def find(addresses,graph_path=None):
    result=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports765.py'))['find'](addresses,graph_path)
    path=ROOT/'Doc/SaveLoadRestorationGraph.json' if graph_path is None else Path(graph_path).resolve()
    graph=json.loads(path.read_text());pins=graph.get('historicalSourceListings',[])
    if not pins:
        raise ValueError('Historical780registry required;do not infer absence from old765lookup alone')
    sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
    result['historicalListings']=len(pins)
    for pin in pins:
        q=ROOT/pin['path'];mp=ROOT/pin['manifest']['path']
        assert q.resolve().is_relative_to(ROOT) and q.parent==mp.parent and sha(q)==pin['sha256'] and sha(mp)==pin['manifest']['sha256']
        text=q.read_text(encoding='utf-8-sig').split('\\nDECOMPILATION',1)[0]
        for a in addresses:
            if pin['address']==a or re.search('^'+a+r'  ',text,re.M):result['addresses'][a].append(pin)
    return result
if __name__=='__main__':print(json.dumps(find(sys.argv[1:])))
'''
with (ROOT/'Tools/Automation/Find-NativeExports780.py').open('x',encoding='utf-8') as f:f.write(lookup)
print('PREPARED780versionedgraph/lookup;760/765unchanged')
