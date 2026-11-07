"""Read-only numeric window reuse assessment; never equate a window to full function proof."""
from pathlib import Path
import hashlib,json,collections
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save766';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
inventory=json.loads((OUT/'all-accepted-native-reuse-C.json').read_text());targets=set(inventory['requestedMissing']);hits={};jobs=[];unassessed=[]
for meta in inventory['unassessedAcceptanceSchemas']:
    if 'acceptanceKeys' not in meta:continue
    p=ROOT/meta['path'];assert sha(p)==meta['sha256'];result=json.loads(p.read_text());q=p.parent/'exports/acceptance.json'
    if not q.is_file() or q.is_symlink() or q.stat().st_size>1024*1024:unassessed.append(dict(path=meta['path'],reason='unadmitted_export_path_or_size'));continue
    assert sha(q)==result['export_sha256'];d=json.loads(q.read_text())
    if not isinstance(d.get('windows'),list):unassessed.append(dict(path=meta['path'],reason='no_windows_schema',exportKeys=sorted(d)));continue
    windows=[]
    for w in d['windows']:
        if not isinstance(w.get('instructions'),list) or not isinstance(w.get('start'),int):unassessed.append(dict(path=meta['path'],reason='unadmitted_window_schema'));continue
        addresses={f"{row['address']:08x}" for row in w['instructions']};found=sorted(targets.intersection(addresses|{f"{w['start']:08x}"}))
        summary=dict(start=f"{w['start']:08x}",instructions=len(w['instructions']),unresolvedCount=len(w.get('unresolved_edges_or_decode',[])),matched=found)
        windows.append(summary)
        for target in found:hits.setdefault(target,[]).append(dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q),sourceJob=meta['path'],start=summary['start'],instructions=summary['instructions'],unresolvedCount=summary['unresolvedCount'],entryMatch=target==summary['start']))
    jobs.append(dict(path=meta['path'],sha256=meta['sha256'],export=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q)),windows=windows))
d=dict(status='SCOPED_EXISTING_NUMERIC_WINDOW_REUSE',jobs=jobs,hits=hits,unassessed=unassessed,scope='Pinned completed native numeric windows in existing trusted evidence. A matched address is not complete function/semantic/ABI/alias/unwind evidence; unresolved/budget/frontier/source restrictions retained. No native process, decoded asset/string, new metadata admission or graph-count promotion.')
with (OUT/'native-window-reuse-A.json').open('x',encoding='utf-8') as f:json.dump(d,f,indent=2)
print(json.dumps(dict(status=d['status'],jobs=len(jobs),windows=sum(len(j['windows']) for j in jobs),matchedMissing=len(hits),addresses=sorted(hits),unassessed=len(unassessed))))
