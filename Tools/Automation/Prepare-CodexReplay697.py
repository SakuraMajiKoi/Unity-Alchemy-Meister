from pathlib import Path
import json
r=Path.cwd();a=r/'Tools/Artifacts/Room697';a.mkdir()
def change(path,old,new):
 p=r/path;s=p.read_text(encoding='utf-8');assert s.count(old)==1,(path,old);p.write_text(s.replace(old,new),encoding='utf-8')
p=r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay697.cs';assert not p.exists()
s=(r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay696.cs').read_text(encoding='utf-8').replace('CanonicalReplay696','CanonicalReplay697').replace('Replay696','Replay697').replace('client.Prepared.Replay697','client.Prepared.Replay696').replace('REPLAY696_STAGE','REPLAY697_STAGE')
s=s.replace('private int stage,last=', 'private readonly Sys4NativeDeviceInput device;private int navigation,navSample,initialPage,pageCount,initialCategory,categoryCount,visited;\n private int stage,last=')
s=s.replace('Func<int> publications,Action<string> log)', 'Func<int> publications,Sys4NativeDeviceInput device,Action<string> log)')
s=s.replace('this.client=client;this.input=input;', 'this.device=device;this.client=client;this.input=input;')
s=s.replace('private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}', '''private void Send(bool left=false,bool right=false,int action=-1,int wheel=0)
 {
  callback=Vm.TimerState.CallbackDispatchCount;int key=-1;for(int k=0;k<256;k++)if(action>=0&&device.VirtualKeyBinding(k)==action){key=k;break;}
  Require(action<0||key>=0,"native action has authored virtual-key binding");device.CaptureVirtualKeyLevels(k=>k==key);if(key>=0)device.QueueKeyDown(key,false);
  input(new Sys4InputSnapshot(true,left,right,false,x,y,wheelDelta:wheel));
 }
 private bool Navigate()
 {
  var raw=client.Prepared.Replay696!.RawMouseSamples;
  if(navigation==0){initialPage=L(0x152);pageCount=L(0x154);initialCategory=L(0x552);categoryCount=L(0x551);Require(pageCount>1&&categoryCount>1,"catalog admits page/category wrap");Send(action:3);navigation=1;return false;}
  if(navigation==1){if(L(0x152)==initialPage)return false;Require(L(0x152)==(initialPage+pageCount-1)%pageCount,"authored previous-page wrap");Send();navSample=raw;navigation=2;return false;}
  if(navigation==2){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(action:1);navigation=3;return false;}
  if(navigation==3){if(L(0x152)!=initialPage)return false;Events.Add("Replay697 Left/Right page wrap PASS count="+pageCount);Send();navSample=raw;navigation=4;return false;}
  if(navigation==4){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=5;return false;}
  if(navigation==6)
  {
   int expected=(initialCategory+categoryCount-((visited+1)%categoryCount))%categoryCount;
   if(L(0x552)!=expected||client.Game.CanonicalWorkPending||raw<=navSample)return false;
   Require(L(0x152)==0&&L(0x154)>0,"category rebuild resets to valid first page");
   Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Replay696!.Guarded,"retained category origin/voice");
   Events.Add("Replay697 category index="+L(0x552)+" pages="+L(0x154)+" rebuilt under retained guard");visited++;
   if(visited<categoryCount){Send();navSample=raw;navigation=4;return false;}
   Events.Add("Replay697 all-category backward cycle PASS count="+categoryCount);Send();navSample=raw;navigation=7;return false;
  }
  if(navigation==7){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:-1);navigation=8;return false;}
  if(navigation==9){if(L(0x552)!=(initialCategory+1)%categoryCount||client.Game.CanonicalWorkPending||raw<=navSample)return false;Send();navSample=raw;navigation=10;return false;}
  if(navigation==10){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=11;return false;}
  if(navigation==12){if(L(0x552)!=initialCategory||client.Game.CanonicalWorkPending||raw<=navSample)return false;Events.Add("Replay697 wheel both directions and initial category restored PASS");Send();return true;}
  return false;
 }''')
s=s.replace('Require(t.StopReason is', 'if(stage==10&&(navigation==5||navigation==8||navigation==11)){Send();navigation++;return;}\n  Require(t.StopReason is')
s=s.replace('Events.Add("Replay697 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");Send(right:true);stage=4;return;', '''Events.Add("Replay697 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");
   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);
   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;
   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;
   Send();neutralCallback=guard.RawMouseSamples;stage=10;return;''')
s=s.replace('if(stage==4){', '''if(stage==10){if(!Idle("HMODE.BIN",0x75C)||guard.RawMouseSamples<=neutralCallback||client.Game.CanonicalWorkPending)return;if(!Navigate())return;Send(right:true);stage=4;return;}
  if(stage==4){''')
p.write_text(s,encoding='utf-8')
path='Ported Game/Assets/Scripts/Sys4CanonicalFieldDevelopment.cs'
change(path,'private static bool replayDevelopment696;','private static CanonicalReplay697? replay697;\n    private static bool replayDevelopment696;')
change(path,'and not "replayshell")','and not "replayshell" and not "replaynavigation")')
change(path,'if(roomTest689=="replayshell"&&!replayDevelopment696)','if((roomTest689=="replayshell"||roomTest689=="replaynavigation")&&!replayDevelopment696)')
start='        if(roomTest689=="replayshell"&&(replay696!=null||'
p=r/path;s=p.read_text(encoding='utf-8');at=s.index(start);end=s.index('        if(roomTest689=="gallerynavigation"',at);block=s[at:end]
new=block.replace('"replayshell"','"replaynavigation"').replace('replay696','replay697').replace('CanonicalReplay696','CanonicalReplay697').replace('replay697-events.txt','replay697-events.txt').replace('CANONICAL_REPLAY696_READY','CANONICAL_REPLAY697_READY').replace('Publication.PublishedFrames,message=>','Publication.PublishedFrames,device,message=>')
p.write_text(s[:at]+new+block+s[end:],encoding='utf-8')
doc='''# Canonical Replay navigation697

User confirms696A initial Replay shell/right return (2026-10-24). Registered scene playback stays refused. Bounded audit: canonical RegisteredSources refuses both numeric and logical scene aliases before resolution; legacy optional RegisteredSceneSafetyPolicy filters the legacy projection, whereas canonical native ADV consumes sealed prepared packets and canonical images require prepared leases. Removing admission alone would not provide black/voice-suppressed/ID-only canonical producers or preserve authored state. No source gate is weakened in697. Producer isolation is the next deeper Replay boundary.

Highest currently reachable transition: native Replay page/category controls under the existing shell guard, including sources absent from the initial page. New697 is input-only; runtime owner/preparation/guard contracts unchanged versus696A except diagnostic mode dispatch. HMODE matched SHA447735681384CA47FE2EB25D118552C62BCF1CAB1675D835D5ECB7D382E69F8F. Numeric evidence: previous/next category2350/23D8 wraps local552 modulo551; previous/next page2444/24C0 wraps local152 modulo154; page rebuild2AC8/2AE4 derives count from compact slots (eight per page); raw sample7B4. Left/Right handlers use authored even/odd tile selection; no guessed input bindings or coordinates. Existing numeric HMODE/ROOM evidence and native contracts in EushullyRoomCollection apply within their scope; Darkshade scenes analysis/table indexes are secondary and do not promote fidelity. No new native handler claim.

Before-run selection: one frozen697 build, actual navigation and normal Title admission. Reuse696A broad Gallery/Music/reset/Appendix evidence only if all production dependency C# identities match, with source delta reviewed. No repeat broad production-owner suite for diagnostic-only change. No collection captures, scene selection, text/voice export, physical/global input or focus changes. Every failure/slow frame retained; hard33ms/native/C3/loading2s open; no background playtester. Primary owns diagnostic integration and exact-player review; no new delegation/model/context/token/cost claim.
'''
(r/'Doc/EushullyRoom697.md').write_text(doc,encoding='utf-8')
print('PASS prepared input-only Replay697 navigation')
