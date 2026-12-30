#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input only. One numbered save through the authored menus of a restored
// Workshop (System, Save), Town or Map (right click, Save tab) or Field (its
// Save button): page tab, row, the
// authored question if the script asks it, then the next idle menu. It can start
// from any of these menus, so it can be repeated; Leave returns to the main one.
// 971: from a story too: the right click goes to the waiting message or to the choice.
// 970: Load does the same on the Load side; it completes only when the slot is refused, a load ends the session.
internal sealed class CanonicalSave956:IDisposable
{
    private const int PassLimit=20000; // Bound of a broken route, not a native time.
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Func<int> publications;
    private readonly Sys4NativeDeviceInput? device; // 974: a started session has its device from its host.
    private Sys4NativeDeviceInput Device=>device??session.RestoreDeviceInput788!;private Sys4CanonicalDevelopmentInput Bridge=>session.RestoreInputBridge834??session.SaveInput974!;
    private readonly RouteTrace trace;private readonly int mode;private readonly bool tabs; // tabs: the right-click menu of Town and Map.
    private RouteTableClick? click;
    private readonly CanonicalRightClick964 right;private int slot=-1,passes,mark,before;private bool confirm,asked,leaving,titling,rowPressed,loading,switching;private int denied,refusals;private readonly Dictionary<string,int> presses=new();
    internal bool Completed{get;private set;}=true;
    internal bool Asked=>asked; // The script showed its own question.
    internal string Idle{get;private set;}="";
    internal CanonicalSave956(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Func<int> publications,Sys4NativeDeviceInput? device974=null)
    {
        device=device974;
        this.session=session??throw new ArgumentNullException(nameof(session));vm=session.Core.Vm;this.input=input;right=new CanonicalRightClick964(input);this.publications=publications;
        if(session.SaveOwner956==null||!vm.TryGetGlobalInteger(0,out int mode)||!Sys4Vm.SaveModeOpen971(mode))throw new InvalidOperationException("Save956 route needs a restored main screen with its save owner.");
        this.mode=mode;tabs=story||mode is Sys4CanonicalRestoreModes837.Town or Sys4CanonicalRestoreModes837.Map;
        if(mode==Sys4CanonicalRestoreModes837.Workshop871)CanonicalWorkshopSave709.ValidateSources(session.Closure[17736].Script,session.Closure[17576].Script);
        trace=new RouteTrace(vm);
    }
    // confirm false: answer the authored question with No.
    internal void Save(int slot,bool confirm=true)
    {
        if(!Completed||(uint)slot>=Sys4NativeSaveStore949.SlotCount)throw new InvalidOperationException("Save956 route is busy or its slot is invalid.");
        this.slot=slot;this.confirm=confirm;Completed=false;asked=rowPressed=leaving=loading=switching=false;passes=0;mark=-1;before=session.SaveOwner956!.Attempts.Count;
    }
    internal void Load(int slot,bool confirm=true)
    {
        Save(slot,confirm);loading=true;denied=Bridge.DeniedGestures;refusals=vm.NativeLoadRefusals970;
    }
    internal void Leave(){if(!Completed)throw new InvalidOperationException("Save956 route is busy.");leaving=true;Completed=false;passes=0;right.Reset();mark=-1;}
    // Town, or from 972 a story: right click, Title tab, Yes if the script asks. 009 ends the session, so this never completes.
    internal void Title()
    {
        if(!Completed||!tabs)throw new InvalidOperationException("Save956 route is busy or its menu has no Title entry.");
        titling=true;asked=leaving=Completed=false;passes=0;right.Reset();mark=-1;
    }
    private bool story=>mode==Sys4CanonicalStoryRestoreProfile891.Mode;
    // The message wait takes window messages, not the pointer sample.
    private bool waitsMessage;private void OpenStory(){if(waitsMessage){if(right.Busy)return;mark=publications();Device.QueueMouseMessage(1,true);Device.QueueMouseMessage(1,false);waitsMessage=false;}else right.Step();}
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,key));
    // The menus hit-test only after the pointer moved, and remember their own last
    // position across a child menu. The same button therefore gets another pixel.
    private void Press(string why,int[] point,int entry,int ox=0,int oy=0)
    {presses.TryGetValue(why,out int n);presses[why]=n+1;point=new[]{point[0]+n%3,point[1]};click=new RouteTableClick("Save956 "+why,point,entry,1,input,ox,oy);mark=publications();click.Step(vm,trace,passes,false);}
    private void Answer(int row)=>Press("answer "+row,new[]{L((uint)(0x11+row))+(L((uint)(0x39+4*row))+L((uint)(0x3A+4*row)))/2+L(0),L((uint)(0x25+row))+(L((uint)(0x3B+4*row))+L((uint)(0x3C+4*row)))/2+L(1)},row,L(0),L(1)); // SBUNKI row.
    private int[] SavePoint(int entry)=>CanonicalWorkshop674.Point(L,entry,7,0x6F,0x0B,0x3D,0x137);
    private const int ChoiceIdle=0xCC8; // BUNKI's input loop.
    private string IdleMenu(Sys4VmTrace t)
    {
        if(story)
        {
            waitsMessage=t.StopOpcode==0x72&&t.StopLabel=="native-message-wait-pending";if(waitsMessage)return t.ActiveScriptName;
            if(t.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,ChoiceIdle))return t.ActiveScriptName;
        }
        foreach(var (name,at) in new[]{("STUDIO.BIN",0x10C0),("STUDIO5.BIN",0x1C8),("TOWN.BIN",0xBAC),("ALLMAP.BIN",0x1CB0),("FIELD.BIN",0x5284),("FELLOW.BIN",0xEC0),("SAVE.BIN",0xB0C),("SBUNKI.BIN",0xCA8)})
            if(t.ActiveScriptName==name&&CanonicalRoutePass570.IsAuthoredShortSleep(t,at))return name;
        return "";
    }
    internal void Step(Sys4VmTrace t)
    {
        if(Completed||Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t)||CanonicalRoutePass570.IsEmptyShortSleepPoll(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("Save956 route did not finish: slot="+slot+" leaving="+leaving+" at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X"));
        if(click!=null&&!click.Complete){click.Step(vm,trace,passes);return;}
        string at=IdleMenu(t);
        if(leaving)
        {
            if((story?waitsMessage||at=="BUNKI.BIN":at==Sys4CanonicalRestoreModes837.Source855(mode))&&!right.Busy){Finish(at);return;}
            if(at.Length!=0||right.Busy)right.Step();
            return;
        }
        if(loading&&at=="SAVE.BIN"&&rowPressed&&(Bridge.DeniedGestures>denied||vm.NativeLoadRefusals970>refusals)){Finish(at);return;}
        if(!titling&&(switching||at=="SAVE.BIN"&&vm.TryGetGlobalInteger(0xFD40F,out int side)&&side!=(loading?1:0)))
        {
            // The list shows the other side: back to its menu first.
            if(!switching){switching=true;right.Reset();}
            if(right.Busy||at=="SAVE.BIN")right.Step();else if(at.Length!=0){switching=false;right.Reset();mark=-1;}
            return;
        }
        if(at.Length==0||publications()<=mark){if(tabs&&right.Busy)right.Step();return;}
        if(titling)
        {
            if(at=="SBUNKI.BIN"){asked=true;Answer(0);}
            else if(at=="FELLOW.BIN"){right.Reset();Press("Title tab",CanonicalWorkshop674.Point(L,5,1,5,0x195,0x1F9,0),5);}
            else if(story)OpenStory();else right.Step();
            return;
        }
        var owner=session.SaveOwner956!;
        if(owner.Attempts.Count>before)
        {
            // The authored menu closes after a success and stays open otherwise.
            if(!owner.Saving&&(at=="SAVE.BIN")==(owner.Attempts[before].Result!=0))Finish(at);
            return;
        }
        if(at=="SBUNKI.BIN")
        {
            if(!rowPressed)throw new InvalidOperationException("Save956 route met a question that it did not cause.");
            asked=true;Answer(confirm?0:1);return;
        }
        if(at=="SAVE.BIN")
        {
            if(rowPressed){if(!asked||confirm)throw new InvalidOperationException("Save956 row press had no authored effect.");Finish(at);return;} // Answered No.
            if(!vm.TryGetGlobalInteger(0x4F1,out int page))throw new InvalidOperationException("Save956 page is not known.");
            int wanted=slot/Sys4CanonicalDevelopmentInput.SaveRows,entry=slot%Sys4CanonicalDevelopmentInput.SaveRows;
            if(page!=wanted){Press("page "+wanted,SavePoint(Sys4CanonicalDevelopmentInput.SaveFirstPage+wanted),Sys4CanonicalDevelopmentInput.SaveFirstPage+wanted);return;}
            if(L((uint)(0x15C+slot))!=slot)throw new InvalidOperationException("Save956 row does not name slot "+slot+".");
            rowPressed=true;Press("row "+entry,SavePoint(entry),entry);
        }
        else if(at=="STUDIO.BIN")Press("System",CanonicalWorkshop674.Point(L,4,0,0xCC,4,0x68,0x25C),4);
        else if(at=="STUDIO5.BIN"){int row=loading?1:0;Press("System row "+row,CanonicalWorkshop674.Point(L,row,1,5,0x195,0x1F9,0),row);}
        else if(at=="FELLOW.BIN"){int tab=loading?3:2;right.Reset();Press("tab "+tab,CanonicalWorkshop674.Point(L,tab,1,5,0x195,0x1F9,0),tab);}
        else if(at=="FIELD.BIN"){int entry=loading?14:13;Press("Field entry "+entry,CanonicalPartyEntry623.ReadFieldPoint(vm,entry),entry);}
        else if(story)OpenStory();else right.Step(); // Town and Map open their menu.
    }
    private void Finish(string at){Idle=at;Completed=true;click=null;input(Sys4InputSnapshot.AvailableIdle);}
    public void Dispose()=>trace.Detach();
}
}
