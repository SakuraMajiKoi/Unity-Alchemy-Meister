"""Read-only accepted-entry/interior lookup; never infer absence from graph reachability."""
from pathlib import Path
import hashlib,json,re,sys
ROOT=Path(__file__).resolve().parents[2]
def find(addresses,graph_path=None):
    if not 1<=len(addresses)<=8 or any(not re.fullmatch('[0-9a-f]{8}',a) for a in addresses):raise ValueError('One to eight exact numeric addresses required')
    graph_file=ROOT/'Doc/SaveLoadRestorationGraph.json' if graph_path is None else Path(graph_path).resolve()
    if not graph_file.is_relative_to(ROOT):raise ValueError('Graph must stay in workspace')
    graph=json.loads(graph_file.read_text());found={a:[] for a in addresses}
    sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
    for pin in graph['sourceJobs']:
        p=ROOT/pin['path'];assert sha(p)==pin['sha256'];d=json.loads(p.read_text())
        assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['protected_input_sha256_after']==graph['nativeImageSha256']
        for f in d['acceptance']['functions']:
            q=p.parent/'exports'/('function-'+f['address']+'.txt')
            if not q.is_file():continue
            assert sha(q)==f['disassembly_sha256'];assert q.stat().st_size<=1024*1024
            text=q.read_text().split('\nDECOMPILATION',1)[0]
            for a in addresses:
                if f['address']==a or re.search('^'+a+r'  ',text,re.M):found[a].append(dict(entry=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=f['disassembly_sha256'],instructions=f['instructions']))
    return dict(acceptedJobs=len(graph['sourceJobs']),graphVersion=graph.get('document_version'),addresses=found)
if __name__=='__main__':print(json.dumps(find(sys.argv[1:])))
