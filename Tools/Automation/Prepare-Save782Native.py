"""Bounded missing raw-INI receiver batch, after unified evidence reuse."""
from pathlib import Path
import json,hashlib,runpy,shutil
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save782';HERE=ROOT/'Doc/Game Systems/ToolingIsolation/TrustedGhidra';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
OUT.mkdir(exist_ok=False)
for n in ('SaveLoadChecklist.json','SaveLoadRestorationGraph.json'):shutil.copyfile(ROOT/'Doc'/n,OUT/('before-'+n))
targets=['0044d8f0','004749d0','004750a0','00474fe0'];lookup=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeEvidence782.py'))['find'](targets+['0044d8c0','0044d8d0','0044dae0','0044d0e0'])
assert lookup['acceptedJobs']==69 and lookup['historicalListings']==421 and lookup['numericWindows']==147
assert all(not lookup['addresses'][a] and not lookup['windowMatches'][a] for a in targets)
assert all(lookup['windowMatches'][a] for a in ('0044d8c0','0044d8d0','0044dae0')) and lookup['addresses']['0044d0e0']
create(OUT/'accepted-export-admission-A.json',lookup)
callers=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeCallers782.py'))['find'](['00475410','004752c0','00471270']);create(OUT/'listed-caller-review-A.json',callers)
secondary=['Doc/NativeSaveConfiguration720.md','Doc/SaveLoadStartup761.md','Doc/NativeLoadSettings774.md','Doc/Darkshade/docs/Game_Files/kamidori-save-collection-analysis.md','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Persistence/Sys4RegIniStore.cs','OpenMaidEngine/OpenMaidEngine-develop/engine/Age.Engine/Sys4/Sys4StartupSettings.cs']
create(OUT/'secondary-review-A.json',dict(sources=[dict(path=p,sha256=sha(ROOT/p)) for p in secondary],scope='DarkshadesaveframingandOpenMaidaudio-onlyINIprojection/binarySYS4INItrailerconsultedassecondary,notsamenativeeffectiveconfig/parsersemantics. No externaltools/TEMP/wiki/gamecontentexecution/viewing. Engineconfigurationquestion,no newauthoredBINscope. ExistingReadable/sourceidentitypinsretained.'))
before='0x48c070L,0x48bab0L,0x48ba50L,0x4901f0L,0x46d840L,0x46cc50L,0x48c120L';after=','.join('0x'+a.lstrip('0')+'L' for a in targets)
for name in ('launcher_save779a.py','NativeSave779A.java','test_save779a.py'):
    s=(HERE/name).read_text().replace('779a','782a').replace('779A','782A')
    if not name.startswith('launcher_'):assert before in s;s=s.replace(before,after)
    s=s.replace('fixed native audio wrapper and decoder receivers','fixed raw INI file and parser receiver helpers')
    with (HERE/name.replace('779a','782a').replace('779A','782A')).open('x',encoding='utf-8') as f:f.write(s)
p=json.loads((HERE/'profile_save779a.json').read_text());p['operation']='native-save782a';p['source_sha256']={n:sha(HERE/n) for n in ('launcher_save782a.py','owned_job.py','NativeSave782A.java')};create(HERE/'profile_save782a.json',p)
scope='Exactly4provenCALLtargets:44D8F0@4754A5;4749D0@472837/4728E9;4750A0@472569;474FE0@47280D. 69recentjobs/421historicalfull-listings/147numericwindowscheckedfirst;constructor44D8C0,close44D8D0/destructor44DAE0windowbodiesand44D0E0fullbodyREUSED. Fixedarray/names/scopeonlyfrom779;8192bytes4096instructions/function,two30sC-hashonly,25percentCPU/2GiBjob/1GiBheap/600s/freshattempts/pinnedinputs/ownedprocesses.20safetychecksfirst. No originalcode/file/registry/API/nativecall/contentexecution. No protectedtext/CG/voice/focus/input/capture. No metadatawriterwhileGhidralive. CollectionnotINI/effectiveconfig/sourceordering/runtime/B7/adoptiongrant.'
create(OUT/'native-operation-review-A.json',dict(status='PRIMARY_FIXED_DELTA_REVIEWED',targets=targets,scope=scope,pins=[dict(path=(HERE/n).relative_to(ROOT).as_posix(),sha256=sha(HERE/n)) for n in ('launcher_save782a.py','NativeSave782A.java','test_save782a.py','profile_save782a.json','owned_job.py')]))
with (HERE/'Save782.md').open('x',encoding='utf-8') as f:f.write('# Raw INI receiver helpers782\n\n'+scope+'\n')
p=HERE/'OperatingMode.md';s=p.read_text();mark='Safe static/synthetic checks:\n';assert mark in s;p.write_text(s.replace(mark,mark+'\nFixed **`native-save782a`** under [Save782](Save782.md):4provenrawINIreceiverCALLtargets;unifiedfull/historical/windowadmission/20safetychecks/alllimits.No original/API/registryexecutionorsemanticgrant.\n',1),encoding='utf-8')
h=runpy.run_path(str(ROOT/'Tools/Automation/Workflow-Hygiene.py'));reg=h['load'](ROOT,'Doc/WorkflowFailures.json')
for name,raw in [('guessed-settings-partial','rg read guessed Sys4Vm.NativeSaveSettings720.cs failed os error2;actual discovery returned Sys4Vm.NativeSaveConfiguration720.cs. Corrected by piping discovered Configuration720 source paths into read;no unchangedretry.'),('raw-config-review-types','ReadonlyLunareviewcalled42DE80integer setter and raw+54a map. Primary constructor761 proves42DE80CString setter;actual42C570historicalbodyis28byteCString-vectorappend. Raw+4stringmap/+54orderedkeyvector differ from effective471270+4integermap/+54stringmap. Corrected before integration;no runtime semantics promoted.')]:
    p=OUT/(name+'-A.json');create(p,dict(status='RETAINED_WORKFLOW_OR_REVIEW_FAILURE',raw=raw));h['record_failure'](ROOT,dict(test='Save782 '+name,build='none',subsystem='native-save-load/review',classification='Source-path or delegated type-label correction',normalized_signature=name,raw_signature=raw,evidence=dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p))),reg)
h['save'](ROOT,'Doc/WorkflowFailures.json',reg)
print('PREPARED782fixed4;3filewindows+1fullhelperreused;20safetychecksrequired')
