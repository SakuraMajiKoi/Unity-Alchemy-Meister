"""Correct763 claim using larger already-indexed export; never rewrite sealed evidence."""
from pathlib import Path
import hashlib,json,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save764';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/21f3aded05414d1fb75bcd15b5daf364/exports/function-00630000.txt';d=json.loads((p.parent.parent/'result.json').read_text());f=next(f for f in d['acceptance']['functions'] if f['address']=='00630000')
assert d['status']=='PASS' and f['instructions']==102 and sha(p)==f['disassembly_sha256']
g=json.loads((ROOT/'Doc/SaveLoadRestorationGraph.json').read_text());n=next(n for n in g['nodes'] if n['address']=='00630000');assert n['source']['path']==p.relative_to(ROOT).as_posix() and n['listed']==102
q=ROOT/'Doc/NativeLoadResources763.md';dest=OUT/'Before/Doc/NativeLoadResources763.md';shutil.copyfile(q,dest)
raw='763overstated44EC27asmissingnativeexport/frontier by checking only new34instructionbody andpreviousreachable-node set,notfullaccepted-exportindex. Existingaccepted21f3...630000export102instructions includes44EC27..44ED26;GraphIalreadyselectedit. Fresh34instructionexport wasredundant. No new44EC27export required. Nativecontract/effects/alias/OSclosure stillunproved;R13remainsunfinished.'
e=OUT/'native-export-index-correction.json'
with e.open('x',encoding='utf-8') as h:json.dump(dict(status='CORRECTION_OF_763_SCOPE_CLAIM',raw=raw,largerExport=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p),instructions=102),sealedPriorDoc=dict(path=dest.relative_to(ROOT).as_posix(),sha256=sha(dest)),scope='Preserve763sealedmanifest/review/source/errorrecords. Correct currentnarrative andappendexplicitchecklistcorrection in764. Futuretargetselection queriesallacceptedexports andinterioraddresses,notonlyreachablenodes.'),h,indent=2)
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json');h['record_failure'](ROOT,dict(test='Save764 accepted export provenance review',build='none',subsystem='native-research',classification='763omitted already-indexed larger export in narrative and redundantly collected fragment',normalized_signature='764correct76344EC27alreadyin102instructionexport',raw_signature=raw,evidence=dict(path=e.relative_to(ROOT).as_posix(),sha256=sha(e))),reg);h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
s=q.read_text();mark='# Native save resource tables and source-open dependencies763\n';assert mark in s
note='\nCorrection764: the larger already-accepted102instruction630000export includes44EC27..44ED26, and GraphIalreadyselectedit. The narrower fresh34instructionexport was redundant. Statements below calling44EC27a missing export/frontier are withdrawn;the sealed763review/doc remain retained. Native patch/VFS/alias/OS effects are still unverified, so R13 remains unfinished. See `Tools/Artifacts/Save764/native-export-index-correction.json`.\n'
q.write_text(s.replace(mark,mark+note,1),encoding='utf-8')
print('763scope correction retained/currentdocnoted;reuse102instructionexport,no new44EC27job.')
