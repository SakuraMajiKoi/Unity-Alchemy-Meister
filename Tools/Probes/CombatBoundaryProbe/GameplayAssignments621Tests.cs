using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class GameplayAssignments621Tests
{
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs {get;} public Sys4Vm Vm {get;}
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input)=>throw new InvalidOperationException("No assignment fixture input");
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new InvalidOperationException("No assignment fixture rendering");
        public void Dispose() { }
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GameplayAssignments621: "+name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var bytes=vfs.ReadAllBytes("SETEQUIP.BIN");var sha=Hash(bytes);
        Check(sha=="8d66738b3a86fa7c22864d833f65d3ff6a037119bb1df8a89ea6d94b4e06f51f","effective SETEQUIP exact identity");
        Check(Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SETEQUIP.BIN")))==sha,"Readable/effective assignment source");
        var script=Sys4ScriptParser.Parse(bytes);Check(script.Instructions.Count==49,"whole authored routine");
        var fellow=vfs.ReadAllBytes("FELLOW.BIN");Check(Hash(fellow)=="e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000","effective menu consumer identity");
        var fellowScript=Sys4ScriptParser.Parse(fellow);var caller=fellowScript.Instructions.Single(i=>i.ByteOffset==60+60*4);
        Check(caller.Opcode==3&&caller.Argument(0).RawValue==17508,"actual FELLOW source calls SETEQUIP at word60");
        var cases=new List<object>();
        void Trial(int mask,bool fanIn=false,int budget=100000,bool outsideReference=false)
        {
            var vm=new Sys4Vm();var assignments=new int[101,3];var statuses=new int[101];
            for(var row=0;row<=100;row++)
            {
                statuses[row]=row is 1 or 2 or 99?mask:0;
                for(var slot=0;slot<3;slot++)assignments[row,slot]=row switch{0 or 100=>624,1=>slot==1?625:624,2=>slot==0?624:0,99=>slot==0?625:slot==2?1999:0,_=>0};
                vm.SetGlobalInteger(0x63BC1u+(uint)row,statuses[row]);
                for(var slot=0;slot<3;slot++)vm.SetGlobalInteger(0x63905u+(uint)(row*3+slot),assignments[row,slot]);
            }
            // Outside scanned roster bounds, deliberately active and populated.
            vm.SetGlobalInteger(0x63BC1,11);vm.SetGlobalInteger(0x63BC1+100,11);
            var categories=new int[2000];var acquired=new int[2000];var links=new int[2000,4];
            for(var id=0;id<2000;id++)
            {
                categories[id]=fanIn?2:id is 700 or 701 or 703?2:id==702?1:0;
                acquired[id]=fanIn?1:id is 700 or 702?1:id==703?2:0;
                for(var slot=0;slot<4;slot++)links[id,slot]=fanIn?624:id is >=700 and <=703?slot==0||slot==2?624:slot==1?1999:0:0;
                if(outsideReference&&id==700)links[id,3]=2000;
                vm.SetGlobalInteger(0x2DD428u+(uint)id,categories[id]);vm.SetGlobalInteger(0x7F9EFu+(uint)id,acquired[id]);
                vm.SetGlobalInteger(0x318D48u+(uint)id,887);
                for(var slot=0;slot<4;slot++)vm.SetGlobalInteger(0xEFED0u+(uint)(id*4+slot),links[id,slot]);
            }
            vm.SetGlobalInteger(0x318D48-1,771);vm.SetGlobalInteger(0x318D48+2000,772);
            vm.SetGlobalInteger(0x7EA4F+624,7);vm.SetGlobalInteger(0x7EA4F+700,0);var random=vm.RandomState;
            vm.StartRootScript(script,"SETEQUIP.BIN");var game=new GameSession(vfs,1);game.AttachCanonicalOwner(new Owner(vfs,vm));
            var trace=game.StepFrame(budget);var passes=1;
            while(trace.StopReason==Sys4VmStopReason.StepLimit&&passes<1000){var refused=false;try{game.TryReadCanonicalItemAssignmentCount(624,out _);}catch(InvalidOperationException){refused=true;}Check(refused,"no partial assignment publication");trace=game.StepFrame(budget);passes++;}
            Check(trace.StopReason==Sys4VmStopReason.Completed,"complete SETEQUIP execution");
            var expected=new int[2000];
            for(var row=1;row<100;row++)if((statuses[row]&11)>1)for(var slot=0;slot<3;slot++){var id=assignments[row,slot];if(id!=0)expected[id]++;}
            var outsideAdds=0;
            for(var id=0;id<2000;id++)if(categories[id]==2&&acquired[id]==1)for(var slot=0;slot<4;slot++){var target=links[id,slot];if(target==2000)outsideAdds++;else if(target!=0)expected[target]++;}
            for(var id=0;id<2000;id++)Check(game.TryReadCanonicalItemAssignmentCount(id,out var actual)&&actual==expected[id],"full assignment bank independent equation");
            Check(game.TryReadCanonicalItemQuantity(624,out var available)&&available==7,"assigned count does not debit free stock");
            Check(game.TryReadCanonicalItemQuantity(700,out var linkedOwnerStock)&&linkedOwnerStock==0,"linked count uses acquisition flag, not free-stock positivity");
            Check(vm.TryGetGlobalInteger(0x318D48-1,out var lo)&&lo==771&&vm.TryGetGlobalInteger(0x318D48+2000,out var hi)&&hi==772+outsideAdds,"clear exact2000 range, source does not bound reference indices");
            Check(vm.CurrentDataStoreCount==0&&vm.RandomState==random&&vm.RandomModuloCount==0,"rebuild has no current-data or RNG mutation");
            vm.StartRootScript(script,"SETEQUIP.BIN");trace=game.StepFrame();var repeatPasses=1;
            while(trace.StopReason==Sys4VmStopReason.StepLimit&&repeatPasses<1000){trace=game.StepFrame();repeatPasses++;}
            Check(trace.StopReason==Sys4VmStopReason.Completed,$"rebuild repeat completes mask={mask} fanIn={fanIn} reason={trace.StopReason} label={trace.StopLabel}");
            for(var id=0;id<2000;id++)Check(game.TryReadCanonicalItemAssignmentCount(id,out var actual)&&actual==expected[id],"rebuild is idempotent, not additive");
            Check(vm.TryGetGlobalInteger(0x318D48+2000,out hi)&&hi==772+outsideAdds*2,"out-of-domain synthetic reference is not cleared between rebuilds");
            var saveRefused=false;try{game.ValidateNativeSavePolicy();}catch(InvalidOperationException){saveRefused=true;}Check(saveRefused,"saving remains disabled");
            cases.Add(new{mask,fanIn,budget,outsideReference,passes,repeatPasses,count624=expected[624],count625=expected[625],count1999=expected[1999],outsideAdds});game.EndCanonicalSession();
        }
        for(var mask=0;mask<16;mask++)Trial(mask,budget:mask==11?1000:100000);
        Trial(11,fanIn:true);
        Trial(11,outsideReference:true);
        var empty=new GameSession(vfs,1);Check(!empty.TryReadCanonicalItemAssignmentCount(624,out _),"inactive assignment view unavailable");
        var missing=new GameSession(vfs,1);missing.AttachCanonicalOwner(new Owner(vfs,new Sys4Vm()));Check(!missing.TryReadCanonicalItemAssignmentCount(624,out _),"missing assignment cell remains unknown");missing.EndCanonicalSession();
        foreach(var invalid in new[]{-1,2000}){var refused=false;try{empty.TryReadCanonicalItemAssignmentCount(invalid,out _);}catch(ArgumentOutOfRangeException){refused=true;}Check(refused,"vanilla assignment read bounds");}
        File.WriteAllText(Path.Combine(output,"gameplay-assignments621.json"),JsonSerializer.Serialize(new{status="PASS",checks,sourceSha256=sha,fellowSha256=Hash(fellow),cases,
            scope="Entire effective SETEQUIP49instructions, same canonical VM/GameSession raw assignment-count reader. Explicit synthetic roster/status/item/link tables; all2000counts and idempotent rebuild, stock and RNG/current-data separation. Does not prove actual menu mutation, roster initialization, physical equipment labels, native/Unity/gameplay/save acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} authored assignment/gameplay checks");
    }
}
