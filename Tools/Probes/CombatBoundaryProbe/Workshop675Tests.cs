using Kamidori.Scripting;
using System.Text.Json;
internal static class Workshop675Tests
{
 internal static void Run(string output)
 {
  Directory.CreateDirectory(output);var states=Path.Combine(output,"isolated-states");int checks=0;
  void C(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
  void Refuse(Action action,string why){try{action();}catch(Exception e)when(e is IOException or ArgumentException or InvalidDataException){checks++;return;}throw new Exception("Accepted "+why);}
  var vm=new Sys4Vm();vm.SetGlobalInteger(42,7);vm.SetCurrentDataInteger(55,9);
  var first=vm.WorkshopOutcome675();C(Sys4WorkshopRecipe675.Differences(first,vm.WorkshopOutcome675()).Length==0,"unchanged owner capture stable");
  Sys4WorkshopRecipe675.Write(states,"baseline",first);var read=Sys4WorkshopRecipe675.Read(states,"baseline");C(Sys4WorkshopRecipe675.Differences(first,read).Length==0,"recipe roundtrip exact");
  Refuse(()=>Sys4WorkshopRecipe675.Write(states,"baseline",first),"overwrite");
  foreach(var slot in new[]{"../escape","a/b","a\\b","x:y",".","", "space name"})Refuse(()=>Sys4WorkshopRecipe675.Admit(states,slot),"path "+slot);
  vm.SetCurrentDataInteger(55,10);C(Sys4WorkshopRecipe675.Differences(first,vm.WorkshopOutcome675()).Contains("currentData"),"currentdata mismatch found");
  vm.SetGlobalInteger(42,8);var changed=vm.WorkshopOutcome675();C(Sys4WorkshopRecipe675.Differences(first,changed).Contains("valueOwners"),"owner mismatch found");
  vm.SetRandomSeed(10);C(Sys4WorkshopRecipe675.Differences(changed,vm.WorkshopOutcome675()).Contains("rng"),"rng mismatch found");
  var queues=(Queue<int>?[])typeof(Sys4Vm).GetField("_nativeIntegerQueues",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(vm)!;
  var noQueue=vm.WorkshopOutcome675();queues[0]=new Queue<int>();var emptyQueue=vm.WorkshopOutcome675();C(Sys4WorkshopRecipe675.Differences(noQueue,emptyQueue).Contains("integerQueues"),"absent vs initialized-empty queue differ");
  queues[0]=new Queue<int>(new[]{1,2});var ordered=vm.WorkshopOutcome675();queues[0]=new Queue<int>(new[]{2,1});C(Sys4WorkshopRecipe675.Differences(ordered,vm.WorkshopOutcome675()).Contains("integerQueues"),"queue content/order difference found");
  var branches=(Dictionary<string,int>)typeof(Sys4Vm).GetField("_namedBranchOffsets",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(vm)!;
  var unregistered=vm.WorkshopOutcome675();branches.Add("synthetic-test",42);C(Sys4WorkshopRecipe675.Differences(unregistered,vm.WorkshopOutcome675()).Contains("branchesAndCallbacks"),"named branch registration difference found");
  var bad=Path.Combine(states,"bad.wds");File.WriteAllText(bad,Sys4WorkshopRecipe675.Header+"\n"+Sys4WorkshopRecipe675.Recipe+"\na\t1\na\t2\n");Refuse(()=>Sys4WorkshopRecipe675.Read(states,"bad"),"duplicate key");
  File.WriteAllText(Path.Combine(states,"version.wds"),"unsupported\n");Refuse(()=>Sys4WorkshopRecipe675.Read(states,"version"),"version");
  File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Recipe schema/path/no-overwrite/refusal and opaque owner-currentdata-RNG fingerprints; no native save or live owner replacement"},new JsonSerializerOptions{WriteIndented=true}));Console.WriteLine("Workshop675 PASS checks="+checks);
 }
}
