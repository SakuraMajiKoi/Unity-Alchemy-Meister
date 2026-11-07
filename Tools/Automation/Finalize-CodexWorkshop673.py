from pathlib import Path
import json,csv,hashlib,runpy
root=Path.cwd();ledger=json.loads(Path('Doc/FrameBudgetLedger.json').read_text(encoding='utf-8-sig'));observations=[];summaries=[]
for name in ('CodexWorkshop673PlayerB','CodexWorkshop673PlayerC'):
 base=Path('Tools/Artifacts/Frontend576')/name;p=base/'frame-journal.tsv';rows=list(csv.DictReader(p.read_text().splitlines(),delimiter='\t'));complete=[r for r in rows if r.get('user') is not None];slow=[]
 for frame,r in enumerate(complete,1):
  ms=max(float(r['intervalMs']),float(r['updateMs']))
  if ms>16.67:slow.append(dict(frame=frame,ms=ms,script=r['name'],offset=r['offset'],intervalMs=float(r['intervalMs']),updateMs=float(r['updateMs']),vmMs=float(r['vmMs']),presentMs=float(r['presentMs']),label=r['stopLabel']))
 detail=base/'slow-frames673-final.json';summary=dict(run=base.as_posix(),rows=len(complete),truncatedRows=len(rows)-len(complete),slowFrames=len(slow),above33=sum(x['ms']>=33 for x in slow),maximumMs=max([x['ms'] for x in slow],default=0),townSlowFrames=[x for x in slow if x['script']=='TOWN.BIN'])
 detail.write_text(json.dumps(dict(summary=summary,slowFrames=slow),indent=2));summaries.append(summary)
 observations.append(dict(run=detail.as_posix(),ms=summary['maximumMs'],note=json.dumps(summary)))
entry=dict(id='FB-038',title='Workshop673 Field Mode victory to town development fixture',status='open',match=dict(driver='canonical-field-development-workshop673'),where='Every measured over-target row (frame ordinal, script, offset, interval/update/VM/presentation timing) is retained in the linked slow-frames673-final.json files. B has a retained partial trailing row; C closes the journal before ready marker and has no truncated row. Includes startup/loading and diagnostic PNG capture; mixed measurement is not native gameplay acceptance.',likelyCause='Existing Field Mode per-record/readback/GC costs (FB-037) and diagnostic captures/input handoff are candidate sources. B town131.192ms interval followed synchronous capture; town Update11.613ms. No blanket causal attribution.',likelySolution='Keep diagnostic captures outside gameplay acceptance timing; profile and remove existing Field Mode allocation/readback/VM stalls while preserving complete publication and native timing. Verify a representative active route below33ms before performance acceptance.',failureIds=[],observations=observations)
ledger['entries'].append(entry);Path('Doc/FrameBudgetLedger.json').write_text(json.dumps(ledger,indent=2)+'\n',encoding='utf-8')
Path('Tools/Artifacts/Workshop673/performance-summary.json').write_text(json.dumps(summaries,indent=2));print(json.dumps(summaries))
# Pin the tested build, fixture bytes and outcome for the separate user launcher.
paths=[Path('Tools/Artifacts/Frontend576/CodexWorkshop673C/execution.json'),Path('Tools/Artifacts/Frontend576/CodexWorkshop673PlayerC/execution.json')]+[p for p in Path('Tools/Artifacts/DebugField669/CodexWorkshop673').rglob('*') if p.is_file()]
Path('Tools/Artifacts/Workshop673/user-launch-pins.json').write_text(json.dumps([dict(path=p.as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()) for p in paths],indent=2))
Path('Play Workshop Mode Development.cmd').write_bytes(b'@echo off\r\npushd "%~dp0"\r\n"C:\\Python314\\python.exe" -I -S -B "Tools\\Automation\\Launch-CodexWorkshop673.py"\r\npopd\r\n')
# Retained command errors, neither retried unchanged.
p=Path('Tools/Artifacts/Workshop673/Audit/exchange-command-errors.txt');p.write_text('exchange.py scan rejected unsupported --output; corrected by shell redirection. A guessed alias filename did not exist (alias record IDs are independent); used canonical scanner request IDs instead. No publications were modified.',encoding='utf-8')
