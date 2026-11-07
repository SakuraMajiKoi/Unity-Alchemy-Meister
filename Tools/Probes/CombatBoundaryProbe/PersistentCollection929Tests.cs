using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Metadata only: do not resolve an entry, project strings, enter a scene,
// compose any layer or synchronize audio. Native table application is separate.
internal static class PersistentCollection929Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;const uint SeenBase=0xF35A3;const uint SeenLimit=10000;
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Collection929: "+why);}
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
        var identity=Sys4NativeGameAdmission711.FromIndex(vfs.ReadAllBytes("SYS4INI.BIN")).GameIdentity.ToArray();
        var vm=new Sys4Vm();var sources=new List<object>();
        byte[] menu=vfs.ReadAllBytes("HMODE.BIN");
        Check(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/HMODE.BIN")).AsSpan().SequenceEqual(menu),"effective HMODE matches recorded numeric contract source");
        var header=Sys4ScriptParser.Parse(menu).Header;
        sources.Add(new{role="HMODE.BIN",sha256=Hash(menu),literalAssignments=0});
        // Reuse704's literal-only structural initializer projection, including
        // admitted append namespaces. No wrapper or selected resource is read.
        var prefixes=new List<string>{""};
        if(raw is IReadOnlyVfsAppendMounts mounts)prefixes.AddRange(mounts.MountedAppendNamespaces.Select(n=>"$"+n+"$"));
        foreach(string prefix in prefixes)
        foreach(string name in new[]{"CGINIT.BIN","EUINIT.BIN","SPINIT.BIN"})
        {
            if(!vfs.TryResolve(prefix+name,out var source))continue;
            byte[] bytes=source.ReadAllBytes();var script=Sys4ScriptParser.Parse(bytes);int writes=0;
            foreach(var i in script.Instructions.Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0))
            {vm.SetGlobalInteger(i.Argument(0).RawValue,unchecked((int)i.Argument(1).RawValue));writes++;}
            sources.Add(new{role=prefix+name,sha256=Hash(bytes),literalAssignments=writes});
        }
        var gallery=GalleryCgCatalog.Read(vm,_=>false);var replay=ReplaySceneCatalog.Read(vm,_=>false);
        Check(gallery.Entries.Count>0&&replay.PopulatedEntries.Count>0,"existing structural catalogs populated without resource queries");
        var facts=new List<object>();
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string filename in new[]{"SAVE.DAT","SAVE.BAK"})
        {
            string path=Path.Combine(root,corpus,"SAVE",filename);byte[] bytes=File.ReadAllBytes(path);
            var saved=Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget),identity);
            var variables=Sys4NativeSharedVariables710.Read(saved);var catalog=Sys4NativeCatalogProgress710.Read(saved);
            var ordered=new Dictionary<uint,uint>();foreach(var u in catalog.Updates)ordered[u.ResourceId]=u.Flags;
            //416170 tests only low16 against (low24(index)*6F99-4F50).
            //This is a comparison of decoded storage with that numeric formula,
            //not a claim that unreviewed404A50 installs Flags unchanged.
            bool Marker(uint id,uint value)=>unchecked((ushort)value)==unchecked((ushort)((id&0x00ffffffu)*0x6f99u-0x4f50u));
            object Join(IEnumerable<int> ids)
            {
                var distinct=ids.Select(i=>unchecked((uint)i)).Distinct().ToArray();
                return new{resources=distinct.Length,stored=distinct.Count(ordered.ContainsKey),
                    matchingMarker=distinct.Count(id=>ordered.TryGetValue(id,out uint value)&&Marker(id,value)),
                    nonmatchingMarker=distinct.Count(id=>ordered.TryGetValue(id,out uint value)&&!Marker(id,value)),
                    absent=distinct.Count(id=>!ordered.ContainsKey(id))};
            }
            var seen=variables.Integers.Where(p=>p.Key>=SeenBase&&p.Key<SeenBase+SeenLimit).OrderBy(p=>p.Key).ToArray();
            Check(seen.Length>0,"shared scene-has-run range present");
            var native=new Sys4Vm();native.BindNativeSharedStartup767(Sys4NativeSharedStartup767.Prepare(bytes,null,identity,Budget,Budget,Budget));
            foreach(var p in seen)Check(native.TryReadNativeSharedInteger762(p.Key,out int value)&&value==p.Value,"all stored scene metadata survives canonical shared binding");
            //Actual existing1A3 consumer, for representative zero/nonzero keys.
            var consumers=new List<object>();
            foreach(var sample in seen.GroupBy(p=>p.Value!=0).Select(g=>g.First()))
            {
                native.SetGlobalInteger(sample.Key,sample.Value==0?1:0);
                var script=new Sys4Script(header,new[]{new Sys4Instruction(60,0x1A3,"shared numeric metadata",new[]{new Sys4Argument(3,sample.Key)}),new Sys4Instruction(72,2,"return",Array.Empty<Sys4Argument>())},76);
                native.StartRootScript(script,"metadata-only scene record929");var trace=native.StepFrame();
                Check(trace.StopReason==Sys4VmStopReason.Completed&&native.TryGetGlobalInteger(sample.Key,out int value)&&value==sample.Value,"native1A3 restores selected global scene record");
                consumers.Add(new{key=sample.Key,value=sample.Value});
            }
            Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(bytes),"shared input unchanged");
            facts.Add(new{corpus,filename,sha256=Hash(bytes),updates=catalog.Updates.Length,
                markerMatches=catalog.Updates.Count(u=>Marker(u.ResourceId,u.Flags)),markerMismatches=catalog.Updates.Count(u=>!Marker(u.ResourceId,u.Flags)),
                gallery=Join(gallery.Entries.Select(e=>e.ResourceId)),replay=Join(replay.PopulatedEntries.Select(e=>e.SceneId)),
                seenKeys=seen.Length,nonzeroSeenKeys=seen.Count(p=>p.Value!=0),seenValueCounts=seen.GroupBy(p=>p.Value).Select(g=>new{value=g.Key,count=g.Count()}),consumers});
        }
        File.WriteAllText(Path.Combine(output,"collection-metadata929.json"),JsonSerializer.Serialize(new{status="PASS_BOUNDED_COLLECTION_STORAGE_AND_SCENE_RECORD_CONSUMER",checks,sources,
            galleryCells=gallery.Entries.Count,replayCells=replay.PopulatedEntries.Count,facts,
            scope="Four existing shared inputs, ordered decoded catalog DWORDs compared to416170 marker formula, structural initializer IDs only, all shared scene-has-run keys and representative actual1A3 consumers. No entry source resolution, protected content, rendering, audio, gameplay continuation, native catalog application, full eligibility, writing or restart proof."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS929 metadata-only four shared inputs;checks={checks};catalog application/eligibility/writer/restart remain unverified");
    }
}
