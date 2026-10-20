using Kamidori.Runtime.Fixtures;
using System.Text.Json;
internal static class DevelopmentReveal651Tests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception("DevelopmentReveal651: "+why);}
        void Reject(Action a,string why){bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var edges=new List<bool>();var driver=new CanonicalDevelopmentReveal651(edges.Add);
        driver.Observe("native-message-wait-pending",0x72,1,0,0xC0000000,0);Check(edges.Count==0,"message acknowledgment remains separate");
        driver.Observe("native-timed-text-pending",0x6E,1,0,0x20000000,0);Check(edges.SequenceEqual(new[]{true})&&driver.AwaitingCompletion,"native pending queues one ordinary click");
        for(var i=0;i<100;i++)driver.Observe("native-timed-text-pending",0x6E,1,0,0x20000000,0);
        Check(edges.Count==1&&driver.Clicks==1,"polls cannot repeat queued edge");
        Reject(()=>driver.Observe("native-message-wait-requested",0x72,1,0,0,0),"unacknowledged edge cannot cross wait");
        Reject(()=>driver.Observe("native-timed-text-click-completed",0x6E,1,0,0,0),"native completion latch required");
        Reject(()=>driver.Observe("native-timed-text-click-completed",0x6E,1,1,0x20000000,0),"native reveal flag must clear");
        driver.Observe("native-timed-text-click-completed",0x6E,1,1,0,0);Check(!driver.AwaitingCompletion&&driver.Completions==1&&edges.SequenceEqual(new[]{true,false}),"release only after verified native completion");
        driver.Observe("native-timed-text-completed",0x6E,2,1,0,0);Check(edges.Count==2,"latched automatic completion needs no extra edge");
        driver.Observe("native-message-wait-requested",0x72,2,0,0xC0000000,0);Check(edges.Count==2,"authored wait resets latch without synthetic acknowledgment");
        driver.Observe("native-timed-text-pending",0x196,3,0,0x20000000,0);driver.Observe("native-timed-text-click-completed",0x196,3,1,0,0);
        Check(driver.Clicks==2&&driver.Completions==2&&edges.SequenceEqual(new[]{true,false,true,false}),"ruby timed text uses same ordinary native click");
        foreach(var wrong in new[]{(op:0x72u,show:4,latch:0,flags:0x20000000u,binding:0),(0x6Eu,0,0,0x20000000u,0),(0x6Eu,4,1,0x20000000u,0),(0x6Eu,4,0,0u,0),(0x6Eu,4,0,0x20000000u,1)})
            Reject(()=>driver.Observe("native-timed-text-pending",wrong.Item1,wrong.Item2,wrong.Item3,wrong.Item4,wrong.Item5),"unproved pending contract refused");
        Check(edges.Count==4,"refusals never enqueue input");
        File.WriteAllText(Path.Combine(output,"development-reveal651.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic input-controller contract only; native operation inherited from retained523 repeated47check fixture; route equivalence/rendered performance pending"}));
        Console.WriteLine("PASS "+checks+" development reveal controller checks");
    }
}
