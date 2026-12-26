using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Every effective story script: from each command that waits, the voices that can come before the next message wait must be among
// the voices asked for there. Numbers only. Compares the selection by file position (968) with the one along the control flow (970).
internal static class VoiceFlow970Tests
{
    // 0x6E and 0x196 are no wait here: the name plate is drawn at once, directly before the voice.
    private static bool Wait(uint op)=>op is 0x72 or 0x21C or 0x28 or 0xC8 or 0x3;
    internal static void Run(string root)
    {
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));var names=(IReadOnlyVfsResourceCatalog)vfs;
        const uint Event=Sys4CanonicalVoiceAhead968.Event;int foundEvent=0,most1=0,chosen=0;int scripts=0,places=0,voiced=0,foundFlow=0,foundFile=0,most=0;double worst=0,total=0;int slow=0;var missed=new List<string>();
        for(int id=1;id<20000;id++)
        {
            string name;try{name=names.GetNumericLogicalId(id);}catch(Exception e)when(e is FileNotFoundException or DirectoryNotFoundException or ArgumentException or InvalidDataException or NotSupportedException){continue;}
            if(!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;var script=Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());
            var plays=script.Instructions.Where(i=>i.Opcode==0xC4&&i.Argument(0).Type==0).Select(i=>(i.ByteOffset,Id:unchecked((int)i.Argument(0).RawValue))).ToArray();if(plays.Length==0)continue;scripts++;
            List<int> File(int from)=>plays.Where(p=>p.ByteOffset>=from).Select(p=>p.Id).Distinct().Take(4).ToList();
            
            // The event number that the caller sets chooses the event; the script only compares it.
            var events=script.Instructions.Where(i=>i.Opcode==0x5A&&i.Argument(1).Type==3&&i.Argument(1).RawValue==Event&&i.Argument(2).Type==0).Select(i=>(int)i.Argument(2).RawValue).Distinct().ToArray();chosen+=events.Length;var written=Sys4CanonicalVoiceAhead968.Written970(script);
            // As in play, where every global has a value: each event number with eight patterns of the flags that the script only reads.
            IEnumerable<Func<uint,int?>> Decided()=>events.DefaultIfEmpty(0).SelectMany(n=>Enumerable.Range(0,8).Select(k=>(Func<uint,int?>)(cell=>cell==Event?n:written.Contains(cell)?null:(int)((cell*2654435761u>>k*3+4)&1))));
            foreach(var i in script.Instructions.Where(i=>Wait(i.Opcode)))
            {
                places++;var need=Until(script,i.ByteOffset,_=>null);if(need.Count==0)continue;voiced++;most=Math.Max(most,need.Count);
                long began=System.Diagnostics.Stopwatch.GetTimestamp();var got=Sys4CanonicalVoiceAhead968.Next970(script,i.ByteOffset,null,Sys4CanonicalVoiceAhead968.StoryVoicesAhead);double ms=(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency;if(voiced>500){total+=ms;worst=Math.Max(worst,ms);if(ms>1){slow++;if(slow<6)Console.WriteLine("WALK "+name+"@"+i.ByteOffset.ToString("X")+" ms="+ms.ToString("F2"));}}
                if(need.All(got.Contains))foundFlow++;
                else if(Decided().All(known=>{var one=Until(script,i.ByteOffset,known);var flow=Sys4CanonicalVoiceAhead968.Next970(script,i.ByteOffset,null,Sys4CanonicalVoiceAhead968.StoryVoicesAhead,known);most1=Math.Max(most1,one.Count);return one.All(flow.Contains);}))foundEvent++;
                else missed.Add(name+"@"+i.ByteOffset.ToString("X")+" need="+string.Join(",",need.Select(x=>x.ToString("X")))+" got="+string.Join(",",got.Select(x=>x.ToString("X"))));
                if(need.All(File(i.ByteOffset+1).Contains))foundFile++;
            }
        }
        Console.WriteLine("FLOW970 scripts="+scripts+" waits="+places+" beforeVoices="+voiced+" foundByFlow="+foundFlow+" foundByFile="+foundFile+" mostAlternatives="+most+" foundWithDecidedFlags="+foundEvent+" events="+chosen+" mostAlternativesThen="+most1+" missed="+missed.Count+" walkMs worst="+worst.ToString("F2")+" mean="+(total/Math.Max(1,voiced-500)).ToString("F3")+" above1ms="+slow);
        foreach(string x in missed.Take(12))Console.WriteLine("MISSED "+x);
        if(missed.Count!=0)throw new InvalidDataException("VoiceFlow970: "+missed.Count+" waits do not ask for a voice that can follow");
        Console.WriteLine("PASS970_VOICE_FLOW");
    }
    // Independent of the runtime's walk: every place that can be reached without passing another wait. A path ends at its first voice.
    private static HashSet<int> Until(Sys4Script script,int from,Func<uint,int?> known)
    {
        var ids=new HashSet<int>();var seen=new HashSet<(int,string)>();var open=new Stack<(int Place,int[] Back)>();open.Push((from,Array.Empty<int>()));bool first=true;
        while(open.Count>0)
        {
            var (at,back)=open.Pop();if(!seen.Add((at,string.Join(",",back)))||seen.Count>20000||!script.TryGetInstruction(at,out var i))continue;
            int behind=at+4+i.ArgumentCount*8;int To(Sys4Argument a)=>a.RawValue==uint.MaxValue?behind:Sys4Header.Size+(int)a.RawValue*4;
            if(!first&&Wait(i.Opcode))continue;first=false;
            if(i.Opcode==0xC4){if(i.Argument(0).Type==0)ids.Add((int)i.Argument(0).RawValue);continue;}
            if(i.Opcode is 1 or 2 or 9 or 0x243)continue; // 0x243: a held skip draws at once instead of waiting; voices are only stored then
            if(i.Opcode==5){if(back.Length>0)open.Push((back[^1],back[..^1]));continue;}
            if(i.Opcode==0x8F){if(i.Argument(0).Type==0&&back.Length<16)open.Push((To(i.Argument(0)),back.Append(behind).ToArray()));continue;}
            if(i.Opcode==0x8C){if(i.Argument(0).Type==0)open.Push((To(i.Argument(0)),back));continue;}
            if(i.Opcode==0xA0&&i.Argument(0).Type==3&&known(i.Argument(0).RawValue) is int flag){if(i.Argument(flag!=0?1:2) is {Type:0} t)open.Push((To(t),back));continue;}
            if(i.Opcode==0xA0&&i.Argument(0).Type==9&&script.TryGetInstruction(at-28,out var m)&&(m.Opcode is 0x5A or 0x5B)&&m.Argument(0).RawValue==i.Argument(0).RawValue&&m.Argument(1).Type==3&&m.Argument(2).Type==0&&known(m.Argument(1).RawValue) is int now)
            {bool yes=(now==(int)m.Argument(2).RawValue)==(m.Opcode==0x5A);if(i.Argument(yes?1:2) is {Type:0} t)open.Push((To(t),back));continue;}
            if(i.Opcode==0xA0){for(int n=1;n<3;n++)if((i.Argument(0).Type!=0||(i.Argument(0).RawValue!=0)==(n==1))&&i.Argument(n).Type==0)open.Push((To(i.Argument(n)),back));continue;}
            open.Push((behind,back));
        }
        return ids;
    }
}
