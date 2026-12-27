using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// 971: what the Town prepares for the stories that a click can start (Sys4CanonicalStoryAhead971). Numbers only.
// 1. Its candidates are the selectable rows of the Town's own table. 2. Another event in a row asks anew: the kept result does not stay for it.
// 3. The first music and the first pictures that the called story really asks for are among the prepared ones, and the music command takes the
//    prepared start instead of decoding. 4. A kept picture is byte by byte the one of a fresh decode. 5. A command joins a picture in work.
internal static class StoryAhead971Tests
{
    [System.Runtime.InteropServices.DllImport("winmm.dll")]private static extern uint timeBeginPeriod(uint milliseconds);
    private const BindingFlags All=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    internal static void Run(string root,string output)
    {
        timeBeginPeriod(1);int checks=0,failures=0;void Expect(bool ok,string what){checks++;if(!ok){failures++;Console.WriteLine("FAILED "+what);}}
        // The event of the save itself (SC1100), and event 512 (SC0510), whose first track is not the first one of its file.
        foreach(int wantedEvent in new[]{0,512})MenuEntries957Tests.Restore(root,Path.Combine(output,"Story"+wantedEvent),5,(client,mode)=>
        {
            var s=client.Session;var vm=s.Core.Vm;var input=Sys4InputSnapshot.AvailableIdle;var clock=System.Diagnostics.Stopwatch.StartNew();
            int G(uint cell)=>vm.TryGetGlobalInteger(cell,out int v)?v:0;var ahead=s.StoryAhead971??throw new InvalidDataException("no look-ahead owner");
            var sound=(Sys4CanonicalSoundHost)typeof(Sys4CanonicalRestoredMusic964).GetField("sound",All)!.GetValue(s.RestoredMusic964)!;
            Sys4VmTrace Go(string what)
            {
                if(clock.Elapsed.TotalSeconds>60)throw new TimeoutException("StoryAhead971 "+what);
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:s.RestoreInputBridge834!.Observe(input));
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("StoryAhead971 "+what+" stopped "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X"));
                if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                if(tick.Trace.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace))Thread.Sleep(1);return tick.Trace;
            }
            int[] Rows()=>Enumerable.Range(0,Sys4CanonicalStoryAhead971.Rows).Where(r=>(G(Sys4CanonicalStoryAhead971.RowFlags+(uint)r)&Sys4CanonicalStoryAhead971.Selectable)!=0).ToArray();
            int[] Events()=>Rows().Select(r=>G(Sys4CanonicalStoryAhead971.RowEvents+(uint)r)).Distinct().Take(Sys4CanonicalStoryAhead971.Stories).ToArray();
            (int[] Tracks,int[] Pictures) Way(int e)
            {
                int id=G(Sys4CanonicalStoryAhead971.EventScripts+(uint)e);var entry=s.Vfs.ResolveNumeric(id);var script=Sys4ScriptParser.Parse(entry.ReadAllBytes());var written=Sys4CanonicalVoiceAhead968.Written970(script);
                int? Known(uint cell)=>cell==Sys4CanonicalVoiceAhead968.Event?e:written.Contains(cell)?null:G(cell);int at=script.Instructions[0].ByteOffset;
                return(Sys4CanonicalVoiceAhead968.Follow971(script,at,null,1,Known,Sys4CanonicalVoiceAhead968.MusicOf).ToArray(),Sys4CanonicalVoiceAhead968.Follow971(script,at,null,2,Known,Sys4CanonicalVoiceAhead968.PictureOf).ToArray());
            }
            void Settle(int[] tracks,string what)
            {
                bool Spare(int id)=>s.RestoredMusic964!.Known971(id) is {} resource&&sound.Streams.HasSpare964(resource,1,out _)&&sound.Streams.Pending964(resource,1)==null;
                while(!ahead.Tracks.SequenceEqual(tracks)||!ahead.Idle||!tracks.Take(3).All(Spare))Go(what+": tracks "+string.Join(",",ahead.Tracks)+" for "+string.Join(",",tracks));
            }
            while(!Sys4CanonicalRestoreModes837.Ready(mode,Go("first idle place"))){}
            var events=Events();Expect(events.Length>0&&ahead.Candidates().SequenceEqual(events),"candidates "+string.Join(",",ahead.Candidates())+" for the rows "+string.Join(",",events));
            int[] Tracks(int[] of)=>of.SelectMany(e=>Way(e).Tracks).Distinct().ToArray();
            Settle(Tracks(events),"candidates of the save");int read=ahead.Read;
            var picturesOf=events.SelectMany(e=>Way(e).Pictures).Distinct().ToArray();Expect(picturesOf.Length>0&&ahead.Decoded>=Math.Min(picturesOf.Length,1),"decoded "+ahead.Decoded+" of "+picturesOf.Length);
            if(wantedEvent!=0)
            {
                // Every row names the other event now.
                foreach(int r in Rows())vm.SetGlobalInteger(Sys4CanonicalStoryAhead971.RowEvents+(uint)r,wantedEvent);
                Settle(Tracks(new[]{wantedEvent}),"a changed event");Expect(ahead.Read==read+1,"the changed event was not read: "+read+" to "+ahead.Read);
            }
            // 4 and 5.
            foreach(int id in Events().SelectMany(e=>Way(e).Pictures).Distinct())
            {
                long hits=Sys4NativeImageRgba.KeptHits964;var kept=Sys4NativeImageRgba.DecodeKept963(s.Vfs.ResolveNumeric(id),32);
                Expect(Sys4NativeImageRgba.KeptHits964==hits+1&&kept.Pixels.AsSpan().SequenceEqual(Sys4NativeImageRgba.Decode(s.Vfs.ResolveNumeric(id).ReadAllBytes(),32).Pixels),"picture "+id+" is not kept or differs");
            }
            // A picture that nobody asked for yet: the worker begins it, its command waits for the rest and finds it kept.
            var type=typeof(Sys4CanonicalStoryAhead971);int late=events.Concat(new[]{510,511,513}).SelectMany(e=>Way(e).Pictures).Concat(Enumerable.Range(1,400).Where(id=>s.MenuImages957!.Classified.Resources.Contains(id))).First(id=>!((List<int>)type.GetField("done",All)!.GetValue(ahead)!).Contains(id));
            type.GetMethod("Want",All)!.Invoke(ahead,new object[]{new List<int>{late}});SpinWait.SpinUntil(()=>(int)type.GetField("working",All)!.GetValue(ahead)! ==late||ahead.Idle,2000);ahead.Join(late);
            {long hits=Sys4NativeImageRgba.KeptHits964;Sys4NativeImageRgba.DecodeKept963(s.Vfs.ResolveNumeric(late),32);Expect(Sys4NativeImageRgba.KeptHits964==hits+1,"picture "+late+" was not ready after its worker was joined");}
            // The story as the player calls it.
            int first=-1,adoptedBefore=0,adoptedAfter=0;var asked=new List<int>();string story="";Sys4Instruction? music=null;
            vm.ManagedInstruction+=(script,i)=>
            {
                if(music!=null){adoptedAfter=sound.Streams.Adopted;music=null;}
                if(s.RestoredStory964 is not {Running:true})return;if(story=="")story=vm.NativeRestoreActiveSource857??"?";
                if(i.Opcode is 0xB7 or 0xBF&&first<0){first=vm.ReadReplayOperand698(i.Argument(0));adoptedBefore=sound.Streams.Adopted;music=i;}
                if(i.Opcode is 0x1F9&&i.ArgumentCount==3)asked.Add(vm.ReadReplayOperand698(i.Argument(0)));
            };
            using var travel=new CanonicalTravel964(s,x=>input=x,true);int inside=0;while(inside<400&&!travel.Completed){var t=Go("story");travel.Step(t);if(s.RestoredStory964!.Running)inside++;}
            int called=G(Sys4CanonicalVoiceAhead968.Event);var way=Way(called);
            Expect(Events().Contains(called)||wantedEvent==0&&events.Contains(called),"the story "+called+" was no candidate");
            Expect(first<0||way.Tracks.SequenceEqual(new[]{first}),"first music "+first+", prepared "+string.Join(",",way.Tracks));
            Expect(first<0||adoptedAfter==adoptedBefore+1,"the music command did not take the prepared start: "+adoptedBefore+" to "+adoptedAfter);
            Expect(asked.Count>0&&way.Pictures.Length>0&&way.Pictures[0]==asked.First(id=>id!=0),"first picture "+string.Join(",",asked.Take(3))+", prepared "+string.Join(",",way.Pictures));
            Expect(wantedEvent==0||called==wantedEvent&&first>0,"event "+called+" played music "+first);
            Console.WriteLine("STORYAHEAD971 rows="+string.Join(",",events)+" event="+called+" script="+story+" firstMusic="+first+" pictures="+string.Join(",",asked.Take(4))+"/"+string.Join(",",way.Pictures)+" read="+ahead.Read+" decoded="+ahead.Decoded+" joined="+ahead.Joined
                +" storyCallMs="+s.RestoredStory964!.PreparationWorstMilliseconds.ToString("F1")+" pictureMs="+s.RestoredStory964.PictureWorstMilliseconds.ToString("F1"));
        });
        Console.WriteLine((failures==0?"PASS":"FAIL")+"971_STORY_AHEAD checks="+checks+" failures="+failures);if(failures!=0)throw new InvalidDataException(failures+" failures");
    }
}
