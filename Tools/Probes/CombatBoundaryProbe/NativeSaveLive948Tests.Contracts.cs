using System.Collections;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Section=NativeSaveSections947.Section;

internal static partial class NativeSaveLive948Tests
{
    // Every test changes one live owner of the held session, observes the
    // result, and puts the owner back. The final state check proves that.
    private sealed partial class Examination
    {
        private byte[] produced=Array.Empty<byte>();
        //Synthetic framing only: the stream is not a real history.
        private static readonly byte[] trailer={24,0,0,0,24,0,0,0,4,0,0,0,1,2,3,4};
        private object Context(int slot)=>Get<IDictionary>(vm,"_nativeContexts")[slot]!;
        private Sys4IntegerReturnStack CutoffReturns()=>(Sys4IntegerReturnStack)Context(1).GetType().GetProperty("ReturnStack",All)!.GetValue(Context(1))!;
        private static string Backing(string property)=>"<"+property+">k__BackingField";
        private Sys4NativeSaveCapture948 Owners()=>vm.CaptureNativeSavePacket948(admission,session.NativeEngine954,null,null,true);

        private void Refusals()
        {
            var normal=Owners().UnprovedFields().ToHashSet();
            void Unknown(Field[] fields,string name,Action change,Action revert)
            {
                string label=string.Join("+",fields)+" unknown ("+name+")";
                try
                {
                    change();var capture=Owners();var refused=capture.UnprovedFields().Where(f=>!normal.Contains(f)).ToArray();
                    Check(refused.ToHashSet().SetEquals(fields),label+" refuses exactly its field; got "+string.Join(",",refused));
                    Check(capture.Payload==null,label+" yields no packet");
                    string text="";try{capture.RequireComplete();}catch(Sys4NativeSaveRefusal947 e){text=e.Reason;}
                    Check(fields.All(f=>text.Contains(f+" UNPROVED: ")),label+" is named by the producer refusal");
                    if(capture.ProvedParts!=null)
                    {
                        var (bytes,excluded)=Diagnostic(capture);var other=NativeSaveSections947.Compare(produced,bytes).Where(d=>!excluded.Contains(d.Section)).ToArray();
                        Check(excluded.Count!=0&&other.Length==0,label+" keeps every other section in the diagnostic: "+NativeSaveSections947.Summary(other));
                    }
                }
                catch(Exception e){Check(false,label+" threw "+e.GetType().Name+": "+e.Message);}
                finally{revert();}
            }
            void Swap(Field[] fields,string name,object owner,string member,object? value)
            {var old=Info(owner,member).GetValue(owner);Unknown(fields,name,()=>Set(owner,member,value),()=>Set(owner,member,old));}
            void Text(string name,string? value)
            {
                var bank=new Dictionary<uint,string>(Get<Dictionary<uint,string>>(vm,"_globalStrings"));
                if(value=="absent")bank.Remove(210);else bank[210]=value!;
                Swap(new[]{Field.Strings},name,vm,"_globalStrings",bank);
            }
            var layouts=Get<Sys4NativeAdvLayouts>(vm,"nativeAdvLayouts");var surfaces=session.Core.Registry.Surfaces;
            Swap(new[]{Field.MusicTrack},"no music owner",vm.AudioState,"_nativeBgm",null);
            Swap(new[]{Field.SoundEffects},"identities not known",vm.AudioState,Backing("NativeSavedSeIdentitiesKnown729"),false);
            Swap(new[]{Field.PrimaryRows},"no reached block initialization",layouts,"freshBlockOwnership",false);
            var known=Get<bool[]>(surfaces,"descriptorBackupKnown");
            for(int word=0;word<5;word++){int at=7*5+word;Unknown(new[]{Field.SecondaryRows},"row 7 word "+word,()=>known[at]=false,()=>known[at]=true);}
            Swap(new[]{Field.SecondaryRows},"no reached backup write",surfaces,"descriptorBackupWritten",false);
            Swap(new[]{Field.PrimaryRows,Field.SecondaryRows,Field.Records,Field.ManagerRange,Field.CopiedRecord},"no graphics owner",vm,"_nativeRangeRenderPass",null);

            var blocks=Get<int[]>(vm,"nativeContextBlockWord5800C");int block=blocks[0];
            Unknown(new[]{Field.Frames},"block register outside its source table",()=>blocks[0]=1,()=>blocks[0]=block);
            foreach(int parent in new[]{-10,-11,0})
                Swap(new[]{Field.Frames},"context 1 parent "+(parent==0?1:parent),Context(1),"NativeLoadParent57FEC",parent==0?1:parent);
            var boundary=vm.NativeSaveBoundary709;int input=vm.NativeInputSlot,cutoff=boundary.Cutoff;
            void Depth(int slot,int active){Set(boundary,Backing("Cutoff"),slot);Set(vm,"saveCaptureCutoff945",slot);Set(vm,"_nativeInputSlot",active);Set(vm,"saveCaptureInputSlot945",active);}
            Unknown(new[]{Field.Frames},"41 frames",()=>Depth(40,41),()=>Depth(cutoff,input));

            var integers=Get<Sys4IntegerCells>(vm,"_globalIntegers");int last=(int)admission.SavedLength(0)-1;
            foreach(int cell in new[]{0,12345,last})Unknown(new[]{Field.Integers},"cell "+cell,()=>integers.NativePresence[cell]=0,()=>integers.NativePresence[cell]=1);
            Swap(new[]{Field.Floats},"cell 0",vm,"_globalFloats",new Dictionary<uint,float>());
            Text("absent entry","absent");Text("null entry",null);Text("embedded terminator","A\0B");Text("no native byte form","\uD800");
            Text("several native byte forms",Sys4NativeSaveText948.FirstAmbiguous().ToString());
            var pointers=new Sys4IntegerPointers();pointers[0]=new Sys4IntegerAddress(true,5);
            Swap(new[]{Field.IntegerPointers},"live pointer",vm,"_globalIntegerPointers",pointers);
            Swap(new[]{Field.StringPointers},"live pointer",vm,"_globalStringPointers",new Dictionary<uint,Sys4StringAddress>{[0]=new Sys4StringAddress(true,5)});

            //Fields without a refusable live state: bank5 count, identity and draws.
            Check(Throws<ArgumentNullException>(()=>vm.CaptureNativeSavePacket948(null!,session.NativeEngine954,null,null,true)),"IgnoredBank5Count and HeaderIdentity need an admitted source layout");
            Check(Throws<InvalidDataException>(()=>Sys4NativeGameAdmission711.FromIndex(new byte[0x12c])),"HeaderIdentity needs a valid source index");
            Check(Owners().Proved(Field.HeaderFormatTag)&&Owners().FormatTag==0x46333334,"HeaderFormatTag is proved by the engine identity");
            var ownerless=vm.CaptureNativeSavePacket948(admission,null,null,null,true);
            Check(ownerless.Refusal(Field.HeaderFormatTag)!=null&&ownerless.FormatTag==null,"HeaderFormatTag is refused without the engine identity");
            Check(session.NativeEngine954 is {FileVersion:"4.33F"} engine&&engine.ImageSha256==Sys4NativeEngineIdentity954.ReviewedImageSha256&&session.NativeEngineRefusal954==null,"the session holds the reviewed engine identity");
            Check(Throws<NotSupportedException>(()=>Sys4NativeEngineIdentity954.FromImage(new byte[64])),"an unreviewed engine image has no identity");
            Check(Throws<NotSupportedException>(()=>Sys4NativeEngineIdentity954.FromProfile(Sys4NativeEngineIdentity954.ReviewedImageSha256,"4.34F")),"an unreviewed engine version has no identity");
            foreach(string text in new[]{"4.33 ","4.33","433F","4,33F","4.3xF","v.33F","4.33FF",""})
                Check(Throws<InvalidDataException>(()=>Sys4NativeEngineIdentity954.FromProfile(Sys4NativeEngineIdentity954.ReviewedImageSha256,text)),"a malformed engine version is refused, length "+text.Length);
            foreach(string folder in new[]{"absent","changed"})
            {
                string at=Path.Combine(output,"Engine954-"+folder);Directory.CreateDirectory(at);if(folder=="changed")File.WriteAllBytes(Path.Combine(at,Sys4NativeEngineIdentity954.ImageName),new byte[64]);
                Check(Sys4NativeEngineIdentity954.FromInstallation(new EngineFolder(at),out var why)==null&&why!=null,"an installation with an "+folder+" engine image is refused");
            }
            bool History(byte[]? bytes){var c=session.InspectNativeSave948(null,bytes);return c.Proved(Field.History)&&c.History.SequenceEqual(bytes);}
            Check(!History(null)&&!History(Array.Empty<byte>())&&!History(new byte[12]),"History refuses missing, empty and header-only bytes");
            foreach(int at in new[]{0,4,8}){var bad=(byte[])trailer.Clone();bad[at]^=1;Check(!History(bad),"History refuses inconsistent framing word "+at);}
            Check(!History(trailer[..^1])&&!History(trailer.Append((byte)0).ToArray()),"History refuses truncated and trailing bytes");
            var owned=(byte[])trailer.Clone();var kept=session.InspectNativeSave948(null,owned);owned[12]^=0xff;
            Check(History(trailer)&&kept.History.SequenceEqual(trailer),"a framed History input is accepted as an owned copy");
            var none=session.InspectNativeSave948(null);
            Check(none.Refusal(Field.HeaderLocalTime)!=null&&none.Refusal(Field.HeaderPlaySeconds)!=null&&none.PlaySeconds==null&&none.LocalTime.Length==0,"header times without a host source are refused");
        }

        // Neutral stand-ins for unproved fields. Their sections, and sections
        // whose size follows from them, are reported as excluded.
        private (byte[] Payload,HashSet<Section> Excluded) Diagnostic(Sys4NativeSaveCapture948 capture)
        {
            var p=capture.ProvedParts!;var excluded=new HashSet<Section>();
            T Need<T>(T? value,Func<T> neutral,params Section[] sections) where T:class
            {if(value!=null)return value;foreach(var s in sections)excluded.Add(s);return neutral();}
            if(p.MusicTrack==null)excluded.Add(Section.Header);if(p.ManagerRange==null)excluded.Add(Section.Manager);
            int Length(int bank)=>(int)admission.SavedLength(bank);
            var packet=new Sys4NativeSavePacket947(p.MusicTrack??0,Need(p.SoundEffects,()=>new int[10],Section.SoundEffects),
                Need(p.Primary,()=>new Sys4NativeSaveResources764.Primary[100],Section.PrimaryResources),Need(p.Secondary,()=>new Sys4NativeSaveResources764.Secondary[1000],Section.SecondaryResources),
                Need(p.Frames,()=>new[]{new Sys4NativeSavePacket947.Frame(-1,0,Array.Empty<int>(),-1,-1,false)},Section.Frames,Section.Header,Section.UnusedReturnWords),
                Need(p.Integers,()=>new int[Length(0)],Section.Integers),Need(p.FloatBits,()=>new uint[Length(1)],Section.Floats),
                Need(p.Strings,()=>Enumerable.Range(0,Length(2)).Select(_=>Array.Empty<byte>()).ToArray(),Section.Strings,Section.StringWords,Section.StringSlack,Section.AllocationTail),
                Need(p.IntegerPointers,()=>new uint[Length(3)],Section.IntegerPointers),Need(p.StringPointers,()=>new uint[Length(4)],Section.StringPointers),p.IgnoredBank5Count!.Value,
                Need(p.Records,()=>Array.Empty<Sys4NativeSavePacket947.Record>(),Section.Records,Section.RecordHeader,Section.AllocationTail),
                unchecked((uint)(p.ManagerRange?.First??0)),unchecked((uint)(p.ManagerRange?.Count??0)),Need(p.CopiedRecord,()=>new uint[185],Section.CopiedRecord),admission);
            //Null pointers and an absent live pointer have the same neutral bytes;the field stays unproved.
            return(Sys4NativeSaveEncoder947.EncodePayload(packet),excluded);
        }

        private void Mutations()
        {
            void Changes(string name,Section[] sections,Action change,Action revert,int? count=null)
            {
                try
                {
                    change();var capture=Owners();if(capture.Payload==null){Check(false,name+" refused: "+string.Join(",",capture.UnprovedFields()));return;}
                    var found=NativeSaveSections947.Compare(produced,Sys4NativeSaveEncoder947.EncodePayload(capture.Payload));
                    Check(found.Select(d=>d.Section).ToHashSet().SetEquals(sections)&&(count==null||found.Count==count),"live "+name+" appears in exactly "+string.Join("+",sections)+"; got "+NativeSaveSections947.Summary(found));
                }
                catch(Exception e){Check(false,"live "+name+" threw "+e.GetType().Name+": "+e.Message);}
                finally{revert();}
            }
            void Word(string name,Section section,uint[] owner,int at){uint old=owner[at];Changes(name,new[]{section},()=>owner[at]=old^0x5a5a5a5au,()=>owner[at]=old,1);}
            var bgm=vm.AudioState.NativeBgm!;int track=bgm.DesiredTrack;
            Changes("music track",new[]{Section.Header},()=>bgm.DesiredTrack=track+1,()=>bgm.DesiredTrack=track,1);
            var se=Get<int[]>(vm.AudioState.NativeSavedSeManager729!,"identity4BC");
            for(int n=0;n<10;n++){int at=n,old=se[n];Changes("sound identity "+n,new[]{Section.SoundEffects},()=>se[at]=old+1,()=>se[at]=old,1);}
            int unsaved=se[10];Changes("sound identity 10 (not saved)",Array.Empty<Section>(),()=>se[10]=unsaved+1,()=>se[10]=unsaved);
            foreach(int at in new[]{0,150,299}){Word("legacy descriptor backup word "+at,Section.PrimaryResources,Get<uint[]>(Get<Sys4NativeAdvLayouts>(vm,"nativeAdvLayouts"),"legacyBackup"),at);}
            var surfaces=session.Core.Registry.Surfaces;foreach(int at in new[]{0,2501,4999})Word("descriptor backup word "+at,Section.SecondaryResources,Get<uint[]>(surfaces,"descriptorBackup"),at);
            var live=Get<uint[]>(surfaces,"colorKeys");uint key=live[500];
            Changes("live descriptor bank (not saved before opcode 71)",Array.Empty<Section>(),()=>live[500]=key^1u,()=>live[500]=key);

            var integers=Get<Sys4IntegerCells>(vm,"_globalIntegers").NativeValues;int end=(int)admission.SavedLength(0);
            foreach(int cell in new[]{0,54321,end-1}){int old=integers[cell];Changes("integer "+cell,new[]{Section.Integers},()=>integers[cell]=~old,()=>integers[cell]=old,1);}
            if(end<integers.Length){int old=integers[end];Changes("integer "+end+" (beyond the saved length)",Array.Empty<Section>(),()=>integers[end]=~old,()=>integers[end]=old);}
            var floats=Get<Dictionary<uint,float>>(vm,"_globalFloats");float number=floats[0];
            Changes("float 0",new[]{Section.Floats},()=>floats[0]=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(number)^1),()=>floats[0]=number,1);
            var strings=Get<Dictionary<uint,string>>(vm,"_globalStrings");string text=strings[210];var ascii=new string('A',Sys4TextEncoding.ShiftJis.GetByteCount(text));
            Changes("string 210 with equal byte length",new[]{Section.Strings},()=>strings[210]=ascii,()=>strings[210]=text,1);

            var blocks=Get<int[]>(vm,"nativeContextBlockWord5800C");int block=blocks[1];
            Changes("cutoff block register",new[]{Section.Frames},()=>blocks[1]=-1,()=>blocks[1]=block,1);
            //40DB32: a deeper live stack leaves one-1 word after the encoded prefix.
            var returns=CutoffReturns();int depth=returns.Count;var script=((Sys4ResolvedScript)Context(1).GetType().GetProperty("Resolved",All)!.GetValue(Context(1))!).Script;
            var first=Owners().Payload!.Frames[1];Check(depth>first.ReturnIndices.Length&&first.StoppedAtUnmatchedReturn,"live return depth "+depth+" beyond its encoded prefix "+first.ReturnIndices.Length+" sets the unmatched-return marker");
            Changes("return depth equal to its prefix",new[]{Section.UnusedReturnWords},()=>returns.ApplyNativeCount(0),()=>returns.ApplyNativeCount(depth),1);
            int saved=returns.NativeItems[0];
            Changes("one matched return",new[]{Section.Frames},()=>{returns.NativeItems[0]=Sys4Header.Size+(script.ReturnTable944[0]+3)*4;returns.ApplyNativeCount(1);
                var f=Owners().Payload!.Frames[1];Check(!f.StoppedAtUnmatchedReturn&&f.ReturnIndices.Length==1,"a fully matched live return stack clears the marker");},()=>{returns.NativeItems[0]=saved;returns.ApplyNativeCount(depth);},2);

            var registry=session.Core.Registry;var words=new uint[185];int id=registry.IdAt(registry.Count/2);var record=Get<uint[]>(registry.RequireExisting(id),RecordArray(registry.RequireExisting(id)));
            foreach(int at in new[]{0,100,184})Word("record "+id+" word "+at,Section.Records,record,at);
            var view=session.Core.ViewState;foreach(int at in new[]{0,181,184})Word("configured view word "+at,Section.CopiedRecord,Get<uint[]>(view,"record"),at);
            int start=view.First428,count=view.Count42C;
            Changes("manager range start",new[]{Section.Manager},()=>Set(view,Backing("First428"),start+1),()=>Set(view,Backing("First428"),start),1);
            Changes("manager range count",new[]{Section.Manager},()=>Set(view,Backing("Count42C"),count+1),()=>Set(view,Backing("Count42C"),count),1);
            var drawn=registry.CopiedRecord;var transient=Get<uint[]>(drawn,RecordArray(drawn));uint stack=transient[181];
            Changes("registry draw copy (native stack local)",Array.Empty<Section>(),()=>transient[181]=stack^1u,()=>transient[181]=stack);
        }
        private static string RecordArray(object owner)=>owner.GetType().GetFields(All).First(f=>f.FieldType==typeof(uint[])&&((uint[])f.GetValue(owner)!).Length==185).Name;

        private void Draws()
        {
            //Public check vector of this generator: seed1 gives41,18467,6334.
            uint seed=1;Check(Sys4NativeSaveCapture948.Draw(ref seed)==41&&Sys4NativeSaveCapture948.Draw(ref seed)==18467&&Sys4NativeSaveCapture948.Draw(ref seed)==6334,"random routine matches its known sequence");
            uint before=vm.RandomState;int phase=vm.RandomPhase,modulo=vm.RandomModuloCount;var c=Owners();ulong x=before;var expected=new int[3];
            for(int n=0;n<3;n++){x=(x*214013+2531011)%4294967296UL;expected[n]=(int)(x/65536%32768);}
            Check(c.Draws.SequenceEqual(expected)&&c.RandomBefore==before&&c.RandomAfter==(uint)x&&vm.RandomState==before,"draws are the next three stream values in order, and only observed");
            Check(Throws<Sys4NativeSaveRefusal947>(()=>vm.CommitNativeSaveDraws948(c))&&vm.RandomState==before,"an incomplete capture cannot advance the random stream");
            string reason="";var owner=session.NativeEngine954;Set(session,Backing("NativeEngine954"),null);
            try{session.ProduceNativeSave948(Time);}catch(Sys4NativeSaveRefusal947 e){reason=e.Message;}finally{Set(session,Backing("NativeEngine954"),owner);}
            report["producerRefusalWithoutEngine"]=reason;
            Check(reason.Contains("HeaderFormatTag UNPROVED")&&!reason.Contains("History UNPROVED")&&vm.RandomState==before,"without the engine identity the producer refuses by field name and draws nothing");
            //Protected presentation records a placeholder for each message, so such a history is
            //refused. The Workshop history is empty; the test adds one message and removes it.
            var layouts=Get<Sys4NativeAdvLayouts>(vm,"nativeAdvLayouts");var messages=Get<IList>(layouts,"textHistory");byte[] empty=vm.CaptureNativeHistory950().Write();
            layouts.AddTextHistory(1,0,0,0,0,0,1,0,0,0,0,"A");
            string missing="";var opaque=vm.OpaqueNativePresentation698;var clock=vm.TimerState.VirtualTimeMilliseconds;vm.OpaqueNativePresentation698=()=>true;
            try{session.ProduceNativeSave948(Time);}catch(Sys4NativeSaveRefusal947 e){missing=e.Message;}finally{vm.OpaqueNativePresentation698=opaque;messages.RemoveAt(messages.Count-1);}
            Check(vm.CaptureNativeHistory950().Write().AsSpan().SequenceEqual(empty),"the test message is removed again");
            Check(missing.Contains("History UNPROVED: "+Sys4NativeHistoryRefusal950.Prefix)&&!missing.Contains("HeaderFormatTag")&&vm.RandomState==before,"the producer refuses an unavailable live history by name and draws nothing");
            Check(vm.TimerState.VirtualTimeMilliseconds==clock,"a refused producer does not observe the clock");
            //The commit rule itself, with a synthetic all-proved status.
            var complete=new Sys4NativeSaveCapture948(new string?[Sys4NativeSaveCapture948.FieldCount],c.Payload,null,c.GameIdentity,before,c.RandomAfter,expected,SyntheticTime,0,trailer,c.FormatTag);
            Check(Throws<InvalidOperationException>(()=>vm.TakeNativeSharedDraws954(complete))&&vm.RandomState==before,"no shared-file draws before the numbered save is committed");
            vm.CommitNativeSaveDraws948(complete);
            Check(vm.RandomState==(uint)x&&vm.RandomPhase==phase&&vm.RandomModuloCount==modulo,"a committed save advances the stream by exactly three draws; opcode 60 counters stay");
            Check(Throws<InvalidOperationException>(()=>vm.CommitNativeSaveDraws948(complete))&&vm.RandomState==(uint)x,"one capture cannot be committed twice");
            ResetCommit(before);
        }
        private void ResetCommit(uint seed){vm.SetRandomSeed(seed);Set(vm,"committedSave954",null);Set(vm,"committedSaveExecuted954",-1L);}

        // The complete producer on the real session, with its live history.
        private void Produce()
        {
            uint before=vm.RandomState;ulong x=before;var expected=new int[6];uint middle=0;
            for(int n=0;n<6;n++){x=(x*214013+2531011)%4294967296UL;expected[n]=(int)(x/65536%32768);if(n==2)middle=(uint)x;}
            var capture=session.ProduceNativeSave948(Time);
            Check(capture.History.SequenceEqual(vm.CaptureNativeHistory950().Write()),"the producer uses the live history");
            Check(capture.UnprovedFields().Length==0&&capture.Draws.SequenceEqual(expected[..3])&&vm.RandomState==middle,"the producer returns a complete capture and commits its three draws");
            var file=Sys4NativeSaveEncoder947.Encode(capture.Payload!,new Sys4NativeSaveHeader947(capture.FormatTag!.Value,capture.GameIdentity,capture.LocalTime,capture.PlaySeconds!.Value),
                Sys4NativeSaveEncoder947.Keys.FromNativeDraws(capture.Draws[0],capture.Draws[1],capture.Draws[2]),capture.History);
            Check(file.AsSpan(4,4).SequenceEqual(new byte[]{0x34,0x33,0x33,0x46}),"encoded header bytes 4..7 are 34 33 33 46");
            Check(Throws<InvalidOperationException>(()=>session.ProduceNativeSave948(Time))&&vm.RandomState==middle,"one held command cannot commit a second save");
            var other=vm.CaptureNativeSavePacket948(admission,session.NativeEngine954,null,trailer,true);
            Check(Throws<InvalidOperationException>(()=>vm.TakeNativeSharedDraws954(other))&&vm.RandomState==middle,"another capture cannot take the shared-file draws");
            vm.SetRandomSeed(middle^1);Check(Throws<InvalidOperationException>(()=>vm.TakeNativeSharedDraws954(capture))&&vm.RandomState==(middle^1),"shared-file draws refuse a changed stream");vm.SetRandomSeed(middle);
            var shared=vm.TakeNativeSharedDraws954(capture);
            Check(new[]{shared.High,shared.Low,shared.Divisor}.SequenceEqual(expected[3..])&&shared.RandomBefore==middle&&shared.RandomAfter==(uint)x&&vm.RandomState==(uint)x,"shared-file draws are the next three stream values");
            Check(Throws<InvalidOperationException>(()=>vm.TakeNativeSharedDraws954(capture))&&vm.RandomState==(uint)x,"shared-file draws cannot be taken twice");
        }
        private sealed class EngineFolder:Kamidori.Vfs.IReadOnlyVfs
        {
            private readonly string folder;internal EngineFolder(string folder)=>this.folder=folder;
            public bool TryResolve(string id,out Kamidori.Vfs.VfsEntry entry){entry=null!;string path=Path.Combine(folder,id);if(!File.Exists(path))return false;entry=new Kamidori.Vfs.VfsEntry(id,Kamidori.Vfs.VfsSourceKind.OriginalLoose,path,0,(int)new FileInfo(path).Length);return true;}
            public Kamidori.Vfs.VfsEntry Resolve(string id)=>TryResolve(id,out var entry)?entry:throw new FileNotFoundException(id);
            public Kamidori.Vfs.VfsEntry ResolveNumeric(int id)=>throw new NotSupportedException();
            public byte[] ReadAllBytes(string id)=>Resolve(id).ReadAllBytes();
        }
        //Observing the save clock is recorded by its journal, so these run last.
        private void HeaderTimes()
        {
            var wrong=session.InspectNativeSave948(()=>new ushort[7]);
            Check(wrong.Refusal(Field.HeaderLocalTime)!=null&&wrong.LocalTime.Length==0,"HeaderLocalTime refuses a malformed SYSTEMTIME");
            var epoch=Info(vm,"nativeDataEpochSeconds773");var old=epoch.GetValue(vm);
            try{epoch.SetValue(vm,null);var c=session.InspectNativeSave948(Time);Check(c.Refusal(Field.HeaderPlaySeconds)!=null&&c.PlaySeconds==null&&c.Proved(Field.HeaderLocalTime),"HeaderPlaySeconds refuses an unknown clock epoch");}
            finally{epoch.SetValue(vm,old);}
        }
        private static bool Throws<T>(Action action) where T:Exception{try{action();return false;}catch(T){return true;}}

        // Cause of945's varying ValuesSha256: the same bank in insertion order
        // and in index order. Tables: global bank first, then context banks.
        private void StageOrder()
        {
            var stage=vm.StageNativeSaveCapture945(NativeSaveCapture945Tests.Limits);
            using var reader=new BinaryReader(new MemoryStream(stage.CopyValuesForVerification(),false));var graph=Sys4ValueOwnerCheckpoint.Read(reader,NativeSaveCapture945Tests.Limits);
            string Order<T>(IEnumerable<KeyValuePair<uint,T>> rows,Func<T,string> text)
            {using var m=new MemoryStream();using var w=new BinaryWriter(m);foreach(var r in rows){w.Write(r.Key);w.Write(text(r.Value));}return Hash(m.ToArray())[..16];}
            string Pair<T>(IEnumerable<KeyValuePair<uint,T>> rows,Func<T,string> text)
            {var all=rows.ToArray();return "count="+all.Length+" insertionOrder="+Order(all,text)+" indexOrder="+Order(all.OrderBy(r=>r.Key),text);}
            report["stage945"]=new{stage.ValueBytes,stage.ValuesSha256,integers=graph.Integer.Cells.Select(c=>Pair(c,v=>v.ToString())).ToArray(),
                floats=graph.Floats.Select(d=>Pair(d,v=>BitConverter.SingleToInt32Bits(v).ToString())).ToArray(),strings=graph.Strings.Select(d=>Pair(d,v=>v)).ToArray(),
                returns=graph.Integer.Returns.Select(r=>"count="+r.Count+" allSlots="+string.Join(",",r.NativeItems.Take(4))).ToArray(),contexts=graph.Integer.Contexts.Length};
            File.WriteAllLines(Path.Combine(output,"live948-locals.txt"),graph.Integer.Contexts.SelectMany(c=>graph.Integer.Cells[c.Value.Cells].Select(x=>"context "+c.Key+" local integer "+x.Key+" = "+x.Value)
                .Concat(graph.Integer.Pointers[c.Value.Pointers].NativeEntries.Select((x,n)=>"context "+c.Key+" local pointer "+n+" = "+x.Present+"/"+x.Global+"/"+x.Index))));
            Check(vm.NativeSaveCapturePending945&&Owners().Payload!=null,"the packet stays available after 945's own stage");
        }
    }
}
