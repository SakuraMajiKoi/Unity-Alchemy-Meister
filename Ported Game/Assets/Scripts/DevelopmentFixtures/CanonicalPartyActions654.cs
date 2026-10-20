#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Explicit diagnostic only: authored input is the sole mutation path. No item
// grants, bank seeding, direct child entry or persistent owner duplication.
internal sealed class CanonicalPartyActions654:IDisposable
{
    private enum Phase{WeaponTab,RemoveWeapon,RestoreWeapon,ClothingTab,ClothingRefusal,SkillTab,RemoveSkill,RestoreSkill,Complete}
    private readonly Sys4Vm vm;private readonly RouteTrace trace;private readonly Action<Sys4InputSnapshot> stage;
    private readonly Func<uint,int> geometry;private readonly Func<int> commands,publications;private readonly Func<Sys4VmTrace,bool> published;private readonly Action<string> capture;
    private readonly List<string> events;private RouteTableClick? click;private Phase phase;private int commandBaseline,publicationBaseline;
    private int roster,weapon,skill,free,assigned,clothing,clothingFree;private int[] gear=Array.Empty<int>(),skills=Array.Empty<int>();
    private readonly Action<Sys4Script,Sys4Instruction> observe;private bool clothingRefusalSeen,disposed;
    // 658: the FIELD clothing refusal shows an authored modal message (MES 13375, poll
    // loop 0x150C..0x1554 with sleep1). MES dismisses on a full click after one idle
    // button sample (local6 bit2), any position, left or right. One bounded staged click
    // through the same guarded input path; no state write, no skipped message.
    private const int MesResource=13375;
    private int dismissStage,dismissPasses;private long dismissMark;private int[] dismissPoint=Array.Empty<int>();
    internal bool Completed=>phase==Phase.Complete;
    internal string State=>phase.ToString();
    internal CanonicalPartyActions654(Sys4Vm vm,Sys4ResolvedScript fellow,RouteTrace trace,Action<Sys4InputSnapshot> stage,Func<uint,int> geometry,Func<int> commands,Func<int> publications,Func<Sys4VmTrace,bool> published,Action<string> capture,List<string> events)
    {
        this.vm=vm;this.trace=trace;this.stage=stage;this.geometry=geometry;this.commands=commands;this.publications=publications;this.published=published;this.capture=capture;this.events=events;
        Require(fellow.NumericId==17527&&fellow.Script.TryGetInstruction(0x37A0,out var refusal)&&refusal.Opcode==0xB4&&refusal.Argument(0).RawValue==13382,"exact authored clothing-refusal effect");
        observe=(source,instruction)=>{if(ReferenceEquals(source,fellow.Script)&&instruction.ByteOffset==0x37A0&&instruction.Opcode==0xB4)clothingRefusalSeen=true;};vm.ManagedInstruction+=observe;
    }
    internal static void ValidateClosure(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        foreach(var id in new[]{17527,17508,17509,17510,17481,17492,17565,17465,13373,13362})
            Require(scripts.TryGetValue(id,out var source)&&source.NumericId==id,"prepared action helper closure: "+id);
    }
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("PartyActions654: "+why);}
    private int G(uint key)=>vm.TryGetGlobalInteger(key,out var value)?value:0; // same VM ValueOrZero read, never a write
    private uint Gear(int slot)=>checked(0x63905u+(uint)(roster*3+slot));
    private uint Skill(int slot)=>checked(0x63A31u+(uint)(roster*4+slot));
    private int Stock(int id)=>G(checked(0x7EA4Fu+(uint)id));
    private int Assigned(int id)=>G(checked(0x318D48u+(uint)id));
    private void Click(int index,Phase next,int passes)
    {
        click=new RouteTableClick("PartyActions654 "+next,CanonicalPartySmoke652.Point(geometry,index),index,1,stage);
        phase=next;commandBaseline=commands();publicationBaseline=publications();click.Step(vm,trace,passes,false);
    }
    private int VisibleRow(int id)
    {
        Require(G(0xF359A)==0,"first-page source contract");
        var row=-1;
        for(var i=0;i<18;i++)if(G(0x3C9BD5u+(uint)i)==id){Require(row<0,"unique visible item/skill ID");row=i;}
        Require(row>=0,"required owned item/skill is in authored visible rows: "+id);
        return 26+row;
    }
    private void StableNeighbors()
    {
        Require(G(0x2D2843)==roster,"selected roster unchanged");
        for(var i=1;i<3;i++)Require(G(Gear(i))==gear[i],"neighboring equipment unchanged");
        for(var i=1;i<4;i++)Require(G(Skill(i))==skills[i],"neighboring skills unchanged");
        Require(G(checked(0x642C9u+(uint)roster))==clothing&&Stock(clothing)==clothingFree,"clothing ownership unchanged");
    }
    internal void Begin(int passes)
    {
        roster=G(0x2D2843);Require(roster>0&&roster<100,"actual occupied roster selection");
        gear=new[]{G(Gear(0)),G(Gear(1)),G(Gear(2))};skills=new[]{G(Skill(0)),G(Skill(1)),G(Skill(2)),G(Skill(3))};
        weapon=gear[0];skill=skills[0];Require(weapon>0&&weapon<2000&&skill>0,"reachable equipped weapon/skill");
        Require(G(0x2DD428u+(uint)weapon)==11,"normal weapon slot-zero type");
        free=Stock(weapon);assigned=Assigned(weapon);Require(assigned>0&&free<999,"nonoverflow weapon removal");
        clothing=G(checked(0x642C9u+(uint)roster));Require(clothing>0&&clothing<2000&&G(0x2DD428u+(uint)clothing)==2,"authored clothing mapping");clothingFree=Stock(clothing);
        Require(G(0x3220)!=0,"this bounded clothing-refusal diagnostic requires authored message suppression already enabled");
        Require(G(0)==4,"actual FIELD mode, not workshop clothing-changing mode6");
        events.Add("actions-baseline:roster="+roster+" weapon="+weapon+" free="+free+" assigned="+assigned+" skill="+skill+" clothing="+clothing);
        Click(16,Phase.WeaponTab,passes);
    }
    internal void Step(Sys4VmTrace pass,int passes)
    {
        Require(!Completed,"active action diagnostic");
        if(!click!.Complete)
        {
            click.Step(vm,trace,passes);
            if(click.Complete){commandBaseline=commands();publicationBaseline=publications();}
            return;
        }
        if(phase==Phase.ClothingRefusal&&clothingRefusalSeen&&dismissStage<4&&(dismissStage>0||pass.ActiveScriptId==MesResource)){DismissRefusalMessage(passes);return;}
        if(!published(pass)||commands()<=commandBaseline||publications()<=publicationBaseline)return;
        StableNeighbors();
        switch(phase)
        {
            case Phase.WeaponTab:
                Require(G(0xF3599)==1,"weapon tab selected");Click(44,Phase.RemoveWeapon,passes);break;
            case Phase.RemoveWeapon:
                Require(G(Gear(0))==0&&Stock(weapon)==free+1&&Assigned(weapon)==assigned-1,"remove transfers assigned weapon into free stock once");
                Require(G(Skill(0))==skill,"weapon removal preserves skill");events.Add("weapon-removed:"+weapon);capture("party-weapon-removed");Click(VisibleRow(weapon),Phase.RestoreWeapon,passes);break;
            case Phase.RestoreWeapon:
                Require(G(Gear(0))==weapon&&Stock(weapon)==free&&Assigned(weapon)==assigned,"re-equip conserves free plus assigned ownership");
                Require(G(Skill(0))==skill,"re-equip preserves skill");events.Add("weapon-restored:"+weapon);capture("party-weapon-restored");Click(18,Phase.ClothingTab,passes);break;
            case Phase.ClothingTab:
                Require(G(0xF3599)==3,"clothing tab selected");
                {var clothingRow=VisibleRow(clothing);var at=CanonicalPartySmoke652.Point(geometry,clothingRow);dismissPoint=new[]{at[0]+1,at[1]};Click(clothingRow,Phase.ClothingRefusal,passes);}
                break;
            case Phase.ClothingRefusal:
                Require(dismissStage==4,"authored refusal message dismissed by staged click");
                Require(clothingRefusalSeen&&G(Gear(0))==weapon&&Stock(weapon)==free&&Assigned(weapon)==assigned&&G(Skill(0))==skill,"authored clothing refusal preserves equipment/skill");
                events.Add("FIELD-clothing-change-authored-refusal:"+clothing);capture("party-clothing-refused");Click(22,Phase.SkillTab,passes);break;
            case Phase.SkillTab:
                Require(G(0xF3599)==7,"skill tab selected");Click(47,Phase.RemoveSkill,passes);break;
            case Phase.RemoveSkill:
                Require(G(Skill(0))==0&&G(Gear(0))==weapon&&Stock(weapon)==free&&Assigned(weapon)==assigned,"skill removal leaves inventory ownership unchanged");
                var used=0;for(var i=0;i<4;i++){var id=G(Skill(i));if(id!=0)used=unchecked(used+G(0x3A2450u+(uint)id));}
                var cost=G(0x3A2450u+(uint)skill);var cap=G(0x5406F);
                Require(vm.TryGetLocalInteger(0x204C,out var shownUsed)&&shownUsed==used,"published CP matches persistent skill loadout");
                Require(unchecked(used+cost)<=cap,"authored CP guard admits restored skill, including equality");
                // 658 polarity correction: FELLOW 0x3844/0x49D0 eq tmp,L[1BDA+roster],0; jcc tmp,-1,admit -> zero falls through to
                // refusal SE13382; 0x6894 processes only nonzero. Nonzero admits; an unwritten/zero entry is the authored refusal.
                Require(vm.TryGetLocalInteger(0x1BDAu+(uint)roster,out var eligibility)&&eligibility!=0,"actual skill eligibility table admits selected roster");
                events.Add("skill-restore-CP:"+used+"+"+cost+"<="+cap);
                events.Add("skill-removed:"+skill);capture("party-skill-removed");Click(VisibleRow(skill),Phase.RestoreSkill,passes);break;
            case Phase.RestoreSkill:
                Require(G(Skill(0))==skill&&G(Gear(0))==weapon&&Stock(weapon)==free&&Assigned(weapon)==assigned,"skill restored with original persistent loadout");
                events.Add("skill-restored:"+skill);capture("party-skill-restored");phase=Phase.Complete;break;
        }
    }
    private void DismissRefusalMessage(int passes)
    {
        if(++dismissPasses>4000)throw new InvalidOperationException("PartyActions654: refusal message dismissal stage "+dismissStage+" not advanced within 4000 passes");
        void Snap(bool down)=>stage(new Sys4InputSnapshot(true,down,false,false,dismissPoint[0],dismissPoint[1]));
        switch(dismissStage)
        {
            case 0:
                // FELLOW geometry locals are not readable while MES owns the frame; the point was fixed at the row click.
                StableNeighbors();Require(dismissPoint.Length==2,"dismissal point fixed at clothing row click");
                events.Add("FIELD-clothing-refusal-message:"+passes);capture("party-clothing-refusal-message");
                Snap(false);dismissMark=trace.Count;dismissStage=1;break;
            case 1:if(trace.Since(dismissMark,0x108)){Snap(true);dismissMark=trace.Count;dismissStage=2;}break;
            case 2:if(trace.Since(dismissMark,0x108)){Snap(false);dismissMark=trace.Count;dismissStage=3;}break;
            case 3:if(trace.Since(dismissMark,0x108)){dismissStage=4;events.Add("FIELD-clothing-refusal-dismissed:"+passes);}break;
        }
    }
    public void Dispose(){if(disposed)return;vm.ManagedInstruction-=observe;disposed=true;}
}
}
