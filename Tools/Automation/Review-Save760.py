"""Join completed static jobs, preserve graph versions and record owner distinctions."""
from pathlib import Path
import hashlib,json,runpy
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save760';ATT=ROOT/'Doc/Game Systems/ToolingIsolation/Attempts'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
parse=runpy.run_path(str(ROOT/'Tools/Automation/NativeLoadEffectInventory747.py'))['parse']
coverage=runpy.run_path(str(ROOT/'Tools/Automation/NativeFunctionCoverage749.py'))['coverage']
g=read(OUT/'restoration-graph-D.json');functions=[]
for ident,safety in [('fcc3427008c142e09c97fdf28e7bb5de','d80b44c31d874ac383a9ccf8c9c21a1d'),('dc66d4d1089b402bade1d33623591330','29eff9ad836441429773898ebf746df5')]:
    p=ATT/ident/'result.json';d=read(p)
    assert d['status']=='PASS' and d['process']['active_processes_after']==0 and d['process']['total_owned_processes']==4
    assert d['protected_input_sha256_after']==g['nativeImageSha256']
    t=read(ATT/safety/'result.json');assert t['status']=='PASS' and t['tests']==20
    g['sourceJobs'].append(dict(path=p.relative_to(ROOT).as_posix(),sha256=sha(p)))
    for f in d['acceptance']['functions']:
        q=p.parent/'exports'/('function-'+f['address']+'.txt');assert sha(q)==f['disassembly_sha256']
        rows=parse(q.read_text());assert len(rows)==f['instructions'];c=coverage(q.read_text())
        assert not c['fallOff'] and not c['outsideConditionalBranches']
        functions.append(dict(address=f['address'],path=q.relative_to(ROOT).as_posix(),sha256=sha(q),instructions=len(rows),coverage=c,
                              calls=[dict(at=a,operand=v) for a,op,v in rows if op=='CALL']))
g['roots'].append(dict(address='0042cd60',role='Catalog1AA shared string consumer seed; generic lookup still requires review',requirements=['M09','V10','U02'],provenance='Doc/Game Systems/OpcodeInventory.json'))
g['version']=5;g['scope']+=' 760E adds15fresh complete direct numeric listings1202instructions,40safetychecks,all8ownedprocesses retired. No semantic/owner/integration closure from graph expansion.'
g=runpy.run_path(str(ROOT/'Tools/Automation/Audit-SaveLoadDomains760.py'))['build'](g)
create(OUT/'restoration-graph-E.json',g)
create(OUT/'native-review-A.json',dict(status='PASS_SCOPED_STATIC_OWNER_REVIEW',functions=functions,instructions=sum(x['instructions'] for x in functions),safetyChecks=40,ownedProcessesRetired=8,
    observations=[
        dict(requirements=['M09','U02'],native='431880@431993 calls413D40 on context+414 before integer entries;413D40 resizes value/key vectors,empties every key andsets count+4=0. Context+464 string updates use42DE80 without a corresponding reader-local reset.',consequence='Do not replace/merge both maps with one uniform rule. Caller initialization/order and backup selection still need proof; no whole-load merge guarantee.'),
        dict(requirements=['M09','R02'],native='42DFE0/428BD0 use VM+5190;42E060 uses VM+51E0. 1AA42CD60 delegates tag5/address to generic424550 at VM+4D7C,then42C600 destination writer.',consequence='Canonical existing _currentDataIntegers/_currentDataStrings are owner candidates. ApplyPreferenceGlobalDataSnapshot also writes numbered globals and therefore is not an equivalent shared-import operation. Generic string lookup still open.'),
        dict(requirements=['M12','R02','U03'],native='46F690 constructor initializes queuecapacity/growth100hex,zero head/count/high/cursor.46F880 does not reset that queue;46F570 overwrites existing12byte metadata or inserts missing key. Reader allocates/zeros flags,installs record,then ReadFile fills it.',consequence='Fresh710 read-text factory is valid only for fresh domain;actual native reloading/queued marks/stale absent records/partial read failure have distinct lifetime semantics. No native atomic rollback claimed.'),
        dict(requirements=['F06','M13','A04','U02'],native='475410/44D160/44DA00/40B270 retained parser roots joined;471270constructor andstartup48F110 remain missing exports in this accepted index.',consequence='Effective defaults/startup/settings registry and DAT/BAK path precedence remain unproved;admitted46-entry INI parsing is not complete configuration.'),
    ],externalComparison='OpenMaid SharedProfile.Replace clears both maps; ReadTextDatabase.Replace clears records/pending. Native reader-local update/reset asymmetry is retained as a conflict requiring caller-lifecycle proof,not a blanket OpenMaid correctness claim.',
    canonicalOwnership='733 prepares DAT/INI/source/audio/records; it does not install shared maps or live read-text owner. VM has canonical current-data dictionaries;NativeAdvLayouts.ReadText is constructed as one readonly owner.710ReadText factory returns a separate uninstalled object;mustjoin existing owner rather than parallel graph.',
    scope='Static numeric root/helper/constructor review,not original execution/heap/OS/full load trace. No runtime C# change or new Unity/performance/adoption/writer acceptance.'))
print(json.dumps(dict(status='PASS_SCOPED_STATIC_OWNER_REVIEW',functions=len(functions),instructions=sum(x['instructions'] for x in functions),roots=len(g['roots']),stats=g['indexStats'])))
