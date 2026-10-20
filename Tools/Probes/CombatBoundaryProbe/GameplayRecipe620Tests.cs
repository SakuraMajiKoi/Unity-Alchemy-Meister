using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class GameplayRecipe620Tests
{
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs {get;} public Sys4Vm Vm {get;}
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input)=>throw new InvalidOperationException("No recipe fixture input");
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new InvalidOperationException("No recipe fixture rendering");
        public void Dispose() { }
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GameplayRecipe620: "+name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var recipeBytes=vfs.ReadAllBytes("CHECKRECIPE.BIN");var itemBytes=vfs.ReadAllBytes("ADDITEM.BIN");
        Check(Hash(recipeBytes)=="7294d488fbb04dec9b0fabb5eae164e137ddb0773a1fc391530594831b432bb8","effective CHECKRECIPE source");
        Check(Hash(itemBytes)=="0a8ccc36d95022db0e6e7ba77de4381c6342fcd8a0bd362915755800995dca38","effective ADDITEM source");
        Check(Hash(recipeBytes)==Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/CHECKRECIPE.BIN"))),"Readable/effective recipe equality");
        var recipe=Sys4ScriptParser.Parse(recipeBytes);var item=Sys4ScriptParser.Parse(itemBytes);
        Check(recipe.Instructions.Count==91&&item.Instructions.Count==74,"whole unchanged authored routines");
        var staticPins=new List<object>();
        foreach(var pair in new[]{("STUDIO.BIN","4a26757e7c952dce82f650f4f9b45c32adad1096951a280968482b22fc63cf12"),
            ("STUDIO3.BIN","a47748ba8209b62e4480d569a6b79ea93547360dc22dcac89815c03328e6504b"),
            ("ALCHEMY.BIN","8faca12f9d2fb3d8698bd95e55ab57db33cd52c08cd695a9e77a76efed634809"),
            ("ALINIT.BIN","9b272b77f0d2b9c08af2a37ff00a968728e23fab8ce9c3a64ac636992eea99f2")})
        {
            var source=vfs.ReadAllBytes(pair.Item1);var sha=Hash(source);Check(sha==pair.Item2,"effective candidate route/initializer identity: "+pair.Item1);
            if(pair.Item1=="ALINIT.BIN")Check(Sys4ScriptParser.Parse(source).Instructions.Any(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(0).RawValue==0x39E9F4&&i.Argument(1).Type==0&&i.Argument(1).RawValue==8005),"authored recipe3 slot2 requirement8005");
            staticPins.Add(new{name=pair.Item1,sha256=sha,executed=false});
        }
        var cases=new List<object>();
        // This oracle uses explicit synthetic tables. No startup/recipe labels or
        // native eligibility beyond the pinned authored comparisons are inferred.
        void Trial(string name,bool grant=true,int scans=1,uint? gate=null,int initial=0,bool special=false,int specialValue=0,bool prior=false,int priorValue=0,bool absentOutput=false,int recipeId=10,int budget=100000,int encodedFlag=9625,int flagSlot=0,int seededFlag=0)
        {
            var id=(uint)recipeId;var vm=new Sys4Vm();
            for(uint i=0;i<2000;i++){vm.SetGlobalInteger(0x8115F+i,0);vm.SetGlobalInteger(0x38C8D9+i,0);vm.SetGlobalInteger(0xF686B+i,0);}
            var thresholds=new[]{0x399BC9u,0x39A399u,0x39BB09u,0x39C2D9u,0x39CAA9u,0x39D279u,0x39DA49u,0x39E219u};
            foreach(var bank in thresholds)vm.SetGlobalInteger(bank+id,gate==bank?2:0);
            foreach(var scalar in new[]{0x7EA49u,0x7EA4Au,0x7EA4Bu,0x7EA4Cu,0x7EA4Du,0x7EA4Eu,0x13F873u,0x13F876u})vm.SetGlobalInteger(scalar,0);
            vm.SetGlobalInteger(0x38C8D9+id,absentOutput?0:624);vm.SetGlobalInteger(0x8115F+id,initial);
            vm.SetGlobalInteger(0x39AB69+id,special?73:0);vm.SetGlobalInteger(0x8098F+73,2);vm.SetGlobalInteger(0x31AC89+73*11+2,specialValue);
            vm.SetGlobalInteger(0x39B339+id,prior?31:0);vm.SetGlobalInteger(0x8115F+31,priorValue);
            // Encoded flag address is one-based, matching CHECKRECIPE sub-1.
            for(uint i=0;i<3;i++)vm.SetGlobalInteger(0x39E9E9+id*3+i,i==flagSlot?encodedFlag:0);
            // A dependent starts unavailable even if the earlier recipe unlocks
            // this pass: CHECKRECIPE snapshots its complete incoming flag bank.
            const uint dependent=1998;
            vm.SetGlobalInteger(0x38C8D9+dependent,624);vm.SetGlobalInteger(0x39B339+dependent,(int)id);
            foreach(var bank in thresholds)vm.SetGlobalInteger(bank+dependent,0);
            vm.SetGlobalInteger(0x39AB69+dependent,0);for(uint i=0;i<3;i++)vm.SetGlobalInteger(0x39E9E9+dependent*3+i,0);
            foreach(var pair in new Dictionary<uint,int>{{0x2D2846,624},{0x2D2847,1},{0x7EA4F+624,0},{0x304CF8+624,0},
                {0x2DD428+624,1},{0x7F21F+624,0},{0x7F9EF+624,0},{0x50D+9000+624,0},{0xF35A2,0},{0x7EA39,493}})vm.SetGlobalInteger(pair.Key,pair.Value);
            if(encodedFlag!=0)vm.SetGlobalInteger(0x50Du+(uint)(encodedFlag-1),seededFlag);
            var instructions=new List<Sys4Instruction>();var offset=60;
            void Call(int resource){instructions.Add(new Sys4Instruction(offset,3,"owned fixture call",new[]{new Sys4Argument(0,(uint)resource)}));offset+=12;}
            if(grant)Call(93);for(var i=0;i<scans;i++)Call(17468);
            instructions.Add(new Sys4Instruction(offset,2,"owned fixture end",Array.Empty<Sys4Argument>()));
            var wrapper=new Sys4Script(recipe.Header,instructions,offset+4);var resolved=new List<int>();
            vm.ExternalScriptResolver=resource=>{resolved.Add(resource);return resource switch{93=>new Sys4ResolvedScript(93,"ADDITEM.BIN",item),17468=>new Sys4ResolvedScript(17468,"CHECKRECIPE.BIN",recipe),_=>throw new InvalidOperationException("Unexpected child")};};
            vm.StartRootScript(wrapper,"owned-gameplay620");var game=new GameSession(vfs,1);game.AttachCanonicalOwner(new Owner(vfs,vm));var observed=new List<int[]>();
            vm.ManagedInstruction+=(owner,instruction)=>
            {
                if(!ReferenceEquals(owner,wrapper))return;
                if(instruction.ByteOffset==60)return;
                vm.TryGetGlobalInteger(0x8115F+id,out var flag);vm.TryGetGlobalInteger(0x8115F+dependent,out var linked);observed.Add(new[]{flag,linked,vm.CurrentDataStoreCount});
                var rejected=false;try{game.TryReadCanonicalRecipeFlag(recipeId,out _);}catch(InvalidOperationException){rejected=true;}Check(rejected,"reentrant recipe read refused: "+name);
            };
            var trace=game.StepFrame(budget);var passes=1;
            while(trace.StopReason==Sys4VmStopReason.StepLimit&&passes<1000){var rejected=false;try{game.TryReadCanonicalRecipeFlag(recipeId,out _);}catch(InvalidOperationException){rejected=true;}Check(rejected,"recipe continuation cannot publish: "+name);trace=game.StepFrame(budget);passes++;}
            Check(trace.StopReason==Sys4VmStopReason.Completed,"full authored recipe scan completes: "+name+":"+trace.StopLabel);
            var flagAdmits=encodedFlag==0||seededFlag==1||grant&&encodedFlag==9625;
            var admitted=flagAdmits&&gate==null&&!absentOutput&&(!special||specialValue==0)&&(!prior||priorValue!=0);
            var expected=initial!=0?initial:admitted?1:0;
            var expectedDependent=(initial!=0||admitted&&scans>=2)?1:0;
            Check(game.TryReadCanonicalRecipeFlag(recipeId,out var actual)&&actual==expected,"independent recipe gate result: "+name);
            Check(game.TryReadCanonicalRecipeFlag((int)dependent,out var linkedFlag)&&linkedFlag==expectedDependent,"snapshot prerequisite needs next scan: "+name);
            Check(game.TryReadCanonicalItemQuantity(624,out var quantity)&&quantity==(grant?1:0),"recipe discovery does not consume inventory: "+name);
            Check(vm.TryGetGlobalInteger(0x7EA39,out var balance)&&balance==493,"recipe discovery does not debit balance: "+name);
            var newly=(initial==0&&admitted?1:0)+expectedDependent;
            Check(vm.CurrentDataStoreCount==(grant?1:0)+newly,"discovery/current-data stores occur once: "+name);
            var expectedKeys=new List<uint>();if(grant)expectedKeys.Add(0x7F21F+624);if(initial==0&&admitted)expectedKeys.Add(0xF686B+id);if(expectedDependent!=0)expectedKeys.Add(0xF686B+dependent);
            var recordedData=vm.CapturePreferenceGlobalDataSnapshot().Integers;
            Check(recordedData.Keys.Order().SequenceEqual(expectedKeys.Order())&&recordedData.Values.All(value=>value==1),"exact discovery current-data address/value set: "+name);
            vm.TryGetGlobalInteger(0xF35A2,out var marker);Check(marker==(newly>0?1:0),"new recipe marker only on transition: "+name);
            vm.TryGetGlobalInteger(0xF686B+id,out var recorded);Check(recorded==(initial==0&&admitted?1:0),"recipe record bank transition: "+name);
            Check(resolved.Count(x=>x==93)==(grant?1:0)&&resolved.Count(x=>x==17468)==scans,"ordered real child resolution: "+name);
            if(initial==0&&admitted&&scans>=2){var first=observed[grant?1:0];Check(first[0]==1&&first[1]==0,"first scan does not transitively discover dependent: "+name);}
            var stores=vm.CurrentDataStoreCount;game.StepFrame();Check(vm.CurrentDataStoreCount==stores,"completed poll does not rediscover: "+name);
            var saveRejected=false;try{game.ValidateNativeSavePolicy();}catch(InvalidOperationException){saveRejected=true;}Check(saveRejected,"saving stays disabled: "+name);
            cases.Add(new{name,grant,scans,gate,initial,special,specialValue,prior,priorValue,absentOutput,recipeId,budget,encodedFlag,flagSlot,seededFlag,passes,expected,actual,expectedDependent,linkedFlag,quantity,marker,stores,observed});game.EndCanonicalSession();
        }
        Trial("missing-item-progression-flag",grant:false);
        Trial("item-grant-discovers-recipe");
        Trial("dependent-next-scan",scans:2,budget:1000);
        Trial("third-scan-no-duplicate",scans:3);
        foreach(var gate in new[]{0x399BC9u,0x39A399u,0x39BB09u,0x39C2D9u,0x39CAA9u,0x39D279u,0x39DA49u,0x39E219u})Trial("threshold-"+gate.ToString("X"),gate:gate);
        Trial("special-table-zero-passes",special:true);Trial("special-table-nonzero-blocks",special:true,specialValue:1);
        Trial("missing-prior-recipe",prior:true);Trial("known-prior-recipe",prior:true,priorValue:1);Trial("nonbinary-prior-preserved",prior:true,priorValue:2);
        Trial("absent-output",absentOutput:true);Trial("known-raw-state-preserved",initial:2,scans:2);Trial("last-recipe-index",recipeId:1999);
        Trial("zero-flag-requirement-skipped",grant:false,encodedFlag:0);
        Trial("authored-recipe3-slot2-event-flag-missing",grant:false,recipeId:3,encodedFlag:8005,flagSlot:2);
        Trial("authored-recipe3-slot2-event-flag-one",grant:false,recipeId:3,encodedFlag:8005,flagSlot:2,seededFlag:1);
        Trial("authored-recipe3-slot2-event-flag-two-blocks",grant:false,recipeId:3,encodedFlag:8005,flagSlot:2,seededFlag:2);
        var empty=new GameSession(vfs,1);Check(!empty.TryReadCanonicalRecipeFlag(3,out _),"inactive recipe view has no manufactured state");
        var uninitialized=new GameSession(vfs,1);uninitialized.AttachCanonicalOwner(new Owner(vfs,new Sys4Vm()));Check(!uninitialized.TryReadCanonicalRecipeFlag(3,out _),"active owner missing recipe cell remains unknown");uninitialized.EndCanonicalSession();
        foreach(var invalid in new[]{-1,2000}){var rejected=false;try{empty.TryReadCanonicalRecipeFlag(invalid,out _);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"authored recipe domain boundary");}
        File.WriteAllText(Path.Combine(output,"gameplay-recipe620.json"),JsonSerializer.Serialize(new{status="PASS",checks,recipeSha256=Hash(recipeBytes),itemSha256=Hash(itemBytes),staticPins,cases,
            scope="Whole authored ADDITEM and CHECKRECIPE same canonical VM with owned call wrapper and explicit synthetic tables. Shared item-flag wiring is synthetic, not a proven shipped recipe dependency. Actual ALINIT recipe3 slot2 encoded8005 requirement covered with synthetic remaining inputs/event state; initial-bank snapshot and once-only effects. Production raw recipe flag view; no duplicate state, full crafting, startup, Unity/native/performance or save acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} authored recipe/gameplay checks");
    }
}
