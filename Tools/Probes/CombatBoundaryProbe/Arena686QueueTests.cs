using System.Text.Json;
using Kamidori.Scripting;

internal static class Arena686QueueTests
{
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception("Arena686 queue: "+label);}
        var manager=new Sys4NativeGraphicsWaitState();var queue=new Sys4NativeSurfaceTransitionQueue(manager);
        int[] Aim(int key)=>new[]{key,14,70010,23,100,512,204,0,512,204,100,500};
        queue.Enqueue(7,15,1,2,3,4,5,6,_=>{});queue.Enqueue251(Aim(-3),_=>{});queue.PrepareKeyTraversal();
        Check(queue.Count==2&&queue.PreparedKeys.SequenceEqual(new[]{-3,7}),"type0/type3 share signed tree");
        queue.Enqueue251(Aim(7),_=>Check(queue.OrderedCommands.Last().Type3==null,"target callback precedes replacement"));queue.PrepareKeyTraversal();
        Check(queue.Count==2&&queue.OrderedCommands.All(c=>c.Type3!=null),"251 replaces223 by key");
        var payload=queue.OrderedCommands.Last().Type3!;payload.Start4=100;
        queue.Enqueue251(Aim(7),_=>{});
        Check(ReferenceEquals(payload,queue.OrderedCommands.Last().Type3)&&payload.Start4==0,"251 replacement edits same payload/reset start");
        queue.Enqueue(7,15,1,2,3,4,5,6,_=>{});
        Check(queue.Count==2&&queue.OrderedCommands.Last().Type3==null,"223 replaces251 by key");
        var rejected=false;
        try{queue.Enqueue251(Aim(7),_=>throw new NotSupportedException("prepared target refused"));}catch(NotSupportedException){rejected=true;}
        Check(rejected&&queue.OrderedCommands.Last().Type3==null,"failed target preparation leaves command unchanged");
        using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
        rejected=false;try{queue.WriteWorkspaceState(writer,manager,10);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&stream.Length==0,"type3 capture rejects before writing header");
        queue.Clear();queue.EnableType3();
        rejected=false;try{queue.WriteWorkspaceState(writer,manager,10);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&stream.Length==0,"new profile capture refuses even when queue empty");
        var model=new Sys4NativeQueueType3();var c=model.Produce251(Aim(1));
        var first=Sys4NativeQueueType3.TickSingle24(c,40000,false);
        Check(!first.Complete&&first.Length==120&&first.CenterX==512&&first.CenterY==204,"authored negative pre-delay progress is not clamped");
        Check(Sys4NativeQueueType3.TickSingle24(c,40100,false).Length==100,"delay endpoint");
        Check(Sys4NativeQueueType3.TickSingle24(c,40101,false).Length==99,"nonintegral positive output truncates");
        Check(Sys4NativeQueueType3.TickSingle24(c,40350,false).Length==50,"midpoint");
        var end=Sys4NativeQueueType3.TickSingle24(c,40600,false);
        Check(end.Complete&&end.Length==0&&c.DurationC==0,"completion chooses exact endpoint");
        c=model.Produce251(Aim(1));Check(Sys4NativeQueueType3.TickSingle24(c,40000,true).Complete,"force completion");
        using(var fixture=JsonDocument.Parse(File.ReadAllText(Path.Combine(root,"Doc/Game Systems/Opcodes/type3-timing-codex-6421ea9d96784c8d88981cbfdf45c615/result.json"))))
        foreach(var row in fixture.RootElement.GetProperty("samples").EnumerateArray())
        {
            c=model.Produce251(Aim(1));
            c.Start4=unchecked((int)row.GetProperty("start").GetInt64());c.Delay8=unchecked((int)row.GetProperty("delay").GetInt64());c.DurationC=unchecked((int)row.GetProperty("duration").GetInt64());
            int[] starts={128,-128,256,0},ends={0,128,128,128};
            for(var i=0;i<4;i++){c.Start40[i]=starts[i];c.End50[i]=ends[i];}
            var sample=Sys4NativeQueueType3.TickSingle24(c,unchecked((uint)row.GetProperty("now").GetInt64()),row.GetProperty("force").GetInt32()==1);
            var expected=row.GetProperty("result");
            Check(new[]{sample.Length,sample.CenterX,sample.CenterY,sample.Angle}.SequenceEqual(expected.GetProperty("output").EnumerateArray().Select(x=>x.GetInt32())),"retained native instruction projection output");
            Check(sample.Complete==expected.GetProperty("completion").GetBoolean()&&c.DurationC==unchecked((int)expected.GetProperty("duration_after").GetInt64()),"retained signed-wrap/force/retirement projection");
        }
        queue.Enqueue251(Aim(8),_=>{});queue.Clear();Check(queue.Count==0,"224 clears mixed tree");
        File.WriteAllText(Path.Combine(output,"queue686.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Shared tree collisions/preparation/retirement, fail-closed persistence and conditional PC24 finite authored AIM values; not original FP/GPU/pixel acceptance"}));
        Console.WriteLine("Arena686 queue checks="+checks);
    }
}
