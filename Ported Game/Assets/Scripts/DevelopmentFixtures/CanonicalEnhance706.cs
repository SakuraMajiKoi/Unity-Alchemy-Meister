#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Opt-in native-input integration. Reads canonical state for independent assertions;
// never writes money, inventory, grid flags, skills, script PCs or save files.
internal sealed class CanonicalEnhance706:IDisposable
{
 private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Action<string> capture;private readonly Func<int> publications;private readonly Action<Sys4VmTrace> messages;private readonly RouteTrace trace;
 private readonly Action<Sys4Script,Sys4Instruction> observer;private readonly Func<Sys4Script,string> name;
 private RouteTableClick? click;private int phase,passes,mesPasses,rightPasses,initialCloth,characters,characterVisits,outfitVisits,purchases,skillChecks,optionsChecks,priceChecks,gemChecks;
 private int target,purchaseCloth,beforeMoney,expectedPrice,optionNode,optionBefore,optionChoice,gem,gemBefore,gemAssigned,gemMoney;private int[] point={0,0},beforeStock=Array.Empty<int>(),beforeFlags=Array.Empty<int>();
 private int published=-1,completionResets;private string presented="";private readonly HashSet<int> catalog=new();
 internal bool Completed{get;private set;}internal readonly List<string> Events=new();internal Action<string>? Logged;
 internal CanonicalEnhance706(Sys4Vm vm,Action<Sys4InputSnapshot> input,Action<string> capture,Func<int> publications,Func<Sys4Script,string> name,Action<Sys4VmTrace> messages)
 {
  this.vm=vm;this.input=input;this.capture=capture;this.publications=publications;this.name=name;this.messages=messages;trace=new RouteTrace(vm);
  observer=(s,i)=>{if(i.Opcode==0x20C){presented=name(s);published=publications();}};vm.ManagedInstruction+=observer;
 }
 private int L(uint a)=>vm.TryGetLocalInteger(a,out var v)?v:0;private int G(uint a)=>vm.TryGetGlobalInteger(a,out var v)?v:0;
 private int Cloth=>G(0x2D2846);private int Flags(int n)=>G(0x82100+(uint)Cloth*225+(uint)n);
 private int Cell(int n)=>G(0x3A092A+(uint)(2*(n/15)+2)*33+(uint)(2*(n%15)+2));
 private int LocalGrid(uint bank,int n)=>L(bank+(uint)(n/15+1)*17+(uint)(n%15+1));
 private void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Enhance706 "+why);}
 private void Event(string s){Events.Add(s);Logged?.Invoke(s);}
 private bool Idle(Sys4VmTrace t,string script,int pc)=>t.ActiveScriptName==script&&CanonicalRoutePass570.IsAuthoredShortSleep(t,pc)&&presented==script&&publications()>published&&!vm.NativeHostCallbackActive&&!vm.TimerState.HasYieldRequest&&!vm.TimerState.NativeSleepPending&&!vm.TimerState.NativeShortSleepPending;
 private void Click(int id,string owner="ENHANCE.BIN")
 {
  var next=owner=="ENHANCE.BIN"?CanonicalWorkshop674.Point(L,id,1,5,1005,1255,0):CanonicalWorkshop674.Point(L,id,1,5,405,505,0);
  if(next.SequenceEqual(point))next[0]++;point=next;click=new RouteTableClick("Enhance706 "+owner+" entry"+id,point,id,1,input);click.Step(vm,trace,passes);Event("click "+owner+" entry="+id);
 }
 private void Right(){var down=++rightPasses%24>=8&&rightPasses%24<16;input(new Sys4InputSnapshot(true,false,down,false,point[0],point[1]));}
 private IEnumerable<int> Neighbors(int n)
 {
  int x=n%15,y=n/15;foreach(var d in new[]{(-1,0),(1,0),(0,-1),(0,1)})
  {int nx=x+d.Item1,ny=y+d.Item2;if(nx<0||ny<0||nx>=15||ny>=15)continue;var other=ny*15+nx;if(Cell(other)==0)continue;
   if(G(0x3A092A+(uint)(2*y+2+d.Item2)*33+(uint)(2*x+2+d.Item1))!=0)yield return other;}
 }
 private int[] Prices()
 {
  var cost=Enumerable.Repeat(int.MaxValue,225).ToArray();var done=new bool[225];var start=G(0xF1E10+(uint)Cloth);Require(start>=0&&start<225,"origin range");cost[start]=0;int b=Enumerable.Range(0,225).Count(n=>(Flags(n)&1)!=0)*100;
  for(int k=0;k<225;k++)
  {
   int u=-1;for(int n=0;n<225;n++)if(!done[n]&&cost[n]!=int.MaxValue&&(u<0||cost[n]<cost[u]))u=n;if(u<0)break;done[u]=true;if((Flags(u)&1)==0)continue;
   foreach(int v in Neighbors(u)){int code=Cell(v),fee=code>100?G(0x3A0FB9+(uint)(code-100)):0;if((Flags(v)&1)!=0)fee/=10;int candidate=checked(cost[u]+b+fee);if(candidate<cost[v])cost[v]=candidate;}
  }
  return cost;
 }
 private void CheckPrices()
 {
  var costs=Prices();int start=G(0xF1E10+(uint)Cloth),count=0;
  for(int n=0;n<225;n++)if(n!=start&&Cell(n)!=0&&costs[n]!=int.MaxValue){Require(LocalGrid(0x24D3,n)==costs[n],"distance price node="+n+" expected="+costs[n]+" actual="+LocalGrid(0x24D3,n));count++;}
  priceChecks+=count;Event("independent distance map PASS cloth="+Cloth+" compared="+count+" unlocked="+Enumerable.Range(0,225).Count(n=>(Flags(n)&1)!=0));
 }
 private void RememberCatalog()
 {
  Require(Cloth>0&&G(0x2DD428+(uint)Cloth)==2,"catalog clothing type");Require(G(0x7EA4F+(uint)Cloth)>0,"catalog ownership");
  catalog.Add(Cloth);Event("catalog cloth="+Cloth+" owner="+L(0x2284)+" outfits="+L(0x2153+(uint)L(0x2284))+" unlocked="+Enumerable.Range(0,225).Count(n=>(Flags(n)&1)!=0)+" marker="+G(0xF1E10+(uint)Cloth));CheckPrices();
 }
 internal void Begin(Sys4VmTrace t)
 {
  Require(t.ActiveScriptName=="ENHANCE.BIN","must begin at confirmed native board");initialCloth=Cloth;characters=L(0x227F);Require(characters>0&&characters<=100,"bounded character catalog");Event("begin native interaction catalog characters="+characters+" money="+G(0x7EA39)+" playthrough="+G(0x320D));
  // The entry fixture already proved a completed first-Present publication.
  presented="ENHANCE.BIN";published=publications()-1;
 }
 private void BeginPurchase(int n)
 {
  target=n;purchaseCloth=Cloth;expectedPrice=LocalGrid(0x24D3,n);beforeMoney=G(0x7EA39);beforeStock=Enumerable.Range(0,2000).Select(i=>G(0x7EA4F+(uint)i)).ToArray();beforeFlags=Enumerable.Range(0,225).Select(Flags).ToArray();
  Require(expectedPrice>0,"positive next price");Event("purchase begin node="+n+" code="+Cell(n)+" price="+expectedPrice+" money="+beforeMoney);phase=11;Click(13+n);
 }
 private bool MaterialAvailable(int n)
 {
  int template=Cell(n)-100;if(template<=0)return false;
  for(uint k=0;k<2;k++){int id=G(0x3A0FD7+(uint)template*4+k),q=G(0x3A104F+(uint)template*4+k);if(id!=0&&G(0x7EA4F+(uint)id)<q)return false;}return true;
 }
 private int NextPurchase()
 {
  var distance=Enumerable.Repeat(10000,225).ToArray();var queue=new Queue<int>();
  for(int n=0;n<225;n++)if(Cell(n)==126&&(Flags(n)&1)==0){distance[n]=0;queue.Enqueue(n);}
  while(queue.Count>0){int n=queue.Dequeue();foreach(int v in Neighbors(n))if(distance[v]>distance[n]+1){distance[v]=distance[n]+1;queue.Enqueue(v);}}
  return Enumerable.Range(0,225).Where(n=>Cell(n)>100&&LocalGrid(0x2290,n)==1&&MaterialAvailable(n)&&LocalGrid(0x24D3,n)<=G(0x7EA39)).OrderBy(n=>gemChecks==0?distance[n]:0).ThenBy(n=>LocalGrid(0x24D3,n)).DefaultIfEmpty(-1).First();
 }
 private void CheckPurchase()
 {
  Require(Cloth==purchaseCloth,"purchase cloth preserved");Require(G(0x7EA39)==beforeMoney-expectedPrice,"exact price debit");int template=Cell(target)-100;var expected=(int[])beforeStock.Clone();
  for(uint k=0;k<2;k++){int id=G(0x3A0FD7+(uint)template*4+k);if(id!=0)expected[id]-=G(0x3A104F+(uint)template*4+k);}
  for(uint i=0;i<2000;i++)Require(G(0x7EA4F+i)==expected[i],"stock conservation item="+i);
  bool full=Enumerable.Range(0,225).All(n=>Cell(n)==0||(Flags(n)&1)!=0);int expectedMarker=full?Enumerable.Range(0,225).Single(n=>Cell(n)==100):target;
  Require((Flags(target)&1)!=0&&G(0xF1E10+(uint)Cloth)==expectedMarker,"purchase unlocked and authored final/start marker");
  if(full){completionResets++;Event("completed board native start return PASS marker="+expectedMarker);}
  var learned=Neighbors(target).Where(n=>Cell(n)<0&&(beforeFlags[n]&1)==0).ToArray();
  foreach(int n in learned){int skill=-Cell(n),owner=L(0x221B+(uint)L(0x2280));Require((Flags(n)&1)!=0&&G(0x65B01+(uint)owner*1000+(uint)skill)==1&&G(0xF6483+(uint)skill)==1,"permanent skill/discovery="+skill);skillChecks++;}
  for(int n=0;n<225;n++)if(n!=target&&!learned.Contains(n))Require(Flags(n)==beforeFlags[n],"unrelated node unchanged="+n);
  purchases++;Event("purchase PASS node="+target+" exactDebit="+expectedPrice+" learned="+learned.Length+" money="+G(0x7EA39));if(!full)CheckPrices();
 }
 internal void Step(Sys4VmTrace t)
 {
  if(Completed)return;messages(t);
  if(Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||Sys4CanonicalMovieStack.IsBlockedHostPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
  if(++passes>200000)throw new InvalidOperationException("Enhance706 bounded route stalled phase="+phase+" script="+t.ActiveScriptName+" offset="+t.StopByteOffset.ToString("X"));
  if(t.ActiveScriptName=="MES.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0x1548)){var down=++mesPasses%24>=8&&mesPasses%24<16;input(new Sys4InputSnapshot(true,down,false,false,point[0],point[1]));return;}mesPasses=0;
  if(click!=null){click.Step(vm,trace,passes);if(click.Complete)click=null;return;}
  bool board=Idle(t,"ENHANCE.BIN",0x17C4),options=Idle(t,"SELSEWUP.BIN",0x57C),select=Idle(t,"SELGEM.BIN",0x594);
  if(phase==0&&board){RememberCatalog();outfitVisits=1;phase=1;Click(7);return;}
  if(phase==1&&board)
  {
   int count=L(0x2153+(uint)L(0x2284));if(outfitVisits<count){RememberCatalog();outfitVisits++;Click(7);return;}
   characterVisits++;if(characterVisits<characters){phase=0;Click(5);return;}phase=2;Click(5);return;
  }
  if(phase==2&&board){Require(Cloth==initialCloth,"full catalog returns initial cloth");Event("catalog/page cycles PASS uniqueClothes="+catalog.Count);phase=3;Click(8);return;}
  if(phase==3&&select){Event("clothing selector PASS entries="+L(0));capture("enhance706-clothing-selector");phase=4;Right();return;}
  if(phase==4&&select){Right();return;}
  if(phase==4&&board){Require(Cloth==initialCloth,"selector cancel preserves clothing");Event("clothing cancel PASS");phase=10;return;}
  if(phase==10&&board)
  {
   if(purchases>=80||NextPurchase()<0){Require(purchases>=2,"at least two reachable purchases");Require(optionsChecks>0,"option interaction exercised");Require(skillChecks>0,"permanent skill unlock reached");Require(gemChecks>0,"gem round trip reached");capture("enhance706-progress");Event("Enhance706 interactions PASS clothes="+catalog.Count+" purchases="+purchases+" priceCells="+priceChecks+" skills="+skillChecks+" optionChecks="+optionsChecks+" gemChecks="+gemChecks+" remainingLocked="+Enumerable.Range(0,225).Count(n=>Cell(n)>100&&(Flags(n)&1)==0));Completed=true;Dispose();return;}
   BeginPurchase(NextPurchase());return;
  }
  if(phase==11&&board)
  {
   CheckPurchase();if(optionsChecks==0){optionNode=target;optionBefore=Flags(target);gemMoney=G(0x7EA39);phase=20;Click(13+target);return;}
   if(G(0x2A9B88)>0&&gemChecks==0){gemMoney=G(0x7EA39);phase=30;Click(9);return;}phase=10;return;
  }
  if(phase==20&&options){Require(G(0x3A0E8C)==optionNode,"option dialog node");optionChoice=0;phase=21;Click(2,"SELSEWUP.BIN");return;}
  if(phase==21&&options){Require(Flags(optionNode)==(optionBefore^(1<<16)),"option deactivation bit");Require(G(0x7EA39)==gemMoney,"option free");optionsChecks++;phase=22;Click(2,"SELSEWUP.BIN");return;}
  if(phase==22&&options){Require(Flags(optionNode)==optionBefore,"option activation restored");Require(G(0x7EA39)==gemMoney,"reactivation free");optionsChecks++;int template=Cell(optionNode)-100;if(G(0x320D)==0&&G(0x3A0F41+(uint)template*3+1)!=0){phase=24;Click(3,"SELSEWUP.BIN");return;}phase=23;Right();return;}
  if(phase==24&&options){Require(Flags(optionNode)==optionBefore&&G(0x7EA39)==gemMoney,"run1 second active choice refused without cost");optionsChecks++;Event("run1 native option capacity rejection PASS");phase=23;Right();return;}
  if(phase==23&&options){Right();return;}
  if(phase==23&&board){Event("node options toggle/return PASS");phase=10;return;}
  if(phase==30&&select)
  {
   // SELGEM inventory rows are native list entries; choose an authored positive stock gem.
   gem=0;for(int id=271;id<=292;id++)if(G(0x7EA4F+(uint)id)>0){gem=id;break;}Require(gem!=0,"available gem inventory");
   Event("gem selector ready desired="+gem+" entries="+L(0));capture("enhance706-gem-selector");phase=31;Right();return;
  }
  if(phase==31&&select){Right();return;}
  if(phase==31&&board){Require(G(0xEFED0+(uint)Cloth*4)==0&&G(0x7EA39)==gemMoney,"gem cancel preserves socket/money");Event("gem selector cancel PASS");phase=32;Click(9);return;}
  if(phase==32&&select)
  {
   int row=-1;for(int n=0;n<L(0x40F);n++){int id=L(0x410+(uint)(L(0x40D)*18+n));if(id>0&&G(0x2DD428+(uint)id)==6&&G(0x7EA4F+(uint)id)>0){row=n;gem=id;break;}}
   Require(row>=0,"native selector has owned gem row");gemBefore=G(0x7EA4F+(uint)gem);gemAssigned=G(0x318D48+(uint)gem);phase=33;Click(4+row,"SELGEM.BIN");return;
  }
  if(phase==33&&board)
  {Require(G(0xEFED0+(uint)Cloth*4)==gem&&G(0x7EA4F+(uint)gem)==gemBefore-1&&G(0x318D48+(uint)gem)==gemAssigned+1&&G(0x7EA39)==gemMoney,"gem insertion conservation");Event("gem insertion PASS item="+gem);capture("enhance706-inserted-gem");phase=34;Click(9);return;}
  if(phase==34&&board)
  {Require(G(0xEFED0+(uint)Cloth*4)==0&&G(0x7EA4F+(uint)gem)==gemBefore&&G(0x318D48+(uint)gem)==gemAssigned&&G(0x7EA39)==gemMoney,"gem removal conservation");gemChecks++;Event("gem insertion/removal conservation PASS item="+gem);phase=10;return;}
 }
 public void Dispose(){trace.Detach();vm.ManagedInstruction-=observer;}
}
}
