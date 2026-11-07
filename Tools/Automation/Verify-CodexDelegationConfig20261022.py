"""Bounded, read-only config RPC. Never starts an inference turn or changes settings."""
from pathlib import Path
import subprocess,threading,queue,time,json,sys
r=Path.cwd();out=r/sys.argv[1];out.mkdir(parents=True,exist_ok=False)
exe='C:/Users/patri/.vscode/extensions/openai.chatgpt-26.1002.51308-win32-x64/bin/windows-x86_64/codex.exe'
cmd=[exe,'app-server','--strict-config','--listen','stdio://'];p=None;lines=queue.Queue();status='FAIL';failure=None;result=None
startup=subprocess.STARTUPINFO();startup.dwFlags|=subprocess.STARTF_USESHOWWINDOW;startup.wShowWindow=0
try:
 with (out/'stderr.log').open('wb') as err:
  p=subprocess.Popen(cmd,cwd=r,stdin=subprocess.PIPE,stdout=subprocess.PIPE,stderr=err,text=True,encoding='utf-8',startupinfo=startup,creationflags=subprocess.CREATE_NO_WINDOW)
  (out/'owned-process.json').write_text(json.dumps(dict(pid=p.pid,command=cmd,timeoutSeconds=30)),encoding='utf-8')
  def read():
   for line in p.stdout:lines.put(line)
   lines.put(None)
  threading.Thread(target=read,daemon=True).start()
  def send(value):p.stdin.write(json.dumps(value)+'\n');p.stdin.flush()
  def receive(identifier):
   deadline=time.monotonic()+12
   while time.monotonic()<deadline:
    line=lines.get(timeout=max(.01,deadline-time.monotonic()))
    if line is None:raise RuntimeError('Config server exited before response')
    try:value=json.loads(line)
    except ValueError:continue
    if value.get('id')==identifier:
     if 'error' in value:raise RuntimeError(json.dumps(value['error']))
     return value['result']
   raise TimeoutError('Config response deadline')
  send(dict(id=1,method='initialize',params=dict(clientInfo=dict(name='delegation-config-audit',version='1'),capabilities=dict(experimentalApi=True))))
  initialized=receive(1);send(dict(method='initialized'))
  send(dict(id=2,method='config/read',params=dict(includeLayers=True,cwd=str(r))))
  response=receive(2);config=response['config'];agents=config.get('agents',{})
  result=dict(agents=agents,primaryModel=config.get('model'),primaryEffort=config.get('model_reasoning_effort'),layerCount=len(response.get('layers') or []),server=initialized,scope='Read-only initialize and config/read only; no thread/turn creation or inference')
  assert agents.get('default_subagent_model')=='gpt-6-luna',result
  assert agents.get('default_subagent_reasoning_effort')=='medium',result
  status='PASS'
except Exception as e:failure=type(e).__name__+': '+str(e)
finally:
 if p:
  if p.stdin and not p.stdin.closed:p.stdin.close()
  try:p.wait(timeout=3)
  except subprocess.TimeoutExpired:p.terminate();p.wait(timeout=5)
 (out/'result.json').write_text(json.dumps(dict(status=status,result=result,failure=failure,ownedProcessRetired=p is None or p.poll() is not None),indent=2)+'\n',encoding='utf-8')
 print(json.dumps(dict(status=status,result=result,failure=failure)))
sys.exit(0 if status=='PASS' else 1)
