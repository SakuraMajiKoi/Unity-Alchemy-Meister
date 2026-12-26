using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Section=NativeSaveSections947.Section;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 968: saving from Map and Field. The stage part holds the authored 19E of an
// original save and reads every packet field with its owner; it changes nothing.
// Numeric ids, words, counts and hashes only.
internal static partial class NativeSaveReload954Tests
{
    private static int Slot968(string kind)=>kind.StartsWith("stage-story-",StringComparison.Ordinal)?int.Parse(kind.Split('-')[2]):kind.Contains("map",StringComparison.Ordinal)?2:1;
    private static string FrameText968(Sys4NativeSavePacket947.Frame f)=>$"parent={f.Parent} script={f.ScriptId} returns=[{string.Join(",",f.ReturnIndices.ToArray())}] block={f.BlockIndex} code={f.CodeIndex} marker={f.StoppedAtUnmatchedReturn}";
    private const int Map968=Sys4CanonicalRestoreModes837.Map,Field968=Sys4CanonicalRestoreModes837.Field855;
    private static int Mode968(string kind)=>kind.StartsWith("map-",StringComparison.Ordinal)?Map968:kind.StartsWith("field-",StringComparison.Ordinal)?Field968:
        kind.StartsWith("town",StringComparison.Ordinal)?Sys4CanonicalRestoreModes837.Town:Sys4CanonicalRestoreModes837.Workshop871;
    private static void Modes968(S.Checks c)=>c.Check(Enumerable.Range(-1,12).Where(Sys4Vm.SaveModeOpen971).SequenceEqual(new[]{1,2,3,4,6})&&Enumerable.Range(-1,12).Where(Sys4Vm.SaveMenuMode956).SequenceEqual(new[]{2,3,4,6}),"saving is open in Map, Town, Field and Workshop");
    // What the shared maps and the random stream were while 19E was held; the script writes the new labels afterwards.
    internal sealed class Held968
    {
        internal int Attempt;internal Dictionary<uint,int> Integers=new();internal Dictionary<uint,string> Strings=new();internal readonly List<uint> Random=new();
        internal static void Observe(object owner)
        {
            var p=(Play956)owner;int now=p.Owner.Attempts.Count;bool begun=p.Owner.Saving;int id=begun?now:now+1;
            if(p.Held==null||p.Held.Attempt!=id)p.Held=new Held968{Attempt=id,Integers=new(Live.Get<Dictionary<uint,int>>(p.Vm,"_currentDataIntegers")),Strings=new(Live.Get<Dictionary<uint,string>>(p.Vm,"_currentDataStrings"))};
            if(p.Held.Random.Count==0||p.Held.Random[^1]!=p.Vm.RandomState)p.Held.Random.Add(p.Vm.RandomState);
        }
    }
    // Map: view (ALLMAP@1E88..2997), place 3612 and the opened places; Field: stage, side to move, view and every unit's side and cell.
    private static string Place968(int mode,Func<int,int> g)
    {
        string party=string.Join(" ",Enumerable.Range(1,99).Where(n=>(g(0x63BC1+n)&3)==3).Select(n=>n+":"+g(0x6383D+n)+":"+g(0x6432D+g(0x6383D+n)))); // Saved cells only; the remap table G[2B6A94] is not saved.
        return (mode==Map968?"map view="+g(0x360F)+","+g(0x3610)+" place="+g(0x3612)+" open="+HashOf(Enumerable.Range(0,100).Select(n=>g(0x3613+n)))[..12]
            :"field stage="+g(0x378B)+" side="+g(0x4FDCB)+" view="+g(0x4291)+","+g(0x4292)+" units="+string.Join(" ",Enumerable.Range(1,48).Where(n=>(g(0x53C16+n)&1)!=0).Select(n=>n+":"+g(0x60CAE+n)+":"+g(0x60CE0+n)+","+g(0x60D12+n))))+" party="+party;
    }
    // By input only: the map is dragged, or a unit of the player moves. The move ends the turn of a single unit; the opponents answer.
    private static void Act968(S.Checks c,Play956 play,int mode,string when,bool move=false)
    {
        int G(int n)=>play.Session.G((uint)n);string before=Place968(mode,G);int day=G((int)Day),money=G((int)Money);
        var hands=new MenuEntries957Tests.Player(play.Session.Client);string did;
        try{hands.Settle();did=move?RestoredPlay963Tests.Move(play.Session.Client,hands):RestoredPlay963Tests.Drag(play.Session.Client,hands,mode);hands.Settle();}
        finally{hands.Detach();}
        string after=Place968(mode,G);Console.WriteLine("ACT968 "+when+": "+did+"\n  "+before+"\n  "+after);
        c.Check(after!=before&&G((int)Day)==day&&G((int)Money)==money,"an ordinary action "+when+" changes the place only: "+did);if(!move)play.Reroute964();
    }
    // Every difference between two payloads needs its known writer. right was made by this session; held is its shared state then.
    private static string[] Unexplained968(byte[] left,byte[] right,Play956 play,out string summary)
    {
        var a=Sys4NativeSavePacket947.FromSlot(Read(left));var b=Sys4NativeSavePacket947.FromSlot(Read(right));var held=play.Held!;uint clock=play.Live.Core.Manager.ClockB56C;
        var all=NativeSaveSections947.Compare(Read(left).Container.Payload.Span,Read(right).Container.Payload.Span);summary=NativeSaveSections947.Summary(all);
        var records=b.Records.ToArray().ToDictionary(r=>r.Id,r=>r.Words.ToArray());
        bool Known(NativeSaveSections947.Difference d)
        {
            switch(d.Section)
            {
                //40FAA0@410C54/410C61 reloads only rows with flag 1 and an ID.
                case Section.SecondaryResources:return !a.SecondaryResources[(int)d.Index].Reload&&!b.SecondaryResources[(int)d.Index].Reload;
                // The SAVE listing (1A0/1A3) and the menu pages copy these cells from the shared save data.
                case Section.Integers:return held.Integers.TryGetValue((uint)d.Index,out int v)&&unchecked((uint)v)==d.Right;
                case Section.Strings:return held.Strings.TryGetValue((uint)d.Index,out var s)&&Sys4NativeSaveText948.TryEncode(s,out var bytes,out _)&&bytes.AsSpan().SequenceEqual(b.StringBytes((int)d.Index));
                case Section.StringWords:case Section.StringSlack:return all.Any(x=>x.Section==Section.Strings); // Follow from the names above.
                // +20C..+21C: start clocks of repeating animations, set by the first draw after their command (Sys4NativeRecordAmbient).
                case Section.Records:return int.TryParse(d.Field[(d.Field.IndexOf('[')+1)..].TrimEnd(']'),out int word)&&word is >=0x20C/4 and <=0x21C/4&&(records[(int)d.Index][0]&4)!=0&&d.Right is uint start&&start<=clock;
                default:return false;
            }
        }
        return all.Where(d=>!Known(d)).Select(d=>$"{d.Section}.{d.Field}[{d.Index}] {d.Left}>{d.Right}").ToArray();
    }
    // The first save, without any change in play, against the original save that was loaded.
    private static void Original968(S.Checks c,Play956 play,string output,byte[] original,byte[] made)
    {
        var rest=Unexplained968(original,made,play,out var summary);File.WriteAllText(Path.Combine(output,"original968.txt"),summary+"\n"+string.Join("\n",rest));Console.WriteLine("ORIGINAL968 "+summary);
        c.Check(rest.Length==0,"the save equals the original save except for explained cells ("+summary+"); unexplained: "+rest.Length+" "+string.Join(" ",rest.Take(12)));
        c.Check(Shape964(Read(made))==Shape964(Read(original)),"frames as in the original save: "+Shape964(Read(made)));
        uint state=play.Held!.Random[0];var draws=new List<uint>{state};for(int n=0;n<6;n++){Sys4NativeSaveCapture948.Draw(ref state);draws.Add(state);}
        c.Check(play.Held.Random.All(r=>r==draws[0]||r==draws[3]||r==draws[6])&&play.Held.Random.Count>1,"the random stream advances by the draws of the save only: "+play.Held.Random.Count);
    }
    // The new process, before any action: message log, play time, and a complete save of the reconstructed state against the loaded file.
    private static void Loaded968(S.Checks c,Play956 play,int mode,byte[] file)
    {
        var slot=Read(file);var log=Sys4NativeHistory950.Read(slot.Container.Trailer.Span,Budget);
        var kept=log.AfterNativeLoad();var now968=play.Vm.CaptureNativeHistory950();
        // Each layout opening of the restored screen adds one empty group (Sys4NativeAdvLayouts Define and Reset, native 41C5C0); it holds no message.
        bool Same(Sys4NativeHistory950.Record a,Sys4NativeHistory950.Record b)=>(a.Slot,a.Left,a.Top,a.Right,a.Bottom,a.Word550,a.Word554,a.Word558,a.Effect,a.Size,a.Flags)==(b.Slot,b.Left,b.Top,b.Right,b.Bottom,b.Word550,b.Word554,b.Word558,b.Effect,b.Size,b.Flags)&&a.Text.SequenceEqual(b.Text);
        bool records=now968.Records.Length==kept.Records.Length;for(int n=0;records&&n<kept.Records.Length;n++)records=Same(now968.Records[n],kept.Records[n]);
        var opened=now968.Groups.ToArray().Skip(kept.Groups.Length).ToArray();bool groups=now968.Groups.Length>=kept.Groups.Length&&now968.Groups.ToArray().Take(kept.Groups.Length).Select(g=>(g.Slot,g.RecordIndex)).SequenceEqual(kept.Groups.ToArray().Select(g=>(g.Slot,g.RecordIndex)));
        c.Check(records,"every message of the log returns: "+kept.Records.Length+" of "+log.Records.Length+" records, the last message is dropped by the loader (457CC5)");
        c.Check(groups&&opened.All(g=>g.RecordIndex==kept.Records.Length),"the message groups return; empty groups opened by the restored screen: "+opened.Length);
        c.Check(play.Session.G(0)==mode&&Place968(mode,n=>play.Session.G((uint)n))==Place968(mode,n=>play.Session.Loaded!.Integers[n]),"the running session stands where the save stood");
        var a=play.Save(8);string folder=play.Folder968;c.Check(a is{Result:0},"the untouched loaded state is saved: "+a?.Outcome?.State+" "+a?.Refusal);
        byte[] again=S.Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(8)));var rest=Unexplained968(file,again,play,out var summary);Console.WriteLine("RELOADED968 "+summary);
        c.Check(rest.Length==0,"the reconstructed state saves as it was loaded, except for explained cells ("+summary+"); unexplained: "+rest.Length+" "+string.Join(" ",rest.Take(12)));
        uint before=Sys4NativeSaveHeader947.FromDocument(slot.Container).PlaySeconds,now=Sys4NativeSaveHeader947.FromDocument(Read(again).Container).PlaySeconds;
        c.Check(now>=before&&now-before<120,"the play time continues: "+before+" > "+now);play.Leave();
    }
    // After the action in the new process: the new file holds the new place.
    private static void Again968(S.Checks c,Play956 play,int mode,byte[] file,byte[] made)
    {
        var slot=Read(made);string now=Place968(mode,n=>slot.Integer((uint)n)),old=Place968(mode,n=>Read(file).Integer((uint)n));
        c.Check(now==Place968(mode,n=>play.Session.G((uint)n))&&now!=old,"the second process saves its own new place: "+now);
    }
    // Complete saves that the port could not load again: refused with a reason, nothing drawn, nothing written.
    private static void Unloadable968(S.Checks c,Play956 play,int mode,string folder)
    {
        var vm=play.Vm;string path=Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(9));
        void Refused(string id,string reason,Action plant,Action undo)
        {
            int before=play.Owner.Attempts.Count;bool planted=false,undone=false;uint random=0;play.Route.Save(9);
            play.Until(()=>{if(!planted&&vm.NativeSaveCapturePending945&&play.Owner.Attempts.Count==before){plant();random=vm.RandomState;planted=true;}if(planted&&!undone&&play.Owner.Attempts.Count>before){undo();undone=true;}return play.Route.Completed;},id);if(!undone)undo();
            var a=play.Owner.Attempts[^1];c.Check(planted&&a is{Result:4,Outcome:null}&&(a.Refusal??"").Contains(reason)&&!File.Exists(path)&&play.Route.Idle=="SAVE.BIN",id+" is refused before any file: "+a.Result+" "+a.Refusal);
            c.Check(play.Held!.Random.All(r=>r==random)&&!vm.NativeRestoreFaulted817,id+": no random draw, the game goes on");
        }
        var surfaces=play.Live.Core.Registry.Surfaces;var words=Live.Get<uint[]>(surfaces,"descriptorBackup");const int row=999;var kept=words.AsSpan(row*5,5).ToArray();
        Refused("a picture to load again","picture row "+row,()=>{words[row*5]=17529;words[row*5+2]=1;},()=>kept.CopyTo(words,row*5));
        int day=play.Session.G(Day);Refused("a day above the load limit","from day 31",()=>vm.SetGlobalInteger(Day,31),()=>vm.SetGlobalInteger(Day,day));
        // The mode cell of the other screen: the running script does not fit it.
        Refused("a script that is not the main screen","not the main screen",()=>{Closed968(c,play,mode);vm.SetGlobalInteger(0,mode==Map968?Field968:Map968);},()=>vm.SetGlobalInteger(0,mode));
        var boundary=vm.NativeSaveBoundary709;int cutoff=boundary.Cutoff;boundary.ReturnedTo(cutoff-1);play.Route.Save(9);play.Until(()=>play.Route.Completed,"no save point");
        Live.Set(boundary,"<Cutoff>k__BackingField",cutoff);var last=play.Owner.Attempts[^1];c.Check(last is{Result:4,Outcome:null}&&!File.Exists(path),"a lost save point is refused: "+last.Result+" "+last.Refusal);
    }
    // What stays closed, each with its own guard. Runs while the SAVE menu holds a selected row.
    private static void Closed968(S.Checks c,Play956 play,int mode)
    {
        var vm=play.Vm;var save=Live.Get<Sys4Script>(vm,"saveCaptureSource945");save.TryGetInstruction(0x33F0,out var command);vm.TryGetLocalInteger(0x13C,out int row);
        bool Effect()=>Sys4CanonicalSaveCaller956.EffectAllowed(vm,save,command);bool Entry()=>Sys4CanonicalSaveCaller956.SaveEntryAllowed(vm,row);
        c.Check(vm.NativeSaveCapturePending945&&Effect()&&Entry(),"the held row "+row+" is open in mode "+mode);
        foreach(int other in new[]{0,5,7})
        {
            vm.SetGlobalInteger(0,other);bool effect=Effect(),entry=Entry();vm.SetGlobalInteger(0,mode);
            c.Check(!effect&&!entry,"mode "+other+": row and save command stay refused");
        }
        // 971: in a story (1) the row is open; the packet decides about the moment. This one is none.
        vm.SetGlobalInteger(0,Story971);bool storyRow=Effect()&&Entry();string? moment=play.Live.InspectNativeSave948(()=>(ushort[])FirstTime.Clone(),null).Refusal(Field.Frames);vm.SetGlobalInteger(0,mode);
        c.Check(storyRow&&(moment??"").Contains("waiting message and at a choice only"),"mode 1 on a main screen: the row is open, the save is refused: "+moment);
        // ALLMAP@12E4 is the automatic save; the menu owner admits its own script only.
        var map=Sys4ScriptParser.Parse(play.Session.Client.Session.Vfs.ReadAllBytes("ALLMAP.BIN"));
        c.Check(map.TryGetInstruction(0x12E4,out var automatic)&&automatic.Opcode==0x19E&&!vm.OwnsSaveMenu956(map)&&!Sys4CanonicalSaveCaller956.EffectAllowed(vm,map,automatic),"the automatic save of the Map stays refused by the menu owner");
        // A New Game session has no restored callers: the menu owner does not arm, 19E has no writer.
        var fresh=new Sys4Vm();fresh.SetGlobalInteger(0,mode);c.Throws<InvalidOperationException>(()=>fresh.ArmNativeSaveMenu956(save,_=>true),"a New Game session cannot arm the save menu");
        c.Check(!fresh.OwnsSaveMenu956(save)&&!Sys4CanonicalSaveCaller956.EffectAllowed(fresh,save,command),"a New Game session: the save command is refused in mode "+mode);
        var bare=new Sys4Script(save.Header,new List<Sys4Instruction>{command},0x3404);fresh.StartRootScript(bare,"968 New Game save command");
        var stop=fresh.StepFrame(100);c.Check(stop.StopReason==Sys4VmStopReason.UnsupportedOpcode,"a New Game session: 19E stops without a file: "+stop.StopReason);
    }
    // The Town's own way to the world map, and from there into a stage.
    private static string Travel968(MenuEntries957Tests.Player hands,Play956 play,string to)
    {
        if(to=="FIELD.BIN")return RestoredPlay963Tests.Stage(play.Session.Client,hands,Sys4CanonicalRestoreModes837.Town);
        int[] world=CanonicalWorkshop674.Point(hands.L,2+hands.L(0x298),0xB,0xF,0x19F,0x203,0x267);hands.Hover(world);hands.Press(false,world);string at=hands.Settle();
        for(int n=0;n<8&&hands.last=="MES.BIN";n++){hands.Press(false);at=hands.Settle();}
        return at+" automatic saves refused="+play.Vm.DevelopmentMapSaveRefusals681;
    }
    private static void StageChild968(string root,string output,string kind,string folder,string result)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();var log=new List<string>();var r=new Dictionary<string,object?>();var watch=Stopwatch.StartNew();
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");
        var saves=new Saves(new Saves.Request(folder,Saves.Test.Save,7),vfs,index,inputs,Path.GetFullPath(Path.Combine(folder,"..","..","..")),line=>{lock(log)log.Add(line);});
        byte[] file=S.Read(Path.Combine(inputs,"SAVE","SAVE"+Slot968(kind).ToString("00")+".DAT"));var original=Read(file);byte[] payload=original.Container.Payload.ToArray();
        r["file"]=S.Sha(file);r["original"]=new{mode=original.Integer(0),frames=Shape964(original),primaryReload=original.Resources764.PrimaryReloadCount,secondaryReload=original.Resources764.SecondaryReloadCount};
        try
        {
            using var play=new Play956(root,output,kind,file,saves,index,true);var vm=play.Vm;r["restored"]=watch.Elapsed.TotalSeconds;
            if(kind.StartsWith("stage-story-",StringComparison.Ordinal)){Waiting971(play);for(int n=int.Parse(kind.Split('-')[3]);n>0;n--)Next971(play);r["moment"]=play.Session.Vm.SaveBoundaryCensus709();}
            play.Route.Save(7);
            try{play.Until(()=>vm.NativeSaveCapturePending945,"the held command");}
            catch(Exception e){r["stopped"]=e.ToString();throw;}
            r["contexts"]=Contexts971(vm);
            r["held"]=new{script=vm.ReplayActiveScript698,inputSlot=vm.NativeInputSlot,boundary=vm.SaveBoundaryCensus709(),mode=play.Session.G(0),g4290=play.Session.G(0x4290)};
            byte[]? history=null;string? refusal=null;try{var h=vm.CaptureNativeHistory950();history=h.Write();r["history"]=h.Records.Length+" records, "+h.Groups.Length+" groups";}catch(Exception e){refusal=e.GetType().Name+": "+e.Message;}
            var capture=play.Live.InspectNativeSave948(()=>(ushort[])FirstTime.Clone(),history);
            r["fields"]=Enum.GetValues<Field>().Select(f=>f+": "+(capture.Refusal(f)??(f==Field.History?refusal:null)??"proved")).ToArray();
            string[] Try(string what,Action a){try{a();return new[]{what+": ok"};}catch(Exception e){return new[]{what+": "+e.GetType().Name+": "+e.Message};}}
            r["owners"]=Try("shared files",()=>vm.CaptureNativeSharedOwners952().RequireOwners());
            if(capture.Payload is {} packet)
            {
                byte[] mine=Sys4NativeSaveEncoder947.EncodePayload(packet);var differences=NativeSaveSections947.Compare(payload,mine);
                r["sections"]=Enum.GetValues<Section>().Where(s=>differences.Any(d=>d.Section==s)).ToDictionary(s=>s.ToString(),s=>differences.Count(d=>d.Section==s));
                r["differences"]=differences.Take(6000).Select(d=>$"{d.Section}.{d.Field}[{d.Index}] original={d.Left} produced={d.Right}").ToArray();
                r["frames"]=new{original=Sys4NativeSavePacket947.FromSlot(original).Frames.ToArray().Select(FrameText968).ToArray(),produced=packet.Frames.ToArray().Select(FrameText968).ToArray()};
                r["bytes"]=new[]{payload.Length,mine.Length};
                r["reloads"]=new{primary=Enumerable.Range(0,packet.PrimaryResources.Length).Where(n=>packet.PrimaryResources[n].Reload).ToArray(),secondary=Enumerable.Range(0,packet.SecondaryResources.Length).Where(n=>packet.SecondaryResources[n].Reload).Select(n=>n+":"+packet.SecondaryResources[n].Id).ToArray()};
            }
            // Nothing is hidden behind the first refusal: the owner's own attempt follows.
            play.Until(()=>play.Route.Completed,"after the held command");var a=play.Owner.Attempts[^1];
            r["attempt"]=new{a.Slot,a.Result,a.Picture,a.Black,state=a.Outcome?.State.ToString(),reason=a.Outcome?.Reason.ToString(),a.Refusal,error=a.Outcome?.Error?.ToString(),idle=play.Route.Idle};
            c.Check(a.Result==0,"the save is written: "+a.Outcome?.State+"/"+a.Outcome?.Reason+" "+a.Refusal);
            if(saves.ReadSlot(7) is {} made){var slot=Read(made);r["admission"]=Try("load admission",()=>Sys4CanonicalLoadAdmission946.Inspect(vfs,7,made,saves.CopyIni()));r["made"]=Shape964(slot);}
        }
        catch(Exception e){c.Check(false,kind+": "+e);}
        finally
        {
            try{saves.Close();}catch(Exception e){c.Check(false,"closing: "+e);}
            File.WriteAllLines(Path.Combine(output,"log.txt"),log);r["seconds"]=watch.Elapsed.TotalSeconds;File.WriteAllText(Path.Combine(output,"stage968.json"),JsonSerializer.Serialize(r,new JsonSerializerOptions{WriteIndented=true}));
            c.Failures.AddRange(failures);File.WriteAllText(result,JsonSerializer.Serialize(new Seen956(c.Failures.ToArray(),c.Count+checks.Count,"","","","","",0,0,0,0,0,new(),new(),Array.Empty<double>(),Array.Empty<double>(),Array.Empty<double>(),0,Math.Round(watch.Elapsed.TotalSeconds,1))));
        }
    }
}
