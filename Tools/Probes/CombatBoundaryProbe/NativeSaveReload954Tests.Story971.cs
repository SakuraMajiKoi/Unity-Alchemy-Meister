using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Live=NativeSaveLive948Tests;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;
using Section=NativeSaveSections947.Section;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

// 971: saving inside a story. Numeric ids, words, counts and hashes only.
internal static partial class NativeSaveReload954Tests
{
    private const int Story971=Sys4CanonicalStoryRestoreProfile891.Mode;
    // What the user's original story saves hold: frames, the instruction of the saved block and the commands up to the next one.
    private static void Bytes971(string root,string output,S.Checks c)
    {
        var vfs=Vfs952(root,output);var names=(Kamidori.Vfs.IReadOnlyVfsResourceCatalog)vfs;string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE");var lines=new List<string>();
        var sources=new Dictionary<uint,Sys4Script>();
        foreach(string path in Directory.GetFiles(inputs,"SAVE*.DAT").OrderBy(p=>p.Length).ThenBy(p=>p,StringComparer.Ordinal))
        {
            string name=Path.GetFileNameWithoutExtension(path)[4..];if(!int.TryParse(name,out _))continue;var slot=Read(S.Read(path));if(slot.Integer(0)!=Story971)continue;
            var frame=slot.Frames[^1];if(!sources.TryGetValue(frame.ScriptId,out var script))sources.Add(frame.ScriptId,script=Sys4ScriptParser.Parse(vfs.ReadAllBytes(names.GetNumericLogicalId((int)frame.ScriptId))));
            var log=Sys4NativeHistory950.Read(slot.Container.Trailer.Span,Budget);var packet=Sys4NativeSavePacket947.FromSlot(slot);
            int at=frame.BlockIndex<0?-1:Sys4Header.Size+script.BlockTable[frame.BlockIndex]*4;var ahead=new List<string>();
            if(at>=0)
            {
                int next=frame.BlockIndex+1<script.BlockTable.Count?Sys4Header.Size+script.BlockTable[frame.BlockIndex+1]*4:int.MaxValue;
                foreach(var i in script.Instructions.Where(i=>i.ByteOffset>=at&&i.ByteOffset<next&&i.Opcode is 0x71 or 0x6E or 0x196 or 0x72 or 0x6F or 3 or 0x7B or 0x1AD or 0x2))if(i.ByteOffset>=at&&i.ByteOffset<next)ahead.Add(i.Opcode.ToString("X")+(i.Opcode is 3 or 0x71 or 0x72?"("+i.Argument(0).RawValue+")":""));
            }
            int[] ids=packet.Records.ToArray().Select(r=>r.Id).ToArray();
            lines.Add("slot="+name+" day="+slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays)+" frames="+Shape964(slot)+" script="+names.GetNumericLogicalId((int)frame.ScriptId)+" block@"+at.ToString("X")+" ahead="+string.Join(" ",ahead.Take(16))+" returns@"+string.Join(",",frame.ReturnIndices.Select(n=>script.ReturnTable944[n]))+
                " G306C="+slot.Integer(0x306C)+" G306E="+slot.Integer(0x306E)+" G4F9="+slot.Integer(0x4F9)+" G30C4="+slot.Integer(0x30C4)+" G4290="+slot.Integer(0x4290)+" music="+slot.MusicTrack724+" se="+string.Join(",",slot.SavedSeIdentities728.ToArray())+
                " reload="+slot.Resources764.PrimaryReloadCount+"/"+slot.Resources764.SecondaryReloadCount+" records="+ids.Length+" menu="+ids.Count(n=>n>=70000&&n<73000)+" window="+string.Join(",",ids.Where(n=>n>=52000&&n<70000))+" log="+log.Records.Length+"/"+log.Groups.Length+" seconds="+Sys4NativeSaveHeader947.FromDocument(slot.Container).PlaySeconds);
        }
        // The reload flag (word 2) and word 3 of the picture rows in the saves of every mode.
        var flags=new List<string>();
        foreach(string path in Directory.GetFiles(inputs,"SAVE*.DAT").OrderBy(p=>p.Length).ThenBy(p=>p,StringComparer.Ordinal))
        {
            string name=Path.GetFileNameWithoutExtension(path)[4..];if(!int.TryParse(name,out _))continue;var slot=Read(S.Read(path));var rows=slot.Resources764.SecondaryRecords.ToArray();
            flags.Add("slot="+name+" mode="+slot.Integer(0)+" word2="+string.Join(",",Enumerable.Range(0,rows.Length).Where(n=>rows[n].Flag!=0))+" word3="+string.Join(",",Enumerable.Range(0,rows.Length).Where(n=>rows[n].OpaqueWord3!=0))+
                " reload="+string.Join(",",Enumerable.Range(0,rows.Length).Where(n=>rows[n].Reload).Select(n=>n+":"+rows[n].Id)));
            var glyphs=Sys4NativeSavePacket947.FromSlot(slot).Records.ToArray().Where(r=>r.Id is >=55000 and <56000).Select(r=>r.Words.ToArray()).ToArray();if(glyphs.Length!=0)flags[^1]+=" glyphs="+glyphs.Length+" size="+string.Join(",",glyphs.Take(6).Select(w=>(w[4]-w[2])+"x"+(w[5]-w[3])));
        }
        // Text sizes in the message logs: count per size, over all saves.
        var sizes=new List<string>();
        foreach(string path in Directory.GetFiles(inputs,"SAVE*.DAT").OrderBy(p=>p.Length).ThenBy(p=>p,StringComparer.Ordinal))
        {
            string name=Path.GetFileNameWithoutExtension(path)[4..];if(!int.TryParse(name,out _))continue;var slot=Read(S.Read(path));var records=Sys4NativeHistory950.Read(slot.Container.Trailer.Span,Budget).Records.ToArray();
            sizes.Add("slot="+name+" mode="+slot.Integer(0)+" "+string.Join(" ",records.GroupBy(r=>r.Size).OrderBy(g=>g.Key).Select(g=>g.Key+"x"+g.Count()))+" last="+(records.Length==0?0:records[^1].Size));
        }
        File.WriteAllLines(Path.Combine(output,"log-sizes.txt"),sizes);
        File.WriteAllLines(Path.Combine(output,"picture-flags.txt"),flags);
        File.WriteAllLines(Path.Combine(output,"story-bytes.txt"),lines);foreach(string line in lines)Console.WriteLine(line);c.Check(lines.Count!=0,"original story saves read: "+lines.Count);
    }
    // At a waiting message or at a choice.
    private static bool Waits971(Sys4VmTrace t)=>t.StopOpcode==0x72&&t.StopLabel=="native-message-wait-pending"||Chooses971(t);
    private static bool Chooses971(Sys4VmTrace t)=>t.ActiveScriptName=="BUNKI.BIN"&&CanonicalRoutePass570.IsAuthoredShortSleep(t,0xCC8);
    private static Sys4VmTrace Waiting971(Play956 play){Sys4VmTrace last=default!;bool done=false;play.Drive(()=>done,t=>{last=t;done=Waits971(t);},"story waits");return last;}
    // One click on the waiting message.
    private static Sys4VmTrace Next971(Play956 play)
    {
        var vm=play.Vm;int completed=vm.NativeMessageWaitCompletions;var device=play.Live.RestoreDeviceInput788!;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);
        Sys4VmTrace last=default!;bool done=false;play.Drive(()=>done,t=>{last=t;done=vm.NativeMessageWaitCompletions>completed&&Waits971(t);},"next story message");return last;
    }
    // Slot, script and the return stack as opcode@byte.
    private static string[] Contexts971(Sys4Vm vm)
    {
        var contexts=(System.Collections.IDictionary)Live.Get<object>(vm,"_nativeContexts");var lines=new List<string>();
        foreach(System.Collections.DictionaryEntry e in contexts)
        {
            object x=e.Value!;var type=x.GetType();var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
            var resolved=(Sys4ResolvedScript)type.GetProperty("Resolved",flags)!.GetValue(x)!;var returns=(Sys4IntegerReturnStack)type.GetProperty("ReturnStack",flags)!.GetValue(x)!;
            lines.Add(e.Key+": script="+resolved.NumericId+" parent="+type.GetField("NativeLoadParent57FEC",flags)!.GetValue(x)+" block="+vm.NativeContextBlockWord5800C((int)e.Key).ToString("X")+" returns="+string.Join(" ",Enumerable.Range(0,returns.Count).Select(n=>(resolved.Script.TryGetInstruction(returns.NativeItems[n],out var i)?i.Opcode.ToString("X"):"?")+"@"+returns.NativeItems[n].ToString("X"))));
        }
        return lines.ToArray();
    }
    // One moment of a story: saved block, place in the script, log, message records, saved cells and what the screen shows.
    internal sealed record Look971(string Name,string Script,string Block,string Stop,string Text,string Records,int Glyphs,int[] Integers,string[] Strings,string[] Pictures,string[] Outside); // Outside: the picture without the message text.
    private const int MessageTop971=390; // Speaker name and text (records 59000.. and 55000..) lie below this row.
    private static Look971 See971(Play956 play,string name,Sys4VmTrace at)
    {
        var vm=play.Vm;var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];var shown=new HashSet<string>();var outside=new HashSet<string>();
        string Print()=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels),0,8);
        // The pointer rests off every button. The waiting sign blinks, so a moment is the set of its pictures.
        play.Input(new Sys4InputSnapshot(true,false,false,false,4,4));var clock=Stopwatch.StartNew();
        while(clock.ElapsedMilliseconds<1600){play.Pass();if(clock.ElapsedMilliseconds>500){play.Live.CaptureNativeRestorePresentation897(pixels);shown.Add(Print());Array.Clear(pixels,MessageTop971*Sys4CanonicalDeviceStack.Width*4,(Sys4CanonicalDeviceStack.Height-MessageTop971)*Sys4CanonicalDeviceStack.Width*4);outside.Add(Print());}}
        play.Input(Sys4InputSnapshot.AvailableIdle);var log=vm.CaptureNativeHistory950();
        Console.WriteLine("LOOK971 "+name+" "+at.ActiveScriptName+"@"+vm.NativeContextBlockWord5800C(1).ToString("X")+" size="+(log.Records.Length==0?0:log.Records[^1].Size)+" font="+play.Live.Fonts!.Session.CurrentNode+" G306C="+play.Session.G(0x306C));
        return new(name,at.ActiveScriptName+"",vm.NativeContextBlockWord5800C(1).ToString("X"),at.StopByteOffset.ToString("X"),log.Records.Length==0?"":Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(log.Records[^1].Text),0,8),
            HashOf(vm.NativeAdvText!.InspectCurrentMessageRecords680())[..16],Enumerable.Range(55000,1000).Count(n=>play.Live.Core.Registry.TryGetExisting(n,out _)),Live956(play),Live.Get<Dictionary<uint,string>>(vm,"_globalStrings").Where(s=>s.Key<play.Session.SavedStrings).OrderBy(s=>s.Key).Select(s=>s.Key+"="+S.Sha(System.Text.Encoding.Unicode.GetBytes(s.Value))[..12]).ToArray(),shown.OrderBy(x=>x,StringComparer.Ordinal).ToArray(),outside.OrderBy(x=>x,StringComparer.Ordinal).ToArray());
    }
    // The first row of the choice, by the pointer.
    private static Sys4VmTrace Choose971(Play956 play)
    {
        var vm=play.Vm;int completed=vm.NativeMessageWaitCompletions;var hands=new MenuEntries957Tests.Player(play.Session.Client);int L(int n)=>hands.L((uint)n);
        try{hands.Settle();int[] row={L(0x11)+(L(0x39)+L(0x3A))/2+L(0),L(0x25)+(L(0x3B)+L(0x3C))/2+L(1)};hands.Hover(row);hands.Press(false,row);}finally{hands.Detach();}
        Sys4VmTrace last=default!;bool done=false;play.Drive(()=>done,t=>{last=t;done=t.StopLabel=="native-message-wait-pending"&&t.ActiveScriptName!="BUNKI.BIN";},"message after the choice");return last;
    }
    private static Sys4VmTrace On971(Play956 play)=>play.Vm.ReplayActiveScript698==53?Choose971(play):Next971(play);
    // Three (or more) further moments of an uninterrupted game against the ones after the load.
    // font: the first message behind a load of a story that began in play. It keeps the font size of the screen that was there before
    // (CALLBACK_LOAD sets none), the next message has the story's own; so the glyph cells differ, not the text, their number or the rest.
    private static void Same971(S.Checks c,Look971 a,Look971 b,HashSet<int> listing,bool font=false)
    {
        string where=b.Name+" "+b.Script+"@"+b.Block;
        c.Check((a.Script,a.Block,a.Stop)==(b.Script,b.Block,b.Stop),"place: "+where+" expected "+a.Script+"@"+a.Block+"/"+a.Stop);
        c.Check(a.Text==b.Text&&a.Glyphs==b.Glyphs&&(font||a.Records==b.Records),"text and message records: "+where+" "+b.Text+"/"+b.Records+" expected "+a.Text+"/"+a.Records);
        c.Check(font?a.Outside.Intersect(b.Outside).Any():a.Pictures.Intersect(b.Pictures).Any(),(font?"the picture around the text: ":"the picture: ")+where+" "+string.Join(",",b.Pictures)+" expected "+string.Join(",",a.Pictures));
        var cells=Enumerable.Range(0,a.Integers.Length).Where(n=>a.Integers[n]!=b.Integers[n]&&!listing.Contains(n)).ToArray();
        c.Check(cells.Length==0,"saved integers: "+where+" different "+cells.Length+" "+string.Join(" ",cells.Take(16).Select(n=>n.ToString("X")+":"+a.Integers[n]+">"+b.Integers[n])));
        var words=a.Strings.Except(b.Strings).Concat(b.Strings.Except(a.Strings)).Select(x=>int.Parse(x.Split('=')[0])).Distinct().Where(n=>!listing.Contains(-1-n)).ToArray();
        c.Check(words.Length==0,"saved strings: "+where+" different "+string.Join(",",words));
    }
    // The cells that the SAVE listing copied from the shared save data (1A0/1A3) and still hold that copy, and the labels of every slot
    // (SAVE@3514..37B8: six numbers and two strings each), which follow the page that was open last. Strings as -1-n.
    private static HashSet<int> Listing971(Play956 play)
    {
        var set=new HashSet<int>();var held=play.Held!;for(int n=0;n<210;n++){foreach(uint k in LabelWords)set.Add((int)k+n);set.Add(-1-n);set.Add(-1-0xD2-n);}
        for(int n=0;n<play.AtSave.Length;n++)if(held.Integers.TryGetValue((uint)n,out int v)&&v==play.AtSave[n])set.Add(n);
        foreach(var s in Live.Get<Dictionary<uint,string>>(play.Vm,"_globalStrings"))if(held.Strings.TryGetValue(s.Key,out var t)&&t==s.Value)set.Add(-1-(int)s.Key);
        return set;
    }
    // Cells that the menu's own scripts write besides: G306C, the font of the last text (MENU@C38, SAVE@277C: 2; CALLBACK_LOAD@7C: 0),
    // G3 of BUNKI (@A6C 0, @2EFC 1), G4F8, a work cell (MENU@12B8), G7EA3D, a number for the labels (CALCARR behind a save), and behind a save the new labels of its slot (SAVE@3514..37B8: two strings).
    private static HashSet<int> Opened971(Play956 play)
    {
        var set=Listing971(play);set.Add(0x306C);set.Add(3);set.Add(0x4F8);set.Add(0x7EA3D);foreach(var a in play.Owner.Attempts.Where(a=>a.Result==0)){set.Add(-1-a.Slot);set.Add(-1-0xD2-a.Slot);}
        return set;
    }
    // Every difference to the original save of the same moment needs its reason.
    private static void Original971(S.Checks c,Play956 play,byte[] original,byte[] made,bool choice)
    {
        var rest=Unexplained968(original,made,play,out var summary);
        // 54213 (MENU: the mark of the read-text switch, 1CB; its answer stays in G4F8, @13C8) and the glyphs 55000.. of the waiting message follow the player's
        // configuration at that time. A load erases the glyphs and draws them again (opcode 71, 454A80).
        bool mark=rest.Any(d=>d.StartsWith("Records.",StringComparison.Ordinal)&&d.Contains("[54213] "));
        // An earlier save of this session leaves the label number G7EA3D (CALCARR@C4). A load stops sound channel 0 (CALLBACK_LOAD@238, B6 clears
        // the identity, 0048A1D0); original 162 was made without a load since that sound.
        bool earlier=play.Owner.Attempts.Count(x=>x.Result==0)>1;rest=rest.Where(d=>!(earlier&&d.StartsWith("Integers.Cell[518717] ",StringComparison.Ordinal))&&!(d.StartsWith("SoundEffects.Identity[0] ",StringComparison.Ordinal)&&d.EndsWith(">0",StringComparison.Ordinal))).ToArray();
        var open=rest.Where(d=>!(mark&&d.StartsWith("Integers.Cell[1272] ",StringComparison.Ordinal))&&!(d.StartsWith("Records.",StringComparison.Ordinal)&&int.TryParse(d[(d.LastIndexOf('[')+1)..d.LastIndexOf(']')],out int id)&&(id==54213||!choice&&id is >=55000 and <56000))).ToArray();
        Console.WriteLine("ORIGINAL971 "+summary);c.Check(open.Length==0,"the save equals the original save of this moment except for explained cells ("+summary+"); unexplained: "+open.Length+" "+string.Join(" ",open.Take(24)));
        c.Check(Shape964(Read(made))==Shape964(Read(original)),"frames as in the original save: "+Shape964(Read(made)));
        var a=Read(original).Resources764;var b=Read(made).Resources764;string Rows(Sys4NativeSaveResources764 r)=>string.Join(",",r.SecondaryRecords.ToArray().Select((x,n)=>x.Flag+x.OpaqueWord3*10==0?"":n+":"+x.Flag+":"+x.OpaqueWord3+(x.Reload?":"+x.Id+":"+x.Parameter:"")).Where(x=>x!=""));
        c.Check(Rows(a)==Rows(b)&&b.SecondaryReloadCount>0,"the pictures to load again are the original's: "+b.SecondaryReloadCount);
    }
    // Moments and states that stay closed: refused with a reason, nothing drawn, nothing written, the story goes on.
    private static void Refusals971(S.Checks c,Play956 play,string folder)
    {
        var vm=play.Vm;string path=Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(9));string Files()=>string.Join(",",Directory.GetFiles(folder).OrderBy(n=>n,StringComparer.Ordinal).Select(n=>Path.GetFileName(n)+S.Sha(S.Read(n))[..8]));
        void Refused(string id,string reason,Action plant,Action undo)
        {
            int before=play.Owner.Attempts.Count;bool planted=false,undone=false;uint random=0;string files=Files();play.Route.Save(9);
            play.Until(()=>{if(!planted&&vm.NativeSaveCapturePending945&&play.Owner.Attempts.Count==before){plant();random=vm.RandomState;planted=true;}if(planted&&!undone&&play.Owner.Attempts.Count>before){undo();undone=true;}return play.Route.Completed;},id);if(!undone)undo();
            var a=play.Owner.Attempts[^1];c.Check(planted&&a is{Result:4,Outcome:null}&&(a.Refusal??"").Contains(reason)&&!File.Exists(path)&&Files()==files&&play.Route.Idle=="SAVE.BIN",id+" is refused before any file: "+a.Result+" "+a.Refusal);
            c.Check(play.Held!.Random.All(r=>r==random)&&!vm.NativeRestoreFaulted817,id+": no random draw, the story goes on");
        }
        int day=play.Session.G(Day);Refused("a day above the load limit","from day 31",()=>vm.SetGlobalInteger(Day,31),()=>vm.SetGlobalInteger(Day,day));
        var admits=Live.Get<Func<int,bool>>(vm,"saveStoryEvents971");Refused("another moment","waiting message and at a choice only",()=>Live.Set(vm,"saveStoryEvents971",(Func<int,bool>)(_=>false)),()=>Live.Set(vm,"saveStoryEvents971",admits));
        var legacy=Live.Get<uint[]>(vm.NativeAdvText is null?throw new InvalidDataException("no text owner"):play.Live.Cold.AdvLayouts,"legacyBackup");var kept=legacy.AsSpan(0,3).ToArray();
        Refused("a primary picture row","picture row 0",()=>{legacy[0]=17529;legacy[1]=1;legacy[2]=1;},()=>kept.CopyTo(legacy,0));
        var surfaces=play.Live.Core.Registry.Surfaces;Sys4NativeSurfaceGeometry? picture=null;for(int n=0;n<1000&&picture==null;n++)surfaces.TryReadTextSource(n,out picture);
        Refused("a running movie","a movie is running",()=>picture!.SetMovieStatus(1),()=>picture!.SetMovieStatus(0));
        var boundary=vm.NativeSaveBoundary709;int cutoff=boundary.Cutoff,tried=play.Owner.Attempts.Count;boundary.ReturnedTo(cutoff-1);play.Route.Save(9);play.Until(()=>play.Route.Completed,"no save point");
        Live.Set(boundary,"<Cutoff>k__BackingField",cutoff);var last=play.Owner.Attempts[^1];c.Check(play.Owner.Attempts.Count==tried+1&&last is{Result:4,Outcome:null}&&!File.Exists(path)&&cutoff==1,"a lost save point is refused: "+last.Result+" "+last.Refusal);
    }
    // SAVE@2F74..3364: a displayed CG (record 52010) that the catalogue G[FEC76] names gets its catalogue picture in the list. The port does
    // not compose that one (955): the save is complete, only its list picture is missing, and the script gets the native picture result 2.
    // Test input: the catalogue's first entry names the picture that is shown.
    private static void Catalogue971(S.Checks c,Play956 play,string folder)
    {
        const uint table=0xFEC76;int shown=play.Session.G(0x320A),a=play.Session.G(table),b=play.Session.G(table+1);bool drawn=false;
        void Watch(Sys4Script _,Sys4Instruction i)=>drawn|=play.Vm.NativeRestoreActiveSource857=="SAVE.BIN"&&i.ByteOffset==0x3314;
        play.Vm.ManagedInstruction+=Watch;play.Vm.SetGlobalInteger(table,shown);play.Vm.SetGlobalInteger(table+1,shown);var t=play.Save(9);play.Vm.SetGlobalInteger(table,a);play.Vm.SetGlobalInteger(table+1,b);play.Vm.ManagedInstruction-=Watch;
        string file=Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(9));
        c.Check(drawn&&shown>0&&t is{Result:0,Picture:2}&&t.Outcome is{ThumbnailMissing:true}&&File.Exists(file)&&!File.Exists(Path.ChangeExtension(file,"STH")),"a CG of the catalogue: saved without a list picture: "+shown+" "+t?.Result+"/"+t?.Picture+" "+t?.Outcome?.ThumbnailError?.Message);
        c.Check(Shape964(Read(S.Read(file)))==Shape964(Read(S.Read(Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(123)))))&&!play.Vm.NativeRestoreFaulted817,"the save itself is the same moment, the story goes on");
    }
    // story-SLOT-write; story-SLOT-read (slot 7, the message); story-SLOT-choice (slot 123).
    private static void StoryChild971(string root,string output,string kind,string folder,string result)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();var log=new List<string>();var watch=Stopwatch.StartNew();string[] part=kind.Split('-');int slot=int.Parse(part[1]);bool write=part[2]=="write";int own=part[2]=="choice"?123:7;
        var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),kept=Path.Combine(output,"..","story-"+slot+"-write");
        var saves=new Saves(new Saves.Request(folder,write?Saves.Test.Save:Saves.Test.Load,own),vfs,index,inputs,Path.GetFullPath(Path.Combine(folder,"..","..","..")),line=>{lock(log)log.Add(line);});Play956? play=null;
        try
        {
            byte[] original=S.Read(Path.Combine(inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(slot)));byte[] file=write?original:saves.ReadSlot(own)!;
            if(!write){var admission=saves.Admission(own);c.Check(admission is{Mode:Story971},"the slot is listed and admitted from its own bytes: "+admission?.Mode+"/"+admission?.Day);}
            play=new Play956(root,output,kind,file,saves,index,true);var vm=play.Vm;var looks=new List<Look971>();string looksPath=Path.Combine(kept,"looks.json"),cellsPath=Path.Combine(kept,"cells"+own+".json");
            Sys4CanonicalSaveOwner956.Attempt Save(int n){var a=play!.Save(n)??throw new InvalidDataException("Story971: no save attempt.");return a;}
            void Written(int n,string moment)
            {
                var random=vm.RandomState;var a=Save(n);c.Check(a is{Result:0,Picture:0,Black:false}&&a.Outcome!.State==Store.State.Saved,moment+" is saved: "+a.Outcome?.State+"/"+a.Outcome?.Reason+" "+a.Refusal);
                c.Check(play!.Route.Idle!="SAVE.BIN"&&Labels956(vm,n)==611&&a.Outcome?.DataSha256==S.Sha(saves.ReadSlot(n)!),moment+": the menu closes, both files and the labels are written: "+play.Route.Idle);
                var made=Read(saves.ReadSlot(n)!);c.Check(made.Integer(0)==Story971&&Shape964(made).StartsWith("p-1:s0:b8:c8:r p0:",StringComparison.Ordinal)&&made.Resources764.SecondaryReloadCount>0,moment+": "+Shape964(made)+" pictures="+made.Resources764.SecondaryReloadCount);
                c.Check(!Sys4NativeSavePacket947.FromSlot(made).Records.ToArray().Any(r=>r.Id==54900),moment+": the menu erased the waiting sign (1CE, 41DA2C), as in every original message save");
                File.WriteAllText(Path.Combine(output,"cells"+n+".json"),JsonSerializer.Serialize((play.AtSave,play.Strings970==null?0:1,Listing971(play).ToArray()),new JsonSerializerOptions{IncludeFields=true}));
            }
            void Leave(string moment){play!.Leave();c.Check(Waits971(Last971(play))&&!vm.NativeRestoreFaulted817,"back at "+moment+": "+play.Route.Idle);}
            {
                Sys4VmTrace at;
                if(write&&slot==5)
                {
                    var hands=new MenuEntries957Tests.Player(play.Session.Client);hands.Settle();int[] point=CanonicalWorkshop674.Point(hands.L,2,0xB,0xF,0x19F,0x203,0x267);hands.Hover(point);hands.Press(false,point);hands.Detach();
                    at=Waiting971(play);for(int n=0;n<3;n++)at=Next971(play);c.Check(play.Live.RestoredStory964 is{Running:true}&&play.Session.G(0)==Story971,"in a story that began in play: mode "+play.Session.G(0));play.Reroute964();
                }
                else at=Waiting971(play);
                var first=See971(play,"at the save",at);looks.Add(first);
                if(write)
                {
                    c.Check(!Chooses971(at),"a waiting message");Written(7,"the waiting message");if(slot==67)Original971(c,play,original,saves.ReadSlot(7)!,false);
                    Leave("the same message");var closedMenu=See971(play,"after the save",Last971(play));Same971(c,first,closedMenu,Opened971(play));looks[0]=closedMenu;
                    if(slot is 66 or 5){Refusals971(c,play,folder);Leave("the same message after the refusals");}
                }
                else
                {
                    var cells=JsonSerializer.Deserialize<(int[],int,int[])>(File.ReadAllText(cellsPath),new JsonSerializerOptions{IncludeFields=true});var loaded=play.Session.Loaded!;
                    var differ=Enumerable.Range(0,cells.Item1.Length).Where(n=>cells.Item1[n]!=loaded.Integers[n]).ToArray();c.Check(cells.Item1.Length==play.Session.SavedIntegers&&differ.Length==0,"all "+cells.Item1.Length+" saved integers equal the held state; different: "+differ.Length+" "+string.Join(" ",differ.Take(16).Select(n=>n.ToString("X"))));
                    looks=JsonSerializer.Deserialize<List<Look971>>(File.ReadAllText(looksPath))!;var listing=cells.Item3.ToHashSet();
                    listing.Add(0x306C);listing.Add(0x4F8);listing.Add(0x7EA3D);foreach(int n in new[]{7,123}){listing.Add(-1-n);listing.Add(-1-0xD2-n);} // CALLBACK_LOAD@7C; the labels were written behind the save.
                    bool font=slot==5;Same971(c,looks[0],first with{Name="after the load"},listing,font);
                    if(own==7)
                    {
                        var a=Save(8);byte[] again=saves.ReadSlot(8)!;var rest=Unexplained968(file,again,play,out var summary);if(font)rest=rest.Where(x=>!System.Text.RegularExpressions.Regex.IsMatch(x,@"^Records\.Word\[([2-5]|9|10)\]\[5[5-9]\d\d\d\] ")).ToArray();Console.WriteLine("RELOADED971 "+summary);
                        c.Check(a.Result==0&&rest.Length==0,"the loaded moment saves as it was loaded, except for explained cells ("+summary+"); unexplained: "+rest.Length+" "+string.Join(" ",rest.Take(12)));listing.UnionWith(Listing971(play));Leave("the loaded message");
                    }
                    for(int n=1;n<looks.Count;n++){at=On971(play);Same971(c,looks[n],See971(play,"moment "+n+" after the load",at),listing);}
                    c.Check(looks.Count>=4,"moments compared after the load: "+(looks.Count-1));
                }
                if(write)
                {
                    for(int n=1;n<=4;n++)
                    {
                        at=On971(play);looks.Add(See971(play,"moment "+n,at));
                        if(Chooses971(at)&&!File.Exists(Path.Combine(folder,"SAVE123.DAT")))
                        {
                            Written(123,"the choice");if(slot is 66 or 162)Original971(c,play,original,saves.ReadSlot(123)!,true);if(slot==162)Catalogue971(c,play,folder);Leave("the same choice");Same971(c,looks[^1],See971(play,"after the choice was saved",Last971(play)),Opened971(play));
                        }
                    }
                    File.WriteAllText(looksPath,JsonSerializer.Serialize(looks));if(slot is 66 or 162)c.Check(File.Exists(Path.Combine(folder,"SAVE123.DAT")),"the choice was reached and saved");
                    c.Check(looks.Select(l=>l.Block+l.Stop+l.Script).Distinct().Count()==looks.Count,"different moments: "+string.Join(" ",looks.Select(l=>l.Script+"@"+l.Block)));
                }
                c.Check(play.Live.RestoredStory964 is not{Running:false}||slot!=5||!write,"still in the story");
            }
            saves.Close();c.Check(saves.LastClosing is null or{State:Store.State.Saved},"quitting writes the shared files: "+saves.LastClosing?.State);
        }
        catch(Exception e){c.Check(false,kind+": "+e);}
        finally
        {
            play?.Dispose();File.WriteAllLines(Path.Combine(output,"log.txt"),log);c.Failures.AddRange(failures);
            File.WriteAllText(result,JsonSerializer.Serialize(new Seen956(c.Failures.ToArray(),c.Count+checks.Count,"","","","","",0,0,0,0,0,new(),new(),Array.Empty<double>(),Array.Empty<double>(),Array.Empty<double>(),0,Math.Round(watch.Elapsed.TotalSeconds,1))));
        }
    }
    private static Sys4VmTrace Last971(Play956 play)=>Waiting971(play);
    // --save956:story, or story-SLOT for one save: 67 (message), 66 (message and choice), 5 (a story that begins in play), 162 (a displayed CG at a choice, and one of the catalogue).
    private static void Story971Test(string root,string output,string part,S.Checks c,Dictionary<string,object?> report)
    {
        foreach(int slot in part=="story"?new[]{66,67,5}:new[]{int.Parse(part.Split('-')[1])})
        {
            string folder=Path.Combine(output,"Tools","Artifacts","story-"+slot);bool One(string what){if(Start956(root,output,"story-"+slot+"-"+what,folder,c) is not {} seen)return false;report[slot+" "+what]=seen with{Failures=Array.Empty<string>()};return seen.Failures.Length==0;}
            One("write");if(!File.Exists(Path.Combine(folder,"SAVE07.DAT"))){c.Check(false,"slot "+slot+": process 1 wrote no save");continue;}
            One("read");if(slot is 66 or 162)One("choice");
        }
    }
}
