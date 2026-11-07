using System.Text.Json;
using Kamidori.Runtime;
internal static class UserStoryPolicy899Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("StoryUser899: "+why);}
        var required=new[]{Sys4UserOriginalStoryPresentation899.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual","--canonical-original-story897"};
        Check(!Sys4UserOriginalStoryPresentation899.Read(Array.Empty<string>()),"default has no user capability");
        Check(Sys4UserOriginalStoryPresentation899.Read(required),"complete explicit manual profile only;no process launched");
        foreach(string value in required.Skip(1))
        {bool refused=false;try{Sys4UserOriginalStoryPresentation899.Read(required.Where(x=>x!=value));}catch(ArgumentException){refused=true;}Check(refused,"missing required role refused");}
        foreach(string forbidden in new[]{"--canonical-title-restore836-startup-test","--canonical-field-report","--canonical-diagnostic-quiet","--canonical-original-field855","--canonical-original-story888-construction","--user-room-presentation700","-batchmode","-nographics"})
        {bool refused=false;try{Sys4UserOriginalStoryPresentation899.Read(required.Append(forbidden));}catch(ArgumentException){refused=true;}Check(refused,"diagnostic/mixed/capture/hidden profile refused");}
        File.WriteAllText(Path.Combine(output,"user-story-policy899.json"),JsonSerializer.Serialize(new{status="PASS_PURE_USER_PROFILE_ADMISSION",checks,scope="Command parser only;no unguarded player launch,text/image/voice access or normaluser visual acceptance."}));
        Console.WriteLine($"PASS899 pure fresh manual-story profile admission/refusals:{checks}checks;no player/content");
    }
}
