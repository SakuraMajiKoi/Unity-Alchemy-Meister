using System.Reflection;
using Kamidori.Scripting;
using System.Text.Json;
internal static class VisualNovel679HistoryTests
{
 internal static void Run(string output)
 {
  int checks=0;void C(bool ok,string why){checks++;if(!ok)throw new Exception("History679: "+why);}
  var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var registry=new Sys4NativeRecordRegistry(manager);
  registry.Surfaces.InitializeFreshNativeOwnership();var owner=new Sys4NativeAdvLayouts(registry.Surfaces,1,1,1,vm.NativeReadText764);
  C(owner.QueryHistory(0)==(-1,-1),"empty history query");
  //Explicit synthetic raw storage; no game strings or hidden graphics owners.
  owner.AddTextHistory(1,1,0,0,0,0,22,1,0,0,0,"A");
  owner.AddHistoryMetadata(1,0x20000000,11,2);owner.AddHistoryMetadata(1,0x20000000,22,2);
  owner.AddHistoryMetadata(1,0x40000000,30,0);owner.AddHistoryMetadata(1,0x40000000,40,1);
  owner.AddHistoryMetadata(2,0x20000001,99,2);
  owner.AddTextHistory(4,1,0,0,0,0,22,1,0,0,0,"B");
  C(owner.QueryHistoryMetadata(0,2)==(true,22),"last metadata match wins within group");
  C(owner.QueryHistoryMetadata(5,2)==(true,99),"first record processed before next boundary");
  C(owner.QueryHistoryMetadata(0,3)==(false,0),"missing metadata selector");
  C(owner.QueryHistoryVoice(0)==(40,1)&&owner.QueryHistoryVoice(5)==(-1,-1),"last voice match and group boundary");
  foreach(var start in new[]{-1,int.MinValue,7,int.MaxValue})
  {C(owner.QueryHistoryMetadata(start,2)==(false,0),"invalid metadata start");C(owner.QueryHistoryVoice(start)==(-1,-1),"invalid voice start");}
  FieldInfo F(string name)=>typeof(Sys4NativeAdvLayouts).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!;
  var groups=(List<(int Slot,int RecordIndex)>)F("history").GetValue(owner)!;
  groups.AddRange(new[]{(1,0),(1,0),(2,5),(3,5),(4,6)});F("cursorKnown").SetValue(owner,true);
  F("historyCursor").SetValue(owner,2);
  C(owner.QueryHistory(0)==(2,5)&&owner.QueryHistory(int.MinValue)==(2,5),"zero and wrapped negative delta preserve current group");
  C(owner.QueryHistory(-1)==(1,0)&&owner.ReadHistoryCursor()==2,"reverse skips duplicate record indexes without mutating cursor");
  C(owner.QueryHistory(1)==(-1,-1),"forward rejects last-group sentinel after duplicate");
  F("historyCursor").SetValue(owner,0);C(owner.QueryHistory(1)==(2,5),"forward skips duplicate current group");
  C(owner.QueryHistory(-1)==(-1,-1),"reverse refuses reference record zero");
  C(owner.TextHistoryCount==7&&owner.HistoryCount==5,"queries preserve vectors");
  File.WriteAllText(Path.Combine(output,"history-result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic numeric D24/D34/D70 storage against native query branch cases; no rendered history or player acceptance"}));
  Console.WriteLine("VN679 history queries PASS checks="+checks);
 }
}
