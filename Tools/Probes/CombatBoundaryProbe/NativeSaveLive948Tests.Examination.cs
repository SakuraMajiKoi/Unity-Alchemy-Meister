using System.Diagnostics;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Section=NativeSaveSections947.Section;

internal static partial class NativeSaveLive948Tests
{
    private sealed partial class Examination
    {
        private readonly Sys4CanonicalSession session;private readonly Sys4Vm vm;private readonly Sys4NativeSaveSlot710 original;private readonly byte[] payload;
        private readonly string output;private readonly Watch watch;private readonly Sys4NativeGameAdmission711 admission;
        private readonly List<string> checks=new(),failures=new();private readonly Dictionary<string,object?> report=new();
        internal Examination(Sys4CanonicalSession s,Sys4NativeLoadPreparation733 preparation,Sys4NativeSaveSlot710 slot,string folder,Watch w)
        {
            session=s;vm=s.Core.Vm;original=slot;payload=slot.Container.Payload.ToArray();output=folder;watch=w;w.Poll();
            admission=Sys4NativeGameAdmission711.FromIndex(preparation.CopyIndex788());
        }
        internal void Check(bool ok,string what){checks.Add((ok?"PASS ":"FAIL ")+what);if(!ok)failures.Add(what);}
        private static ushort[] Time()=>(ushort[])SyntheticTime.Clone();
        internal void Execute()
        {
            Check(vm.NativeSaveCapturePending945,"the authored save command is held before its effect");
            var before=State();
            var codec=Stopwatch.StartNew();report["ambiguousNativeCharacters"]=Sys4NativeSaveText948.Prepare();report["codecPreparationMilliseconds"]=codec.Elapsed.TotalMilliseconds;
            var costs=new List<double>();Sys4NativeSaveCapture948 capture=null!;
            for(int n=0;n<9;n++){var w=Stopwatch.StartNew();capture=session.InspectNativeSave948(null);costs.Add(w.Elapsed.TotalMilliseconds);}
            report["captureMilliseconds"]=costs;Unchanged(before,"capture");
            Check(capture.UnprovedFields().SequenceEqual(new[]{Field.HeaderLocalTime,Field.HeaderPlaySeconds,Field.History}),"without a host source only the three host and trailer fields are unproved");
            Compare(capture);
            Refusals();Unchanged(before,"refusal tests");
            Mutations();Unchanged(before,"mutation tests");
            Draws();Unchanged(before,"random tests");
            Check(Hash(Sys4NativeSaveEncoder947.EncodePayload(Owners().Payload!))==Hash(produced),"the packet is byte-equal after all tests");
            StageOrder();HeaderTimes();
            var timed=session.InspectNativeSave948(Time);uint seconds=Sys4NativeSaveHeader947.FromDocument(original.Container).PlaySeconds;
            report["header"]=new{identityEqual=timed.GameIdentity.SequenceEqual(timed.Payload!.Admission!.GameIdentity.Span),originalPlaySeconds=seconds,producedPlaySeconds=timed.PlaySeconds,routeSeconds=timed.PlaySeconds-seconds};
            Check(timed.LocalTime.SequenceEqual(SyntheticTime)&&timed.PlaySeconds>=seconds&&timed.PlaySeconds-seconds<120,"header times come from the host source and the live save clock");
            Check(Sys4NativeSaveHeader947.FromDocument(original.Container).GameIdentity.SequenceEqual(new Sys4NativeSaveHeader947(0,timed.GameIdentity,SyntheticTime,0).GameIdentity),"admitted game identity equals the original header");
            Produce();
            report["initial"]=watch.Initial;report["watch"]=watch.Log;report["watchedInstructions"]=watch.Instructions;report["opcode71"]=watch.Opcode71.Select(x=>x.Key+" x"+x.Value).ToArray();
        }
        private void Unchanged(Dictionary<string,string> before,string action)
        {var after=State();foreach(var pair in before)Check(after[pair.Key]==pair.Value,action+" leaves unchanged: "+pair.Key);}
        private Dictionary<string,string> State()
        {
            using var bytes=new MemoryStream();using(var writer=new BinaryWriter(bytes,System.Text.Encoding.UTF8,true))vm.WriteValueOwnerCheckpoint(writer,NativeSaveCapture945Tests.Limits);
            var registry=session.Core.Registry;var words=new uint[185];using var rows=new MemoryStream();using var w=new BinaryWriter(rows);
            for(int n=0;n<registry.Count;n++){int id=registry.IdAt(n);registry.RequireExisting(id).CopyWordsTo(words);w.Write(id);foreach(uint x in words)w.Write(x);}
            for(int n=0;n<185;n++)w.Write(session.Core.ViewState.RecordWord(n*4));w.Write(session.Core.ViewState.First428);w.Write(session.Core.ViewState.Count42C);
            var se=vm.AudioState.NativeSavedSeManager729!;var clock=vm.CaptureNativeDataClock773();
            return new()
            {
                ["integer, float, string, pointer, return and frame owners"]=Hash(bytes.ToArray()),["graphics records and configured view"]=Hash(rows.ToArray()),
                ["random stream, phase and count"]=vm.RandomState+"/"+vm.RandomPhase+"/"+vm.RandomModuloCount,
                ["music and sound identities"]=vm.AudioState.NativeBgm!.DesiredTrack+"/"+vm.AudioState.BgmSoundId+"/"+string.Join(",",Enumerable.Range(0,13).Select(se.ReadIdentity)),
                ["frame, clock and context"]=vm.FrameCount+"/"+vm.TimerState.VirtualTimeMilliseconds+"/"+vm.NativeInputSlot+"/"+clock,
                ["held save stage"]=vm.NativeSaveCapturePending945+"/"+vm.QuarantinedSaveCopies945
            };
        }
        private void Compare(Sys4NativeSaveCapture948 capture)
        {
            if(capture.Payload==null){Check(false,"payload fields proved: "+string.Join(" | ",capture.UnprovedFields().Select(f=>f+": "+capture.Refusal(f))));return;}
            byte[] mine=produced=Sys4NativeSaveEncoder947.EncodePayload(capture.Payload);var differences=NativeSaveSections947.Compare(payload,mine);
            report["originalPayloadSha256"]=Hash(payload);report["producedPayloadSha256"]=Hash(mine);report["payloadBytes"]=mine.Length;
            report["sections"]=Enum.GetValues<Section>().ToDictionary(s=>s.ToString(),s=>differences.Count(d=>d.Section==s));
            report["differences"]=differences.Take(4000).Select(d=>$"{d.Section}.{d.Field}[{d.Index}] original={d.Left} produced={d.Right}").ToArray();
            var saved=Sys4NativeSavePacket947.FromSlot(original);
            //A difference is explained only by its recorded writer. New ones fail.
            var allowed=new HashSet<Section>{Section.SoundEffects,Section.SecondaryResources,Section.Integers,Section.StringWords,Section.Strings,Section.StringSlack,Section.AllocationTail};
            Check(differences.All(d=>allowed.Contains(d.Section)),"no section outside the explained set differs: "+NativeSaveSections947.Summary(differences));
            var shared=differences.Where(d=>d.Section==Section.Integers&&d.Index>=9309&&vm.TryReadNativeSharedInteger762((uint)d.Index,out int v)&&unchecked((uint)v)==d.Right).Select(d=>d.Index).ToArray();
            report["integersEqualToSharedSaveData"]=shared;
            long[] Indices(Section section)=>differences.Where(d=>d.Section==section).Select(d=>d.Index).Distinct().OrderBy(x=>x).ToArray();
            //17624:B6 stops all ten channels during the load;17736 and SAVE restart only some.
            Check(Indices(Section.SoundEffects).SequenceEqual(new long[]{3,4,5}),"only sound identities 3-5 differ (authored stop 17624:B6)");
            //40FAA0@410C54/410C61 reloads only rows with flag1 and an ID;71@EFC then copies the live bank.
            Check(Indices(Section.SecondaryResources).All(n=>!saved.SecondaryResources[(int)n].Reload),"every differing descriptor row is one the native loader does not reload");
            //SAVE listing17529:1A3/1AA;17485:55@74;3000000h:1A3@36C..3A8 and17724:1A3@190..1CC from shared data.
            Check(Indices(Section.Integers).SequenceEqual(new long[]{215,216,425,426,635,636,846,1055,1056,1265,1266,1268,9309,9310,9311,9312,9313,9314,12400,12817,12818,12819,12820,12821,12822}),"only the 25 integers with a traced writer differ");
            Check(shared.SequenceEqual(new long[]{9309,9310,9311,9312,9313,9314,12817,12818,12819,12820,12821,12822}),"twelve of them hold the shared save data value");
            Check(Indices(Section.Strings).SequenceEqual(new long[]{210,211}),"only the listing strings 210 and 211 differ");
            Check(!differences.Any(d=>d.Section is Section.Records or Section.RecordHeader),"no graphics record differs");
            report["frames"]=new{original=saved.Frames.ToArray().Select(Text).ToArray(),produced=capture.Payload.Frames.ToArray().Select(Text).ToArray()};
            var cells=differences.Where(d=>d.Section==Section.Integers).Select(d=>(int)d.Index).ToArray();
            report["integerHistory"]=cells.Take(400).Select(c=>c+": original="+saved.Integers[c]+" "+string.Join(" ",watch.Marks.Select(m=>"["+m.Label+"]="+m.Values[c]))+" held="+capture.Payload.Integers[c]).ToArray();
            report["integersChangedAtMark"]=watch.Marks.Select(m=>{int count=0;for(int n=0;n<saved.Integers.Length;n++)if(m.Values[n]!=saved.Integers[n])count++;return m.Label+": "+count;}).ToArray();
            var secondary=saved.SecondaryResources.ToArray();var live=new uint[5000];session.Core.Registry.Surfaces.CopyDescriptorWords(live,new bool[5000]);
            report["secondaryRows"]=differences.Where(d=>d.Section==Section.SecondaryResources).Select(d=>(int)d.Index).Distinct().Select(n=>n+$": original=({secondary[n].Id},{secondary[n].Parameter:X},{secondary[n].Flag},{secondary[n].OpaqueWord3},{secondary[n].OpaqueWord4}) live=("+string.Join(",",Enumerable.Range(0,5).Select(k=>live[n*5+k].ToString("X")))+")").ToArray();
            int liveRows=0;for(int n=0;n<1000;n++)if(secondary[n].Id!=unchecked((int)live[n*5])||secondary[n].Parameter!=live[n*5+1]||secondary[n].Flag!=unchecked((int)live[n*5+2])||secondary[n].OpaqueWord4!=live[n*5+4])liveRows++;
            report["liveDescriptorRowsDifferentFromOriginalBackup"]=liveRows;
            report["registryCopiedWord2D4"]=session.Core.Registry.CopiedRecord.Word(0x2D4);report["viewWord2D4"]=session.Core.ViewState.RecordWord(0x2D4);
            int different=0;for(int n=0;n<185;n++)if(session.Core.Registry.CopiedRecord.Word(n*4)!=session.Core.ViewState.RecordWord(n*4))different++;
            report["registryCopiedVersusViewWords"]=different;
            static string Text(Sys4NativeSavePacket947.Frame f)=>$"parent={f.Parent} script={f.ScriptId} returns=[{string.Join(",",f.ReturnIndices.ToArray())}] block={f.BlockIndex} code={f.CodeIndex} marker={f.StoppedAtUnmatchedReturn}";
        }
        internal void Finish(string name)
        {
            report["status"]=failures.Count==0?"PASS948_"+name:"FAIL948_"+name;report["checks"]=checks.Count;report["failures"]=failures;
            File.WriteAllText(Path.Combine(output,"live948.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
            File.WriteAllLines(Path.Combine(output,"live948-checks.txt"),checks);
            Console.WriteLine(report["status"]+" checks="+checks.Count+" failures="+failures.Count);
            if(failures.Count!=0)throw new InvalidDataException("Live948:\n"+string.Join("\n",failures));
        }
    }
}
