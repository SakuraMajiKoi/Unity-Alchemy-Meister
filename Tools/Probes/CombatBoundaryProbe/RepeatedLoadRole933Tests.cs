using System.Text.Json;
using Kamidori.Runtime;
internal static class RepeatedLoadRole933Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Repeat933: "+why);}
        string[] allowed={Sys4CanonicalRepeatedLoadRequest933.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual","--canonical-original-workshop873"};
        Check(Sys4CanonicalRepeatedLoadRequest933.Read(allowed),"explicit persistent user role");
        Check(!Sys4CanonicalRepeatedLoadRequest933.Read(Array.Empty<string>()),"default unchanged");
        foreach(string required in allowed.Skip(1))
        {bool refused=false;try{Sys4CanonicalRepeatedLoadRequest933.Read(allowed.Where(a=>a!=required).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"missing profile refuses");}
        foreach(string forbidden in new[]{"--canonical-title-restore836-startup-test","--canonical-title-restore836-legacy-repro","--canonical-original-story897","--user-original-story-presentation899","--canonical-original-map837","--canonical-original-field855","--canonical-diagnostic-quiet","--registered-scene-safety",Sys4CanonicalSecondLoadRequest932.Flag,"--canonical-restore-preferences922","--canonical-restore-message-preference930","--canonical-workshop919-effects","--canonical-field-report","-batchmode","-nographics"})
        {bool refused=false;try{Sys4CanonicalRepeatedLoadRequest933.Read(allowed.Append(forbidden).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"diagnostic/foreign role refuses");}
        File.WriteAllText(Path.Combine(output,"repeat-role933.json"),JsonSerializer.Serialize(new{status="PASS_STRICT_MANUAL_ROLE_ONLY",checks,scope="Pure flag selection/refusals;no user profile executed,physical input/rendering/native/lifetime/writer/restart acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS933 explicit manual role/refusals:{checks}checks;physical input acceptance remains mandatory");
    }
}
