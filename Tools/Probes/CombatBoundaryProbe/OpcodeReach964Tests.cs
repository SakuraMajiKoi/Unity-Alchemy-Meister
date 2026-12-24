using Kamidori.Runtime;
using Kamidori.Scripting;

// Which opcodes of the scripts that a loaded session can reach does the VM not
// implement? Every story is prepared once, as at its call; then each opcode of
// the prepared scripts is offered alone, with one authored operand form, to a
// bare VM: only an opcode without any handler ends as unsupported. Handlers
// may still refuse single operand forms or states; this list does not show that.
internal static class OpcodeReach964Tests
{
    internal static void Run(string root,string output)
    {
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save5"),5,(client,_)=>
        {
            var s=client.Session;var vm=s.Core.Vm;var before=s.Closure.Keys.ToHashSet();var clock=System.Diagnostics.Stopwatch.StartNew();
            int[] events=s.Adv!.EventScenarios946.OrderBy(x=>x).ToArray();int[] scenes=ReplaySceneCatalog.Read(vm,_=>true).SelectableEntries.Select(e=>e.SceneId).Distinct().OrderBy(x=>x).ToArray();
            foreach(int id in events.Concat(scenes))try{vm.ExternalScriptResolver!(id);}catch(Exception e)when(e is KeyNotFoundException or IOException or NotSupportedException or InvalidDataException or InvalidOperationException){Console.WriteLine("NOTPREPARED "+id+" "+e.GetType().Name+": "+e.Message);}
            var stories=events.Concat(scenes).ToHashSet();var uses=new SortedDictionary<uint,SortedSet<int>>();var sites=new Dictionary<uint,int>();var sample=new Dictionary<uint,Sys4Instruction>();
            foreach(var(id,script)in s.Closure)foreach(var i in script.Script.Instructions)
            {if(!uses.TryGetValue(i.Opcode,out var set))uses[i.Opcode]=set=new();set.Add(id);sites[i.Opcode]=sites.GetValueOrDefault(i.Opcode)+1;sample.TryAdd(i.Opcode,i);}
            Console.WriteLine($"REACH scripts={s.Closure.Count} beforeStories={before.Count} events={events.Length} scenes={scenes.Length} opcodes={uses.Count} seconds={clock.Elapsed.TotalSeconds:F1}");
            var missing=new List<uint>();var header=s.Closure.Values.First().Script.Header;
            static Sys4Script Single(Sys4Header header,Sys4Instruction i)
            {int next=60+4+8*i.ArgumentCount;return new(header,new[]{new Sys4Instruction(60,i.Opcode,"single",i.Arguments.ToArray()),new Sys4Instruction(next,2,"end",Array.Empty<Sys4Argument>())},next+4);}
            foreach(uint op in uses.Keys)
            {
                var bare=new Sys4Vm();bool none=false;
                try{bare.StartRootScript(Single(header,sample[op]),"OPCODE_"+op.ToString("X")+".BIN");none=bare.StepFrame(1).StopReason==Sys4VmStopReason.UnsupportedOpcode;}
                catch(Exception e)when(e is InvalidOperationException or NotSupportedException or ArgumentException or KeyNotFoundException or NullReferenceException or InvalidDataException or IndexOutOfRangeException){}
                if(none)missing.Add(op);
            }
            // A handler may need an owner of the session: the same question to the session's own VM, in the script that has the opcode.
            // The session is thrown away afterwards. 0x20F and 0x130 block; both have such an owner.
            var run=typeof(Sys4Vm).GetMethod("TryExecuteInstruction",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;var absent=new List<uint>();
            foreach(uint op in missing.Where(x=>x is not (0x20F or 0x130)))
            {
                var home=s.Closure[uses[op].Min()].Script;var call=new object?[]{home,sample[op],null,null};bool none=false;
                try{none=!(bool)run.Invoke(vm,call)!&&call[3]==null;}catch(System.Reflection.TargetInvocationException){}
                if(none)absent.Add(op);
            }
            Console.WriteLine("OWNER "+string.Join(",",missing.Except(absent).Select(x=>x.ToString("X"))));
            var calls=s.Closure.ToDictionary(p=>p.Key,p=>p.Value.Script.Instructions.Where(i=>i.Opcode==3&&i.ArgumentCount>0&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Where(s.Closure.ContainsKey).ToHashSet());
            var affected=new HashSet<int>();
            foreach(uint op in absent)
            {
                var direct=uses[op].Where(stories.Contains).OrderBy(x=>x).ToArray();var other=uses[op].Where(id=>!stories.Contains(id)).ToArray();
                var through=stories.Where(id=>calls.TryGetValue(id,out var c)&&c.Overlaps(other)).OrderBy(x=>x).ToArray();affected.UnionWith(direct);affected.UnionWith(through);
                Console.WriteLine($"MISSING {op:X} arity={sample[op].ArgumentCount} scripts={uses[op].Count} sites={sites[op]} stories={direct.Length}[{string.Join(",",direct)}] others=[{string.Join(",",other.Select(id=>s.Closure[id].LogicalId))}] storiesThroughOthers={through.Length}[{string.Join(",",through)}]");
            }
            Console.WriteLine("AFFECTED stories="+affected.Count+" of "+stories.Count(s.Closure.ContainsKey));
        });
        Console.WriteLine("PASS964_OPCODE_REACH");
    }
}
