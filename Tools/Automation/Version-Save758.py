"""Retain new paired-slot mutation requirement and observed graph, no acceptance shortcut."""
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save758'
def read(p):return json.loads(p.read_text())
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
p=ROOT/'Doc/SaveLoadChecklist.json';d=read(p);assert d['document_version']==66 and len(d['requirements'])==121;d['document_version']=67;d['session']='20261027-758'
d['requirements'].append(dict(id='W10',group='save writing',state='unfinished',target_level='integration',requirement='Inventory and implement authored paired DAT/STH slot deletion/copy, source/destination/overwrite and partial-failure semantics, confirmation/input guards and isolated-root confinement without touching originals/evidence or enabling shipping writes. Preserve native return precedence while meeting required safe transaction behavior.',stages=dict(implementation='New explicit1AB/1ACpaired file mutation requirement;no copy/delete API/writer enabled',component='758fixednative428C50/428D30andPEimports confirm DeleteFileA/CopyFileA,DATthenSTH,secondfailure2overridesfirstfailure1,bFailIfExists0;no real file mutation',integration='Notverified;native operations are not pair-atomic;safe port transaction/input/write gates remainrequired',gameplay='Notaccepted;shippingwrite/adoptionguards retained'),evidence=['Doc/SaveLoadInvestigation758.md'],introduced_session=d['session'],revealed_by=['W06','W08','L02','U02','I03'],blocking_dependencies=[]))
for row in d['requirements']:
    if row['id'] in ('U01','U02','U03','U04','X10','W06','W08'):
        row['stages']['component']+=';758batchedobservedrootgraph:16freshfunctions2921instructions/40safetychecks/all8processesretired;GraphC264entries/115pinned/1050edges/421frontierrecords. Notexhaustive/semanticclosure. NEW W10pairedslotcopy/delete revealed;oldrowretained'
        row['evidence'].append('Doc/SaveLoadInvestigation758.md')
d['session_status']='Activeautonomousgoal;758investigationbatch,notroutinefinalstop.122known/38scopedDONE/84outstanding/15blocked;83+1newW10-0closed=84. All121oldIDs/states/targets/parentsretained. Observedgraphlowerbound;fullnative/owner/integration/gameplay/performancegatesremain. NextactualUnityM07codec/lifetimebatchandcontinuedgraphinvestigation.';p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
g=read(OUT/'restoration-graph-C.json');g.update(document_version=1,requirements_document_version=67,requirements_document_sha256=sha(p),status='OBSERVED_LOWER_BOUND_NOT_COMPLETE',artifact=dict(path='Tools/Artifacts/Save758/restoration-graph-C.json',sha256=sha(OUT/'restoration-graph-C.json')))
g['requirements']=[dict(id=x['id'],group=x['group'],state=x['state'],target_level=x['target_level'],revealed_by=x['revealed_by'],blocking_dependencies=x['blocking_dependencies']) for x in d['requirements']]
q=ROOT/'Doc/SaveLoadRestorationGraph.json'
with q.open('x',encoding='utf-8') as f:json.dump(g,f,indent=2);f.write('\n')
with (ROOT/'Doc/SaveLoadRestorationGraph.history.jsonl').open('x',encoding='utf-8') as f:json.dump(dict(document_version=1,path='Tools/Artifacts/Save758/restoration-graph-C.json',sha256=g['artifact']['sha256'],checklist_version=67,scope='Observedlowerbound;no graphcompleteness or semantic acceptance'),f);f.write('\n')
print('Versioned checklist67/newW10 and persistentgraph1;goal remainsactive.')
