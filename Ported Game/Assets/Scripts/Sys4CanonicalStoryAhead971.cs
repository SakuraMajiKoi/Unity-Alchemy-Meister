#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
// 971: what a story needs in the update that calls it. The original reads one script, one picture and 1.5 s of music there within
// a frame; the port needs 15 to 200 ms (SC1100@1B2D8, SC0510@BF 37348). Which stories can be called is known earlier only in the Town: each
// of its 30 rows names its event (13EBA1), and SYSTEM4 takes the script of an event from the table 1372DD in the update of the click.
// So while the Town waits, the scripts of its selectable rows are read on a worker, their way from the start is followed, and the
// first pictures and the first music on it are decoded on workers. In a running story the next pictures follow in the same way.
// Only reading: no command is executed, no session state is changed, and every command does its own work with the kept result.
// Without a result, or with another one, it works as before. An unreadable file is left to its command, which reports it.
// 972: what no story took ends with its place: leaving the Town ends the codec processes and drops the pictures, so do the end of a story
// (pictures), a load, the Title and closing (Stop, and the retirement of the streams).
internal sealed class Sys4CanonicalStoryAhead971
{
    internal const uint RowFlags=0x3679,RowEvents=0x13EBA1,EventScripts=0x1372DD;internal const int Rows=30,Selectable=2,Events=0x2000;
    internal const int Stories=4,PicturesOfEach=2,PicturesAhead=4,Remembered=24;private const int PassesBetweenChecks=20; // host values
    private sealed class Story{internal int Event;internal Sys4Script Script=null!;internal string[] Strings=Array.Empty<string>();}
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly bool pictures;
    private int[] asked=Array.Empty<int>();private int passes;private string? place;private Task<Story[]>? reading;private Sys4Instruction? waited;private readonly int town;private bool inTown,storyRan;
    internal int[] Tracks{get;private set;}=Array.Empty<int>(); // the first music of each of these stories
    internal int Read{get;private set;}internal int Decoded=>Volatile.Read(ref decoded);internal int Joined{get;private set;}
    internal int Dropped{get;private set;}internal int Unused{get{lock(gate)return own.Count;}}internal long UnusedBytes{get{lock(gate)return own.Values.Sum(i=>(long)i.Pixels.Length);}}
    internal bool Idle{get{lock(gate)return reading==null&&!running&&session.Direct?.Ahead972!=true;}} // diagnostics, as the three counters
    // Null if files cannot be read beside the game's own reads.
    internal static Sys4CanonicalStoryAhead971? Create(Sys4CanonicalSession session)
        =>session.VoiceAhead968!=null&&session.Vfs is IReadOnlyVfsConcurrentReads953{ConcurrentReads953:true}?new Sys4CanonicalStoryAhead971(session):null;
    private Sys4CanonicalStoryAhead971(Sys4CanonicalSession session)
    {
        this.session=session;vm=session.Core.Vm;pictures=session.SceneSafety964==null;town=session.Closure.Values.FirstOrDefault(s=>s.LogicalId=="TOWN.BIN")?.NumericId??-1;vm.ManagedInstruction+=Before;
    }
    private int Global(uint cell)=>vm.TryGetGlobalInteger(cell,out int value)?value:0;
    // The events that a click in the Town can start now, in the order of its rows.
    internal int[] Candidates()
    {
        var events=new List<int>();
        for(uint row=0;row<Rows&&events.Count<Stories;row++)
            if((Global(RowFlags+row)&Selectable)!=0&&Global(RowEvents+row) is >0 and <Events and var e&&!events.Contains(e)&&session.Adv!.EventScenarios946.Contains(Global(EventScripts+(uint)e)))events.Add(e);
        return events.ToArray();
    }
    internal void AfterPass(Sys4VmTrace trace)
    {
        if(inTown&&trace.ActiveScriptName!="TOWN.BIN"&&!vm.TryFindActiveScriptId(id=>id==town,out _))Leave();
        if(storyRan&&session.RestoredStory964?.Running!=true){storyRan=false;Want(new List<int>());}
        if(reading is {} read)
        {
            if(!read.IsCompleted)return;reading=null;
            if(read.Status!=TaskStatus.RanToCompletion){_=read.Exception;return;}
            Follow(read.Result);return;
        }
        if(trace.ActiveScriptName=="TOWN.BIN")inTown=true;
        if(trace.StopOpcode!=0xC8||trace.FrameExecutedInstructionCount==0)return;
        if(trace.ActiveScriptName!=place){place=trace.ActiveScriptName;passes=0;}
        if(place=="TOWN.BIN"&&session.Direct is {Ahead972:true} direct)
        {
            // The glyph owners belong to this thread: a slice in each pass in which the place only waits.
            long began=System.Diagnostics.Stopwatch.GetTimestamp();direct.Step972();
            StringWorstMilliseconds=Math.Max(StringWorstMilliseconds,(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency);
        }
        if(place!="TOWN.BIN"||passes++%PassesBetweenChecks!=0)return;
        var events=Candidates();if(events.AsSpan().SequenceEqual(asked))return;
        asked=events;Tracks=Array.Empty<int>();if(events.Length==0)return;
        var wanted=events.Select(e=>(Event:e,Id:Global(EventScripts+(uint)e))).ToArray();var vfs=session.Vfs;var adv=pictures?session.Adv:null;
        reading=Sys4WorkerStart972.Run(()=>wanted.Select(w=>Source(vfs,adv,w.Event,w.Id)).OfType<Story>().ToArray());
    }
    internal int Strings{get;private set;}internal double StringWorstMilliseconds{get;private set;}
    private void Leave()
    {
        inTown=false;reading=null;asked=Tracks=Array.Empty<int>();place=null;session.RestoredMusic964?.LeaveTown972();
        if(session.RestoredStory964?.Running==true)storyRan=true;else Want(new List<int>()); // a story takes its pictures or names its next ones
    }
    // Worker. The call finds the parsed script in the script store, under its bytes.
    private static Story? Source(IReadOnlyVfs vfs,Sys4CanonicalAdvText? adv,int e,int id)
    {
        try
        {
            var entry=vfs.ResolveNumeric(id);var script=Sys4ScriptSources953.Parse(id,entry.LogicalId,entry.ReadAllBytes());
            Sys4CanonicalVoiceAhead968.WrittenOnce971(script);Sys4ScriptSources953.Calls(script);var facts=Sys4CanonicalStoryFacts972.Of(script);
            return new Story{Event=e,Script=script,Strings=adv?.StoryStrings972(script,facts,false,out _).Distinct(StringComparer.Ordinal).ToArray()??Array.Empty<string>()};
        }
        catch(Exception error)when(error is not OutOfMemoryException){return null;}
    }
    private void Follow(Story[] stories)
    {
        var tracks=new List<int>();var next=new List<int>();
        if(session.Direct is {} direct){var strings=direct.Fresh972(stories.SelectMany(s=>s.Strings));direct.Begin972(strings);Strings+=strings.Length;}
        foreach(var story in stories)
        {
            var written=Sys4CanonicalVoiceAhead968.WrittenOnce971(story.Script);int e=story.Event,start=story.Script.Instructions[0].ByteOffset;
            int? Known(uint cell)=>cell==Sys4CanonicalVoiceAhead968.Event?e:written.Contains(cell)?null:Global(cell);
            foreach(int id in Sys4CanonicalVoiceAhead968.Follow971(story.Script,start,null,1,Known,Sys4CanonicalVoiceAhead968.MusicOf))if(!tracks.Contains(id))tracks.Add(id);
            if(pictures)next.AddRange(Sys4CanonicalVoiceAhead968.Follow971(story.Script,start,null,PicturesOfEach,Known,Sys4CanonicalVoiceAhead968.PictureOf));
        }
        Read+=stories.Length;Tracks=tracks.ToArray();session.RestoredMusic964?.OfferStories972(tracks);session.MenuImages957?.First972(next);Want(next);
    }
    // A command of a running story after which some time passes: its next pictures.
    private void Before(Sys4Script script,Sys4Instruction i)
    {
        if(!pictures||!Sys4CanonicalVoiceAhead968.Waits970(i.Opcode)||ReferenceEquals(i,waited)||session.RestoredStory964 is not {Running:true} story)return;
        waited=i;storyRan=true;if(!session.Closure.Values.Any(s=>ReferenceEquals(s.Script,script)&&story.Admitted.Contains(s.NumericId)))return;
        Want(session.VoiceAhead968!.Next971(script,i.ByteOffset,PicturesAhead,Sys4CanonicalVoiceAhead968.PictureOf,true));
    }
    private readonly object gate=new object();private readonly List<int> open=new List<int>();private readonly List<int> done=new List<int>();private int working,decoded;private bool running,stopped;
    private List<int> next=new List<int>();private readonly Dictionary<int,Sys4NativeImageRgba> own=new Dictionary<int,Sys4NativeImageRgba>(); // decoded here and not asked for yet
    // The pictures that can follow now, the next one first; it replaces what an earlier call still had to do. A picture that can no longer follow is dropped.
    private void Want(List<int> ids)
    {
        lock(gate)
        {
            next=ids;if(own.Count>0)foreach(int id in own.Keys.Where(id=>!ids.Contains(id)).ToArray())Drop(id);
            open.Clear();foreach(int id in ids)if(id!=working&&!done.Contains(id)&&!open.Contains(id))open.Add(id);
            if(running||stopped||open.Count==0)return;running=true;
        }
        Sys4WorkerStart972.Run(Work);
    }
    private void Drop(int id){Sys4NativeImageRgba.ForgetKept972(own[id]);own.Remove(id);done.Remove(id);Dropped++;}
    private void Work()
    {
        while(true)
        {
            int id;lock(gate){if(open.Count==0){running=false;return;}id=working=open[0];open.RemoveAt(0);}
            Sys4NativeImageRgba? image=null;bool made=false;
            try{image=Sys4NativeImageRgba.DecodeKept963(session.Vfs.ResolveNumeric(id),32,out made);Interlocked.Increment(ref decoded);}
            catch(Exception e)when(e is not OutOfMemoryException){} // the command that asks for this picture reports it
            finally
            {
                lock(gate)
                {
                    done.Add(id);if(made&&!taken){own[id]=image!;if(stopped||!next.Contains(id))Drop(id);}
                    working=0;taken=false;if(done.Count>Remembered)done.RemoveAt(0);Monitor.PulseAll(gate);
                }
            }
        }
    }
    private bool taken;
    // The session ends (load, Title, exit): nothing more is decoded, and what nobody asked for is dropped.
    internal void Stop()
    {
        reading=null;lock(gate){stopped=true;next=new List<int>();open.Clear();foreach(int id in own.Keys.ToArray())Drop(id);}
    }
    // The command of a picture that is being decoded now: waiting for the rest is shorter than doing all of it again.
    internal void Join(int id)
    {
        lock(gate){own.Remove(id);if(working!=id)return;taken=true;Joined++;var watch=System.Diagnostics.Stopwatch.StartNew();while(working==id&&watch.ElapsedMilliseconds<10000)Monitor.Wait(gate,1000);}
    }
}
}
