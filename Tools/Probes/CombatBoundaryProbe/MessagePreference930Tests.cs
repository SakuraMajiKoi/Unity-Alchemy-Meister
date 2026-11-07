using System.Text.Json;
using Kamidori.Runtime;
internal static class MessagePreference930Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Message930role: "+why);}
        string[] allowed={Sys4CanonicalMessagePreference930.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-story897","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report","isolated-report-root"};
        Check(Sys4CanonicalMessagePreference930.Read(allowed),"exclusive guarded role");
        Check(!Sys4CanonicalMessagePreference930.Read(Array.Empty<string>()),"absent flag leaves default unchanged");
        foreach(string required in allowed.Skip(1).Where(a=>a.StartsWith("--")))
        {bool refused=false;try{Sys4CanonicalMessagePreference930.Read(allowed.Where(a=>a!=required).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"missing required guard/profile");}
        foreach(string forbidden in new[]{"--canonical-user-room-presentation700","--canonical-user-original-story-presentation899","--user-original-story-presentation899","--user-room-presentation700","--canonical-original-story888","--canonical-original-story911","--canonical-original-story916","--canonical-original-workshop873","--canonical-original-map837","--canonical-original-field855","--canonical-restore-preferences922","--canonical-shared-title926-test","-batchmode","-nographics"})
        {bool refused=false;try{Sys4CanonicalMessagePreference930.Read(allowed.Append(forbidden).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"foreign role refused");}
        Check(Sys4CanonicalMessagePreference930.Alpha==16,"existing882 admitted upper bound");
        File.WriteAllText(Path.Combine(output,"message-role930.json"),JsonSerializer.Serialize(new{status="PASS_EXCLUSIVE_GUARDED_MESSAGE_PREFERENCE_ROLE",checks,scope="Role/default/guard refusal only; actual supplied nondefault canonical caller preference and original66 load/firstframe/native getter/ordinary acknowledgement verified separately. No CONFIG mouse input,INI persistence,native global precedence or restart claim."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS930 strict guarded message-preference observation role:{checks}checks");
    }
}
