#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Whole wardrobe batch: native catalog/category and clothing buttons only.
internal sealed class CanonicalGalleryClothing704
{
 private readonly Sys4CanonicalBootstrapClient client;private readonly Action<Sys4InputSnapshot> input;private readonly Func<int> publications;private readonly Action<string> log;
 private int phase,categories,initial,visited,oldCategory,step,count,desired,hit,x,y,raw,published;private readonly HashSet<int> selected=new();
 internal bool Completed{get;private set;}
 internal CanonicalGalleryClothing704(Sys4CanonicalBootstrapClient client,Action<Sys4InputSnapshot> input,Func<int> publications,Action<string> log){this.client=client;this.input=input;this.publications=publications;this.log=log;}
 private Sys4Vm Vm=>client.Prepared.Core.Vm;
 private int L(uint k)=>Vm.TryGetLocalInteger(k,out var v)?v:0;
 private void Check(bool ok,string why){if(!ok)throw new InvalidOperationException("Clothing704 phase="+phase+": "+why);}
 private void Send(bool left=false,int wheel=0)=>input(new Sys4InputSnapshot(true,left,false,false,x,y,wheelDelta:wheel));
 internal void Observe(Sys4VmTrace t)
 {
  if(Completed)return;var g=client.Prepared.Gallery693!;
  if(phase==6){Send();raw=g.RawMouseSamples;phase=7;return;}
  if(t.ActiveScriptName!="CGMODE.BIN"||!CanonicalRoutePass570.IsAuthoredShortSleep(t,0x9D8)||client.Game.CanonicalWorkPending)return;
  Check(g.Guarded&&Vm.AudioState.SuppressVoicePresentationRequests,"retained presentation/voice quarantine");
  if(categories==0){categories=L(0x30FDA);initial=L(0x30FDB);Check(categories>0&&g.DevelopmentClothing704.Count>0,"live showcase catalog");}
  if(phase==7)
  {
   if(g.RawMouseSamples<=raw||L(0x30FDB)==oldCategory)return;
   if(visited==categories){Check(L(0x30FDB)==initial&&selected.SetEquals(g.DevelopmentClothing704),"all eligible clothing selected and category restored");log("Clothing704 all eligible outfits native selection/obtained restore/16-category cycle PASS outfits="+selected.Count+" categories="+categories);Completed=true;return;}
   phase=0;
  }
  if(phase==0)
  {
   count=L(0x30FEC);step=0;Check(count>=0&&count<=16,"authored clothing16 limit");
   for(uint i=0;i<count;i++){int id=L(0x30FDC+i);Check(g.DevelopmentClothing704.Contains(id)&&L(0x31053+i)==1,"every compatible clothing obtained marker restored");}
   log("Clothing704 category="+L(0x27C)+" outfits="+count+" restored availability PASS");phase=1;
  }
  if(phase==1)
  {
   if(step==count){visited++;oldCategory=L(0x30FDB);Send(wheel:-1);phase=6;return;}
   desired=(step+1)%count;hit=38+count-1-desired;
   // CGMODE27B8..28D0: hit38..53 maps count-1-(hit-38).
   //12E@B0C boundsL6, rectanglesL210, originsL10/L110.
   uint k=(uint)hit,b=210+k*4;
   int left=L(10+k)+L(b)-L(7),right=L(10+k)+L(b+1)-L(6),top=L(110+k)+L(b+2)-L(9),bottom=L(110+k)+L(b+3)-L(8);
   Check(left<=right&&top<=bottom,"authored clothing rectangle");x=left+(right-left)/2;y=top+(bottom-top)/2;Send();raw=g.RawMouseSamples;phase=2;return;
  }
  if(phase==2){if(g.RawMouseSamples<=raw||L(0x270)!=hit)return;Send(left:true);raw=g.RawMouseSamples;phase=3;return;}
  if(phase==3){if(g.RawMouseSamples<=raw||(L(5)&1)==0)return;Send();raw=g.RawMouseSamples;published=publications();phase=4;return;}
  if(phase==4){if(g.RawMouseSamples<=raw||L(0x30FED)!=desired||publications()<=published)return;int id=L(0x30FDC+(uint)desired);selected.Add(id);log("Clothing704 native selected item="+id+" category="+L(0x27C));step++;phase=1;}
 }
}
}
