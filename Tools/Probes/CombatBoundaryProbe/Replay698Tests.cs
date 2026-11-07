using System.Text.Json;
using Kamidori.Scripting;
internal static class Replay698Tests
{
 internal static void Run(string root,string output)
 {
  int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Replay698: "+why);}
  var policy=new Sys4ReplayPlaybackPolicy698();Check(!policy.Protected,"default off");
  bool refused=false;try{policy.Arm(1);}catch(InvalidOperationException){refused=true;}Check(refused&&!policy.Protected,"unverified scene refused before arm");
  policy.Arm(0x432E);Check(policy.Protected&&policy.Entries==1,"explicit first-scene arm");
  refused=false;try{policy.Arm(0x432E);}catch(InvalidOperationException){refused=true;}Check(refused&&policy.Entries==1,"nested/reused capability refused");
  policy.ReturnToMenu();Check(!policy.Protected&&policy.Returns==1,"clean menu release");policy.ReturnToMenu();Check(policy.Returns==1,"idle return idempotent");
  policy.Arm(0x432E);Check(policy.Entries==2,"repeat separate entry allowed");
  var vm=new Sys4Vm();vm.OpaqueNativePresentation698=()=>policy.Protected;
  // Deliberately invalid source/operand: protected producer must not evaluate it.
  var text=vm.ReadNativePresentation698(null!,default,out var error);Check(error==null&&text==Sys4Vm.ReplayOpaqueText698,"no original string lookup under origin");
  Check(vm.ReadNativePresentation698(null!,default,out error,ruby:true)==""&&error==null,"no original ruby read");Check(vm.OpaqueNativeTextReads698==2,"numeric-only presentation observations");
  Check(!new RegisteredSceneSafetyPolicy().Enabled,"general optional policy remains default off");
  File.WriteAllText(Path.Combine(output,"replay-policy.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic presentation-only policy/capability and original-string non-evaluation, not native rendering/state parity. Actual canonical full-owner integration separately required."},new JsonSerializerOptions{WriteIndented=true}));
 }
}
