using Kamidori.Scripting;
using Kamidori.Vfs;
using System.Text.Json;

internal static class NativeSharedText768Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;var facts=new List<object>();
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("SharedText768: "+why);}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){checks++;return;}throw new InvalidDataException("SharedText768 missing refusal: "+why);}
        var header=new byte[60];"SYS4433"u8.CopyTo(header);header[0x20]=0x1c; // Existing synthetic header profile712.
        var panel=new Sys4Script(Sys4Header.Parse(header),new[]{new Sys4Instruction(60,0x75,"synthetic size",new[]{new Sys4Argument(0,24)}),new Sys4Instruction(72,0x78,"synthetic effect",new[]{new Sys4Argument(0,1)})},84);
        var closure=new Dictionary<int,Sys4ResolvedScript>{{Sys4CanonicalDirectText.PanelScript,new(Sys4CanonicalDirectText.PanelScript,"synthetic768",panel)}};
        Sys4CanonicalDirectText Plan(IReadOnlyCollection<string>? text)=>Sys4CanonicalDirectText.Plan(closure,new(),new(),out _,text);
        var noInput=Plan(null);Check(noInput.SharedStringInputs768==0&&noInput.Strings.Count==0,"ordinary empty initial shared map leaves vocabulary unchanged");
        var privateUse="left"+Sys4CanonicalDirectText.IntegerSlot+"right";
        var literal=Plan(new[]{privateUse,"synthetic768",privateUse,""});
        Check(literal.SharedStringInputs768==4&&literal.SharedStringAdded768==3,"immutable inputs deduplicate only in prepared vocabulary");
        Check(literal.Strings.Contains(privateUse)&&!literal.NumericTemplates.Contains(privateUse),"actual CP932 private-use character is literal, not an internal numeric-template marker");
        var marker=Sys4TextEncoding.ShiftJis.GetBytes(Sys4CanonicalDirectText.IntegerSlot.ToString());Check(marker.Length==2,"private-use synthetic fixture is a canonical two-byte character");
        Check(literal.Characters.Contains(((uint)marker[0]<<8)|marker[1]),"literal private-use glyph belongs to prepared alphabet");
        Refuse(()=>Plan(new string[]{null!}),"null preparation value refused");
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var identity=Sys4NativeGameAdmission711.FromIndex(vfs.Resolve("SYS4INI.BIN").ReadAllBytes()).GameIdentity;
        foreach(var corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(var name in new[]{"SAVE.DAT","SAVE.BAK"})
        {
            var data=File.ReadAllBytes(Path.Combine(root,corpus,"SAVE",name));
            var raw=Sys4NativeSharedVariables710.Read(Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(data,Budget),identity.Span));
            var packet=Sys4NativeSharedStartup767.Prepare(data,null,identity.Span,Budget,Budget,Budget);var vm=new Sys4Vm();vm.BindNativeSharedStartup767(packet);
            var captured=vm.CaptureNativeSharedText768(Budget);var plan=Plan(captured);var values=new HashSet<string>(captured,StringComparer.Ordinal);
            Check(captured.Length==raw.Strings.Count&&plan.SharedStringInputs768==raw.Strings.Count&&plan.Strings.SetEquals(values),"all authentic canonical shared values reach one existing planner without state mutation");
            foreach(var pair in raw.Strings)
            {
                Check(vm.TryReadNativeSharedString762(pair.Key,out var text)&&plan.Strings.Contains(text)&&Sys4TextEncoding.ShiftJis.GetBytes(text).AsSpan().SequenceEqual(pair.Value.Span),"every authentic native shared string byte sequence retained in planned vocabulary");
            }
            Refuse(()=>vm.CaptureNativeSharedText768(0),"logical byte budget refuses before allocation/publication");
            Refuse(()=>vm.CaptureNativeSharedText768(-1),"negative preparation budget");
            Exception? foreign=null;var thread=new Thread(()=>{try{vm.CaptureNativeSharedText768(Budget);}catch(Exception e){foreign=e;}});thread.Start();thread.Join();Check(foreign is InvalidOperationException,"foreign owner thread refused");
            if(captured.Length>0)captured[0]="synthetic changed array";
            Check(vm.CaptureNativeSharedText768(Budget).All(values.Contains),"preparation array cannot alter canonical maps");
            Check(vm.NativeSharedIntegerCount762==raw.Integers.Count&&vm.NativeSharedStringCount762==raw.Strings.Count,"planning leaves canonical maps complete");
            facts.Add(new{corpus,name,inputs=plan.SharedStringInputs768,added=plan.SharedStringAdded768,characters=plan.Characters.Count});
        }
        Check(new Sys4Vm().CaptureNativeSharedText768(0).Length==0,"empty canonical owner requires no invented strings");
        File.WriteAllText(Path.Combine(output,"sharedText768.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,facts,scope="All four authentic canonical shared string sets reach existing pure text plan with exact raw-byte comparison;private-use marker,copy/thread/budget checks. No native glyph/device/frame/pointer execution/resumed-gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS sharedText768 {checks}checks; four authentic input vocabularies, literal private-use marker; no content output.");
    }
}
