#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession{internal global::Kamidori.Runtime.Sys4CanonicalVoiceAhead968? VoiceAhead968{get;set;}}
// 970: only reading, for the voices that can follow.
public sealed partial class Sys4Vm
{
    // The place behind the call that led here (level 0: the last one); -1 without one.
    internal int ReturnPlace970(int level)=>(uint)level<(uint)_returnStack.Count?_returnStack.NativeItems[_returnStack.Count-1-level]:-1;
    // The voice of the message that lies so many messages back, as HISTORY asks for it (0x1D0, 0x1D4); 0 without one.
    internal int HistoryVoice970(int back)
    {
        if(back<0||nativeAdvLayouts==null)return 0;
        try{int record=nativeAdvLayouts.QueryHistory(-back).RecordIndex;return record<0?0:Math.Max(0,nativeAdvLayouts.QueryHistoryVoice(record).Resource);}
        catch(NotSupportedException){return 0;} // the command reports its cursor
    }
}
}
namespace Kamidori.Runtime
{
// Which voices can follow. A story names its voices as literals, so the next ones from the current place are decoded on a worker.
// 970: next means along the jumps, calls and both sides of a branch. One script holds many events (SC1100: 27 ends, 107 voices), so
// the next voice in the file mostly belongs to another event. Every command that waits asks again: by then more branches are decided.
// Units speak from a table of 30 voices for each kind of unit (2A9B8C): the Field uses columns 0, 1 and 3 for the units on the map,
// a battle columns 7 to 23 for its two units, a raised level column 24 (974). Only reading; a voice that was not foreseen is decoded by its command as before.
internal sealed class Sys4CanonicalVoiceAhead968
{
    internal const uint Event=0xFEC10,UnitVoices=0x2A9B8C,UnitKind=0x53BB2,UnitState=0x53C16,BattleUnits=0xF29C8,SampleVoices=0xFE824;
    // 974: SHOWGROW@3B0 speaks in its first pass, so its callers prepare it: ADDEXP counts the experience of unit 2A9B89 (about 160 ms before),
    // SHOWCC shows a message about kind 2A9B8B, a battle (most levels rise there) has the time of the whole scene.
    // Column 22 is the line of a unit without health (BTL@D090), so it comes after the lines of the attacks. ROOM needs nothing:
    // it never writes the locals 111 to 115 that it reads for its voices (ROOM@28C, @FE8), so it plays none.
    internal const uint RaisedUnit=0x2A9B89,RaisedKind=0x2A9B8B;private const int GrowthColumn=24;
    internal const int Columns=30,FieldUnits=50,StoryVoicesAhead=8,FieldVoices=24; // the last two are host values
    private static readonly int[] FieldColumns={3,1,0},BattleColumns=Enumerable.Range(7,15).Append(23).Append(22).Append(GrowthColumn).ToArray();
    private const int FollowedInstructions=8000; // host value: about 0.1 ms
    private const uint HistoryMessages=0x276,HistoryPosition=0x277;private const int HistoryRows=6; // HISTORY 0x2460..0x2540: rows 9 to 14
    private readonly Sys4Vm vm;private readonly Action<IEnumerable<int>,int> want;private readonly Func<Sys4Script,string?> name;
    private readonly Dictionary<Sys4Script,(string? Name,(int Offset,int Id)[] Plays)> known=new Dictionary<Sys4Script,(string?,(int,int)[])>();private Sys4Script? last;private Sys4Instruction? asked;private bool history;private (int Messages,int Position) page;
    internal Sys4CanonicalVoiceAhead968(Sys4CanonicalSession session,Sys4CanonicalSoundHost sound)
        :this(session.Core.Vm,sound.VoiceStreams968.WantVoices968,script=>session.Closure.Values.FirstOrDefault(s=>ReferenceEquals(s.Script,script))?.LogicalId){}
    internal Sys4CanonicalVoiceAhead968(Sys4Vm vm,Action<IEnumerable<int>,int> want,Func<Sys4Script,string?> name)
    {this.vm=vm;this.want=want;this.name=name;vm.ManagedInstruction+=Before;}
    private int Global(uint cell)=>vm.TryGetGlobalInteger(cell,out int value)?value:0;
    // A story that is about to run, from its start (-1) or from a saved place. Its callers are not known yet.
    internal void PrepareStory(Sys4Script script,int place)
    {
        if(vm.VoiceTextPlaybackState.NativeField14914==0||Facts(script).Plays is not {Length:>0} plays)return;
        var ids=Next970(script,place<0?script.Instructions[0].ByteOffset:place,null,StoryVoicesAhead,Unwritten(script));
        if(ids.Count==0)ids=plays.Where(p=>p.Offset>=place).Select(p=>p.Id).Distinct().Take(StoryVoicesAhead).ToList();
        if(ids.Count>0)want(ids,0);
    }
    [ThreadStatic]private static Queue<(int Place,int Level)>? ways,lateWays;[ThreadStatic]private static HashSet<uint>? changedCells;[ThreadStatic]private static int[]? visits;[ThreadStatic]private static int visit;
    // The voices that the commands from this place on can play, the nearest first. returns: the places behind the calls that led here.
    // known: the event number, or a flag that this script never writes. Such a branch is decided already, so its other side
    // is followed only if the first one has no voice (another script may still write the global before the branch).
    internal static List<int> Next970(Sys4Script script,int place,Func<int,int>? returns,int count,Func<uint,int?>? known=null)=>Follow971(script,place,returns,count,known,VoiceOf);
    internal static readonly Func<Sys4Instruction,int> VoiceOf=i=>i.Opcode==0xC4&&i.Argument(0).Type==0?unchecked((int)i.Argument(0).RawValue):-1;
    // 971: the same walk finds the next music and the next pictures. A story writes the picture into a global before its picture routine.
    internal static readonly Func<Sys4Instruction,int> MusicOf=i=>i.Opcode is 0xB7 or 0xBF&&i.ArgumentCount==1&&i.Argument(0).Type==0&&(int)i.Argument(0).RawValue>0?(int)i.Argument(0).RawValue:-1;
    internal static readonly Func<Sys4Instruction,int> PictureOf=i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0) is {Type:3,RawValue:StoryPicture}&&i.Argument(1).Type==0&&(int)i.Argument(1).RawValue>0?(int)i.Argument(1).RawValue:-1;
    internal const uint StoryPicture=0xFD41B;
    // From a place of the running script (its callers are known) or of one that is not running yet.
    internal List<int> Next971(Sys4Script script,int place,int count,Func<Sys4Instruction,int> pick,bool running)=>Follow971(script,place,running?vm.ReturnPlace970:null,count,Unwritten(script),pick);
    // pick: the number that one command names, or -1.
    internal static List<int> Follow971(Sys4Script script,int place,Func<int,int>? returns,int count,Func<uint,int?>? known,Func<Sys4Instruction,int> pick)
    {
        // Kept for the next call: this runs in displayed updates and must not leave garbage.
        var ids=new List<int>();var open=ways??=new Queue<(int Place,int Level)>();var late=lateWays??=new Queue<(int Place,int Level)>();var changed=changedCells??=new HashSet<uint>();open.Clear();late.Clear();changed.Clear();
        int words=script.Instructions[script.Instructions.Count-1].ByteOffset/4+1,walked=0;if(visits==null||visits.Length<words||visit==int.MaxValue){visits=new int[Math.Max(words,1<<17)];visit=0;}int mine=++visit;var marks=visits;
        void Go(int to,int level){if((uint)(to>>2)>=(uint)words||marks[to>>2]==mine)return;marks[to>>2]=mine;walked++;open.Enqueue((to,level));}
        // A literal target; -1 goes on behind the command. A computed one is not followed.
        int To(Sys4Argument target,int behind)=>target.Type!=0?-1:target.RawValue==uint.MaxValue?behind:unchecked(Sys4Header.Size+(int)target.RawValue*4);
        void Branch(Sys4Argument target,int behind,int level){if(To(target,behind) is >=0 and var to)Go(to,level);}
        int? Value(Sys4Argument a)=>a.Type==0?unchecked((int)a.RawValue):a.Type==3&&!changed.Contains(a.RawValue)?known?.Invoke(a.RawValue):null;
        // The condition itself, or the comparison directly before it that made it.
        int? Condition(Sys4Instruction jump)
        {
            var c=jump.Argument(0);if(c.Type!=9)return Value(c);
            if(!script.TryGetInstruction(jump.ByteOffset-28,out var made)||made.Opcode is not(0x5A or 0x5B)||made.Argument(0).Type!=9||made.Argument(0).RawValue!=c.RawValue)return null;
            return Value(made.Argument(1)) is int a&&Value(made.Argument(2)) is int b?(a==b)==(made.Opcode==0x5A)?1:0:null;
        }
        Go(place,0);
        while(walked<FollowedInstructions&&ids.Count<count)
        {
            if(open.Count==0){if(late.Count==0||ids.Count>0)break;var other=late.Dequeue();Go(other.Place,other.Level);continue;}
            var (at,level)=open.Dequeue();if(!script.TryGetInstruction(at,out var i))continue;
            int behind=at+4+i.ArgumentCount*8;if(pick(i) is >=0 and var id&&!ids.Contains(id))ids.Add(id);
            switch(i.Opcode)
            {
                case 0x8C:Branch(i.Argument(0),behind,level);break;
                case 0xA0:
                    if(Condition(i) is int decided)
                    {
                        Branch(i.Argument(decided!=0?1:2),behind,level);
                        if(i.Argument(0).Type!=0&&To(i.Argument(decided!=0?2:1),behind) is >=0 and var other)late.Enqueue((other,level));
                    }
                    else{Branch(i.Argument(1),behind,level);Branch(i.Argument(2),behind,level);}
                    break;
                case 0x8F:Branch(i.Argument(0),behind,-1);Go(behind,level);break; // level -1: its end leads to the place behind this call
                case 0x5:if(level>=0&&returns!=null&&returns(level) is >=0 and var back)Go(back,level+1);break;
                case 0x1:case 0x2:case 0x9:break; // the script ends
                default:if(i.Opcode==0x55&&i.Argument(0).Type==3)changed.Add(i.Argument(0).RawValue);Go(behind,level);break;
            }
        }
        return ids;
    }
    private (string? Name,(int Offset,int Id)[] Plays) Facts(Sys4Script script)
    {
        if(!known.TryGetValue(script,out var facts))
            known.Add(script,facts=(name(script),Sys4CanonicalStoryFacts972.Of(script).Voices));
        return facts;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Sys4Script,HashSet<uint>> written=new System.Runtime.CompilerServices.ConditionalWeakTable<Sys4Script,HashSet<uint>>();
    internal static HashSet<uint> WrittenOnce971(Sys4Script script)=>written.GetValue(script,s=>Written970(s)); // a script never changes
    private Func<uint,int?> Unwritten(Sys4Script script)
    {
        var cells=WrittenOnce971(script);
        return cell=>cell!=Event&&cells.Contains(cell)?null:Global(cell); // a story names the event after itself at its end
    }
    // The globals that a command of the script names as anything but a source.
    internal static HashSet<uint> Written970(Sys4Script script)
    {
        var cells=new HashSet<uint>();
        foreach(var i in script.Instructions)for(int n=0;n<i.ArgumentCount;n++)
            if(i.Argument(n) is {Type:3} a&&i.Opcode!=0xA0&&(n==0||i.Opcode is <0x50 or >0x61))cells.Add(a.RawValue);
        return cells;
    }
    // Commands of a story after which some time passes: text, its wait, a picture, a transition, a pause, a menu.
    internal static bool Waits970(uint opcode)=>opcode is 0x6E or 0x196 or 0x72 or 0x21C or 0x28 or 0xC8 or 0x3;
    private void Before(Sys4Script script,Sys4Instruction i)
    {
        bool play=i.Opcode is 0xC4 or 0x1BD or 0x2C0,entered=!ReferenceEquals(script,last);if(!play&&!entered&&!Waits970(i.Opcode)||!play&&!entered&&!history&&ReferenceEquals(i,asked))return; // a pause in a loop asks once
        last=script;asked=i;if(vm.VoiceTextPlaybackState.NativeField14914==0)return; // the voice switch is off: nothing is loaded
        var facts=Facts(script);bool story=facts.Plays.Length>0;history=facts.Name=="HISTORY.BIN";if(!story&&!play&&!entered&&!(history&&Turned()))return;
        var ids=new List<int>();int now=0;
        if(play&&i.ArgumentCount>0)
            try
            {
                int id=vm.ReadReplayOperand698(i.Argument(0));
                // Stored while the text is skipped, or delayed: it is loaded later, by another command or by the pass itself.
                if(i.Opcode==0x2C0||(vm.NativeHostFlagsA5198&0x08000000u)!=0)ids.Add(id);else now=id;
            }catch(InvalidOperationException){} // the command reports its operand
        if(story)ids.AddRange(Next970(script,play?i.ByteOffset+4+i.ArgumentCount*8:i.ByteOffset,vm.ReturnPlace970,StoryVoicesAhead,Unwritten(script)));
        else switch(facts.Name)
        {
            case "BTL.BIN":foreach(int column in BattleColumns)for(uint side=0;side<2;side++)ids.Add(UnitVoice(Global(BattleUnits+side),column));break;
            case "ADDEXP.BIN":if(entered)ids.Add(UnitVoice(Global(RaisedUnit),GrowthColumn));break;
            case "SHOWCC.BIN":if(entered)ids.Add(KindVoice(Global(RaisedKind),GrowthColumn));break;
            case "FIELD.BIN":ids.AddRange(FieldColumns.SelectMany(column=>Enumerable.Range(0,FieldUnits).Where(n=>(Global(UnitState+(uint)n)&1)!=0).Select(n=>UnitVoice(n,column))).Where(id=>id>0).Distinct().Take(FieldVoices));break;
            // The messages on the page, the one under the pointer can be heard again.
            case "HISTORY.BIN":ids.AddRange(HistoryPage());break;
            case "CONFIG4.BIN":ids.AddRange(Enumerable.Range(0,14).Select(k=>Global(SampleVoices+(uint)k)));break;
        }
        ids.RemoveAll(id=>id==0);if(ids.Count>0||now!=0)want(ids,now);
    }
    private (int Messages,int Position) Page(){vm.TryGetLocalInteger(HistoryMessages,out int messages);vm.TryGetLocalInteger(HistoryPosition,out int position);return(messages,position);}
    private bool Turned(){var now=Page();if(now==page)return false;page=now;return true;}
    private IEnumerable<int> HistoryPage(){var (messages,position)=Page();return Enumerable.Range(0,HistoryRows).Select(n=>vm.HistoryVoice970(messages-position-HistoryRows+n));}
    private int UnitVoice(int unit,int column)
    {
        return (uint)unit>=0x64?0:KindVoice(Global(UnitKind+(uint)unit),column);
    }
    private int KindVoice(int kind,int column)=>kind<=0||kind>=1000?0:Global(UnitVoices+(uint)(kind*Columns+column));
}
}
