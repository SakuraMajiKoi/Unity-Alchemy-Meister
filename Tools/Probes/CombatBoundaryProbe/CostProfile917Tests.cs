using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class CostProfile917Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("CostProfile917: "+why);}
        void Refuse(string[] args,int? mode,bool user=false){bool refused=false;try{Sys4CanonicalCostProfile917.Read(args,mode,user);}catch(ArgumentException){refused=true;}Check(refused,"unadmitted diagnostic role refused");}
        string[] common={Sys4VmFrameCostProbe902.Flag,"--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-field-report"};
        var map=common.Append("--canonical-original-map837").ToArray();
        var story=common.Concat(new[]{"--canonical-field-development","--canonical-title-development","--canonical-original-story897","--canonical-diagnostic-quiet",Sys4CanonicalStoryRequest916.Flag}).ToArray();
        Check(!Sys4CanonicalCostProfile917.Read(Array.Empty<string>(),1,false),"default disabled");
        Check(Sys4CanonicalCostProfile917.Read(map,2,false)&&Sys4CanonicalCostProfile917.Read(story,1,false),"existing guardedMap and pinned00successor roles admitted");
        Refuse(map,1);Refuse(story,2);Refuse(map,2,true);Refuse(story,1,true);
        Refuse(story.Append("--canonical-original-map837").ToArray(),1);
        Refuse(common.Concat(new[]{"--canonical-original-story897"}).ToArray(),1);
        foreach(string required in common.Skip(1)){Refuse(map.Where(x=>x!=required).ToArray(),2);Refuse(story.Where(x=>x!=required).ToArray(),1);}
        Refuse(story.Append(Sys4UserOriginalStoryPresentation899.Flag).ToArray(),1);
        File.WriteAllText(Path.Combine(output,"cost-profile917.json"),JsonSerializer.Serialize(new{status="PASS_EXCLUSIVE_GUARDED_COST_ROLES",checks,scope="Pure argument/mode/user/default refusal. No runtime/presentation/performance/native acceptance."}));
        Console.WriteLine($"PASS917 guarded diagnostic roles:{checks}checks");
    }
}
