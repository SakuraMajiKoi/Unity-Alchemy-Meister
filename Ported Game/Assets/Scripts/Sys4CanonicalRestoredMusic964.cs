#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Kamidori.Scripting;
namespace Kamidori.Runtime
{
// The music that a restored session is about to start. Like the original
// (0048BD20: open, decode three quarters of a buffer, then stream), the play
// command decodes the first 1.5 s itself, but the port's codec is a process of its
// own and needs about 100 ms for that. The next track is known earlier: the
// scripts write it into a global (stage 140417, its pending change FD3A7, battle
// 4FDC4) before the command that plays it, and a story names its tracks as
// literals. So exactly these tracks are decoded on a worker when they become
// known, and the command takes the result (535). Nothing is started, stopped or
// changed here. An unreadable file is left to its command, which reports it.
internal sealed class Sys4CanonicalRestoredMusic964
{
    internal const uint StageMusic=0x140417,PendingStageMusic=0xFD3A7,BattleMusic=0x4FDC4;
    private const int Loop=1,Once=0,PassesBetweenChecks=20,StoryTracksAhead=2; // host values, not native ones
    private const int SavedModeField=4;
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Sys4CanonicalSoundHost sound;
    private readonly int[] townMusic,stageEndMusic;private readonly Dictionary<uint,int> seen=new Dictionary<uint,int>();
    private readonly HashSet<(int Id,int Mode)> refused=new HashSet<(int,int)>();
    private readonly Dictionary<Sys4Script,(int Offset,int Id)[]> literals=new Dictionary<Sys4Script,(int,int)[]>();private int passes;private string? place;
    private readonly Dictionary<int,Sys4NativePcmResource> known=new Dictionary<int,Sys4NativePcmResource>(); // the files are kept by the sound catalogue anyway
    private readonly Dictionary<int,Task<Sys4NativePcmResource>> reads=new Dictionary<int,Task<Sys4NativePcmResource>>();
    internal int Started{get;private set;}internal int Waits{get;private set;}internal double WaitWorstMilliseconds{get;private set;}
    internal Sys4CanonicalRestoredMusic964(Sys4CanonicalSession session,Sys4CanonicalSoundHost sound,IEnumerable<int> townMusic)
    {
        this.session=session??throw new ArgumentNullException(nameof(session));this.sound=sound??throw new ArgumentNullException(nameof(sound));vm=session.Core.Vm;
        this.townMusic=townMusic.Where(id=>id>0).Distinct().ToArray();
        stageEndMusic=session.Closure.Values.Where(s=>s.LogicalId=="STAGECLEAR.BIN").SelectMany(s=>s.Script.Instructions)
            .Where(i=>i.Opcode==0xB9&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
        vm.ManagedInstruction+=BeforeInstruction;
    }
    // Keeps one copy that no play command has taken yet.
    private readonly Queue<(int Id,int Mode)> wanted=new Queue<(int,int)>();
    private void Want(int id,int mode){if(id>0&&!wanted.Contains((id,mode)))wanted.Enqueue((id,mode));}
    private bool Ensure(int id,int mode)
    {
        if(id<=0||refused.Contains((id,mode)))return false;
        if(!known.TryGetValue(id,out var resource))
        {
            // The first read of a file can wait for the disk (97 ms seen), so it happens on a worker and a later pass goes on here.
            if(!reads.TryGetValue(id,out var read))
            {
                if(sound.Pcm.ReadForPreparation964(id) is not {} open){refused.Add((id,mode));return false;}
                reads.Add(id,read=Sys4WorkerStart972.Run(open));
            }
            if(!read.IsCompleted){Want(id,mode);return true;}
            if(read.Status!=TaskStatus.RanToCompletion){_=read.Exception;refused.Add((id,mode));return false;} // its command reads it again and reports
            known.Add(id,resource=read.Result);reads.Remove(id);sound.Pcm.Retain964(resource);
        }
        if(sound.Streams.HasSpare964(resource,mode,out bool failed))return false;
        if(failed){refused.Add((id,mode));return false;}
        sound.Streams.PrepareAhead964(resource,sound.Bank,mode);Started++;return true;
    }
    // 972: the first tracks of the stories that the Town offers now, all asked for at once (one a pass): a click can follow soon.
    private readonly HashSet<int> offered972=new HashSet<int>();internal int Released972{get;private set;}
    private int Offers972=>Math.Max(0,Sys4NativeOggPreparedStreams.WaitingCopies964-townMusic.Length);
    internal void OfferStories972(IEnumerable<int> tracks){foreach(int id in tracks.Where(id=>!townMusic.Contains(id)).Take(Offers972)){offered972.Add(id);Want(id,Loop);}}
    // The Town is left: the tracks that the story did not take or ask for end their codec processes.
    internal void LeaveTown972()
    {
        foreach(int id in offered972)
        {
            for(int n=wanted.Count;n>0;n--){var next=wanted.Dequeue();if(next!=(id,Loop))wanted.Enqueue(next);}
            if(known.TryGetValue(id,out var resource))Released972+=sound.Streams.Release972(resource,Loop);
        }
        offered972.Clear();
    }
    internal Sys4NativePcmResource? Known971(int id)=>known.TryGetValue(id,out var resource)?resource:null;
    private int Global(uint cell)=>vm.TryGetGlobalInteger(cell,out int value)?value:0;
    internal void AfterPass(Sys4VmTrace trace)
    {
        if(wanted.Count!=0){var next=wanted.Dequeue();Ensure(next.Id,next.Mode);}
        // A new value of one of these cells: its play command follows within the next seconds.
        foreach(uint cell in new[]{StageMusic,PendingStageMusic,BattleMusic})
        {
            int id=Global(cell);bool first=!seen.TryGetValue(cell,out int before);if(!first&&before==id)continue;
            seen[cell]=id;if(!first||cell!=BattleMusic)Want(id,Loop);
        }
        // Used copies are replaced one at a time while a place waits for input.
        if(trace.StopOpcode!=0xC8||trace.FrameExecutedInstructionCount==0)return;
        if(trace.ActiveScriptName!=place){place=trace.ActiveScriptName;passes=0;} // a new place: its first pass asks at once
        if(passes++%PassesBetweenChecks!=0)return;
        if(trace.ActiveScriptName=="FIELD.BIN"&&Global(0)==SavedModeField)
        {if(!(Ensure(Global(StageMusic),Loop)||Ensure(Global(BattleMusic),Loop)))foreach(int id in stageEndMusic)if(Ensure(id,Once))break;}
        else if(trace.ActiveScriptName is "TOWN.BIN" or "ALLMAP.BIN" or "STUDIO.BIN")
        {
            foreach(int id in townMusic)if(Ensure(id,Loop))return;
            foreach(int id in offered972)if(Ensure(id,Loop))return;
        }
    }
    // The story is about to run: its first tracks. Each play command then prepares the next ones.
    internal void PrepareStory(Sys4Script script)=>Ahead(script,-1);
    internal void PrepareSavedStory965(Sys4Script script,int place)=>Ahead(script,place);
    private void Ahead(Sys4Script script,int after,bool running=false)
    {
        // 971: one script holds many events, so the next track in the file mostly belongs to another one (SC0510, event 512: its first track
        // was never prepared and its command took 120 ms and more). The next ones along the calls and branches, as for the voices.
        if(session.VoiceAhead968?.Next971(script,after<0?script.Instructions[0].ByteOffset:after,StoryTracksAhead,Sys4CanonicalVoiceAhead968.MusicOf,running) is {Count:>0} next)
        {
            if(!literals.ContainsKey(script))literals.Add(script,Sys4CanonicalStoryFacts972.Of(script).Music);
            foreach(int id in next){offered972.Remove(id);Want(id,Loop);}return;
        }
        if(!literals.TryGetValue(script,out var plays))
            literals.Add(script,plays=Sys4CanonicalStoryFacts972.Of(script).Music);
        foreach(int id in plays.Where(p=>p.Offset>after).Select(p=>p.Id).Distinct().Take(StoryTracksAhead))Want(id,Loop);
    }
    private void BeforeInstruction(Sys4Script script,Sys4Instruction i)
    {
        if(i.Opcode is not (0xB7 or 0xB9 or 0xBF)||i.ArgumentCount!=1)return;
        // A copy still in work is finished first: that takes no longer than decoding the same part again here.
        int id;try{id=vm.ReadReplayOperand698(i.Argument(0));}catch(InvalidOperationException){return;} // the command reports its operand
        offered972.Remove(id);if(known.TryGetValue(id,out var resource)&&sound.Streams.Pending964(resource,i.Opcode==0xB9?Once:Loop) is {} work)
        {
            long began=System.Diagnostics.Stopwatch.GetTimestamp();Task.WaitAny(new[]{work},60000);Waits++;
            WaitWorstMilliseconds=Math.Max(WaitWorstMilliseconds,(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency);
        }
        if(literals.ContainsKey(script))Ahead(script,i.ByteOffset+4+i.ArgumentCount*8,true);
    }
}
}
