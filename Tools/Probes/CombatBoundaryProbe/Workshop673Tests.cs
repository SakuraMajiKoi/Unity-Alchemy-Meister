using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class Workshop673Tests
{
 internal static void Run(string root,string output)
 {
  Directory.CreateDirectory(output);int checks=0;void C(bool ok,string s){checks++;if(!ok)throw new Exception("Workshop673: "+s);}
  var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
  var admission=Sys4CanonicalRegisteredSources.Read(raw);var vfs=admission.Guard(raw);
  var system=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
  C(Sys4CanonicalTownTransition673.TownResource(system,vfs)==17734,"authored town branch");
  Dictionary<int,Sys4ResolvedScript> Closure(bool town,bool workshop=false)
  {
   var cache=new Dictionary<int,Sys4ResolvedScript>();
   Sys4CanonicalScriptClosure.Prepare(new Sys4Vm(),vfs,system,cache,new(),new(),null,_=>null,new(){FollowInit2=true,PrepareSharedCanvas=true,PrepareTitleImages=true,DebugFieldScript=17742,PrepareTownTransition=town,PrepareWorkshopTransition=workshop,ColdScriptAllowed=admission.CanPrepareCold,ScriptAdmission=admission.DemandNumeric});
   return cache;
  }
  var old=Closure(false);C(!old.ContainsKey(17734),"baseline reproduces missing TOWN preparation");
  var ready=Closure(true);C(ready.ContainsKey(17734),"opt-in prepares TOWN");
  C(old.Keys.All(ready.ContainsKey),"existing closure retained");
  var home=Closure(true,true);
  C(!ready.ContainsKey(17736)&&home.ContainsKey(17736),"separate opt-in prepares authored Home branch");
  C(ready.Keys.All(home.ContainsKey),"town closure retained for Home");
  C(Sys4CanonicalWorkshopPreparation674.StudioResource(system,vfs)==17736,"authored Workshop Mode branch");
  C(Sys4CanonicalWorkshopPreparation674.PlanImages(home).OrderBy(x=>x).SequenceEqual(new[]{87,17479,17495,17497,17498,17564}),"Workshop Mode settlement and Sale literal image variants");
  File.WriteAllText(Path.Combine(output,"resource17497-candidates.json"),JsonSerializer.Serialize(new{logicalId=raw.GetNumericLogicalId(17497),instructions=home.Values.SelectMany(r=>r.Script.Instructions.Where(i=>i.Arguments.Any(a=>a.Type==0&&a.RawValue==17497)).Select(i=>new{script=r.LogicalId,offset=i.ByteOffset,opcode=i.Opcode,args=i.Arguments.Select(a=>new{type=a.Type,value=a.RawValue})}))},new JsonSerializerOptions{WriteIndented=true}));
  var studio=home[17736].Script;
  C(studio.TryGetInstruction(0x10C0,out var wait)&&wait.Opcode==0xC8&&wait.Argument(0).RawValue==1,"authored Studio interactive wait");
  C(home.Values.Single(x=>x.LogicalId=="DRAWSTUDIOLV.BIN").Script.TryGetInstruction(0x4D8,out var create)&&create.Opcode==0x1F8&&create.Arguments.Select(x=>x.RawValue).SequenceEqual(new uint[]{193,211,168,0}),"authored Studio status surface creation");
  var receipt=home.Values.Single(x=>x.LogicalId=="RECEIPT.BIN").Script;
  C(receipt.TryGetInstruction(0x2AC,out var rw)&&rw.Opcode==0xC8&&rw.Argument(0).RawValue==1,"receipt authored wait");
  C(receipt.TryGetInstruction(0x6C8,out var close)&&close.Opcode==0x55&&close.Argument(0).Type==9&&close.Argument(0).RawValue==7&&close.Argument(1).RawValue==1,"receipt close latch remains script-owned");
  var settlement=home.Values.Single(x=>x.LogicalId=="SHOWSETTLE.BIN").Script;
  C(settlement.TryGetInstruction(0x7FC,out var sw)&&sw.Opcode==0xC8&&sw.Argument(0).RawValue==1,"settlement authored acknowledgment wait");
  var workshop=home.Values.Single(x=>x.LogicalId=="STUDIO.BIN").Script;
  C(Sys4CanonicalScriptClosure.LiteralCall(workshop,0x2AF8)==17574,"Workshop command dispatches STUDIO3");
  var studio3=home.Values.Single(x=>x.LogicalId=="STUDIO3.BIN").Script;
  C(Sys4CanonicalScriptClosure.LiteralCall(studio3,0xB0)==17578&&Sys4CanonicalScriptClosure.LiteralCall(studio3,0xC8)==17579,"authored Sale and Synthesis child calls");
  var sale=home.Values.Single(x=>x.LogicalId=="SALE.BIN").Script;
  C(sale.TryGetInstruction(0xC2C,out var saleWait)&&saleWait.Opcode==0xC8,"Sale authored wait");
  C(sale.TryGetInstruction(0xD3C,out var saleHit)&&saleHit.Opcode==0x12E&&saleHit.Arguments.Select(x=>x.RawValue).SequenceEqual(new uint[]{1013,1,1005,1006,5,405,505,0}),"Sale native header geometry owners");
  var alchemy=home.Values.Single(x=>x.LogicalId=="ALCHEMY.BIN").Script;
  C(alchemy.TryGetInstruction(0xEE0,out var alchemyWait)&&alchemyWait.Opcode==0xC8,"Alchemy authored wait");
  C(alchemy.TryGetInstruction(0x2214,out var cancel)&&cancel.Opcode==0x51&&cancel.Arguments.Select(x=>x.RawValue).SequenceEqual(new uint[]{0xFD42F,0,1}),"Alchemy cancel writes authored selector minus1");
  var images=Sys4CanonicalTownTransition673.PlanImages(ready);
  C(images.Contains((17476,true)),"town divided control sheet");
  C(Enumerable.Range(17582,6).All(id=>images.Contains((id,false))),"six literal sheets");
  var field=ready[17735].Script;
  foreach(var lab in new[]{2,24})
  {
   var list=field.Instructions.Where(i=>i.ByteOffset>=0x32C84&&i.ByteOffset<0x32DB4).ToList();
   list.Add(new Sys4Instruction(0x32DB4,2,"synthetic end",Array.Empty<Sys4Argument>()));
   var script=new Sys4Script(field.Header,list,0x32DB8);var vm=new Sys4Vm();vm.StartRootScript(script,"bounded FIELD exit");
   vm.SetGlobalInteger(0,4);vm.SetGlobalInteger(0x428E,lab);vm.SetGlobalInteger(0x428C,0);
   var t=vm.StepFrame(1000);C(t.StopReason==Sys4VmStopReason.Completed,"bounded authored exit completed");
   C(vm.TryGetGlobalInteger(0,out var mode)&&mode==(lab==2?3:2),"town/map dispatch for labyrinth "+lab);
   C(vm.TryGetGlobalInteger(2,out var previous)&&previous==4,"previous Field Mode retained");
   if(lab==2)C(vm.TryGetGlobalInteger(0x3612,out var region)&&region==1,"authored town region1");
  }
  // Falsify fixture geometry against the VM's actual 0x12E resolver with nonzero asymmetric insets.
  var cells=new Dictionary<uint,int>{{10,3},{11,5},{12,7},{13,11},{20,20},{21,60},{22,30},{23,90},{30,100},{40,200},{50,1}};
  int Cell(uint n)=>cells.TryGetValue(n,out var value)?value:0;
  var point=Kamidori.Runtime.Fixtures.CanonicalWorkshop674.Point(Cell,0,10,20,30,40,50);
  var hitScript=new Sys4Script(field.Header,new[]{new Sys4Instruction(60,0x12E,"fixture hit test",new[]{new Sys4Argument(9,60),new Sys4Argument(9,10),new Sys4Argument(0,(uint)point[0]),new Sys4Argument(0,(uint)point[1]),new Sys4Argument(9,20),new Sys4Argument(9,30),new Sys4Argument(9,40),new Sys4Argument(0,1)}),new Sys4Instruction(128,2,"end",Array.Empty<Sys4Argument>())},132);
  var hitVm=new Sys4Vm();hitVm.StartRootScript(hitScript,"synthetic geometry oracle");foreach(var pair in cells)hitVm.SetLocalInteger(pair.Key,pair.Value);hitVm.SetLocalInteger(60,-1);
  C(hitVm.StepFrame(100).StopReason==Sys4VmStopReason.Completed,"native rectangle test completes");
  C(hitVm.TryGetLocalInteger(60,out var found)&&found==0,"fixture midpoint accepted by actual hit-test owner");
  var refused=false;try{Kamidori.Runtime.Fixtures.CanonicalWorkshop674.Point(Cell,1,10,20,30,40,50);}catch(InvalidOperationException){refused=true;}C(refused,"out-of-range fixture entry refused");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,baselineScripts=old.Count,preparedScripts=ready.Count,workshopScripts=home.Count,images=images.Count,scope="effective VFS closure and exact bounded FIELD route, no rendering/save adoption"},new JsonSerializerOptions{WriteIndented=true}));
  Console.WriteLine("Workshop673 PASS checks="+checks);
 }
}
