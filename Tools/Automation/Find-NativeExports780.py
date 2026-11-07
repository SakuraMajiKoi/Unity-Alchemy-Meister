"""Current full-job/interior plus historical pinned-listing admission lookup780."""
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
        text=q.read_text(encoding='utf-8-sig').split('\nDECOMPILATION',1)[0]
        for a in addresses:
            if pin['address']==a or re.search('^'+a+r'  ',text,re.M):result['addresses'][a].append(pin)
    return result
if __name__=='__main__':print(json.dumps(find(sys.argv[1:])))
