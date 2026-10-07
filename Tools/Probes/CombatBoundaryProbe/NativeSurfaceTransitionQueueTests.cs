using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSurfaceTransitionQueueTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native surface queue: "+label);}
        var queue=new Sys4NativeSurfaceTransitionQueue();var prepared=new List<int>();
        foreach(var key in new[]{int.MaxValue,0,-1,int.MinValue})
            queue.Enqueue(key,73,11,2,21,3,40,80,prepared.Add);
        Check(queue.OrderedCommands.Select(c=>c.Key).SequenceEqual(new[]{int.MinValue,-1,0,int.MaxValue}),"signed command-tree order");
        Check(prepared.SequenceEqual(new[]{73,73,73,73})&&queue.Count==4,"target preparation for each write");
        var initial=queue.Visit(0,0);
        Check(initial.Start4==0,"zero clock preserves native sentinel");
        var started=queue.Visit(0,100);
        Check(started.Start4==100&&queue.Visit(0,200).Start4==100,"first nonzero visit retained");
        Check(started.Surface10==73&&started.FirstA14==11&&started.CountA1C==2&&
            started.FirstB18==21&&started.CountB20==3&&started.Delay8==40&&started.DurationC==80,"exact eight operand field mapping");
        foreach(var clock in new uint[]{100,139,140,141,219})
            Check(queue.SamplePendingAfterTargetBegin(0,clock,0),"delay and strict endpoint pending "+clock);
        Check(!queue.SamplePendingAfterTargetBegin(0,220,0)&&queue.Visit(0,220).DurationC==0,"endpoint clears duration only");
        Check(queue.Count==4&&queue.Visit(0,300).Surface10==73,"completion retains command and surface");
        queue.Enqueue(0,74,-5,-6,7,8,-9,10,prepared.Add);
        var replaced=queue.Visit(0,0);
        Check(queue.Count==4&&prepared.Last()==74&&replaced.Start4==0&&replaced.Surface10==74&&
            replaced.FirstA14==-5&&replaced.CountA1C==-6&&replaced.FirstB18==7&&replaced.CountB20==8&&
            replaced.Delay8==-9&&replaced.DurationC==10,"same-key overwrite resets start and preserves signed operands");
        queue.Enqueue(5,80,1,1,2,1,10,20,prepared.Add);queue.Visit(5,100);
        Check(queue.SamplePendingAfterTargetBegin(5,101,2),"force must equal one, not merely nonzero");
        Check(!queue.SamplePendingAfterTargetBegin(5,101,1)&&queue.Visit(5,102).DurationC==0,"force one clears duration before endpoint");
        queue.Enqueue(6,80,1,1,2,1,int.MaxValue,2,prepared.Add);queue.Visit(6,1);
        Check(!queue.SamplePendingAfterTargetBegin(6,1,0),"signed wrapped endpoint comparison");
        queue.Enqueue(7,80,1,1,2,1,1,3,prepared.Add);queue.Visit(7,0xFFFFFFFEu);
        Check(queue.SamplePendingAfterTargetBegin(7,0xFFFFFFFFu,0)&&!queue.SamplePendingAfterTargetBegin(7,2,0),"signed clock across zero");
        var before=queue.OrderedCommands.ToArray();
        try{queue.Enqueue(7,81,0,0,0,0,0,0,_=>throw new InvalidOperationException("fixture preparation failure"));}
        catch(InvalidOperationException error)when(error.Message=="fixture preparation failure"){}
        Check(queue.OrderedCommands.SequenceEqual(before),"no command publication before target preparation returns");
        queue.Clear();Check(queue.Count==0&&!queue.OrderedCommands.Any(),"whole-tree clear");
        queue.Clear();Check(queue.Count==0,"repeated empty clear");
        File.WriteAllText(Path.Combine(output,"native-surface-transition-queue-tests.json"),JsonSerializer.Serialize(
            new{status="PASS",checks,scope="Reviewed type0 command fields, separate signed queue lifetime and timing control; no raster/shader, target allocation, dirty/manager or production activation"},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
