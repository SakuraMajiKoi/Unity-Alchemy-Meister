"""Fixed load-buffer receiver/allocation provenance, no arbitrary native targets."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save753';OUT.mkdir(exist_ok=False);HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
p=ROOT/'Doc/SaveLoadChecklist.json';d=json.loads(p.read_text(encoding='utf-8'));assert d['document_version']==58
create(OUT/'checklist-before.json',d);d.update(document_version=59,session='20261026-753',session_status='Normal-loader12bufferextent/aliasaudit inprogress;82inheritedoutstanding. Runtime750/B7/adoption unchanged.')
p.write_text(json.dumps(d,indent=2)+'\n',encoding='utf-8')
sources=[ROOT/'Doc/Game Systems/ToolingIsolation/Attempts/51743a01242f49a98732f8a40be7b996/exports/function-0040faa0.txt',ROOT/'Doc/NativeSaveAdmission711.md']
t=sources[0].read_text(encoding='utf-8');assert 'CALL 0x0040f0c0' in t and 'CALL 0x00478a40' in t and '409D50' in sources[1].read_text(encoding='utf-8')
targets=['00409d50','0040f0c0','00478a40'];old='0x42fe20L,0x42f560L,0x5585e6L,0x55bad2L,0x55e2a1L,0x55e24fL,0x40e380L,0x431090L';new='0x409d50L,0x40f0c0L,0x478a40L'
for name in ('launcher_save749a.py','NativeSave749A.java','test_save749a.py'):
    s=(HERE/name).read_text(encoding='utf-8').replace('749a','753a').replace('749A','753A').replace(old,new).replace('fixed eight cleanup/locale/callback dependencies','fixed loader bank allocation and alias/graphics initialization dependencies')
    with (HERE/name.replace('749a','753a').replace('749A','753A')).open('x',encoding='utf-8') as f:f.write(s)
assert new in (HERE/'NativeSave753A.java').read_text(encoding='utf-8')
profile=json.loads((HERE/'profile_save749a.json').read_text(encoding='utf-8'));profile['operation']='native-save753a';profile['source_sha256']={n:sha(HERE/n) for n in ('launcher_save753a.py','owned_job.py','NativeSave753A.java')};create(HERE/'profile_save753a.json',profile)
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,sources=[dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)) for p in sources],delta='Fixednames/targets/scope only from749A. Two directloadercalls40F0C0/478A40 plus previously established409D50header/bankinitializer provenance. Numeric-only,twice decompilerhashes,8192byte/4096instruction perfunction,25percentCPU/2GiBjob/1GiBheap/600stimeout;freshproject/exclusiveownedoutput/input/install/source/researchpins unchanged. No arbitrarytargets/scripts/tables/originalexecution.20safetychecks beforejob.',pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save753a.py','NativeSave753A.java','test_save753a.py','profile_save753a.json','owned_job.py')]))
with (HERE/'Save753.md').open('x',encoding='utf-8') as f:f.write('# Fixed normal-loader buffer provenance753\n\nExactly409D50/40F0C0/478A40. Establishedheaderinitializer409D50provenance inNativeSaveAdmission711;40FAA0directcalls40F0C0/478A40. Fixednames/target/scope deltafrom749Aretainsallsource/input/install/research/resource/ownership/numeric-output/quarantine/fresh-project gates.20safetychecks precede execution. No arbitrarytarget/table/script/originalexecution/nativepreservation/adoption grant. Review:Tools/Artifacts/Save753/native-operation-review-A.json.\n\n`C:\\Python314\\python.exe -I -S -B "Doc/Game Systems/ToolingIsolation/TrustedGhidra/launcher_save753a.py" --owner codex-save753a --operation native-save753a --timeout 600 --execute`\n\nNo GameSystemsmetadata edits while live.\n')
p=HERE/'OperatingMode.md';s=p.read_text(encoding='utf-8');mark='Safe static/synthetic checks:\n';assert mark in s
s=s.replace(mark,mark+'\nThe separately reviewed fixed **`native-save753a`** normal-loader buffer-provenance operation is allowlisted under [Save753](Save753.md). Exactly409D50/40F0C0/478A40from establishedinitializer/directcall evidence;ownreviewedsource/profile/test/launcher retain749Acompletegates;20safetychecks beforefreshjob. No arbitrarytarget/table/script/originalexecution or semantic/adoption grant.\n',1);p.write_text(s,encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));registry=h['load'](ROOT,'Doc/WorkflowFailures.json')
events=[('scope-enumeration','A filename-only rg --files discovery enumerated Darkshade .AI/TEMP names before filtering. No file contents were read; this was outside the required excluded search scope. FutureDarkshade discovery restricts docs/Game_Files or explicit exclude globs.','Darkshade filename enumeration lacked required TEMP exclusion'),('guessed-native-path','Get-Content on an unverified native attempt path with SilentlyContinue found no source. Corrected using rg --files then exact discovered path;no source/evidence written.','Unverified native evidence filename lookup'),('literal-wildcard','rg Doc/NativeSave*.md failed with OSerror123 invalidfilename syntax onWindows. Corrected to directory plus -g pattern. No unchanged retry;this knowninvalid pattern mustnotbeusedagain.','Literal wildcard path passed to rg on Windows')]
for key,raw,norm in events:
    p=OUT/(key+'-failure.json');create(p,dict(raw=raw))
    h['record_failure'](ROOT,dict(test='Save753 tooling '+key,build='753tooling',subsystem='workflow/native research',classification='Retained tooling/search failure',normalized_signature=norm,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),registry)
h['save'](ROOT,'Doc/WorkflowFailures.json',registry)
print('Prepared753A threefixedtargets;v59baseline;threeworkflowfindingsretained;no execution.')
