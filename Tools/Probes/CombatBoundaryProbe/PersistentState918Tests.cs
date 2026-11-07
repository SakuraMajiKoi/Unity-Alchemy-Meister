using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class PersistentState918Tests
{
    private delegate bool Query(int id,out int value);
    internal static void Inspect(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,byte[] original,string output,bool roster921=false,bool assignment924=false)
    {
        int checks=0;var differences=new List<object>();var domains=new List<object>();
        var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(original,64*1024*1024));
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,story897:preparation.SavedMode834==1,observedFirst855:r=>
            File.WriteAllText(Path.Combine(output,"first-costs918.json"),JsonSerializer.Serialize(new{r.CompleteFrameCount,r.MaximumFrameMilliseconds,r.Milliseconds,frames=r.CompleteFrames.Select(s=>new{s.Poll,s.Milliseconds,s.Presents,s.AutomaticDraw,source=s.Trace.ActiveScriptName,s.Trace.StopOpcode,s.Trace.StopByteOffset,s.Trace.StopLabel}),scope="Private reconstruction completepasses first64plusallslow;notnormalUnity/native/2sacceptance."})));
        var vm=client.Session.Core.Vm;
        void Bank(string name,uint address,int count,Query query)
        {
            int persisted=0,unknown=0,nonzero=0;long sum=0;var values=new List<int>();var examples=new List<object>();
            for(int id=0;id<count;id++)
            {
                if(address+(uint)id>=(uint)slot.BankCounts[0]){unknown++;continue;} //No fabricated tail value.
                int expected=slot.Integer(address+(uint)id);bool known=query(id,out int actual);checks++;persisted++;values.Add(expected);
                if(expected!=0){nonzero++;sum+=expected;if(examples.Count<12)examples.Add(new{id,value=expected});}
                if(!known||actual!=expected)differences.Add(new{domain=name,id,expected,known,actual});
            }
            byte[] bytes=new byte[values.Count*4];for(int n=0;n<values.Count;n++)System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(n*4),values[n]);
            domains.Add(new{name,address,persisted,unpersisted=unknown,nonzero,sum,sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),examples});
        }
        //Reuse actual GameSession gameplay readers and their existing source
        //mappings619/620/621. No second inventory/recipe/equipment owner.
        Bank("inventory quantities",0x7EA4F,2000,client.Game.TryReadCanonicalItemQuantity);
        Bank("recipe flags",0x8115F,2000,client.Game.TryReadCanonicalRecipeFlag);
        Bank("item assignment counts",0x318D48,2000,client.Game.TryReadCanonicalItemAssignmentCount);
        //621/622 FELLOW equipment uses roster rows1..99, three slots each.
        //This checks stored IDs, not derived stats or recruitment eligibility.
        Bank("roster equipment IDs",0x63905+3,99*3,(int id,out int value)=>vm.TryGetGlobalInteger(0x63905u+3u+(uint)id,out value));
        Bank("currency balance619",0x7EA39,1,(int id,out int value)=>vm.TryGetGlobalInteger(0x7EA39u,out value));
        if(roster921)PersistentRoster921Tests.Compare(vm,slot,output);
        if(assignment924)PersistentAssignments924Tests.Compare(vm,client.Game,slot,output);
        var receipt=new Sys4CanonicalRestoreOutcome834(client);receipt.RequireReady();
        client.Dispose();checks++;
        bool retired=client.Lifetime.Complete&&client.Sound.Retired729&&!client.Game.HasCanonicalSession&&vm.NativeRestoreFaulted817;
        File.WriteAllText(Path.Combine(output,"persistent-state918.json"),JsonSerializer.Serialize(new{status=differences.Count==0&&retired?"PASS_SELECTED_ORIGINAL_VALUES":"FAIL_SELECTED_ORIGINAL_VALUES",checks,mode=preparation.SavedMode834,day=preparation.SavedDays834,domains,differences,retired,
            nativeMapping="Reused619/620/621/622 named bank contracts;persistedcells only.",runtimeOwner="Actual reconstructed singlecanonicalGameSession/VM.",originalRestored=true,valuesVerified=differences.Count==0,gameplayEffectsVerified=false,newSaveWritten=false,processRestartRoundtrip=false,
            scope="Genuineoriginaldata/realprivatefirstframe/syntheticconstructorcaller with genuine sharedmaps;named quantities/recipes/assignments/equipmentIDs/balance only. No rosterlevelsXPstatsabilities/debt/development/missions/storyflag or observableaction/write/restart/native/user acceptance inferred."},new JsonSerializerOptions{WriteIndented=true}));
        if(differences.Count!=0||!retired)throw new InvalidDataException("Persistent918 original values differ or ownership didnotretire;fullnumeric differences retained.");
        Console.WriteLine($"PASS918 selectedoriginal namedvalues:{checks}checks;effects/writing/restart unverified");
    }
    internal static void Run(string root,string output,bool roster921=false)
    {
        string[] fixtures={"Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE00.DAT","Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT"};
        var results=new List<object>();
        foreach(string fixture in fixtures)
        {
            string dir=Path.Combine(output,"case"+results.Count);Directory.CreateDirectory(dir);
            try{RestoreSession788Tests.Run(root,dir,true,true,owned832:true,fixture907:fixture,stateAudit918:true,rosterAudit921:roster921);results.Add(new{fixture,status="PASS"});}
            catch(Sys4CanonicalRestoreClient832.IncompleteRetirement){throw;}
            catch(AggregateException){throw;}
            catch(Exception e){File.WriteAllText(Path.Combine(dir,"failure918.txt"),e.ToString());results.Add(new{fixture,status="FAIL"});}
        }
        bool failed=results.Count!=2||Directory.GetFiles(output,"failure918.txt",SearchOption.AllDirectories).Length!=0;
        var changedDomains=new List<string>();
        if(!failed)
        {
            using var first=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"case0","persistent-state918.json")));
            using var second=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(output,"case1","persistent-state918.json")));
            var before=first.RootElement.GetProperty("domains").EnumerateArray().ToDictionary(d=>d.GetProperty("name").GetString()!);
            foreach(var after in second.RootElement.GetProperty("domains").EnumerateArray())
            {
                string name=after.GetProperty("name").GetString()!;var old=before[name];
                if(old.GetProperty("persisted").GetInt32()>0&&after.GetProperty("persisted").GetInt32()>0&&old.GetProperty("sha256").GetString()!=after.GetProperty("sha256").GetString())changedDomains.Add(name);
            }
        }
        File.WriteAllText(Path.Combine(output,"pair918.json"),JsonSerializer.Serialize(new{results,changedDomains,meaningfullyDifferent=changedDomains.Count>0,scope="Paired original00/32 realcanonicalowner values;meaningful progress requires differing persisted named domains, not different filenames. No observableeffect, writer or restart acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        if(failed)throw new InvalidOperationException("Persistent918 pairedoriginal value audit retained a failure.");
        if(changedDomains.Count==0)throw new InvalidDataException("Persistent918 representatives did not demonstrate different persisted named gameplay values.");
    }
}
