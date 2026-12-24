using System.Text.Json;
using Kamidori.Scripting;
// The one option of the scene filter (user decision 2026-12-24). Replaces the
// policy tests of the removed user-only presentation options 700 and 899.
internal static class SceneOption964Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("SceneOption964: "+why);}
        string[] room={"--canonical-field-development","--canonical-title-development","--canonical-room689","--canonical-appendix691","--canonical-gallery693","--canonical-replay696","--canonical-replay-playback698"};
        Check(!Sys4CanonicalSceneSafety964.Read(Array.Empty<string>())&&!Sys4CanonicalSceneSafety964.Read(room),"default off, also in the Room profile");
        Check(Sys4CanonicalSceneSafety964.Read(room.Append("--registered-scene-safety").ToArray())&&Sys4CanonicalSceneSafety964.Read(new[]{"--registered-scene-safety"}),"the player's option turns it on in every profile");
        foreach(string old in new[]{"--user-room-presentation700","--user-original-story-presentation899"})
            Check(!Sys4CanonicalSceneSafety964.Read(new[]{old}),"an older launcher's option changes nothing: "+old);
        File.WriteAllText(Path.Combine(output,"scene-option964.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Option reading only."}));
        Console.WriteLine("PASS964_SCENE_OPTION checks="+checks);
    }
    // A session from the Title with the Room profile, set up without and with the
    // filter; no script runs. One registered scene is prepared as at its call.
    internal static void Title(string root)
    {
        const int Scene=17226;int checks=0;
        foreach(bool filter in new[]{false,true})
        {
            void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("TitleScenes964 filter="+filter+": "+why);}
            var watch=System.Diagnostics.Stopwatch.StartNew();
            using var client=SetupCosts941Tests.Fresh963(root,false,p=>{p.PrepareRoomOverview689=p.PrepareAppendix691=p.PrepareGallery693=p.PrepareReplay696=p.PrepareReplayPlayback698=true;p.SceneSafety964=filter;});
            var s=client.Prepared;var vm=s.Core.Vm;
            Check(s.Gallery693!=null&&s.Replay696!=null&&s.ReplayPlayback698!=null&&s.ScenePictures964!=null,"Gallery, Replay and scene owners");
            Check(s.ReplayPlayback698.UserPresentation700==!filter&&s.SceneSafety964!=null==filter&&s.Appendix691!=null==filter&&s.Cold.Images!.ExcludedPixelSource693!=null,"ordinary form without the filter, the hiding form with it");
            Check(vm.OpaqueNativePresentation698?.Invoke()!=true&&s.Host.SuppressPhysicalRecords691?.Invoke()!=true,"nothing is hidden outside a scene");
            Check(client.RegisteredSources!.IsRegistered(Scene)&&!s.Closure.ContainsKey(Scene),"the scene waits for its call");
            // Fixture input: the registry cell that SPINIT writes during the start, which did not run here.
            vm.SetGlobalInteger(checked(ReplaySceneCatalog.TableBase+(uint)(ReplaySceneCatalog.FirstCategory*ReplaySceneCatalog.CategoryStride+ReplaySceneCatalog.FirstSlot)),Scene);
            var source=vm.ExternalScriptResolver!(Scene);Check(source?.NumericId==Scene&&s.Closure.ContainsKey(Scene)&&s.Adv!.IsStory964(Scene),"its call prepares it");
            Console.WriteLine("TITLE filter="+filter+" setupMs="+watch.ElapsedMilliseconds+" excluded="+(s.Gallery693.ProtectedFullCount+s.Gallery693.ProtectedThumbnailCount)+" prepared="+source!.Script.Instructions.Count);
        }
        Console.WriteLine("PASS964_TITLE_SCENES checks="+checks);
    }
}
