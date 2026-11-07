using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Bounded existing-menu/shared-key inventory. No scene source, literal lookup,
// image/audio operation, VM execution, setting mutation or persistence writer.
internal static class PersistentTitleMetadata925Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);
        var index=vfs.ReadAllBytes("SYS4INI.BIN");var identity=Sys4NativeGameAdmission711.FromIndex(index).GameIdentity.ToArray();
        var shared=new List<(string Corpus,string Filename,string Hash,Sys4NativeSharedVariables710 Values)>();
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        foreach(string filename in new[]{"SAVE.DAT","SAVE.BAK"})
        {
            byte[] bytes=File.ReadAllBytes(Path.Combine(root,corpus,"SAVE",filename));
            var values=Sys4NativeSharedVariables710.Read(Sys4NativeShared710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget),identity));
            shared.Add((corpus,filename,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),values));
        }
        var sources=new List<object>();int direct=0,indirect=0;
        foreach(string name in new[]{"TITLE.BIN","GAMESTART.BIN"})
        {
            byte[] bytes=vfs.ReadAllBytes(name);string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            var paths=new[]{Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch",name),Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched",name),Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1",name)};
            var matches=paths.Where(File.Exists).Where(p=>File.ReadAllBytes(p).AsSpan().SequenceEqual(bytes)).Select(p=>Path.GetRelativePath(root,p)).ToArray();
            if(matches.Length==0)throw new InvalidDataException("925 menu effective/Readable identity mismatch: "+name);
            var script=Sys4ScriptParser.Parse(bytes);var instructions=script.Instructions.ToArray();var sites=new List<object>();
            for(int n=0;n<instructions.Length;n++)
            {
                var at=instructions[n];if(at.Opcode!=0x1A3)continue;
                bool known=at.ArgumentCount==1&&at.Argument(0).Type==3;uint key=known?at.Argument(0).RawValue:0;
                if(known)direct++;else indirect++;
                var witnesses=known?shared.Select(s=>new{corpus=s.Corpus,file=s.Filename,present=s.Values.Integers.ContainsKey(key),value=s.Values.Integers.TryGetValue(key,out int value)?(int?)value:null}).ToArray():null;
                var window=instructions.Skip(Math.Max(0,n-4)).Take(Math.Min(instructions.Length,n+13)-Math.Max(0,n-4))
                    .Select(i=>new{offset=i.ByteOffset,opcode=i.Opcode,args=i.Arguments.Select(a=>new{tag=a.Type,raw=a.Type==2?0:a.RawValue})}).ToArray();
                sites.Add(new{offset=at.ByteOffset,directGlobalKey=known?(uint?)key:null,opaqueOperand=!known,witnesses,window});
            }
            sources.Add(new{name,sha256=hash,readableMatches=matches,instructions=instructions.Length,sites});
        }
        File.WriteAllText(Path.Combine(output,"title-shared-metadata925.json"),JsonSerializer.Serialize(new{status="PASS_BOUNDED_EXISTING_MENU_SHARED_KEY_INVENTORY",direct,indirect,sources,
            sharedInputs=shared.Select(s=>new{s.Corpus,s.Filename,s.Hash,integers=s.Values.Integers.Count,strings=s.Values.Strings.Count}),
            scope="Two unprotected menu sources only; exact effective/Readable identity and four existing shared integer maps. Numeric 1A3 sites/control-flow windows and present/value metadata;no string lookup,scene/CG/voice,gameplay entry or native collection. Key roles, ending/NG+ semantics and eligibility remain unverified until source/control-flow review. No VM execution,newgame/repeatedload/writer/restart acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS925 two menu sources/four shared inputs:direct1A3={direct},indirect={indirect};semantic review remains separate");
    }
}
