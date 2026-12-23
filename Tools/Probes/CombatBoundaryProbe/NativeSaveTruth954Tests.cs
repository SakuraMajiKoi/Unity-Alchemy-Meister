using System.Buffers.Binary;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Live=NativeSaveLive948Tests;

// Permanent regression test, taken from the independent review of 948/954.
// Every refusal leaves the random stream and the Data clock unchanged, and a
// complete capture holds the live values. Prints counts and numbers only.
internal static class NativeSaveTruth954Tests
{
    private static readonly List<string> lines=new();private static int failed;
    private static void Check(bool ok,string what){lines.Add((ok?"PASS ":"FAIL ")+what);if(!ok)failed++;Console.WriteLine(lines[^1]);}
    private static void Note(string what){lines.Add("NOTE "+what);Console.WriteLine(lines[^1]);}
    private static void Finish(string output,string name)
    {File.WriteAllLines(Path.Combine(output,"truth954.txt"),lines);Console.WriteLine((failed==0?"PASS":"FAIL")+"954_"+name+" checks="+lines.Count(l=>!l.StartsWith("NOTE"))+" failures="+failed);if(failed!=0)throw new InvalidDataException("T954 "+name+": "+failed+" failures");}
    private static string Slot(int n)=>"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+n.ToString("00")+".DAT";
    private static string? Refused(Action a){try{a();return null;}catch(Exception e){return e.GetType().Name+": "+e.Message;}}
    private static uint U(ReadOnlySpan<byte> p,int at)=>BinaryPrimitives.ReadUInt32LittleEndian(p[at..]);
    private static byte[] File_(Sys4NativeSaveCapture948 c)=>Sys4NativeSaveEncoder947.Encode(c.Payload!,new Sys4NativeSaveHeader947(c.FormatTag!.Value,c.GameIdentity,c.LocalTime,c.PlaySeconds!.Value),
        Sys4NativeSaveEncoder947.Keys.FromNativeDraws(c.Draws[0],c.Draws[1],c.Draws[2]),c.History);

    private static void Session(string root,string output,int slot,Action<Sys4CanonicalRestoreClient832,Sys4NativeSaveSlot710> run)
        =>RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:Slot(slot),live946:(prep,caller,music,sound,files,catalog,_)=>
        {
            string empty=Path.Combine(output,"EmptyListing");Directory.CreateDirectory(empty);int mode=prep.SavedMode834!.Value;
            var original=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(Path.Combine(root,Slot(slot))),1<<27));
            using var client=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,beforeFirst834:s=>Attach(s,empty,mode),prepareHostInput834:true);
            run(client,original);
            Check(!Directory.EnumerateFileSystemEntries(empty).Any(),"no file was written to the listing folder");
            string? gate=Refused(client.Game.ValidateNativeSavePolicy);Check(gate!=null,"production save gate refuses: "+gate);
            string? service=Refused(()=>WorkspaceSaveService.SaveQuick(client.Game,LoadAdmission946Tests.Vfs(root,output)));Check(service!=null,"workspace save service refuses: "+service);
        });
    private static void Attach(Sys4CanonicalSession s,string empty,int mode)=>Sys4CanonicalSaveCaller945.Attach(s,empty,mode);

    internal static void Run(string root,string output)
    {
        foreach(int slot in new[]{32,5})
        {string folder=Path.Combine(output,"Save"+slot.ToString("00"));Directory.CreateDirectory(folder);lines.Clear();failed=0;Truth(root,folder,slot);}
    }
    private static void Truth(string root,string output,int slot)
    {
        bool town=slot!=32;
        Session(root,output,slot,(client,original)=>
        {
            var session=client.Session;var vm=session.Core.Vm;var admission=Sys4NativeGameAdmission711.FromIndex(client.Preparation834.CopyIndex788());var random=new Random(954);
            int length=(int)admission.SavedLength(0),stringCount=(int)admission.SavedLength(2),floatCount=(int)admission.SavedLength(1);
            // Changes made in ordinary play, before the route to the save.
            var set=new Dictionary<uint,int>();
            for(int n=0;n<60;n++){uint cell=(uint)random.Next(20000,length);if(!vm.TryGetGlobalInteger(cell,out int v)||v!=0)continue;set[cell]=unchecked((int)(0x5A000000u+cell));vm.SetGlobalInteger(cell,set[cell]);}
            set[0x7EA39]=123457;vm.SetGlobalInteger(0x7EA39,123457);
            var texts=new Dictionary<uint,string>();foreach(uint n in new uint[]{(uint)stringCount-1,500,601}){texts[n]="T954-"+n+"\u3042\u30A2\u4E9C";vm.SetGlobalString(n,texts[n]);}
            for(uint n=0;n<floatCount;n++)vm.SetGlobalFloat(n,-3.25f-n);
            Live.ReachSave(client,town);
            // Changes at the held command, through the owners' own operations.
            var registry=session.Core.Registry;var view=session.Core.ViewState;var se=vm.AudioState.NativeSavedSeManager729!;var bgm=vm.AudioState.NativeBgm!;
            var clock=Live.Get<WorkspaceHostClockJournal>(session.Clock!,"journal");var time=new ushort[]{2027,1,5,8,9,10,11,12};int calls=0;ushort[] Time(){calls++;return time;}
            Note("before changes: music="+bgm.DesiredTrack+" sounds="+string.Join(",",Enumerable.Range(0,10).Select(se.ReadIdentity))+" records="+registry.Count+" play seconds in file="+Sys4NativeSaveHeader947.FromDocument(original.Container).PlaySeconds);
            var baseline=vm.CaptureNativeSavePacket948(admission,session.NativeEngine954,null,null,true);byte[] bytes0=Sys4NativeSaveEncoder947.EncodePayload(baseline.Payload!);
            int added=Enumerable.Range(3000000,100).First(id=>!Enumerable.Range(0,registry.Count).Any(n=>registry.IdAt(n)==id));registry.EnsureForCommand(added);
            int erased=registry.IdAt(registry.Count/3);registry.EraseForCommand(erased);
            view.SetRange(77,5);view.SetPivot(1.5f,2.5f,3.5f);
            var backup=Live.Get<uint[]>(registry.Surfaces,"descriptorBackup");var words=Enumerable.Range(0,30).Select(_=>random.Next(5000)).Distinct().ToArray();foreach(int w in words)backup[w]=0xC0000000u+(uint)w;
            var legacy=Live.Get<uint[]>(Live.Get<Sys4NativeAdvLayouts>(vm,"nativeAdvLayouts"),"legacyBackup");legacy[150]=0x1234;
            bgm.DesiredTrack=4242;var ids=Live.Get<int[]>(se,"identity4BC");for(int n=0;n<10;n++)ids[n]=700+n;
            // Held passes: no owner may move while the command is held.
            string Digest()=>LoadAdmission946Tests.Hash(Sys4NativeSaveEncoder947.EncodePayload(vm.CaptureNativeSavePacket948(admission,session.NativeEngine954,null,null,true).Payload!))+"/"+vm.RandomState+"/"+vm.TimerState.VirtualTimeMilliseconds;
            string held=Digest();var bridge=session.RestoreInputBridge834!;int presents=session.RestoreNativePresents827;
            for(int n=0;n<150;n++){var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:bridge.Observe(Sys4InputSnapshot.AvailableIdle));if(tick.Trace.StopLabel!=Sys4Vm.NativeSaveCaptureLabel945)throw new InvalidDataException("T954 left the hold.");Thread.Sleep(10);}
            Check(Digest()==held,"150 host passes and 1.5 s at the held command change no packet byte, random state or clock (presents +"+(session.RestoreNativePresents827-presents)+")");
            // Refusals and callbacks.
            uint rng=vm.RandomState;int journal=clock.Count;
            var engine=session.NativeEngine954;Live.Set(session,"<NativeEngine954>k__BackingField",null);
            string? why=Refused(()=>session.ProduceNativeSave948(Time));Live.Set(session,"<NativeEngine954>k__BackingField",engine);
            Check(why!=null&&calls==0&&vm.RandomState==rng&&clock.Count==journal,"refused capture: no host time call, draw or clock observation");
            Check(Refused(()=>session.ProduceNativeSave948(()=>throw new TimeoutException("host")))!.StartsWith("TimeoutException")&&vm.RandomState==rng,"a throwing host time source draws nothing");
            Check(clock.Count==journal,"a throwing host time source leaves no clock observation");
            why=Refused(()=>session.ProduceNativeSave948(()=>null!));Check(why!=null&&why.Contains("HeaderLocalTime")&&vm.RandomState==rng,"a missing host time is refused by name and draws nothing");
            Check(clock.Count==journal,"a refused malformed host time leaves no clock observation; journal +"+(clock.Count-journal));
            journal=clock.Count;
            Check(Refused(()=>session.ProduceNativeSave948(()=>{vm.SetRandomSeed(99);return time;}))!=null&&vm.RandomState==99,"a host callback that reseeds the stream: commit refuses and draws nothing");vm.SetRandomSeed(rng);
            Exception? other=null;var thread=new Thread(()=>{try{session.ProduceNativeSave948(Time);}catch(Exception e){other=e;}});thread.Start();thread.Join();
            Check(other!=null&&vm.RandomState==rng,"another thread cannot capture: "+other?.Message);
            // Unknown cells: random positions, every one named.
            var cells=Live.Get<Sys4IntegerCells>(vm,"_globalIntegers");int wrong=0;
            for(int n=0;n<300;n++){int at=random.Next(length);cells.NativePresence[at]=0;var c=vm.CaptureNativeSavePacket948(admission,engine,null,null,true);if(c.Payload!=null||c.Refusal(Field.Integers)!="cell "+at+" is not known")wrong++;cells.NativePresence[at]=1;}
            Check(wrong==0,"300 random unknown integer cells are each refused by index");wrong=0;
            var bank=Live.Get<Dictionary<uint,string>>(vm,"_globalStrings");
            for(uint n=0;n<stringCount;n++){string old=bank[n];bank.Remove(n);var c=vm.CaptureNativeSavePacket948(admission,engine,null,null,true);if(c.Payload!=null||c.Refusal(Field.Strings)!="entry "+n+" is not known")wrong++;bank[n]=old;}
            Check(wrong==0,"each of "+stringCount+" missing strings is refused by index");wrong=0;
            var floats=Live.Get<Dictionary<uint,float>>(vm,"_globalFloats");for(uint n=0;n<floatCount;n++){float old=floats[n];floats.Remove(n);if(vm.CaptureNativeSavePacket948(admission,engine,null,null,true).Refusal(Field.Floats)==null)wrong++;floats[n]=old;}
            Check(wrong==0,"each of "+floatCount+" missing floats is refused");
            var known=Live.Get<bool[]>(registry.Surfaces,"descriptorBackupKnown");wrong=0;for(int n=0;n<200;n++){int at=random.Next(5000);known[at]=false;if(vm.CaptureNativeSavePacket948(admission,engine,null,null,true).Refusal(Field.SecondaryRows)!="descriptor backup row "+at/5+" is not known")wrong++;known[at]=true;}
            Check(wrong==0,"200 random unknown descriptor words are refused");
            // The capture itself, parsed by hand and by the older reader.
            journal=clock.Count;var capture=session.ProduceNativeSave948(Time);Note("complete capture: clock journal +"+(clock.Count-journal));
            Check(capture.RandomBefore==rng&&vm.RandomState==capture.RandomAfter,"exactly three draws after all refusals");
            byte[] file=File_(capture);var liveIntegers=cells.NativeValues.AsSpan(0,length).ToArray();
            // Owned copies: later live changes must not reach the finished packet.
            vm.SetGlobalInteger(0x7EA39,1);bank[500]="later";backup[words[0]]=7;ids[0]=1;view.SetRange(1,1);
            Check(File_(capture).AsSpan().SequenceEqual(file),"later live changes do not reach the finished packet");
            var read=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,1<<27));var p=read.Container.Payload.Span;
            Check(set.All(x=>read.Integer(x.Key)==x.Value)&&read.Integer(0x7EA39)==123457,set.Count+" integers changed after the load are in the file, including the money");
            int unequal=0;for(int n=0;n<length;n++)if((int)U(p,read.BankOffsets[0]+n*4)!=liveIntegers[n])unequal++;Check(unequal==0,"all "+length+" saved integers equal the live bank");
            Check(Enumerable.Range(0,floatCount).All(n=>BitConverter.Int32BitsToSingle((int)U(read.Container.Payload.Span,read.BankOffsets[1]+n*4))==-3.25f-n),"changed floats are in the file");
            var raw=read.OpaqueStrings.ToArray();int at2=0;var found=new Dictionary<uint,bool>();for(uint n=0;n<stringCount;n++){int end=Array.IndexOf(raw,(byte)0,at2);if(texts.TryGetValue(n,out var t))found[n]=raw.AsSpan(at2,end-at2).SequenceEqual(Sys4TextEncoding.ShiftJis.GetBytes(t));at2=end+1;}
            Check(found.Count==3&&found.Values.All(x=>x),"changed strings are in the file with their native bytes");
            Check((int)U(p,8)==4242&&Enumerable.Range(0,10).All(n=>(int)U(read.Container.Payload.Span,12+n*4)==700+n),"changed music track and ten sound identities are in the file");
            Check(U(p,0x34+150*4)==0x1234&&words.All(w=>U(read.Container.Payload.Span,0x4e4+w*4)==0xC0000000u+(uint)w),"changed descriptor words are in the file");
            int recordAt=read.RecordHeaderOffset,records=(int)U(p,recordAt+4);var saved=new Dictionary<int,uint[]>();
            var packet=Sys4NativeSavePacket947.FromSlot(read);foreach(var r in packet.Records)saved[r.Id]=r.Words.ToArray();var wordsNow=new uint[185];int bad=0;
            for(int n=0;n<registry.Count;n++){registry.RequireExisting(registry.IdAt(n)).CopyWordsTo(wordsNow);if(!saved.TryGetValue(registry.IdAt(n),out var w)||!w.AsSpan().SequenceEqual(wordsNow))bad++;}
            Check(records==registry.Count&&saved.ContainsKey(added)&&!saved.ContainsKey(erased)&&bad==0,"the new record is in the file, the erased one is not, all "+records+" records equal the live ones");
            Check(packet.CopiedRecord[6]==0x3FC00000&&packet.CopiedRecord[8]==0x40600000&&(packet.Manager4ACAC,packet.Manager4ACB0)==(77u,5u),"changed view range and copied record are in the file");
            Check(U(file,4)==0x46333334&&Sys4NativeSaveHeader947.FromDocument(read.Container).LocalTime.SequenceEqual(time),"header tag and local time");
            // Repeats.
            journal=clock.Count;calls=0;uint after=vm.RandomState;why=Refused(()=>session.ProduceNativeSave948(Time));
            Check(why!=null&&vm.RandomState==after,"a second save at the same command is refused without a draw: "+why);
            Check(calls==0&&clock.Count==journal,"the refused second save observes no host time or clock; host calls "+calls+", journal +"+(clock.Count-journal));
            var shared=vm.TakeNativeSharedDraws954(capture);Check(shared.RandomBefore==after&&vm.RandomState==shared.RandomAfter&&Refused(()=>vm.TakeNativeSharedDraws954(capture))!=null,"shared draws once");
        });
        Finish(output,"TRUTH"+slot);
    }
}
