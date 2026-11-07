using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class LoadCosts934Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Costs934: "+why);}
        bool Refused<T>(Action act) where T:Exception{try{act();return false;}catch(T){return true;}}
        long at=100;int reads=0;var cost=new Sys4CanonicalLoadCosts934(()=>{reads++;return at;},1000);
        Check(cost.Stages.Count==0&&reads==1,"fresh observer records no fabricated stage");
        at=125;cost.Record("images");at=181;cost.Record("fonts");
        Check(cost.Stages.Count==2&&cost.Stages[0].Name=="images"&&cost.Stages[1].Name=="fonts","source operation order retained");
        Check(cost.Stages[0].Milliseconds==25&&cost.Stages[0].TotalMilliseconds==25&&cost.Stages[1].Milliseconds==56&&cost.Stages[1].TotalMilliseconds==81,"independent wall stage deltas/totals");
        Check(Refused<ArgumentException>(()=>cost.Record(""))&&reads==3&&cost.Stages.Count==2,"invalid label refused before observation");
        at=180;Check(Refused<InvalidOperationException>(()=>cost.Record("backwards"))&&cost.Stages.Count==2,"nonmonotonic observer refused without partial record");
        Check(Refused<ArgumentOutOfRangeException>(()=>new Sys4CanonicalLoadCosts934(()=>0,0)),"invalid frequency refused");
        string[] allowed={Sys4CanonicalLoadCostRequest934.Flag,Sys4CanonicalSecondLoadRequest932.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report","isolated-root"};
        Check(Sys4CanonicalLoadCostRequest934.Read(allowed),"explicit guarded same-route profiler admitted");
        Check(!Sys4CanonicalLoadCostRequest934.Read(Array.Empty<string>()),"default unchanged");
        foreach(string missing in new[]{Sys4CanonicalSecondLoadRequest932.Flag,"--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-title-restore836-startup-test"})
            Check(Refused<ArgumentException>(()=>Sys4CanonicalLoadCostRequest934.Read(allowed.Where(a=>a!=missing).ToArray())),"missing role/guard refuses");
        Check(Refused<ArgumentException>(()=>Sys4CanonicalLoadCostRequest934.Read(allowed.Append(Sys4CanonicalRepeatedLoadRequest933.Flag).ToArray())),"manual user role cannot profile");
        Check(Refused<ArgumentNullException>(()=>Sys4CanonicalLoadCostRequest934.Read(null!)),"null arguments refuse");
        File.WriteAllText(Path.Combine(output,"load-cost934.json"),JsonSerializer.Serialize(new{status="PASS_STAGE_ORDER_DELTAS_AND_GUARDED_ROLE",checks,scope="Pure diagnostic observer and strict role checks only. No native clock/VM mutation or measured runtime/loading improvement established."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS934 stage order/deltas/refusals and strict guarded profile:{checks} checks");
    }
}
