using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 668 append support: native 0x143 mounted-slot queue (Doc/Game Systems/Opcodes/AppendAutorunQueue.md) on the existing native host
// callback FIFO, real $n$AUTORUN execution from the mounted VFS (stage catalog rows 301 etc.), namespaced numeric resolution and the
// registered-source guard for append namespaces. Registered scenes are refused before resolution; no protected payload is read.
internal static class AppendAutorun668Tests
{
    internal static void Run(string root,string output)
    {
        var checks=0;var facts=new Dictionary<string,object?>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Append668: "+name);}
        bool Refused(Action a){try{a();return false;}catch(Exception e) when (e is Sys4CanonicalRegisteredSources.AdmissionFailure or FileNotFoundException or NotSupportedException){return true;}}
        string data=Path.Combine(root,"Ported Game/Original Game"),mods=Path.Combine(root,"Ported Game/Mods"),remaster=Path.Combine(root,"Ported Game/Remaster");
        var flat=new LegacyGameVfs(data,mods,remaster);var appends=LegacyGameVfs.WithBuiltInAppends(data,mods,remaster);
        var header=Sys4Header.Parse(flat.ReadAllBytes("BTL.BIN"));
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        // Root: 0x143, mov G7=10, end. Each synthetic autorun ns records its dispatch order in G[200+ns] from counter G300.
        Sys4Script Root()=>new(header,new[]{new Sys4Instruction(60,0x143,"queue",Array.Empty<Sys4Argument>()),
            new Sys4Instruction(64,0x55,"mov",new[]{G(7),L(10)}),new Sys4Instruction(84,2,"end",Array.Empty<Sys4Argument>())},88);
        Sys4Script Autorun(int ns)=>new(header,new[]{new Sys4Instruction(60,0x55,"mov",new[]{G((uint)(200+ns)),G(300)}),
            new Sys4Instruction(80,0x50,"add",new[]{G(300),G(300),L(1)}),new Sys4Instruction(108,2,"end",Array.Empty<Sys4Argument>())},112);
        Sys4Vm Make(Func<int,Sys4ResolvedScript> resolver,IReadOnlyList<int> mounted,Sys4Script? root=null)
        {
            var vm=new Sys4Vm();vm.StartRootScript(root??Root(),"INIT2.BIN");
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            vm.AttachNativeInputHost(clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)));
            vm.ExternalScriptResolver=resolver;vm.NativeMountedAppendNamespaces=()=>mounted;return vm;
        }
        Sys4VmTrace RunToEnd(Sys4Vm vm){Sys4VmTrace t;var n=0;do{t=vm.StepFrame(200000);n++;}while(t.StopReason==Sys4VmStopReason.StepLimit&&n<200);return t;}
        int Global(Sys4Vm vm,uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:int.MinValue;
        {
            var order=new List<int>();
            var vm=Make(id=>{order.Add(id);return new Sys4ResolvedScript(id,$"AUTORUN{id>>24}.BIN",Autorun(id>>24));},new[]{1,2,3});
            var t=RunToEnd(vm);
            Check(t.StopReason==Sys4VmStopReason.Completed,"synthetic INIT2 completes: "+t.StopReason+" "+t.StopLabel);
            Check(order.SequenceEqual(new[]{0x01000000,0x02000000,0x03000000}),"0x143 queues selector<<24 ascending, one record0 per mounted slot");
            Check(Global(vm,201)==0&&Global(vm,202)==1&&Global(vm,203)==2&&Global(vm,300)==3,"FIFO: each -10 return releases the next autorun");
            Check(Global(vm,7)==10&&vm.NativeAppendAutorunsQueued==3&&!vm.NativeHostCallbackActive&&vm.NativeHostCallbackQueueCount==0,"INIT2 resumes after the last autorun");
            Check(vm.NativeHostCallbackActivationCount==3&&vm.ModuleHandleFlushCount==1,"three activations, one 0x143");
        }
        {
            var vm=Make(_=>throw new Exception("no autorun expected"),Array.Empty<int>());
            var t=RunToEnd(vm);
            Check(t.StopReason==Sys4VmStopReason.Completed&&Global(vm,7)==10&&vm.NativeHostCallbackActivationCount==0&&vm.NativeAppendAutorunsQueued==0,"no mount queues nothing and continues");
        }
        {
            var vm=Make(id=>new Sys4ResolvedScript(id,"A.BIN",Autorun(id>>24)),new[]{1,2});vm.NativeHostField635D8=1;
            vm.StepFrame(2);
            Check(!vm.NativeHostCallbackActive&&vm.NativeHostCallbackQueueCount==2&&Global(vm,7)==10,"635D8 gate: batch stays queued, caller continues");
            vm.NativeHostField635D8=0;Check(vm.TryDispatchNativeHostCallback(out _)&&vm.NativeHostCallbackActive,"later explicit dispatch starts the first queued autorun");
        }
        {
            var vm=Make(id=>new Sys4ResolvedScript(id,"A.BIN",Autorun(1)),new[]{128});
            var t=vm.StepFrame(5);
            Check(t.StopReason==Sys4VmStopReason.InvalidOperand||t.StopLabel.Contains("negative"),"selector>=128 (negative record) refused");
        }
        // Namespaced numeric resolution (resolver 0044EAB0).
        Check(appends.MountedAppendNamespaces.SequenceEqual(new[]{1,2,3})&&flat.MountedAppendNamespaces.Count==0,"built-in mounts 1..3; flat VFS mounts none");
        Check(appends.ResolveNumeric(0x01000000).LogicalId.Equals("$1$AUTORUN.BIN",StringComparison.OrdinalIgnoreCase)&&appends.GetNumericLogicalId(0x03000000).Equals("$3$AUTORUN.BIN",StringComparison.OrdinalIgnoreCase),"ns<<24 is $n$AUTORUN");
        Check(Refused(()=>flat.ResolveNumeric(0x01000000)),"flat VFS refuses namespaced IDs");
        Check(appends.ResolveNumeric(17735).LogicalId==flat.ResolveNumeric(17735).LogicalId&&appends.ResolveNumeric(17735).ReadAllBytes().SequenceEqual(flat.ResolveNumeric(17735).ReadAllBytes()),"base ordinal FIELD identical with and without appends");
        // Real autoruns, executed from the mounted VFS through the native queue.
        {
            var cache=new Dictionary<int,Sys4ResolvedScript>();
            Sys4ResolvedScript Resolve(int id){if(!cache.TryGetValue(id,out var r))cache[id]=r=Sys4CanonicalScriptClosure.ReadInput(id,appends);return r;}
            var vm=Make(Resolve,appends.MountedAppendNamespaces);
            var t=RunToEnd(vm);
            Check(t.StopReason==Sys4VmStopReason.Completed&&Global(vm,7)==10,"real autoruns complete and INIT2 resumes: "+t.StopReason+" "+t.StopLabel);
            Check(Global(vm,0x141134+301)==16&&Global(vm,0x14151C+301)==11,"APPEND01 registers stage 301 = labyrinth16 floor11 (DEBUGMAP2 target)");
            Check(Global(vm,0x141134+452)==24&&Global(vm,0x14151C+452)==2&&Global(vm,0x141134+651)==34,"APPEND02/03 stage rows 452, 651");
            Check(Global(vm,0x3D42E1)==0x01000234&&Global(vm,0x3D42E2)==0x02000118&&Global(vm,0x3D42E3)==0x03000252,"per-namespace STINIT table 3D42E0[ns]");
            facts["appendFlags3D401F"]=Global(vm,0x3D401F);Check(Global(vm,0x3D401F)>0,"each autorun bit-sets 3D401F (VM 0x135 semantics)");
            facts["scriptsExecuted"]=cache.Count;facts["namespacedScripts"]=cache.Keys.Count(k=>(unchecked((uint)k)>>24)!=0);
        }
        // Registered-source admission with mounted appends.
        {
            var admission=Sys4CanonicalRegisteredSources.Read(appends);var guarded=admission.Guard(appends);
            Check(admission.MountedNamespaces.OrderBy(x=>x).SequenceEqual(new[]{1,2,3}),"admission records mounts");
            var registeredAppend=new List<int>();
            foreach(var ns in new[]{1,2,3})for(var local=0;local<4096;local++)
            {
                var id=(ns<<24)|local;string name;try{name=appends.GetNumericLogicalId(id);}catch(FileNotFoundException){break;}
                if(!admission.CanPrepareCold(id))registeredAppend.Add(id);
            }
            Check(registeredAppend.Count!=0,"append registry contributes namespaced scene IDs");
            Check(registeredAppend.All(id=>admission.IsRegistered(id)&&guarded.ResolveNumeric(id).LogicalId==guarded.Resolve(appends.GetNumericLogicalId(id)).LogicalId),"every registered append scene is admitted by ID and by name (user decision 2026-12-24)");
            Check(guarded.ResolveNumeric(0x01000234).LogicalId.Equals("$1$STINIT.BIN",StringComparison.OrdinalIgnoreCase),"unregistered append data script admitted");
            facts["registeredAppendScenes"]=registeredAppend.Count;
            var flatAdmission=Sys4CanonicalRegisteredSources.Read(flat);var flatGuard=flatAdmission.Guard(flat);
            Check(Refused(()=>flatGuard.Resolve("$1$STINIT.BIN"))&&Refused(()=>flatGuard.ResolveNumeric(0x01000234)),"without mounts every append name/ID stays refused");
        }
        File.WriteAllText(Path.Combine(output,"append668.json"),JsonSerializer.Serialize(new{status="PASS",checks,facts,
            scope="Synthetic native 0x143 queue order/gate/refusal on the native host FIFO; real $n$AUTORUN execution in isolation (no INIT2/route); VFS namespaced resolution; registered-source guard. No Unity, no route, no protected payload read."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("append668 PASS checks="+checks+" "+JsonSerializer.Serialize(facts));
    }
}
