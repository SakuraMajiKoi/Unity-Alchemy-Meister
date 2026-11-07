"""Verify pinned loader/helper joins and direct listing boundaries; no game reads."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save756';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def read(p):return json.loads(p.read_text())
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse'];coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
review=read(OUT/'native-operation-review-A.json');functions=list(review['reused'])
for ident in ('f179960892d54dbd9dcd5a1fa49b034d',):
    folder=ATT/ident;d=read(folder/'result.json');assert d['status']=='PASS' and d['process']['active_processes_after']==0
    for f in d['acceptance']['functions']:
        p=folder/'exports'/('function-'+f['address']+'.txt');functions.append(dict(address=f['address'],path=p.relative_to(ROOT).as_posix(),sha256=f['disassembly_sha256'],instructions=f['instructions']))
for f in functions:
    p=ROOT/f['path'];assert sha(p)==f['sha256'];rows=parse(p.read_text());assert len(rows)==f['instructions'];f['coverage']=coverage(p.read_text());assert not f['coverage']['fallOff'] and not f['coverage']['outsideConditionalBranches']
inventory=read(ROOT/'Tools/Artifacts/Save747/caller-mode3-inventory-A.json');p=ROOT/inventory['source']['path'];assert sha(p)==inventory['source']['sha256'];root={a:(op,v) for a,op,v in parse(p.read_text())}
expected={'004108b6':('CALL','0x0040aa90'),'00410a58':('MOV','ECX,0xb9'),'00410a6b':('PUSH','0x0'),'00410a74':('LEA','ECX,[EBX + 0x4ac8c]'),'00410a7a':('CALL','0x0040af50'),'00410a87':('LEA','ECX,[EBX + 0x4ac8c]'),'00410a8d':('CALL','0x0040ab90')}
assert all(root[a]==v for a,v in expected.items())
helper=read(OUT/'HelpersA/result.json');growth=read(OUT/'GrowthA/result.json');assert helper['status'].startswith('PASS_SCOPED') and growth['status'].startswith('PASS_SCOPED')
for stage in ('HelpersA','GrowthA'):
    for item in read(OUT/stage/'intent.json')['pins']:assert sha(ROOT/item['path'])==item['sha256']
sources=[ROOT/'Doc/Darkshade/docs/Game_Files/kamidori-save-collection-analysis.md',ROOT/'OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Persistence/NativeGfxSaveLayout.cs',ROOT/'OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Persistence/NativeNumberedSaveCodec.cs',ROOT/'Doc/Readable_BIN_Files/Docs/kamidori-script-file-index.md']
record=dict(status='PASS_SCOPED_LOADER_HELPER_JOIN',functions=functions,instructions=sum(f['instructions'] for f in functions),loader=inventory['source'],callsiteChecks=len(expected),checks=helper['checks']+growth['checks'],cases=helper['cases']+growth['cases'],secondaryReferences=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],findings=dict(strings='Root4108B6passes measuredstrlen andsourceEDI to1Cstride active CStringbank57F30. Priorclearlength0makes oldlogicalrangealiasbranch empty. Growthnormalroute keepscapacity>=length andterminator;408F40allocator/error semantics remain explicit,notnoop.',graphics='Root410A58copies185DWORDs(740bytes)into stackpair afterID;treeownerVM+4AC8C;bool0retainedonstack across40AF50 RET4 then consumed40AB90 RETC. Node2F8bytes:threepointerheader12+key4+record740+flagword2+untouchedtail2. Signedtree ordering;duplicates free newnodeandkeeporiginal. Currentreaderduplicate refusal remainsunchanged.',limits='Initializedsyntheticallocations do not establish actualnativeheap alias/lifetime;growth allocator/free/copy explicitcontracts. Normalcallermodel must still bind owner/nonalias/resources/virtualcalls/readerclock/backend. Error/EHcatch/unwind andunadmittedroutes remain separate;not automatically extra B7prerequisites. No runtimechange/newUnity/frame/fullcallback/AE/adoption/gameplay/writes/2s grant.'))
with (OUT/'native-review-A.json').open('x',encoding='utf-8') as f:json.dump(record,f,indent=2);f.write('\n')
print(json.dumps(dict(status=record['status'],functions=len(functions),instructions=record['instructions'],checks=record['checks'],cases=record['cases'])))
