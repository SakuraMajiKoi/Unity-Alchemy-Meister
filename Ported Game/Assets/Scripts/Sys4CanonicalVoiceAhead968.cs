#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4CanonicalSession{internal global::Kamidori.Runtime.Sys4CanonicalVoiceAhead968? VoiceAhead968{get;set;}}
}
namespace Kamidori.Runtime
{
// Which voices can follow. A story names its voices as literals, so the next ones after the current place are decoded on a worker.
// Units speak from a table of 30 voices for each kind of unit (2A9B8C): the Field uses columns 0, 1 and 3 for the units on the map,
// a battle columns 7 to 23 for its two units. Only reading; a voice that was not foreseen is decoded by its command as before.
internal sealed class Sys4CanonicalVoiceAhead968
{
    internal const uint UnitVoices=0x2A9B8C,UnitKind=0x53BB2,UnitState=0x53C16,BattleUnits=0xF29C8,SampleVoices=0xFE824;
    private const int Columns=30,FieldUnits=50,StoryVoicesAhead=4,FieldVoices=24; // the last two are host values
    private static readonly int[] FieldColumns={3,1,0},BattleColumns=new[]{22}.Concat(Enumerable.Range(7,15)).Append(23).ToArray();
    private readonly Sys4Vm vm;private readonly Action<IEnumerable<int>> want;private readonly Func<Sys4Script,string?> name;
    private readonly Dictionary<Sys4Script,(string? Name,(int Offset,int Id)[] Plays)> known=new Dictionary<Sys4Script,(string?,(int,int)[])>();private Sys4Script? last;
    internal Sys4CanonicalVoiceAhead968(Sys4CanonicalSession session,Sys4CanonicalSoundHost sound)
        :this(session.Core.Vm,sound.VoiceStreams968.WantVoices968,script=>session.Closure.Values.FirstOrDefault(s=>ReferenceEquals(s.Script,script))?.LogicalId){}
    internal Sys4CanonicalVoiceAhead968(Sys4Vm vm,Action<IEnumerable<int>> want,Func<Sys4Script,string?> name)
    {this.vm=vm;this.want=want;this.name=name;vm.ManagedInstruction+=Before;}
    private int Global(uint cell)=>vm.TryGetGlobalInteger(cell,out int value)?value:0;
    // A story that is about to run, from its start (-1) or from a saved place.
    internal void PrepareStory(Sys4Script script,int after)
    {if(vm.VoiceTextPlaybackState.NativeField14914!=0&&Next(Facts(script).Plays,after) is {Count:>0} ids)want(ids);}
    private static List<int> Next((int Offset,int Id)[] plays,int after)=>plays.Where(p=>p.Offset>after).Select(p=>p.Id).Distinct().Take(StoryVoicesAhead).ToList();
    private (string? Name,(int Offset,int Id)[] Plays) Facts(Sys4Script script)
    {
        if(!known.TryGetValue(script,out var facts))
            known.Add(script,facts=(name(script),script.Instructions.Where(x=>x.Opcode==0xC4&&x.ArgumentCount==1&&x.Argument(0).Type==0).Select(x=>(x.ByteOffset,unchecked((int)x.Argument(0).RawValue))).ToArray()));
        return facts;
    }
    private void Before(Sys4Script script,Sys4Instruction i)
    {
        bool play=i.Opcode is 0xC4 or 0x1BD or 0x2C0,entered=!ReferenceEquals(script,last);if(!play&&!entered)return;
        last=script;if(vm.VoiceTextPlaybackState.NativeField14914==0)return; // the voice switch is off: nothing is loaded
        var facts=Facts(script);var ids=new List<int>();
        // Stored while the text is skipped, or delayed: it is loaded later, by another command or by the pass itself.
        if(play&&i.ArgumentCount>0&&(i.Opcode==0x2C0||(vm.NativeHostFlagsA5198&0x08000000u)!=0))
            try{ids.Add(vm.ReadReplayOperand698(i.Argument(0)));}catch(InvalidOperationException){} // the command reports its operand
        if(facts.Plays.Length>0)ids.AddRange(Next(facts.Plays,play?i.ByteOffset:i.ByteOffset-1));
        else switch(facts.Name)
        {
            case "BTL.BIN":foreach(int column in BattleColumns)for(uint side=0;side<2;side++)ids.Add(UnitVoice(Global(BattleUnits+side),column));break;
            case "FIELD.BIN":ids.AddRange(FieldColumns.SelectMany(column=>Enumerable.Range(0,FieldUnits).Where(n=>(Global(UnitState+(uint)n)&1)!=0).Select(n=>UnitVoice(n,column))).Where(id=>id>0).Distinct().Take(FieldVoices));break;
            case "CONFIG4.BIN":ids.AddRange(Enumerable.Range(0,14).Select(k=>Global(SampleVoices+(uint)k)));break;
        }
        ids.RemoveAll(id=>id==0);if(ids.Count>0)want(ids);
    }
    private int UnitVoice(int unit,int column)
    {
        if((uint)unit>=0x64)return 0;int kind=Global(UnitKind+(uint)unit);
        return kind<=0||kind>=1000?0:Global(UnitVoices+(uint)(kind*Columns+column));
    }
}
}
