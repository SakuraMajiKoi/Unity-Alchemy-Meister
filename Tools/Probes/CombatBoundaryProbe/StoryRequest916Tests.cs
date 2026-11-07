using System.Text.Json;
using Kamidori.Runtime;

internal static class StoryRequest916Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Request916: "+why);}
        string[] required={"--canonical-field-development","--canonical-title-development","--canonical-title-restore836-startup-test","--canonical-original-story897","--canonical-diagnostic-quiet"};
        string[] valid=required.Append(Sys4CanonicalStoryRequest916.Flag).ToArray();
        void Refuse(string[] args){bool refused=false;try{Sys4CanonicalStoryRequest916.Read(args);}catch(ArgumentException){refused=true;}Check(refused,"incomplete/mixed origin refused");}
        Check(!Sys4CanonicalStoryRequest916.Read(Array.Empty<string>())&&!Sys4CanonicalStoryRequest916.Read(required),"default origin unchanged");
        Check(Sys4CanonicalStoryRequest916.Read(valid),"complete guarded test origin admitted");
        foreach(string arg in required)Refuse(valid.Where(x=>x!=arg).ToArray());
        foreach(string arg in new[]{Sys4CanonicalStoryRequest911.Flag,"--canonical-original-map837","--canonical-original-field855","--canonical-original-workshop873","--canonical-original-story888-construction","--canonical-original-story896-continuation","--canonical-title-restore835-manual","--canonical-title-restore836-legacy-repro","--user-room-presentation700",Sys4UserOriginalStoryPresentation899.Flag,"-batchmode","-nographics",Sys4CanonicalStoryRequest916.Flag})Refuse(valid.Append(arg).ToArray());
        Check(Sys4CanonicalLoadCaller736.Page873(Sys4CanonicalStoryRequest916.Slot)==0&&Sys4CanonicalLoadCaller736.Row873(Sys4CanonicalStoryRequest916.Slot)==0,"actual authored ten-row SAVE00 page/row separated");
        Sys4CanonicalLoadCaller736.RequireFixture(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Sys4CanonicalStoryRequest916.Slot);checks++;
        // Malformed fixture writes are isolated test data, never input/original saves.
        string isolated=Path.Combine(output,"Fixture"),save=Path.Combine(isolated,"SAVE");Directory.CreateDirectory(save);
        byte[] dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE00.DAT"));
        File.WriteAllBytes(Path.Combine(save,"SAVE00.DAT"),dat);File.Copy(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"),Path.Combine(isolated,"SYS4REG.INI"));
        Sys4CanonicalLoadCaller736.RequireFixture(save,Sys4CanonicalStoryRequest916.Slot);checks++;
        dat[0]^=1;File.WriteAllBytes(Path.Combine(save,"SAVE00.DAT"),dat);
        bool refused=false;try{Sys4CanonicalLoadCaller736.RequireFixture(save,Sys4CanonicalStoryRequest916.Slot);}catch(InvalidOperationException){refused=true;}Check(refused,"altered DAT refused before load");
        File.WriteAllText(Path.Combine(output,"request916.json"),JsonSerializer.Serialize(new{status="PASS_GUARDED_REQUEST_AND_FIXTURE_PIN",checks,scope="Explicit guarded startup flags/default/user/mixed refusal,source-established ten-row mapping,current immutable00DAT/INIpin and isolatedchanged-DATrefusal. Not actualTitle/Unity/adoption acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS916 guarded command/fixture pin:{checks}checks");
    }
}
