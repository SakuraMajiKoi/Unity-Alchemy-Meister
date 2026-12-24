using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class RestoreCorpus904Tests
{
    private sealed record SavedResource(int Slot,int Id,uint PackedKey);
    private sealed record Row(string Fixture,string DatSha256,string IniSha256,int? SavedMode,int? SavedDays,
        string Source,string SourceSha256,int PrimaryReloads,int SecondaryReloads,bool ProfileFormAdmitted,string? FirstRefusal,
        uint RootSourceId,int Cutoff,int SourceCount,int? RootResumeByte,uint? RootOpcode,uint? RootOperandType,uint? RootOperand,
        int? SavedResumeByte,uint? SavedResumeOpcode,string? ResumeInspectionFailure,SavedResource[] Reloads,string? Sources946);
    internal static void Run(string root,string output)
    {
        var rows=new List<Row>();int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Corpus904: "+why);}
        // Reuse one actual immutable331-file parse/admission/core pass. The
        // optional observer below only reads existing profile checks;783's
        // execution/RNG/refusal/input-hash assertions still apply afterwards.
        string coreOutput=Path.Combine(output,"Core783");
        RestoreCorpus783Tests.Run(root,coreOutput,(prep,fixture,dat,ini,primary,secondary)=>{
            string? refusal=null;
            try{_ = Sys4CanonicalRestoreModes837.RequireSaved(prep);}
            catch(Exception e) when(e is InvalidDataException or InvalidOperationException or ArgumentException or NotSupportedException)
            {refusal=e.GetType().Name+": "+e.Message;}
            var source=prep.Sources[prep.Sources.Count-1];
            int? rootResume=prep.Candidate.NativeSavedResumeByte717(0),savedResume=prep.Candidate.NativeSavedResumeByte717(prep.Cutoff);
            uint? rootOpcode=null,rootType=null,rootOperand=null,savedOpcode=null;string? inspection=null;
            try
            {
                var rootSource=prep.Sources.Single(s=>s.Id==prep.RootScriptId);
                var script=prep.ReadPinnedSource788(rootSource.LogicalId);
                if(rootResume.HasValue&&script.TryGetInstruction(rootResume.Value,out var call))
                {rootOpcode=call.Opcode;if(call.ArgumentCount==1){rootType=call.Argument(0).Type;rootOperand=call.Argument(0).RawValue;}}
                var child=prep.ReadPinnedSource788(source.LogicalId);
                if(savedResume.HasValue&&child.TryGetInstruction(savedResume.Value,out var first))savedOpcode=first.Opcode;
            }
            catch(Exception e) when(e is InvalidDataException or InvalidOperationException or ArgumentException or NotSupportedException)
            {inspection=e.GetType().Name+": "+e.Message;}
            var reloads=new List<SavedResource>();
            for(int n=0;n<prep.SavedResources764.SecondaryRecords.Length;n++)
            {
                var row=prep.SavedResources764.SecondaryRecords[n];
                if(row.Reload)reloads.Add(new SavedResource(n,row.Id,row.Parameter));
            }
            string? sources946=null;
            try{_ = Sys4CanonicalLoadAdmission946.CheckSources(prep);}
            catch(NotSupportedException e){sources946=e.GetType().Name+": "+e.Message;}
            rows.Add(new(fixture,dat,ini,prep.SavedMode834,prep.SavedDays834,source.LogicalId,source.Sha256,primary,secondary,refusal==null,refusal,
                prep.RootScriptId,prep.Cutoff,prep.Sources.Count,rootResume,rootOpcode,rootType,rootOperand,savedResume,savedOpcode,inspection,reloads.ToArray(),sources946));
        });
        File.WriteAllText(Path.Combine(output,"profile-cases904.json"),JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));
        using var core=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(coreOutput,"restore-corpus783.json")));
        int total=core.RootElement.GetProperty("total").GetInt32(),joined=core.RootElement.GetProperty("joined").GetInt32();
        Check(rows.Count==joined&&rows.Select(x=>x.Fixture).Distinct(StringComparer.Ordinal).Count()==rows.Count,"every admitted core case classified once without aborting later cases");
        Check(rows.All(x=>!x.ProfileFormAdmitted||x.SavedMode.HasValue),"admitted mode knownness;unknown cases remain explicit refusals");
        foreach(string manifest in new[]{"Tools/Artifacts/Save875/adopted-user-profiles-A.json","Tools/Artifacts/Save901/adopted-user-profiles-A.json"})
        {
            using var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,manifest)));
            var pins=doc.RootElement.GetProperty("pins").EnumerateArray().ToArray();
            var ini=pins.First(x=>x.GetProperty("path").GetString()!.EndsWith("InputsA/SYS4REG.INI",StringComparison.Ordinal)).GetProperty("sha256").GetString();
            foreach(var pin in pins.Where(x=>x.GetProperty("path").GetString()!.EndsWith(".DAT",StringComparison.OrdinalIgnoreCase)&&
                x.GetProperty("path").GetString()!.Contains("InputsA/SAVE/SAVE",StringComparison.Ordinal)&&
                !x.GetProperty("path").GetString()!.EndsWith("SAVE/SAVE.DAT",StringComparison.Ordinal)))
            {
                string dat=pin.GetProperty("sha256").GetString()!;
                Check(rows.Any(x=>x.DatSha256==dat&&x.IniSha256==ini&&x.ProfileFormAdmitted),"each previously offered selected DATA/INI pair remains form-admitted");
            }
        }

        // 946 property decision for all files, including the registered ones the
        // core pass refuses. Counts are written before they are compared.
        var counting=new LoadAdmission946Tests.CountingVfs(LoadAdmission946Tests.Vfs(root,output));
        var decisions=new List<LoadAdmission946Tests.Decision>();var iniBytes=new Dictionary<string,byte[]>();
        foreach(var entry in core.RootElement.GetProperty("cases").EnumerateArray())
        {
            string fixture=entry.GetProperty("Fixture").GetString()!,path=Path.Combine(root,fixture),iniPath=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(path)!)!,"SYS4REG.INI");
            byte[] dat=File.ReadAllBytes(path);
            if(!iniBytes.TryGetValue(iniPath,out var ini))iniBytes.Add(iniPath,ini=File.ReadAllBytes(iniPath));
            Check(LoadAdmission946Tests.Hash(dat)==entry.GetProperty("DatSha256").GetString()&&LoadAdmission946Tests.Hash(ini)==entry.GetProperty("IniSha256").GetString(),"946 decides the same bytes as the core pass");
            var decision=LoadAdmission946Tests.Decide(counting,fixture,dat,ini);
            var row=rows.SingleOrDefault(x=>x.Fixture==fixture);
            if(decision.Result=="admitted"&&(row==null||row.Sources946!=null||row.SavedMode!=decision.Mode||row.SavedDays!=decision.Day))
                decision=decision with{Result="source-refused",Refusal=row?.Sources946??"prepared mode/day differs"};
            Check(decision.Mode==1?counting.TablesOnly965:decision.RegistryOnly,"946 decision resolved only registry metadata: "+fixture);
            decisions.Add(decision);
            Check(LoadAdmission946Tests.Hash(File.ReadAllBytes(path))==entry.GetProperty("DatSha256").GetString(),"946 input DAT unchanged");
        }
        foreach(var (path,ini) in iniBytes)Check(File.ReadAllBytes(path).AsSpan().SequenceEqual(ini),"946 input INI unchanged");
        int Count946(string result,bool inputsA)=>decisions.Count(d=>d.Result==result&&(!inputsA||d.Fixture.StartsWith("Ported Game",StringComparison.Ordinal)));
        object Summary946(bool inputsA)=>new{total=decisions.Count(d=>!inputsA||d.Fixture.StartsWith("Ported Game",StringComparison.Ordinal)),admitted=Count946("admitted",inputsA),story=Count946("story",inputsA),savedImages=Count946("saved-images",inputsA),registered=Count946("registered",inputsA),
            other=decisions.Count(d=>d.Result is not ("admitted" or "story" or "saved-images" or "registered")&&(!inputsA||d.Fixture.StartsWith("Ported Game",StringComparison.Ordinal)))};
        File.WriteAllText(Path.Combine(output,"admission946-corpus.json"),JsonSerializer.Serialize(new{inputsA=Summary946(true),all=Summary946(false),decisions,
            scope="Property admission decision and pinned effective sources only; no callback, frame, Unity or gameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        string Line946(bool inputsA)=>$"admitted{Count946("admitted",inputsA)}/story{Count946("story",inputsA)}/images{Count946("saved-images",inputsA)}/registered{Count946("registered",inputsA)}";
        Console.WriteLine("ADMISSION946 inputsA:"+Line946(true)+" all:"+Line946(false)+" total"+decisions.Count);
        Check(Line946(true)=="admitted150/story27/images1/registered1"&&Line946(false)=="admitted274/story53/images2/registered2"&&decisions.Count==331,"946 corpus decision counts");
        var families=rows.GroupBy(x=>new{x.SavedMode,x.Source,x.SourceSha256,x.PrimaryReloads,x.SecondaryReloads})
            .Select(g=>new{g.Key,count=g.Count(),admitted=g.Count(x=>x.ProfileFormAdmitted),firstRefusal=g.FirstOrDefault(x=>!x.ProfileFormAdmitted)?.FirstRefusal,
                representative=g.OrderBy(x=>x.Fixture,StringComparer.Ordinal).First().Fixture}).ToArray();
        var report=new{status="PASS_BATCHED_CORE_AND_METADATA_PROFILE_AUDIT",checks,total,coreJoined=joined,
            protectedSourceRefusals=total-joined,profileFormAdmitted=rows.Count(x=>x.ProfileFormAdmitted),profileFormRefused=rows.Count(x=>!x.ProfileFormAdmitted),
            unknownSavedModes=rows.Count(x=>!x.SavedMode.HasValue),unknownSavedDays=rows.Count(x=>!x.SavedDays.HasValue),
            distinctDatHashes=rows.Select(x=>x.DatSha256).Distinct().Count(),families,
            scope="Immutable331 fixture files,not331 unique gameplay states. Single old783core pass plus read-only current mode/source/profile checks. No callback/frame/voice/pixel/audio execution,physical input,session replacement or resumed-gameplay acceptance. A form-admitted case may still need resources/owners/preparation;first refused profiles remain visible and other cases continue. Registered/SC5300 safety admission unchanged."};
        File.WriteAllText(Path.Combine(output,"profile-audit904.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS904 metadata profile audit:total{total}/core{joined}/form{rows.Count(x=>x.ProfileFormAdmitted)}/refused{rows.Count(x=>!x.ProfileFormAdmitted)}/protected{total-joined};no gameplay acceptance");
    }
}
