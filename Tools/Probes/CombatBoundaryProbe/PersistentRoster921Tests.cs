using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PersistentRoster921Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Roster921source: "+why);}
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(raw).Guard(raw);var pins=new List<object>();
        Sys4Script Read(string logical,string readable)
        {
            byte[] a=vfs.ReadAllBytes(logical),b=File.ReadAllBytes(Path.Combine(root,readable));Check(a.AsSpan().SequenceEqual(b),"effective bytes match pinned Readable source "+logical);
            pins.Add(new{logical,readable,sha256=Convert.ToHexString(SHA256.HashData(a)).ToLowerInvariant()});return Sys4ScriptParser.Parse(a);
        }
        var org=Read("ORGANIZE.BIN","Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/ORGANIZE.BIN");
        var fellow=Read("FELLOW.BIN","Doc/Readable_BIN_Files/ENG_Patched/patch/FELLOW.BIN");
        void Match(Sys4Script script,int offset,uint opcode,params (uint Type,uint Raw)[] args)
        {Check(script.TryGetInstruction(offset,out var i)&&i.Opcode==opcode&&i.ArgumentCount==args.Length&&args.Select((a,n)=>i.Argument(n).Type==a.Type&&i.Argument(n).RawValue==a.Raw).All(x=>x),"authored numeric map "+offset.ToString("X"));}
        Match(org,0x25F8,0x5C,(9,0x429),(9,0x40D),(0,100));
        Match(org,0x2630,0x61,(12,2),(3,0x63BC1),(9,0x40D));
        Match(org,0x264C,0x56,(9,0x429),(12,2),(0,11));
        Match(org,0x2668,0x5E,(9,0x42B),(9,0x429),(0,1));
        Match(org,0x26A0,0x61,(12,3),(3,0x6383D),(9,0x40D));
        Match(org,0x26D0,0x61,(12,3),(3,0x2B6A94),(3,0x2A9B8B));
        Match(org,0x2724,0x55,(3,0x2D2845),(12,3));
        Match(org,0x2744,0x55,(3,0x2D2845),(3,0x2A9B8B));
        Match(org,0x4A84,0x61,(12,3),(3,0x6432D),(3,0x2D2845));
        Match(fellow,0x4838,0x12C,(12,2),(3,0x63A31),(3,0x2D2843),(0,4),(9,0x3FF));
        File.WriteAllText(Path.Combine(output,"roster-source921.json"),JsonSerializer.Serialize(new{status="PASS_EXISTING_ROSTER_LEVEL_SELECTED_SKILL_MAPS",checks,pins,
            scope="Reuses existing621/654/684 authored maps. Numeric source/Readable identity only;no new native collection or roster/growth/stat/ability gameplay acceptance. No XP address or adjacent-table meaning inferred."},new JsonSerializerOptions{WriteIndented=true}));
        PersistentState918Tests.Run(root,output,roster921:true);
    }
    internal static void Compare(Sys4Vm vm,Sys4NativeSaveSlot710 saved,string output)
    {
        int checks=0,verifiedLevels=0,unverifiedLevels=0;var differences=new List<object>();var fields=new List<object>();var levels=new List<object>();
        void Bank(string domain,uint start,int count)
        {
            int persisted=0,nonzero=0;var values=new List<int>();
            for(int n=0;n<count;n++)
            {
                uint address=start+(uint)n;if(address>=(uint)saved.BankCounts[0])continue;
                int before=saved.Integer(address);bool known=vm.TryGetGlobalInteger(address,out int actual);checks++;persisted++;values.Add(before);if(before!=0)nonzero++;
                if(!known||before!=actual)differences.Add(new{domain,address,expected=before,known,actual});
            }
            byte[] bytes=new byte[values.Count*4];for(int n=0;n<values.Count;n++)System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(n*4),values[n]);
            fields.Add(new{domain,start,count,persisted,nonzero,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()});
        }
        Bank("roster status masks",0x63BC1+1,99);
        Bank("roster definitions",0x6383D+1,99);
        Bank("clothing IDs (numeric bank only)",0x642C9+1,99);
        Bank("selected ability IDs (four roster slots)",0x63A31+4,99*4);
        for(uint row=1;row<100;row++)
        {
            int status=saved.Integer(0x63BC1+row);if((status&11)<=1)continue;
            int definition=saved.Integer(0x6383D+row);
            bool remapKnown=vm.TryGetGlobalInteger(unchecked(0x2B6A94u+(uint)definition),out int remap);
            if(!remapKnown){unverifiedLevels++;levels.Add(new{row,status,definition,status921="UNVERIFIED_REMAP_KNOWNNESS"});continue;}
            int canonical=remap!=0?remap:definition;uint address=unchecked(0x6432Du+(uint)canonical);
            if(canonical<0||address>=(uint)saved.BankCounts[0]){unverifiedLevels++;levels.Add(new{row,status,definition,canonical,status921="UNVERIFIED_LEVEL_STORAGE"});continue;}
            int expected=saved.Integer(address);bool known=vm.TryGetGlobalInteger(address,out int actual);checks++;
            if(!known||actual!=expected)differences.Add(new{domain="canonical roster level",row,definition,canonical,address,expected,known,actual});
            if(known&&actual==expected)verifiedLevels++;
            levels.Add(new{row,status,definition,remap,canonical,address,expected,known,actual,arenaReady=(status&3)==3});
        }
        File.WriteAllText(Path.Combine(output,"roster-values921.json"),JsonSerializer.Serialize(new{status=differences.Count==0?"PASS_SELECTED_ORIGINAL_ROSTER_VALUES":"FAIL_SELECTED_ORIGINAL_ROSTER_VALUES",checks,fields,levels,verifiedLevels,unverifiedLevels,levelValuesFullyVerified=verifiedLevels>0&&unverifiedLevels==0,differences,
            nativeStorage="Numbered bank offsets/source maps621/654/684,with effectiveORGANIZE/FELLOW/Readable equality. Definition-remap bank is actual canonical initialization;not assumed identical to roster row.",
            canonicalRuntimeOwner="The same genuine restored single VM/GameSession after firstframe;no separate roster/equipment/ability owner or state writes.",
            originalRestored=true,valuesVerified=differences.Count==0,gameplayEffectsVerified=false,newSaveWritten=false,processRestartRoundtrip=false,
            scope="Persisted roster status/definition/clothing bank/selected four abilityIDs and source-remapped levels only. DoesNOT prove general recruitment, XP, statistics, full learned/permanent abilities, actual UI/equipment/stat effects, writing/restart/native/fullgameplay acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(differences.Count!=0)throw new InvalidDataException("Roster921 selected original state mismatch;fullnumeric differences retained.");
        Console.WriteLine($"PASS921 selected original roster/level/selected-skill values:{checks}checks;effects/XP/statistics/writing/restart remainunverified");
    }
}
