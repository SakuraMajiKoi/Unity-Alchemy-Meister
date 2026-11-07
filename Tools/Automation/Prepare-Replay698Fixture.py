from pathlib import Path
r=Path.cwd();p=r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay698.cs';assert not p.exists()
s=(r/'Ported Game/Assets/Scripts/DevelopmentFixtures/CanonicalReplay696.cs').read_text(encoding='utf-8').replace('CanonicalReplay696','CanonicalReplay698').replace('Replay696','Replay698').replace('client.Prepared.Replay698','client.Prepared.Replay696').replace('REPLAY696_STAGE','REPLAY698_STAGE')
s=s.replace('private int stage,last=', 'private readonly Sys4NativeDeviceInput device;private int acknowledgements,ackBefore;private bool keyDown,checkedPublication;\n private int stage,last=')
s=s.replace('Func<int> publications,Action<string> log)','Func<int> publications,Sys4NativeDeviceInput device,Action<string> log)').replace('this.client=client;','this.device=device;this.client=client;')
s=s.replace('private void Send(bool left=false,bool right=false){callback=Vm.TimerState.CallbackDispatchCount;input(new Sys4InputSnapshot(true,left,right,false,x,y));}', '''private void Send(bool left=false,bool right=false,int action=-1)
 {
  callback=Vm.TimerState.CallbackDispatchCount;int key=-1;for(int k=0;k<256;k++)if(action>=0&&device.VirtualKeyBinding(k)==action){key=k;break;}
  Require(action<0||key>=0,"native action has authored virtual-key binding");device.CaptureVirtualKeyLevels(k=>k==key);if(key>=0)device.QueueKeyDown(key,false);
  input(new Sys4InputSnapshot(true,left,right,false,x,y));
 }''')
s=s.replace('  if(Vm.NativeHostCallbackActive', '''  var playback=client.Prepared.ReplayPlayback698??throw new InvalidOperationException("Replay producer protection absent");
  if(stage==11&&t.ActiveScriptId==Sys4ReplayPlaybackPolicy698.FirstScene)
  {
   Require(t.StopLabel=="external-call-yield:"+Sys4ReplayPlaybackPolicy698.FirstScene&&playback.SceneInstructions==0,"yield before first child opcode");
   Require(playback.Protected&&Vm.AudioState.SuppressVoicePresentationRequests&&playback.SourceReads==1,"guarded source/voice entry");
   Events.Add("Replay698 registered entry yielded before first opcode PASS");Send();stage=12;return;
  }
  if(stage==12)
  {
   if(keyDown&&Vm.NativeMessageWaitCompletions>ackBefore){Require(Vm.NativeMessageWaitCompletions==ackBefore+1,"one native acknowledgement per edge");acknowledgements++;Send();keyDown=false;}
   if(playback.Protected)
   {
    Require(Vm.AudioState.SuppressVoicePresentationRequests&&client.Prepared.Host.SuppressPhysicalRecords691?.Invoke()==true,"retained protected origin and physical exclusion");
    if(t.StopLabel=="native-message-wait-pending"&&!keyDown)
    {
     if(!checkedPublication)
     {
      Require(Vm.OpaqueNativeTextReads698>0&&playback.Captures>0,"production ID-only producer and black publication exercised");
      var black=new byte[1024*576*4];Require(playback.TryCapture(black),"same production pre-readback guard");
      for(int n=0;n<black.Length;n+=4)Require(black[n]==0&&black[n+1]==0&&black[n+2]==0&&black[n+3]==255,"opaque publication bytes");
      checkedPublication=true;Events.Add("Replay698 first native message ID-only/black publication/voice PASS");
     }
     ackBefore=Vm.NativeMessageWaitCompletions;Send(action:4);keyDown=true;
    }
   }
   else if(t.ActiveScriptName=="HMODE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x75C)&&!client.Game.CanonicalWorkPending)
   {
    Require(checkedPublication&&acknowledgements>1&&!keyDown&&playback.Policy.Returns==1,"authored scene completed with native input and released scene origin");
    Events.Add("Replay698 opaque native progression returned HMODE PASS acknowledgements="+acknowledgements+" instructions="+playback.SceneInstructions+" imagePreparations="+playback.ImagePreparations+" textReads="+Vm.OpaqueNativeTextReads698);
    Send(right:true);stage=4;return;
   }
  }
  if(Vm.NativeHostCallbackActive''')
s=s.replace('Events.Add("Replay698 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");Send(right:true);stage=4;return;', '''Events.Add("Replay698 initial shell all8 opaque black centers PASS; numeric metadata only, no frame export");
   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);
   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;
   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;
   Send();neutralCallback=guard.RawMouseSamples;stage=10;return;''')
s=s.replace('  if(stage==4){', '''  if(stage==10){if(!Idle("HMODE.BIN",0x75C)||guard.RawMouseSamples<=neutralCallback||L(0x143)!=0||client.Game.CanonicalWorkPending)return;Send(action:4);stage=11;return;}
  if(stage==4){''')
p.write_text(s,encoding='utf-8');print('PASS created input-only698 entry/progression/return fixture')
