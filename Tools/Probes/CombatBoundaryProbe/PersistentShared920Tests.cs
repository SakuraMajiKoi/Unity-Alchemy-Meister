using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PersistentShared920Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Shared920: "+why);}
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
        byte[] index=vfs.ReadAllBytes("SYS4INI.BIN"),identity=Sys4NativeGameAdmission711.FromIndex(index).GameIdentity.ToArray();
        // Numeric menu predicate only. No Room/gallery entry, protected source,
        // literal text lookup, image header/decode/render or voice operation.
        byte[] cg=vfs.ReadAllBytes("CGMODE.BIN");var cgScript=Sys4ScriptParser.Parse(cg);Sys4DevelopmentGalleryClothing704.Validate(cgScript);checks++;
        var facts=new List<object>();
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string filename in new[]{"SAVE.DAT","SAVE.BAK"})
        {
            string path=Path.Combine(root,corpus,"SAVE",filename);byte[] bytes=File.ReadAllBytes(path);
            var document=Sys4NativeSaveContainer710.Read(bytes,Budget);var saved=Sys4NativeShared710.Read(document,identity);
            var variables=Sys4NativeSharedVariables710.Read(saved);var catalog=Sys4NativeCatalogProgress710.Read(saved);
            var obtained=variables.Integers.Where(p=>p.Key>=Sys4DevelopmentGalleryClothing704.Obtained&&p.Key<Sys4DevelopmentGalleryClothing704.Obtained+2000).OrderBy(p=>p.Key).ToArray();
            Check(obtained.Length>0,"genuine shared input contains source-proved acquired-item metadata family");
            var packet=Sys4NativeSharedStartup767.Prepare(bytes,null,identity,Budget,Budget,Budget);var vm=new Sys4Vm();vm.BindNativeSharedStartup767(packet);
            foreach(var p in obtained)Check(vm.TryReadNativeSharedInteger762(p.Key,out int actual)&&actual==p.Value,"named acquired-item shared DWORD exact");
            var selected=obtained.FirstOrDefault(p=>p.Value!=0);Check(selected.Key>=Sys4DevelopmentGalleryClothing704.Obtained,"representative shared nonzero acquired flag exists");
            int opposite=selected.Value==0?1:0;vm.SetGlobalInteger(selected.Key,opposite);
            Check(vm.TryReadNativeSharedInteger762(selected.Key,out int shared)&&shared==selected.Value,"different numbered value does not overwrite shared owner");
            var script=new Sys4Script(cgScript.Header,new[]{
                new Sys4Instruction(60,0x1A3,"opaque acquired-flag current-data consumer",new[]{new Sys4Argument(3,selected.Key)}),
                new Sys4Instruction(72,2,"synthetic numeric return",Array.Empty<Sys4Argument>())},76);
            vm.StartRootScript(script,"metadata-only shared acquisition920");var trace=vm.StepFrame();
            Check(trace.StopReason==Sys4VmStopReason.Completed&&vm.TryGetGlobalInteger(selected.Key,out int restored)&&restored==selected.Value,"actual native1A3 consumer selects shared value over different numbered value");
            Check(vm.TryReadNativeSharedInteger762(selected.Key,out shared)&&shared==selected.Value,"shared value survives its numbered consumer");
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"original unchanged");
            facts.Add(new{corpus,filename,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),integerEntries=variables.Integers.Count,stringEntries=variables.Strings.Count,
                acquiredItemKeys=obtained.Length,nonzeroAcquiredItems=obtained.Count(p=>p.Value!=0),sampleKey=selected.Key,sampleValue=selected.Value,numberedBefore=opposite,
                catalogUpdates=catalog.Updates.Length,catalogFlagHistogram=catalog.Updates.GroupBy(u=>u.Flags).OrderBy(g=>g.Key).Select(g=>new{flags=g.Key,count=g.Count()}),catalogApplicationVerified=false});
        }
        File.WriteAllText(Path.Combine(output,"shared-metadata920.json"),JsonSerializer.Serialize(new{status="PASS_FOUR_SHARED_INPUTS_AND_ACQUIRED_KEY_COMPONENT",checks,cgMenuSha256=Convert.ToHexString(SHA256.HashData(cg)).ToLowerInvariant(),facts,
            knownSemanticKey="G7F21F+item[0..1999]: ADDITEM obtained current-data store619; CGMODE3480/349C restore for clothing eligibility704. This is acquired-item metadata, not all CG/scene/ending/NG+ records.",
            fourInputs="Two corpora times primarySAVE.DAT/backupSAVE.BAK. Two projected current-data maps (integer/string) plus distinct catalog/selectors/extended/tail blocks;not four semantic owners.",
            nativeCatalogOwner="710 ordered nonzero resource-flag updates decoded;baseline identity/application and flag meanings remainM10/M15. No native marker semantics guessed.",
            runtimeOwner="Actual canonical Sys4Vm current-data maps and native1A3 consumer, component only;919separately proves all entries survive original32 reconstruction.",
            valuesAndEligibilityEffectsVerified=false,newSaveWritten=false,processRestartRoundtrip=false,
            scope="Metadata/component proof. No actual gallery/scene eligibility, ending/NG+ selection, repeatedload/newgame/processrestart lifetime, catalog application, writer or Unity/native acceptance. No protected text/CG/voices accessed or exported."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS920 four shared inputs/acquired-key separation and native consumer:{checks}checks;semantic/lifetime/writer/restart gates stay open");
    }
}
