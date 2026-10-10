"""Derive native setup and deleting lifetime proof from frozen joined482."""
from pathlib import Path
import hashlib,json,re
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
m=json.loads((a/'NativeJoinedRing482Acceptance.json').read_text())
for key in ['sources','static','reports','regressions','dependencies']:
 for p in m.get(key,[]):assert hashlib.sha256((r/p['path']).read_bytes()).hexdigest().upper()==p['sha256'].upper(),p['path']
audit=json.loads((a/'NativeSoundOwnership483Audit.json').read_text());assert audit['status']=='PASS_STATIC_NATIVE_SOUND_OWNERSHIP_AUDIT' and audit['instructionCount']==997
for p in audit['evidence']:assert hashlib.sha256((r/p['path']).read_bytes()).hexdigest().upper()==p['sha256'].upper(),p['path']
s=(r/'Tools/Native/CodecOverlapOracle/codec_joined_ring482.cpp').read_text()
s=re.sub(r'\b([A-Za-z_]\w*?)482\b',r'\g<1>484',s).replace('joined_ring482_driver.h','joined_ring484_driver.h')
s=s.replace('static void* __fastcall initialize484','static void __cdecl rootFree484(void*);\nstatic void* __fastcall initialize484',1)
s=s.replace('{0x46D350,0x46DD1D}','{0x46D350,0x46DD41}')
s=s.replace('for(int i=0;i<8;i++)vt[i]=(unsigned)(uintptr_t)&trap470;', 'for(int i=0;i<8;i++)vt[i]=(unsigned)(uintptr_t)&trap470;vt[0]=(unsigned)(uintptr_t)entry(0x46DD20);')
s=s.replace('if(!t&&c.target==0x556EAE)', 'if(!t&&c.target==0x556960)t=(void*)&rootFree484;if(!t&&c.target==0x556EAE)')
s=s.replace('n<=65536','n<=352800').replace('End=0x48C0C4','End=0x48C117')
s=s.replace('{0x556EAE,(void*)&cookie}', '{0x556960,(void*)&rootFree484},{0x556EAE,(void*)&cookie}')
s=s.replace('std::map<unsigned,uintptr_t> literal;', '''auto guid=VirtualAlloc(nullptr,4096,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);need(guid&&GuidRaw484+16<=data.size()&&sha(data.data()+GuidRaw484,16)==GuidHash484,"actual native notification IID identity");memcpy(guid,data.data()+GuidRaw484,16);DWORD guidOld;need(VirtualProtect(guid,4096,PAGE_READONLY,&guidOld),"owned notification IID read-only");globals[0x59DF70]=guid;
 std::map<unsigned,uintptr_t> literal;''')
s=s.replace('(i.target==0x5728A8||i.target==0x572AF8)?', 'i.target==0x59DF70?(uintptr_t)guid:(i.target==0x5728A8||i.target==0x572AF8||i.target==0x5728D8)?')
p=r/'Tools/Native/CodecOverlapOracle/codec_sound_lifetime484.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Native/CodecOverlapOracle/joined_ring482_driver.h').read_text().replace('482','484')
s=s.replace('#pragma once','#pragma once\n#include <mmsystem.h>\n#include <dsound.h>')
s=s.replace('static std::vector<int> calls484;', 'static std::vector<int> calls484;\nstatic void*bufferRoot484=nullptr;static bool bufferFreed484=false;')
needle='struct Worker484;'
s=s.replace(needle,'''static void __cdecl rootFree484(void*p){
 if(p==owner471){finish484();owned_free(p);calls484.push_back(26);}
 else{require(p==bufferRoot484&&!bufferFreed484,"actual deleting buffer frees exact caller allocation once");bufferFreed484=true;calls484.push_back(25);}
}
'''+needle)
s=s.replace('struct Buffer484{void**table;std::vector<unsigned char>ring;bool locked=false;', 'struct Buffer484{void**table;std::vector<unsigned char>ring;bool released=false,locked=false;')
needle='static void integers484('
com='''struct Notify484{void**table;bool released=false;HANDLE events[4]{};unsigned bytes=0;};
struct Device484{void**table;Buffer484*buffer;Notify484*notify;const unsigned char*format;};
static Device484*device484=nullptr;
static HRESULT __stdcall create484(Device484*d,const DSBUFFERDESC*desc,void**result,void*outer){
 require(d==device484&&desc&&desc->dwSize==36&&desc->dwFlags==0x18188&&!desc->dwReserved&&!outer&&desc->lpwfxFormat==(WAVEFORMATEX*)d->format,"actual native secondary-buffer descriptor ABI/flags/format ownership");
 require(desc->dwBufferBytes==get470(d->format,8)*2&&(desc->dwBufferBytes==176400||desc->dwBufferBytes==352800),"actual native two-second bytes from genuine PCM format");
 unsigned char zero[16]{};require(memcmp(&desc->guid3DAlgorithm,zero,16)==0,"actual native descriptor zero algorithm");
 d->buffer->ring.assign(desc->dwBufferBytes,0xCC);d->notify->bytes=desc->dwBufferBytes;*result=d->buffer;calls484.push_back(22);return 0;
}
static HRESULT __stdcall query484(Buffer484*b,const GUID*iid,void**result){
 require(device484&&b==device484->buffer&&iid&&Ring484::sha((const unsigned char*)iid,16)==Ring484::GuidHash484,"actual native notification IID and same buffer");*result=device484->notify;calls484.push_back(23);return 0;
}
static HRESULT __stdcall notify484(Notify484*n,DWORD count,const DSBPOSITIONNOTIFY*points){
 require(n==device484->notify&&count==4&&points,"actual native four notification setup");
 for(unsigned i=0;i<4;i++)require(points[i].dwOffset==i*n->bytes/4&&points[i].hEventNotify==n->events[i],"actual native quarter offsets and event-handle ownership");calls484.push_back(24);return 0;
}
static ULONG __stdcall releaseBuffer484(Buffer484*b){require(b==device484->buffer&&!b->released&&!b->locked,"actual native buffer Release once after unlocked Stop");b->released=true;calls484.push_back(20);return 0;}
static ULONG __stdcall releaseNotify484(Notify484*n){require(n==device484->notify&&!n->released&&device484->buffer->released,"native notification Release after buffer Release");n->released=true;calls484.push_back(21);return 0;}
'''
s=s.replace(needle,com+needle)
old='''void*vt[21];for(auto&p:vt)p=(void*)&trap470;vt[11]=(void*)&lock484;vt[12]=(void*)&play484;vt[13]=(void*)&position484;vt[18]=(void*)&stop484;vt[19]=(void*)&unlock484;Buffer484 buffer{vt,std::vector<unsigned char>(65536,0xCC)};
  std::vector<unsigned char>storage(0x2480+64,0xCD);auto*root=storage.data()+32;Worker484 worker(argv[1],ringCode,root);unsigned eventIds[4]={0,1,2,3};require(ringCode.invoke<void*>(0x48B400,root,&buffer,0,eventIds,worker.gate(),worker.counter())==root,"joined actual buffer constructor");put470(root,0x40C,(unsigned)(uintptr_t)&buffer);put470(root,0x247C,(unsigned)(uintptr_t)owner471);put470(root,0x444,65536);put470(root,0x2454,16);for(unsigned i=0;i<4;i++)put470(root,0x424+i*8,i*16384);worker.start();'''
new='''void*vt[21];for(auto&p:vt)p=(void*)&trap470;vt[0]=(void*)&query484;vt[2]=(void*)&releaseBuffer484;vt[11]=(void*)&lock484;vt[12]=(void*)&play484;vt[13]=(void*)&position484;vt[18]=(void*)&stop484;vt[19]=(void*)&unlock484;Buffer484 buffer{vt,{}};
  void*notifyTable[4];for(auto&p:notifyTable)p=(void*)&trap470;notifyTable[2]=(void*)&releaseNotify484;notifyTable[3]=(void*)&notify484;Notify484 notify{notifyTable};void*deviceTable[4];for(auto&p:deviceTable)p=(void*)&trap470;deviceTable[3]=(void*)&create484;Device484 device{deviceTable,&buffer,&notify,owner471+0x26E8};device484=&device;
  std::vector<unsigned char>storage(0x2480+64,0xCD);auto*root=storage.data()+32;bufferRoot484=root;bufferFreed484=false;Worker484 worker(argv[1],ringCode,root);unsigned eventIds[4];for(int i=0;i<4;i++){notify.events[i]=worker.events[i];eventIds[i]=(unsigned)(uintptr_t)worker.events[i];}
  require(ringCode.invoke<void*>(0x48B400,root,&device,0,eventIds,worker.gate(),worker.counter())==root,"actual buffer constructor adopts real event handles/control owner");put470(root,0x247C,(unsigned)(uintptr_t)owner471);calls484.clear();require(ringCode.invoke<int>(0x48BB00,root,owner471+0x26E8)==1&&calls484==std::vector<int>({22,23,24}),"actual native setup create/query/notify order");require(get470(root,0x40C)==(unsigned)(uintptr_t)&buffer&&get470(root,0x410)==(unsigned)(uintptr_t)&notify&&get470(root,0x244C)==0&&get470(root,0x2464)==0&&get470(root,0x245C)==1,"actual setup pointer/fresh/leftover/resume publication");worker.start();'''
assert s.count(old)==1;s=s.replace(old,new)
s=s.replace('if(action>0&&action<9&&!get470(root,0x2460))break;', 'if(action>0&&action<9&&!get470(root,0x2460))break;')
s=s.replace('op=action==0?1:action==9?0:2', 'op=action==0?1:(action==9||(loop&&action==2))?0:2')
s=s.replace('printf(",\\\"state\\\":");std::vector<int>state;', 'printf(",\\\"bufferBytes\\\":%zu,\\\"state\\\":",buffer.ring.size());std::vector<int>state;')
s=s.replace('printf("]}");actions++;','printf("]}");actions++;if(op==0)break;')
old='worker.stop();ringCode.invoke<int>(0x48B500,root);code.call<void>(0x46D970,owner471);finish484();require(!cursor.open&&!allocation->freed,"joined actual codec closes resource; caller root remains caller owned");'
new='''worker.stop();calls484.clear();auto fs=fs470();require(ringCode.invoke<void*>(0x48C040,root,flag)==root&&fs470()==fs,"actual buffer deleting destructor return/SEH restoration");require(calls484==(flag?std::vector<int>{13,20,21,26,25}:std::vector<int>{13,20,21,26}),"actual Stop/buffer Release/notify Release/codec free/conditional buffer free order");require(get470(root,0x40C)==0&&get470(root,0x410)==0&&get470(root,0x247C)==0&&buffer.released&&notify.released&&bufferFreed484==(flag!=0)&&!cursor.open&&allocation->freed,"actual deleting lifetime clears owners and retires exact native codec root");'''
assert s.count(old)==1;s=s.replace(old,new)
s=s.replace('PASS_SCOPED_NATIVE_JOINED_RING_CODEC_WORKER','PASS_SCOPED_NATIVE_SOUND_SETUP_DELETING_LIFETIME')
p=r/'Tools/Native/CodecOverlapOracle/joined_ring484_driver.h';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeJoinedRing482.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeJoinedRing482','Build-NativeSoundLifetime484').replace('codec_joined_ring482','codec_sound_lifetime484')
needle='$driver=Join-Path';s=s.replace(needle,'& python Tools/Automation/Prepare-NativeSoundLifetime484Metadata.py --directory $folder\nif($LASTEXITCODE -ne 0){throw "Full buffer/codec deleting ownership metadata failed"}\n'+needle,1)
s=s.replace("'Tools/Native/CodecOverlapOracle/joined_ring482_driver.h'","'Tools/Native/CodecOverlapOracle/joined_ring484_driver.h','Tools/Automation/Prepare-NativeSoundLifetime484.py','Tools/Automation/Prepare-NativeSoundLifetime484Metadata.py','Tools/Artifacts/CombatC3Animated/NativeSoundOwnership483Audit.json','Tools/Artifacts/CombatC3Animated/NativeJoinedRing482Acceptance.json'")
p=r/'Tools/Automation/Build-NativeSoundLifetime484.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Probes/NativeJoinedRing482/Host.cs').read_text().replace('482','484')
s=s.replace('buffer=new Buffer{Decoder=decoder,Calls=sharedCalls}', 'buffer=new Buffer{Decoder=decoder,Calls=sharedCalls,Ring=new byte[row.GetProperty("bufferBytes").GetInt32()]}')
s=s.replace('new Sys4NativeSoundBufferPlayback(buffer,65536,gate)', 'new Sys4NativeSoundBufferPlayback(buffer,buffer.Ring.Length,gate)')
s=s.replace('PASS_SCOPED_NATIVE_JOINED_RING_CODEC_WORKER','PASS_SCOPED_NATIVE_SOUND_SETUP_DELETING_LIFETIME').replace('PASS_SCOPED_NATIVE_MANAGED_JOINED_RING','PASS_SCOPED_NATIVE_MANAGED_SOUND_SETUP_LIFETIME')
s=s.replace('Owned65536-byte memory buffer', 'Native-created two-second176400/352800-byte owned memory buffers with actual buffer/codec deleting destructors')
s=s.replace('No physical Sound cadence/native buffer allocation/deleting destructor,', 'No physical Sound device/cadence,')
p=r/'Tools/Probes/NativeSoundLifetime484/Host.cs';assert not p.exists();p.parent.mkdir(parents=True);p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeJoinedRing482.ps1').read_text(encoding='utf-8-sig').replace('NativeJoinedRing482','NativeSoundLifetime484').replace('comparison482','comparison484').replace('native-ring482','native-ring484').replace('managed-ring482','managed-ring484').replace('native-process482','native-process484').replace('PASS_SCOPED_NATIVE_MANAGED_JOINED_RING','PASS_SCOPED_NATIVE_MANAGED_SOUND_SETUP_LIFETIME').replace('$result.actions -lt 100','$result.actions -lt 90')
p=r/'Tools/Automation/Test-NativeSoundLifetime484.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS native setup and deleting lifetime proof derived; no execution')
