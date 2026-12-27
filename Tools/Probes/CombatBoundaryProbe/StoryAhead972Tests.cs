using System.Reflection;
using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Kamidori.Vfs;

// 972: 1. The facts of a script equal the selections that the load boundary made before (written out here again), for every script of the session and
// every story. 2. The literal writes of a growing array equal the plain walk. 3. The strings of a story prepared in slices are complete, also if another
// extension comes between two slices. 4. What no story took is released: on leaving the Town (Workshop row), behind it asked for again, and at the end of the
// session. Counts of codec processes, streams and pictures only.
internal static class StoryAhead972Tests
{
    private const BindingFlags All=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]private struct Entry
    {internal uint Size,Usage,Id;internal IntPtr Heap;internal uint Module,Threads,Parent;internal int Priority;internal uint Flags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]internal string Name;}
    [DllImport("kernel32")]private static extern IntPtr CreateToolhelp32Snapshot(uint flags,uint process);[DllImport("kernel32",CharSet=CharSet.Unicode)]private static extern bool Process32FirstW(IntPtr h,ref Entry e);
    [DllImport("kernel32",CharSet=CharSet.Unicode)]private static extern bool Process32NextW(IntPtr h,ref Entry e);[DllImport("kernel32")]private static extern bool CloseHandle(IntPtr h);
    private static int Codecs()
    {
        var h=CreateToolhelp32Snapshot(2,0);var e=new Entry{Size=(uint)Marshal.SizeOf<Entry>()};int n=0;
        try{for(bool ok=Process32FirstW(h,ref e);ok;ok=Process32NextW(h,ref e))if(e.Parent==(uint)Environment.ProcessId&&e.Name.StartsWith("kamidori_ogg",StringComparison.OrdinalIgnoreCase))n++;}finally{CloseHandle(h);}
        return n;
    }
    internal static void Run(string root,string output)
    {
        int checks=0,failures=0;void Expect(bool ok,string what){checks++;if(!ok){failures++;Console.WriteLine("FAILED "+what);}}
        int before=Codecs();Sys4CanonicalStoryAhead971? last=null;Sys4NativeOggPreparedStreams? streams=null;long keptBefore=0;
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Town5"),5,(client,mode)=>
        {
            var s=client.Session;var vm=s.Core.Vm;var input=Sys4InputSnapshot.AvailableIdle;var clock=System.Diagnostics.Stopwatch.StartNew();var ahead=last=s.StoryAhead971!;
            var sound=(Sys4CanonicalSoundHost)typeof(Sys4CanonicalRestoredMusic964).GetField("sound",All)!.GetValue(s.RestoredMusic964)!;streams=sound.Streams;
            Sys4VmTrace Go(string what)
            {
                if(clock.Elapsed.TotalSeconds>100)throw new TimeoutException("StoryAhead972 "+what);
                var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:s.RestoreInputBridge834!.Observe(input));
                if(tick.Status!=GameTickStatus.Advanced)throw new InvalidDataException("StoryAhead972 "+what+" stopped "+tick.Trace.ActiveScriptName+"/"+tick.Trace.StopByteOffset.ToString("X"));
                if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                if(tick.Trace.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(tick.Trace))Thread.Sleep(1);return tick.Trace;
            }
            // 1.
            var stories=new List<Sys4Script>();foreach(int id in s.Adv!.EventScenarios946)
                try{var entry=s.Vfs.ResolveNumeric(id);if(entry.LogicalId.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))stories.Add(Sys4ScriptParser.Parse(entry.ReadAllBytes()));}catch(Exception e)when(e is IOException or InvalidDataException or KeyNotFoundException or Sys4FormatException){}
            int scripts=0;foreach(var sc in s.Closure.Values.Select(x=>x.Script).Concat(stories)){scripts++;string? wrong=Differs(sc);Expect(wrong==null,"facts of script "+scripts+": "+wrong);}
            // 2.
            var all=s.Closure.Values.Concat(stories.Select((x,n)=>new Sys4ResolvedScript(100000+n,"STORY"+n,x))).ToArray();int known=s.Closure.Count,queries=0;
            var index=Sys4CanonicalLiteralCallWrites.Of(all.Take(known).ToArray());var tables=stories.SelectMany(x=>Sys4ScriptSources953.Calls(x).GlobalTables).Distinct().OrderBy(x=>x).ToArray();
            foreach(int size in new[]{known,known+1,known+1,known+7,known,all.Length})
            {
                var row=all.Take(size).ToArray();var writes=row.SelectMany(x=>x.Script.Instructions).Where(x=>x.Opcode==0x55&&x.ArgumentCount==2&&x.Argument(0).Type==3&&x.Argument(1).Type==0&&(x.Argument(1).RawValue is >0 and <0x10000||(x.Argument(1).RawValue>>24) is >=1 and <128&&(x.Argument(1).RawValue&0xFFFFFF)<0x10000)).ToArray(); // the append namespaces too
                foreach(uint first in tables.Concat(new uint[]{0,0xFFF,0x1000,0xFFFFF000,0xFFFFF800}))
                {
                    var got=new Queue<int>();index.Append(row,first,got);uint end=unchecked(first+4096u);queries++;
                    var plain=writes.Where(x=>x.Argument(0).RawValue>=first&&x.Argument(0).RawValue<end).Select(x=>(int)x.Argument(1).RawValue).ToArray();
                    if(!got.SequenceEqual(plain))Expect(false,"writes from "+first.ToString("X")+" of "+size+": "+got.Count+" for "+plain.Length+", first difference "+got.Zip(plain).TakeWhile(x=>x.First==x.Second).Count());
                }
            }
            checks+=queries;
            // 3. Strings of characters that no script draws; the second text comes between two slices of the first.
            while(!Sys4CanonicalRestoreModes837.Ready(mode,Go("first idle place"))){}
            void Settle(string what){int n=0;while(n<4){Go(what+" tracks "+string.Join(",",ahead.Tracks)+" idle "+ahead.Idle);n=ahead.Tracks.Length>0&&ahead.Idle&&ahead.Tracks.All(Spare)?n+1:0;}}
            bool Spare(int id)=>s.RestoredMusic964!.Known971(id) is {} resource&&sound.Streams.HasSpare964(resource,1,out _)&&sound.Streams.Pending964(resource,1)==null;
            Settle("offers");
            var direct=s.Direct!;var sjis=Sys4TextEncoding.ShiftJis;string Text(int lead)=>sjis.GetString(new byte[]{(byte)lead,0x41,(byte)lead,0x42});
            bool Complete(string text)=>direct.PrepareStrings(new[]{text}).SequenceEqual(new[]{0,0,0})&&((System.Collections.IEnumerable)typeof(Sys4CanonicalDirectText).GetField("profileList",All)!.GetValue(direct)!).Cast<object>().All(p=>Has(p,text));
            string one=Text(0xE8),two=Text(0xE9),three=Text(0xEA);Expect(direct.Fresh972(new[]{one,two,three,one}).Length==3,"the test's strings are known already");
            int packets=s.Fonts!.Session.Shared.PacketCount,slices=0;direct.Begin972(new[]{one});while(direct.Ahead972){direct.Step972();slices++;}
            Expect(slices>4&&Complete(one),"a string in slices: "+slices);int each=s.Fonts!.Session.Shared.PacketCount-packets;
            foreach(int stop in new[]{1,3,slices-2})
            {
                string mine=stop==1?two:stop==3?three:Text(0xE7),other=Text(0xE0+stop%7);direct.Begin972(new[]{mine});for(int n=0;n<stop;n++)direct.Step972();Expect(direct.Ahead972,"slices end before "+stop);
                direct.PrepareStrings(new[]{other});Expect(!direct.Ahead972&&Complete(mine)&&Complete(other),"another string after slice "+stop);
            }
            Expect(each>0&&each%2==0,"packets of two characters: "+each);
            // 4.
            var townMusic=(int[])typeof(Sys4CanonicalRestoredMusic964).GetField("townMusic",All)!.GetValue(s.RestoredMusic964)!;int offered=ahead.Tracks.Except(townMusic).Count(),codecs=Codecs(),unclaimed=sound.Streams.Readiness().Unclaimed,pictures=ahead.Unused;long kept=Sys4NativeImageRgba.KeptBytes963,bytes=ahead.UnusedBytes;
            Expect(offered>0&&pictures>0,"nothing was prepared: tracks "+offered+" pictures "+pictures);
            using(var travel=new CanonicalTravel964(s,x=>input=x,false))
            {
                while(ahead.Tracks.Length>0&&!travel.Completed)travel.Step(Go("workshop"));
                Expect(ahead.Tracks.Length==0&&ahead.Unused==0&&ahead.UnusedBytes==0,"after the Town: pictures "+ahead.Unused);
                for(int n=0;n<400;n++)Go("released");
                Expect(s.RestoredMusic964!.Released972==offered,"released "+s.RestoredMusic964.Released972+" of "+offered);
                Expect(codecs-Codecs()>=offered-1,"codec processes "+codecs+" to "+Codecs()+" with "+offered+" offers"); // the Workshop may start one for its own music
                Console.WriteLine("STORYAHEAD972 leave offered="+offered+" pictures="+pictures+" pictureBytes="+bytes+" codecs="+codecs+">"+Codecs()+" unclaimed="+unclaimed+">"+sound.Streams.Readiness().Unclaimed+" kept="+kept+">"+Sys4NativeImageRgba.KeptBytes963+" at="+Go("where").ActiveScriptName+" townTracks="+townMusic.Length);
                input=Sys4InputSnapshot.AvailableIdle;
            }
            keptBefore=Sys4NativeImageRgba.KeptBytes963;
            Console.WriteLine("STORYAHEAD972 scripts="+scripts+" stories="+stories.Count+" queries="+queries+" slices="+slices+" codecsBefore="+before);
        });
        Expect(streams!.RetirementCompleted&&Codecs()==before,"codec processes after the session: "+Codecs()+", before it "+before);
        // The session ends while the Town has everything prepared, as by a load or the Title.
        int live=0;MenuEntries957Tests.Restore(root,Path.Combine(output,"Town5End"),5,(client,mode)=>
        {
            var s=client.Session;var ahead=last=s.StoryAhead971!;var clock=System.Diagnostics.Stopwatch.StartNew();
            // Pictures that a click can ask for go to the front of the menu pictures; the others keep their order.
            var menu=s.MenuImages957!;int[] Order()=>((IEnumerable<int>)typeof(Sys4CanonicalMenuImages957).GetField("waiting",All)!.GetValue(menu)!).ToArray();var were=Order();
            if(were.Length<10)Expect(false,"too few waiting menu pictures: "+were.Length);
            else{var click=new[]{were[were.Length-1],-1,were[5]};menu.First972(click);Expect(Order().SequenceEqual(new[]{click[0],click[2]}.Concat(were.Where(id=>!click.Contains(id)))),"order of the menu pictures");}
            while(ahead.Unused==0||!ahead.Idle){if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("StoryAhead972 second session");client.Game.Tick(client.Game.CanonicalWorkPending?default:s.RestoreInputBridge834!.Observe(Sys4InputSnapshot.AvailableIdle));if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();Thread.Sleep(1);}
            live=ahead.Unused;keptBefore=Sys4NativeImageRgba.KeptBytes963-ahead.UnusedBytes;
        });
        Expect(live>0&&last!.Unused==0&&Sys4NativeImageRgba.KeptBytes963<=keptBefore&&Codecs()==before,"end of a session with "+live+" pictures: "+last!.Unused+" kept "+(Sys4NativeImageRgba.KeptBytes963-keptBefore)+" codecs "+Codecs());
        Console.WriteLine((failures==0?"PASS":"FAIL")+"972_STORY_AHEAD checks="+checks+" failures="+failures);if(failures!=0)throw new InvalidDataException(failures+" failures");
    }
    private static MethodInfo? find;
    private static bool Has(object profile,string text)
    {
        find??=profile.GetType().GetMethod("TryAppended953",All)!;var strings=(System.Collections.IDictionary)profile.GetType().GetField("strings",All)!.GetValue(profile)!;
        return strings.Contains(text)||(bool)find.Invoke(profile,new object?[]{text,null})!;
    }
    // The selections of the load boundary of build 971, with its own expressions.
    private static string? Differs(Sys4Script sc)
    {
        var f=Sys4CanonicalStoryFacts972.Of(sc);var c=Sys4ScriptSources953.Calls(sc);var si=sc.Instructions;
        if(!c.LiteralCalls.SequenceEqual(si.Where(i=>i.Opcode==3&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue))))return "calls";
        var tables=new List<uint>();
        for(int k=0;k<si.Count;k++)
        {
            var i=si[k];if(!(i.Opcode==0x61&&i.ArgumentCount==3||i.Opcode==0x12c&&i.ArgumentCount==5)||i.Argument(0).Type!=12||i.Argument(1).Type!=3)continue;
            for(int m=k+1;m<Math.Min(si.Count,k+4);m++){var x=si[m];if(x.Opcode==3&&x.ArgumentCount==1&&x.Argument(0).Type==12&&x.Argument(0).RawValue==i.Argument(0).RawValue){tables.Add(i.Argument(1).RawValue);break;}}
        }
        if(!c.GlobalTables.SequenceEqual(tables))return "tables";
        if(!f.Sizes.SequenceEqual(si.Where(i=>i.Opcode==0x75&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct()))return "sizes";
        if(!f.Weights.Select(w=>w!=0?700:0).Distinct().SequenceEqual(si.Where(i=>i.Opcode==0x2bd&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>i.Argument(0).RawValue!=0?700:0).Distinct()))return "weights";
        if(f.ChangesFace!=si.Any(i=>i.Opcode==0x1a5))return "face";
        if(!f.StringWrites.SequenceEqual(si.Where(i=>i.Opcode==0x192&&i.ArgumentCount==2&&i.Argument(0).Type==5)))return "strings";
        var pointers=new List<(Sys4Instruction,uint)>();
        for(var k=0;k<si.Count;k++)
        {
            var i=si[k];if(i.Opcode!=0x192||i.ArgumentCount!=2||i.Argument(0).Type is not (8 or 14))continue;
            for(var m=k-1;m>=Math.Max(0,k-4);m--)
            {
                var q=si[m];if((q.Opcode==0x61&&q.ArgumentCount==3||q.Opcode==0x12c&&q.ArgumentCount==5)&&q.Argument(0).Type==i.Argument(0).Type&&q.Argument(0).RawValue==i.Argument(0).RawValue)
                {if(q.Argument(1).Type==5)pointers.Add((i,q.Argument(1).RawValue));break;}
            }
        }
        if(!f.PointerWrites.SequenceEqual(pointers))return "pointers";
        var sites=si.Where(i=>i.Opcode==0x1f9&&i.ArgumentCount>=2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0xFD41B).ToArray();
        if(!f.PictureSites.Select(x=>x.Site).SequenceEqual(sites)||!f.PictureSites.Select(x=>x.Before).SequenceEqual(sites.Select(site=>si.LastOrDefault(i=>i.ByteOffset<site.ByteOffset))))return "pictures";
        if(!f.Music.SequenceEqual(si.Where(i=>i.Opcode is 0xB7 or 0xBF&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>(i.ByteOffset,unchecked((int)i.Argument(0).RawValue)))))return "music";
        if(!f.Voices.SequenceEqual(si.Where(i=>i.Opcode==0xC4&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>(i.ByteOffset,unchecked((int)i.Argument(0).RawValue)))))return "voices";
        return null;
    }
}
