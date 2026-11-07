using System.Text.Json;
using Kamidori.Runtime;
internal static class SharedMenuRequest926Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("Shared926 role: "+why);}
        var required=new[]{"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-shared-startup767-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report"};
        string[] valid=required.Append(Sys4CanonicalSharedMenuRequest926.Flag).ToArray();
        Check(!Sys4CanonicalSharedMenuRequest926.Read(Array.Empty<string>()),"default inactive");Check(Sys4CanonicalSharedMenuRequest926.Read(valid),"strict guarded role");
        foreach(string missing in required)
        {bool refused=false;try{Sys4CanonicalSharedMenuRequest926.Read(valid.Where(a=>a!=missing).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"missing "+missing);}
        foreach(string conflicting in new[]{"--canonical-user-room-presentation700","--canonical-original-field855","--canonical-original-map837","--canonical-original-story897","--canonical-restore-preferences922","--canonical-workshop919-effects","--canonical-title-extra688-test","-batchmode","-nographics"})
        {bool refused=false;try{Sys4CanonicalSharedMenuRequest926.Read(valid.Append(conflicting).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"conflicting "+conflicting);}
        File.WriteAllText(Path.Combine(output,"shared-menu-role926.json"),JsonSerializer.Serialize(new{status="PASS_EXCLUSIVE_GUARDED_SHARED_MENU_ROLE",checks,scope="Pure opt-in role/refusal checks;no game/scene/frame/native/eligibility acceptance."}));
        Console.WriteLine("PASS shared926role:"+checks+"checks");
    }
}
