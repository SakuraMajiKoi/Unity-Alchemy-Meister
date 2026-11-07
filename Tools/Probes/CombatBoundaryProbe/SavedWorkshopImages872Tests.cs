using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class SavedWorkshopImages872Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("SavedWorkshopImages872: "+why);}
        const int Budget=64*1024*1024;
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        byte[] dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE32.DAT"));
        byte[] ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var prep=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);var vm=prep.Candidate;uint random=vm.RandomState;
        var index=Sys4IndexReader.Read(vfs.Resolve("SYS4INI.BIN").ReadAllBytes());var scripts=new Dictionary<int,Sys4ResolvedScript>();var pins=new List<object>();
        var inputs=new List<(int Id,string Name,string Reference)>();
        foreach(var name in new[]{"DRAWSTUDIO.BIN","DRAWBUILD.BIN","ITINIT.BIN"})
        {
            int id=index.Entries.Select((e,n)=>(e,n)).Single(x=>x.e.Name==name).n;
            string reference=name=="ITINIT.BIN"?"ENG_Patched/patch/ITINIT.bin":name=="DRAWBUILD.BIN"?"ENG_Patched/DRAWBUILD.BIN":"ALF_ORIGINAL/DATA1/"+name;
            inputs.Add((id,name,reference));
        }
        // Packed initializer IDs are pinned by Readable Docs file index;
        // include only actually mounted namespaces, as the canonical closure does.
        foreach(var item in new[]{(Namespace:1,Id:0x01000216,Name:"$1$ITINIT.BIN"),(Namespace:2,Id:0x020000FA,Name:"$2$ITINIT.BIN"),(Namespace:3,Id:0x03000234,Name:"$3$ITINIT.BIN")})
            if(((IReadOnlyVfsAppendMounts)vfs).MountedAppendNamespaces.Contains(item.Namespace))
                inputs.Add((item.Id,item.Name,"ENG_Patched/"+item.Name.Replace(".BIN",".bin")));
        foreach(var item in inputs)
        {
            int id=item.Id;string name=item.Name;
            var source=prep.PrepareContinuationSource820(id);scripts.Add(id,source);
            byte[] bytes=vfs.ResolveNumeric(id).ReadAllBytes();
            string relative=item.Reference;
            var reference=File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",relative));
            Check(bytes.AsSpan().SequenceEqual(reference),"effective/Readable source identity "+name+" actual="+Convert.ToHexString(SHA256.HashData(bytes))+" reference="+Convert.ToHexString(SHA256.HashData(reference)));
            pins.Add(new{name,id,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()});
        }
        var resources=Sys4CanonicalWorkshopSavedImages872.Plan(vm,scripts);
        Check(resources.Contains(16378),"actual871missing furniture resource derived from saved placement and literal table");
        Check(resources.Contains(0x03000374),"actual saved furniture759 retains mountedAppend3source identity");
        Check(resources.SequenceEqual(resources.Distinct().OrderBy(x=>x)),"stable unique source-derived variants");
        var missing=scripts.Where(p=>p.Value.LogicalId!="ITINIT.BIN").ToDictionary(p=>p.Key,p=>p.Value);bool refused=false;
        try{Sys4CanonicalWorkshopSavedImages872.Plan(vm,missing);}catch(NotSupportedException){refused=true;}Check(refused,"absent literal data refuses before asset resolve");
        Check(vm.FrameCount==0&&vm.NativeInitializationInstructions718==0&&vm.RandomState==random,"plan executes no instructions/frame/RNG");
        File.WriteAllText(Path.Combine(output,"saved-workshop-images872.json"),JsonSerializer.Serialize(new{status="PASS_METADATA_SOURCE_PLAN",checks,resources,sources=pins,scope="Pure saved placement/source-literal planning and missing-writer refusal. No image decode,device,pixels,native execution,ordinary gameplay,adoption or full furniture/placement semantics."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS872 saved Workshop image dataflow/refusal:{checks} checks;resources={resources.Length}");
    }
}
