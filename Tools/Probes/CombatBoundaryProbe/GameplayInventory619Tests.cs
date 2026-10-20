using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class GameplayInventory619Tests
{
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs { get; } public Sys4Vm Vm { get; }
        internal bool FailStep;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input)=>throw new InvalidOperationException("No fixture input");
        public Sys4VmTrace StepFrame(int budget)=>FailStep?throw new InvalidOperationException("owned step failure"):Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new InvalidOperationException("No fixture rendering");
        public void Dispose() { }
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GameplayInventory619: "+name);}
        void Reject(Action action,string name){var rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var bytes=vfs.ReadAllBytes("ADDITEM.BIN");var sha=Hash(bytes);
        Check(sha=="0a8ccc36d95022db0e6e7ba77de4381c6342fcd8a0bd362915755800995dca38","effective ADDITEM exact audited identity");
        Check(Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/ADDITEM.BIN")))==sha,"Readable BIN matches effective source");
        var script=Sys4ScriptParser.Parse(bytes);Check(script.Instructions.Count==74,"entire authored routine, no sliced/replaced instructions");
        var reward=vfs.ReadAllBytes("REWARD.BIN");Check(Hash(reward)=="565ad9fafc3fc64c58262e1cbc81d8837939aade4c485a87729917dde4fc9008","reached reward caller identity");
        var start=vfs.ReadAllBytes("GAMESTART.BIN");
        Check(Hash(start)==Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/GAMESTART.bin"))),"effective item-domain caller matches Readable patch");
        var startScript=Sys4ScriptParser.Parse(start);
        var limit=startScript.Instructions.Single(i=>i.ByteOffset==0x2D10);
        var bank=startScript.Instructions.Single(i=>i.ByteOffset==0x2D9C);
        Check(limit.Opcode==0x5C&&limit.Argument(2).RawValue==2000&&bank.Opcode==0x61&&bank.Argument(1).RawValue==0x7EA4F,"authored vanilla item-domain and quantity bank");
        var rows=new List<object>();
        int Wrap(long n)=>unchecked((int)(uint)n);
        void Trial(string name,int id,int before,int delta,int rate=0,int balance=0,int category=0,bool links=false,int budget=100000)
        {
            var vm=new Sys4Vm();var item=(uint)id;
            var values=new Dictionary<uint,int>{{0x2D2846,id},{0x2D2847,delta},{0x7EA4F+item,before},
                {0x7EA39,balance},{0xFEC0C,731},{0x7F9EF+item,0},{0x7F21F+item,0},
                {0x30F108+item*3+1,rate},{0x304CF8+item,links?7:0},{0x2DD428+item,category},
                {0x50D+9000+item,0},{0xF6483+7,0},{0xF6483+11,0},{0xF6483+13,0},
                {0x7EA4F+item+1,271},{0x7EA4F+item-1,272}};
            for(uint i=0;i<5;i++)values[0x3A2838+7*5+i]=i==0||i==3?11:i==4?13:0;
            foreach(var pair in values)vm.SetGlobalInteger(pair.Key,pair.Value);
            vm.StartRootScript(script,"ADDITEM.BIN");var rng=vm.RandomState;
            var game=new GameSession(vfs,123);game.AttachCanonicalOwner(new Owner(vfs,vm));
            Check(ReferenceEquals(game.ActiveVm,vm)&&game.Prologue==null,"same canonical owner, no legacy transplant: "+name);
            Check(game.TryReadCanonicalItemQuantity(id,out var initial)&&initial==before,"initial live inventory: "+name);
            var visited=new HashSet<int>();
            vm.AfterInstruction+=instruction=>
            {
                visited.Add(instruction.Instruction.ByteOffset);
                Reject(()=>game.TryReadCanonicalItemQuantity(id,out _),"instruction callback cannot publish gameplay: "+name);
            };
            var trace=game.StepFrame(budget);var passes=1;
            while(trace.StopReason==Sys4VmStopReason.StepLimit&&passes<300)
            {
                Reject(()=>game.TryReadCanonicalItemQuantity(id,out _),"no partial transaction publication: "+name);
                trace=game.StepFrame(budget);passes++;
            }
            Check(trace.StopReason==Sys4VmStopReason.Completed,"authored transaction completes: "+name+":"+trace.StopLabel);
            Check(visited.Contains(0x794)&&visited.Contains(0x798),"authored atomic end and exit observed: "+name);
            Check(visited.Contains(0x94)==(id!=0),"zero-ID skips quantity mutation: "+name);
            var sum=Wrap((long)before+delta);var expected=id==0?before:Math.Clamp(sum,0,999);
            var converted=id!=0&&sum>999&&rate!=0;
            var credit=converted?Wrap((long)(sum-999)*rate):731;
            var expectedBalance=converted?Math.Clamp(Wrap((long)balance+credit),-9999999,9999999):balance;
            int Read(uint address){Check(vm.TryGetGlobalInteger(address,out var value),"cell remains present: "+name);return value;}
            Check(game.TryReadCanonicalItemQuantity(id,out var actual)&&actual==expected,"independent wrapped/clamped quantity: "+name);
            Check(Read(0x7EA39)==expectedBalance&&Read(0xFEC0C)==credit,"overflow conversion signed arithmetic: "+name);
            Check(Read(0x7F9EF+item)==(id==0?0:1)&&Read(0x7F21F+item)==(id==0?0:1),"two authored acquisition flags: "+name);
            Check(Read(0x50D+9000+item)==(id!=0&&category is 1 or 2?1:0),"class-conditioned progression flag: "+name);
            Check(Read(0xF6483+7)==(id!=0&&links?1:0)&&Read(0xF6483+11)==(id!=0&&links?1:0)&&Read(0xF6483+13)==(id!=0&&links?1:0),"related five-slot flag propagation: "+name);
            var recorded=vm.CapturePreferenceGlobalDataSnapshot().Integers;
            var expectedKeys=id==0?Array.Empty<uint>():links?new[]{0x7F21Fu+item,0xF6483u+7,0xF6483u+11,0xF6483u+13}:new[]{0x7F21Fu+item};
            Check(recorded.Keys.Order().SequenceEqual(expectedKeys.Order())&&recorded.Values.All(v=>v==1),"current-data keys distinct from quantity/progression cells: "+name);
            Check(vm.CurrentDataStoreCount==(id==0?0:links?5:1),"duplicate linked row store order retained: "+name);
            Check(Read(0x7EA4F+item+1)==271&&Read(0x7EA4F+item-1)==272&&vm.RandomState==rng&&vm.RandomModuloCount==0,"neighbor/RNG ownership: "+name);
            var stores=vm.CurrentDataStoreCount;
            for(var i=0;i<3;i++){trace=game.StepFrame();Check(trace.StopReason==Sys4VmStopReason.Completed&&game.TryReadCanonicalItemQuantity(id,out actual)&&actual==expected&&vm.CurrentDataStoreCount==stores,"completed polling does not grant again: "+name);}
            Reject(game.ValidateNativeSavePolicy,"canonical saving stays disabled: "+name);
            rows.Add(new{name,id,before,delta,rate,balance,category,links,budget,passes,expected,actual,expectedBalance,currentDataKeys=expectedKeys.Select(x=>$"0x{x:X}"),stores,visited=visited.Order().Select(x=>$"0x{x:X}")});
            game.EndCanonicalSession();Check(!game.TryReadCanonicalItemQuantity(id,out _),"detached session has no stale inventory: "+name);
        }
        Trial("zero-id-no-effect",0,19,4,rate:8,category:1,links:true,budget:1);
        Trial("reached-reward-argument-shape-synthetic-state",624,0,1,category:1,budget:1);
        Trial("quantity-last-uncapped",624,998,1,rate:17);
        Trial("overflow-zero-rate",624,999,1,balance:20,category:2);
        Trial("overflow-conversion",624,998,4,rate:30,balance:100,links:true,budget:1);
        Trial("negative-removal-clamp",624,1,-2,rate:17,category:3);
        Trial("zero-removal-still-flags",624,1,-1,category:2);
        Trial("signed-add-wrap-negative",624,int.MaxValue,1,rate:7);
        Trial("signed-add-wrap-positive",624,int.MinValue,-1,rate:0);
        Trial("currency-upper-clamp",624,999,2,rate:10,balance:9999995);
        Trial("currency-lower-clamp",624,999,2,rate:-10,balance:-9999995);
        Trial("currency-add-wrap",624,999,1,rate:1,balance:int.MaxValue);
        Trial("conversion-product-wrap",624,999,3,rate:int.MaxValue,balance:7);
        var empty=new GameSession(vfs,1);Check(!empty.TryReadCanonicalItemQuantity(624,out _),"inactive session has no manufactured inventory");
        foreach(var invalid in new[]{-1,2000}){var rejected=false;try{empty.TryReadCanonicalItemQuantity(invalid,out _);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"vanilla read boundary");}
        var missingVm=new Sys4Vm();var missing=new GameSession(vfs,1);var missingOwner=new Owner(vfs,missingVm);missing.AttachCanonicalOwner(missingOwner);
        Check(!missing.TryReadCanonicalItemQuantity(624,out _),"missing cell is unknown, not initialized zero");
        missingVm.RenderState.BeginAtomicUpdate();Reject(()=>missing.TryReadCanonicalItemQuantity(624,out _),"legacy atomic boundary blocks quantity view");missingVm.RenderState.EndAtomicUpdate();
        missingVm.NativeHostField635D8=1;Reject(()=>missing.TryReadCanonicalItemQuantity(624,out _),"native atomic boundary blocks quantity view");missingVm.NativeHostField635D8=0;
        missingOwner.FailStep=true;Reject(()=>missing.StepFrame(),"owned step exception retained");Reject(()=>missing.TryReadCanonicalItemQuantity(624,out _),"thrown step cannot expose stale state");missingOwner.FailStep=false;
        missingVm.StartRootScript(new Sys4Script(script.Header,new[]{new Sys4Instruction(60,0xFFFF,"owned unsupported fixture",Array.Empty<Sys4Argument>())},64),"owned-failure");
        missing.StepFrame();Reject(()=>missing.TryReadCanonicalItemQuantity(624,out _),"failed pass cannot expose state");missing.EndCanonicalSession();
        File.WriteAllText(Path.Combine(output,"gameplay-inventory619.json"),JsonSerializer.Serialize(new{status="PASS",checks,sourceSha256=sha,rewardSha256=Hash(reward),gameStartSha256=Hash(start),trials=rows,
            scope="Effective entire authored ADDITEM via same-VM canonical GameSession; production read API, wrapped quantity/conversion, raw acquisition/progression/linked flags and current-data keys. Explicit synthetic bank/table state, not startup or native/end-to-end acceptance. No rendering/input/save writes; saving remains disabled."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} authored inventory/GameSession checks");
    }
}
