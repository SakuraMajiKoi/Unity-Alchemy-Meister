"""Create isolated input-only navigation fixture beside immutable694 proof."""
from pathlib import Path
r=Path.cwd();s=r/'Ported Game/Assets/Scripts';p=s/'DevelopmentFixtures/CanonicalGallery694.cs'
t=p.read_text(encoding='utf-8').replace('CanonicalGallery694','CanonicalGallery695').replace('Gallery694','Gallery695').replace('GALLERY694','GALLERY695')
t=t.replace('private int firstResource,', 'private int navigation,initialPage,pageCount,initialCategory,categoryCount,navSample,panIndex,panBefore,panExpected,panCallback;private bool panReleased;\n private static readonly int[] PanActions={0,2,3,1};\n private int firstResource,')
t=t.replace('int action=-1)', 'int action=-1,int wheel=0)')
t=t.replace('false,x,y));','false,x,y,wheelDelta:wheel));')
t=t.replace('   fullPublication=publications();Send(action:4);stage=11;return;', '   if(!NavigateShell())return;\n   fullPublication=publications();Send(action:4);stage=11;return;')
t=t.replace('   if(stage==12){firstResource=resource;', '   if(stage==12&&!Pan())return;\n   if(stage==12){firstResource=resource;')
# Additional input-only stages; no global/local state injection.
at=' internal void Observe(Sys4VmTrace t)'
extra=''' private bool NavigateShell()
 {
  var raw=client.Prepared.Gallery693!.RawMouseSamples;
  if(navigation==0){initialPage=L(0x27F);pageCount=L(0x281);initialCategory=L(0x30FDB);categoryCount=L(0x30FDA);Require(pageCount>1&&categoryCount>1,"actual catalog supports page/category wrap");Send(action:3);navigation=1;return false;}
  if(navigation==1){if(L(0x27F)==initialPage)return false;Require(L(0x27F)==(initialPage+pageCount-1)%pageCount&&L(0x270)==3,"Left native previous page/column3");Send();navSample=raw;navigation=2;return false;}
  if(navigation==2){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(action:1);navigation=3;return false;}
  if(navigation==3){if(L(0x27F)!=initialPage)return false;Require(L(0x270)==0,"Right restores first page/column0");Events.Add("Gallery695 page Left/Right wrap PASS count="+pageCount);Send();navSample=raw;navigation=4;return false;}
  if(navigation==4){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:1);navigation=5;return false;}
  if(navigation==5){Send();navigation=6;return false;}
  if(navigation==6){if(L(0x30FDB)==initialCategory)return false;Require(L(0x30FDB)==(initialCategory+categoryCount-1)%categoryCount,"wheel previous-category wrap");navSample=raw;navigation=7;return false;}
  if(navigation==7){if(raw<=navSample||client.Game.CanonicalWorkPending)return false;Send(wheel:-1);navigation=8;return false;}
  if(navigation==8){Send();navigation=9;return false;}
  if(navigation==9){if(L(0x30FDB)!=initialCategory||client.Game.CanonicalWorkPending)return false;Events.Add("Gallery695 wheel category backward/forward PASS count="+categoryCount);Send();navSample=raw;navigation=10;return false;}
  return raw>navSample&&L(0x270)==0&&!client.Game.CanonicalWorkPending;
 }
 private bool Pan()
 {
  if(panIndex==PanActions.Length)return true;
  int action=PanActions[panIndex];uint cell=action==0||action==2?0x286u:0x285u;
  if(panCallback==0)
  {
   panBefore=L(cell);int bound=Math.Min(0,(cell==0x285?1024:576)-L(cell==0x285?0x264u:0x265u));
   panExpected=action==0||action==3?Math.Min(panBefore+4,0):Math.Max(panBefore-4,bound);
   Send(action:action);panCallback=Vm.TimerState.CallbackDispatchCount+1;panReleased=false;return false;
  }
  if(!panReleased)
  {
   if(Vm.TimerState.CallbackDispatchCount<panCallback)return false;
   Send();panReleased=true;navSample=client.Prepared.Gallery693!.RawMouseSamples;return false;
  }
  if(client.Prepared.Gallery693!.RawMouseSamples<=navSample||client.Game.CanonicalWorkPending)return false;
  Require(L(cell)==panExpected,"native pan action="+action+" before="+panBefore+" actual="+L(cell)+" expected="+panExpected);
  Events.Add("Gallery695 pan action="+action+" delta="+(L(cell)-panBefore)+" bounds PASS");panIndex++;panCallback=0;return false;
 }
'''
assert at in t;t=t.replace(at,extra+at)
p=s/'DevelopmentFixtures/CanonicalGallery695.cs';assert not p.exists();p.write_text(t,encoding='utf-8')
p=s/'Sys4CanonicalFieldDevelopment.cs';t=p.read_text(encoding='utf-8').replace('private static CanonicalGallery694? gallery694;', 'private static CanonicalGallery695? gallery695;\n    private static CanonicalGallery694? gallery694;')
t=t.replace('and not "galleryviewer")','and not "galleryviewer" and not "gallerynavigation")').replace('roomTest689=="galleryviewer")&&!galleryDevelopment693','roomTest689=="galleryviewer"||roomTest689=="gallerynavigation")&&!galleryDevelopment693')
at='        if(roomTest689=="galleryviewer"&&(gallery694!=null'
block='''        if(roomTest689=="gallerynavigation"&&(gallery695!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(gallery695==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");gallery695=new CanonicalGallery695(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,device,message=>UnityEngine.Debug.Log(message));}
            gallery695.Observe(trace);
            if(gallery695.Completed){if(reportDirectory.Length!=0)WriteEvents("gallery695-events.txt",gallery695.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_GALLERY695_READY; local ROOM input; no protected exports");}
            return;
        }
'''
assert at in t;t=t.replace(at,block+at);p.write_text(t,encoding='utf-8')
