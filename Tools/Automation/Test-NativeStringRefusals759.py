"""Actual exact-player negative reference/profile checks, isolated roots only."""
from pathlib import Path
import hashlib,json,struct,subprocess,time
ROOT=Path(__file__).resolve().parents[2];OUT=ROOT/'Tools/Artifacts/Save759/RefusalsA';OUT.mkdir(exist_ok=False);BUILD=ROOT/'Tools/Artifacts/Frontend576/CodexLoad759B'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def create(p,d):
    with p.open('x',encoding='utf-8') as f:json.dump(d,f,indent=2);f.write('\n')
build=read(BUILD/'execution.json');assert build['status']=='PASS';pins=read(BUILD/'intent.json')['sources']+read(BUILD/'intent.json')['protected'];assert all(sha(ROOT/e['path'])==e['sha256'] for e in pins)
reference=ROOT/'Tools/Artifacts/Save759/HeadlessB/reference759/string-reference759.bin';raw=reference.read_bytes();manifest=read(reference.with_suffix('.json'));first=next(x for x in manifest['slots'] if not x['refusedProtected']);needle=first['unicodeSha256'].encode('ascii');at=raw.find(needle);assert at>=0
badHash=bytearray(raw);badHash[at]=ord('0') if badHash[at]!=ord('0') else ord('1')
badCount=bytearray(raw);struct.pack_into('<i',badCount,len(b'STR759')+4,0x7fffffff)
cases=[('magic',b'!'+raw[1:],True,True),('trailing',raw+b'!',True,True),('count',bytes(badCount),True,True),('unicodeHash',bytes(badHash),True,True),('missingGuard',raw,False,False),('outputRoot',raw,True,False)]
outside=ROOT/'Tools/Artifacts/Save759RootRefusal';outside.mkdir(exist_ok=False);results=[];began=time.monotonic();startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
create(OUT/'intent.json',dict(build=build,reference=dict(path=reference.relative_to(ROOT).as_posix(),sha256=sha(reference)),sourcePins=pins,scope='Actualsame759Bplayerexpectedrefusals forbadmagic/trailer/count/scalarreference/missingguard/outputroot. WrongoutputrootisnewisolatedToolsfolder,neveranoriginal/reference folder. Allruns batch/no-graphics/quiet;no title/protectedtext/CG/voice/capture/native savewrite.'))
for name,payload,guard,resultExpected in cases:
    folder=OUT/name;folder.mkdir();inputPath=folder/'reference.bin';inputPath.write_bytes(payload);probe=outside/'Probe' if name=='outputRoot' else folder/'Probe'
    cmd=[str(BUILD/'Build/KamidoriPort.exe'),'-batchmode','-nographics','-logFile',str(folder/'Player.log'),'--canonical-diagnostic-quiet','--native-string759-test',inputPath.relative_to(ROOT).as_posix(),probe.relative_to(ROOT).as_posix()]
    if guard:cmd.append('--registered-scene-safety')
    process=None;code=None;timeout=False
    try:
        with (folder/'stdout.log').open('wb') as out,(folder/'stderr.log').open('wb') as err:
            process=subprocess.Popen(cmd,cwd=ROOT,startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW,stdout=out,stderr=err);create(folder/'owned-process.json',dict(pid=process.pid,command=cmd))
            try:code=process.wait(timeout=45)
            except subprocess.TimeoutExpired:timeout=True
    finally:
        if process is not None and process.poll() is None:
            killed=subprocess.run(['C:/Windows/System32/taskkill.exe','/PID',str(process.pid),'/T','/F'],capture_output=True,timeout=20);(folder/'owned-cleanup.log').write_bytes(killed.stdout+killed.stderr);process.wait(timeout=20)
    log=(folder/'Player.log').read_text(encoding='utf-8-sig',errors='replace');valid=not timeout and code==1 and 'NATIVE_STRING759_FAIL type=' in log and 'NATIVE_STRING759_RESULT' not in log and 'LEGACY_GAMEPAD_STARTUP' not in log
    result=None
    if resultExpected:
        result=read(probe/'result.json');valid=valid and result['status']=='FAIL' and result['prepared']==0 and result['checkedCells']==0 and not result['shippingLoad'] and not result['shippingWrites']
    else:valid=valid and not probe.exists()
    valid=valid and all(sha(ROOT/e['path'])==e['sha256'] for e in pins) and sha(reference)==read(OUT/'intent.json')['reference']['sha256']
    row=dict(case=name,status='PASS_EXPECTED_REFUSAL' if valid else 'FAIL',exit=code,timeout=timeout,ownedProcessRetired=process is None or process.poll() is not None,result=result);results.append(row);create(folder/'execution.json',row)
    if not valid:break
record=dict(status='PASS_SCOPED_REFUSALS' if len(results)==len(cases) and all(r['status']=='PASS_EXPECTED_REFUSAL' for r in results) else 'FAIL',cases=results,seconds=time.monotonic()-began,scope='Expectednegativefixture refusals,notnative-save-load failure semantics orresumedgameplay. No originaldata/outputfolder used as invalidwritetarget.')
create(OUT/'execution.json',record);print(json.dumps(dict(status=record['status'],cases=len(results),seconds=record['seconds'])));raise SystemExit(0 if record['status'].startswith('PASS_') else 1)
