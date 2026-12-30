#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Input only, for the 972 player runs; the headless probe runs the same classes (--drive972).

// A session that starts at a waiting story message: the loaded message, and with a slot one more,
// a save through the story's own menu and its Title entry (009). look is called at each message.
internal sealed class CanonicalStoryLoad972:IDisposable
{
    internal const string Waiting="native-message-wait-pending";
    private const int SettleMs=600,PassLimit=60000; // Test choices and the bound of a broken route, not native values.
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<string> look;private readonly int slot;private readonly CanonicalSave956? save;
    private readonly System.Diagnostics.Stopwatch still=new System.Diagnostics.Stopwatch();private int answered=-1,shown,passes,stage;private int Further=>save==null?0:1; // original save 67 has one more message before its choice
    internal bool Completed{get;private set;}internal bool Titling=>stage==3;internal Action? Saved;
    internal CanonicalStoryLoad972(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Action<string> look,int slot)
    {
        this.session=session;vm=session.Core.Vm;this.look=look;this.slot=slot;
        if(slot>=0)save=new CanonicalSave956(session,CanonicalInputTimes963.Watch(input),()=>session.RestoreNativePresents827);
    }
    internal static bool Waits(Sys4VmTrace t)=>t.StopOpcode==0x72&&t.StopLabel==Waiting;
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;
        if(++passes>PassLimit)throw new InvalidOperationException("StoryLoad972 did not finish at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+" stage="+stage+" shown="+shown);
        if(stage!=0)
        {
            save!.Step(t);if(stage==3||!save.Completed)return; // 009 ends the session at stage 3.
            if(stage==1){Saved?.Invoke();save.Leave();stage=2;}else{save.Title();stage=3;}
            return;
        }
        if(t.ActiveScriptName=="BUNKI.BIN")throw new InvalidOperationException("StoryLoad972 met a choice after "+shown+" messages.");
        // Other passes lie between the passes of one wait; the count of completed waits tells the messages apart.
        if(!Waits(t)||vm.NativeMessageWaitCompletions==answered)return;
        if(!still.IsRunning){still.Restart();return;}
        if(still.ElapsedMilliseconds<SettleMs)return;
        still.Reset();look(shown==0?"loaded":"message"+shown);
        if(shown++<Further)
        {
            answered=vm.NativeMessageWaitCompletions;var device=session.RestoreDeviceInput788!;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);return;
        }
        if(save==null){Completed=true;return;}
        save.Save(slot);stage=1;
    }
    // The text state of the waiting message, and separately what identifies the message: numbers and hashes only, no spaces (the marker check of the runner).
    internal static string State(Sys4CanonicalSession session)
    {
        var t=session.Core.Vm.TextState;var name=session.Cold.AdvLayouts.Require(9);
        return "size="+t.FontSize+";weight="+t.FontWeight+";fill="+t.PrimaryColorBgr.ToString("X6")+";edge="+t.SecondaryColorBgr.ToString("X6")+";effect="+t.NativeField55C+";spacing="+t.NativeField564+";secondary="+t.SecondaryFontSize+";namePen="+name.Word(0x1c)+","+name.Word(0x20);
    }
    internal static string Message(Sys4CanonicalSession session)
    {
        var vm=session.Core.Vm;var log=vm.CaptureNativeHistory950().Records;
        return "block="+vm.NativeContextBlockWord5800C(1).ToString("X")+";text="+(log.Length==0?"none":Hash(log[log.Length-1].Text.ToArray()))+";glyphs="+Records(session,55000)+";name="+Records(session,59000);
    }
    private static string Records(Sys4CanonicalSession session,int first)
    {
        var words=new uint[185];var all=new List<uint>();int count=0;
        for(int id=first;id<first+1000;id++){if(!session.Core.Registry.TryGetExisting(id,out var r))continue;r!.CopyWordsTo(words);count++;all.Add((uint)id);all.AddRange(words);}
        return count+"/"+Hash(all.SelectMany(BitConverter.GetBytes).ToArray());
    }
    private static string Hash(byte[] bytes)=>BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes),0,8).Replace("-","").ToLowerInvariant();
    public void Dispose()=>save?.Dispose();
}
// 973: a load chosen inside a running story, by input only. From a Town session first its third row, which starts a story there (original
// save 5), and three messages; a story session as it is. Then the Load side of the story's menu, the row of the slot, Yes. The load ends the
// session, so this never completes; a refusal fails the run.
internal sealed class CanonicalLoadInside973:IDisposable
{
    private const int SettleMs=600,PassLimit=60000,TownRow=2,TownMessages=3; // Test choices and the bound of a broken route, not native values.
    private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Action<Sys4InputSnapshot> input;private readonly Action<string> look;private readonly int slot;private readonly bool town;
    private readonly System.Diagnostics.Stopwatch still=new System.Diagnostics.Stopwatch();private RouteTrace? trace;private RouteTableClick? row;private CanonicalSave956? menu;private int answered=-1,shown,passes;
    internal CanonicalLoadInside973(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Action<string> look,int slot)
    {
        this.session=session;vm=session.Core.Vm;this.input=CanonicalInputTimes963.Watch(input);this.look=look;this.slot=slot;
        town=vm.TryGetGlobalInteger(0,out int mode)&&mode==Sys4CanonicalRestoreModes837.Town;
    }
    private int L(uint key)=>vm.TryGetLocalInteger(key,out int n)?n:throw new InvalidOperationException("Town live geometry missing.");
    internal void Step(Sys4VmTrace t)
    {
        if(menu!=null)
        {
            if(++passes>PassLimit)throw new InvalidOperationException("LoadInside973 did not load slot "+slot+".");
            menu.Step(t);if(menu.Completed)throw new InvalidOperationException("The load of slot "+slot+" inside a story was refused.");return;
        }
        if(Sys4CanonicalFrameHost.IsBlockedHostPass(t)||Sys4CanonicalFrameHost.IsInstructionBudgetPass(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("LoadInside973 did not finish at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+" shown="+shown);
        if(town&&row==null){trace=new RouteTrace(vm);row=new RouteTableClick("Load973 town row",CanonicalWorkshop674.Point(L,TownRow,0xB,0xF,0x19F,0x203,0x267),TownRow,1,input);row.Step(vm,trace,passes,false);return;}
        if(row!=null&&!row.Complete){row.Step(vm,trace!,passes,false);return;}
        if(t.ActiveScriptName=="BUNKI.BIN")throw new InvalidOperationException("LoadInside973 met a choice after "+shown+" messages.");
        if(!CanonicalStoryLoad972.Waits(t)||vm.NativeMessageWaitCompletions==answered)return;
        if(!still.IsRunning){still.Restart();return;}
        if(still.ElapsedMilliseconds<SettleMs)return;
        still.Reset();look(shown==0?"story":"story"+shown);
        if(shown++<(town?TownMessages:0)){answered=vm.NativeMessageWaitCompletions;var device=session.RestoreDeviceInput788!;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);return;}
        passes=0;menu=new CanonicalSave956(session,input,()=>session.RestoreNativePresents827);menu.Load(slot);
    }
    public void Dispose(){menu?.Dispose();trace?.Detach();}
}
// From the idle Town of a loaded save: the first stage of the world map that opens, the Party page with every unit, back,
// one unit deployed if none stands there, one move, and the Party page again. The user's stop of 970A was the first page.
internal sealed class CanonicalMapParty972:IDisposable
{
    private const uint Active=0x53C16,Category=0x60CAE,Column=0x60CE0,Row=0x60D12,Stage=0x378B,Selected=0xF3595,Unit=0x2D2843,Pages=0x3C5D44,Listed=0x3C5D45,Count=0x3C5D4B;
    private const int Party=10,NextPage=7,FirstUnit=9,DeployButton=51,EndMove=8,PassLimit=120000,Own=9; // Entries: FELLOW@57A8..5834, SELBOMB; PassLimit bounds a broken route.
    private readonly Sys4Vm vm;private readonly CanonicalPress964 press;private readonly Action<string> shown;private readonly IEnumerator<int> route;private string at="";private int passes;private bool opening;
    internal bool Completed{get;private set;}internal string Part{get;private set;}="enter-map";internal List<double> OpenMs{get;}=new List<double>();internal List<string> Notes{get;}=new List<string>();internal int StageNumber=>G(Stage);
    internal CanonicalMapParty972(Sys4CanonicalSession session,Action<Sys4InputSnapshot> input,Action<string> shown)
    {
        vm=session.Core.Vm;press=new CanonicalPress964(input);this.shown=shown;route=Route().GetEnumerator();
        if(G(0)!=Sys4CanonicalRestoreModes837.Town)throw new InvalidOperationException("MapParty972 starts in a Town.");
    }
    internal void Step(Sys4VmTrace t)
    {
        if(Completed)return;
        if(opening&&t.ActiveScriptName=="FELLOW.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xEC0)){opening=false;OpenMs.Add(CanonicalInputTimes963.Since(CanonicalInputTimes963.LastPress));}
        if(!CanonicalPress964.Deciding(t))return;
        if(++passes>PassLimit)throw new InvalidOperationException("MapParty972 did not finish at "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+" part="+Part);
        if(!press.Settled(t))return;
        at=t.ActiveScriptName??"";if(!route.MoveNext())Completed=true;
    }
    private int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
    private int L(uint k)=>vm.TryGetLocalInteger(k,out int n)?n:vm.ReadReplayOperand698(new Sys4Argument(9,k));
    private void Click(int[] point)=>press.Start(false,point[0],point[1]);
    private void Back()=>press.Start(true);
    private void Must(string script){if(at!=script)throw new InvalidOperationException("MapParty972 "+Part+": "+at+" instead of "+script);}
    private int[]? Entry(int entry,uint bounds,uint rectangles,uint xs,uint ys,uint count){try{return CanonicalWorkshop674.Point(L,entry,bounds,rectangles,xs,ys,count);}catch(InvalidOperationException){return null;}} // no rectangle: not offered
    private int[] Page(int entry)=>CanonicalWorkshop674.Point(L,entry,1,5,0x195,0x1F9,0);
    private int OnMap()=>Enumerable.Range(1,Own).Count(u=>(G(Active+(uint)u)&1)!=0&&G(Category+(uint)u)==1);
    // Every wait is the next place where the script idles.
    private IEnumerable<int> Route()
    {
        Must("TOWN.BIN");Click(CanonicalWorkshop674.Point(L,2+L(0x298),0xB,0xF,0x19F,0x203,0x267));yield return 0;Must("ALLMAP.BIN"); // the last row leads to the world map
        for(int e=4;at!="FIELD.BIN"&&e<L(0x27F);e++)
        {
            if(Entry(e,0xD,0x11,0x1A1,0x205,0x27F) is not {} place)continue;Click(place);yield return 0;if(at!="SELSTAGE.BIN")continue;
            for(int r=2;at=="SELSTAGE.BIN"&&r<L(0x27F);r++)
            {
                if(Entry(r,0xE,0x12,0x1A2,0x206,0x27F) is not {} row)continue;Click(row);yield return 0;
                for(int n=0;n<12&&at is "MES.BIN" or "AIM.BIN";n++){press.Start(false);yield return 0;}
                if(at!="ORGANIZE.BIN")continue;
                if(L(0x424)==0)throw new InvalidOperationException("MapParty972: the party of this save is not ready."); // entry 28 begins once L[424] allows it
                var begin=Entry(28,1,5,0x195,0x1F9,0)??Page(27);begin[0]+=L(0x425);Click(begin);yield return 0;
                for(int n=0;n<12&&at is "MES.BIN" or "AIM.BIN";n++){press.Start(false);yield return 0;}
            }
            if(at=="SELSTAGE.BIN"){Back();yield return 0;}
        }
        Must("FIELD.BIN");
        foreach(int wait in Visit(1))yield return wait;
        if(OnMap()==0)
        {
            Part="deploy";Click(CanonicalPartyEntry623.ReadFieldPoint(vm,0));yield return 0;Must("FELLOW.BIN");Click(Page(FirstUnit));yield return 0;
            if(at=="FELLOW.BIN"){Click(Page(DeployButton));yield return 0;}
            Must("FIELD.BIN"); // the cells beside the gate, which the map now shows in its centre
            foreach(var (dx,dy) in new[]{(0,80),(-80,0),(80,0),(0,-80)})
            {
                int[]? cell=Points().Select(p=>p.Point).FirstOrDefault(q=>Math.Abs(q[0]-512-dx)<20&&Math.Abs(q[1]-288-dy)<20);if(cell==null)continue;
                Click(cell);yield return 0;if(OnMap()>0)break;
            }
            if(OnMap()==0)throw new InvalidOperationException("MapParty972 deployed no unit.");
        }
        Part="move";int unit=Enumerable.Range(1,Own).First(u=>(G(Active+(uint)u)&1)!=0&&G(Category+(uint)u)==1);
        (int X,int Y) Where()=>(G(Column+(uint)unit),G(Row+(uint)unit));var from=Where();
        for(int n=0;at!="FIELD.BIN"&&n<4;n++){Back();yield return 0;}
        Click(Points().First(p=>p.Cell==from).Point);yield return 0;
        foreach(var target in Points().Where(p=>p.Cell!=from).OrderBy(p=>Math.Abs(p.Cell.X-from.X)+Math.Abs(p.Cell.Y-from.Y)).Take(4).ToArray())
        {
            Click(target.Point);yield return 0;if(Where()!=from)break;
            if(at!="FIELD.BIN"){Back();yield return 0;}
        }
        if(Where()==from)throw new InvalidOperationException("MapParty972 moved no unit.");
        if(at=="SELBOMB.BIN"){Click(Page(EndMove));yield return 0;} // the first command ends the move
        Must("FIELD.BIN");Notes.Add("moved;unit="+unit+";from="+from.X+","+from.Y+";to="+Where().X+","+Where().Y);
        foreach(int wait in Visit(2))yield return wait;
    }
    private IEnumerable<int> Visit(int number)
    {
        var units=new List<int>();Part="open"+number;opening=true;Click(CanonicalPartyEntry623.ReadFieldPoint(vm,Party));yield return 0;Must("FELLOW.BIN");shown("party"+number);
        Part="units"+number;int pages=Math.Max(1,G(Pages));
        for(int page=0;page<pages;page++)
        {
            for(int n=0;n<G(Count);n++)
            {
                if(n!=G(Selected)){Click(Page(FirstUnit+n));yield return 0;}
                int unit=G(Listed+(uint)n);if(at!="FELLOW.BIN"||G(Unit)!=unit)throw new InvalidOperationException("MapParty972: unit "+unit+" is not selected but "+G(Unit)+" in "+at);units.Add(unit);
            }
            if(pages>1){Click(Page(NextPage));yield return 0;}
        }
        Part="close"+number;for(int n=0;at!="FIELD.BIN"&&n<4;n++){Back();yield return 0;}
        Must("FIELD.BIN");Notes.Add("visit="+number+";units="+string.Join(",",units)+";pages="+pages);
    }
    // The listed cells of the map with their place on the screen.
    private List<(int[] Point,(int X,int Y) Cell)> Points()
    {
        var all=new List<(int[],(int,int))>();
        for(int e=L(0x5338);e<L(0x2EE4);e++){int[] q;try{q=CanonicalPartyEntry623.ReadFieldPoint(vm,e);}catch(InvalidOperationException){continue;}uint k=(uint)L(0x4B68u+(uint)e);all.Add((q,(L(0x467Fu+k),L(0x48F0u+k))));}
        return all;
    }
    public void Dispose()=>route.Dispose();
}
}
