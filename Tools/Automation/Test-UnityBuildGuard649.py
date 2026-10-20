from pathlib import Path
import runpy,json,subprocess,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/Workflow/CodexUnityLicense649TestsB';a.mkdir();m=runpy.run_path(str(r/'Tools/Automation/UnityBuildGuard649.py'));checks=0

def check(b,s):
 global checks
 checks+=1
 if not b:raise AssertionError(s)
c=m['classify']
for args,expected in [((0,'',True,True,True),'PASS'),((198,'',True,True,True),'BLOCKED_LICENSE_CONTEXT'),((0,'No valid Unity Editor license found',True,True,True),'BLOCKED_LICENSE_CONTEXT'),((1,'',True,True,True),'FAIL_EDITOR'),((0,'',False,True,True),'FAIL_BUILD_MARKER'),((0,'',True,False,True),'FAIL_OUTPUT'),((0,'',True,True,False),'FAIL_PIN_CHANGED'),((0,'',True,True,True,True),'FAIL_TIMEOUT'),((0,'Code 10 while verifying Licensing Client signature',True,True,True),'PASS')]:check(c(*args)==expected,expected)
def trial(wmi=0,cli=0,packet=None,missing=None):
 def run(cmd,**kwargs):
  if cmd[0]=='pwsh':return subprocess.CompletedProcess(cmd,wmi,b'UNITY_WMI_CONTEXT_OK' if wmi==0 else b'',b'')
  return subprocess.CompletedProcess(cmd,cli,json.dumps(packet).encode() if packet is not None else b'invalid',b'')
 return m['preflight'](run=run,which=lambda name:None if name==missing else name)
check(trial(wmi=1)['status']=='BLOCKED_CONTEXT','restricted context stops before license query')
check(trial(missing='pwsh')['status']=='BLOCKED_CONTEXT','missing context probe')
check(trial(missing='unity')['status']=='BLOCKED_LICENSE_CHECK','missing CLI')
check(trial()['status']=='BLOCKED_LICENSE_CHECK','malformed status')
check(trial(packet={'success':True,'data':{'active':True,'signedIn':False,'machineId':'DO_NOT_PUBLISH'}})['status']=='READY','active license without sign-in accepted')
check('DO_NOT_PUBLISH' not in json.dumps(trial(packet={'success':True,'data':{'active':True,'machineId':'DO_NOT_PUBLISH'}})),'private license fields excluded')
check(trial(packet={'success':True,'data':{'active':False}},cli=4)['status']=='BLOCKED_LICENSE_CONTEXT','inactive license refused')
check(trial(packet={'success':False,'data':{'active':True}})['status']=='BLOCKED_LICENSE_CONTEXT','CLI failure refused')
check(trial(packet={'success':True,'data':[]})['status']=='BLOCKED_LICENSE_CHECK','non-object data refused')
check(trial(packet={'success':True,'data':{'active':'true'}})['status']=='BLOCKED_LICENSE_CONTEXT','string active refused')
check(trial(packet={'success':True,'data':{'signedIn':True}})['status']=='BLOCKED_LICENSE_CONTEXT','sign-in alone insufficient')
check(trial(packet={'success':True,'data':{'active':True}},cli=1)['status']=='BLOCKED_LICENSE_CONTEXT','nonzero status cannot admit')
with (a/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='PASS',checks=checks,scope='Synthetic preflight/classifier checks; no Editor or licensing changes',guardSha256=hashlib.sha256((r/'Tools/Automation/UnityBuildGuard649.py').read_bytes()).hexdigest()),f,indent=2)
(a/'UnityBuildGuard649.py').write_bytes((r/'Tools/Automation/UnityBuildGuard649.py').read_bytes());print('PASS',checks,'build guard checks')
