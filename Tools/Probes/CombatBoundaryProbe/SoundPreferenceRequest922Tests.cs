using System.Text.Json;
using Kamidori.Runtime;
internal static class SoundPreferenceRequest922Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Sound922role: "+why);}
        string[] allowed={Sys4CanonicalSoundPreferenceRequest922.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report","isolated-report-root"};
        Check(Sys4CanonicalSoundPreferenceRequest922.Read(allowed),"exclusive guarded role accepted");
        Check(!Sys4CanonicalSoundPreferenceRequest922.Read(Array.Empty<string>()),"default unchanged");
        foreach(var required in allowed.Skip(1).Where(a=>a.StartsWith("--")))
        {bool refused=false;try{Sys4CanonicalSoundPreferenceRequest922.Read(allowed.Where(a=>a!=required).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"missing guard/profile refused");}
        foreach(string forbidden in new[]{"--canonical-user-room-presentation700","--canonical-original-story897","--canonical-original-field855","--canonical-original-map837","--canonical-workshop919-effects","-batchmode","-nographics"})
        {bool refused=false;try{Sys4CanonicalSoundPreferenceRequest922.Read(allowed.Append(forbidden).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"foreign role refused");}
        File.WriteAllText(Path.Combine(output,"sound-role922.json"),JsonSerializer.Serialize(new{status="PASS_EXCLUSIVE_GUARDED_PREFERENCE_ROLE",checks,scope="Pure role admission/default/refusal only. Actual current-preference-before-old-save Title observation separate;no preference preservation,writer/restart/native/gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS922 strict guarded preference observation role:{checks}checks");
    }
}
