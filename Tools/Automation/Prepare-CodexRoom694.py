"""Create input-only viewer fixture beside immutable shell proof."""
from pathlib import Path
import json
r=Path.cwd();s=r/'Ported Game/Assets/Scripts'
p=s/'DevelopmentFixtures/CanonicalGallery693.cs';t=p.read_text(encoding='utf-8').replace('CanonicalGallery693','CanonicalGallery694').replace('Gallery693','Gallery694').replace('GALLERY693','GALLERY694')
t=t.replace('never\n// save/view collection pixels, extract words, sync audio or select an entry.','never\n// save/view collection pixels, extract words or synchronize voices.')
t=t.replace('private int stage,last=', 'private int firstResource,firstRow,fullPublication,fullSamples;private int stage,last=')
t=t.replace('client.Prepared.Gallery694','client.Prepared.Gallery693')
t=t.replace('private void Send(bool left=false,bool right=false)', 'private void Send(bool left=false,bool right=false,uint actions=0)')
t=t.replace('new Sys4InputSnapshot(true,left,right,false,x,y)', 'new Sys4InputSnapshot(true,left,right,false,x,y,actions,actions)')
t=t.replace('Gallery694 initial shell all16 opaque black centers PASS; numeric metadata only, no frame export");Send(right:true);stage=4;return;', 'Gallery694 initial shell all16 opaque black centers PASS; numeric metadata only, no frame export");\n   var first=client.Prepared.Core.Registry.RequireExisting(CollectionShellPresentationPolicy.EntryLayerBase);\n   x=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x24)))+(unchecked((int)first.Word(0x10))-unchecked((int)first.Word(8)))/2;\n   y=(int)BitConverter.Int32BitsToSingle(unchecked((int)first.Word(0x28)))+(unchecked((int)first.Word(0x14))-unchecked((int)first.Word(12)))/2;\n   neutralCallback=guard.RawMouseSamples;Send();stage=10;return;')
anchor='  if(stage==4)'
extra='''  if(stage==10)
  {
   if(!Idle("CGMODE.BIN",0x9D8)||guard.RawMouseSamples<=neutralCallback||L(0x270)!=0)return;
   Require(client.Prepared.Core.Registry.QueryActiveSource(0x9C4)>=0,"native first-cell highlight");
   Send(actions:1u<<4);stage=11;return;
  }
  if(stage==11)
  {
   // Full viewer's own C8(0) wait and native callback state, not a host timer.
   if(!Idle("CGMODE.BIN",0x4A84))return;
   Send();fullPublication=publications();fullSamples=guard.RawMouseSamples;stage=12;return;
  }
  if(stage==12||stage==15)
  {
   if(!Idle("CGMODE.BIN",0x4A84)||publications()<=fullPublication+2||guard.RawMouseSamples<=fullSamples||client.Game.CanonicalWorkPending)return;
   Require(guard.Guarded&&Vm.AudioState.SuppressVoicePresentationRequests,"viewer origin/voice retained");
   Require(client.Prepared.Core.Registry.QueryActiveSource(0x15F90)>=0,"authored full-display record");
   Require(Vm.TryGetGlobalInteger(0xFD41B,out var resource),"authored viewer resource");
   var row=L(0x283);var w=L(0x264);var h=L(0x265);
   Require(w>0&&h>0,"header dimensions reach native viewer");
   Require(L(0x285)>=Math.Min(0,1024-w)&&L(0x285)<=0&&L(0x286)>=Math.Min(0,576-h)&&L(0x286)<=0,"authored pan bounds");
   var bytes=new byte[1024*576*4];client.Prepared.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);
   var record=client.Prepared.Core.Registry.RequireExisting(0x15F90);
   var left=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x24)));
   var top=(int)BitConverter.Int32BitsToSingle(unchecked((int)record.Word(0x28)));
   var right=left+unchecked((int)record.Word(0x10))-unchecked((int)record.Word(8));
   var bottom=top+unchecked((int)record.Word(0x14))-unchecked((int)record.Word(12));
   var cx=(Math.Max(0,left)+Math.Min(1024,right))/2;var cy=(Math.Max(0,top)+Math.Min(576,bottom))/2;
   Require(cx>=0&&cx<1024&&cy>=0&&cy<576,"full visible intersection");var at=(cy*1024+cx)*4;
   Require(bytes[at]==0&&bytes[at+1]==0&&bytes[at+2]==0&&bytes[at+3]==255,"full viewer opaque black center");
   Events.Add("Gallery694 full viewer opaque PASS row="+row+" resource="+resource+" dimensions="+w+"x"+h);
   if(stage==12){firstResource=resource;firstRow=row;Send(actions:1u<<4);stage=13;return;}
   Require(resource!=firstResource||row!=firstRow,"Confirm advanced authored catalog entry");
   Send(right:true);stage=16;return;
  }
  if(stage==13)
  {
   if(t.ActiveScriptName!="CGMODE.BIN"||L(2)!=3)return;
   Send();stage=14;return;
  }
  if(stage==14)
  {
   if(!Idle("CGMODE.BIN",0x4A84))return;
   fullPublication=publications();fullSamples=guard.RawMouseSamples;stage=15;return;
  }
  if(stage==16)
  {
   if(!Idle("CGMODE.BIN",0x9D8)&&!(t.ActiveScriptName=="CGMODE.BIN"&&L(2)==4))return;
   Send();stage=17;return;
  }
  if(stage==17)
  {
   if(!Idle("CGMODE.BIN",0x9D8)||client.Game.CanonicalWorkPending)return;
   Require(client.Prepared.Core.Registry.QueryActiveSource(0x15F90)<0,"full viewer invalidated on native Cancel");
   Events.Add("Gallery694 Confirm next entry and Cancel to shell PASS");Send(right:true);stage=4;return;
  }
'''
t=t.replace(anchor,extra+anchor)
out=s/'DevelopmentFixtures/CanonicalGallery694.cs';assert not out.exists();out.write_text(t,encoding='utf-8')
p=s/'Sys4CanonicalFieldDevelopment.cs';t=p.read_text(encoding='utf-8')
t=t.replace('private static bool galleryDevelopment693;', 'private static CanonicalGallery694? gallery694;\n    private static bool galleryDevelopment693;')
t=t.replace('and not "gallery")','and not "gallery" and not "galleryviewer")')
t=t.replace('if(roomTest689=="gallery"&&!galleryDevelopment693)', 'if((roomTest689=="gallery"||roomTest689=="galleryviewer")&&!galleryDevelopment693)')
at='        if(roomTest689=="gallery"&&(gallery693!=null'
block='''        if(roomTest689=="galleryviewer"&&(gallery694!=null||trace.ActiveScriptName=="TITLE.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(trace,1052)))
        {
            if(gallery694==null){if(client.Game.CanonicalWorkPending||client.Prepared.Movies!.Runtime.HasPendingHostWork||prepared.Presenter.CurrentFrame==null)return;if(reportDirectory.Length!=0)Capture("title688");gallery694=new CanonicalGallery694(client,s=>staged=s,()=>prepared.Presenter.Publication.PublishedFrames,message=>UnityEngine.Debug.Log(message));}
            gallery694.Observe(trace);
            if(gallery694.Completed){if(reportDirectory.Length!=0)WriteEvents("gallery694-events.txt",gallery694.Events);HandOff(view,client.Prepared.Core.Vm,client.Prepared.Core.Vm.TimerState);UnityEngine.Debug.Log("CANONICAL_GALLERY694_READY; local ROOM input; no protected exports");}
            return;
        }
'''
assert at in t;t=t.replace(at,block+at);p.write_text(t,encoding='utf-8')
p=r/'Tools/Automation/Test-CodexRoom693.py';t=p.read_text(encoding='utf-8').replace('693','694').replace("('title','music','gallery','appendixtour')", "('title','music','gallery','galleryviewer','appendixtour')")
# Runtime guard retains693 identity, diagnostic fixture694 is separate.
t=t.replace("'--canonical-gallery694'", "'--canonical-gallery693'")
t=t.replace("if mode=='gallery'", "if mode in ('gallery','galleryviewer')")
t=t.replace("'gallery694-events.txt' if mode in ('gallery','galleryviewer')", "('gallery694-events.txt' if mode=='galleryviewer' else 'gallery693-events.txt') if mode in ('gallery','galleryviewer')")
t=t.replace("'CANONICAL_GALLERY694_READY' if mode in ('gallery','galleryviewer')", "('CANONICAL_GALLERY694_READY' if mode=='galleryviewer' else 'CANONICAL_GALLERY693_READY') if mode in ('gallery','galleryviewer')")
t=t.replace("'Gallery694 authored right cancel clean ROOM return PASS' if mode in ('gallery','galleryviewer')", "('Gallery694 authored right cancel clean ROOM return PASS' if mode=='galleryviewer' else 'Gallery693 authored right cancel clean ROOM return PASS') if mode in ('gallery','galleryviewer')")
(r/'Tools/Automation/Test-CodexRoom694.py').write_text(t,encoding='utf-8')
